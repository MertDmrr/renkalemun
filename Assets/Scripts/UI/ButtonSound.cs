using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Renkalemun
{
    /// <summary>Butona tiklaninca ses calar. Ses adi Varlik Kutuphanesi > Ses efektleri listesindeki addir.</summary>
    public class ButtonSound : MonoBehaviour, IPointerClickHandler
    {
        public string sound = "click";
        [Range(0f, 1f)] public float volume = 0.6f;

        Selectable selectable;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            if (selectable == null) selectable = GetComponent<Selectable>();
            if (selectable != null && !selectable.IsInteractable()) return;
            if (!string.IsNullOrEmpty(sound)) AudioManager.Sfx(sound, volume);
        }
    }
}
