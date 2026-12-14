using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Renkalemun
{
    /// <summary>Rozetler panelindeki tek bir rozet karti (Prefabs/UI/RozetKarti).</summary>
    public class BadgeCardView : MonoBehaviour
    {
        public Image background;
        public Image icon;
        public TextMeshProUGUI title;
        public TextMeshProUGUI description;
        public TextMeshProUGUI status;
        public Color earnedColor = Color.white;
        public Color lockedColor = new Color(0.86f, 0.83f, 0.78f, 1f);

        public void Setup(BadgeDef b, bool got)
        {
            background.color = got ? earnedColor : lockedColor;
            icon.sprite = b.icon;
            icon.color = got ? Color.white : new Color(0.3f, 0.3f, 0.3f, 0.4f);
            title.text = b.name;
            title.color = got ? Theme.Hex("0B5C40") : Theme.Hex("6B5E4E");
            description.text = b.description;
            status.text = got ? "Kazanıldı" : "Henüz kazanılmadı";
            status.color = got ? Theme.Hex("2E9E6E") : Theme.Hex("8A7E6C");
        }

        public void Build()
        {
            var rt = (RectTransform)transform;
            rt.sizeDelta = new Vector2(290, 150);
            background = gameObject.GetComponent<Image>();
            if (background == null) background = gameObject.AddComponent<Image>();
            var lib = AssetLibrary.I;
            background.sprite = lib.kitPanel != null ? lib.kitPanel : (lib.label != null ? lib.label : UIFactory.Rounded);
            background.type = Image.Type.Sliced;
            background.pixelsPerUnitMultiplier = lib.kitPanel != null ? 2.2f : 1.5f;
            icon = UIFactory.ImageOf(transform, "Madalya", null, Color.white);
            UIFactory.PlaceAt(icon.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(16, 0), new Vector2(108, 108));
            title = UIFactory.Display(transform, "Rozet", 19, Theme.Hex("0B5C40"), TextAlignmentOptions.TopLeft);
            title.name = "Ad";
            UIFactory.Place(title.rectTransform, Vector2.zero, Vector2.one, new Vector2(126, 14), new Vector2(-12, -14));
            description = UIFactory.Label(transform, "Açıklama", 13.5f, Theme.Hex("2B2116"), TextAlignmentOptions.TopLeft);
            description.name = "Aciklama";
            UIFactory.Place(description.rectTransform, Vector2.zero, Vector2.one, new Vector2(126, 30), new Vector2(-12, -44));
            status = UIFactory.Label(transform, "", 12, Theme.Hex("2E9E6E"), TextAlignmentOptions.BottomLeft, true);
            status.name = "Durum";
            UIFactory.Place(status.rectTransform, Vector2.zero, Vector2.one, new Vector2(126, 12), new Vector2(-12, -14));
        }
    }
}
