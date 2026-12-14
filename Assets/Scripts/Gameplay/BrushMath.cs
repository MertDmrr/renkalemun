using UnityEngine;

namespace Renkalemun
{
    public enum BrushKind
    {
        Pencil,
        Pastel,
        Marker,
        Watercolor,
        Eraser
    }

    /// <summary>
    /// Fircalarin piksel basina ortme (kaplama) hesabi. Karakter boyamasi ve firca onizlemesi ayni formulleri kullanir.
    ///  - Kuru boya: sert kenar + kagit dokusu (tanecikli), ust uste gecince koyulasir.
    ///  - Pastel boya: kalin, mumlu, puruzlu kenar; kagidin cukurlarinda kucuk bosluklar kalir.
    ///  - Keceli kalem: sert kenar, duz ve dolgun renk.
    ///  - Sulu boya: yumusak kenar, saydam, lekeli; firca izinin kenarinda hafif koyulasma.
    ///  - Silgi: sert kenar, beyaza dondurur.
    /// </summary>
    public static class BrushMath
    {
        static float Hash(int x, int y)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393 + y * 668265263);
                h = (h ^ (h >> 13)) * 1274126177u;
                h ^= h >> 16;
                return (h & 0xFFFFFF) / 16777215f;
            }
        }

        /// <summary>Kagit dokusu: kuru boyanin tanecikli gorunumu (0.35 - 1).</summary>
        public static float Grain(int x, int y)
        {
            float n = Hash(x, y) * 0.55f + Hash(x / 2 + 31, y / 3 + 17) * 0.45f;
            return 0.35f + 0.65f * n;
        }

        /// <summary>Dusuk frekansli deger gurultusu (0 - 1).</summary>
        public static float ValueNoise(int x, int y, int cell, int seed)
        {
            int cx = Mathf.FloorToInt((float)x / cell), cy = Mathf.FloorToInt((float)y / cell);
            float fx = (float)x / cell - cx, fy = (float)y / cell - cy;
            fx = fx * fx * (3f - 2f * fx);
            fy = fy * fy * (3f - 2f * fy);
            float a = Hash(cx + seed, cy), b = Hash(cx + 1 + seed, cy), c = Hash(cx + seed, cy + 1), d = Hash(cx + 1 + seed, cy + 1);
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
        }

        /// <summary>Sulu boya lekeleri: dusuk frekansli deger gurultusu (0.7 - 1).</summary>
        public static float Blotch(int x, int y)
        {
            const int cell = 18;
            int cx = Mathf.FloorToInt((float)x / cell), cy = Mathf.FloorToInt((float)y / cell);
            float fx = (float)x / cell - cx, fy = (float)y / cell - cy;
            fx = fx * fx * (3f - 2f * fx);
            fy = fy * fy * (3f - 2f * fy);
            float a = Hash(cx + 101, cy + 7), b = Hash(cx + 102, cy + 7), c = Hash(cx + 101, cy + 8), d = Hash(cx + 102, cy + 8);
            float v = Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
            return 0.7f + 0.3f * v;
        }

        static float SmoothStep(float e0, float e1, float x)
        {
            float t = Mathf.Clamp01((x - e0) / (e1 - e0));
            return t * t * (3f - 2f * t);
        }

        /// <summary>Firca merkezine uzakligi dist olan piksel icin 0-1 ortme degeri.</summary>
        public static float Coverage(BrushKind kind, float dist, float radius, float opacity, int x, int y)
        {
            switch (kind)
            {
                case BrushKind.Pencil:
                {
                    float edge = Mathf.Clamp01(radius + 0.5f - dist);
                    return edge * opacity * Grain(x, y);
                }
                case BrushKind.Pastel:
                {
                    float rough = radius * (0.82f + 0.18f * ValueNoise(x, y, 4, 977));
                    float edge = Mathf.Clamp01(rough + 0.5f - dist);
                    float wax = SmoothStep(0.22f, 0.42f, Grain(x, y));
                    return edge * opacity * wax;
                }
                case BrushKind.Marker:
                {
                    float edge = Mathf.Clamp01(radius + 0.5f - dist);
                    return edge * opacity;
                }
                case BrushKind.Watercolor:
                {
                    float t = dist / Mathf.Max(0.5f, radius);
                    if (t >= 1f) return 0f;
                    float soft = 1f - SmoothStep(0.4f, 1f, t);
                    float rim = SmoothStep(0.65f, 0.92f, t) * (1f - SmoothStep(0.92f, 1f, t)) * 0.35f;
                    return Mathf.Clamp01((soft * 0.85f + rim) * opacity * Blotch(x, y));
                }
                default:
                {
                    float edge = Mathf.Clamp01(radius + 0.5f - dist);
                    return edge * opacity;
                }
            }
        }

        /// <summary>Pastel boya alttaki renkle biraz karisir (0 = hic, 1 = tamamen).</summary>
        public static float Smudge(BrushKind kind)
        {
            return kind == BrushKind.Pastel ? 0.12f : 0f;
        }

        /// <summary>Damga araligi: sulu boya daha sik damgalanir.</summary>
        public static float Spacing(BrushKind kind, float radius)
        {
            float k = kind == BrushKind.Watercolor ? 0.18f : 0.28f;
            return Mathf.Max(0.5f, radius * k);
        }
    }
}
