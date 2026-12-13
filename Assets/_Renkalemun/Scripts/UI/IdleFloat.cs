using UnityEngine;

namespace Renkalemun
{
    /// <summary>Menudeki karakterler icin hafif yukari asagi suzulme ve sallanma.</summary>
    public class IdleFloat : MonoBehaviour
    {
        public float bobAmount = 6f;
        public float bobSpeed = 1.3f;
        public float tiltDegrees = 2f;
        public float tiltSpeed = 0.9f;
        [Range(0f, 0.05f)] public float breathe = 0.012f;
        public float phase;

        RectTransform rt;
        Vector2 basePos;
        bool init;

        void OnEnable()
        {
            rt = transform as RectTransform;
            if (!init && rt != null)
            {
                basePos = rt.anchoredPosition;
                init = true;
            }
        }

        void Update()
        {
            if (rt == null) return;
            float t = Time.unscaledTime + phase;
            rt.anchoredPosition = basePos + new Vector2(0f, Mathf.Sin(t * bobSpeed * 2f * Mathf.PI * 0.5f) * bobAmount);
            rt.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(t * tiltSpeed) * tiltDegrees);
            float s = 1f + Mathf.Sin(t * bobSpeed * 1.7f) * breathe;
            rt.localScale = new Vector3(s, s, 1f);
        }
    }
}
