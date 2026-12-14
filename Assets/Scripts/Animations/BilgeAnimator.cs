using UnityEngine;
using UnityEngine.UI;

namespace Renkalemun
{
    /// <summary>
    /// Baykus Bilge'yi canlandirir: ara ara goz kirpar, elindeki fenerin isigi titrer.
    /// Menude (BaykusBilge) ve degerlendirmede (BilgeArama) kullanilir.
    /// </summary>
    public class BilgeAnimator : MonoBehaviour
    {
        [Header("Goz kirpma")]
        public Image owl;
        public Sprite open;
        public Sprite closed;
        [Tooltip("Iki goz kirpma arasindaki sure (en az / en cok, saniye)")]
        public Vector2 blinkInterval = new Vector2(2.4f, 5.5f);
        public float blinkTime = 0.13f;

        [Header("Fener isigi")]
        public Image glow;
        [Range(0f, 1f)] public float glowMin = 0.7f;
        [Range(0f, 1f)] public float glowMax = 1f;
        public float flickerSpeed = 6f;

        float nextBlink;
        bool blinking;

        void OnEnable()
        {
            nextBlink = Time.unscaledTime + Random.Range(blinkInterval.x, blinkInterval.y);
            blinking = false;
            if (owl != null && open != null) owl.sprite = open;
        }

        public void SetSprites(Sprite openSprite, Sprite closedSprite)
        {
            open = openSprite;
            closed = closedSprite;
            if (owl != null && open != null) owl.sprite = open;
        }

        void Update()
        {
            float now = Time.unscaledTime;
            if (owl != null && open != null && closed != null)
            {
                if (!blinking && now >= nextBlink)
                {
                    blinking = true;
                    owl.sprite = closed;
                }
                else if (blinking && now >= nextBlink + blinkTime)
                {
                    blinking = false;
                    owl.sprite = open;
                    // bazen pes pese iki kez kirpar
                    nextBlink = now + (Random.value < 0.25f ? 0.16f : Random.Range(blinkInterval.x, blinkInterval.y));
                }
            }
            if (glow != null)
            {
                float n = Mathf.PerlinNoise(now * flickerSpeed, 0.37f) * 0.75f + Mathf.PerlinNoise(now * flickerSpeed * 3.1f, 4.2f) * 0.25f;
                var c = glow.color;
                c.a = Mathf.Lerp(glowMin, glowMax, n);
                glow.color = c;
                float sc = 0.96f + 0.08f * n;
                glow.rectTransform.localScale = new Vector3(sc, sc, 1f);
            }
        }
    }
}
