using UnityEngine;
using UnityEngine.UI;

namespace Renkalemun
{
    /// <summary>
    /// Genis ekranlarda yukseklige, dar ekranlarda genislige gore olcekler.
    /// Boylece arayuz her zaman en az 1280x720 referans alana sigar.
    /// </summary>
    [RequireComponent(typeof(CanvasScaler))]
    public class AdaptiveCanvasScaler : MonoBehaviour
    {
        CanvasScaler scaler;
        float lastAspect = -1f;

        void Awake()
        {
            scaler = GetComponent<CanvasScaler>();
            Apply();
        }

        void Update()
        {
            Apply();
        }

        void Apply()
        {
            if (scaler == null || Screen.height <= 0) return;
            float a = (float)Screen.width / Screen.height;
            if (Mathf.Abs(a - lastAspect) < 0.001f) return;
            lastAspect = a;
            scaler.matchWidthOrHeight = a >= 1280f / 720f ? 1f : 0f;
        }
    }
}
