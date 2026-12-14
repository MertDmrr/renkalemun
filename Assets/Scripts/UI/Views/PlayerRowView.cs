using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Renkalemun
{
    /// <summary>Oyuncu panelindeki secilebilir oyuncu butonu (Prefabs/UI/OyuncuButonu).</summary>
    public class PlayerRowView : MonoBehaviour
    {
        public Button button;
        public Image background;
        public TextMeshProUGUI label;

        MainMenuController owner;
        string playerName;

        public void Setup(MainMenuController menu, string name, bool me)
        {
            owner = menu;
            playerName = name;
            label.text = name;
            background.color = me ? Theme.Hex("0B5C40") : Color.white;
            label.color = me ? Theme.Hex("F6E3A1") : Theme.Hex("2B2116");
        }

        /// <summary>Butona tiklaninca (Inspector > Button > OnClick).</summary>
        public void Select()
        {
            if (owner != null) owner.SelectPlayer(playerName);
        }

        public void Build()
        {
            var rt = (RectTransform)transform;
            rt.sizeDelta = new Vector2(186, 48);
            background = gameObject.GetComponent<Image>();
            if (background == null) background = gameObject.AddComponent<Image>();
            var lib = AssetLibrary.I;
            background.sprite = lib.kitButton != null ? lib.kitButton : (lib.label != null ? lib.label : UIFactory.Rounded);
            background.type = Image.Type.Sliced;
            background.pixelsPerUnitMultiplier = lib.kitButton != null ? 2f : 1.5f;
            button = gameObject.AddComponent<Button>();
            button.targetGraphic = background;
            var nav = button.navigation;
            nav.mode = Navigation.Mode.None;
            button.navigation = nav;
            gameObject.AddComponent<ButtonSound>();
            UIFactory.Bind(button.onClick, Select);
            label = UIFactory.Label(transform, "Oyuncu", 18, Theme.Ink, TextAlignmentOptions.Center, true);
            label.font = UIFactory.TitleFont;
            gameObject.AddComponent<HoverScale>().scale = 1.04f;
            UIFactory.Stretch(label.rectTransform);
        }
    }
}
