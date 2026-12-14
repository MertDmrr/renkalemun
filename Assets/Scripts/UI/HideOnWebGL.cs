using UnityEngine;

namespace Renkalemun
{
    /// <summary>Web (WebGL) surumunde bu nesneyi gizler (or. "Cikis" butonu tarayicida ise yaramaz).</summary>
    public class HideOnWebGL : MonoBehaviour
    {
        void Awake()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            gameObject.SetActive(false);
#endif
        }
    }
}
