using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Renkalemun
{
    /// <summary>Basari aninda ekrana renkli konfeti yagdirir (arayuz katmaninda).</summary>
    public class Confetti : MonoBehaviour
    {
        public static void Burst(RectTransform root, int count = 90, float duration = 2.6f)
        {
            var rt = UIFactory.Rect("Konfeti", root);
            UIFactory.Stretch(rt);
            rt.SetAsLastSibling();
            var c = rt.gameObject.AddComponent<Confetti>();
            c.StartCoroutine(c.Run(rt, count, duration));
        }

        IEnumerator Run(RectTransform rt, int count, float duration)
        {
            var parts = new RectTransform[count];
            var vel = new Vector2[count];
            var spin = new float[count];
            Vector2 size = rt.rect.size;
            for (int i = 0; i < count; i++)
            {
                var img = UIFactory.Panel(rt, "P", Theme.Rainbow[i % Theme.Rainbow.Length], false);
                img.raycastTarget = false;
                var p = img.rectTransform;
                p.anchorMin = p.anchorMax = new Vector2(0.5f, 1f);
                p.sizeDelta = new Vector2(Random.Range(8f, 14f), Random.Range(5f, 9f));
                p.anchoredPosition = new Vector2(Random.Range(-size.x * 0.5f, size.x * 0.5f), Random.Range(0f, 120f));
                p.localRotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f));
                parts[i] = p;
                vel[i] = new Vector2(Random.Range(-60f, 60f), -Random.Range(180f, 360f));
                spin[i] = Random.Range(-360f, 360f);
            }
            float t = 0f;
            while (t < duration)
            {
                float dt = Time.unscaledDeltaTime;
                t += dt;
                for (int i = 0; i < count; i++)
                {
                    parts[i].anchoredPosition += vel[i] * dt;
                    vel[i].x += Mathf.Sin(t * 3f + i) * 30f * dt;
                    parts[i].localRotation = Quaternion.Euler(0, 0, parts[i].localEulerAngles.z + spin[i] * dt);
                }
                yield return null;
            }
            Destroy(rt.gameObject);
        }
    }
}
