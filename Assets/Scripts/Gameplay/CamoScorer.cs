using UnityEngine;

namespace Renkalemun
{
    public class CamoResult
    {
        /// <summary>0-1 arasi toplam kamuflaj orani (olcumlerin agirlikli ortalamasi x tek renk cezasi).</summary>
        public float camo;
        /// <summary>Renk uyumu: yakindan bakinca renkler (kucuk kaymalara toleransli).</summary>
        public float colorMatch;
        /// <summary>Desen uyumu: tablonun dokusu / firca darbeleri taklit edilmis mi.</summary>
        public float textureMatch;
        /// <summary>Uzaktan (bulanik) bakinca uyum.</summary>
        public float distanceMatch;
        /// <summary>Siluet kenarlarindaki uyum.</summary>
        public float edgeMatch;
        /// <summary>Tek renk cezasi: 1 = ceza yok. Tablo cesitliyken karakter tek duze boyandiysa kuculur.</summary>
        public float flatPenalty = 1f;
        /// <summary>Karakterdeki renk cesitliliginin, altindaki tablonunkine orani.</summary>
        public float variety = 1f;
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
    /// Baykus Bilge'nin gozu. Karakteri tablonun ustune koyup (bilesik goruntu) tablonun kendisiyle karsilastirir.
    /// Insan gozune yakin Lab renk uzayinda dort olcum yapar:
    ///  - Renk uyumu: yerel renk ortalamalari (kagit greni ve 1-2 piksellik kaymalar affedilir),
    ///  - Desen uyumu: firca darbesi olceginde doku miktari ve yapisi (SSIM benzeri),
    ///  - Uzaktan gorunum: kaba bloklarin ortalama rengi,
    ///  - Kenarlar: silueti cevreleyen pencerelerde uyum.
    /// Ayrica tablo rengarenkken karakter tek renge boyandiysa "tek renk cezasi" uygulanir.
    /// Agirliklar ve esikler Oyun Ayarlari > Degerlendirme bolumundedir.
    /// </summary>
    public static class CamoScorer
    {
        static ScoringConfig C => GameSettings.I.scoring;

        /// <summary>Gozun algisina yakin renk farki (redmean), 0-1. (Eski olcum; damlalik ve araclar icin duruyor.)</summary>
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

        static float Smooth(float v, float full, float none)
        {
            if (v <= full) return 1f;
            if (v >= none) return 0f;
            float t = (v - full) / (none - full);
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

        // ---------------------------------------------------------------- renk uzayi

        static float[] linLut;

        static float Lin(byte v)
        {
            if (linLut == null)
            {
                linLut = new float[256];
                for (int i = 0; i < 256; i++)
                {
                    float c = i / 255f;
                    linLut[i] = c <= 0.04045f ? c / 12.92f : Mathf.Pow((c + 0.055f) / 1.055f, 2.4f);
                }
            }
            return linLut[v];
        }

        static float F(float t)
        {
            return t > 0.008856f ? (float)System.Math.Pow(t, 1.0 / 3.0) : 7.787f * t + 16f / 116f;
        }

        /// <summary>sRGB -> CIE Lab (D65).</summary>
        public static void ToLab(Color32 c, out float L, out float A, out float B)
        {
            float r = Lin(c.r), g = Lin(c.g), b = Lin(c.b);
            float X = (r * 0.4124f + g * 0.3576f + b * 0.1805f) / 0.95047f;
            float Y = r * 0.2126f + g * 0.7152f + b * 0.0722f;
            float Z = (r * 0.0193f + g * 0.1192f + b * 0.9505f) / 1.08883f;
            float fx = F(X), fy = F(Y), fz = F(Z);
            L = 116f * fy - 16f;
            A = 500f * (fx - fy);
            B = 200f * (fy - fz);
        }

        // ---------------------------------------------------------------- kutu filtresi (integral goruntu)

        static double[] integral;

        /// <summary>(2r+1)x(2r+1) pencerenin ortalamasi; kenarlarda pencere kirpilir.</summary>
        static float[] BoxMean(float[] src, int S, int r)
        {
            int W = S + 1;
            if (integral == null || integral.Length != W * W) integral = new double[W * W];
            var I = integral;
            for (int x = 0; x < W; x++) I[x] = 0;
            for (int y = 0; y < S; y++)
            {
                double row = 0;
                int o = (y + 1) * W, po = y * W, si = y * S;
                I[o] = 0;
                for (int x = 0; x < S; x++)
                {
                    row += src[si + x];
                    I[o + x + 1] = I[po + x + 1] + row;
                }
            }
            var dst = new float[S * S];
            for (int y = 0; y < S; y++)
            {
                int y0 = Mathf.Max(0, y - r), y1 = Mathf.Min(S, y + r + 1);
                for (int x = 0; x < S; x++)
                {
                    int x0 = Mathf.Max(0, x - r), x1 = Mathf.Min(S, x + r + 1);
                    double s = I[y1 * W + x1] - I[y0 * W + x1] - I[y1 * W + x0] + I[y0 * W + x0];
                    dst[y * S + x] = (float)(s / ((y1 - y0) * (x1 - x0)));
                }
            }
            return dst;
        }

        static float[] Mul(float[] a, float[] b)
        {
            var o = new float[a.Length];
            for (int i = 0; i < a.Length; i++) o[i] = a[i] * b[i];
            return o;
        }

        // ---------------------------------------------------------------- degerlendirme

        public static CamoResult Evaluate(PaintableCharacter ch, PaintingCanvas canvas)
        {
            const int S = CharacterArt.Size;
            int N = S * S;
            var cfg = C;
            var res = new CamoResult();
            res.pixelScores = new float[N];

            // 1) tablo ve bilesik (karakter + tablo) goruntu, Lab
            var pL = new float[N]; var pA = new float[N]; var pB = new float[N];
            var cL = new float[N]; var cA = new float[N]; var cB = new float[N];
            var inside = new bool[N];
            var off = new bool[N];
            int white = 0;
            double n = 0, mr = 0, mg = 0, mb = 0, m2 = 0;
            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    int i = y * S + x;
                    Vector3 wp = ch.PixelToWorld(x + 0.5f, y + 0.5f);
                    float px, py;
                    bool ok = canvas.WorldToPixel(wp, out px, out py);
                    Color32 pc = canvas.GetPixelClamped((int)px, (int)py);
                    float l, a, b;
                    ToLab(pc, out l, out a, out b);
                    pL[i] = l; pA[i] = a; pB[i] = b;
                    if (ch.IsInside(i))
                    {
                        inside[i] = true;
                        res.samples++;
                        res.regionPixels[ch.RegionOf(i)]++;
                        Color32 cc = ch.GetPixel(i);
                        if (cc.r == 255 && cc.g == 255 && cc.b == 255) white++;
                        if (!ok)
                        {
                            off[i] = true;
                            res.outside++;
                        }
                        else
                        {
                            n++;
                            double dr = pc.r - mr, dg = pc.g - mg, dbl = pc.b - mb;
                            mr += dr / n; mg += dg / n; mb += dbl / n;
                            m2 += dr * (pc.r - mr) + dg * (pc.g - mg) + dbl * (pc.b - mb);
                        }
                        ToLab(cc, out l, out a, out b);
                        cL[i] = l; cA[i] = a; cB[i] = b;
                    }
                    else
                    {
                        cL[i] = l; cA[i] = a; cB[i] = b;
                    }
                }
            }
            if (res.samples == 0) return res;
            res.unpainted = (float)white / res.samples;
            double std = n > 1 ? System.Math.Sqrt(m2 / n) : 0.0;
            res.complexity = Mathf.Clamp01((float)(std / 110.0));

            // 2) renk: yerel ortalamalar, tabloda +-tolerans kadar kayma ile en iyi eslesme
            int mrad = Mathf.Clamp(cfg.meanRadius, 1, 6);
            var mcL = BoxMean(cL, S, mrad); var mcA = BoxMean(cA, S, mrad); var mcB = BoxMean(cB, S, mrad);
            var mpL = BoxMean(pL, S, mrad); var mpA = BoxMean(pA, S, mrad); var mpB = BoxMean(pB, S, mrad);
            int tol = Mathf.Clamp(cfg.alignTolerance, 0, 4);
            var color = new float[N];

            // 3) desen: tek piksellik greni yumusat, sonra firca olceginde doku istatistikleri
            var sL = BoxMean(cL, S, 1); var sA = BoxMean(cA, S, 1); var sB = BoxMean(cB, S, 1);
            var tL = BoxMean(pL, S, 1); var tA = BoxMean(pA, S, 1); var tB = BoxMean(pB, S, 1);
            int tr = Mathf.Clamp(cfg.textureRadius, 2, 10);
            var eSL = BoxMean(sL, S, tr); var eTL = BoxMean(tL, S, tr);
            var eSL2 = BoxMean(Mul(sL, sL), S, tr); var eTL2 = BoxMean(Mul(tL, tL), S, tr);
            var eST = BoxMean(Mul(sL, tL), S, tr);
            var eSA = BoxMean(sA, S, tr); var eSA2 = BoxMean(Mul(sA, sA), S, tr);
            var eSB = BoxMean(sB, S, tr); var eSB2 = BoxMean(Mul(sB, sB), S, tr);
            var eTA = BoxMean(tA, S, tr); var eTA2 = BoxMean(Mul(tA, tA), S, tr);
            var eTB = BoxMean(tB, S, tr); var eTB2 = BoxMean(Mul(tB, tB), S, tr);
            float C2 = cfg.textureC * cfg.textureC;
            float wc = Mathf.Clamp01(cfg.contrastWeight);

            var regSum = new double[CharacterArt.RegionCount];
            var regX = new double[CharacterArt.RegionCount];
            var regY = new double[CharacterArt.RegionCount];
            var regW = new double[CharacterArt.RegionCount];
            double colorSum = 0, texSum = 0, edgeSum = 0;
            int edgeN = 0;
            var px_ = new float[N];

            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    int i = y * S + x;
                    if (!inside[i]) continue;
                    float col = 0f, tex = 0f;
                    if (!off[i])
                    {
                        float best = float.MaxValue;
                        for (int oy = -tol; oy <= tol; oy += Mathf.Max(1, tol))
                        {
                            int yy = Mathf.Clamp(y + oy, 0, S - 1);
                            for (int ox = -tol; ox <= tol; ox += Mathf.Max(1, tol))
                            {
                                int j = yy * S + Mathf.Clamp(x + ox, 0, S - 1);
                                float dl = mcL[i] - mpL[j], da = mcA[i] - mpA[j], db = mcB[i] - mpB[j];
                                float d2 = dl * dl + da * da + db * db;
                                if (d2 < best) best = d2;
                            }
                            if (tol == 0) break;
                        }
                        col = Smooth(Mathf.Sqrt(best), cfg.colorFull, cfg.colorNone);

                        float vcL = Mathf.Max(0f, eSL2[i] - eSL[i] * eSL[i]);
                        float vpL = Mathf.Max(0f, eTL2[i] - eTL[i] * eTL[i]);
                        float vcA = Mathf.Max(0f, eSA2[i] - eSA[i] * eSA[i]) + Mathf.Max(0f, eSB2[i] - eSB[i] * eSB[i]);
                        float vpA = Mathf.Max(0f, eTA2[i] - eTA[i] * eTA[i]) + Mathf.Max(0f, eTB2[i] - eTB[i] * eTB[i]);
                        float cov = eST[i] - eSL[i] * eTL[i];
                        float sc = Mathf.Sqrt(vcL + 0.5f * vcA), sp = Mathf.Sqrt(vpL + 0.5f * vpA);
                        float contrast = (2f * sc * sp + C2) / (sc * sc + sp * sp + C2);
                        float structure = Mathf.Clamp01((Mathf.Max(0f, cov) + C2 * 0.5f) / (Mathf.Sqrt(vcL * vpL) + C2 * 0.5f));
                        tex = Mathf.Clamp01(wc * contrast + (1f - wc) * structure);
                    }
                    float p = col * (0.55f + 0.45f * tex);
                    px_[i] = p;
                    colorSum += col;
                    texSum += tex;
                    if (ch.IsEdge(i))
                    {
                        edgeSum += p;
                        edgeN++;
                    }
                }
            }
            res.colorMatch = (float)(colorSum / res.samples);
            res.textureMatch = (float)(texSum / res.samples);
            res.edgeMatch = edgeN > 0 ? (float)(edgeSum / edgeN) : res.colorMatch;

            // 4) uzaktan: kaba blok ortalamalari (bilesik vs tablo)
            int block = Mathf.Clamp(cfg.distanceBlock, 4, 32);
            int bw = S / block;
            double dSum = 0, dW = 0;
            for (int by = 0; by < bw; by++)
            {
                for (int bx = 0; bx < bw; bx++)
                {
                    double sl = 0, sa = 0, sb = 0, ql = 0, qa = 0, qb = 0;
                    int cnt = 0;
                    for (int y = by * block; y < (by + 1) * block; y++)
                    {
                        for (int x = bx * block; x < (bx + 1) * block; x++)
                        {
                            int i = y * S + x;
                            sl += cL[i]; sa += cA[i]; sb += cB[i];
                            ql += pL[i]; qa += pA[i]; qb += pB[i];
                            if (inside[i]) cnt++;
                        }
                    }
                    float frac = cnt / (float)(block * block);
                    if (frac < 0.25f) continue;
                    double k = 1.0 / (block * block);
                    double dl = (sl - ql) * k, da = (sa - qa) * k, db = (sb - qb) * k;
                    float d = (float)System.Math.Sqrt(dl * dl + da * da + db * db);
                    dSum += Smooth(d, cfg.colorFull, cfg.colorNone * 0.9f) * frac;
                    dW += frac;
                }
            }
            float covered = (float)(res.samples - res.outside) / res.samples;
            res.distanceMatch = dW > 0 ? (float)(dSum / dW) * covered : res.colorMatch;

            // 5) tek renk sezgisi: altindaki tablo cesitliyken karakter tek duze mi?
            {
                var vcL = BoxMean(cL, S, 4); var vcA2 = BoxMean(cA, S, 4); var vcB2 = BoxMean(cB, S, 4);
                var vpL2 = BoxMean(pL, S, 4); var vpA2 = BoxMean(pA, S, 4); var vpB2 = BoxMean(pB, S, 4);
                double[] mc = new double[3], mp = new double[3], qc = new double[3], qp = new double[3];
                int k = 0;
                for (int i = 0; i < N; i++)
                {
                    if (!inside[i] || off[i]) continue;
                    k++;
                    mc[0] += vcL[i]; mc[1] += vcA2[i]; mc[2] += vcB2[i];
                    mp[0] += vpL2[i]; mp[1] += vpA2[i]; mp[2] += vpB2[i];
                    qc[0] += vcL[i] * vcL[i]; qc[1] += vcA2[i] * vcA2[i]; qc[2] += vcB2[i] * vcB2[i];
                    qp[0] += vpL2[i] * vpL2[i]; qp[1] += vpA2[i] * vpA2[i]; qp[2] += vpB2[i] * vpB2[i];
                }
                if (k > 50)
                {
                    double varC = 0, varP = 0;
                    for (int c = 0; c < 3; c++)
                    {
                        double a = mc[c] / k, b = mp[c] / k;
                        varC += System.Math.Max(0, qc[c] / k - a * a);
                        varP += System.Math.Max(0, qp[c] / k - b * b);
                    }
                    float sdC = (float)System.Math.Sqrt(varC), sdP = (float)System.Math.Sqrt(varP);
                    res.variety = sdP > 0.001f ? sdC / sdP : 1f;
                    if (sdP > cfg.flatMinVariety)
                    {
                        float floor = Mathf.Clamp01(cfg.flatPenaltyFloor);
                        res.flatPenalty = Mathf.Clamp(floor + (1f - floor) * (res.variety / Mathf.Max(0.05f, cfg.flatVarietyRatio)), floor, 1f);
                    }
                }
            }

            float wSum = Mathf.Max(0.0001f, cfg.colorWeight + cfg.textureWeight + cfg.distanceWeight + cfg.edgeWeight);
            float baseCamo = (res.colorMatch * cfg.colorWeight + res.textureMatch * cfg.textureWeight +
                              res.distanceMatch * cfg.distanceWeight + res.edgeMatch * cfg.edgeWeight) / wSum;
            res.camo = Mathf.Clamp01(baseCamo * res.flatPenalty);

            // 6) isi haritasi, bolgeler ve en cok goze batan yer
            for (int y = 0; y < S; y++)
            {
                for (int x = 0; x < S; x++)
                {
                    int i = y * S + x;
                    if (!inside[i]) continue;
                    float p = px_[i] * res.flatPenalty;
                    res.pixelScores[i] = p;
                    int reg = ch.RegionOf(i);
                    regSum[reg] += p;
                    double vis = 1.0 - p;
                    regX[reg] += x * vis;
                    regY[reg] += y * vis;
                    regW[reg] += vis;
                }
            }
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
            return res;
        }
    }
}
