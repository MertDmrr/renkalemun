using UnityEngine;

namespace Renkalemun
{
    /// <summary>Kod icinden gorsellere kisa erisim. Asil kayitlar Resources/VarlikKutuphanesi'ndedir.</summary>
    public static class GameAssets
    {
        static AssetLibrary L => AssetLibrary.I;

        public static Sprite Logo => L.logo;
        public static Sprite LogoWhite => L.logoWhite;
        public static Sprite MenuBackground => L.menuBackground;
        public static Sprite Wall => L.galleryWall;
        public static Sprite FigureColorful => L.figureColorful;
        public static Sprite FigureWhite => L.figureWhite;

        public static Sprite Icon(string name)
        {
            return L.Icon(name);
        }

        public static Sprite PoseThumb(int pose)
        {
            return L.PoseThumb(pose);
        }

        public static Sprite ToolIcon(PaintTool t)
        {
            return GameSettings.I.Tool(t).icon;
        }
    }
}
