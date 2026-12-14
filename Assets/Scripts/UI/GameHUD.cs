using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Renkalemun
{
    public struct ScoreBreakdown
    {
        public int camoPoints;
        public int levelBonus;
        public int timeBonus;
        public int detailBonus;
        public int total;
    }

    /// <summary>Sonuc ekranina giden tum bilgiler.</summary>
    public class ResultView
    {
        public CamoResult camo;
        public ScoreBreakdown score;
        public bool passed;
        public int stars;
        public LevelData level;
        public bool hasNext;
        public bool isLast;
        public bool newRecord;
        public bool questDone;
        public int questCount;
        public List<BadgeDef> badges = new List<BadgeDef>();
    }

    [Serializable]
    public class ToolButtonView
    {
        public PaintTool tool;
        public Image background;
        public Image icon;
        public TextMeshProUGUI label;
    }

    [Serializable]
    public class TrayRowView
    {
        public PaintTool tool;
        public GameObject root;
        public List<RectTransform> items = new List<RectTransform>();
        public List<Image> bodies = new List<Image>();
        public Image customIcon;
    }

    [Serializable]
    public class PoseButtonView
    {
        public Image background;
        public TextMeshProUGUI label;
    }

    [Serializable]
    public class MetricView
    {
        public RectTransform fill;
        public Image fillImage;
        public TextMeshProUGUI value;
    }

    [Serializable]
    public class RegionChipView
    {
        public Image background;
        public TextMeshProUGUI label;
    }

    /// <summary>
    /// Oyun sahnesinin arayuzu. Tum parcalar sahnede (Hierarchy > OyunArayuzu) durur; bu bilesen onlari gunceller.
    /// Arayuzu sifirdan kurmak icin: Renkalemun menusu > Sahneleri Kur.
    /// </summary>
    public class GameHUD : MonoBehaviour
    {
        public const int CustomPencil = 18;
        const float TopH = 64f, LeftW = 92f, RightW = 222f, TrayTop = 168f, ItemTop = -14f, ItemRaise = 18f, ItemGap = 8f;

        [SerializeField] GameplayController gc;

        [Header("Alanlar")]
        [SerializeField] RectTransform playArea;
        [SerializeField] RectTransform resultPlayArea;

        [Header("Ust cubuk")]
        [SerializeField] GameObject topBar;
        [SerializeField] TextMeshProUGUI levelTitle;
        [SerializeField] TextMeshProUGUI timerText;
        [SerializeField] Image timerBg;
        [SerializeField] TextMeshProUGUI targetText;

        [Header("Sol arac cubugu")]
        [SerializeField] GameObject leftPanel;
        [SerializeField] List<ToolButtonView> toolButtons = new List<ToolButtonView>();
        [SerializeField] Button undoButton;
        [SerializeField] Button redoButton;
        [SerializeField] Image detailsIcon;
        [SerializeField] TextMeshProUGUI detailsLabel;

        [Header("Sag panel")]
        [SerializeField] GameObject rightPanel;
        [SerializeField] GameObject placementGroup;
        [SerializeField] GameObject paintGroup;
        [SerializeField] GameObject startButton;
        [SerializeField] GameObject readyButton;
        [SerializeField] Image brushToolIcon;
        [SerializeField] TextMeshProUGUI brushToolName;
        [SerializeField] TextMeshProUGUI brushToolDesc;
        [SerializeField] RawImage previewImage;
        [SerializeField] Slider sizeSlider;
        [SerializeField] Slider opacitySlider;
        [SerializeField] Slider toneSlider;
        [SerializeField] Image toneBackground;
        [SerializeField] TextMeshProUGUI sizeValue;
        [SerializeField] TextMeshProUGUI opacityValue;
        [SerializeField] TextMeshProUGUI toneValue;
        [SerializeField] TextMeshProUGUI zoomValue;

        [Header("Kalem kutusu")]
        [SerializeField] GameObject trayPanel;
        [SerializeField] List<TrayRowView> trayRows = new List<TrayRowView>();
        [SerializeField] Image currentSwatch;
        [SerializeField] TextMeshProUGUI colorName;
        [SerializeField] TextMeshProUGUI trayTitle;

        [Header("Poz secimi")]
        [SerializeField] GameObject placementBar;
        [SerializeField] List<PoseButtonView> poseButtons = new List<PoseButtonView>();

        [Header("Giris paneli")]
        [SerializeField] GameObject introPanel;
        [SerializeField] TextMeshProUGUI introTitle;
        [SerializeField] TextMeshProUGUI introSub;
        [SerializeField] TextMeshProUGUI introBody;
        [SerializeField] TextMeshProUGUI introInfo;
        [SerializeField] RawImage introThumb;
        [SerializeField] AspectRatioFitter introThumbFit;

        [Header("Duraklatma paneli")]
        [SerializeField] GameObject pausePanel;
        [SerializeField] TextMeshProUGUI pauseMusic;
        [SerializeField] TextMeshProUGUI pauseSfx;

        [Header("Degerlendirme")]
        [SerializeField] GameObject evalBanner;
        [SerializeField] TextMeshProUGUI evalText;

        [Header("Sonuc paneli")]
        [SerializeField] GameObject resultPanel;
        [SerializeField] TextMeshProUGUI resTitle;
        [SerializeField] Image resTitleBanner;
        [SerializeField] TextMeshProUGUI resBilge;
        [SerializeField] TextMeshProUGUI resPercent;
        [SerializeField] RectTransform resFill;
        [SerializeField] Image resFillImg;
        [SerializeField] RectTransform resMarker;
        [SerializeField] Image[] resStars = new Image[3];
        [SerializeField] MetricView metricColor;
        [SerializeField] MetricView metricTexture;
        [SerializeField] MetricView metricDistance;
        [SerializeField] MetricView metricEdge;
        [SerializeField] List<RegionChipView> regionChips = new List<RegionChipView>();
        [SerializeField] TextMeshProUGUI heatmapLabel;
        [SerializeField] TextMeshProUGUI unpaintedText;
        [SerializeField] TextMeshProUGUI resBreakdown;
        [SerializeField] RectTransform resBadgeRow;
        [SerializeField] TextMeshProUGUI resExtra;
        [SerializeField] GameObject resPrimaryRow;
        [SerializeField] GameObject resSecondaryRow;
        [SerializeField] Button resNext;
        [SerializeField] Button resEnding;
        [SerializeField] Button resRetry;
        [SerializeField] Button resReplay;
        [SerializeField] Button resMenu;

        [Header("Rozet kutlamasi")]
        [SerializeField] GameObject badgePopup;
        [SerializeField] RectTransform badgePopupCard;
        [SerializeField] RectTransform badgePopupRays;
        [SerializeField] Image badgePopupIcon;
        [SerializeField] TextMeshProUGUI badgePopupName;
        [SerializeField] TextMeshProUGUI badgePopupDesc;
        [SerializeField] TextMeshProUGUI badgePopupCounter;
        [Tooltip("Rozet kutlamasi kendiliginden kac saniye sonra kapansin")]
        public float badgePopupSeconds = 2.3f;

        [Header("Bildirim")]
        [SerializeField] CanvasGroup toastGroup;
        [SerializeField] TextMeshProUGUI toastText;

        RectTransform root;
        Texture2D previewTex, toneTex;
        float[] previewDist;
        bool ready;
        PaintTool shownTool = PaintTool.KeceliKalem;
        Color32 shownColor = new Color32(255, 255, 255, 255);
        float shownSize = 12f, shownOpacity = 1f;
        int selectedPencil = -1;
        PaintTool shownTray = PaintTool.KuruBoya;
        Coroutine toastRoutine, evalRoutine;
        bool badgeSkip;

        public RectTransform Root
        {
            get
            {
                if (root == null) root = (RectTransform)transform;
                return root;
            }
        }

        // ================================================================== calisma zamani

        /// <summary>Oyun baslarken cagrilir: calisma dokularini olusturur, panelleri baslangic durumuna getirir.</summary>
        public void Init(GameplayController controller)
        {
            gc = controller;
            if (ready) return;
            ready = true;
            root = (RectTransform)transform;

            previewTex = new Texture2D(196, 64, TextureFormat.RGBA32, false);
            previewTex.wrapMode = TextureWrapMode.Clamp;
            previewTex.filterMode = FilterMode.Bilinear;
            previewImage.texture = previewTex;
            previewImage.color = Color.white;
            BuildPreviewField();

            toneTex = new Texture2D(3, 1, TextureFormat.RGBA32, false);
            toneTex.wrapMode = TextureWrapMode.Clamp;
            toneTex.filterMode = FilterMode.Bilinear;
            toneBackground.sprite = Sprite.Create(toneTex, new Rect(0, 0, 3, 1), new Vector2(0.5f, 0.5f), 100f);
            toneBackground.type = Image.Type.Simple;

            if (toastGroup != null) toastGroup.alpha = 0f;
            introPanel.SetActive(false);
            pausePanel.SetActive(false);
            resultPanel.SetActive(false);
            evalBanner.SetActive(false);
            if (badgePopup != null) badgePopup.SetActive(false);
        }

        /// <summary>Sahnede arayuz yoksa (eski sahne) oyun sirasinda kurar.</summary>
        public static GameHUD CreateRuntime(GameplayController controller)
        {
            var canvas = UIFactory.CreateCanvas("OyunArayuzu", 10);
            var hud = canvas.gameObject.AddComponent<GameHUD>();
            hud.Build(controller);
            return hud;
        }

        // ================================================================== kurulum (editorde Renkalemun menusunden)

        /// <summary>Tum arayuzu bu Canvas'in altina kurar ve baglantilari yapar.</summary>
        public void Build(GameplayController controller)
        {
            gc = controller;
            root = (RectTransform)transform;
            for (int i = root.childCount - 1; i >= 0; i--) DestroyImmediate(root.GetChild(i).gameObject);
            toolButtons.Clear();
            trayRows.Clear();
            poseButtons.Clear();
            regionChips.Clear();

            playArea = UIFactory.Place(UIFactory.Rect("OyunAlani", root), Vector2.zero, Vector2.one,
                new Vector2(LeftW + 18f, TrayTop + 8f), new Vector2(-(RightW + 18f), -(TopH + 8f)));
            resultPlayArea = UIFactory.Place(UIFactory.Rect("SonucOyunAlani", root), Vector2.zero, Vector2.one,
                new Vector2(20, 20), new Vector2(-456, -72));

            BuildTopBar();
            BuildToolbar();
            BuildRightPanel();
            BuildTray();
            BuildPlacement();
            BuildEvalBanner();
            BuildResult();
            BuildBadgePopup();
            BuildIntro();
            BuildPause();
            BuildToast();
        }

        void BuildTopBar()
        {
            var bar = UIFactory.Panel(root, "UstCubuk", Theme.Green, false);
            UIFactory.Place(bar.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -TopH), Vector2.zero);
            topBar = bar.gameObject;
            var trim = UIFactory.Panel(bar.transform, "AltinSerit", Theme.Yellow, false);
            UIFactory.Place(trim.rectTransform, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 3));

            var logo = UIFactory.ImageOf(bar.transform, "Logo", GameAssets.LogoWhite, Color.white);
            UIFactory.PlaceAt(logo.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(14, 1), new Vector2(150, 48));

            levelTitle = UIFactory.Label(bar.transform, "Bölüm 1: Renkli Köy", 22, Color.white, TextAlignmentOptions.MidlineLeft, true);
            levelTitle.name = "BolumAdi";
            UIFactory.Place(levelTitle.rectTransform, Vector2.zero, new Vector2(0.43f, 1f), new Vector2(178, 0), Vector2.zero);
            levelTitle.enableAutoSizing = true;
            levelTitle.fontSizeMin = 15f;
            levelTitle.fontSizeMax = 22f;
            levelTitle.textWrappingMode = TextWrappingModes.NoWrap;
            levelTitle.overflowMode = TextOverflowModes.Ellipsis;

            timerBg = UIFactory.ButtonBack(bar.transform, "Sure", Theme.Paper);
            timerBg.raycastTarget = false;
            UIFactory.PlaceAt(timerBg.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 1), new Vector2(150, 46));
            timerText = UIFactory.Label(timerBg.transform, "--:--", 30, Theme.Ink, TextAlignmentOptions.Center, true);
            UIFactory.Stretch(timerText.rectTransform);

            targetText = UIFactory.Label(bar.transform, "Hedef: %60", 19, Color.white, TextAlignmentOptions.MidlineLeft);
            targetText.name = "Hedef";
            UIFactory.PlaceAt(targetText.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 0.5f), new Vector2(92, 1), new Vector2(260, 40));

            var pause = UIFactory.Button(bar.transform, "Duraklat", Theme.Cream, Theme.Green, 19, gc.TogglePause);
            UIFactory.PlaceAt((RectTransform)pause.transform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-14, 1), new Vector2(124, 42));
        }

        void BuildToolbar()
        {
            var p = UIFactory.KitPanel(root, "AracCubugu");
            UIFactory.Place(p.rectTransform, Vector2.zero, new Vector2(0, 1), new Vector2(6, TrayTop + 6f), new Vector2(10 + LeftW, -(TopH + 6f)));
            leftPanel = p.gameObject;
            UIFactory.VLayout(p.gameObject, 12, 5);

            int k = 1;
            foreach (PaintTool t in ToolInfo.All)
            {
                var cfg = ToolInfo.Config(t);
                var b = UIFactory.IconButton(p.transform, cfg.icon, cfg.displayName, Color.white, Theme.Ink, null, 26f);
                b.name = "Arac_" + UIFactory.Clean(cfg.displayName);
                UIFactory.BindInt(b.onClick, gc.SelectToolIndex, ToolInfo.Index(t));
                UIFactory.Size(b, -1, 52);
                var view = new ToolButtonView
                {
                    tool = t,
                    background = b.GetComponent<Image>(),
                    icon = b.transform.Find("Simge").GetComponent<Image>(),
                    label = UIFactory.ButtonLabel(b)
                };
                view.label.textWrappingMode = TextWrappingModes.NoWrap;
                view.label.fontSize = 10.5f;
                var key = UIFactory.Label(b.transform, k.ToString(), 10, Theme.InkSoft, TextAlignmentOptions.TopLeft, true);
                key.name = "Kisayol";
                UIFactory.Place(key.rectTransform, Vector2.zero, Vector2.one, new Vector2(6, 4), new Vector2(-4, -4));
                toolButtons.Add(view);
                k++;
            }

            var sep = UIFactory.Panel(p.transform, "Ayrac", Theme.Gray, false);
            UIFactory.Size(sep, -1, 2);

            var row = UIFactory.Rect("GeriIleri", p.transform);
            var hl = UIFactory.HLayout(row.gameObject, 0, 6);
            hl.childForceExpandWidth = true;
            UIFactory.Size(row, -1, 38);
            undoButton = UIFactory.IconButton(row, "undo", null, Color.white, Theme.Ink, gc.UndoStroke, 24f);
            undoButton.name = "GeriAl";
            UIFactory.Size(undoButton, -1, 38, 1);
            redoButton = UIFactory.IconButton(row, "redo", null, Color.white, Theme.Ink, gc.RedoStroke, 24f);
            redoButton.name = "IleriAl";
            UIFactory.Size(redoButton, -1, 38, 1);

            var det = UIFactory.IconButton(p.transform, "eye", "Çizgiler", Color.white, Theme.Ink, gc.ToggleDetails, 24f);
            det.name = "Cizgiler";
            UIFactory.Size(det, -1, 48);
            detailsIcon = det.transform.Find("Simge").GetComponent<Image>();
            detailsLabel = UIFactory.ButtonLabel(det);

            var spacer = UIFactory.Rect("Bosluk", p.transform);
            UIFactory.Size(spacer, -1, 0, -1, 1);
        }

        void BuildRightPanel()
        {
            var p = UIFactory.KitPanel(root, "SagPanel");
            UIFactory.Place(p.rectTransform, new Vector2(1, 0), new Vector2(1, 1), new Vector2(-(RightW + 10f), TrayTop + 6f), new Vector2(-6, -(TopH + 6f)));
            UIFactory.GridPaper(p.transform, 12f, 0.35f);
            rightPanel = p.gameObject;
            UIFactory.VLayout(p.gameObject, 14, 6);

            BuildPlacementGroup(p.transform);
            BuildBrushGroup(p.transform);

            var zoomHead = UIFactory.Rect("BuyutecBaslik", p.transform);
            UIFactory.Size(zoomHead, -1, 18);
            var zl = UIFactory.Label(zoomHead, "Büyüteç", 14, Theme.Green, TextAlignmentOptions.MidlineLeft, true);
            UIFactory.Stretch(zl.rectTransform);
            zoomValue = UIFactory.Label(zoomHead, "x1.0", 14, Theme.InkSoft, TextAlignmentOptions.MidlineRight, true);
            zoomValue.name = "YakinlikDegeri";
            UIFactory.Stretch(zoomValue.rectTransform);

            var zr = UIFactory.Rect("BuyutecSatiri", p.transform);
            var zh = UIFactory.HLayout(zr.gameObject, 0, 6);
            zh.childForceExpandWidth = true;
            UIFactory.Size(zr, -1, 40);
            UIFactory.Size(UIFactory.IconButton(zr, "zoomin", null, Color.white, Theme.Ink, gc.ZoomIn, 26f), -1, 40, 1).name = "Yakinlas";
            UIFactory.Size(UIFactory.IconButton(zr, "zoomout", null, Color.white, Theme.Ink, gc.ZoomOut, 26f), -1, 40, 1).name = "Uzaklas";
            UIFactory.Size(UIFactory.IconButton(zr, "fit", null, Color.white, Theme.Ink, gc.ZoomReset, 26f), -1, 40, 1).name = "TamaminiGor";

            var spacer = UIFactory.Rect("Bosluk", p.transform);
            UIFactory.Size(spacer, -1, 0, -1, 1);

            // Faber-Castell kalem butonlari (menudeki gibi)
            var start = UIFactory.PencilButton(p.transform, "Boyamaya Başla", Theme.Hex("1E8A4C"), new Vector2(206, 58), 18, gc.StartPainting);
            startButton = start.transform.parent.parent.gameObject;
            UIFactory.Size(startButton.transform, -1, 58);
            start.GetComponent<PencilHover>().slideAmount = 8f;

            var ready = UIFactory.PencilButton(p.transform, "Hazırım!", Theme.Hex("E8741E"), new Vector2(206, 62), 27, gc.Ready);
            readyButton = ready.transform.parent.parent.gameObject;
            UIFactory.Size(readyButton.transform, -1, 62);
            ready.GetComponent<PencilHover>().slideAmount = 8f;
        }

        void BuildPlacementGroup(Transform parent)
        {
            var g = UIFactory.Rect("SaklanGrubu", parent);
            UIFactory.VLayout(g.gameObject, 0, 6);
            placementGroup = g.gameObject;

            UIFactory.Size(UIFactory.Label(g, "Saklan", 22, Theme.Green, TextAlignmentOptions.MidlineLeft, true), -1, 28);
            UIFactory.Size(UIFactory.Label(g, "Renk'i tabloda saklanacağın yere sürükle, poz seç ve döndür.", 13, Theme.Ink, TextAlignmentOptions.TopLeft), -1, 50);

            UIFactory.Size(UIFactory.Label(g, "Döndür", 14, Theme.Green, TextAlignmentOptions.MidlineLeft, true), -1, 18);
            var row = UIFactory.Rect("DondurSatiri", g);
            var hl = UIFactory.HLayout(row.gameObject, 0, 6);
            hl.childForceExpandWidth = true;
            UIFactory.Size(row, -1, 58);
            UIFactory.Size(UIFactory.IconButton(row, "rotl", "Sola", Color.white, Theme.Ink, gc.RotateLeft, 26f), -1, 58, 1);
            UIFactory.Size(UIFactory.IconButton(row, "rotr", "Sağa", Color.white, Theme.Ink, gc.RotateRight, 26f), -1, 58, 1);
            UIFactory.Size(UIFactory.IconButton(row, "flip", "Aynala", Color.white, Theme.Ink, gc.Flip, 26f), -1, 58, 1);

            var help = UIFactory.Label(g, "Q / E: döndür   F: aynala\n1-6: poz   Tekerlek: yakınlaş\nSağ tık + sürükle: kaydır", 12, Theme.InkSoft, TextAlignmentOptions.TopLeft);
            help.name = "Kisayollar";
            UIFactory.Size(help, -1, 52);
        }

        void BuildBrushGroup(Transform parent)
        {
            var g = UIFactory.Rect("FircaGrubu", parent);
            UIFactory.VLayout(g.gameObject, 0, 5);
            paintGroup = g.gameObject;

            var head = UIFactory.Rect("FircaBaslik", g);
            var hh = UIFactory.HLayout(head.gameObject, 0, 8);
            hh.childAlignment = TextAnchor.MiddleLeft;
            UIFactory.Size(head, -1, 30);
            var start = ToolInfo.Config(PaintTool.KeceliKalem);
            brushToolIcon = UIFactory.ImageOf(head, "Simge", start.icon, Theme.Green);
            UIFactory.Size(brushToolIcon, 28, 28);
            brushToolName = UIFactory.Label(head, start.displayName, 20, Theme.Green, TextAlignmentOptions.MidlineLeft, true);
            brushToolName.name = "AracAdi";
            brushToolName.textWrappingMode = TextWrappingModes.NoWrap;
            UIFactory.Size(brushToolName, -1, 30, 1);

            var pf = UIFactory.Panel(g, "Onizleme", Theme.Hex("D8CFC0"));
            UIFactory.Size(pf, -1, 70);
            var paper = UIFactory.Rect("Kagit", pf.transform);
            previewImage = paper.gameObject.AddComponent<RawImage>();
            previewImage.color = Theme.Hex("FBF9F4");
            UIFactory.Place(previewImage.rectTransform, Vector2.zero, Vector2.one, new Vector2(3, 3), new Vector2(-3, -3));
            previewImage.raycastTarget = false;

            brushToolDesc = UIFactory.Label(g, start.description, 12, Theme.InkSoft, TextAlignmentOptions.TopLeft);
            brushToolDesc.name = "AracAciklamasi";
            UIFactory.Size(brushToolDesc, -1, 32);

            sizeSlider = SliderBlock(g, "Kalınlık", ToolInfo.MinSize, ToolInfo.MaxSize, start.defaultSize, gc.SetBrushSize, out sizeValue, null);
            opacitySlider = SliderBlock(g, "Koyuluk", 0.1f, 1f, start.defaultOpacity, gc.SetBrushOpacity, out opacityValue, null);
            toneBackground = UIFactory.Panel(g, "TonGradyani", Color.white, false);
            toneSlider = SliderBlock(g, "Ton", -0.8f, 0.8f, 0f, gc.SetTone, out toneValue, toneBackground);
        }

        Slider SliderBlock(Transform parent, string title, float min, float max, float value, UnityEngine.Events.UnityAction<float> onChange,
            out TextMeshProUGUI valueLabel, Image customBg)
        {
            var b = UIFactory.Rect("Ayar_" + UIFactory.Clean(title), parent);
            UIFactory.VLayout(b.gameObject, 0, 1);
            UIFactory.Size(b, -1, 47);
            var head = UIFactory.Rect("Baslik", b);
            UIFactory.Size(head, -1, 18);
            var l = UIFactory.Label(head, title, 14, Theme.Ink, TextAlignmentOptions.MidlineLeft, true);
            UIFactory.Stretch(l.rectTransform);
            valueLabel = UIFactory.Label(head, "", 13, Theme.InkSoft, TextAlignmentOptions.MidlineRight, true);
            valueLabel.name = "Deger";
            UIFactory.Stretch(valueLabel.rectTransform);
            var s = UIFactory.Slider(b, min, max, value, onChange, customBg == null, customBg);
            UIFactory.Size(s, -1, 28);
            return s;
        }

        void BuildTray()
        {
            var tray = UIFactory.Rect("KalemKutusu", root);
            UIFactory.Place(tray, Vector2.zero, new Vector2(1, 0), new Vector2(8, -24), new Vector2(-8, TrayTop));
            trayPanel = tray.gameObject;

            var back = UIFactory.Panel(tray, "Kece", Theme.Hex("0A5C3F"));
            UIFactory.Stretch(back.rectTransform);
            UIFactory.Shadow(back, 3f, 0.25f);
            var inner = UIFactory.Panel(back.transform, "IcGolge", new Color(0f, 0f, 0f, 0.18f));
            UIFactory.Place(inner.rectTransform, Vector2.zero, Vector2.one, new Vector2(8, 8), new Vector2(-8, -8));

            // Sol: secili renk
            var info = UIFactory.Rect("SeciliRenk", tray);
            UIFactory.PlaceAt(info, new Vector2(0, 1), new Vector2(0, 1), new Vector2(18, -22), new Vector2(196, 96));
            var ring = UIFactory.CircleImage(info, "Halka", Theme.Yellow, 64);
            UIFactory.PlaceAt(ring.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), Vector2.zero, new Vector2(64, 64));
            ring.raycastTarget = false;
            currentSwatch = UIFactory.CircleImage(ring.transform, "Renk", Palette.Get(13), 56);
            UIFactory.Place(currentSwatch.rectTransform, Vector2.zero, Vector2.one, new Vector2(4, 4), new Vector2(-4, -4));
            currentSwatch.raycastTarget = false;
            var small = UIFactory.Label(info, "Seçili kalem", 12, new Color(1f, 1f, 1f, 0.7f), TextAlignmentOptions.BottomLeft, true);
            UIFactory.Place(small.rectTransform, new Vector2(0, 0.5f), new Vector2(1, 1), new Vector2(76, 2), Vector2.zero);
            colorName = UIFactory.Label(info, Palette.Name(13), 19, Color.white, TextAlignmentOptions.TopLeft, true);
            colorName.name = "RenkAdi";
            UIFactory.Place(colorName.rectTransform, Vector2.zero, new Vector2(1, 0.5f), new Vector2(76, 0), new Vector2(0, -2));
            colorName.textWrappingMode = TextWrappingModes.NoWrap;

            foreach (PaintTool t in ToolInfo.Coloring) BuildTrayRow(tray, t);

            // On kapak: kalemlerin alt kismini ortuyor
            var lip = UIFactory.Panel(tray, "OnKapak", Theme.Cream);
            UIFactory.Place(lip.rectTransform, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 52));
            UIFactory.Shadow(lip, 2f, 0.3f);
            var gold = UIFactory.Panel(lip.transform, "Altin", Theme.Yellow, false);
            UIFactory.Place(gold.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -3), Vector2.zero);
            // Faber-Castell logosu: kece zeminde beyaz ve iri (kutu kapagi gibi)
            var logo = UIFactory.ImageOf(tray, "Logo", GameAssets.LogoWhite, Color.white);
            UIFactory.PlaceAt(logo.rectTransform, new Vector2(1, 1), new Vector2(1, 0.5f), new Vector2(-12, -66), new Vector2(96, 31));
            trayTitle = UIFactory.Label(lip.transform, "Keçeli Kalemler", 12, Theme.InkSoft, TextAlignmentOptions.MidlineLeft, true);
            trayTitle.name = "KutuAdi";
            UIFactory.PlaceAt(trayTitle.rectTransform, new Vector2(0, 1), new Vector2(0, 0.5f), new Vector2(18, -15), new Vector2(360, 22));
        }

        void BuildTrayRow(Transform tray, PaintTool tool)
        {
            var cfg = ToolInfo.Config(tool);
            var view = new TrayRowView { tool = tool };
            int count = Palette.Count + 1;
            float w = cfg.trayWidth;
            float aspect = cfg.trayBody != null ? cfg.trayBody.rect.height / cfg.trayBody.rect.width : 5f;
            float h = w * aspect;
            float rowW = count * w + (count - 1) * ItemGap;
            var row = UIFactory.Rect("Kutu_" + UIFactory.Clean(cfg.displayName), tray);
            row.anchorMin = new Vector2(0.5f, 0f);
            row.anchorMax = new Vector2(0.5f, 1f);
            row.pivot = new Vector2(0.5f, 0f);
            row.sizeDelta = new Vector2(rowW, 0f);
            row.anchoredPosition = new Vector2(72f, 0f);
            view.root = row.gameObject;

            for (int i = 0; i < count; i++)
            {
                bool custom = i == CustomPencil;
                var p = UIFactory.Rect(custom ? "Ozel" : UIFactory.Clean(Palette.Name(i)), row);
                p.anchorMin = p.anchorMax = new Vector2(0f, 1f);
                p.pivot = new Vector2(0.5f, 1f);
                p.sizeDelta = new Vector2(w, h);
                p.anchoredPosition = new Vector2(w * 0.5f + i * (w + ItemGap), ItemTop);

                var body = UIFactory.ImageOf(p, "Govde", cfg.trayBody, custom ? Theme.Gray : (Color)Palette.Get(i), false);
                UIFactory.Stretch(body.rectTransform);
                body.raycastTarget = true;
                var over = UIFactory.ImageOf(p, "Ust", cfg.trayOverlay, Color.white, false);
                UIFactory.Stretch(over.rectTransform);

                var btn = body.gameObject.AddComponent<Button>();
                btn.targetGraphic = body;
                btn.transition = Selectable.Transition.None;
                var nav = btn.navigation;
                nav.mode = Navigation.Mode.None;
                btn.navigation = nav;
                UIFactory.BindInt(btn.onClick, gc.PickPencil, i);

                view.items.Add(p);
                view.bodies.Add(body);
            }
            row.gameObject.SetActive(tool == PaintTool.KeceliKalem);
            trayRows.Add(view);
        }

        void BuildPlacement()
        {
            var p = UIFactory.KitPanel(root, "PozSecimi");
            UIFactory.Place(p.rectTransform, Vector2.zero, new Vector2(1, 0), new Vector2(6, 6), new Vector2(-6, TrayTop));
            placementBar = p.gameObject;
            var h = UIFactory.HLayout(p.gameObject, 14, 10);
            h.childAlignment = TextAnchor.MiddleCenter;

            var info = UIFactory.Rect("Bilgi", p.transform);
            UIFactory.Size(info, 240, 120);
            var t1 = UIFactory.Label(info, "Poz Seç", 24, Theme.Green, TextAlignmentOptions.TopLeft, true);
            UIFactory.Place(t1.rectTransform, new Vector2(0, 0.55f), Vector2.one, Vector2.zero, Vector2.zero);
            var t2 = UIFactory.Label(info, "Tablodaki renk bölgelerine en iyi uyan pozu seç. Poz değişince boya sıfırlanır.", 13, Theme.InkSoft, TextAlignmentOptions.TopLeft);
            UIFactory.Place(t2.rectTransform, Vector2.zero, new Vector2(1, 0.6f), Vector2.zero, Vector2.zero);

            for (int i = 0; i < CharacterArt.PoseCount; i++)
            {
                var b = UIFactory.Button(p.transform, CharacterArt.PoseNames[i], Color.white, Theme.Ink, 14, null);
                b.name = "Poz_" + UIFactory.Clean(CharacterArt.PoseNames[i]);
                UIFactory.BindInt(b.onClick, gc.SetPose, i);
                UIFactory.Size(b, 112, 122);
                var lbl = UIFactory.ButtonLabel(b);
                lbl.alignment = TextAlignmentOptions.Bottom;
                lbl.margin = new Vector4(2, 2, 2, 6);
                var thumb = UIFactory.ImageOf(b.transform, "Resim", GameAssets.PoseThumb(i), Color.white);
                UIFactory.PlaceAt(thumb.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -4), new Vector2(92, 92));
                var key = UIFactory.Label(b.transform, (i + 1).ToString(), 11, Theme.InkSoft, TextAlignmentOptions.TopLeft, true);
                key.name = "Kisayol";
                UIFactory.Place(key.rectTransform, Vector2.zero, Vector2.one, new Vector2(7, 4), new Vector2(-4, -5));
                poseButtons.Add(new PoseButtonView { background = b.GetComponent<Image>(), label = lbl });
            }
        }

        void BuildEvalBanner()
        {
            var lib = AssetLibrary.I;
            var b = UIFactory.KitPanel(root, "EbeBakiyor");
            UIFactory.PlaceAt(b.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-200, -82), new Vector2(560, 80));
            b.raycastTarget = false;
            var owlRt = UIFactory.Rect("BilgeArama", b.transform);
            UIFactory.PlaceAt(owlRt, new Vector2(0, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(46, -4), new Vector2(178, 170));
            Image owlGlow = null;
            if (lib.bilgeGlow != null)
            {
                owlGlow = UIFactory.ImageOf(owlRt, "FenerIsigi", lib.bilgeGlow, new Color(1f, 1f, 1f, 0.8f));
                UIFactory.Stretch(owlGlow.rectTransform);
                owlGlow.rectTransform.pivot = new Vector2(262f / 840f, 1f - 557f / 800f);
            }
            var owlImg = UIFactory.ImageOf(owlRt, "Bilge", lib.bilgeSearch != null ? lib.bilgeSearch : GameSettings.I.bilge.portrait, Color.white);
            UIFactory.Stretch(owlImg.rectTransform);
            var owlAnim = owlRt.gameObject.AddComponent<BilgeAnimator>();
            owlAnim.owl = owlImg;
            owlAnim.open = lib.bilgeSearch;
            owlAnim.closed = lib.bilgeSearchBlink;
            owlAnim.glow = owlGlow;
            var bob = owlRt.gameObject.AddComponent<IdleFloat>();
            bob.bobAmount = 3f;
            bob.bobSpeed = 1.8f;
            bob.tiltDegrees = 5f;
            bob.tiltSpeed = 2.2f;
            bob.breathe = 0f;
            evalText = UIFactory.Label(b.transform, "Baykuş Bilge arıyor...", 25, Theme.FcGreen, TextAlignmentOptions.MidlineLeft, true);
            evalText.font = UIFactory.TitleFont;
            evalText.name = "Durum";
            UIFactory.Place(evalText.rectTransform, Vector2.zero, Vector2.one, new Vector2(140, 0), new Vector2(-18, 0));
            evalBanner = b.gameObject;
            evalBanner.SetActive(false);
        }

        void BuildIntro()
        {
            RectTransform card;
            introPanel = UIFactory.Modal(root, "GirisPaneli", new Vector2(820, 470), out card);
            UIFactory.HLayout(card.gameObject, 26, 24).childAlignment = TextAnchor.MiddleCenter;

            // tablo, oranina gore sigdirilir; altin cerceve tablonun etrafini sarar
            var holder = UIFactory.Rect("TabloAlani", card);
            UIFactory.Size(holder, 310, 390);
            var inner = UIFactory.Rect("Ic", holder);
            UIFactory.Place(inner, Vector2.zero, Vector2.one, new Vector2(16, 16), new Vector2(-16, -16));
            var thumbRt = UIFactory.Rect("Tablo", inner);
            introThumb = thumbRt.gameObject.AddComponent<RawImage>();
            introThumb.raycastTarget = false;
            introThumbFit = thumbRt.gameObject.AddComponent<AspectRatioFitter>();
            introThumbFit.aspectMode = AspectRatioFitter.AspectMode.FitInParent;
            var gold = UIFactory.Sliced(thumbRt, "Cerceve", AssetLibrary.I.frameSmall, Color.white, 1.4f);
            UIFactory.Place(gold.rectTransform, Vector2.zero, Vector2.one, new Vector2(-15, -15), new Vector2(15, 15));
            gold.raycastTarget = false;
            UIFactory.Shadow(gold, 6f, 0.4f);

            var col = UIFactory.Rect("Bilgi", card);
            UIFactory.VLayout(col.gameObject, 0, 8).childAlignment = TextAnchor.MiddleCenter;
            UIFactory.Size(col, 440, 400);

            introSub = UIFactory.Label(col, "Bölüm 1 / 10", 19, Theme.Orange, TextAlignmentOptions.Center, true);
            introSub.name = "BolumNo";
            UIFactory.Size(introSub, -1, 26);
            introTitle = UIFactory.Display(col, "Bölüm adı", 34, Theme.Hex("0B5C40"));
            introTitle.name = "Baslik";
            UIFactory.Size(introTitle, -1, 86);
            introBody = UIFactory.Label(col, "", 18, Theme.Ink, TextAlignmentOptions.Center);
            introBody.name = "Aciklama";
            UIFactory.Size(introBody, -1, 150, -1, 1);
            introInfo = UIFactory.Label(col, "", 19, Theme.Ink, TextAlignmentOptions.Center, true);
            introInfo.name = "SureVeHedef";
            UIFactory.Size(introInfo, -1, 52);
            var b = UIFactory.PencilButton(col, "Başla", Theme.Hex("D7262B"), new Vector2(330, 66), 30, gc.BeginLevel);
            UIFactory.Size(b.transform.parent.parent, 330, 66);
        }

        void BuildPause()
        {
            RectTransform card;
            pausePanel = UIFactory.Modal(root, "DuraklatmaPaneli", new Vector2(440, 420), out card);
            UIFactory.VLayout(card.gameObject, 26, 10);
            UIFactory.Size(UIFactory.Display(card, "Duraklatıldı", 34, Theme.Hex("0B5C40")), -1, 54);
            UIFactory.Size(UIFactory.Button(card, "Devam Et", Theme.Green, Color.white, 24, gc.TogglePause), -1, 58);
            UIFactory.Size(UIFactory.Button(card, "Bölümü Baştan Başlat", Color.white, Theme.Ink, 19, gc.RestartLevel), -1, 50);
            var m = UIFactory.Button(card, "Müzik: Açık", Color.white, Theme.Ink, 19, ToggleMusic);
            m.name = "Muzik";
            UIFactory.Size(m, -1, 50);
            pauseMusic = UIFactory.ButtonLabel(m);
            var s = UIFactory.Button(card, "Efektler: Açık", Color.white, Theme.Ink, 19, ToggleSfx);
            s.name = "Efektler";
            UIFactory.Size(s, -1, 50);
            pauseSfx = UIFactory.ButtonLabel(s);
            UIFactory.Size(UIFactory.Button(card, "Ana Menü", Color.white, Theme.Ink, 19, gc.GoToMenu), -1, 50);
        }

        void BuildResult()
        {
            var card = AssetLibrary.I.kitPanelFancy != null ? UIFactory.KitPanel(root, "SonucPaneli", true) : UIFactory.Sliced(root, "SonucPaneli", AssetLibrary.I.panel, AssetLibrary.I.panel != null ? Color.white : Theme.Cream, 2f);
            UIFactory.Place(card.rectTransform, new Vector2(1, 0), new Vector2(1, 1), new Vector2(-446, 8), new Vector2(-10, -70));
            resultPanel = card.gameObject;
            var cardLayout = UIFactory.VLayout(card.gameObject, 22, 3);
            cardLayout.padding = new RectOffset(24, 24, 14, 16);

            // sonuc ekraninda sirket logosu (yonerge geregi)
            var resLogo = UIFactory.ImageOf(card.transform, "FaberCastellLogo", AssetLibrary.I.logo, Color.white);
            UIFactory.Size(resLogo, -1, 30);

            var titleHolder = UIFactory.Rect("BaslikKurdelesi", card.transform);
            UIFactory.Size(titleHolder, -1, 50);
            resTitle = UIFactory.Banner(titleHolder, "Saklandın!", 340, 52, 26);
            var trt = (RectTransform)resTitle.transform.parent;
            UIFactory.PlaceAt(trt, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, trt.sizeDelta);
            resTitleBanner = trt.GetComponent<Image>();

            // Baykus Bilge'nin yorumu
            var bilgeRow = UIFactory.Rect("BilgeYorumu", card.transform);
            UIFactory.Size(bilgeRow, -1, 54);
            var ring = AssetLibrary.I.kitRound != null ? UIFactory.ImageOf(bilgeRow, "Portre", AssetLibrary.I.kitRound, Color.white) : UIFactory.CircleImage(bilgeRow, "Portre", Theme.Hex("7A5230"), 54);
            UIFactory.PlaceAt(ring.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), Vector2.zero, new Vector2(56, 56));
            ring.raycastTarget = false;
            var face = UIFactory.ImageOf(ring.transform, "Yuz", GameSettings.I.bilge.portrait, Color.white);
            UIFactory.Place(face.rectTransform, Vector2.zero, Vector2.one, new Vector2(6, 6), new Vector2(-6, -6));
            var bubble = UIFactory.ButtonBack(bilgeRow, "Balon", Color.white);
            bubble.raycastTarget = false;
            UIFactory.Place(bubble.rectTransform, Vector2.zero, Vector2.one, new Vector2(62, 0), Vector2.zero);
            resBilge = UIFactory.Label(bubble.transform, "", 16f, Theme.KitInk, TextAlignmentOptions.MidlineLeft);
            resBilge.font = UIFactory.DialogFont;
            resBilge.name = "Yorum";
            UIFactory.Place(resBilge.rectTransform, Vector2.zero, Vector2.one, new Vector2(10, 4), new Vector2(-8, -4));
            resBilge.enableAutoSizing = true;
            resBilge.fontSizeMin = 12;
            resBilge.fontSizeMax = 16f;

            // Buyuk yuzde + yildizlar
            var top = UIFactory.Rect("YuzdeVeYildizlar", card.transform);
            var th = UIFactory.HLayout(top.gameObject, 0, 8);
            th.childAlignment = TextAnchor.MiddleCenter;
            UIFactory.Size(top, -1, 42);
            resPercent = UIFactory.Label(top, "%0", 40, Theme.Ink, TextAlignmentOptions.Center, true);
            resPercent.font = UIFactory.TitleFont;
            resPercent.name = "Yuzde";
            UIFactory.Size(resPercent, 130, 46);
            for (int i = 0; i < 3; i++)
            {
                var st = UIFactory.ImageOf(top, "Yildiz" + (i + 1), UIFactory.Star, Theme.Gray);
                UIFactory.Size(st, 40, 40);
                resStars[i] = st;
            }

            var barHolder = UIFactory.Rect("KamuflajCubugu", card.transform);
            UIFactory.Size(barHolder, -1, 24);
            var barBg = UIFactory.BarBack(barHolder, "Arka");
            UIFactory.Place(barBg.rectTransform, Vector2.zero, Vector2.one, new Vector2(8, 2), new Vector2(-8, -2));
            resFillImg = UIFactory.BarFill(barBg.transform, "Dolgu", Theme.GreenLight);
            resFill = UIFactory.Place(resFillImg.rectTransform, Vector2.zero, new Vector2(0, 1), Vector2.zero, Vector2.zero);
            var marker = UIFactory.Panel(barBg.transform, "Hedef", Theme.Ink, false);
            resMarker = marker.rectTransform;

            // Dort olcum
            var metrics = UIFactory.Rect("Olcumler", card.transform);
            UIFactory.VLayout(metrics.gameObject, 0, 1);
            UIFactory.Size(metrics, -1, 79);
            metricColor = Metric(metrics, "Renk uyumu");
            metricTexture = Metric(metrics, "Desen uyumu");
            metricDistance = Metric(metrics, "Uzaktan görünüm");
            metricEdge = Metric(metrics, "Kenarlar");

            // Bolgeler
            var regions = UIFactory.Rect("Bolgeler", card.transform);
            var rh = UIFactory.HLayout(regions.gameObject, 0, 6);
            rh.childForceExpandWidth = true;
            UIFactory.Size(regions, -1, 36);
            for (int r = 0; r < CharacterArt.RegionCount; r++)
            {
                var chip = UIFactory.ButtonBack(regions, "Bolge_" + UIFactory.Clean(CharacterArt.RegionNames[r]), Theme.Gray);
                chip.raycastTarget = false;
                UIFactory.Size(chip, -1, 36, 1);
                var l = UIFactory.Label(chip.transform, CharacterArt.RegionNames[r] + "\n%0", 12, Theme.Ink, TextAlignmentOptions.Center, true);
                l.lineSpacing = -10;
                UIFactory.Stretch(l.rectTransform);
                regionChips.Add(new RegionChipView { background = chip, label = l });
            }

            // Isi haritasi + boyanmamis alan
            var heatRow = UIFactory.Rect("IsiHaritasiSatiri", card.transform);
            var hh = UIFactory.HLayout(heatRow.gameObject, 0, 8);
            hh.childAlignment = TextAnchor.MiddleLeft;
            UIFactory.Size(heatRow, -1, 28);
            var heatBtn = UIFactory.Button(heatRow, "Isı Haritası: Açık", Theme.Ink, Color.white, 13, gc.ToggleHeatmap);
            heatBtn.name = "IsiHaritasi";
            UIFactory.Size(heatBtn, 170, 28);
            heatmapLabel = UIFactory.ButtonLabel(heatBtn);
            unpaintedText = UIFactory.Label(heatRow, "", 13, Theme.InkSoft, TextAlignmentOptions.MidlineLeft, true);
            unpaintedText.name = "Boyanmamis";
            UIFactory.Size(unpaintedText, -1, 28, 1);

            resBreakdown = UIFactory.Label(card.transform, "", 14f, Theme.Ink, TextAlignmentOptions.Top);
            resBreakdown.name = "PuanDokumu";
            resBreakdown.enableAutoSizing = true;
            resBreakdown.fontSizeMin = 10f;
            resBreakdown.fontSizeMax = 14f;
            UIFactory.Size(resBreakdown, -1, 48);

            // Yeni rozetler: kucuk madalya + kisa ad; sigmazsa kendini kucultur (RefreshBadgeRowSizes)
            resBadgeRow = UIFactory.Rect("YeniRozetler", card.transform);
            var bh = UIFactory.HLayout(resBadgeRow.gameObject, 0, 6);
            bh.childAlignment = TextAnchor.MiddleCenter;
            bh.childControlWidth = false;
            bh.childControlHeight = false;
            UIFactory.Size(resBadgeRow, -1, BadgeRowHeight);

            resExtra = UIFactory.Label(card.transform, "", 14, Theme.Orange, TextAlignmentOptions.Center, true);
            resExtra.name = "Ekstra";
            UIFactory.Size(resExtra, -1, 20);

            var spacer = UIFactory.Rect("Bosluk", card.transform);
            UIFactory.Size(spacer, -1, 0, -1, 1);

            var prow = UIFactory.Rect("AnaButon", card.transform);
            var ph = UIFactory.HLayout(prow.gameObject, 0, 8);
            ph.childForceExpandWidth = true;
            UIFactory.Size(prow, -1, 50);
            resPrimaryRow = prow.gameObject;
            resNext = ResultPencil(prow, "Sonraki Bölüm", "1E8A4C", gc.NextLevel);
            resEnding = ResultPencil(prow, "Finali İzle", "E8741E", gc.PlayEnding);
            resRetry = ResultPencil(prow, "Tekrar Dene", "D7262B", gc.Retry);

            var srow = UIFactory.Rect("AltButonlar", card.transform);
            var sh = UIFactory.HLayout(srow.gameObject, 0, 8);
            sh.childForceExpandWidth = true;
            UIFactory.Size(srow, -1, 38);
            resSecondaryRow = srow.gameObject;
            resReplay = UIFactory.Button(srow, "Tekrar Oyna", Color.white, Theme.Ink, 17, gc.Retry);
            UIFactory.Size(resReplay, -1, 38, 1);
            resMenu = UIFactory.Button(srow, "Ana Menü", Color.white, Theme.Ink, 17, gc.GoToMenu);
            UIFactory.Size(resMenu, -1, 38, 1);

            resultPanel.SetActive(false);
        }

        /// <summary>Sonuc basligi: saklaninca yesil, yakalaninca kirmizi kurdele.</summary>
        void SetResultTitle(string text, bool good)
        {
            UIFactory.SetBanner(resTitle, text);
            var lib = AssetLibrary.I;
            if (resTitleBanner != null && lib.kitBanner != null)
                resTitleBanner.sprite = good && lib.kitBannerGreen != null ? lib.kitBannerGreen : lib.kitBanner;
            if (resTitleBanner == null) resTitle.color = good ? Theme.Green : Theme.Red;
        }

        Button ResultPencil(Transform row, string text, string hex, UnityEngine.Events.UnityAction action)
        {
            var b = UIFactory.PencilButton(row, text, Theme.Hex(hex), new Vector2(388, 50), 23, action);
            UIFactory.Size(b.transform.parent.parent, -1, 50, 1);
            b.GetComponent<PencilHover>().slideAmount = 8f;
            return b;
        }

        /// <summary>Kalem butonlarinda gizlenip gosterilecek nesne kalemin tamami (dis kutu).</summary>
        static GameObject Holder(Button b)
        {
            return b.GetComponent<PencilHover>() != null ? b.transform.parent.parent.gameObject : b.gameObject;
        }

        const float BadgeRowHeight = 74f;
        const float BadgeItemWidth = 66f;

        void BuildBadgePopup()
        {
            var lib = AssetLibrary.I;
            var dim = UIFactory.Panel(root, "RozetKutlamasi", new Color(0.02f, 0.06f, 0.05f, 0.9f), false);
            UIFactory.Stretch(dim.rectTransform);
            badgePopup = dim.gameObject;
            dim.gameObject.AddComponent<CanvasGroup>();
            var skip = dim.gameObject.AddComponent<Button>();
            skip.targetGraphic = dim;
            skip.transition = Selectable.Transition.None;
            var nav = skip.navigation;
            nav.mode = Navigation.Mode.None;
            skip.navigation = nav;
            UIFactory.Bind(skip.onClick, SkipBadgePopup);

            badgePopupCard = UIFactory.Rect("Kart", dim.transform);
            UIFactory.PlaceAt(badgePopupCard, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 10), new Vector2(460, 500));

            var raysImg = UIFactory.ImageOf(badgePopupCard, "Isinlar", lib.rays != null ? lib.rays : UIFactory.Star, new Color(1f, 0.86f, 0.4f, lib.rays != null ? 0.9f : 0.22f));
            UIFactory.PlaceAt(raysImg.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0, -150), new Vector2(520, 520));
            raysImg.raycastTarget = false;
            badgePopupRays = raysImg.rectTransform;
            var glow = UIFactory.CircleImage(badgePopupCard, "Parilti", new Color(1f, 0.88f, 0.45f, 0.35f), 250);
            UIFactory.PlaceAt(glow.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0, -150), new Vector2(250, 250));
            glow.raycastTarget = false;

            var paper = lib.kitPanelFancy != null ? UIFactory.KitPanel(badgePopupCard, "Kagit", true) : UIFactory.Sliced(badgePopupCard, "Kagit", lib.panel, lib.panel != null ? Color.white : Theme.Cream, 2f);
            UIFactory.Place(paper.rectTransform, Vector2.zero, new Vector2(1, 0), new Vector2(20, 0), new Vector2(-20, 230));
            paper.raycastTarget = false;

            badgePopupIcon = UIFactory.ImageOf(badgePopupCard, "Madalya", null, Color.white);
            UIFactory.PlaceAt(badgePopupIcon.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0, -150), new Vector2(200, 200));

            var plaque = UIFactory.Banner(badgePopupCard, "Yeni Rozet!", 300, 64, 26);
            var prt = (RectTransform)plaque.transform.parent;
            UIFactory.PlaceAt(prt, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(0, 228), prt.sizeDelta);

            badgePopupName = UIFactory.Display(badgePopupCard, "Rozet", 30, Theme.Hex("0B5C40"));
            badgePopupName.name = "Ad";
            UIFactory.Place(badgePopupName.rectTransform, Vector2.zero, new Vector2(1, 0), new Vector2(44, 148), new Vector2(-44, 196));
            badgePopupDesc = UIFactory.Label(badgePopupCard, "", 17, Theme.Hex("2B2116"), TextAlignmentOptions.Top);
            badgePopupDesc.name = "Aciklama";
            UIFactory.Place(badgePopupDesc.rectTransform, Vector2.zero, new Vector2(1, 0), new Vector2(50, 60), new Vector2(-50, 146));
            badgePopupCounter = UIFactory.Label(badgePopupCard, "Devam etmek için tıkla", 13, Theme.Hex("8A7E6C"), TextAlignmentOptions.Bottom, true);
            badgePopupCounter.name = "Ipucu";
            UIFactory.Place(badgePopupCounter.rectTransform, Vector2.zero, new Vector2(1, 0), new Vector2(40, 24), new Vector2(-40, 50));

            badgePopup.SetActive(false);
        }

        /// <summary>Rozet kutlamasinda ekrana tiklaninca (Inspector > RozetKutlamasi > Button).</summary>
        public void SkipBadgePopup()
        {
            badgeSkip = true;
        }

        IEnumerator BadgeCelebration(BadgeDef b, int index, int count)
        {
            badgeSkip = false;
            badgePopupIcon.sprite = b.icon;
            badgePopupName.text = b.name;
            badgePopupDesc.text = b.description;
            badgePopupCounter.text = count > 1 ? "Rozet " + (index + 1) + "/" + count + ", devam etmek için tıkla" : "Devam etmek için tıkla";
            badgePopup.SetActive(true);
            badgePopup.transform.SetAsLastSibling();
            AudioManager.Sfx("badge");
            Confetti.Burst(Root, 60, 2.2f);

            var group = badgePopup.GetComponent<CanvasGroup>();
            if (group == null) group = badgePopup.AddComponent<CanvasGroup>();
            float t = 0f;
            while (t < badgePopupSeconds && !(badgeSkip && t > 0.35f))
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / 0.45f) - 1f;
                float back = 1f + 2.7f * k * k * k + 1.7f * k * k;
                badgePopupCard.localScale = Vector3.one * Mathf.LerpUnclamped(0.55f, 1f, back);
                group.alpha = Mathf.Clamp01(t / 0.2f);
                badgePopupRays.localRotation = Quaternion.Euler(0f, 0f, -t * 25f);
                badgePopupIcon.rectTransform.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * 3f) * 4f);
                yield return null;
            }
            float f = 0f;
            while (f < 0.2f)
            {
                f += Time.unscaledDeltaTime;
                group.alpha = 1f - f / 0.2f;
                badgePopupCard.localScale = Vector3.one * (1f - 0.15f * f / 0.2f);
                yield return null;
            }
            badgePopup.SetActive(false);
            group.alpha = 1f;
            badgePopupCard.localScale = Vector3.one;
        }

        void AddBadgeToRow(BadgeDef b)
        {
            var item = UIFactory.Rect("Rozet_" + b.id, resBadgeRow);
            item.sizeDelta = new Vector2(BadgeItemWidth, BadgeRowHeight);
            var icon = UIFactory.ImageOf(item, "Simge", b.icon, Color.white);
            UIFactory.PlaceAt(icon.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), Vector2.zero, new Vector2(46, 46));
            var nm = UIFactory.Label(item, b.name, 10.5f, Theme.Hex("2B2116"), TextAlignmentOptions.Top, true);
            nm.name = "Ad";
            UIFactory.Place(nm.rectTransform, Vector2.zero, new Vector2(1, 0), new Vector2(0, 0), new Vector2(0, BadgeRowHeight - 48));
            nm.enableAutoSizing = true;
            nm.fontSizeMin = 7f;
            nm.fontSizeMax = 10.5f;
            nm.lineSpacing = -14f;
            RefreshBadgeRowSizes();
            StartCoroutine(Pop(icon.rectTransform));
        }

        /// <summary>Rozet sayisi artinca satira sigmalari icin hepsini ayni oranda kucultur.</summary>
        void RefreshBadgeRowSizes()
        {
            int n = resBadgeRow.childCount;
            if (n == 0) return;
            float available = ((RectTransform)resultPanel.transform).rect.width - 48f;
            float w = Mathf.Min(BadgeItemWidth, (available - (n - 1) * 6f) / n);
            float iconSize = 46f * Mathf.Clamp(w / BadgeItemWidth, 0.7f, 1f);
            foreach (RectTransform ch in resBadgeRow)
            {
                ch.sizeDelta = new Vector2(w, BadgeRowHeight);
                var icon = (RectTransform)ch.Find("Simge");
                if (icon != null) icon.sizeDelta = new Vector2(iconSize, iconSize);
            }
        }


        MetricView Metric(Transform parent, string title)
        {
            var row = UIFactory.Rect("Olcum_" + UIFactory.Clean(title), parent);
            UIFactory.Size(row, -1, 19);
            var l = UIFactory.Label(row, title, 13, Theme.Ink, TextAlignmentOptions.MidlineLeft, true);
            UIFactory.Place(l.rectTransform, Vector2.zero, new Vector2(0, 1), Vector2.zero, new Vector2(130, 0));
            var bg = UIFactory.BarBack(row, "Arka");
            UIFactory.Place(bg.rectTransform, Vector2.zero, Vector2.one, new Vector2(134, 3), new Vector2(-50, -3));
            var fill = UIFactory.BarFill(bg.transform, "Dolgu", Theme.GreenLight);
            UIFactory.Place(fill.rectTransform, Vector2.zero, new Vector2(0.5f, 1), Vector2.zero, Vector2.zero);
            var v = UIFactory.Label(row, "%0", 13, Theme.InkSoft, TextAlignmentOptions.MidlineRight, true);
            v.name = "Deger";
            UIFactory.Place(v.rectTransform, new Vector2(1, 0), Vector2.one, new Vector2(-46, 0), Vector2.zero);
            return new MetricView { fill = fill.rectTransform, fillImage = fill, value = v };
        }

        void BuildToast()
        {
            var t = UIFactory.ButtonBack(root, "Bildirim", Theme.Hex("3A4650"));
            UIFactory.PlaceAt(t.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-50, -80), new Vector2(520, 46));
            t.raycastTarget = false;
            toastGroup = t.gameObject.AddComponent<CanvasGroup>();
            toastGroup.alpha = 0f;
            toastGroup.blocksRaycasts = false;
            toastGroup.interactable = false;
            toastText = UIFactory.Label(t.transform, "", 19, Color.white, TextAlignmentOptions.Center, true);
            UIFactory.Stretch(toastText.rectTransform);
        }

        // ================================================================== firca onizlemesi

        void BuildPreviewField()
        {
            int w = previewTex.width, h = previewTex.height;
            previewDist = new float[w * h];
            const int n = 64;
            var pts = new Vector2[n];
            for (int i = 0; i < n; i++)
            {
                float t = (float)i / (n - 1);
                pts[i] = new Vector2(Mathf.Lerp(16f, w - 16f, t), h * 0.5f + Mathf.Sin(t * Mathf.PI * 2f) * h * 0.2f);
            }
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float best = float.MaxValue;
                    var p = new Vector2(x + 0.5f, y + 0.5f);
                    for (int i = 0; i < n - 1; i++)
                    {
                        Vector2 a = pts[i], ab = pts[i + 1] - a;
                        float k = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
                        float d = (p - (a + ab * k)).sqrMagnitude;
                        if (d < best) best = d;
                    }
                    previewDist[y * w + x] = Mathf.Sqrt(best);
                }
            }
        }

        void RenderPreview()
        {
            if (previewTex == null) return;
            int w = previewTex.width, h = previewTex.height;
            var px = new Color32[w * h];
            var paper = new Color32(251, 249, 244, 255);
            BrushKind kind = ToolInfo.Kind(shownTool);
            float r = Mathf.Clamp(shownSize * 0.7f, 1.5f, h * 0.42f);
            float smudge = BrushMath.Smudge(kind);

            if (shownTool == PaintTool.Damlalik)
            {
                for (int i = 0; i < px.Length; i++) px[i] = (i % w) < w * 0.5f ? paper : shownColor;
            }
            else
            {
                for (int y = 0; y < h; y++)
                {
                    for (int x = 0; x < w; x++)
                    {
                        int i = y * w + x;
                        Color32 basePx = paper;
                        Color32 target = shownColor;
                        if (kind == BrushKind.Eraser)
                        {
                            basePx = ((x / 14 + y / 14) & 1) == 0 ? shownColor : Palette.Adjust(shownColor, 0.25f);
                            target = new Color32(255, 255, 255, 255);
                        }
                        else if (smudge > 0f) target = Color32.Lerp(target, basePx, smudge);
                        float d = previewDist[i];
                        float cov = d > r + 1.5f ? 0f : BrushMath.Coverage(kind, d, r, shownOpacity, x, y);
                        px[i] = Color32.Lerp(basePx, target, Mathf.Clamp01(cov));
                    }
                }
            }
            previewTex.SetPixels32(px);
            previewTex.Apply(false);
        }

        // ================================================================== ekranlar

        void HideBars()
        {
            leftPanel.SetActive(false);
            rightPanel.SetActive(false);
            trayPanel.SetActive(false);
            placementBar.SetActive(false);
        }

        void HideModals()
        {
            introPanel.SetActive(false);
            pausePanel.SetActive(false);
            resultPanel.SetActive(false);
            evalBanner.SetActive(false);
            if (badgePopup != null) badgePopup.SetActive(false);
        }

        public void ShowStory(StorySequence sequence, Action onDone)
        {
            HideBars();
            HideModals();
            StoryPlayer.Show(Root, sequence != null ? sequence.title : "", sequence != null ? sequence.pages : null, onDone);
        }

        public void ShowIntro(LevelData lv, int index, int total)
        {
            if (toastRoutine != null) StopCoroutine(toastRoutine);
            toastGroup.alpha = 0f;
            HideBars();
            HideModals();
            topBar.SetActive(true);
            timerText.text = "--:--";
            introPanel.SetActive(true);
            AudioManager.Sfx("whoosh", 0.6f);

            introThumb.texture = lv.painting;
            introThumbFit.aspectRatio = lv.painting != null ? (float)lv.painting.width / lv.painting.height : 1.5f;

            introSub.text = "Bölüm " + (index + 1) + " / " + total;
            introTitle.text = lv.levelName;
            string body;
            if (lv.isFamousPainting)
            {
                body = lv.artist + (string.IsNullOrEmpty(lv.year) ? "" : ", " + lv.year);
                if (!string.IsNullOrEmpty(lv.funFact)) body += "\n\n" + lv.funFact;
                if (!string.IsNullOrEmpty(lv.description)) body += "\n\n" + lv.description;
            }
            else body = lv.description;
            introBody.text = body;
            int s1 = Mathf.RoundToInt(lv.passThreshold * 100f);
            int s2 = Mathf.RoundToInt(CamoScorer.StarThreshold(2, lv.passThreshold) * 100f);
            int s3 = Mathf.RoundToInt(CamoScorer.StarThreshold(3, lv.passThreshold) * 100f);
            introInfo.text = "Süre: " + Mathf.RoundToInt(lv.timeLimit) + " sn     Geçmek için: %" + s1 +
                             "\n<size=15><color=#" + Theme.ToHex(Theme.InkSoft) + ">Yıldızlar: %" + s1 + " / %" + s2 + " / %" + s3 + "</color></size>";
        }

        public void ShowPlacement()
        {
            HideModals();
            HideBars();
            placementBar.SetActive(true);
            rightPanel.SetActive(true);
            placementGroup.SetActive(true);
            paintGroup.SetActive(false);
            startButton.SetActive(true);
            readyButton.SetActive(false);
            timerText.text = "Saklan";
        }

        public void ShowPainting()
        {
            HideModals();
            HideBars();
            leftPanel.SetActive(true);
            rightPanel.SetActive(true);
            trayPanel.SetActive(true);
            placementGroup.SetActive(false);
            paintGroup.SetActive(true);
            startButton.SetActive(false);
            readyButton.SetActive(true);
            RenderPreview();
        }

        public void ShowEvaluating()
        {
            HideModals();
            HideBars();
            evalBanner.SetActive(true);
            SetEvalText(null);
        }

        /// <summary>null: "ariyor..." animasyonu; metin: sabit mesaj.</summary>
        public void SetEvalText(string text)
        {
            if (evalRoutine != null) StopCoroutine(evalRoutine);
            evalRoutine = null;
            if (text == null) evalRoutine = StartCoroutine(EvalDots());
            else evalText.text = text;
        }

        IEnumerator EvalDots()
        {
            int k = 0;
            while (true)
            {
                evalText.text = "Baykuş Bilge arıyor" + new string('.', k % 4);
                k++;
                yield return new WaitForSecondsRealtime(0.3f);
            }
        }

        public void ShowPause(bool on)
        {
            RefreshPauseToggles();
            pausePanel.SetActive(on);
        }

        public void ToggleMusic()
        {
            AudioManager.SetMusic(!SaveSystem.Data.musicOn);
            RefreshPauseToggles();
        }

        public void ToggleSfx()
        {
            AudioManager.SetSfx(!SaveSystem.Data.sfxOn);
            RefreshPauseToggles();
        }

        void RefreshPauseToggles()
        {
            pauseMusic.text = "Müzik: " + (SaveSystem.Data.musicOn ? "Açık" : "Kapalı");
            pauseSfx.text = "Efektler: " + (SaveSystem.Data.sfxOn ? "Açık" : "Kapalı");
        }

        public void ShowResult(ResultView v)
        {
            if (evalRoutine != null) StopCoroutine(evalRoutine);
            HideBars();
            HideModals();
            resultPanel.SetActive(true);
            SetHeatmap(true);
            StartCoroutine(ResultRoutine(v));
        }

        public void SetHeatmap(bool on)
        {
            heatmapLabel.text = "Isı Haritası: " + (on ? "Açık" : "Kapalı");
        }

        static string Pct(float v)
        {
            return "%" + Mathf.RoundToInt(Mathf.Clamp01(v) * 100f);
        }

        static Color ScoreColor(float v, float th)
        {
            if (v >= Mathf.Max(th, 0.75f)) return Theme.GreenLight;
            if (v >= th * 0.8f) return Theme.Yellow;
            return Theme.Red;
        }

        /// <summary>Baykus Bilge'nin sonuca gore yorumu.</summary>
        static string BilgeComment(ResultView v)
        {
            CamoResult c = v.camo;
            string weak = c.weakestRegion >= 0 ? CharacterArt.RegionNamesYour[c.weakestRegion] : "seni";
            if (v.passed)
            {
                if (v.stars >= 3) return "Hu hu! Neredesin? Tabloya bakıyorum ama seni hiç göremiyorum. Muhteşem!";
                if (c.unpainted > 0.05f) return "Az kalsın! Biraz beyaz kalmış yerin vardı ama bu sefer gözümden kaçtın.";
                if (c.flatPenalty < 0.92f) return "Biraz tek düze duruyordun ama bu sefer gözümden kaçtın. Daha çok renk kullanırsan hiç bulamam!";
                if (c.edgeMatch < c.colorMatch - 0.08f) return "Kenarların biraz belli oluyordu ama bu sefer seni bulamadım. Tebrikler!";
                return Capital(weak) + " biraz dikkatimi çekti ama seni bulamadım. Tebrikler!";
            }
            if (c.outside > c.samples * 0.15f) return "Tablonun dışına taşmışsın, seni hemen gördüm!";
            if (c.unpainted > 0.2f)
            {
                int u = Mathf.RoundToInt(c.unpainted * 100f);
                return "Bembeyaz bir yer gördüm! Renk'in %" + u + "'" + PossessiveSuffix(u) + " hala boyanmamış.";
            }
            if (c.flatPenalty < 0.85f) return "Tek renk boyamışsın ama burası rengarenk! Tablodaki farklı renkleri ve fırça izlerini de kullan.";
            if (c.textureMatch < c.colorMatch - 0.15f) return "Renklerin tuttu ama desen tutmadı. Tablodaki fırça izlerini ve açık-koyu lekeleri de boya.";
            if (c.edgeMatch < c.colorMatch - 0.12f) return "Siluetini gördüm! Kenarlarını da tablonun renkleriyle boya.";
            if (c.distanceMatch < c.colorMatch - 0.1f) return "Uzaktan bakınca renklerin tablodan ayrı duruyordu. Daha dolgun boya!";
            return "Buldum! " + Capital(weak) + " tablodan çok farklı renkte, seni oradan yakaladım.";
        }

        /// <summary>Sayinin okunusuna gore iyelik eki: %42'si, %30'u, %25'i, %60'ı, %100'ü.</summary>
        static string PossessiveSuffix(int n)
        {
            n = Mathf.Abs(n);
            if (n == 0) return "ı";
            if (n % 1000 == 0) return "i";
            if (n % 100 == 0) return "ü";
            int last = n % 10;
            if (last == 0)
            {
                switch ((n / 10) % 10)
                {
                    case 1: return "u";   // on
                    case 2: return "si";  // yirmi
                    case 3: return "u";   // otuz
                    case 4: return "ı";   // kirk
                    case 5: return "si";  // elli
                    case 6: return "ı";   // altmis
                    case 7: return "i";   // yetmis
                    case 8: return "i";   // seksen
                    default: return "ı";  // doksan
                }
            }
            switch (last)
            {
                case 1: return "i";   // bir
                case 2: return "si";  // iki
                case 3: return "ü";   // uc
                case 4: return "ü";   // dort
                case 5: return "i";   // bes
                case 6: return "sı";  // alti
                case 7: return "si";  // yedi
                case 8: return "i";   // sekiz
                default: return "u";  // dokuz
            }
        }

        static string Capital(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            string first = s.Substring(0, 1);
            if (first == "i") first = "İ";
            else first = first.ToUpperInvariant();
            return first + s.Substring(1);
        }

        IEnumerator ResultRoutine(ResultView v)
        {
            CamoResult c = v.camo;
            float th = v.level.passThreshold;
            resMarker.anchorMin = new Vector2(th, 0f);
            resMarker.anchorMax = new Vector2(th, 1f);
            resMarker.offsetMin = new Vector2(-2f, -6f);
            resMarker.offsetMax = new Vector2(2f, 6f);
            SetResultTitle("Sonuç", true);
            resBilge.text = "Hmm, bakalım...";
            resBreakdown.text = "";
            resExtra.text = "";
            unpaintedText.text = "";
            foreach (Transform ch in resBadgeRow) Destroy(ch.gameObject);
            for (int i = 0; i < 3; i++)
            {
                resStars[i].color = Theme.Gray;
                resStars[i].rectTransform.localScale = Vector3.one;
            }
            SetMetric(metricColor, 0f, th);
            SetMetric(metricTexture, 0f, th);
            SetMetric(metricDistance, 0f, th);
            SetMetric(metricEdge, 0f, th);
            for (int r = 0; r < regionChips.Count; r++)
            {
                regionChips[r].background.color = Theme.Gray;
                regionChips[r].label.color = Theme.Ink;
                regionChips[r].label.text = CharacterArt.RegionNames[r] + "\n-";
            }
            resPrimaryRow.SetActive(false);
            resSecondaryRow.SetActive(false);

            float dur = 1.4f, t = 0f;
            while (t < dur)
            {
                t += Time.unscaledDeltaTime;
                float k = 1f - Mathf.Pow(1f - Mathf.Clamp01(t / dur), 3f);
                SetBar(c.camo * k, th);
                SetMetric(metricColor, c.colorMatch * k, th);
                SetMetric(metricTexture, c.textureMatch * k, th);
                SetMetric(metricDistance, c.distanceMatch * k, th);
                SetMetric(metricEdge, c.edgeMatch * k, th);
                yield return null;
            }
            SetBar(c.camo, th);
            SetMetric(metricColor, c.colorMatch, th);
            SetMetric(metricTexture, c.textureMatch, th);
            SetMetric(metricDistance, c.distanceMatch, th);
            SetMetric(metricEdge, c.edgeMatch, th);

            for (int r = 0; r < regionChips.Count && r < c.regions.Length; r++)
            {
                float rv = c.regions[r];
                bool has = rv >= 0f;
                regionChips[r].background.color = has ? ScoreColor(rv, th) : Theme.Gray;
                regionChips[r].label.color = has && rv < th * 0.8f ? Color.white : Theme.Ink;
                regionChips[r].label.text = CharacterArt.RegionNames[r] + "\n" + (has ? Pct(rv) : "-");
                if (r == c.weakestRegion && !v.passed) StartCoroutine(Pop((RectTransform)regionChips[r].background.transform));
            }
            unpaintedText.text = c.unpainted > 0.005f ? "Boyanmamış: " + Pct(c.unpainted) : "Her yer boyanmış!";
            resBilge.text = BilgeComment(v);

            if (v.passed)
            {
                AudioManager.Sfx("success");
                Confetti.Burst(Root);
                SetResultTitle("Saklandın!", true);
                for (int i = 0; i < 3; i++)
                {
                    if (i >= v.stars) break;
                    yield return new WaitForSecondsRealtime(0.25f);
                    resStars[i].color = Theme.Yellow;
                    StartCoroutine(Pop(resStars[i].rectTransform));
                    AudioManager.Sfx("star", 0.8f);
                }
                var s = v.score;
                resBreakdown.text =
                    "Kamuflaj " + s.camoPoints + "  +  Bölüm " + s.levelBonus + "  +  Süre " + s.timeBonus + "  +  Zor bölge " + s.detailBonus +
                    "\n<size=150%><b>Toplam: " + s.total + " puan</b></size>";
            }
            else
            {
                AudioManager.Sfx("fail");
                SetResultTitle("Ebe seni yakaladı!", false);
                resBreakdown.text = "Geçmek için en az %" + Mathf.RoundToInt(th * 100f) + " gerekiyordu." +
                                    "\nKırmızı yerleri boya, damlalıkla tablodan renk al.";
            }

            if (v.badges.Count > 0) yield return new WaitForSecondsRealtime(0.5f);
            for (int i = 0; i < v.badges.Count; i++)
            {
                yield return BadgeCelebration(v.badges[i], i, v.badges.Count);
                AddBadgeToRow(v.badges[i]);
                yield return new WaitForSecondsRealtime(0.1f);
            }

            var extras = new List<string>();
            if (v.newRecord) extras.Add("Yeni rekor!");
            if (v.questDone)
            {
                int doneToday = DailyQuest.DoneCountToday(SaveSystem.Current);
                extras.Add((v.questCount > 1 ? v.questCount + " görev tamam! +" : "Görev tamam! +") + DailyQuest.Bonus * Mathf.Max(1, v.questCount) + "  (" + doneToday + "/" + DailyQuest.PerDay + ")");
            }
            resExtra.text = string.Join("   ", extras.ToArray());

            resSecondaryRow.SetActive(true);
            Holder(resNext).SetActive(v.passed && v.hasNext && !v.isLast);
            Holder(resEnding).SetActive(v.passed && v.isLast);
            Holder(resRetry).SetActive(!v.passed);
            resReplay.gameObject.SetActive(v.passed);
            resPrimaryRow.SetActive(Holder(resNext).activeSelf || Holder(resEnding).activeSelf || Holder(resRetry).activeSelf);
        }

        IEnumerator Pop(RectTransform rt)
        {
            float t = 0f;
            while (t < 0.3f)
            {
                t += Time.unscaledDeltaTime;
                float k = t / 0.3f;
                float s = 1f + Mathf.Sin(k * Mathf.PI) * 0.35f;
                rt.localScale = new Vector3(s, s, 1f);
                yield return null;
            }
            rt.localScale = Vector3.one;
        }

        void SetBar(float v, float th)
        {
            resFill.anchorMax = new Vector2(Mathf.Clamp01(v), 1f);
            resFill.offsetMax = Vector2.zero;
            resFillImg.color = v >= th ? Theme.GreenLight : Theme.Orange;
            resPercent.text = Pct(v);
        }

        static void SetMetric(MetricView m, float v, float th)
        {
            m.fill.anchorMax = new Vector2(Mathf.Clamp01(v), 1f);
            m.fill.offsetMax = Vector2.zero;
            m.fillImage.color = ScoreColor(v, th);
            m.value.text = Pct(v);
        }

        // ================================================================== guncellemeler

        public void SetLevelTitle(string title, float threshold)
        {
            levelTitle.text = title;
            targetText.text = "Hedef: %" + Mathf.RoundToInt(threshold * 100f);
        }

        public void SetTime(float seconds)
        {
            int s = Mathf.CeilToInt(Mathf.Max(0f, seconds));
            timerText.text = (s / 60) + ":" + (s % 60).ToString("00");
            timerBg.color = s <= GameSettings.I.warningSeconds ? Theme.Yellow : Theme.Paper;
        }

        /// <summary>Secili araci, kalem kutusunu, ayarlarini ve onizlemeyi gunceller.</summary>
        public void SetTool(PaintTool tool, PaintTool trayTool, float size, float opacity)
        {
            foreach (var v in toolButtons)
            {
                bool sel = v.tool == tool;
                v.background.color = sel ? Theme.GreenLight : Color.white;
                v.icon.color = sel ? Color.white : Theme.Ink;
                v.label.color = sel ? Color.white : Theme.Ink;
            }
            shownTool = tool;
            var cfg = ToolInfo.Config(tool);
            brushToolIcon.sprite = cfg.icon;
            brushToolName.text = cfg.displayName;
            brushToolDesc.text = cfg.description;
            bool brush = ToolInfo.IsBrush(tool);
            sizeSlider.interactable = brush;
            opacitySlider.interactable = brush;

            if (trayTool != shownTray)
            {
                shownTray = trayTool;
                foreach (var row in trayRows) row.root.SetActive(row.tool == trayTool);
                selectedPencil = -1;
            }
            trayTitle.text = "Faber-Castell " + ToolInfo.Config(trayTool).trayTitle;
            SetBrushValues(size, opacity);
        }

        public void SetBrushValues(float size, float opacity)
        {
            sizeSlider.SetValueWithoutNotify(size);
            opacitySlider.SetValueWithoutNotify(opacity);
            shownSize = size;
            shownOpacity = opacity;
            sizeValue.text = Mathf.RoundToInt(size) + " px";
            opacityValue.text = "%" + Mathf.RoundToInt(opacity * 100f);
            RenderPreview();
        }

        TrayRowView ActiveRow
        {
            get
            {
                foreach (var row in trayRows)
                    if (row.tool == shownTray) return row;
                return trayRows.Count > 0 ? trayRows[0] : null;
            }
        }

        /// <summary>Kalem kutusundaki secimi, ton kaydiricisini ve secili renk gostergesini gunceller.</summary>
        public void SetColor(int pencil, Color32 baseColor, float tone, Color32 current, bool hasCustom, Color32 customColor)
        {
            var row = ActiveRow;
            if (row != null && pencil != selectedPencil)
            {
                for (int i = 0; i < row.items.Count; i++)
                {
                    float y = i == pencil ? ItemTop + ItemRaise : ItemTop;
                    row.items[i].anchoredPosition = new Vector2(row.items[i].anchoredPosition.x, y);
                }
                selectedPencil = pencil;
            }
            Color cc = hasCustom ? (Color)customColor : Theme.Gray;
            foreach (var r in trayRows)
            {
                if (r.bodies.Count > CustomPencil) r.bodies[CustomPencil].color = cc;
                if (r.customIcon != null)
                {
                    float lum = cc.r * 0.3f + cc.g * 0.59f + cc.b * 0.11f;
                    r.customIcon.color = lum > 0.55f ? Theme.Ink : Color.white;
                }
            }
            currentSwatch.color = current;
            string nm = pencil == CustomPencil ? "Özel Renk" : Palette.Name(pencil);
            if (Mathf.Abs(tone) > 0.02f) nm += tone > 0f ? " (açık)" : " (koyu)";
            colorName.text = nm;

            if (toneTex != null)
            {
                toneTex.SetPixels32(new[] { Palette.Adjust(baseColor, -0.8f), baseColor, Palette.Adjust(baseColor, 0.8f) });
                toneTex.Apply(false);
            }
            toneSlider.SetValueWithoutNotify(tone);
            toneValue.text = Mathf.Abs(tone) < 0.02f ? "Normal" : (tone > 0f ? "Açık %" : "Koyu %") + Mathf.RoundToInt(Mathf.Abs(tone) / 0.8f * 100f);
            shownColor = current;
            RenderPreview();
        }

        public void SetUndo(bool canUndo, bool canRedo)
        {
            undoButton.interactable = canUndo;
            redoButton.interactable = canRedo;
        }

        public void SetDetails(bool visible)
        {
            detailsIcon.sprite = GameAssets.Icon(visible ? "eye" : "eyeoff");
            detailsLabel.text = visible ? "Çizgiler" : "Gizli";
        }

        public void SetZoom(float level)
        {
            zoomValue.text = "x" + level.ToString("0.0");
        }

        public void SetPose(int pose)
        {
            for (int i = 0; i < poseButtons.Count; i++)
            {
                bool sel = i == pose;
                poseButtons[i].background.color = sel ? Theme.GreenLight : Color.white;
                poseButtons[i].label.color = sel ? Color.white : Theme.Ink;
            }
        }

        public void Toast(string msg)
        {
            if (toastRoutine != null) StopCoroutine(toastRoutine);
            toastRoutine = StartCoroutine(ToastRoutine(msg));
        }

        IEnumerator ToastRoutine(string msg)
        {
            toastText.text = msg;
            toastGroup.alpha = 1f;
            yield return new WaitForSecondsRealtime(1.4f);
            float t = 0f;
            while (t < 0.35f)
            {
                t += Time.unscaledDeltaTime;
                toastGroup.alpha = 1f - t / 0.35f;
                yield return null;
            }
            toastGroup.alpha = 0f;
        }

        /// <summary>Tablonun sigdirilacagi ekran alani (piksel).</summary>
        public Rect PlayAreaScreenRect(bool resultLayout)
        {
            Canvas.ForceUpdateCanvases();
            RectTransform rt = resultLayout ? resultPlayArea : playArea;
            var c = new Vector3[4];
            rt.GetWorldCorners(c);
            return Rect.MinMaxRect(c[0].x, c[0].y, c[2].x, c[2].y);
        }

        void OnDestroy()
        {
            if (previewTex != null) Destroy(previewTex);
            if (toneTex != null) Destroy(toneTex);
        }
    }
}
