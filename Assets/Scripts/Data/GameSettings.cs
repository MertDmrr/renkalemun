using System;
using System.Collections.Generic;
using UnityEngine;

namespace Renkalemun
{
    [Serializable]
    public class PaletteEntry
    {
        public string name;
        public Color32 color;

        public PaletteEntry()
        {
        }

        public PaletteEntry(string name, Color32 color)
        {
            this.name = name;
            this.color = color;
        }
    }

    [Serializable]
    public class ToolConfig
    {
        public PaintTool tool;
        public string displayName;
        [TextArea(2, 3)] public string description;
        public Sprite icon;
        [Tooltip("Firca motoru: iz nasil birakilir")]
        public BrushKind brush;
        [Tooltip("Varsayilan kalinlik (ekran pikseli, 720p)")]
        public float defaultSize = 12f;
        [Range(0.05f, 1f)] public float defaultOpacity = 1f;

        [Header("Kalem kutusundaki gorunum")]
        [Tooltip("Kutunun on kapagindaki yazi")]
        public string trayTitle;
        [Tooltip("Renge boyanan beyaz parca")]
        public Sprite trayBody;
        [Tooltip("Ustteki sabit parca (ahsap, yazi, golge)")]
        public Sprite trayOverlay;
        [Tooltip("Kutudaki genislik (piksel)")]
        public float trayWidth = 36f;

        public bool IsBrush => tool != PaintTool.Damlalik;
        public bool HasTray => trayBody != null;
    }

    [Serializable]
    public class ScoringConfig
    {
        [Header("Renk benzerligi (Lab renk farki, dE)")]
        [Tooltip("Bu farkin altindaki renkler 'ayni' sayilir (dE). Goz ~2-3 dE farki zor secer.")]
        [Range(0f, 20f)] public float colorFull = 5f;
        [Tooltip("Bu farkin ustundeki renkler hic eslesmiyor sayilir (dE)")]
        [Range(5f, 60f)] public float colorNone = 24f;
        [Tooltip("Renk karsilastirmasinda yerel ortalama yaricapi (piksel); kalem greni affedilir")]
        [Range(1, 6)] public int meanRadius = 2;
        [Tooltip("Boyanin tabloya gore kaymasina tolerans (piksel)")]
        [Range(0, 4)] public int alignTolerance = 2;
        [Tooltip("Eski olcum (redmean 0-1); sadece yardimci araclar icin")]
        [Range(0f, 0.2f)] public float fullMatch = 0.025f;
        [Range(0.02f, 0.4f)] public float noMatch = 0.12f;

        [Header("Desen (doku) uyumu")]
        [Tooltip("Doku penceresi yaricapi (piksel) - firca darbesi olcegi")]
        [Range(2, 10)] public int textureRadius = 5;
        [Tooltip("Dokuda gurultu payi (dE); kucuk kalem dalgalanmalari ceza almaz")]
        [Range(1f, 12f)] public float textureC = 4f;
        [Tooltip("Desen olcumunde doku miktari (kontrast) ile yapinin dengesi")]
        [Range(0f, 1f)] public float contrastWeight = 0.65f;

        [Header("Tek renk cezasi")]
        [Tooltip("Altindaki tablonun renk cesitliligi bunun ustundeyse kontrol edilir (dE)")]
        [Range(0f, 30f)] public float flatMinVariety = 9f;
        [Tooltip("Karakterdeki cesitlilik / tablodaki cesitlilik bu oranin altindaysa ceza baslar")]
        [Range(0.1f, 1f)] public float flatVarietyRatio = 0.55f;
        [Tooltip("En agir cezada skor bu katsayi ile carpilir")]
        [Range(0f, 1f)] public float flatPenaltyFloor = 0.55f;

        [Header("Degerlendirme agirliklari")]
        [Tooltip("Yakindan renk uyumu")]
        [Range(0f, 1f)] public float colorWeight = 0.32f;
        [Tooltip("Desen / doku uyumu")]
        [Range(0f, 1f)] public float textureWeight = 0.28f;
        [Tooltip("Uzaktan bakinca (bulanik) uyum")]
        [Range(0f, 1f)] public float distanceWeight = 0.2f;
        [Tooltip("Siluetin kenarlarindaki uyum")]
        [Range(0f, 1f)] public float edgeWeight = 0.2f;
        [Tooltip("Uzaktan gorunum icin blok boyu (karakter pikseli)")]
        [Range(4, 32)] public int distanceBlock = 12;

        [Header("Yildizlar (gecme esiginden 100'e kadar olan yolun orani)")]
        [Range(0f, 1f)] public float star2Factor = 0.45f;
        [Range(0f, 1f)] public float star3Factor = 0.75f;

        [Header("Puan")]
        public int camoPoints = 1000;
        public int levelBonusPerDifficulty = 100;
        public int timeBonusPerSecond = 5;
        public int detailBonus = 250;
    }

    [Serializable]
    public class BadgeConfig
    {
        public string id;
        public string displayName;
        [TextArea(1, 3)] public string description;
        public Sprite icon;
    }

    [Serializable]
    public class SpeakerConfig
    {
        public string displayName;
        public Color color = Color.gray;
        public Sprite portrait;

        public SpeakerConfig()
        {
        }

        public SpeakerConfig(string name, Color color)
        {
            displayName = name;
            this.color = color;
        }
    }

    /// <summary>
    /// Oyunun tum ayarlari tek yerde: kalem renkleri, araclar, puanlama, rozetler, hikaye konusmacilari, ipuclari.
    /// Resources/OyunAyarlari.asset dosyasini secip Inspector'dan degistirebilirsin.
    /// </summary>
    [CreateAssetMenu(fileName = "OyunAyarlari", menuName = "Renkalemun/Oyun Ayarlari")]
    public class GameSettings : ScriptableObject
    {
        public const string ResourcePath = "OyunAyarlari";

        [Header("Kalem kutusu renkleri")]
        public List<PaletteEntry> palette = new List<PaletteEntry>();

        [Header("Araclar (sira = 1-6 kisayol tuslari)")]
        public List<ToolConfig> tools = new List<ToolConfig>();

        [Header("Firca")]
        public float minBrushSize = 2f;
        public float maxBrushSize = 60f;
        [Range(5, 60)] public int maxUndo = 25;

        [Header("Degerlendirme ve puan")]
        public ScoringConfig scoring = new ScoringConfig();

        [Header("Sure")]
        [Tooltip("Kalan sure bu degerin altina inince uyari gosterilir")]
        public float warningSeconds = 10f;
        [Tooltip("Son kac saniyede tik sesi calar")]
        public int tickSeconds = 5;

        [Header("Ebe arama animasyonu")]
        public float searchDuration = 2.8f;

        [Header("Baslangic")]
        public PaintTool startTool = PaintTool.KeceliKalem;
        [Tooltip("Bolum basinda secili kalem (palet sirasi)")]
        public int startPencil = 13;

        [Header("Gunun gorevi")]
        public int dailyQuestBonus = 300;

        [Header("Rozetler")]
        public List<BadgeConfig> badges = new List<BadgeConfig>();

        [Header("Hikaye")]
        public StorySequence introStory;
        public StorySequence galleryStory;
        public StorySequence endingStory;
        public SpeakerConfig narrator = new SpeakerConfig("Anlatıcı", new Color(0.36f, 0.4f, 0.44f));
        public SpeakerConfig renk = new SpeakerConfig("Renk", new Color(0.95f, 0.55f, 0.16f));
        public SpeakerConfig bilge = new SpeakerConfig("Baykuş Bilge", new Color(0.48f, 0.32f, 0.19f));
        [Tooltip("Konusan Faber-Castell kalem kutusu")]
        public SpeakerConfig kutu = new SpeakerConfig("Faber-Castell Kutusu", new Color(0.05f, 0.37f, 0.25f));

        [Header("Yukleme ekrani ipuclari")]
        [TextArea(1, 3)] public List<string> loadingTips = new List<string>();

        static GameSettings instance, fallback;

        public static GameSettings I
        {
            get
            {
                if (instance == null) instance = Resources.Load<GameSettings>(ResourcePath);
                if (instance != null) return instance;
                if (fallback == null)
                {
                    fallback = CreateInstance<GameSettings>();
                    fallback.FillDefaults();
                }
                return fallback;
            }
        }

        public int PaletteCount => palette.Count;

        public Color32 PaletteColor(int i)
        {
            if (palette.Count == 0) return new Color32(255, 255, 255, 255);
            return palette[Mathf.Clamp(i, 0, palette.Count - 1)].color;
        }

        public string PaletteName(int i)
        {
            if (palette.Count == 0) return "";
            return palette[Mathf.Clamp(i, 0, palette.Count - 1)].name;
        }

        public ToolConfig Tool(PaintTool t)
        {
            foreach (var c in tools)
                if (c.tool == t) return c;
            var d = new ToolConfig { tool = t, displayName = t.ToString(), brush = BrushKind.Marker };
            tools.Add(d);
            return d;
        }

        public BadgeConfig Badge(string id)
        {
            foreach (var b in badges)
                if (b.id == id) return b;
            return null;
        }

        public SpeakerConfig Speaker(StorySpeaker s)
        {
            if (s == StorySpeaker.Renk) return renk;
            if (s == StorySpeaker.Bilge) return bilge;
            if (s == StorySpeaker.Kutu) return kutu;
            return narrator;
        }

        /// <summary>Gorseller disindaki tum varsayilan degerler.</summary>
        public void FillDefaults()
        {
            palette = new List<PaletteEntry>
            {
                new PaletteEntry("Beyaz", new Color32(250, 250, 248, 255)),
                new PaletteEntry("Limon Sarısı", new Color32(255, 228, 0, 255)),
                new PaletteEntry("Hardal", new Color32(232, 168, 30, 255)),
                new PaletteEntry("Turuncu", new Color32(255, 128, 20, 255)),
                new PaletteEntry("Kırmızı", new Color32(220, 30, 40, 255)),
                new PaletteEntry("Bordo", new Color32(140, 20, 45, 255)),
                new PaletteEntry("Pembe", new Color32(245, 140, 180, 255)),
                new PaletteEntry("Mor", new Color32(120, 50, 150, 255)),
                new PaletteEntry("Lacivert", new Color32(25, 50, 140, 255)),
                new PaletteEntry("Mavi", new Color32(40, 110, 210, 255)),
                new PaletteEntry("Gök Mavisi", new Color32(110, 190, 240, 255)),
                new PaletteEntry("Turkuaz", new Color32(0, 160, 160, 255)),
                new PaletteEntry("Koyu Yeşil", new Color32(0, 100, 55, 255)),
                new PaletteEntry("Açık Yeşil", new Color32(120, 195, 60, 255)),
                new PaletteEntry("Ten Rengi", new Color32(240, 200, 165, 255)),
                new PaletteEntry("Kahverengi", new Color32(115, 70, 35, 255)),
                new PaletteEntry("Gri", new Color32(150, 150, 150, 255)),
                new PaletteEntry("Siyah", new Color32(25, 25, 28, 255))
            };

            tools = new List<ToolConfig>
            {
                new ToolConfig
                {
                    tool = PaintTool.KuruBoya, displayName = "Kuru Boya", brush = BrushKind.Pencil, defaultSize = 7f, defaultOpacity = 0.85f,
                    description = "İnce ve tanecikli iz. Kağıt dokusu görünür, üst üste geçtikçe koyulaşır.",
                    trayTitle = "Kuru Boya Kalemleri", trayWidth = 36f
                },
                new ToolConfig
                {
                    tool = PaintTool.PastelBoya, displayName = "Pastel Boya", brush = BrushKind.Pastel, defaultSize = 16f, defaultOpacity = 0.95f,
                    description = "Kalın, mumlu ve pürüzlü iz. Hızlı örter, alttaki renkle biraz karışır.",
                    trayTitle = "Pastel Boyalar", trayWidth = 40f
                },
                new ToolConfig
                {
                    tool = PaintTool.KeceliKalem, displayName = "Keçeli Kalem", brush = BrushKind.Marker, defaultSize = 12f, defaultOpacity = 0.95f,
                    description = "Düz ve dolgun renk, keskin kenar. Rengi tam verir.",
                    trayTitle = "Keçeli Kalemler", trayWidth = 38f
                },
                new ToolConfig
                {
                    tool = PaintTool.SuluBoya, displayName = "Sulu Boya", brush = BrushKind.Watercolor, defaultSize = 26f, defaultOpacity = 0.6f,
                    description = "Yumuşak, saydam ve lekeli. Geniş alanları hızla boyar, kat kat koyulaşır.",
                    trayTitle = "Sulu Boya Fırçaları", trayWidth = 34f
                },
                new ToolConfig
                {
                    tool = PaintTool.Silgi, displayName = "Silgi", brush = BrushKind.Eraser, defaultSize = 16f, defaultOpacity = 1f,
                    description = "Boyayı silip beyaza döndürür."
                },
                new ToolConfig
                {
                    tool = PaintTool.Damlalik, displayName = "Damlalık", brush = BrushKind.Marker, defaultSize = 6f, defaultOpacity = 1f,
                    description = "Tablodan tıkladığın yerin rengini alır ve Özel kaleme doldurur."
                }
            };

            badges = new List<BadgeConfig>
            {
                new BadgeConfig { id = "ilk_firca", displayName = "İlk Fırça", description = "İlk bölümü geç." },
                new BadgeConfig { id = "usta_ressam", displayName = "Usta Ressam", description = "Bir bölümde en az %90 kamuflaj yap." },
                new BadgeConfig { id = "hizli_firca", displayName = "Hızlı Fırça", description = "Sürenin yarısı dolmadan bir bölümü geç." },
                new BadgeConfig { id = "damlaliksiz", displayName = "Damlalıksız", description = "Damlalık kullanmadan bir bölümü geç." },
                new BadgeConfig { id = "goz_onunde", displayName = "Göz Önünde", description = "Tablonun en renkli, en karışık yerinde saklanarak geç." },
                new BadgeConfig { id = "uc_yildiz", displayName = "Üç Yıldız", description = "Bir bölümü 3 yıldızla bitir." },
                new BadgeConfig { id = "galeri_gezgini", displayName = "Galeri Gezgini", description = "5 bölümü geç." },
                new BadgeConfig { id = "muze_sampiyonu", displayName = "Müze Şampiyonu", description = "Tüm bölümleri geç." },
                new BadgeConfig { id = "gorev_avcisi", displayName = "Görev Avcısı", description = "Günün görevlerinden 3 tanesini tamamla." }
            };

            loadingTips = new List<string>
            {
                "Boşluk tuşuna basılı tutarak damlalığı hızlıca kullanabilirsin.",
                "Büyüteçle yaklaşınca fırçan daha ince boyar.",
                "Göz simgesiyle çizgileri gizleyip kamuflajını kontrol et.",
                "Keçeli kalem rengi tam verir; sulu boya saydamdır, üst üste sürdükçe koyulaşır.",
                "Pastel boya kalın ve hızlıdır ama kenarları pürüzlüdür.",
                "Sağdaki Kalınlık çubuğuyla (ya da klavyede Ğ ve Ü tuşlarıyla) fırçanı inceltip kalınlaştırabilirsin.",
                "Kenarlarını da boya! Baykuş Bilge beyaz siluetleri hemen fark eder.",
                "Tek renk yetmez! Bilge'nin feneri tek düze lekeleri hemen yakalar; tablodaki renkleri ve fırça izlerini taklit et.",
                "Pozunu saklanacağın yerin şekline göre seç.",
                "Renkli ve karışık bölgelerde saklanmak ekstra puan getirir.",
                "Biliyor muydun? Faber-Castell 1761'den beri kalem üretiyor."
            };
        }
    }
}
