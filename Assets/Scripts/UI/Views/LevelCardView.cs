using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Renkalemun
{
    /// <summary>Galerideki tek bir bolum: altin cerceveli tablo + muze etiketi (Prefabs/UI/BolumKarti).</summary>
    public class LevelCardView : MonoBehaviour
    {
        public Button button;
        public RawImage thumb;
        public TextMeshProUGUI number;
        public TextMeshProUGUI title;
        public TextMeshProUGUI artist;
        public TextMeshProUGUI best;
        public Image[] stars = new Image[3];
        public GameObject lockPanel;
        public float thumbHeight = 128f;
        [Tooltip("Bolumun kendi sahnesi yoksa acilacak sahne")]
        public string gameScene = "Game";

        int levelIndex;

        public void Setup(int index, LevelData lv, bool locked, int starCount, int bestScore, float cellWidth)
        {
            levelIndex = index;
            UIFactory.SetCover(thumb, lv.painting, cellWidth - 28f, thumbHeight);
            number.text = (index + 1).ToString();
            title.text = lv.levelName;
            artist.text = lv.isFamousPainting ? lv.artist + (string.IsNullOrEmpty(lv.year) ? "" : ", " + lv.year) : "Isınma turu";
            for (int s = 0; s < stars.Length; s++) stars[s].color = s < starCount ? Theme.Yellow : new Color(0.75f, 0.7f, 0.62f, 1f);
            best.text = bestScore > 0 ? "En iyi: " + bestScore : (locked ? "Önceki tabloyu geç" : "Henüz oynanmadı");
            lockPanel.SetActive(locked);
            button.interactable = !locked;
        }

        /// <summary>Karta tiklaninca (Inspector > Button > OnClick).</summary>
        public void Play()
        {
            GameSession.SelectedLevel = levelIndex;
            LoadingScreen.Load(GameSession.SceneFor(levelIndex, gameScene));
        }

        public void Build()
        {
            var lib = AssetLibrary.I;
            var rt = (RectTransform)transform;
            rt.sizeDelta = new Vector2(208, 236);
            var hit = gameObject.GetComponent<Image>();
            if (hit == null) hit = gameObject.AddComponent<Image>();
            hit.color = new Color(1, 1, 1, 0);
            button = gameObject.AddComponent<Button>();
            button.targetGraphic = hit;
            button.transition = Selectable.Transition.None;
            var nav = button.navigation;
            nav.mode = Navigation.Mode.None;
            button.navigation = nav;
            gameObject.AddComponent<ButtonSound>();
            gameObject.AddComponent<HoverScale>().scale = 1.04f;
            UIFactory.Bind(button.onClick, Play);

            // tablo + altin cerceve
            var shadow = UIFactory.Panel(transform, "Golge", new Color(0, 0, 0, 0.45f), false);
            UIFactory.Place(shadow.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(6, -thumbHeight - 22), new Vector2(2, -10));
            shadow.raycastTarget = false;
            thumb = UIFactory.CoverImage(transform, "Tablo", null, 180f, thumbHeight);
            UIFactory.Place(thumb.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(14, -thumbHeight - 14), new Vector2(-14, -14));
            var frame = UIFactory.Sliced(transform, "Cerceve", lib.frameSmall, Color.white, 1.6f);
            UIFactory.Place(frame.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0, -thumbHeight - 28), Vector2.zero);
            frame.raycastTarget = false;

            var lockImg = UIFactory.ImageOf(transform, "Ortu", lib.drape, Color.white, false);
            UIFactory.Place(lockImg.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(14, -thumbHeight - 14), new Vector2(-14, -14));
            var lockIcon = UIFactory.ImageOf(lockImg.transform, "Kilit", lib.lockIcon, Color.white);
            UIFactory.PlaceAt(lockIcon.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 4), new Vector2(40, 46));
            lockPanel = lockImg.gameObject;
            lockPanel.SetActive(false);

            var num = UIFactory.CircleImage(transform, "No", Theme.Hex("0B5C40"), 34);
            UIFactory.PlaceAt(num.rectTransform, new Vector2(0, 1), new Vector2(0.5f, 0.5f), new Vector2(14, -14), new Vector2(34, 34));
            num.raycastTarget = false;
            var ring = num.gameObject.AddComponent<Outline>();
            ring.effectColor = Theme.Hex("E3C160");
            ring.effectDistance = new Vector2(2, -2);
            number = UIFactory.Label(num.transform, "1", 18, Theme.Hex("F6E3A1"), TextAlignmentOptions.Center, true);
            number.font = UIFactory.TitleFont;
            UIFactory.Stretch(number.rectTransform);

            // muze etiketi
            var label = UIFactory.Sliced(transform, "Etiket", lib.kitPanel != null ? lib.kitPanel : lib.label, Color.white, lib.kitPanel != null ? 2.4f : 1.5f);
            UIFactory.Place(label.rectTransform, Vector2.zero, new Vector2(1, 0), new Vector2(8, 0), new Vector2(-8, 236 - thumbHeight - 36));
            label.raycastTarget = false;
            title = UIFactory.Display(label.transform, "Tablo", 14, Theme.Hex("2B2116"), TextAlignmentOptions.Center);
            title.name = "Ad";
            UIFactory.Place(title.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(8, -31), new Vector2(-8, -3));
            title.overflowMode = TextOverflowModes.Ellipsis;
            title.enableAutoSizing = true;
            title.fontSizeMin = 8.5f;
            title.fontSizeMax = 14;
            title.lineSpacing = -16f; // uzun tablo adlari iki satira sigsin
            artist = UIFactory.Label(label.transform, "Ressam", 11, Theme.Hex("6B4A1E"), TextAlignmentOptions.Top);
            artist.name = "Ressam";
            UIFactory.Place(artist.rectTransform, new Vector2(0, 1), Vector2.one, new Vector2(6, -48), new Vector2(-6, -30));
            artist.textWrappingMode = TextWrappingModes.NoWrap;
            artist.overflowMode = TextOverflowModes.Ellipsis;

            var row = UIFactory.Rect("Yildizlar", label.transform);
            UIFactory.Place(row, Vector2.zero, new Vector2(0.5f, 0), new Vector2(8, 4), new Vector2(0, 22));
            var h = UIFactory.HLayout(row.gameObject, 0, 2);
            h.childAlignment = TextAnchor.MiddleLeft;
            for (int s = 0; s < 3; s++)
            {
                stars[s] = UIFactory.ImageOf(row, "Yildiz" + (s + 1), UIFactory.Star, Theme.Gray);
                UIFactory.Size(stars[s], 16, 16);
            }
            best = UIFactory.Label(label.transform, "Henüz oynanmadı", 10.5f, Theme.Hex("6B4A1E"), TextAlignmentOptions.BottomRight, true);
            best.name = "EnIyi";
            UIFactory.Place(best.rectTransform, Vector2.zero, new Vector2(1, 0), new Vector2(60, 5), new Vector2(-8, 22));
            best.textWrappingMode = TextWrappingModes.NoWrap;
        }
    }
}
