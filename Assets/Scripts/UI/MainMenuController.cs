using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Renkalemun
{
    /// <summary>
    /// Ana menu: gece muzesi salonu. Sol tarafta Faber-Castell kalem butonlari, sagda kaidenin ustunde Renk,
    /// cercevenin ustunde Baykus Bilge, sag ustte ziyaretci karti, sag altta gunun gorevi bileti.
    /// Tum parcalar sahnede (Hierarchy > MenuArayuzu); butonlar buradaki public metodlara baglidir.
    /// </summary>
    public class MainMenuController : MonoBehaviour
    {
        [Header("Prefablar")]
        public LevelCardView levelCardPrefab;
        public BadgeCardView badgeCardPrefab;
        public LeaderRowView leaderRowPrefab;
        public PlayerRowView playerRowPrefab;

        [Header("Ana ekran")]
        [SerializeField] TextMeshProUGUI playerName;
        [SerializeField] TextMeshProUGUI playerStats;
        [SerializeField] TextMeshProUGUI questText;
        [SerializeField] TextMeshProUGUI questStatus;
        [Tooltip("Ziyaretci kartindaki fotograf")]
        [SerializeField] Image visitorAvatar;

        [Header("Paneller")]
        [SerializeField] GameObject levelsPanel;
        [SerializeField] GameObject badgesPanel;
        [SerializeField] GameObject leaderPanel;
        [SerializeField] GameObject howPanel;
        [SerializeField] GameObject settingsPanel;
        [SerializeField] GameObject profilePanel;

        [Header("Panel icerikleri")]
        [SerializeField] RectTransform levelsGrid;
        [SerializeField] RectTransform badgesGrid;
        [SerializeField] RectTransform leaderList;
        [SerializeField] RectTransform profileList;
        [SerializeField] TextMeshProUGUI badgesCount;
        [SerializeField] Slider musicSlider;
        [SerializeField] Slider sfxSlider;
        [SerializeField] TextMeshProUGUI musicValue;
        [SerializeField] TextMeshProUGUI sfxValue;
        [SerializeField] Image musicToggle;
        [SerializeField] Image sfxToggle;
        [SerializeField] TextMeshProUGUI musicToggleLabel;
        [SerializeField] TextMeshProUGUI sfxToggleLabel;
        [SerializeField] TextMeshProUGUI fullscreenLabel;
        [SerializeField] TextMeshProUGUI resetLabel;
        [SerializeField] TMP_InputField nameInput;
        [SerializeField] TextMeshProUGUI profileMessage;
        [SerializeField] TextMeshProUGUI profileSummary;

        [Header("Ayarlar")]
        public string menuMusic = "menu";
        [Tooltip("Sifirlama icin ikinci tiklamanin beklenecegi sure")]
        public float resetConfirmTime = 4f;

        RectTransform root;
        float resetArmed = -10f;
        string deleteArmed;
        float deleteArmedTime = -10f;
        GameObject goodbye;

        static readonly Color Ink = Theme.Hex("2B2116");
        static readonly Color Brown = Theme.Hex("6B4A1E");

        void Start()
        {
            Time.timeScale = 1f;
            Cursor.visible = true;
            SaveSystem.Load();
            AudioManager.PlayMusic(menuMusic);
            UIFactory.EnsureEventSystem();
            root = (RectTransform)transform;
            if (levelsPanel == null) Build();
            EkranAyari.ApplyOnce();
            CloseAll();
            ApplyVisitorPhoto();
            RefreshPlayer();
            if (!SaveSystem.Data.welcomed)
            {
                SaveSystem.Data.welcomed = true;
                SaveSystem.Save();
                OpenProfile();
                ProfileMessage("Müzeye hoş geldin! Adını yaz ve Yeni Ziyaretçi'ye dokun.", true);
            }
        }

        /// <summary>
        /// Ziyaretci kartindaki fotograf: Varlik Kutuphanesi > Ziyaretci Fotografi, yoksa Resources/ZiyaretciFotografi
        /// klasorundeki ilk resim. Ikisi de yoksa sahnede ne konduysa o kalir.
        /// </summary>
        void ApplyVisitorPhoto()
        {
            if (visitorAvatar == null) return;
            Sprite photo = AssetLibrary.I.visitorPhoto;
            if (photo == null)
            {
                var texs = Resources.LoadAll<Texture2D>("ZiyaretciFotografi");
                if (texs != null && texs.Length > 0 && texs[0] != null)
                    photo = Sprite.Create(texs[0], new Rect(0, 0, texs[0].width, texs[0].height), new Vector2(0.5f, 0.5f), 100f);
            }
            if (photo != null) SetAvatar(visitorAvatar, photo, true);
        }

        /// <summary>Fotograf daireyi doldurur (kirpilir); Renk resmi daireye sigar.</summary>
        static void SetAvatar(Image img, Sprite s, bool photo)
        {
            img.sprite = s;
            img.preserveAspect = !photo;
            var fit = img.GetComponent<AspectRatioFitter>();
            if (photo && s != null)
            {
                if (fit == null) fit = img.gameObject.AddComponent<AspectRatioFitter>();
                fit.aspectRatio = s.rect.width / Mathf.Max(1f, s.rect.height);
                fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                fit.enabled = true;
                // vesikalikta yuz ustte durur: resim biraz asagi kayar ki yuz daire ortasina gelsin
                img.rectTransform.pivot = new Vector2(0.5f, 0.62f);
            }
            else if (fit != null) fit.enabled = false;
        }

        // ================================================================== butonlar (Inspector > OnClick)

        public void OpenLevels()
        {
            RefreshLevels();
            Open(levelsPanel);
        }

        public void OpenBadges()
        {
            RefreshBadges();
            Open(badgesPanel);
        }

        public void OpenLeaderboard()
        {
            RefreshLeader();
            Open(leaderPanel);
        }

        public void OpenHowTo()
        {
            Open(howPanel);
        }

        public void OpenSettings()
        {
            RefreshSettings();
            Open(settingsPanel);
        }

        public void OpenProfile()
        {
            RefreshProfile();
            Open(profilePanel);
        }

        public void CloseAll()
        {
            foreach (var p in new[] { levelsPanel, badgesPanel, leaderPanel, howPanel, settingsPanel, profilePanel })
                if (p != null) p.SetActive(false);
            RefreshPlayer();
        }

        public void QuitGame()
        {
            // Tarayici sekmesi koddan kapatilamaz: web surumunde (ve editorde) veda ekrani acilir.
            if (Application.platform == RuntimePlatform.WebGLPlayer || Application.isEditor) ShowGoodbye();
            else Application.Quit();
        }

        void ShowGoodbye()
        {
            if (goodbye == null)
            {
                RectTransform content;
                goodbye = UIFactory.MuseumModal(root, "VedaEkrani", new Vector2(640, 380), "Görüşmek Üzere!", CloseGoodbye, out content);
                var text = UIFactory.Label(content,
                    "Müze kapandı, Baykuş Bilge fenerini söndürdü.\nİlerlemen kaydedildi.\n\nOyunu kapatmak için tarayıcı sekmesini kapatabilirsin.",
                    20, Ink, TextAlignmentOptions.Center, true);
                UIFactory.Place(text.rectTransform, new Vector2(0, 0.3f), new Vector2(1, 1), new Vector2(20, 0), new Vector2(-20, -40));
                var back = UIFactory.Button(content, "Müzeye Dön", Theme.Hex("0B5C40"), Color.white, 20, CloseGoodbye);
                UIFactory.PlaceAt((RectTransform)back.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 24), new Vector2(240, 54));
            }
            if (Screen.fullScreen && Application.platform == RuntimePlatform.WebGLPlayer) Screen.fullScreen = false;
            AudioListener.pause = true;
            goodbye.SetActive(true);
            goodbye.transform.SetAsLastSibling();
        }

        public void CloseGoodbye()
        {
            AudioListener.pause = false;
            if (goodbye != null) goodbye.SetActive(false);
        }

        public void PlayStory()
        {
            var s = GameSettings.I;
            var p = SaveSystem.Current;
            var pages = new List<StoryPage>();
            if (s.introStory != null) pages.AddRange(s.introStory.pages);
            if ((p.storyFlags & SaveSystem.StoryGallery) != 0 && s.galleryStory != null) pages.AddRange(s.galleryStory.pages);
            if ((p.storyFlags & SaveSystem.StoryEnding) != 0 && s.endingStory != null) pages.AddRange(s.endingStory.pages);
            StoryPlayer.Show(root, "Renk'in Hikayesi", pages, null);
        }

        public void SetMusicVolume(float v)
        {
            AudioManager.SetMusicVolume(v);
            if (musicValue != null) musicValue.text = "%" + Mathf.RoundToInt(v * 100f);
        }

        public void SetSfxVolume(float v)
        {
            AudioManager.SetSfxVolume(v);
            if (sfxValue != null) sfxValue.text = "%" + Mathf.RoundToInt(v * 100f);
        }

        public void ToggleMusic()
        {
            AudioManager.SetMusic(!SaveSystem.Data.musicOn);
            RefreshSettings();
        }

        public void ToggleSfx()
        {
            AudioManager.SetSfx(!SaveSystem.Data.sfxOn);
            RefreshSettings();
        }

        public void ToggleFullscreen()
        {
            bool full = !EkranAyari.IsFull;
            SaveSystem.Data.fullscreen = full;
            SaveSystem.Data.displayChosen = true;
            SaveSystem.Save();
            EkranAyari.Set(full);
            RefreshSettings();
        }

        public void ResetProgress()
        {
            if (Time.unscaledTime - resetArmed < resetConfirmTime)
            {
                SaveSystem.ResetAll();
                resetArmed = -10f;
                RefreshSettings();
                RefreshPlayer();
            }
            else
            {
                resetArmed = Time.unscaledTime;
                RefreshSettings();
            }
        }

        public void CreatePlayer()
        {
            string name = SaveSystem.CleanName(nameInput.text);
            var r = SaveSystem.AddPlayer(name);
            if (r == NameResult.Ok)
            {
                nameInput.text = "";
                ProfileMessage("Hoş geldin " + name + "! Ziyaretçi defterine kaydedildin.", true);
                AudioManager.Sfx("sparkle", 0.6f);
            }
            else ProfileMessage(NameError(r, name), false);
            RefreshProfile();
            RefreshPlayer();
        }

        public void RenamePlayer()
        {
            string name = SaveSystem.CleanName(nameInput.text);
            var r = SaveSystem.RenameCurrent(name);
            if (r == NameResult.Ok)
            {
                nameInput.text = "";
                ProfileMessage("Adın " + name + " olarak değişti. Puanların ve rozetlerin korundu.", true);
            }
            else ProfileMessage(NameError(r, name), false);
            RefreshProfile();
            RefreshPlayer();
        }

        public void SelectPlayer(string name)
        {
            if (SaveSystem.SelectPlayer(name)) ProfileMessage(name + " seçildi. İyi eğlenceler!", true);
            deleteArmed = null;
            RefreshProfile();
            RefreshPlayer();
        }

        /// <summary>Ilk tiklamada onay ister, 3 saniye icinde ikinci tiklamada siler.</summary>
        public void DeletePlayer(string name)
        {
            if (deleteArmed == name && Time.unscaledTime - deleteArmedTime < 3f)
            {
                deleteArmed = null;
                if (SaveSystem.DeletePlayer(name)) ProfileMessage(name + " silindi.", true);
            }
            else
            {
                deleteArmed = name;
                deleteArmedTime = Time.unscaledTime;
                ProfileMessage(name + " silinsin mi? Onaylamak için tekrar dokun.", false);
            }
            RefreshProfile();
            RefreshPlayer();
        }

        static string NameError(NameResult r, string name)
        {
            switch (r)
            {
                case NameResult.Empty: return "Önce kutuya bir isim yaz.";
                case NameResult.Exists: return name + " adında bir ziyaretçi zaten var. Listeden seçebilirsin.";
                case NameResult.Same: return "Bu zaten senin adın.";
                case NameResult.Full: return "Defter doldu (en fazla " + SaveSystem.MaxPlayers + " ziyaretçi). Önce birini sil.";
                default: return "";
            }
        }

        void ProfileMessage(string text, bool ok)
        {
            if (profileMessage == null) return;
            profileMessage.text = text;
            profileMessage.color = ok ? Theme.Hex("0B5C40") : Theme.Hex("C0322E");
        }

        // ================================================================== yenileme

        void Open(GameObject panel)
        {
            panel.SetActive(true);
            panel.transform.SetAsLastSibling();
            AudioManager.Sfx("whoosh", 0.5f);
        }

        void RefreshPlayer()
        {
            if (playerName == null) return;
            var p = SaveSystem.Current;
            int count = LevelDatabase.Instance != null ? LevelDatabase.Instance.Count : 0;
            SaveSystem.EnsureSize(p, count);
            playerName.text = p.name;
            playerStats.text = p.TotalScore + " puan, " + p.TotalStars + " yıldız, " + p.badges.Count + " rozet";
            int doneN = DailyQuest.DoneCountToday(p);
            bool done = doneN >= DailyQuest.PerDay;
            questText.text = done ? "Bugünün 3 görevi de tamam! Yarın yeni görevler gelecek." : DailyQuest.CurrentText(p);
            questStatus.text = done ? "Tamamlandı!  " + Dots(doneN) : "Ödül: +" + DailyQuest.Bonus + " puan   " + Dots(doneN);
            questStatus.color = done ? Theme.Green : Brown;
        }

        /// <summary>Gunluk gorev ilerlemesi.</summary>
        static string Dots(int n)
        {
            return "(" + n + "/" + DailyQuest.PerDay + " görev)";
        }

        static void Clear(Transform t)
        {
            for (int i = t.childCount - 1; i >= 0; i--) Destroy(t.GetChild(i).gameObject);
        }

        void RefreshLevels()
        {
            Clear(levelsGrid);
            var db = LevelDatabase.Instance;
            int n = db != null ? db.Count : 0;
            var p = SaveSystem.Current;
            SaveSystem.EnsureSize(p, n);

            int cols = Mathf.Max(1, Mathf.CeilToInt(n / 2f));
            const float available = 1100f;
            float cellW = Mathf.Min(214f, (available - (cols - 1) * 14f) / cols);
            var grid = levelsGrid.GetComponent<GridLayoutGroup>();
            grid.constraintCount = cols;
            grid.cellSize = new Vector2(cellW, 236f);

            for (int i = 0; i < n; i++)
            {
                var card = Instantiate(levelCardPrefab, levelsGrid, false);
                card.name = "Bolum" + (i + 1);
                card.Setup(i, db.Get(i), i >= p.unlocked, p.stars[i], p.bestScores[i], cellW);
            }
        }

        void RefreshBadges()
        {
            Clear(badgesGrid);
            var p = SaveSystem.Current;
            int have = 0;
            foreach (var b in Badges.All)
            {
                bool got = p.HasBadge(b.id);
                if (got) have++;
                var card = Instantiate(badgeCardPrefab, badgesGrid, false);
                card.name = "Rozet_" + b.id;
                card.Setup(b, got);
            }
            badgesCount.text = "Kazanılan: " + have + " / " + Badges.All.Length;
        }

        void RefreshLeader()
        {
            Clear(leaderList);
            var list = SaveSystem.Leaderboard(5);
            string current = SaveSystem.Current.name;
            for (int i = 0; i < 5; i++)
            {
                PlayerProfile prof = i < list.Count ? list[i] : null;
                var row = Instantiate(leaderRowPrefab, leaderList, false);
                row.name = "Sira" + (i + 1);
                UIFactory.Size(row, -1, 62);
                row.Setup(i, prof, prof != null && prof.name == current);
            }
        }

        void RefreshSettings()
        {
            if (musicSlider != null) musicSlider.SetValueWithoutNotify(SaveSystem.Data.musicVolume);
            if (sfxSlider != null) sfxSlider.SetValueWithoutNotify(SaveSystem.Data.sfxVolume);
            if (musicValue != null) musicValue.text = "%" + Mathf.RoundToInt(SaveSystem.Data.musicVolume * 100f);
            if (sfxValue != null) sfxValue.text = "%" + Mathf.RoundToInt(SaveSystem.Data.sfxVolume * 100f);
            SetToggle(musicToggle, musicToggleLabel, SaveSystem.Data.musicOn);
            SetToggle(sfxToggle, sfxToggleLabel, SaveSystem.Data.sfxOn);
            if (fullscreenLabel != null) fullscreenLabel.text = "Tam Ekran: " + (EkranAyari.IsFull ? "Açık" : "Kapalı");
            resetLabel.text = Time.unscaledTime - resetArmed < resetConfirmTime ? "Emin misin? Silmek için tekrar bas" : "Tüm İlerlemeyi Sıfırla";
        }

        static void SetToggle(Image bg, TextMeshProUGUI label, bool on)
        {
            if (bg == null) return;
            bg.color = on ? Theme.Hex("1E8A4C") : Theme.Hex("B9B0A2");
            label.text = on ? "Açık" : "Kapalı";
        }

        void Update()
        {
            if (settingsPanel != null && settingsPanel.activeSelf && resetArmed > 0f && Time.unscaledTime - resetArmed > resetConfirmTime)
            {
                resetArmed = -10f;
                RefreshSettings();
            }
            if (deleteArmed != null && Time.unscaledTime - deleteArmedTime > 3f)
            {
                deleteArmed = null;
                ProfileMessage("", true);
                if (profilePanel != null && profilePanel.activeSelf) RefreshProfile();
            }
        }

        void RefreshProfile()
        {
            var cur = SaveSystem.Current;
            int count = LevelDatabase.Instance != null ? LevelDatabase.Instance.Count : 0;
            if (profileSummary != null)
                profileSummary.text = "<b>" + cur.name + "</b>   " + cur.TotalScore + " puan · " + cur.TotalStars + " yıldız · "
                    + cur.badges.Count + " rozet · " + cur.PassedCount + "/" + count + " tablo";
            Clear(profileList);
            bool canDelete = SaveSystem.Data.players.Count > 1;
            foreach (var p in SaveSystem.Data.players)
            {
                var row = Instantiate(playerRowPrefab, profileList, false);
                row.name = "Oyuncu_" + UIFactory.Clean(p.name);
                row.Setup(this, p, p == cur, canDelete, p.name == deleteArmed);
            }
        }

        // ================================================================== kurulum (editorde Renkalemun menusunden)

        /// <summary>Tum menu arayuzunu bu Canvas'in altina kurar ve buton baglantilarini yapar.</summary>
        public void Build()
        {
            root = (RectTransform)transform;
            for (int i = root.childCount - 1; i >= 0; i--) DestroyImmediate(root.GetChild(i).gameObject);

            BuildScene();
            BuildLogo();
            BuildPencils();
            BuildVisitorCard();
            BuildTicket();
            BuildFooter();

            levelsPanel = BuildLevelsPanel();
            badgesPanel = BuildBadgesPanel();
            leaderPanel = BuildLeaderPanel();
            howPanel = BuildHowPanel();
            settingsPanel = BuildSettingsPanel();
            profilePanel = BuildProfilePanel();
        }

        static RectTransform Norm(RectTransform rt, float x0, float y0, float x1, float y1)
        {
            // 1920x1080 arka plan koordinatlari (sol ust 0,0) -> normalize capalar
            rt.anchorMin = new Vector2(x0 / 1920f, 1f - y1 / 1080f);
            rt.anchorMax = new Vector2(x1 / 1920f, 1f - y0 / 1080f);
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            return rt;
        }

        void BuildScene()
        {
            var lib = AssetLibrary.I;
            var bg = UIFactory.ImageOf(root, "MuzeSalonu", lib.museumBackground != null ? lib.museumBackground : lib.menuBackground, Color.white, false);
            UIFactory.Stretch(bg.rectTransform);
            var fit = bg.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = 16f / 9f;
            if (bg.sprite == null) bg.color = Theme.Hex("163F31");

            var dust = UIFactory.Rect("TozZerreleri", bg.transform);
            Norm(dust, 560, 40, 1920, 980);
            dust.gameObject.AddComponent<DustMotes>();

            var renk = UIFactory.ImageOf(bg.transform, "Renk", lib.renkMenu, Color.white);
            Norm(renk.rectTransform, 1035, 372, 1435, 772);
            var f1 = renk.gameObject.AddComponent<IdleFloat>();
            f1.bobAmount = 4f;
            f1.tiltDegrees = 1f;

            var owlHolder = UIFactory.Rect("BaykusBilge", bg.transform);
            Norm(owlHolder, 1180, -48, 1464, 222); // tablonun cercevesine tunemis, sapkasi ekrandan tasmasin
            owlHolder.pivot = new Vector2(520f / 840f, 1f - 616f / 800f); // ayaklarin ustunde sallanir
            if (lib.bilgeGlow != null)
            {
                var glow = UIFactory.ImageOf(owlHolder, "FenerIsigi", lib.bilgeGlow, Color.white);
                UIFactory.Stretch(glow.rectTransform);
                glow.rectTransform.pivot = new Vector2(262f / 840f, 1f - 557f / 800f); // fener camina gore titrer
                glow.rectTransform.localScale = Vector3.one;
            }
            var owl = UIFactory.ImageOf(owlHolder, "Bilge", lib.bilgeFull, Color.white);
            UIFactory.Stretch(owl.rectTransform);
            var anim = owlHolder.gameObject.AddComponent<BilgeAnimator>();
            anim.owl = owl;
            anim.open = lib.bilgeFull;
            anim.closed = lib.bilgeBlink;
            anim.glow = owlHolder.Find("FenerIsigi") != null ? owlHolder.Find("FenerIsigi").GetComponent<Image>() : null;
            var f2 = owlHolder.gameObject.AddComponent<IdleFloat>();
            f2.bobAmount = 1.5f;
            f2.tiltDegrees = 4f;
            f2.tiltSpeed = 0.6f;
            f2.breathe = 0.02f;
            f2.phase = 1.7f;
        }

        void BuildLogo()
        {
            var lib = AssetLibrary.I;
            var holder = UIFactory.Rect("Logo", root);
            UIFactory.PlaceAt(holder, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(34, -20), new Vector2(560, 170));
            var fc = UIFactory.ImageOf(holder, "FaberCastell", lib.logoWhite, new Color(1f, 0.97f, 0.9f, 1f));
            UIFactory.PlaceAt(fc.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(12, 10), new Vector2(178, 57));
            var logo = UIFactory.ImageOf(holder, "Renkalemun", lib.gameLogo, Color.white);
            UIFactory.PlaceAt(logo.rectTransform, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0, -42), new Vector2(520, 131));
            if (lib.gameLogo == null)
            {
                var t = UIFactory.Title(holder, Theme.RainbowText("Renkalemun"), 84, Color.white);
                UIFactory.Stretch(t.rectTransform);
            }
        }

        void BuildPencils()
        {
            var col = UIFactory.Rect("KalemButonlari", root);
            UIFactory.PlaceAt(col, new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(30, -200), new Vector2(470, 470));
            var v = UIFactory.VLayout(col.gameObject, 0, 4);
            v.childAlignment = TextAnchor.UpperLeft;
            v.childForceExpandWidth = false;
            v.childControlWidth = false;

            AddPencil(col, "Oyna", Theme.Hex("D7262B"), new Vector2(440, 74), 34, OpenLevels);
            AddPencil(col, "Rozetler", Theme.Hex("1F5FB8"), new Vector2(370, 58), 23, OpenBadges);
            AddPencil(col, "Liderlik Tablosu", Theme.Hex("6B3FA0"), new Vector2(370, 58), 23, OpenLeaderboard);
            AddPencil(col, "Nasıl Oynanır?", Theme.Hex("1E8A4C"), new Vector2(370, 58), 23, OpenHowTo);
            AddPencil(col, "Hikaye", Theme.Hex("E8741E"), new Vector2(370, 58), 23, PlayStory);
            AddPencil(col, "Ayarlar", Theme.Hex("11807F"), new Vector2(370, 58), 23, OpenSettings);
            AddPencil(col, "Çıkış", Theme.Hex("4A5058"), new Vector2(300, 50), 20, QuitGame);
        }

        Button AddPencil(Transform parent, string text, Color color, Vector2 size, float fontSize, UnityEngine.Events.UnityAction action)
        {
            var b = UIFactory.PencilButton(parent, text, color, size, fontSize, action);
            UIFactory.Size(b.transform.parent.parent, size.x, size.y);
            return b;
        }

        void BuildVisitorCard()
        {
            var lib = AssetLibrary.I;
            var card = UIFactory.ImageOf(root, "ZiyaretciKarti", lib.visitorCard, Color.white, false);
            UIFactory.PlaceAt(card.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-20, 0), new Vector2(300, 118));
            var avatarRing = UIFactory.CircleImage(card.transform, "Avatar", Theme.Hex("E9DFC8"), 58);
            UIFactory.PlaceAt(avatarRing.rectTransform, new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(14, 12), new Vector2(58, 58));
            avatarRing.raycastTarget = false;
            // fotograf daire icinde kirpilir
            var crop = UIFactory.CircleImage(avatarRing.transform, "Kirp", Color.white, 52);
            UIFactory.Place(crop.rectTransform, Vector2.zero, Vector2.one, new Vector2(3, 3), new Vector2(-3, -3));
            crop.raycastTarget = false;
            var mask = crop.gameObject.AddComponent<Mask>();
            mask.showMaskGraphic = false;
            var av = UIFactory.ImageOf(crop.transform, "Resim", lib.PoseThumb(0), Color.white);
            UIFactory.Place(av.rectTransform, Vector2.zero, Vector2.one, new Vector2(1, 1), new Vector2(-1, -1));
            visitorAvatar = av;
            if (lib.visitorPhoto != null) SetAvatar(av, lib.visitorPhoto, true);
            playerName = UIFactory.Label(card.transform, "Oyuncu", 22, Theme.Green, TextAlignmentOptions.TopLeft, true);
            playerName.font = UIFactory.TitleFont;
            playerName.name = "OyuncuAdi";
            UIFactory.Place(playerName.rectTransform, Vector2.zero, Vector2.one, new Vector2(82, 30), new Vector2(-96, -38));
            playerName.textWrappingMode = TextWrappingModes.NoWrap;
            playerName.overflowMode = TextOverflowModes.Ellipsis;
            playerStats = UIFactory.Label(card.transform, "0 puan", 12, Brown, TextAlignmentOptions.BottomLeft, true);
            playerStats.name = "Istatistik";
            UIFactory.Place(playerStats.rectTransform, Vector2.zero, Vector2.one, new Vector2(82, 14), new Vector2(-12, -40));
            var change = UIFactory.Sliced(card.transform, "Degistir", AssetLibrary.I.plaque, Color.white, 3f);
            UIFactory.PlaceAt(change.rectTransform, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-14, -44), new Vector2(84, 30));
            var cb = UIFactory.MakeButton(change);
            UIFactory.Bind(cb.onClick, OpenProfile);
            var ct = UIFactory.Label(change.transform, "Değiştir", 13, Theme.Hex("3A2808"), TextAlignmentOptions.Center, true);
            UIFactory.Stretch(ct.rectTransform);
        }

        void BuildTicket()
        {
            var lib = AssetLibrary.I;
            var t = UIFactory.ImageOf(root, "GununGorevi", lib.ticket, Color.white, false);
            UIFactory.PlaceAt(t.rectTransform, new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-20, 20), new Vector2(340, 130));
            var head = UIFactory.Display(t.transform, "Günün Görevleri", 18, Theme.Hex("0B5C40"), TextAlignmentOptions.TopLeft);
            UIFactory.Place(head.rectTransform, Vector2.zero, Vector2.one, new Vector2(108, 14), new Vector2(-18, -14));
            questText = UIFactory.Label(t.transform, "Görev", 14, Ink, TextAlignmentOptions.TopLeft);
            questText.name = "Gorev";
            UIFactory.Place(questText.rectTransform, Vector2.zero, Vector2.one, new Vector2(108, 34), new Vector2(-18, -40));
            questStatus = UIFactory.Label(t.transform, "Ödül", 13, Brown, TextAlignmentOptions.BottomLeft, true);
            questStatus.name = "Durum";
            UIFactory.Place(questStatus.rectTransform, Vector2.zero, Vector2.one, new Vector2(108, 18), new Vector2(-18, -14));
        }

        void BuildFooter()
        {
            var f = UIFactory.Label(root, "Faber-Castell  ·  Mert Demir", 13, new Color(1f, 0.95f, 0.85f, 0.7f), TextAlignmentOptions.BottomLeft, true);
            f.name = "Alt yazi";
            UIFactory.Place(f.rectTransform, Vector2.zero, new Vector2(0.5f, 0f), new Vector2(18, 10), new Vector2(0, 30));
        }

        GameObject Panel(string name, string title, Vector2 size, out RectTransform content)
        {
            return UIFactory.MuseumModal(root, name, size, title, CloseAll, out content);
        }

        GameObject BuildLevelsPanel()
        {
            RectTransform content;
            var go = Panel("BolumPaneli", "Galeri", new Vector2(1200, 640), out content);
            var sub = UIFactory.Display(content, "Bir tablo seç ve içinde saklan", 16, Brown);
            UIFactory.Place(sub.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -34), new Vector2(0, 0));
            var gridRt = UIFactory.Rect("Tablolar", content);
            UIFactory.Place(gridRt, Vector2.zero, Vector2.one, new Vector2(0, 0), new Vector2(0, -42));
            levelsGrid = gridRt;
            var grid = gridRt.gameObject.AddComponent<GridLayoutGroup>();
            grid.spacing = new Vector2(14, 16);
            grid.childAlignment = TextAnchor.UpperCenter;
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 5;
            grid.cellSize = new Vector2(214, 236);
            return go;
        }

        GameObject BuildBadgesPanel()
        {
            RectTransform content;
            var go = Panel("RozetPaneli", "Rozetler", new Vector2(980, 620), out content);
            badgesCount = UIFactory.Display(content, "Kazanılan: 0 / 9", 16, Brown);
            badgesCount.name = "Sayac";
            UIFactory.Place(badgesCount.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -34), Vector2.zero);
            var gridRt = UIFactory.Rect("Liste", content);
            UIFactory.Place(gridRt, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(0, -42));
            badgesGrid = gridRt;
            var grid = gridRt.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(290, 150);
            grid.spacing = new Vector2(14, 14);
            grid.childAlignment = TextAnchor.UpperCenter;
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 3;
            return go;
        }

        GameObject BuildLeaderPanel()
        {
            RectTransform content;
            var go = Panel("LiderlikPaneli", "Ziyaretçi Defteri", new Vector2(720, 540), out content);
            var sub = UIFactory.Display(content, "En iyi 5 ziyaretçi", 16, Brown);
            UIFactory.Place(sub.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -34), Vector2.zero);
            var list = UIFactory.Rect("Liste", content);
            UIFactory.Place(list, new Vector2(0, 0), new Vector2(1, 1), new Vector2(0, 54), new Vector2(0, -42));
            UIFactory.VLayout(list.gameObject, 0, 8);
            leaderList = list;
            var note = UIFactory.Label(content, "Puan: her bölümün en iyi skoru + günün görevi bonusları. Eşit puanda daha çok yıldızı olan öne geçer.", 13, Brown, TextAlignmentOptions.Center);
            note.name = "Not";
            UIFactory.Place(note.rectTransform, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 46));
            return go;
        }

        GameObject BuildHowPanel()
        {
            RectTransform content;
            var go = Panel("NasilPaneli", "Nasıl Oynanır?", new Vector2(1060, 560), out content);
            var cols = UIFactory.Rect("Adimlar", content);
            UIFactory.Place(cols, Vector2.zero, Vector2.one, new Vector2(0, 56), new Vector2(0, -10));
            var h = UIFactory.HLayout(cols.gameObject, 0, 18);
            h.childForceExpandWidth = true;
            h.childAlignment = TextAnchor.UpperCenter;
            var lib = AssetLibrary.I;
            Step(cols, "1", "Saklan", lib.PoseThumb(1),
                "Renk'i tablodaki bir renk alanına sürükle. 1-6 tuşlarıyla poz seç, Q / E ile döndür, F ile aynala.");
            Step(cols, "2", "Boya", lib.figureColorful,
                "Kuru boya ince, pastel kalın, keçeli kalem dolgun, sulu boya saydam boyar. 1-6 ile araç seç, Faber-Castell kutusundan rengini al; Boşluk tuşu damlalıktır.");
            Step(cols, "3", "Bilge Arar", lib.bilgeFull,
                "Hazırım'a bas. Baykuş Bilge fenerle arar: renk, desen, uzaktan görünüm ve kenarların ölçülür. Tek renk boyarsan hemen fark eder. Hedefi geçersen saklandın!");
            var tip = UIFactory.Label(content, "Kısayollar: Z geri al, Y ileri al, Ğ ve Ü fırça boyu, H çizgileri gizle, fare tekerleği büyüteç, sağ tıkla sürükleyip kaydır", 14, Brown, TextAlignmentOptions.Center, true);
            UIFactory.Place(tip.rectTransform, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 54));
            return go;
        }

        void Step(Transform parent, string no, string title, Sprite pic, string text)
        {
            var card = UIFactory.KitPanel(parent, "Adim" + no, false, 2f);
            UIFactory.Size(card, -1, 380, 1);
            var num = UIFactory.CircleImage(card.transform, "No", Theme.Hex("0B5C40"), 46);
            UIFactory.PlaceAt(num.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 0.5f), new Vector2(0, -6), new Vector2(46, 46));
            var nt = UIFactory.Label(num.transform, no, 24, Theme.Hex("F6E3A1"), TextAlignmentOptions.Center, true);
            nt.font = UIFactory.TitleFont;
            UIFactory.Stretch(nt.rectTransform);
            var img = UIFactory.ImageOf(card.transform, "Resim", pic, Color.white);
            UIFactory.Place(img.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(40, -200), new Vector2(-40, -36));
            var t = UIFactory.Display(card.transform, title, 26, Theme.Hex("0B5C40"));
            UIFactory.Place(t.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(10, -244), new Vector2(-10, -204));
            var b = UIFactory.Label(card.transform, text, 15, Ink, TextAlignmentOptions.Top);
            UIFactory.Place(b.rectTransform, Vector2.zero, new Vector2(1, 1), new Vector2(18, 14), new Vector2(-18, -250));
        }

        GameObject BuildSettingsPanel()
        {
            RectTransform content;
            var go = Panel("AyarlarPaneli", "Ayarlar", new Vector2(680, 560), out content);
            var v = UIFactory.VLayout(content.gameObject, 0, 10);
            v.padding = new RectOffset(10, 10, 12, 0);
            musicSlider = VolumeRow(content, "Müzik", SetMusicVolume, ToggleMusic, out musicValue, out musicToggle, out musicToggleLabel);
            sfxSlider = VolumeRow(content, "Ses Efektleri", SetSfxVolume, ToggleSfx, out sfxValue, out sfxToggle, out sfxToggleLabel);

            var full = UIFactory.Button(content, "Tam Ekran: Kapalı", Color.white, Ink, 19, ToggleFullscreen);
            full.name = "TamEkran";
            UIFactory.Size(full, -1, 46);
            fullscreenLabel = UIFactory.ButtonLabel(full);
            full.gameObject.AddComponent<HideOnWebGL>();
            var r = UIFactory.Button(content, "Tüm İlerlemeyi Sıfırla", Theme.Hex("F7E9E4"), Theme.Red, 18, ResetProgress);
            r.name = "Sifirla";
            UIFactory.Size(r, -1, 44);
            resetLabel = UIFactory.ButtonLabel(r);

            var credits = UIFactory.Label(content,
                "<b>Kaynaklar</b>\n" +
                "Müzik: \"Sheep May Safely Graze\", \"Easy Lemon\", \"Enchanted Valley\" - Kevin MacLeod (incompetech.com), CC BY 4.0.\n" +
                "Ses efektleri ve arayüz kiti: Kenney (kenney.nl), CC0. Kalem sesleri: OpenGameArt, CC0.\n" +
                "Baykuş sesi: Vianney Bajart, Wikimedia Commons, CC BY-SA 4.0. Tablolar: Wikimedia Commons (kamu malı).\n" +
                "Yazı tipleri: Nunito, Baloo 2, Playfair Display, Patrick Hand (SIL Open Font License).\n" +
                "Faber-Castell adı ve logosu yalnızca eğitim amaçlı kullanılmıştır. Fikir: Meccha Chameleon'dan esinlenildi.",
                12.5f, Brown, TextAlignmentOptions.TopLeft);
            credits.name = "Kaynaklar";
            UIFactory.Size(credits, -1, 180);
            return go;
        }

        Slider VolumeRow(Transform parent, string title, UnityEngine.Events.UnityAction<float> onChange, UnityEngine.Events.UnityAction onToggle,
            out TextMeshProUGUI valueLabel, out Image toggleBg, out TextMeshProUGUI toggleLabel)
        {
            var row = UIFactory.Rect("Ses_" + UIFactory.Clean(title), parent);
            UIFactory.Size(row, -1, 70);
            var t = UIFactory.Display(row, title, 20, Theme.Hex("0B5C40"), TextAlignmentOptions.MidlineLeft);
            UIFactory.Place(t.rectTransform, new Vector2(0, 0.5f), new Vector2(1, 1), Vector2.zero, new Vector2(-200, 0));

            // Ac / kapa dugmesi (sesi tamamen kapatir)
            var tg = UIFactory.ButtonBack(row, "AcKapa", Theme.Hex("1E8A4C"));
            UIFactory.PlaceAt(tg.rectTransform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(0, -2), new Vector2(96, 30));
            var tb = UIFactory.MakeButton(tg);
            UIFactory.Bind(tb.onClick, onToggle);
            toggleBg = tg;
            toggleLabel = UIFactory.Label(tg.transform, "Açık", 15, Color.white, TextAlignmentOptions.Center, true);
            UIFactory.Stretch(toggleLabel.rectTransform);

            valueLabel = UIFactory.Label(row, "%80", 16, Brown, TextAlignmentOptions.MidlineRight, true);
            valueLabel.name = "Deger";
            UIFactory.Place(valueLabel.rectTransform, new Vector2(0, 0.5f), new Vector2(1, 1), Vector2.zero, new Vector2(-108, 0));
            var s = UIFactory.Slider(row, 0f, 1f, 0.8f, onChange);
            UIFactory.Place((RectTransform)s.transform, Vector2.zero, new Vector2(1, 0.5f), new Vector2(0, 2), new Vector2(0, -2));
            return s;
        }

        GameObject BuildProfilePanel()
        {
            RectTransform content;
            var go = Panel("OyuncuPaneli", "Ziyaretçiler", new Vector2(760, 600), out content);
            var v = UIFactory.VLayout(content.gameObject, 0, 8);
            v.padding = new RectOffset(10, 10, 14, 0);

            var sumBg = UIFactory.Panel(content, "SimdikiZiyaretci", Theme.Hex("F4E7D2"));
            UIFactory.Size(sumBg.rectTransform, -1, 46);
            profileSummary = UIFactory.Label(sumBg.transform, "Oyuncu", 17, Ink, TextAlignmentOptions.MidlineLeft);
            profileSummary.name = "Ozet";
            profileSummary.richText = true;
            profileSummary.textWrappingMode = TextWrappingModes.NoWrap;
            profileSummary.overflowMode = TextOverflowModes.Ellipsis;
            UIFactory.Place(profileSummary.rectTransform, Vector2.zero, Vector2.one, new Vector2(16, 0), new Vector2(-16, 0));

            UIFactory.Size(UIFactory.Label(content, "İsim (en fazla " + SaveSystem.MaxNameLength + " harf)", 15, Brown, TextAlignmentOptions.MidlineLeft, true), -1, 20);
            var row = UIFactory.Rect("GirisSatiri", content);
            var hl = UIFactory.HLayout(row.gameObject, 0, 10);
            hl.childForceExpandWidth = false;
            hl.childControlWidth = true;
            UIFactory.Size(row, -1, 52);
            nameInput = UIFactory.InputField(row, "Adını yaz...", 22);
            nameInput.characterLimit = SaveSystem.MaxNameLength;
            UIFactory.Size(nameInput, -1, 52, 1);
            UIFactory.Size(UIFactory.Button(row, "Yeni Ziyaretçi", Theme.Hex("D7262B"), Color.white, 17, CreatePlayer), 170, 52);
            UIFactory.Size(UIFactory.Button(row, "Adımı Değiştir", Theme.Hex("0B5C40"), Color.white, 17, RenamePlayer), 170, 52);

            profileMessage = UIFactory.Label(content, "", 15, Theme.Hex("0B5C40"), TextAlignmentOptions.MidlineLeft, true);
            profileMessage.name = "Mesaj";
            UIFactory.Size(profileMessage, -1, 22);

            UIFactory.Size(UIFactory.Label(content, "Kayıtlı ziyaretçiler (seçmek için dokun)", 15, Brown, TextAlignmentOptions.MidlineLeft, true), -1, 22);
            profileList = UIFactory.Rect("Liste", content);
            var grid = profileList.gameObject.AddComponent<GridLayoutGroup>();
            grid.cellSize = new Vector2(320, 46);
            grid.spacing = new Vector2(12, 6);
            grid.childAlignment = TextAnchor.UpperCenter;
            grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
            grid.constraintCount = 2;
            UIFactory.Size(profileList, -1, 6 * 46 + 5 * 6, -1, 1);
            return go;
        }
    }
}
