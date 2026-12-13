using UnityEngine;

namespace Renkalemun
{
    public class CamoResult
    {
        /// <summary>0-1 arasi toplam kamuflaj orani (asagidaki uc olcumun agirlikli ortalamasi).</summary>
        public float camo;
        /// <summary>Piksel piksel renk uyumu.</summary>
        public float colorMatch;
        /// <summary>Uzaktan (bulanik) bakinca uyum.</summary>
        public float distanceMatch;
        /// <summary>Siluet kenarlarindaki uyum.</summary>
        public float edgeMatch;
        /// <summary>Hic boyanmamis (bembeyaz) kalan oran.</summary>
        public float unpainted;
        /// <summary>0-1 arasi: saklanilan bolgenin ne kadar detayli/renkli oldugu.</summary>
        public float complexity;
        /// <summary>Bolge basina uyum (Kafa, Govde, Kollar, Bacaklar); -1 = o pozda yok.</summary>
        public float[] regions = new float[CharacterArt.RegionCount];
        public int[] regionPixels = new int[CharacterArt.RegionCount];
        /// <summary>En cok goze batan bolge.</summary>
        public int weakestRegion = -1;
        /// <summary>Isi haritasi icin piksel basina skor.</summary>
        public float[] pixelScores;
        /// <summary>En cok goze batan bolgenin karakter pikselindeki merkezi (buyutec oraya gider).</summary>
        public Vector2 weakestCenterPixel;
        public int samples;
        public int outside;
    }

    /// <summary>
    /// Karakterin her pikselini altindaki tablo pikseliyle karsilastirip kamuflaji olcer.
    /// Uc olcum: renk uyumu (yakindan), uzaktan gorunum (bloklarin ortalamasi), kenarlar (siluet).
    /// Agirliklar ve esikler Oyun Ayarlari > Degerlendirme bolumundedir.
    /// </summary>
    public static class CamoScorer
    {
        static ScoringConfig C => GameSettings.I.scoring;

        /// <summary>Gozun algisina yakin renk farki (redmean), 0-1.</summary>
        public static float Distance(Color32 a, Color32 b)
        {
            float rm = (a.r + b.r) * 0.5f;
            float dr = a.r - b.r, dg = a.g - b.g, db = a.b - b.b;
            float d = Mathf.Sqrt((2f + rm / 256f) * dr * dr + 4f * dg * dg + (2f + (255f - rm) / 256f) * db * db);
            return d / 765f;
        }

        public static float PixelScore(float d)
        {
            float full = C.fullMatch, none = Mathf.Max(C.fullMatch + 0.001f, C.noMatch);
            if (d <= full) return 1f;
            if (d >= none) return 0f;
            float t = (d - full) / (none - full);
            return 1f - t * t * (3f - 2f * t);
        }

        /// <summary>1-3 yildiz: esik = 1 yildiz, ustune cikildikca 2 ve 3 yildiz.</summary>
        public static int Stars(float camo, float threshold)
        {
            if (camo < threshold) return 0;
            if (camo >= StarThreshold(3, threshold)) return 3;
            if (camo >= StarThreshold(2, threshold)) return 2;
            return 1;
        }

        public static float StarThreshold(int star, float threshold)
        {
            if (star <= 1) return threshold;
            if (star == 2) return threshold + (1f - threshold) * C.star2Factor;
            return threshold + (1f - threshold) * C.star3Factor;
        }

        public static CamoResult Evaluate(PaintableCharacter ch, PaintingCanvas canvas)
        {
            const int S = CharacterArt.Size;
            var cfg = C;
            var res = new CamoResult();
            res.pixelScores = new float[S * S];
            int block = Mathf.Clamp(cfg.distanceBlock, 2, 64);
            int bw = (S + block - 1) / block;
            var bCount = new int[bw * bw];
            var bChar = new Vector3[bw * bw];
            var bPaint = new Vector3[bw * bw];
            var regSum = new double[CharacterArt.RegionCount];
            var regX = new double[CharacterArt.RegionCount];
            var regY = new double[CharacterArt.RegionCount];
            var regW = new double[CharacterArt.RegionCount];

            double total = 0, edgeTotal = 0;
            int edgeN = 0, white = 0;
            double n = 0, mr = 0, mg = 0, mb = 0, m2 = 0;

            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    int i = y * S + x;
                    if (!ch.IsInside(i)) continue;
                    res.samples++;
                    int reg = ch.RegionOf(i);
                    res.regionPixels[reg]++;
                    Color32 cc = ch.GetPixel(i);
                    if (cc.r == 255 && cc.g == 255 && cc.b == 255) white++;
                    bool edge = ch.IsEdge(i);

                    Vector3 wp = ch.PixelToWorld(x + 0.5f, y + 0.5f);
                    float px, py;
                    float score = 0f;
                    if (!canvas.WorldToPixel(wp, out px, out py))
                    {
                        res.outside++;
                    }
                    else
                    {
                        int cx = (int)px, cy = (int)py;
                        float best = 1f;
                        for (int oy = -1; oy <= 1; oy++)
                        {
                            for (int ox = -1; ox <= 1; ox++)
                            {
                                float d = Distance(cc, canvas.GetPixelClamped(cx + ox, cy + oy));
                                if (d < best) best = d;
                            }
                        }
                        score = PixelScore(best);

                        Color32 pc = canvas.GetPixelClamped(cx, cy);
                        int bi = (y / block) * bw + (x / block);
                        bCount[bi]++;
                        bChar[bi] += new Vector3(cc.r, cc.g, cc.b);
                        bPaint[bi] += new Vector3(pc.r, pc.g, pc.b);

                        n++;
                        double dr = pc.r - mr, dg = pc.g - mg, dbl = pc.b - mb;
                        mr += dr / n;
                        mg += dg / n;
                        mb += dbl / n;
                        m2 += dr * (pc.r - mr) + dg * (pc.g - mg) + dbl * (pc.b - mb);
                    }

                    res.pixelScores[i] = score;
                    total += score;
                    regSum[reg] += score;
                    if (edge)
                    {
                        edgeTotal += score;
                        edgeN++;
                    }
                    // Goze batma agirligi: kotu boyanmis piksellerin merkezi
                    double vis = 1.0 - score;
                    regX[reg] += x * vis;
                    regY[reg] += y * vis;
                    regW[reg] += vis;
                }
            }

            if (res.samples == 0) return res;

            res.colorMatch = (float)(total / res.samples);
            res.edgeMatch = edgeN > 0 ? (float)(edgeTotal / edgeN) : res.colorMatch;
            res.unpainted = (float)white / res.samples;

            double dSum = 0, dW = 0;
            int minFill = Mathf.Max(1, block * block / 4);
            for (int b = 0; b < bCount.Length; b++)
            {
                if (bCount[b] < minFill) continue;
                Vector3 ca = bChar[b] / bCount[b], pa = bPaint[b] / bCount[b];
                var c1 = new Color32((byte)ca.x, (byte)ca.y, (byte)ca.z, 255);
                var c2 = new Color32((byte)pa.x, (byte)pa.y, (byte)pa.z, 255);
                dSum += PixelScore(Distance(c1, c2)) * bCount[b];
                dW += bCount[b];
            }
            float covered = res.samples > 0 ? (float)(res.samples - res.outside) / res.samples : 0f;
            res.distanceMatch = dW > 0 ? (float)(dSum / dW) * covered : res.colorMatch;

            float wSum = Mathf.Max(0.0001f, cfg.colorWeight + cfg.distanceWeight + cfg.edgeWeight);
            res.camo = Mathf.Clamp01((res.colorMatch * cfg.colorWeight + res.distanceMatch * cfg.distanceWeight + res.edgeMatch * cfg.edgeWeight) / wSum);

            float worst = 2f;
            for (int r = 0; r < CharacterArt.RegionCount; r++)
            {
                if (res.regionPixels[r] < 30)
                {
                    res.regions[r] = -1f;
                    continue;
                }
                res.regions[r] = (float)(regSum[r] / res.regionPixels[r]);
                if (res.regions[r] < worst)
                {
                    worst = res.regions[r];
                    res.weakestRegion = r;
                }
            }
            if (res.weakestRegion >= 0)
            {
                int r = res.weakestRegion;
                res.weakestCenterPixel = regW[r] > 0.0001 ? new Vector2((float)(regX[r] / regW[r]), (float)(regY[r] / regW[r])) : new Vector2(S * 0.5f, S * 0.5f);
            }

            double std = n > 1 ? System.Math.Sqrt(m2 / n) : 0.0;
            res.complexity = Mathf.Clamp01((float)(std / 110.0));
            return res;
        }
    }
}
