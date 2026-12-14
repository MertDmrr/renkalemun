using UnityEngine;

namespace Renkalemun
{
    /// <summary>
    /// Buyutec: tabloya yaklasma, uzaklasma ve kaydirma.
    /// Tablo her zaman arayuzun ortasindaki oyun alanina sigdirilir.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class CameraZoom : MonoBehaviour
    {
        [Tooltip("En fazla ne kadar yaklasilabilir (1 = tablonun tamami)")]
        public float maxZoom = 5f;
        public float smooth = 14f;

        Camera cam;
        float homeSize = 4f;
        Vector3 homePos = new Vector3(0, 0, -10);
        float targetSize = 4f;
        Vector3 targetPos = new Vector3(0, 0, -10);
        Bounds focus;
        Rect area;

        public Camera Cam
        {
            get
            {
                if (cam == null) cam = GetComponent<Camera>();
                return cam;
            }
        }

        float PixW => Mathf.Max(1, Cam.pixelWidth);
        float PixH => Mathf.Max(1, Cam.pixelHeight);

        public float ZoomLevel => homeSize / Mathf.Max(0.0001f, targetSize);

        /// <summary>Tabloyu ekrandaki oyun alanina sigdirir.</summary>
        public void Frame(Bounds bounds, Rect playArea, float margin, bool snap)
        {
            focus = bounds;
            area = playArea;
            float H = PixH;
            float sw = (bounds.size.x + margin * 2f) * H / (2f * Mathf.Max(1f, playArea.width));
            float sh = (bounds.size.y + margin * 2f) * H / (2f * Mathf.Max(1f, playArea.height));
            homeSize = Mathf.Max(sw, sh);
            homePos = PosForCenter(bounds.center, homeSize);
            targetSize = homeSize;
            targetPos = homePos;
            if (snap)
            {
                Cam.orthographicSize = homeSize;
                transform.position = homePos;
            }
        }

        Vector3 AreaOffsetWorld(float size)
        {
            float wpp = 2f * size / PixH;
            Vector2 off = area.center - new Vector2(PixW * 0.5f, PixH * 0.5f);
            return new Vector3(off.x * wpp, off.y * wpp, 0f);
        }

        Vector3 PosForCenter(Vector3 worldCenter, float size)
        {
            Vector3 p = worldCenter - AreaOffsetWorld(size);
            p.z = -10f;
            return p;
        }

        public void ResetView()
        {
            targetSize = homeSize;
            targetPos = homePos;
        }

        public void ZoomAtScreen(Vector2 screenPos, float factor)
        {
            float newSize = Mathf.Clamp(targetSize * factor, homeSize / maxZoom, homeSize);
            Vector2 half = new Vector2(PixW * 0.5f, PixH * 0.5f);
            float wppOld = 2f * targetSize / PixH;
            Vector2 fromCenter = screenPos - half;
            Vector3 world = new Vector3(targetPos.x + fromCenter.x * wppOld, targetPos.y + fromCenter.y * wppOld, 0f);
            float wppNew = 2f * newSize / PixH;
            targetPos = new Vector3(world.x - fromCenter.x * wppNew, world.y - fromCenter.y * wppNew, -10f);
            targetSize = newSize;
            Clamp();
        }

        public void ZoomCenter(float factor)
        {
            ZoomAtScreen(area.center, factor);
        }

        public void PanScreen(Vector2 delta)
        {
            float wpp = 2f * Cam.orthographicSize / PixH;
            targetPos -= new Vector3(delta.x * wpp, delta.y * wpp, 0f);
            Clamp();
        }

        void Clamp()
        {
            if (targetSize >= homeSize - 1e-4f)
            {
                targetSize = homeSize;
                targetPos = homePos;
                return;
            }
            Vector3 off = AreaOffsetWorld(targetSize);
            Vector3 c = targetPos + off;
            c.x = Mathf.Clamp(c.x, focus.min.x, focus.max.x);
            c.y = Mathf.Clamp(c.y, focus.min.y, focus.max.y);
            targetPos = c - off;
            targetPos.z = -10f;
        }

        void LateUpdate()
        {
            float t = 1f - Mathf.Exp(-smooth * Time.unscaledDeltaTime);
            Cam.orthographicSize = Mathf.Lerp(Cam.orthographicSize, targetSize, t);
            transform.position = Vector3.Lerp(transform.position, targetPos, t);
        }
    }
}
