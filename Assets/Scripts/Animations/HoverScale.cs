using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Renkalemun
{
    /// <summary>Kartlar icin: uzerine gelince hafifce buyur.</summary>
    public class HoverScale : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        public float scale = 1.05f;
        public float speed = 10f;
        bool hover;

        public void OnPointerEnter(PointerEventData e)
        {
            var s = GetComponent<Selectable>();
            hover = s == null || s.IsInteractable();
        }

        public void OnPointerExit(PointerEventData e)
        {
            hover = false;
        }

        void OnDisable()
        {
            hover = false;
            transform.localScale = Vector3.one;
        }

        void Update()
        {
            float target = hover ? scale : 1f;
            float cur = Mathf.Lerp(transform.localScale.x, target, 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime));
            transform.localScale = new Vector3(cur, cur, 1f);
        }
    }
}
