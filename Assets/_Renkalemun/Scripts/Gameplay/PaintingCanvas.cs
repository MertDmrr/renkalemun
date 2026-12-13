using UnityEngine;

namespace Renkalemun
{
    /// <summary>
    /// Galerideki tablo. Renk ornegi almak ve puanlamak icin piksellerini bellekte tutar.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class PaintingCanvas : MonoBehaviour
    {
        SpriteRenderer sr;
        Color32[] px;
        int w, h;

        public Texture2D Texture { get; private set; }
        public int Width => w;
        public int Height => h;

        public SpriteRenderer Renderer
        {
            get
            {
                if (sr == null) sr = GetComponent<SpriteRenderer>();
                return sr;
            }
        }

        public Bounds WorldBounds => Renderer.bounds;

        /// <summary>Tabloyu verilen dunya boyutuna sigacak sekilde yerlestirir.</summary>
        public void SetPainting(Texture2D tex, Vector2 maxWorldSize)
        {
            Texture = tex;
            w = tex.width;
            h = tex.height;
            px = tex.GetPixels32();
            float unitsPerPixel = Mathf.Min(maxWorldSize.x / w, maxWorldSize.y / h);
            // Tablo nesnesinin olcegi ne olursa olsun tablo bu alana sigsin (sahnedeki onizleme ile ayni boy)
            float scale = Mathf.Abs(transform.lossyScale.x);
            if (scale > 0.0001f) unitsPerPixel /= scale;
            Renderer.sprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 1f / unitsPerPixel);
        }

        public bool WorldToPixel(Vector2 world, out float x, out float y)
        {
            Bounds b = WorldBounds;
            x = (world.x - b.min.x) / b.size.x * w;
            y = (world.y - b.min.y) / b.size.y * h;
            return x >= 0f && y >= 0f && x < w && y < h;
        }

        public Color32 GetPixelClamped(int x, int y)
        {
            if (x < 0) x = 0; else if (x >= w) x = w - 1;
            if (y < 0) y = 0; else if (y >= h) y = h - 1;
            return px[y * w + x];
        }

        /// <summary>Damlalik icin: kucuk bir alanin ortalama rengi (tek piksel gurultusunu yumusatir).</summary>
        public bool SampleAverage(Vector2 world, int radius, out Color32 c)
        {
            float x, y;
            if (px == null || !WorldToPixel(world, out x, out y))
            {
                c = default(Color32);
                return false;
            }
            int cx = (int)x, cy = (int)y, n = 0;
            int r = 0, g = 0, b = 0;
            for (int oy = -radius; oy <= radius; oy++)
            {
                for (int ox = -radius; ox <= radius; ox++)
                {
                    Color32 p = GetPixelClamped(cx + ox, cy + oy);
                    r += p.r; g += p.g; b += p.b; n++;
                }
            }
            c = new Color32((byte)(r / n), (byte)(g / n), (byte)(b / n), 255);
            return true;
        }

        public bool Sample(Vector2 world, out Color32 c)
        {
            float x, y;
            if (px == null || !WorldToPixel(world, out x, out y))
            {
                c = default(Color32);
                return false;
            }
            c = px[(int)y * w + (int)x];
            c.a = 255;
            return true;
        }
    }
}
