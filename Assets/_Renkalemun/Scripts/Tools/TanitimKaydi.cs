#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Renkalemun.Tools
{
    /// <summary>
    /// Tanitim videosu kaydedici (yalnizca editorde derlenir, oyuna girmez).
    /// Oyunu sabit 30 kare/sn zamanla oynatir, her kareyi JPG olarak kaydeder ve
    /// sanal fare/klavye ile senaryodaki adimlari (tiklama, surukleme, boyama) uygular.
    /// Kareler sonra ffmpeg ile videoya cevrilir.
    /// </summary>
    public class TanitimKaydi : MonoBehaviour
    {
        public static TanitimKaydi I;

        public string outDir;
        public int frame;
        public bool finished;
        public int fps = 30;

        Mouse vm;
        Keyboard vk;
        Vector2 pos = new Vector2(1100, 300);
        bool down;
        RectTransform cursorRt;
        StreamWriter events;
        readonly List<string> log = new List<string>();

        // ------------------------------------------------------------ kurulum

        public static TanitimKaydi Begin(string dir)
        {
            var go = new GameObject("TanitimKaydi");
            DontDestroyOnLoad(go);
            I = go.AddComponent<TanitimKaydi>();
            I.outDir = dir;
            Directory.CreateDirectory(dir);
            I.events = new StreamWriter(Path.Combine(dir, "olaylar.csv"));
            I.events.AutoFlush = true;
            Time.captureFramerate = I.fps;
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
            I.vm = InputSystem.AddDevice<Mouse>("TanitimFaresi");
            I.vk = InputSystem.AddDevice<Keyboard>("TanitimKlavyesi");
            foreach (var d in InputSystem.devices.ToArray())
                if ((d is Mouse || d is Pen) && d != I.vm && d.enabled) { InputSystem.DisableDevice(d); I.disabled.Add(d); }
            I.vm.MakeCurrent();
            I.vk.MakeCurrent();
            I.BuildCursor();
            I.StartCoroutine(I.CaptureLoop());
            I.StartCoroutine(I.Senaryo());
            return I;
        }

        readonly List<InputDevice> disabled = new List<InputDevice>();

        public void End()
        {
            foreach (var d in disabled) if (d != null) InputSystem.EnableDevice(d);
            Time.captureFramerate = 0;
            if (vm != null) InputSystem.RemoveDevice(vm);
            if (vk != null) InputSystem.RemoveDevice(vk);
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.PointersAndKeyboardsRespectGameViewFocus;
            if (events != null) events.Close();
            events = null;
        }

        void Ev(string name)
        {
            if (events != null) events.WriteLine(frame + ";" + name);
        }

        void BuildCursor()
        {
            var cgo = new GameObject("ImlecKatmani", typeof(Canvas));
            cgo.transform.SetParent(transform, false);
            var canvas = cgo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 32000;
            var img = new GameObject("Imlec", typeof(RectTransform), typeof(RawImage)).GetComponent<RawImage>();
            img.transform.SetParent(cgo.transform, false);
            img.texture = ArrowTexture();
            img.raycastTarget = false;
            cursorRt = img.rectTransform;
            cursorRt.anchorMin = cursorRt.anchorMax = Vector2.zero;
            cursorRt.pivot = new Vector2(0.08f, 0.94f);
            cursorRt.sizeDelta = new Vector2(34, 34);
        }

        static Texture2D ArrowTexture()
        {
            const int S = 64;
            var tex = new Texture2D(S, S, TextureFormat.RGBA32, false);
            Vector2[] poly =
            {
                new Vector2(4, 60), new Vector2(4, 10), new Vector2(17, 22), new Vector2(26, 2),
                new Vector2(35, 6), new Vector2(26, 26), new Vector2(44, 26)
            };
            var px = new Color32[S * S];
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    var p = new Vector2(x + 0.5f, y + 0.5f);
                    bool inside = Inside(poly, p);
                    float d = DistToPoly(poly, p);
                    Color32 c = new Color32(0, 0, 0, 0);
                    if (inside) c = d < 3f ? new Color32(20, 20, 20, 255) : new Color32(255, 255, 255, 255);
                    else if (d < 1.2f) c = new Color32(20, 20, 20, 255);
                    px[y * S + x] = c;
                }
            tex.SetPixels32(px);
            tex.Apply();
            return tex;
        }

        static bool Inside(Vector2[] poly, Vector2 p)
        {
            bool c = false;
            for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
                if (((poly[i].y > p.y) != (poly[j].y > p.y)) &&
                    (p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x)) c = !c;
            return c;
        }

        static float DistToPoly(Vector2[] poly, Vector2 p)
        {
            float best = float.MaxValue;
            for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
            {
                Vector2 a = poly[j], b = poly[i];
                Vector2 ab = b - a;
                float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
                best = Mathf.Min(best, Vector2.Distance(p, a + ab * t));
            }
            return best;
        }

        static readonly System.Reflection.FieldInfo FocusField =
            typeof(UnityEngine.EventSystems.EventSystem).GetField("m_HasFocus", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);

        void Update()
        {
            // Editor arka plandayken arayuz modulu girdileri yok sayar; kayit sirasinda odakli say.
            var es = UnityEngine.EventSystems.EventSystem.current;
            if (es != null && FocusField != null) FocusField.SetValue(es, true);
        }

        void LateUpdate()
        {
            if (cursorRt == null) return;
            LateUpdateBrush();
            cursorRt.anchoredPosition = pos;
            cursorRt.localScale = Vector3.one * (down ? 0.86f : 1f) * (Screen.width / 1280f);
        }

        IEnumerator CaptureLoop()
        {
            var wait = new WaitForEndOfFrame();
            while (!finished)
            {
                yield return wait;
                var tex = ScreenCapture.CaptureScreenshotAsTexture();
                File.WriteAllBytes(Path.Combine(outDir, "k_" + frame.ToString("00000") + ".jpg"), tex.EncodeToJPG(90));
                Destroy(tex);
                frame++;
            }
        }

        // ------------------------------------------------------------ girdi (arayuz olaylari dogrudan gonderilir)

        GameObject hoverGo;
        readonly List<RaycastResult> hits = new List<RaycastResult>();
        bool painting;
        Vector2 paintWorld;
        GameplayController paintGc;

        PointerEventData Ped()
        {
            var es = EventSystem.current;
            return es == null ? null : new PointerEventData(es) { position = pos, button = PointerEventData.InputButton.Left };
        }

        GameObject TopHit()
        {
            var es = EventSystem.current;
            if (es == null) return null;
            hits.Clear();
            es.RaycastAll(Ped(), hits);
            return hits.Count > 0 ? hits[0].gameObject : null;
        }

        void UpdateHover()
        {
            var ped = Ped();
            if (ped == null) return;
            var top = TopHit();
            var target = top != null ? ExecuteEvents.GetEventHandler<IPointerEnterHandler>(top) : null;
            if (target == hoverGo) return;
            if (hoverGo != null) ExecuteEvents.Execute(hoverGo, ped, ExecuteEvents.pointerExitHandler);
            hoverGo = target;
            if (hoverGo != null) ExecuteEvents.Execute(hoverGo, ped, ExecuteEvents.pointerEnterHandler);
        }

        void Send()
        {
            if (vm != null) InputSystem.QueueStateEvent(vm, new MouseState { position = pos });
            UpdateHover();
        }

        IEnumerator Wait(float sec)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt(sec * fps));
            for (int i = 0; i < n; i++)
            {
                Send();
                yield return null;
            }
        }

        IEnumerator MoveTo(Vector2 target, float sec, System.Action perFrame = null)
        {
            Vector2 from = pos;
            int n = Mathf.Max(1, Mathf.RoundToInt(sec * fps));
            for (int i = 1; i <= n; i++)
            {
                float t = i / (float)n;
                t = t * t * (3f - 2f * t);
                pos = Vector2.Lerp(from, target, t);
                Send();
                if (perFrame != null) perFrame();
                yield return null;
            }
        }

        IEnumerator Click(Vector2 target, float travel = 0.5f)
        {
            yield return MoveTo(target, travel);
            yield return Wait(0.12f);
            var ped = Ped();
            var top = TopHit();
            down = true;
            Ev("tik");
            if (top != null && ped != null)
            {
                ExecuteEvents.ExecuteHierarchy(top, ped, ExecuteEvents.pointerDownHandler);
                yield return null;
                yield return null;
                ExecuteEvents.ExecuteHierarchy(top, ped, ExecuteEvents.pointerUpHandler);
                var clickGo = ExecuteEvents.GetEventHandler<IPointerClickHandler>(top);
                if (clickGo != null) ExecuteEvents.Execute(clickGo, ped, ExecuteEvents.pointerClickHandler);
            }
            else
            {
                yield return null;
                yield return null;
            }
            down = false;
            yield return Wait(0.1f);
        }

        IEnumerator ClickName(string prefix, float travel = 0.5f)
        {
            var rt = FindRect(prefix);
            if (rt == null)
            {
                Debug.LogWarning("Tanitim: bulunamadi " + prefix);
                yield break;
            }
            yield return Click(ScreenCenter(rt), travel);
        }

        static Vector3 ToWorld(Vector2 screen)
        {
            var cam = Camera.main;
            return cam.ScreenToWorldPoint(new Vector3(screen.x, screen.y, 10f));
        }

        /// <summary>Saklanma asamasi: Renk'i fareyle tutup tasimak.</summary>
        IEnumerator DragCharacter(GameplayController gc, Vector2 to, float sec)
        {
            var ch = gc.character;
            yield return MoveTo(WorldToScreen(ch.MaskWorldBounds().center), 0.5f);
            ch.Highlight = true;
            down = true;
            Ev("tut");
            Vector3 offset = ch.transform.position - ToWorld(pos);
            var clamp = typeof(GameplayController).GetMethod("ClampCharacter", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            yield return Wait(0.15f);
            yield return MoveTo(to, sec, () =>
            {
                Vector3 w = ToWorld(pos) + offset;
                ch.transform.position = new Vector3(w.x, w.y, 0f);
                if (clamp != null) clamp.Invoke(gc, null);
            });
            down = false;
            ch.Highlight = false;
            yield return Wait(0.2f);
        }

        float BrushWorldRadius(GameplayController gc, float size)
        {
            return size * 2f * gc.cameraZoom.Cam.orthographicSize / 720f;
        }

        /// <summary>Boyama: yol boyunca karakterin uzerine firca darbesi.</summary>
        IEnumerator Stroke(GameplayController gc, List<Vector2> pts, float speed, float size)
        {
            if (pts.Count == 0) yield break;
            paintGc = gc;
            painting = true;
            yield return MoveTo(pts[0], 0.35f);
            var ch = gc.character;
            float radius = BrushWorldRadius(gc, size);
            BrushKind kind = ToolInfo.Kind(gc.Tool);
            float opacity = ToolInfo.DefaultOpacity(gc.Tool);
            ch.BeginStroke();
            down = true;
            Ev("firca");
            Vector2 last = ToWorld(pos);
            ch.StrokeSegment(last, last, radius, gc.CurrentColor, kind, opacity);
            for (int i = 1; i < pts.Count; i++)
            {
                float len = Vector2.Distance(pts[i - 1], pts[i]);
                yield return MoveTo(pts[i], len / speed, () =>
                {
                    Vector2 w = ToWorld(pos);
                    ch.StrokeSegment(last, w, radius, gc.CurrentColor, kind, opacity);
                    last = w;
                });
            }
            down = false;
            yield return Wait(0.1f);
        }

        /// <summary>Damlalik: tablodan renk al (oyundaki damlalikla ayni sonuc).</summary>
        IEnumerator Dropper(GameplayController gc, Vector2 at, int returnTool)
        {
            yield return ClickName("Arac_Damlalik", 0.5f);
            yield return MoveTo(at, 0.6f);
            yield return Wait(0.15f);
            Color32 c;
            down = true;
            if (gc.paintingCanvas.SampleAverage(ToWorld(pos), 1, out c))
            {
                var t = typeof(GameplayController);
                var f = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
                t.GetField("customColor", f).SetValue(gc, c);
                t.GetField("hasCustom", f).SetValue(gc, true);
                t.GetField("pencil", f).SetValue(gc, GameHUD.CustomPencil);
                t.GetField("tone", f).SetValue(gc, 0f);
                gc.SelectToolIndex(returnTool);
                t.GetMethod("RefreshColor", f).Invoke(gc, null);
                Ev("damlalik");
            }
            yield return Wait(0.1f);
            down = false;
            yield return Wait(0.3f);
        }

        void LateUpdateBrush()
        {
            if (!painting || paintGc == null || paintGc.brushCursor == null) return;
            Vector2 w = ToWorld(pos);
            var b = paintGc.paintingCanvas.WorldBounds;
            bool inside = w.x > b.min.x && w.x < b.max.x && w.y > b.min.y && w.y < b.max.y && paintGc.CurrentPhase == Phase.Painting;
            paintGc.brushCursor.enabled = inside;
            if (!inside) return;
            float r = BrushWorldRadius(paintGc, brushSize);
            paintGc.brushCursor.transform.position = new Vector3(w.x, w.y, -1f);
            float ringUnits = paintGc.brushCursor.sprite != null ? paintGc.brushCursor.sprite.bounds.size.x : 1f;
            paintGc.brushCursor.transform.localScale = Vector3.one * (r * 2f / Mathf.Max(0.0001f, ringUnits));
        }

        float brushSize = 12f;

        static RectTransform FindRect(string prefix)
        {
            var all = FindObjectsByType<RectTransform>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
            foreach (var rt in all)
                if (rt.name == prefix && rt.gameObject.activeInHierarchy) return rt;
            foreach (var rt in all)
                if (rt.name.StartsWith(prefix) && rt.gameObject.activeInHierarchy) return rt;
            return null;
        }

        static RectTransform FindChildRect(string parentPrefix, string name)
        {
            var parent = FindRect(parentPrefix);
            if (parent == null) return null;
            foreach (var rt in parent.GetComponentsInChildren<RectTransform>(false))
                if (rt.name == name) return rt;
            return null;
        }

        static Vector2 ScreenCenter(RectTransform rt)
        {
            Vector3 w = rt.TransformPoint(rt.rect.center);
            return RectTransformUtility.WorldToScreenPoint(null, w);
        }

        static Vector2 WorldToScreen(Vector3 w)
        {
            return Camera.main.WorldToScreenPoint(w);
        }

        IEnumerator WaitFor(System.Func<bool> cond, float maxSec = 20f)
        {
            int n = Mathf.RoundToInt(maxSec * fps);
            for (int i = 0; i < n && !cond(); i++)
            {
                Send();
                yield return null;
            }
        }

        /// <summary>Karakterin maske sinirlarini kaplayan yilankavi boyama yolu (ekran pikseli).</summary>
        static List<Vector2> Serpentine(Bounds b, float step, float margin)
        {
            Vector2 a = WorldToScreen(b.min), c = WorldToScreen(b.max);
            float x0 = Mathf.Min(a.x, c.x) - margin, x1 = Mathf.Max(a.x, c.x) + margin;
            float y0 = Mathf.Min(a.y, c.y) - margin * 0.5f, y1 = Mathf.Max(a.y, c.y) + margin * 0.5f;
            var pts = new List<Vector2>();
            bool ltr = true;
            for (float y = y1; y >= y0 - 0.1f; y -= step)
            {
                pts.Add(new Vector2(ltr ? x0 : x1, y));
                pts.Add(new Vector2(ltr ? x1 : x0, y));
                ltr = !ltr;
            }
            return pts;
        }

        static int NearestPencil(Color32 c)
        {
            int best = 0;
            float bd = float.MaxValue;
            for (int i = 0; i < Palette.Count; i++)
            {
                Color32 p = Palette.Get(i);
                float d = (p.r - c.r) * (p.r - c.r) + (p.g - c.g) * (p.g - c.g) + (p.b - c.b) * (p.b - c.b);
                if (d < bd) { bd = d; best = i; }
            }
            return best;
        }

        // ------------------------------------------------------------ senaryo

        IEnumerator Senaryo()
        {
            // 1) Ana menu
            yield return WaitFor(() => FindRect("Kalem_Oyna") != null);
            Ev("bolum:menu");
            yield return Wait(1.6f);
            yield return MoveTo(ScreenCenter(FindRect("Kalem_Rozetler")) + new Vector2(-60, 0), 0.7f);
            yield return Wait(0.35f);
            yield return MoveTo(ScreenCenter(FindRect("Kalem_LiderlikTablosu")) + new Vector2(-60, 0), 0.35f);
            yield return Wait(0.35f);
            yield return MoveTo(ScreenCenter(FindRect("Kalem_Hikaye")) + new Vector2(-60, 0), 0.35f);
            yield return Wait(0.35f);
            yield return ClickName("Kalem_Oyna", 0.6f);
            yield return Wait(1.8f);
            yield return ClickName("Bolum1", 0.7f);

            // 2) Bolum 1: hikaye + giris karti
            yield return WaitFor(() => FindAnyObjectByType<GameplayController>() != null && FindRect("Buton_Ileri") != null, 25f);
            Ev("bolum:hikaye");
            yield return Wait(3.2f);
            yield return ClickName("Buton_Ileri", 0.5f);
            yield return Wait(3.0f);
            yield return ClickName("Buton_Ileri", 0.4f);
            yield return Wait(2.6f);
            yield return ClickName("Buton_HikayeyiGec", 0.6f);
            var gc = FindAnyObjectByType<GameplayController>();
            yield return WaitFor(() => gc.CurrentPhase == Phase.Intro && FindRect("Kalem_Basla") != null);
            Ev("bolum:giris");
            yield return Wait(2.4f);
            yield return ClickName("Kalem_Basla", 0.6f);

            // 3) Saklan: poz sec, cimenlige surukle
            Ev("bolum:saklan");
            yield return Wait(0.8f);
            yield return ClickName("Poz_Uzan", 0.7f);
            yield return Wait(0.6f);
            Bounds pb = gc.paintingCanvas.WorldBounds;
            Vector3 hedefW = new Vector3(pb.min.x + pb.size.x * 0.80f, pb.min.y + pb.size.y * 0.115f, 0f);
            yield return DragCharacter(gc, WorldToScreen(hedefW), 1.4f);
            yield return Wait(0.8f);
            yield return ClickName("Kalem_BoyamayaBasla", 0.7f);

            // 4) Boya: cimen rengine en yakin Faber-Castell kalemini kutudan sec, firca boyunu buyut, boya
            Ev("bolum:boya");
            yield return Wait(0.8f);
            Bounds mb = gc.character.MaskWorldBounds();
            Color32 grass;
            gc.paintingCanvas.SampleAverage(new Vector2(mb.min.x - 0.35f, mb.center.y), 2, out grass);
            int pi = NearestPencil(grass);
            var pencilRt = FindChildRect("Kutu_", UIFactory.Clean(Palette.Name(pi)));
            if (pencilRt != null) yield return Click(ScreenCenter(pencilRt) + new Vector2(0, 20), 0.8f);
            else gc.PickPencil(pi);
            yield return Wait(0.5f);
            brushSize = 22f;
            gc.SetBrushSize(brushSize);
            yield return Wait(0.3f);
            mb = gc.character.MaskWorldBounds();
            float radiusPx = brushSize * Screen.height / 720f;
            yield return Stroke(gc, Serpentine(mb, Mathf.Max(8f, radiusPx * 1.1f), radiusPx * 0.6f), 420f, brushSize);
            painting = false;
            yield return Wait(0.6f);
            yield return ClickName("Kalem_Hazirim", 0.8f);

            // 5) Degerlendirme + rozetler
            Ev("bolum:degerlendirme");
            for (int i = 0; i < 5; i++)
            {
                yield return WaitFor(() => FindRect("RozetKutlamasi") != null, i == 0 ? 15f : 1.5f);
                if (FindRect("RozetKutlamasi") == null) break;
                Ev("rozet");
                yield return Wait(1.9f);
                yield return Click(new Vector2(Screen.width * 0.5f, Screen.height * 0.22f), 0.3f);
                yield return Wait(0.35f);
            }
            Ev("bolum:sonuc");
            yield return Wait(3.4f);
            yield return ClickName("Buton_AnaMenu", 0.8f);

            // 6) Menude rozetler ve liderlik
            yield return WaitFor(() => FindRect("Kalem_Rozetler") != null, 25f);
            Ev("bolum:menu2");
            yield return Wait(1.0f);
            yield return ClickName("Kalem_Rozetler", 0.6f);
            yield return Wait(2.6f);
            yield return ClickName("Kapat", 0.6f);
            yield return Wait(0.5f);
            yield return ClickName("Kalem_LiderlikTablosu", 0.6f);
            yield return Wait(2.4f);
            yield return ClickName("Kapat", 0.6f);
            yield return Wait(0.8f);

            // 7) Unlu tablo: Buyuk Dalga'da pastel ve damlalik
            Ev("bolum:dalga");
            GameSession.SelectedLevel = 4;
            LoadingScreen.Load(GameSession.SceneFor(4));
            yield return WaitFor(() =>
            {
                var g = FindAnyObjectByType<GameplayController>();
                return g != null && g.LevelIndex == 4 && g.CurrentPhase == Phase.Intro && FindRect("Kalem_Basla") != null;
            }, 25f);
            gc = FindAnyObjectByType<GameplayController>();
            yield return Wait(1.6f);
            yield return ClickName("Kalem_Basla", 0.6f);
            yield return Wait(0.6f);
            yield return ClickName("Kalem_BoyamayaBasla", 0.8f);
            yield return Wait(0.5f);
            yield return ClickName("Arac_PastelBoya", 0.6f);
            brushSize = 16f;
            mb = gc.character.MaskWorldBounds();
            Vector2 lo = WorldToScreen(new Vector3(mb.center.x, mb.min.y + mb.size.y * 0.3f, 0f));
            Vector2 hi = WorldToScreen(new Vector3(mb.center.x, mb.min.y + mb.size.y * 0.75f, 0f));
            yield return Dropper(gc, lo + new Vector2(-110, 0), 1);
            var lower = new Bounds(new Vector3(mb.center.x, mb.min.y + mb.size.y * 0.25f, 0f), new Vector3(mb.size.x, mb.size.y * 0.5f, 1f));
            yield return Stroke(gc, Serpentine(lower, 16f, 8f), 380f, brushSize);
            yield return Dropper(gc, hi + new Vector2(100, 30), 1);
            var upper = new Bounds(new Vector3(mb.center.x, mb.min.y + mb.size.y * 0.75f, 0f), new Vector3(mb.size.x, mb.size.y * 0.5f, 1f));
            yield return Stroke(gc, Serpentine(upper, 16f, 8f), 380f, brushSize);
            painting = false;
            yield return Wait(1.2f);
            Ev("son");
            finished = true;
            End();
        }
    }
}
#endif
