using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Renkalemun
{
    /// <summary>Ziyaretci defterindeki (liderlik tablosu) bir satir (Prefabs/UI/LiderSatiri).</summary>
    public class LeaderRowView : MonoBehaviour
    {
        public Image background;
        public Image rankCircle;
        public TextMeshProUGUI rank;
        public TextMeshProUGUI playerName;
        public Image starIcon;
        public TextMeshProUGUI starCount;
        public TextMeshProUGUI points;
        public Color[] medalColors = { Theme.Hex("D9A92E"), Theme.Hex("A9B2BA"), Theme.Hex("C07A3E"), Theme.Hex("0B5C40"), Theme.Hex("0B5C40") };
        public Color meColor = Theme.Hex("DDEFE2");

        public void Setup(int index, PlayerProfile p, bool me)
        {
            bool has = p != null;
            background.color = me ? meColor : Color.white;
            rankCircle.color = has ? medalColors[Mathf.Clamp(index, 0, medalColors.Length - 1)] : new Color(0.8f, 0.76f, 0.7f, 1f);
            rank.text = (index + 1).ToString();
            playerName.text = has ? p.name + (me ? "  (sen)" : "") : "- - -";
            playerName.color = has ? Theme.Hex("2B2116") : Theme.Hex("8A7E6C");
            starIcon.gameObject.SetActive(has);
            starCount.gameObject.SetActive(has);
            points.gameObject.SetActive(has);
            if (has)
            {
                starCount.text = p.TotalStars.ToString();
                points.text = p.TotalScore + " puan";
            }
        }

        public void Build()
        {
            var rt = (RectTransform)transform;
            rt.sizeDelta = new Vector2(640, 62);
            background = gameObject.GetComponent<Image>();
            if (background == null) background = gameObject.AddComponent<Image>();
            var lib = AssetLibrary.I;
            background.sprite = lib.kitButton != null ? lib.kitButton : (lib.label != null ? lib.label : UIFactory.Rounded);
            background.type = Image.Type.Sliced;
            background.pixelsPerUnitMultiplier = lib.kitButton != null ? 2f : 1.5f;
            rankCircle = UIFactory.CircleImage(transform, "SiraDairesi", Theme.Gray, 44);
            UIFactory.PlaceAt(rankCircle.rectTransform, new Vector2(0, 0.5f), new Vector2(0, 0.5f), new Vector2(12, 0), new Vector2(44, 44));
            rank = UIFactory.Label(rankCircle.transform, "1", 22, Color.white, TextAlignmentOptions.Center, true);
            rank.font = UIFactory.TitleFont;
            UIFactory.Stretch(rank.rectTransform);
            playerName = UIFactory.Label(transform, "Oyuncu", 21, Theme.Hex("2B2116"), TextAlignmentOptions.MidlineLeft, true);
            playerName.font = UIFactory.TitleFont;
            playerName.name = "Ad";
            UIFactory.Place(playerName.rectTransform, Vector2.zero, Vector2.one, new Vector2(72, 0), new Vector2(-260, 0));
            starIcon = UIFactory.ImageOf(transform, "Yildiz", UIFactory.Star, Theme.Yellow);
            UIFactory.PlaceAt(starIcon.rectTransform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-206, 0), new Vector2(24, 24));
            starCount = UIFactory.Label(transform, "0", 18, Theme.Hex("2B2116"), TextAlignmentOptions.MidlineLeft, true);
            starCount.name = "YildizSayisi";
            UIFactory.PlaceAt(starCount.rectTransform, new Vector2(1, 0.5f), new Vector2(0, 0.5f), new Vector2(-202, 0), new Vector2(50, 40));
            points = UIFactory.Display(transform, "0 puan", 20, Theme.Hex("0B5C40"), TextAlignmentOptions.MidlineRight);
            points.name = "Puan";
            UIFactory.Place(points.rectTransform, Vector2.zero, Vector2.one, Vector2.zero, new Vector2(-18, 0));
        }
    }
}
