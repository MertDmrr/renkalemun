using UnityEngine;

namespace Renkalemun
{
    /// <summary>
    /// Renk: porselen gorunumlu beyaz manken. Alti poz kodla (mesafe alanlariyla) cizilir.
    /// Cikti katmanlari: govde maskesi (boyanabilir alan), cizgiler (kontur, yuz, eklemler), golge.
    /// Sekiller 256 birimlik bir koordinat sisteminde tanimlidir; doku Size pikseldir.
    /// </summary>
    public static class CharacterArt
    {
        public const int Size = 384;
        const float Unit = 256f / Size;
        public const int PoseCount = 6;
        public static readonly string[] PoseNames = { "Ayakta", "Yıldız", "Çömel", "Top", "Uzan", "Koşu" };

        /// <summary>Degerlendirmede kullanilan vucut bolgeleri.</summary>
        public const int RegionCount = 4;
        public static readonly string[] RegionNames = { "Kafa", "Gövde", "Kollar", "Bacaklar" };
        /// <summary>"... gordum" cumleleri icin iyelikli halleri.</summary>
        public static readonly string[] RegionNamesYour = { "kafanı", "gövdeni", "kollarını", "bacaklarını" };

        struct Acc
        {
            public float d, best;
            public int region;
            bool init;

            public void Add(float pd, int reg, float k)
            {
                if (!init)
                {
                    d = pd;
                    best = pd;
                    region = reg;
                    init = true;
                    return;
                }
                d = SMin(d, pd, k);
                if (pd < best)
                {
                    best = pd;
                    region = reg;
                }
            }
        }

        static readonly Vector2 Light = new Vector2(-0.55f, 0.8f).normalized;

        public static void Build(int pose, byte[] mask, byte[] outline, byte[] shade, byte[] region = null)
        {
            int n = Size * Size;
            var dist = new float[n];
            var det = new float[n];
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    float px = (x + 0.5f) * Unit, py = (y + 0.5f) * Unit;
                    float d, dd;
                    int reg;
                    Shape(pose, px, py, out d, out dd, out reg);
                    dist[y * Size + x] = d;
                    det[y * Size + x] = dd;
                    if (region != null) region[y * Size + x] = (byte)reg;
                }
            }

            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    int i = y * Size + x;
                    float d = dist[i];
                    float dp = d / Unit;
                    float a = Mathf.Clamp01(0.5f - dp);
                    mask[i] = (byte)Mathf.RoundToInt(a * 255f);

                    float edge = Mathf.Clamp01(1.2f - Mathf.Abs(dp + 0.6f)) * 0.85f;
                    float dl = a > 0.5f ? Mathf.Clamp01(0.5f - det[i] / Unit) : 0f;
                    outline[i] = (byte)Mathf.RoundToInt(Mathf.Max(edge, dl) * 255f);

                    if (a <= 0f)
                    {
                        shade[i] = 0;
                        continue;
                    }
                    int xl = x > 0 ? i - 1 : i, xr = x < Size - 1 ? i + 1 : i;
                    int yd = y > 0 ? i - Size : i, yu = y < Size - 1 ? i + Size : i;
                    float gx = (dist[xr] - dist[xl]) * 0.5f;
                    float gy = (dist[yu] - dist[yd]) * 0.5f;
                    float gl = Mathf.Sqrt(gx * gx + gy * gy) + 1e-6f;
                    float facing = (gx / gl) * Light.x + (gy / gl) * Light.y;
                    float depth = Mathf.Clamp01(-d / 10f);
                    float rim = Mathf.Pow(1f - depth, 1.6f);
                    float s = Mathf.Clamp(rim * (0.55f - 0.55f * facing) * 0.42f + (1f - depth) * 0.05f, 0f, 0.45f);
                    shade[i] = (byte)Mathf.RoundToInt(s * 255f);
                }
            }
        }

        static void Shape(int pose, float x, float y, out float d, out float det, out int region)
        {
            float b;
            var a = new Acc();
            switch (pose)
            {
                default:
                case 0: // Ayakta
                    b = 100f;
                    a.Add(Torso(x, y, 128, b, 0), 1, 0);
                    a.Add(Circle(x, y, 128, b + 112, 25), 0, 5);
                    a.Add(Arm(x, y, 101, b + 66, 90, b + 34, 85, b + 4, 84, b - 7, 0f), 2, 3);
                    a.Add(Arm(x, y, 155, b + 66, 166, b + 34, 171, b + 4, 172, b - 7, 0f), 2, 3);
                    a.Add(Leg(x, y, 117, b - 3, 114, b - 45, 113, b - 86, 107, b - 92, 12.5f, 6.2f), 3, 4);
                    a.Add(Leg(x, y, 139, b - 3, 142, b - 45, 143, b - 86, 149, b - 92, 12.5f, 6.2f), 3, 4);
                    det = Mathf.Min(Face(x, y, 128, b + 112, 25, false), Joints(x, y, 90, b + 34, 166, b + 34, 114, b - 45, 142, b - 45));
                    break;

                case 1: // Yildiz
                    b = 100f;
                    a.Add(Torso(x, y, 128, b, 0), 1, 0);
                    a.Add(Circle(x, y, 128, b + 112, 25), 0, 5);
                    a.Add(Arm(x, y, 103, b + 66, 74, b + 86, 48, b + 104, 40, b + 110, 0.9f), 2, 4);
                    a.Add(Arm(x, y, 153, b + 66, 182, b + 86, 208, b + 104, 216, b + 110, -0.9f), 2, 4);
                    a.Add(Leg(x, y, 117, b - 3, 97, b - 45, 80, b - 84, 73, b - 91, 12.5f, 6.2f), 3, 4);
                    a.Add(Leg(x, y, 139, b - 3, 159, b - 45, 176, b - 84, 183, b - 91, 12.5f, 6.2f), 3, 4);
                    det = Mathf.Min(Face(x, y, 128, b + 112, 25, false), Joints(x, y, 74, b + 86, 182, b + 86, 97, b - 45, 159, b - 45));
                    break;

                case 2: // Comel
                    b = 72f;
                    a.Add(Torso(x, y, 128, b, 0), 1, 0);
                    a.Add(Circle(x, y, 128, b + 110, 25), 0, 5);
                    a.Add(Leg(x, y, 116, b - 5, 80, b + 14, 88, b - 46, 84, b - 53, 13f, 6.5f), 3, 5);
                    a.Add(Leg(x, y, 140, b - 5, 176, b + 14, 168, b - 46, 172, b - 53, 13f, 6.5f), 3, 5);
                    a.Add(Arm(x, y, 103, b + 64, 80, b + 40, 92, b + 16, 96, b + 10, -0.6f), 2, 4);
                    a.Add(Arm(x, y, 153, b + 64, 176, b + 40, 164, b + 16, 160, b + 10, 0.6f), 2, 4);
                    det = Mathf.Min(Face(x, y, 128, b + 110, 25, false), Joints(x, y, 80, b + 14, 176, b + 14, 80, b + 40, 176, b + 40));
                    break;

                case 3: // Top
                    a.Add(Ellipse(x, y, 118, 104, 50, 44), 1, 0);
                    a.Add(Circle(x, y, 168, 142, 24), 0, 8);
                    a.Add(Ellipse(x, y, 150, 94, 30, 22), 3, 8);
                    a.Add(Ellipse(x, y, 162, 61, 22, 9), 3, 6);
                    det = Mathf.Min(Face(x, y, 168, 142, 24, true), Arc(x, y, 140, 98, 26, 0.9f, 300, 150));
                    det = Mathf.Min(det, Ring(x, y, 166, 104, 4f, 0.7f));
                    break;

                case 4: // Uzan: ayakta pozunun 90 derece donmus hali
                    Shape(0, y, 256f - x, out d, out det, out region);
                    return;

                case 5: // Kosu
                    b = 104f;
                    a.Add(Torso(x, y, 128, b, 6), 1, 0);
                    a.Add(Circle(x, y, 141, b + 111, 25), 0, 5);
                    a.Add(Arm(x, y, 150, b + 64, 171, b + 42, 188, b + 58, 194, b + 64, -0.7f), 2, 4);
                    a.Add(Arm(x, y, 110, b + 64, 92, b + 42, 76, b + 26, 70, b + 19, 0.7f), 2, 4);
                    a.Add(Leg(x, y, 136, b - 3, 163, b - 30, 152, b - 66, 160, b - 73, 12.5f, 6.2f), 3, 4);
                    a.Add(Leg(x, y, 120, b - 3, 104, b - 44, 80, b - 74, 72, b - 80, 12f, 6f), 3, 4);
                    det = Mathf.Min(Face(x, y, 141, b + 111, 25, false), Joints(x, y, 171, b + 42, 92, b + 42, 163, b - 30, 104, b - 44));
                    break;
            }
            d = a.d;
            region = a.region;
        }

        // ---- Parcalar ----

        static float Torso(float x, float y, float cx, float b, float lean)
        {
            float chest = Ellipse(x, y, cx + lean, b + 50, 28, 24);
            float waist = Ellipse(x, y, cx + lean * 0.5f, b + 24, 19, 16);
            float pelvis = Ellipse(x, y, cx, b, 23, 14.5f);
            float d = SMin(chest, waist, 12);
            d = SMin(d, pelvis, 10);
            return SMin(d, Capsule(x, y, cx + lean, b + 72, cx + lean * 1.2f, b + 88, 7.5f, 7.5f), 5);
        }

        static float Arm(float x, float y, float sx, float sy, float ex, float ey, float wx, float wy, float hx, float hy, float ang)
        {
            float d = SMin(Capsule(x, y, sx, sy, ex, ey, 8.5f, 7f), Capsule(x, y, ex, ey, wx, wy, 7f, 5.8f), 3);
            float c = Mathf.Cos(ang), s = Mathf.Sin(ang);
            float xr = (x - hx) * c + (y - hy) * s;
            float yr = -(x - hx) * s + (y - hy) * c;
            return SMin(d, Ellipse(xr, yr, 0, 0, 7.5f, 9.5f), 3);
        }

        static float Leg(float x, float y, float hx, float hy, float kx, float ky, float ax, float ay, float fx, float fy, float frx, float fry)
        {
            float d = SMin(Capsule(x, y, hx, hy, kx, ky, 11.5f, 9.5f), Capsule(x, y, kx, ky, ax, ay, 9.5f, 7.5f), 3);
            return SMin(d, Ellipse(x, y, fx, fy, frx, fry), 3);
        }

        static float Face(float x, float y, float hx, float hy, float r, bool side)
        {
            if (side)
            {
                float e = Circle(x, y, hx + r * 0.42f, hy + r * 0.12f, r * 0.10f);
                float m = Arc(x, y, hx + r * 0.34f, hy - r * 0.1f, r * 0.28f, 0.75f, 275, 345);
                return Mathf.Min(e, m);
            }
            float e1 = Circle(x, y, hx - r * 0.34f, hy + r * 0.08f, r * 0.105f);
            float e2 = Circle(x, y, hx + r * 0.34f, hy + r * 0.08f, r * 0.105f);
            float mouth = Arc(x, y, hx, hy - r * 0.06f, r * 0.34f, 0.75f, 210, 330);
            return Mathf.Min(Mathf.Min(e1, e2), mouth);
        }

        static float Joints(float x, float y, float ax, float ay, float bx, float by, float cx, float cy, float dx, float dy)
        {
            float a = Ring(x, y, ax, ay, 3.6f, 0.7f);
            float b = Ring(x, y, bx, by, 3.6f, 0.7f);
            float c = Ring(x, y, cx, cy, 3.6f, 0.7f);
            float d = Ring(x, y, dx, dy, 3.6f, 0.7f);
            return Mathf.Min(Mathf.Min(a, b), Mathf.Min(c, d));
        }

        // ---- Mesafe fonksiyonlari (icerisi negatif) ----

        static float Circle(float x, float y, float cx, float cy, float r)
        {
            float dx = x - cx, dy = y - cy;
            return Mathf.Sqrt(dx * dx + dy * dy) - r;
        }

        static float Ring(float x, float y, float cx, float cy, float r, float w)
        {
            return Mathf.Abs(Circle(x, y, cx, cy, 0f) - r) - w;
        }

        static float Ellipse(float x, float y, float cx, float cy, float rx, float ry)
        {
            float dx = x - cx, dy = y - cy;
            float k0 = Mathf.Sqrt((dx / rx) * (dx / rx) + (dy / ry) * (dy / ry));
            float k1 = Mathf.Sqrt((dx / (rx * rx)) * (dx / (rx * rx)) + (dy / (ry * ry)) * (dy / (ry * ry)));
            if (k1 < 1e-5f) return -Mathf.Min(rx, ry);
            return k0 * (k0 - 1f) / k1;
        }

        static float Capsule(float x, float y, float ax, float ay, float bx, float by, float ra, float rb)
        {
            float pax = x - ax, pay = y - ay, bax = bx - ax, bay = by - ay;
            float h = Mathf.Clamp01((pax * bax + pay * bay) / (bax * bax + bay * bay));
            float qx = pax - bax * h, qy = pay - bay * h;
            return Mathf.Sqrt(qx * qx + qy * qy) - (ra + (rb - ra) * h);
        }

        static float Arc(float x, float y, float cx, float cy, float r, float w, float a0, float a1)
        {
            float dx = x - cx, dy = y - cy;
            float ang = Mathf.Atan2(dy, dx) * Mathf.Rad2Deg;
            ang = (ang % 360f + 360f) % 360f;
            float span = ((a1 - a0) % 360f + 360f) % 360f;
            float rel = ((ang - a0) % 360f + 360f) % 360f;
            if (rel <= span) return Mathf.Abs(Mathf.Sqrt(dx * dx + dy * dy) - r) - w;
            float e0x = cx + r * Mathf.Cos(a0 * Mathf.Deg2Rad), e0y = cy + r * Mathf.Sin(a0 * Mathf.Deg2Rad);
            float e1x = cx + r * Mathf.Cos(a1 * Mathf.Deg2Rad), e1y = cy + r * Mathf.Sin(a1 * Mathf.Deg2Rad);
            float d0 = Mathf.Sqrt((x - e0x) * (x - e0x) + (y - e0y) * (y - e0y));
            float d1 = Mathf.Sqrt((x - e1x) * (x - e1x) + (y - e1y) * (y - e1y));
            return Mathf.Min(d0, d1) - w;
        }

        static float SMin(float a, float b, float k)
        {
            float h = Mathf.Clamp01(0.5f + 0.5f * (b - a) / k);
            return Mathf.Lerp(b, a, h) - k * h * (1f - h);
        }
    }
}
