using UnityEngine;

namespace Renkalemun
{
    /// <summary>
    /// Kodla uretilen yardimci gorseller: deneme tablosu, cerceve, firca imleci.
    /// </summary>
    public static class ProceduralArt
    {
        static Sprite frameSprite, ringSprite;

        /// <summary>Gercek tablolar eklenene kadar kullanilan basit cocuk resmi.</summary>
        public static Texture2D TestPainting(int w = 1024, int h = 640)
        {
            var px = new Color32[w * h];
            Color32 sky = new Color32(126, 200, 240, 255);
            Color32 grass = new Color32(120, 196, 72, 255);
            Color32 hill = new Color32(70, 160, 70, 255);
            Color32 sun = new Color32(255, 214, 40, 255);
            Color32 wall = new Color32(228, 60, 52, 255);
            Color32 roof = new Color32(120, 70, 40, 255);
            Color32 door = new Color32(250, 170, 40, 255);
            Color32 cloud = new Color32(250, 250, 255, 255);
            Color32 flower = new Color32(240, 120, 190, 255);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float fx = (float)x / w, fy = (float)y / h;
                    Color32 c = sky;
                    float hill1 = 0.36f + 0.06f * Mathf.Sin(fx * 6.0f + 0.5f);
                    float hill2 = 0.26f + 0.05f * Mathf.Sin(fx * 9.0f + 2.0f);
                    if (fy < hill1) c = hill;
                    if (fy < hill2) c = grass;
                    if (Dist(fx * w, fy * h, w * 0.82f, h * 0.80f) < h * 0.10f) c = sun;
                    if (Dist(fx * w, fy * h, w * 0.25f, h * 0.80f) < h * 0.06f ||
                        Dist(fx * w, fy * h, w * 0.30f, h * 0.83f) < h * 0.075f ||
                        Dist(fx * w, fy * h, w * 0.35f, h * 0.80f) < h * 0.055f) c = cloud;
                    // ev
                    if (fx > 0.52f && fx < 0.72f && fy > 0.18f && fy < 0.42f) c = wall;
                    float roofTop = 0.58f - Mathf.Abs(fx - 0.62f) * 1.6f;
                    if (fx > 0.49f && fx < 0.75f && fy >= 0.42f && fy < roofTop) c = roof;
                    if (fx > 0.595f && fx < 0.645f && fy > 0.18f && fy < 0.32f) c = door;
                    // cicekler
                    for (int k = 0; k < 6; k++)
                    {
                        float cxp = 0.06f + k * 0.075f;
                        if (Dist(fx * w, fy * h, cxp * w, h * (0.14f + 0.03f * (k % 2))) < h * 0.025f) c = flower;
                    }
                    px[y * w + x] = c;
                }
            }
            var t = new Texture2D(w, h, TextureFormat.RGBA32, false);
            t.name = "DenemeTablosu";
            t.wrapMode = TextureWrapMode.Clamp;
            t.SetPixels32(px);
            t.Apply(false);
            return t;
        }

        static float Dist(float x, float y, float cx, float cy)
        {
            float dx = x - cx, dy = y - cy;
            return Mathf.Sqrt(dx * dx + dy * dy);
        }

        /// <summary>Ahsap ve altin galeri cercevesi (9 dilimli).</summary>
        public static Sprite FrameSprite(float borderWorld)
        {
            const int S = 96, B = 30;
            if (frameSprite == null)
            {
                var t = new Texture2D(S, S, TextureFormat.RGBA32, false);
                t.wrapMode = TextureWrapMode.Clamp;
                var px = new Color32[S * S];
                Color32 dark = new Color32(70, 40, 22, 255);
                Color32 wood = new Color32(138, 86, 46, 255);
                Color32 woodLight = new Color32(170, 112, 62, 255);
                Color32 gold = new Color32(222, 184, 90, 255);
                for (int y = 0; y < S; y++)
                {
                    for (int x = 0; x < S; x++)
                    {
                        int d = Mathf.Min(Mathf.Min(x, y), Mathf.Min(S - 1 - x, S - 1 - y));
                        Color32 c;
                        if (d < 3) c = dark;
                        else if (d < 12) c = Color32.Lerp(woodLight, wood, (d - 3) / 9f);
                        else if (d < 22) c = Color32.Lerp(wood, dark, (d - 12) / 14f);
                        else if (d < 26) c = gold;
                        else c = dark;
                        px[y * S + x] = c;
                    }
                }
                t.SetPixels32(px);
                t.Apply(false);
                float ppu = B / Mathf.Max(0.01f, borderWorld);
                frameSprite = Sprite.Create(t, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), ppu, 0,
                    SpriteMeshType.FullRect, new Vector4(B, B, B, B));
            }
            return frameSprite;
        }

        static Sprite dotSprite;

        /// <summary>Secili rengi gosteren kucuk nokta: koyu kenarli beyaz daire (renkle boyanir).</summary>
        public static Sprite DotSprite()
        {
            if (dotSprite == null)
            {
                const int S = 64;
                var t = new Texture2D(S, S, TextureFormat.RGBA32, false);
                t.wrapMode = TextureWrapMode.Clamp;
                var px = new Color32[S * S];
                float r = S * 0.5f;
                for (int y = 0; y < S; y++)
                {
                    for (int x = 0; x < S; x++)
                    {
                        float d = Dist(x + 0.5f, y + 0.5f, r, r);
                        float a = Mathf.Clamp01(r - d);
                        bool border = d > r - 7f;
                        px[y * S + x] = border ? new Color32(30, 30, 34, (byte)(a * 255)) : new Color32(255, 255, 255, (byte)(a * 255));
                    }
                }
                t.SetPixels32(px);
                t.Apply(false);
                dotSprite = Sprite.Create(t, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), S);
            }
            return dotSprite;
        }

        /// <summary>Firca boyutunu gosteren halka (1 birim capinda).</summary>
        public static Sprite RingSprite()
        {
            if (ringSprite == null)
            {
                const int S = 128;
                var t = new Texture2D(S, S, TextureFormat.RGBA32, false);
                t.wrapMode = TextureWrapMode.Clamp;
                var px = new Color32[S * S];
                float r = S * 0.5f;
                for (int y = 0; y < S; y++)
                {
                    for (int x = 0; x < S; x++)
                    {
                        float d = Dist(x + 0.5f, y + 0.5f, r, r);
                        float outer = Mathf.Clamp01(r - d);
                        float innerWhite = Mathf.Clamp01(Mathf.Abs(d - (r - 4f)) < 1.6f ? 1f : 0f);
                        float a = Mathf.Clamp01(1.5f - Mathf.Abs(d - (r - 2.5f))) * outer;
                        Color32 c = innerWhite > 0f ? new Color32(255, 255, 255, 230) : new Color32(20, 20, 24, (byte)(a * 230));
                        if (d > r) c.a = 0;
                        px[y * S + x] = c;
                    }
                }
                t.SetPixels32(px);
                t.Apply(false);
                ringSprite = Sprite.Create(t, new Rect(0, 0, S, S), new Vector2(0.5f, 0.5f), S);
            }
            return ringSprite;
        }
    }
}
