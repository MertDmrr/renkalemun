using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Renkalemun
{
    /// <summary>Menu kalem butonu: uzerine gelince kalem saga kayar ve parlar.</summary>
    public class PencilHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
    {
        public RectTransform slide;
        public Image body;
        public Color baseColor = Color.red;
        [Tooltip("Uzerine gelince kayma miktari (piksel)")]
        public float slideAmount = 22f;
        [Range(0f, 0.5f)] public float brighten = 0.15f;
        public float speed = 14f;

        bool hover, pressed;
        float k;

        public void OnPointerEnter(PointerEventData e)
        {
            hover = true;
            AudioManager.Sfx("pick", 0.25f);
        }

        public void OnPointerExit(PointerEventData e)
        {
            hover = false;
            pressed = false;
        }

        public void OnPointerDown(PointerEventData e)
        {
            pressed = true;
        }

        public void OnPointerUp(PointerEventData e)
        {
            pressed = false;
        }

        void OnDisable()
        {
            hover = pressed = false;
            k = 0f;
            Apply();
        }

        void Update()
        {
            float target = hover ? (pressed ? 0.6f : 1f) : 0f;
            k = Mathf.MoveTowards(k, target, Time.unscaledDeltaTime * speed * 0.35f);
            Apply();
        }

        void Apply()
        {
            float e = k * k * (3f - 2f * k);
            if (slide != null) slide.anchoredPosition = new Vector2(slideAmount * e, 0f);
            if (body != null) body.color = Color.Lerp(baseColor, Color.white, brighten * e);
        }
    }
}
