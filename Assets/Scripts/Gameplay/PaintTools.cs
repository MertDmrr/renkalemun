using UnityEngine;

namespace Renkalemun
{
    /// <summary>Boyama araclari. Sira, 1-6 kisayol tuslariyla aynidir.</summary>
    public enum PaintTool
    {
        KuruBoya,
        PastelBoya,
        KeceliKalem,
        SuluBoya,
        Silgi,
        Damlalik
    }

    /// <summary>Arac bilgilerine kisa erisim (degerler Oyun Ayarlari > Araclar listesinden gelir).</summary>
    public static class ToolInfo
    {
        public static readonly PaintTool[] All =
        {
            PaintTool.KuruBoya, PaintTool.PastelBoya, PaintTool.KeceliKalem, PaintTool.SuluBoya, PaintTool.Silgi, PaintTool.Damlalik
        };

        /// <summary>Renkli iz birakan araclar (kalem kutusu olanlar).</summary>
        public static readonly PaintTool[] Coloring =
        {
            PaintTool.KuruBoya, PaintTool.PastelBoya, PaintTool.KeceliKalem, PaintTool.SuluBoya
        };

        static GameSettings S => GameSettings.I;

        public static ToolConfig Config(PaintTool t)
        {
            return S.Tool(t);
        }

        public static string Name(PaintTool t)
        {
            return S.Tool(t).displayName;
        }

        public static string Description(PaintTool t)
        {
            return S.Tool(t).description;
        }

        public static BrushKind Kind(PaintTool t)
        {
            return t == PaintTool.Silgi ? BrushKind.Eraser : S.Tool(t).brush;
        }

        public static float DefaultSize(PaintTool t)
        {
            return S.Tool(t).defaultSize;
        }

        public static float DefaultOpacity(PaintTool t)
        {
            return S.Tool(t).defaultOpacity;
        }

        /// <summary>Damlalik disindaki her arac firca gibi boyar (silgi dahil).</summary>
        public static bool IsBrush(PaintTool t)
        {
            return t != PaintTool.Damlalik;
        }

        /// <summary>Renkli iz birakan arac mi (kalem kutusu var mi)?</summary>
        public static bool IsColoring(PaintTool t)
        {
            return t != PaintTool.Damlalik && t != PaintTool.Silgi;
        }

        public static int Index(PaintTool t)
        {
            return System.Array.IndexOf(All, t);
        }

        public static float MinSize => S.minBrushSize;
        public static float MaxSize => S.maxBrushSize;
    }

    public static class Palette
    {
        public static int Count => GameSettings.I.PaletteCount;

        public static Color32 Get(int i)
        {
            return GameSettings.I.PaletteColor(i);
        }

        public static string Name(int i)
        {
            return GameSettings.I.PaletteName(i);
        }

        /// <summary>Ton: eksi deger koyulastirir, arti deger acar.</summary>
        public static Color32 Adjust(Color32 baseColor, float tone)
        {
            Color c = baseColor;
            if (tone > 0f) c = Color.Lerp(c, Color.white, tone);
            else if (tone < 0f) c = Color.Lerp(c, Color.black, -tone);
            c.a = 1f;
            return c;
        }
    }
}
