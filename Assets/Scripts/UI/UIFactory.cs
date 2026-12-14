using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor.Events;
#endif

namespace Renkalemun
{
    public static class Theme
    {
        public static readonly Color Green = Hex("0B6B4A");
        public static readonly Color GreenLight = Hex("2E9E6E");
        public static readonly Color Cream = Hex("FFF8EC");
        public static readonly Color Panel = new Color(1f, 0.985f, 0.95f, 0.97f);
        public static readonly Color Ink = Hex("26303A");
        public static readonly Color InkSoft = Hex("5B6770");
        public static readonly Color Orange = Hex("F28C28");
        public static readonly Color Red = Hex("E0503C");
        public static readonly Color Blue = Hex("2E86DE");
        public static readonly Color Yellow = Hex("F7C548");
        public static readonly Color Wall = Hex("E9DFCF");
        public static readonly Color Gray = Hex("D9D3C8");
        public static readonly Color Dim = new Color(0.08f, 0.1f, 0.12f, 0.62f);

        // Atolye kiti (ahsap kalem + krem kagit) renkleri
        public static readonly Color Paper = Hex("FFF1D2");
        public static readonly Color Wood = Hex("B47B41");
        public static readonly Color WoodDark = Hex("6D4B27");
        public static readonly Color KitInk = Hex("2B1A0E");
        public static readonly Color FcGreen = Hex("0E5E40");

        public static readonly Color[] Rainbow =
        {
            Hex("E42528"), Hex("FF8C1A"), Hex("E8B800"), Hex("6DB33F"), Hex("1FA3D9"), Hex("1A40A0"), Hex("8036A0")
        };

        public static Color Hex(string hex)
        {
            Color c;
            ColorUtility.TryParseHtmlString("#" + hex, out c);
            return c;
        }

        public static string ToHex(Color c)
        {
            return ColorUtility.ToHtmlStringRGB(c);
        }

        /// <summary>Her harfi farkli renkte yazar (oyun adi icin).</summary>
        public static string RainbowText(string s)
        {
            var sb = new System.Text.StringBuilder();
            int k = 0;
            foreach (char ch in s)
            {
                if (ch == ' ') { sb.Append(ch); continue; }
                sb.Append("<color=#").Append(ToHex(Rainbow[k % Rainbow.Length])).Append(">").Append(ch).Append("</color>");
                k++;
            }
            return sb.ToString();
        }
    }

    /// <summary>
    /// Arayuzu koddan kurmak icin yardimcilar. Editorde (Renkalemun menusu) calisinca sahneye kaydedilebilir
    /// nesneler uretir: tiklama baglantilari Inspector'daki OnClick listesine kalici olarak yazilir.
    /// </summary>
    public static class UIFactory
    {
        static Sprite genRounded, genCircle, genStar;

        // ---------------------------------------------------------------- yazi tipleri

        public static TMP_FontAsset BodyFont
        {
            get
            {
                var f = AssetLibrary.I.bodyFont;
                return f != null ? f : TMP_Settings.defaultFontAsset;
            }
        }

        public static TMP_FontAsset HeavyFont
        {
            get
            {
                var f = AssetLibrary.I.heavyFont;
                return f != null ? f : BodyFont;
            }
        }

        public static TMP_FontAsset TitleFont
        {
            get
            {
                var f = AssetLibrary.I.titleFont;
                return f != null ? f : HeavyFont;
            }
        }

        /// <summary>Muze plakalari (tirnakli).</summary>
        public static TMP_FontAsset DisplayFont
        {
            get
            {
                var f = AssetLibrary.I.displayFont;
                return f != null ? f : HeavyFont;
            }
        }

        /// <summary>Hikaye konusmalari: el yazisi (Patrick Hand).</summary>
        public static TMP_FontAsset DialogFont
        {
            get
            {
                var f = AssetLibrary.I.dialogFont;
                return f != null ? f : BodyFont;
            }
        }

        // ---------------------------------------------------------------- sprite'lar (Varlik Kutuphanesi)

        public static Sprite Rounded
        {
            get
            {
                var s = AssetLibrary.I.rounded;
                if (s != null) return s;
                if (genRounded == null) genRounded = MakeRounded(64, 18);
                return genRounded;
            }
        }

        public static Sprite Circle
        {
            get
            {
                var s = AssetLibrary.I.circle;
                if (s != null) return s;
                if (genCircle == null) genCircle = MakeCircle(96);
                return genCircle;
            }
        }

        public static Sprite Star
        {
            get
            {
                var s = AssetLibrary.I.star;
                if (s != null) return s;
                if (genStar == null) genStar = MakeCircle(96);
                return genStar;
            }
        }

        static Sprite MakeRounded(int s, int r)
        {
            var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
            t.wrapMode = TextureWrapMode.Clamp;
            var px = new Color32[s * s];
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float cx = Mathf.Clamp(x + 0.5f, r, s - r);
                    float cy = Mathf.Clamp(y + 0.5f, r, s - r);
                    float d = Mathf.Sqrt((x + 0.5f - cx) * (x + 0.5f - cx) + (y + 0.5f - cy) * (y + 0.5f - cy));
                    float a = Mathf.Clamp01(r - d + 0.5f);
                    px[y * s + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            }
            t.SetPixels32(px);
            t.Apply(false);
            return Sprite.Create(t, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect,
                new Vector4(r + 2, r + 2, r + 2, r + 2));
        }

        static Sprite MakeCircle(int s)
        {
            var t = new Texture2D(s, s, TextureFormat.RGBA32, false);
            t.wrapMode = TextureWrapMode.Clamp;
            var px = new Color32[s * s];
            float r = s * 0.5f;
            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float d = Mathf.Sqrt((x + 0.5f - r) * (x + 0.5f - r) + (y + 0.5f - r) * (y + 0.5f - r));
                    px[y * s + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(r - d) * 255));
                }
            }
            t.SetPixels32(px);
            t.Apply(false);
            return Sprite.Create(t, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 100f);
        }

        // ---------------------------------------------------------------- tiklama baglantilari

        /// <summary>Editorde kalici (Inspector'da gorunur) baglanti, oyunda normal dinleyici ekler.</summary>
        public static void Bind(UnityEvent ev, UnityAction action)
        {
            if (action == null) return;
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                UnityEventTools.AddPersistentListener(ev, action);
                return;
            }
#endif
            ev.AddListener(action);
        }

        public static void BindInt(UnityEvent ev, UnityAction<int> action, int argument)
        {
            if (action == null) return;
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                UnityEventTools.AddIntPersistentListener(ev, action, argument);
                return;
            }
#endif
            ev.AddListener(() => action(argument));
        }

        public static void BindFloat(UnityEvent<float> ev, UnityAction<float> action)
        {
            if (action == null) return;
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                UnityEventTools.AddPersistentListener(ev, action);
                return;
            }
#endif
            ev.AddListener(action);
        }

        // ---------------------------------------------------------------- temel

        public static void EnsureEventSystem()
        {
            if (Object.FindAnyObjectByType<EventSystem>() != null) return;
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
        }

        public static Canvas CreateCanvas(string name, int sortOrder)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = go.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = sortOrder;
            var scaler = go.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            go.AddComponent<AdaptiveCanvasScaler>();
            return canvas;
        }

        public static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        public static RectTransform Place(RectTransform rt, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax)
        {
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = offsetMin;
            rt.offsetMax = offsetMax;
            return rt;
        }

        public static RectTransform PlaceAt(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        public static void Stretch(RectTransform rt)
        {
            Place(rt, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
        }

        public static Image Panel(Transform parent, string name, Color color, bool roundedCorners = true)
        {
            var rt = Rect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            if (roundedCorners)
            {
                img.sprite = Rounded;
                img.type = Image.Type.Sliced;
            }
            img.color = color;
            return img;
        }

        public static Image ImageOf(Transform parent, string name, Sprite sprite, Color color, bool preserveAspect = true)
        {
            var rt = Rect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.preserveAspect = preserveAspect;
            img.raycastTarget = false;
            return img;
        }

        public static Image CircleImage(Transform parent, string name, Color color, float size)
        {
            var rt = Rect(name, parent);
            rt.sizeDelta = new Vector2(size, size);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = Circle;
            img.color = color;
            return img;
        }

        public static void Shadow(Graphic g, float dist = 3f, float alpha = 0.22f)
        {
            var o = g.gameObject.AddComponent<UnityEngine.UI.Shadow>();
            o.effectColor = new Color(0, 0, 0, alpha);
            o.effectDistance = new Vector2(dist, -dist);
        }

        /// <summary>Resmi kutuyu dolduracak sekilde (kirparak) gosterir.</summary>
        public static RawImage CoverImage(Transform parent, string name, Texture tex, float boxW, float boxH)
        {
            var rt = Rect(name, parent);
            var img = rt.gameObject.AddComponent<RawImage>();
            img.raycastTarget = false;
            SetCover(img, tex, boxW, boxH);
            return img;
        }

        public static void SetCover(RawImage img, Texture tex, float boxW, float boxH)
        {
            img.texture = tex;
            img.uvRect = new Rect(0, 0, 1, 1);
            if (tex == null) return;
            float ta = (float)tex.width / tex.height, ba = boxW / boxH;
            if (ta > ba)
            {
                float w = ba / ta;
                img.uvRect = new Rect((1f - w) * 0.5f, 0f, w, 1f);
            }
            else
            {
                float h = ta / ba;
                img.uvRect = new Rect(0f, (1f - h) * 0.5f, 1f, h);
            }
        }

        public static TextMeshProUGUI Label(Transform parent, string text, float size, Color color,
            TextAlignmentOptions align = TextAlignmentOptions.Center, bool bold = false)
        {
            var rt = Rect("Yazi", parent);
            var t = rt.gameObject.AddComponent<TextMeshProUGUI>();
            t.font = bold ? HeavyFont : BodyFont;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.fontStyle = FontStyles.Normal;
            t.textWrappingMode = TextWrappingModes.Normal;
            t.overflowMode = TextOverflowModes.Overflow;
            t.raycastTarget = false;
            return t;
        }

        public static TextMeshProUGUI Title(Transform parent, string text, float size, Color color)
        {
            var t = Label(parent, text, size, color, TextAlignmentOptions.Center, true);
            t.font = TitleFont;
            return t;
        }

        public static TextMeshProUGUI Display(Transform parent, string text, float size, Color color,
            TextAlignmentOptions align = TextAlignmentOptions.Center)
        {
            var t = Label(parent, text, size, color, align, true);
            t.font = TitleFont;
            return t;
        }

        /// <summary>9 dilimli gorsel (yuksek cozunurluklu sprite'lar icin carpanli).</summary>
        public static Image Sliced(Transform parent, string name, Sprite sprite, Color color, float ppuMultiplier = 2f)
        {
            var rt = Rect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            img.type = sprite != null && sprite.border.sqrMagnitude > 0f ? Image.Type.Sliced : Image.Type.Simple;
            img.pixelsPerUnitMultiplier = ppuMultiplier;
            if (sprite == null)
            {
                img.sprite = Rounded;
                img.type = Image.Type.Sliced;
            }
            return img;
        }

        /// <summary>Pirinc baslik plakasi ve uzerindeki yazi.</summary>
        public static TextMeshProUGUI Plaque(Transform parent, string text, float width, float height = 46f, float fontSize = 24f)
        {
            var p = Sliced(parent, "Plaka", AssetLibrary.I.plaque, Color.white, 2f);
            p.rectTransform.sizeDelta = new Vector2(width, height);
            p.raycastTarget = false;
            var t = Display(p.transform, text, fontSize, Theme.Hex("3A2808"));
            t.font = DisplayFont;
            Place(t.rectTransform, Vector2.zero, Vector2.one, new Vector2(18, 2), new Vector2(-18, -2));
            t.name = "Yazi";
            return t;
        }

        // ---------------------------------------------------------------- atolye kiti (Kenney UI Pack Adventure, CC0)

        /// <summary>Ahsap cerceveli krem kagit panel (kit yoksa yuvarlak panel).</summary>
        public static Image KitPanel(Transform parent, string name, bool fancy = false, float ppu = 2f)
        {
            var lib = AssetLibrary.I;
            Sprite sp = fancy && lib.kitPanelFancy != null ? lib.kitPanelFancy : lib.kitPanel;
            if (sp == null) return Panel(parent, name, Theme.Panel);
            var img = Sliced(parent, name, sp, Color.white, ppu);
            return img;
        }

        /// <summary>Kareli defter kagidi deseni: panelin icine soluk olarak dosenir.</summary>
        public static Image GridPaper(Transform parent, float inset = 20f, float alpha = 0.6f)
        {
            var lib = AssetLibrary.I;
            if (lib.kitGrid == null) return null;
            var rt = Rect("KareliKagit", parent);
            Place(rt, Vector2.zero, Vector2.one, new Vector2(inset, inset), new Vector2(-inset, -inset));
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = lib.kitGrid;
            img.type = Image.Type.Tiled;
            img.pixelsPerUnitMultiplier = 1.4f;
            img.color = new Color(1f, 1f, 1f, alpha);
            img.raycastTarget = false;
            rt.SetAsFirstSibling();
            return img;
        }

        /// <summary>Baslik kurdelesi ve uzerindeki yazi (yazi dondurulur; kurdele = yazinin ebeveyni).</summary>
        public static TextMeshProUGUI Banner(Transform parent, string text, float width, float height = 92f, float fontSize = 32f, bool green = true)
        {
            var lib = AssetLibrary.I;
            Sprite sp = green && lib.kitBannerGreen != null ? lib.kitBannerGreen : lib.kitBanner;
            if (sp == null) return Plaque(parent, text, width, height * 0.6f, fontSize * 0.8f);
            var b = Sliced(parent, "Kurdele", sp, Color.white, 1.6f);
            b.rectTransform.sizeDelta = new Vector2(width, height);
            b.raycastTarget = false;
            var sh = Label(b.transform, text, fontSize, new Color(0.1f, 0.05f, 0.02f, 0.45f), TextAlignmentOptions.Center, true);
            sh.font = TitleFont;
            sh.name = "YaziGolgesi";
            sh.textWrappingMode = TextWrappingModes.NoWrap;
            // kurdelenin on yuzunun ortasi gorselin alttan %53'u: yazi alani bu noktaya gore ortalanir (yukseklik kirpilmasin diye genis)
            Place(sh.rectTransform, Vector2.zero, Vector2.one, new Vector2(40, height * 0.06f - 2f), new Vector2(-40, -2f));
            sh.alignment = TextAlignmentOptions.Midline;
            var t = Label(b.transform, text, fontSize, Color.white, TextAlignmentOptions.Center, true);
            t.font = TitleFont;
            t.name = "Yazi";
            t.textWrappingMode = TextWrappingModes.NoWrap;
            Place(t.rectTransform, Vector2.zero, Vector2.one, new Vector2(40, height * 0.06f), new Vector2(-40, 0f));
            t.alignment = TextAlignmentOptions.Midline;
            return t;
        }

        /// <summary>Ilerleme cubugu zemini (kit hapi; yoksa gri panel).</summary>
        public static Image BarBack(Transform parent, string name)
        {
            var lib = AssetLibrary.I;
            return lib.kitBarBack != null ? Sliced(parent, name, lib.kitBarBack, Color.white, 2.4f) : Panel(parent, name, Theme.Gray);
        }

        /// <summary>Ilerleme cubugu dolgusu (renge boyanir).</summary>
        public static Image BarFill(Transform parent, string name, Color color)
        {
            var lib = AssetLibrary.I;
            return lib.kitBarFill != null ? Sliced(parent, name, lib.kitBarFill, color, 2.4f) : Panel(parent, name, color);
        }

        /// <summary>Kurdeledeki yaziyi (ve golgesini) degistirir.</summary>
        public static void SetBanner(TextMeshProUGUI bannerText, string text)
        {
            if (bannerText == null) return;
            bannerText.text = text;
            var sh = bannerText.transform.parent.Find("YaziGolgesi");
            if (sh != null) sh.GetComponent<TextMeshProUGUI>().text = text;
        }

        /// <summary>Kirmizi kapat dugmesi (kit).</summary>
        public static Button CloseButton(Transform parent, UnityAction onClose, Vector2 offset)
        {
            var lib = AssetLibrary.I;
            Sprite sp = lib.kitClose != null ? lib.kitClose : lib.closeButton;
            var close = ImageOf(parent, "Kapat", sp, Color.white);
            close.raycastTarget = true;
            Vector2 size = lib.kitClose != null ? new Vector2(58, 29) : new Vector2(52, 52);
            PlaceAt(close.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), offset, size);
            var b = MakeButton(close);
            Bind(b.onClick, onClose);
            return b;
        }

        /// <summary>
        /// Atolye penceresi: karartilmis arka plan, ahsap cerceveli kagit kart, ustte yesil kurdele baslik, sag ustte kapat.
        /// </summary>
        public static GameObject MuseumModal(Transform root, string name, Vector2 size, string title, UnityAction onClose, out RectTransform content)
        {
            var dim = Panel(root, name, new Color(0.02f, 0.06f, 0.05f, 0.93f), false); // dogrusal renk uzayinda ~%75 karartma
            Stretch(dim.rectTransform);
            var card = KitPanel(dim.transform, "Kart", true);
            PlaceAt(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -16), size);
            bool hasTitle = !string.IsNullOrEmpty(title);
            if (hasTitle)
            {
                var t = Banner(card.transform, title, Mathf.Clamp(title.Length * 15f + 150f, 300f, size.x - 120f), 70f, 26f);
                var prt = (RectTransform)t.transform.parent;
                PlaceAt(prt, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0, 6), prt.sizeDelta);
            }
            if (onClose != null) CloseButton(card.transform, onClose, new Vector2(-18, -18));
            content = Rect("Icerik", card.transform);
            Place(content, Vector2.zero, Vector2.one, new Vector2(36, 28), new Vector2(-36, hasTitle ? -46 : -34));
            dim.gameObject.SetActive(false);
            return dim.gameObject;
        }

        /// <summary>Menunun yatay Faber-Castell kalem butonu (uzerine gelince disari kayar).</summary>
        public static Button PencilButton(Transform parent, string text, Color color, Vector2 size, float fontSize, UnityAction onClick)
        {
            var holder = Rect("Kalem_" + Clean(text), parent);
            holder.sizeDelta = size;
            var slide = Rect("Kayan", holder);
            Stretch(slide);
            var body = ImageOf(slide, "Govde", AssetLibrary.I.pencilButtonBody, color, false);
            Stretch(body.rectTransform);
            body.raycastTarget = true;
            // uzun kalemlerde govdenin sag yarisinda buyuk Faber-Castell yazisi var; kisa kalemlerde yazisiz katman
            bool wordmark = size.x >= 300f || AssetLibrary.I.pencilButtonOverlayPlain == null;
            var over = ImageOf(slide, "Ust", wordmark ? AssetLibrary.I.pencilButtonOverlay : AssetLibrary.I.pencilButtonOverlayPlain, Color.white, false);
            Stretch(over.rectTransform);
            float right = wordmark ? size.x * 0.455f : size.x * 0.2f;
            var shadow = Label(slide, text, fontSize, new Color(0f, 0f, 0f, 0.35f), TextAlignmentOptions.MidlineLeft, true);
            shadow.font = TitleFont;
            shadow.name = "YaziGolgesi";
            Place(shadow.rectTransform, Vector2.zero, Vector2.one, new Vector2(size.x * 0.075f + 2, -2), new Vector2(-right + 2, -2));
            var lbl = Label(slide, text, fontSize, Color.white, TextAlignmentOptions.MidlineLeft, true);
            lbl.font = TitleFont;
            lbl.name = "Yazi";
            Place(lbl.rectTransform, Vector2.zero, Vector2.one, new Vector2(size.x * 0.075f, 0), new Vector2(-right, 0));
            foreach (var t in new[] { shadow, lbl })
            {
                t.textWrappingMode = TextWrappingModes.NoWrap;
                t.enableAutoSizing = true;
                t.fontSizeMax = fontSize;
                t.fontSizeMin = fontSize * 0.7f;
            }
            var btn = body.gameObject.AddComponent<Button>();
            btn.targetGraphic = body;
            btn.transition = Selectable.Transition.None;
            var nav = btn.navigation;
            nav.mode = Navigation.Mode.None;
            btn.navigation = nav;
            body.gameObject.AddComponent<ButtonSound>();
            var pb = body.gameObject.AddComponent<PencilHover>();
            pb.slide = slide;
            pb.body = body;
            pb.baseColor = color;
            Bind(btn.onClick, onClick);
            return btn;
        }

        public static Button MakeButton(Image img)
        {
            var btn = img.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            var cb = btn.colors;
            cb.normalColor = Color.white;
            cb.highlightedColor = new Color(0.92f, 0.92f, 0.92f, 1f);
            cb.pressedColor = new Color(0.78f, 0.78f, 0.78f, 1f);
            cb.selectedColor = Color.white;
            cb.disabledColor = new Color(0.75f, 0.75f, 0.75f, 0.5f);
            cb.fadeDuration = 0.06f;
            btn.colors = cb;
            var nav = btn.navigation;
            nav.mode = Navigation.Mode.None;
            btn.navigation = nav;
            img.gameObject.AddComponent<ButtonSound>();
            return btn;
        }

        /// <summary>Kit butonu (krem, ahsap kenarli; renk carpimla boyar). Kit yoksa yuvarlak panel.</summary>
        public static Image ButtonBack(Transform parent, string name, Color bg)
        {
            var lib = AssetLibrary.I;
            if (lib.kitButton == null) return Panel(parent, name, bg);
            var img = Sliced(parent, name, lib.kitButton, bg, 2f);
            return img;
        }

        public static Button Button(Transform parent, string text, Color bg, Color fg, float fontSize, UnityAction onClick, bool bold = true)
        {
            var img = ButtonBack(parent, "Buton_" + Clean(text), bg);
            var btn = MakeButton(img);
            var lbl = Label(img.transform, text, fontSize, fg, TextAlignmentOptions.Center, bold);
            Stretch(lbl.rectTransform);
            lbl.margin = new Vector4(6, 2, 6, 2);
            Bind(btn.onClick, onClick);
            return btn;
        }

        /// <summary>Simgeli buton: ustte simge, altta (istege bagli) kisa yazi.</summary>
        public static Button IconButton(Transform parent, Sprite icon, string label, Color bg, Color fg, UnityAction onClick, float iconSize = 30f)
        {
            var img = ButtonBack(parent, "Ikon_" + Clean(label ?? (icon != null ? icon.name : "")), bg);
            var btn = MakeButton(img);
            var ic = ImageOf(img.transform, "Simge", icon, fg);
            bool hasLabel = !string.IsNullOrEmpty(label);
            if (hasLabel)
            {
                PlaceAt(ic.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -6), new Vector2(iconSize, iconSize));
                var l = Label(img.transform, label, 11, fg, TextAlignmentOptions.Bottom, true);
                Place(l.rectTransform, Vector2.zero, Vector2.one, new Vector2(2, 4), new Vector2(-2, -4));
                l.lineSpacing = -14;
            }
            else
            {
                PlaceAt(ic.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(iconSize, iconSize));
            }
            Bind(btn.onClick, onClick);
            return btn;
        }

        public static Button IconButton(Transform parent, string icon, string label, Color bg, Color fg, UnityAction onClick, float iconSize = 30f)
        {
            return IconButton(parent, GameAssets.Icon(icon), label, bg, fg, onClick, iconSize);
        }

        /// <summary>Nesne adlari icin Turkce karakterleri ve bosluklari sadelestirir.</summary>
        public static string Clean(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var sb = new System.Text.StringBuilder();
            foreach (char ch in s)
            {
                char c = ch;
                switch (c)
                {
                    case 'ç': c = 'c'; break;
                    case 'Ç': c = 'C'; break;
                    case 'ğ': c = 'g'; break;
                    case 'Ğ': c = 'G'; break;
                    case 'ı': c = 'i'; break;
                    case 'İ': c = 'I'; break;
                    case 'ö': c = 'o'; break;
                    case 'Ö': c = 'O'; break;
                    case 'ş': c = 's'; break;
                    case 'Ş': c = 'S'; break;
                    case 'ü': c = 'u'; break;
                    case 'Ü': c = 'U'; break;
                }
                if (char.IsLetterOrDigit(c)) sb.Append(c);
                if (sb.Length >= 24) break;
            }
            return sb.ToString();
        }

        public static TextMeshProUGUI ButtonLabel(Button b)
        {
            return b.GetComponentInChildren<TextMeshProUGUI>(true);
        }

        public static Slider Slider(Transform parent, float min, float max, float value, UnityAction<float> onChange,
            bool withFill = true, Image customBackground = null)
        {
            var root = Rect("Kaydirici", parent);
            var slider = root.gameObject.AddComponent<Slider>();

            var lib = AssetLibrary.I;
            bool kit = lib.kitBarBack != null;
            Image bg = customBackground;
            if (bg == null) bg = kit ? Sliced(root, "Arka", lib.kitBarBack, Color.white, 2.4f) : Panel(root, "Arka", new Color(0.85f, 0.83f, 0.8f, 1f));
            else bg.transform.SetParent(root, false);
            Place(bg.rectTransform, new Vector2(0, 0.22f), new Vector2(1, 0.78f), Vector2.zero, Vector2.zero);

            if (withFill)
            {
                var fillArea = Rect("DolguAlani", root);
                Place(fillArea, new Vector2(0, 0.22f), new Vector2(1, 0.78f), Vector2.zero, Vector2.zero);
                var fill = kit && lib.kitBarFill != null ? Sliced(fillArea, "Dolgu", lib.kitBarFill, Theme.GreenLight, 2.4f) : Panel(fillArea, "Dolgu", Theme.GreenLight);
                Place(fill.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
                slider.fillRect = fill.rectTransform;
            }

            var handleArea = Rect("TutamakAlani", root);
            Place(handleArea, Vector2.zero, Vector2.one, new Vector2(14, 0), new Vector2(-14, 0));
            Image handle;
            if (lib.kitKnob != null)
            {
                handle = ImageOf(handleArea, "Tutamak", lib.kitKnob, Color.white);
                handle.raycastTarget = true;
                handle.rectTransform.anchorMin = new Vector2(0, 0);
                handle.rectTransform.anchorMax = new Vector2(0, 1);
                handle.rectTransform.sizeDelta = new Vector2(26, 8);
            }
            else
            {
                handle = CircleImage(handleArea, "Tutamak", Color.white, 28);
                handle.rectTransform.anchorMin = new Vector2(0, 0);
                handle.rectTransform.anchorMax = new Vector2(0, 1);
                handle.rectTransform.sizeDelta = new Vector2(28, 0);
                var shadow = handle.gameObject.AddComponent<Outline>();
                shadow.effectColor = new Color(0, 0, 0, 0.45f);
                shadow.effectDistance = new Vector2(1.5f, -1.5f);
            }

            slider.handleRect = handle.rectTransform;
            slider.targetGraphic = handle;
            slider.direction = UnityEngine.UI.Slider.Direction.LeftToRight;
            slider.minValue = min;
            slider.maxValue = max;
            slider.value = value;
            var nav = slider.navigation;
            nav.mode = Navigation.Mode.None;
            slider.navigation = nav;
            BindFloat(slider.onValueChanged, onChange);
            return slider;
        }

        public static TMP_InputField InputField(Transform parent, string placeholder, float fontSize)
        {
            var bg = Panel(parent, "Giris", Color.white);
            var o = bg.gameObject.AddComponent<Outline>();
            o.effectColor = new Color(0, 0, 0, 0.25f);
            o.effectDistance = new Vector2(1.5f, -1.5f);
            var input = bg.gameObject.AddComponent<TMP_InputField>();

            var area = Rect("Alan", bg.transform);
            Place(area, Vector2.zero, Vector2.one, new Vector2(16, 6), new Vector2(-16, -6));
            area.gameObject.AddComponent<RectMask2D>();

            var ph = Label(area, placeholder, fontSize, Theme.InkSoft, TextAlignmentOptions.MidlineLeft);
            Stretch(ph.rectTransform);
            ph.textWrappingMode = TextWrappingModes.NoWrap;
            var txt = Label(area, "", fontSize, Theme.Ink, TextAlignmentOptions.MidlineLeft, true);
            Stretch(txt.rectTransform);
            txt.textWrappingMode = TextWrappingModes.NoWrap;
            txt.richText = false;

            input.textViewport = area;
            input.textComponent = txt;
            input.placeholder = ph;
            input.fontAsset = HeavyFont;
            input.pointSize = fontSize;
            input.characterLimit = 14;
            input.lineType = TMP_InputField.LineType.SingleLine;
            return input;
        }

        public static VerticalLayoutGroup VLayout(GameObject go, int padding, float spacing)
        {
            var v = go.AddComponent<VerticalLayoutGroup>();
            v.padding = new RectOffset(padding, padding, padding, padding);
            v.spacing = spacing;
            v.childAlignment = TextAnchor.UpperCenter;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            return v;
        }

        public static HorizontalLayoutGroup HLayout(GameObject go, int padding, float spacing)
        {
            var h = go.AddComponent<HorizontalLayoutGroup>();
            h.padding = new RectOffset(padding, padding, padding, padding);
            h.spacing = spacing;
            h.childAlignment = TextAnchor.MiddleCenter;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = false;
            h.childForceExpandHeight = false;
            return h;
        }

        public static LayoutElement Size(Component c, float w, float h, float flexW = -1, float flexH = -1)
        {
            var le = c.GetComponent<LayoutElement>();
            if (le == null) le = c.gameObject.AddComponent<LayoutElement>();
            if (w >= 0) { le.preferredWidth = w; le.minWidth = w; }
            if (h >= 0) { le.preferredHeight = h; le.minHeight = h; }
            le.flexibleWidth = flexW;
            le.flexibleHeight = flexH;
            return le;
        }

        /// <summary>Karartilmis arka plan + ortada altin cerceveli kagit kart. Kart kapali baslar.</summary>
        public static GameObject Modal(Transform root, string name, Vector2 size, out RectTransform card)
        {
            var dim = Panel(root, name, new Color(0.02f, 0.06f, 0.05f, 0.9f), false);
            Stretch(dim.rectTransform);
            Image c;
            if (AssetLibrary.I.kitPanelFancy != null || AssetLibrary.I.panel != null)
            {
                bool kit = AssetLibrary.I.kitPanelFancy != null;
                var frame = kit ? KitPanel(dim.transform, "Kart", true) : Sliced(dim.transform, "Kart", AssetLibrary.I.panel, Color.white, 2f);
                PlaceAt(frame.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, size + new Vector2(36, 36));
                if (!kit) Shadow(frame, 8f, 0.45f);
                var inner = Rect("Ic", frame.transform);
                Place(inner, Vector2.zero, Vector2.one, new Vector2(18, 18), new Vector2(-18, -18));
                card = inner;
            }
            else
            {
                c = Panel(dim.transform, "Kart", Theme.Cream);
                PlaceAt(c.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, size);
                Shadow(c, 5f, 0.25f);
                card = c.rectTransform;
            }
            dim.gameObject.SetActive(false);
            return dim.gameObject;
        }

        /// <summary>Logo varsa logo, yoksa marka adini yazi olarak koyar.</summary>
        public static Graphic Logo(Transform parent, float height)
        {
            Sprite s = GameAssets.Logo;
            if (s != null)
            {
                var img = ImageOf(parent, "Logo", s, Color.white);
                Size(img, -1, height);
                return img;
            }
            var l = Label(parent, "FABER-CASTELL", height * 0.55f, Theme.Green, TextAlignmentOptions.Center, true);
            l.characterSpacing = 6;
            Size(l, -1, height);
            return l;
        }
    }
}
