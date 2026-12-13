using System.Collections.Generic;
using UnityEngine;

namespace Renkalemun
{
    /// <summary>
    /// Beyaz manken Renk. Boya dokusunu, golge ve cizgi katmanlarini tutar;
    /// firca motoru (kuru boya, keceli, sulu boya, silgi), geri al / ileri al ve hassas carpisma burada.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class PaintableCharacter : MonoBehaviour
    {
        const int S = CharacterArt.Size;
        /// <summary>Doku 2.56 dunya birimi buyuklugunde gorunur (olcek 1 iken).</summary>
        public const float PPU = S / 2.56f;

        [Header("Katmanlar (bos birakilirsa oyun baslarken olusturulur)")]
        [SerializeField] SpriteRenderer shadeRenderer;
        [SerializeField] SpriteRenderer outlineRenderer;
        [SerializeField] SpriteRenderer heatmapRenderer;

        [Header("Gorunum")]
        public Color outlineNormal = new Color(0.18f, 0.2f, 0.24f, 1f);
        public Color outlineHover = new Color(0.12f, 0.62f, 0.4f, 1f);
        [Range(0f, 1f)] public float shadeStrength = 1f;

        [Header("Isi haritasi renkleri")]
        public Color heatHidden = new Color(0.16f, 0.78f, 0.47f, 0.28f);
        public Color heatMaybe = new Color(1f, 0.78f, 0.2f, 0.5f);
        public Color heatSeen = new Color(0.9f, 0.2f, 0.16f, 0.72f);

        SpriteRenderer body;
        Texture2D paintTex, shadeTex, outlineTex, heatTex;
        Color32[] pixels;
        readonly byte[] mask = new byte[S * S];
        readonly byte[] outlineMask = new byte[S * S];
        readonly byte[] shadeMask = new byte[S * S];
        readonly byte[] regionMap = new byte[S * S];
        readonly byte[] strokeCov = new byte[S * S];
        Color32[] strokeBase;
        readonly List<Color32[]> undoStack = new List<Color32[]>();
        readonly List<Color32[]> redoStack = new List<Color32[]>();
        readonly List<Vector2> boundary = new List<Vector2>();
        bool dirty;
        bool ready;

        public int Pose { get; private set; }
        public int UndoCount => undoStack.Count;
        public int RedoCount => redoStack.Count;

        public bool DetailsVisible
        {
            get { EnsureReady(); return outlineRenderer.enabled; }
            set
            {
                EnsureReady();
                outlineRenderer.enabled = value;
                shadeRenderer.enabled = value;
            }
        }

        public bool Highlight
        {
            set
            {
                EnsureReady();
                outlineRenderer.color = value ? outlineHover : outlineNormal;
            }
        }

        public bool HeatmapVisible
        {
            get { EnsureReady(); return heatmapRenderer.enabled; }
            set { EnsureReady(); heatmapRenderer.enabled = value; }
        }

        int MaxUndo => GameSettings.I.maxUndo;

        void Awake()
        {
            EnsureReady();
        }

        public void EnsureReady()
        {
            if (ready) return;
            ready = true;
            body = GetComponent<SpriteRenderer>();
            paintTex = NewTexture("RenkBoya");
            shadeTex = NewTexture("RenkGolge");
            outlineTex = NewTexture("RenkCizgi");
            heatTex = NewTexture("RenkIsiHaritasi");
            pixels = new Color32[S * S];
            body.sprite = Sprite.Create(paintTex, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), PPU);

            shadeRenderer = Layer(shadeRenderer, "Golge", shadeTex);
            shadeRenderer.color = new Color(0f, 0f, 0f, shadeStrength);
            outlineRenderer = Layer(outlineRenderer, "Cizgiler", outlineTex);
            outlineRenderer.color = outlineNormal;
            heatmapRenderer = Layer(heatmapRenderer, "IsiHaritasi", heatTex);
            heatmapRenderer.color = Color.white;
            heatmapRenderer.enabled = false;
            SetSortingOrder(body.sortingOrder);
            SetPose(0);
        }

        /// <summary>Sahnede hazir katman varsa onu kullanir, yoksa olusturur; sonra calisma dokusunu baglar.</summary>
        SpriteRenderer Layer(SpriteRenderer existing, string name, Texture2D tex)
        {
            SpriteRenderer sr = existing;
            if (sr == null)
            {
                Transform t = transform.Find(name);
                if (t != null) sr = t.GetComponent<SpriteRenderer>();
            }
            if (sr == null)
            {
                var go = new GameObject(name);
                go.transform.SetParent(transform, false);
                sr = go.AddComponent<SpriteRenderer>();
            }
            sr.sprite = Sprite.Create(tex, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), PPU);
            return sr;
        }

        static Texture2D NewTexture(string name)
        {
            var t = new Texture2D(S, S, TextureFormat.RGBA32, false);
            t.name = name;
            t.wrapMode = TextureWrapMode.Clamp;
            t.filterMode = FilterMode.Bilinear;
            return t;
        }

        public void SetSortingOrder(int order)
        {
            EnsureReady();
            body.sortingOrder = order;
            shadeRenderer.sortingOrder = order + 1;
            heatmapRenderer.sortingOrder = order + 2;
            outlineRenderer.sortingOrder = order + 3;
        }

        /// <summary>Pozu degistirir ve boyayi sifirlar.</summary>
        public void SetPose(int pose)
        {
            EnsureReady();
            Pose = Mathf.Clamp(pose, 0, CharacterArt.PoseCount - 1);
            CharacterArt.Build(Pose, mask, outlineMask, shadeMask, regionMap);
            heatmapRenderer.enabled = false;

            var op = new Color32[S * S];
            var sp = new Color32[S * S];
            for (int i = 0; i < S * S; i++)
            {
                pixels[i] = new Color32(255, 255, 255, mask[i]);
                op[i] = new Color32(255, 255, 255, outlineMask[i]);
                sp[i] = new Color32(255, 255, 255, shadeMask[i]);
            }
            outlineTex.SetPixels32(op);
            outlineTex.Apply(false);
            shadeTex.SetPixels32(sp);
            shadeTex.Apply(false);

            // Hassas carpisma icin kenar noktalari
            boundary.Clear();
            for (int y = 1; y < S - 1; y += 2)
            {
                for (int x = 1; x < S - 1; x += 2)
                {
                    int i = y * S + x;
                    if (mask[i] < 128) continue;
                    if (mask[i - 1] < 128 || mask[i + 1] < 128 || mask[i - S] < 128 || mask[i + S] < 128)
                        boundary.Add(new Vector2(x + 0.5f, y + 0.5f));
                }
            }

            undoStack.Clear();
            redoStack.Clear();
            strokeBase = null;
            dirty = true;
            Flush();
        }

        // ================================================================ koordinatlar

        public Vector2 WorldToPixel(Vector2 world)
        {
            Vector3 l = transform.InverseTransformPoint(world);
            return new Vector2(l.x * PPU + S * 0.5f, l.y * PPU + S * 0.5f);
        }

        public Vector3 PixelToWorld(float px, float py)
        {
            return transform.TransformPoint(new Vector3((px - S * 0.5f) / PPU, (py - S * 0.5f) / PPU, 0f));
        }

        public float WorldToPixelRadius(float worldRadius)
        {
            float s = Mathf.Abs(transform.lossyScale.x);
            return worldRadius * PPU / Mathf.Max(0.0001f, s);
        }

        public bool IsInside(int index)
        {
            return mask[index] >= 128;
        }

        public Color32 GetPixel(int index)
        {
            return pixels[index];
        }

        /// <summary>0 Kafa, 1 Govde, 2 Kollar, 3 Bacaklar.</summary>
        public int RegionOf(int index)
        {
            return regionMap[index];
        }

        /// <summary>Siluetin kenarina 2 pikselden yakin mi?</summary>
        public bool IsEdge(int index)
        {
            if (mask[index] < 128) return false;
            int x = index % S, y = index / S;
            for (int oy = -2; oy <= 2; oy++)
            {
                for (int ox = -2; ox <= 2; ox++)
                {
                    if (Mathf.Abs(ox) + Mathf.Abs(oy) > 2) continue;
                    int xx = x + ox, yy = y + oy;
                    if (xx < 0 || yy < 0 || xx >= S || yy >= S) return true;
                    if (mask[yy * S + xx] < 128) return true;
                }
            }
            return false;
        }

        /// <summary>Hangi bolgelerin gorundugunu boyar: kirmizi = goruldu, sari = belli belirsiz, yesil = saklandi.</summary>
        public void ShowHeatmap(float[] scores)
        {
            EnsureReady();
            var px = new Color32[S * S];
            Color32 hidden = heatHidden, maybe = heatMaybe, seen = heatSeen;
            for (int i = 0; i < px.Length; i++)
            {
                if (mask[i] < 128 || scores == null)
                {
                    px[i] = new Color32(0, 0, 0, 0);
                    continue;
                }
                float sc = scores[i];
                Color32 c = sc >= 0.7f ? hidden : (sc >= 0.35f ? maybe : seen);
                c.a = (byte)(c.a * mask[i] / 255);
                px[i] = c;
            }
            heatTex.SetPixels32(px);
            heatTex.Apply(false);
            heatmapRenderer.enabled = true;
        }

        /// <summary>Silueti tam takip eden tiklama testi (kucuk bir tolerans payiyla).</summary>
        public bool ContainsWorldPoint(Vector2 world, int padPixels = 4)
        {
            Vector2 p = WorldToPixel(world);
            int cx = Mathf.FloorToInt(p.x), cy = Mathf.FloorToInt(p.y);
            if (cx >= 0 && cy >= 0 && cx < S && cy < S && mask[cy * S + cx] >= 128) return true;
            for (int y = cy - padPixels; y <= cy + padPixels; y++)
            {
                for (int x = cx - padPixels; x <= cx + padPixels; x++)
                {
                    if (x < 0 || y < 0 || x >= S || y >= S) continue;
                    if ((x - cx) * (x - cx) + (y - cy) * (y - cy) > padPixels * padPixels) continue;
                    if (mask[y * S + x] >= 128) return true;
                }
            }
            return false;
        }

        /// <summary>Siluetin dunya uzayindaki gercek sinir kutusu (donme ve aynalama dahil).</summary>
        public Bounds MaskWorldBounds()
        {
            if (boundary.Count == 0) return new Bounds(transform.position, Vector3.zero);
            var bb = new Bounds(PixelToWorld(boundary[0].x, boundary[0].y), Vector3.zero);
            for (int i = 1; i < boundary.Count; i++) bb.Encapsulate(PixelToWorld(boundary[i].x, boundary[i].y));
            return bb;
        }

        // ================================================================ boyama

        public void BeginStroke()
        {
            if (undoStack.Count >= MaxUndo) undoStack.RemoveAt(0);
            strokeBase = (Color32[])pixels.Clone();
            undoStack.Add(strokeBase);
            redoStack.Clear();
            System.Array.Clear(strokeCov, 0, strokeCov.Length);
        }

        public bool Undo()
        {
            if (undoStack.Count == 0) return false;
            redoStack.Add((Color32[])pixels.Clone());
            Color32[] last = undoStack[undoStack.Count - 1];
            undoStack.RemoveAt(undoStack.Count - 1);
            System.Array.Copy(last, pixels, pixels.Length);
            strokeBase = null;
            dirty = true;
            return true;
        }

        public bool Redo()
        {
            if (redoStack.Count == 0) return false;
            undoStack.Add((Color32[])pixels.Clone());
            Color32[] next = redoStack[redoStack.Count - 1];
            redoStack.RemoveAt(redoStack.Count - 1);
            System.Array.Copy(next, pixels, pixels.Length);
            strokeBase = null;
            dirty = true;
            return true;
        }

        public void StrokeSegment(Vector2 worldA, Vector2 worldB, float worldRadius, Color32 color, BrushKind kind, float opacity)
        {
            if (strokeBase == null) BeginStroke();
            Vector2 a = WorldToPixel(worldA);
            Vector2 b = WorldToPixel(worldB);
            float r = Mathf.Max(0.8f, WorldToPixelRadius(worldRadius));
            float dist = Vector2.Distance(a, b);
            float step = BrushMath.Spacing(kind, r);
            int n = Mathf.Max(1, Mathf.CeilToInt(dist / step));
            for (int k = 0; k <= n; k++) Stamp(Vector2.Lerp(a, b, (float)k / n), r, color, kind, opacity);
        }

        void Stamp(Vector2 c, float r, Color32 color, BrushKind kind, float opacity)
        {
            int x0 = Mathf.Max(0, Mathf.FloorToInt(c.x - r - 1));
            int x1 = Mathf.Min(S - 1, Mathf.CeilToInt(c.x + r + 1));
            int y0 = Mathf.Max(0, Mathf.FloorToInt(c.y - r - 1));
            int y1 = Mathf.Min(S - 1, Mathf.CeilToInt(c.y + r + 1));
            if (x0 > x1 || y0 > y1) return;
            float lim = (r + 1f) * (r + 1f);
            bool erase = kind == BrushKind.Eraser;
            float smudge = BrushMath.Smudge(kind);
            byte tr = erase ? (byte)255 : color.r, tg = erase ? (byte)255 : color.g, tb = erase ? (byte)255 : color.b;
            for (int y = y0; y <= y1; y++)
            {
                float dy = y + 0.5f - c.y;
                for (int x = x0; x <= x1; x++)
                {
                    float dx = x + 0.5f - c.x;
                    float d2 = dx * dx + dy * dy;
                    if (d2 > lim) continue;
                    int i = y * S + x;
                    byte a = mask[i];
                    if (a == 0) continue;
                    float cov = BrushMath.Coverage(kind, Mathf.Sqrt(d2), r, opacity, x, y);
                    byte cb = (byte)Mathf.RoundToInt(Mathf.Clamp01(cov) * 255f);
                    if (cb <= strokeCov[i]) continue;
                    strokeCov[i] = cb;
                    Color32 bc = strokeBase[i];
                    float f = cb / 255f;
                    float r2 = tr, g2 = tg, b2 = tb;
                    if (smudge > 0f)
                    {
                        r2 += (bc.r - r2) * smudge;
                        g2 += (bc.g - g2) * smudge;
                        b2 += (bc.b - b2) * smudge;
                    }
                    pixels[i] = new Color32(
                        (byte)(bc.r + (r2 - bc.r) * f),
                        (byte)(bc.g + (g2 - bc.g) * f),
                        (byte)(bc.b + (b2 - bc.b) * f),
                        a);
                    dirty = true;
                }
            }
        }

        void LateUpdate()
        {
            Flush();
        }

        void Flush()
        {
            if (!dirty || paintTex == null) return;
            paintTex.SetPixels32(pixels);
            paintTex.Apply(false);
            dirty = false;
        }

        void OnDestroy()
        {
            if (paintTex != null) Destroy(paintTex);
            if (shadeTex != null) Destroy(shadeTex);
            if (outlineTex != null) Destroy(outlineTex);
            if (heatTex != null) Destroy(heatTex);
        }
    }
}
