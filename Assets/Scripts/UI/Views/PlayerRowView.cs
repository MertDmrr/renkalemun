using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Renkalemun
{
    /// <summary>Ziyaretci panelindeki bir satir: ad, puan / yildiz, secmek icin dokun, Sil butonu (Prefabs/OyuncuButonu).</summary>
    public class PlayerRowView : MonoBehaviour
    {
        public Button button;
        public Image background;
        public TextMeshProUGUI label;
        public TextMeshProUGUI stats;
        public Button deleteButton;
        public TextMeshProUGUI deleteLabel;

        MainMenuController owner;
        string playerName;

        public void Setup(MainMenuController menu, PlayerProfile p, bool me, bool canDelete, bool deleteArmed)
        {
            owner = menu;
            playerName = p.name;
            label.text = p.name;
            background.color = me ? Theme.Hex("0B5C40") : Color.white;
            label.color = me ? Theme.Hex("F6E3A1") : Theme.Hex("2B2116");
            if (stats != null)
            {
                stats.text = (me ? "Seçili · " : "") + p.TotalScore + " puan · " + p.TotalStars + " yıldız";
                stats.color = me ? Theme.Hex("D9EFE3") : Theme.Hex("6B4A1E");
            }
            if (deleteButton != null)
            {
                deleteButton.gameObject.SetActive(canDelete);
                deleteButton.image.color = deleteArmed ? Theme.Hex("D7262B") : Theme.Hex("F4E7D2");
                deleteLabel.text = deleteArmed ? "Emin misin?" : "Sil";
                deleteLabel.color = deleteArmed ? Color.white : Theme.Hex("B0322E");
            }
        }

        /// <summary>Satira tiklaninca (Inspector > Button > OnClick).</summary>
        public void Select()
        {
            if (owner != null) owner.SelectPlayer(playerName);
        }

        /// <summary>Sil butonuna tiklaninca: ilk tik onay ister, ikinci tik siler.</summary>
        public void Delete()
        {
            if (owner != null) owner.DeletePlayer(playerName);
        }

        public void Build()
        {
            var rt = (RectTransform)transform;
            rt.sizeDelta = new Vector2(320, 46);
            background = gameObject.GetComponent<Image>();
            if (background == null) background = gameObject.AddComponent<Image>();
            var lib = AssetLibrary.I;
            background.sprite = lib.kitButton != null ? lib.kitButton : UIFactory.Rounded;
            background.type = Image.Type.Sliced;
            background.pixelsPerUnitMultiplier = lib.kitButton != null ? 2f : 1.5f;
            button = gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            var nav = button.navigation;
            nav.mode = Navigation.Mode.None;
            button.navigation = nav;
            gameObject.AddComponent<ButtonSound>();
            UIFactory.Bind(button.onClick, Select);

            label = UIFactory.Label(transform, "Oyuncu", 15, Theme.Ink, TextAlignmentOptions.MidlineLeft, true);
            label.font = UIFactory.TitleFont;
            label.name = "Ad";
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.overflowMode = TextOverflowModes.Overflow;
            UIFactory.Place(label.rectTransform, new Vector2(0, 0.5f), new Vector2(1, 1), new Vector2(14, -1), new Vector2(-100, -4));

            stats = UIFactory.Label(transform, "0 puan · 0 yıldız", 11, Theme.InkSoft, TextAlignmentOptions.TopLeft, true);
            stats.name = "Istatistik";
            stats.textWrappingMode = TextWrappingModes.NoWrap;
            stats.overflowMode = TextOverflowModes.Overflow;
            UIFactory.Place(stats.rectTransform, new Vector2(0, 0), new Vector2(1, 0.5f), new Vector2(14, 4), new Vector2(-100, -1));

            var del = UIFactory.Panel(transform, "Sil", Theme.Hex("F4E7D2"));
            UIFactory.PlaceAt(del.rectTransform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-7, 0), new Vector2(86, 28));
            deleteButton = UIFactory.MakeButton(del);
            UIFactory.Bind(deleteButton.onClick, Delete);
            deleteLabel = UIFactory.Label(del.transform, "Sil", 13, Theme.Hex("B0322E"), TextAlignmentOptions.Center, true);
            UIFactory.Stretch(deleteLabel.rectTransform);
            gameObject.AddComponent<HoverScale>().scale = 1.02f;
        }
    }
}
