using UnityEngine;
using UnityEngine.UI;

namespace Renkalemun
{
    /// <summary>Muze isiginda suzulen toz zerrecikleri (menu atmosferi).</summary>
    public class DustMotes : MonoBehaviour
    {
        public int count = 26;
        public Color color = new Color(1f, 0.95f, 0.8f, 0.5f);
        public Vector2 sizeRange = new Vector2(2f, 5f);
        public float speed = 9f;

        RectTransform[] motes;
        Vector2[] vel;
        float[] phase;
        Image[] imgs;
        RectTransform area;

        void Start()
        {
            area = (RectTransform)transform;
            motes = new RectTransform[count];
            vel = new Vector2[count];
            phase = new float[count];
            imgs = new Image[count];
            Vector2 sz = area.rect.size;
            for (int i = 0; i < count; i++)
            {
                var img = UIFactory.CircleImage(transform, "Zerre", color, Random.Range(sizeRange.x, sizeRange.y));
                img.raycastTarget = false;
                var rt = img.rectTransform;
                rt.anchorMin = rt.anchorMax = new Vector2(0f, 0f);
                rt.anchoredPosition = new Vector2(Random.Range(0f, sz.x), Random.Range(0f, sz.y));
                motes[i] = rt;
                imgs[i] = img;
                vel[i] = new Vector2(Random.Range(-1f, 1f), Random.Range(-0.6f, 0.4f)).normalized * Random.Range(0.3f, 1f) * speed;
                phase[i] = Random.Range(0f, 10f);
            }
        }

        void Update()
        {
            if (motes == null) return;
            Vector2 sz = area.rect.size;
            float t = Time.unscaledTime;
            for (int i = 0; i < motes.Length; i++)
            {
                Vector2 p = motes[i].anchoredPosition + vel[i] * Time.unscaledDeltaTime;
                p.x += Mathf.Sin(t * 0.7f + phase[i]) * 0.15f;
                if (p.x < -10) p.x = sz.x + 5;
                if (p.x > sz.x + 10) p.x = -5;
                if (p.y < -10) p.y = sz.y + 5;
                if (p.y > sz.y + 10) p.y = -5;
                motes[i].anchoredPosition = p;
                var c = color;
                c.a = color.a * (0.35f + 0.65f * Mathf.Abs(Mathf.Sin(t * 0.6f + phase[i])));
                imgs[i].color = c;
            }
        }
    }
}
