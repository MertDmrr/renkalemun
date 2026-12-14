using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Renkalemun
{
    /// <summary>
    /// Sahne gecisinde gosterilen yukleme ekrani (Faber-Castell logosu + ipucu).
    /// Gorunum: Prefabs/UI/YuklemeEkrani. Ipuclari: Oyun Ayarlari > Yukleme ekrani ipuclari.
    /// </summary>
    public class LoadingScreen : MonoBehaviour
    {
        [SerializeField] CanvasGroup group;
        [SerializeField] RectTransform fill;
        [SerializeField] TextMeshProUGUI tipText;

        [Header("Ayarlar")]
        [Tooltip("Yukleme ekrani en az bu kadar gorunur (saniye)")]
        public float minDuration = 1.1f;
        public float fadeOut = 0.35f;

        static bool busy;

        public static void Load(string scene)
        {
            if (busy) return;
            busy = true;
            LoadingScreen ls;
            GameObject prefab = AssetLibrary.I.loadingScreenPrefab;
            if (prefab != null)
            {
                var go = Instantiate(prefab);
                go.name = "YuklemeEkrani";
                ls = go.GetComponent<LoadingScreen>();
            }
            else
            {
                var canvas = UIFactory.CreateCanvas("YuklemeEkrani", 500);
                ls = canvas.gameObject.AddComponent<LoadingScreen>();
                ls.Build();
            }
            DontDestroyOnLoad(ls.gameObject);
            var tips = GameSettings.I.loadingTips;
            if (tips != null && tips.Count > 0)
            {
                string tip = tips[Random.Range(0, tips.Count)];
                if (tip.StartsWith("İpucu:")) tip = tip.Substring(6).TrimStart();
                ls.tipText.text = tip;
            }
            ls.StartCoroutine(ls.Run(scene));
        }

        /// <summary>Gorunumu kurar (editorde prefab olustururken de kullanilir). Bu nesne bir Canvas olmali.</summary>
        public void Build()
        {
            var root = (RectTransform)transform;
            for (int i = root.childCount - 1; i >= 0; i--) DestroyImmediate(root.GetChild(i).gameObject);
            var canvas = GetComponent<Canvas>();
            if (canvas != null) canvas.sortingOrder = 500;
            group = GetComponent<CanvasGroup>();
            if (group == null) group = gameObject.AddComponent<CanvasGroup>();

            var lib = AssetLibrary.I;
            var bg = UIFactory.Panel(root, "Arka", Theme.Hex("0E3A2B"), false);
            UIFactory.Stretch(bg.rectTransform);
            if (lib.museumBackground != null)
            {
                var hall = UIFactory.ImageOf(bg.transform, "MuzeSalonu", lib.museumBackground, Color.white, false);
                UIFactory.Stretch(hall.rectTransform);
                var fit = hall.gameObject.AddComponent<AspectRatioFitter>();
                fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
                fit.aspectRatio = 16f / 9f;
                var shade = UIFactory.Panel(bg.transform, "Karartma", new Color(0.02f, 0.07f, 0.05f, 0.95f), false);
                UIFactory.Stretch(shade.rectTransform);
            }

            var fc = UIFactory.ImageOf(root, "FaberCastell", lib.logoWhite, new Color(1f, 0.97f, 0.9f, 1f));
            UIFactory.PlaceAt(fc.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -34), new Vector2(262, 84));

            var logo = UIFactory.ImageOf(root, "Renkalemun", lib.gameLogo, Color.white);
            UIFactory.PlaceAt(logo.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, 150), new Vector2(620, 156));
            if (lib.gameLogo == null)
            {
                var title = UIFactory.Title(logo.transform, Theme.RainbowText("Renkalemun"), 86, Color.white);
                UIFactory.Stretch(title.rectTransform);
            }

            var figure = UIFactory.ImageOf(root, "Renk", lib.renkMenu != null ? lib.renkMenu : lib.figureColorful, Color.white);
            UIFactory.PlaceAt(figure.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -10), new Vector2(190, 190));
            var bob = figure.gameObject.AddComponent<IdleFloat>();
            bob.bobAmount = 5f;
            bob.bobSpeed = 2f;
            bob.tiltDegrees = 3f;
            bob.tiltSpeed = 2.4f;

            var card = UIFactory.KitPanel(root, "IpucuKarti", false, 2f);
            UIFactory.PlaceAt(card.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -170), new Vector2(660, 112));
            UIFactory.GridPaper(card.transform, 16f, 0.5f);
            var head = UIFactory.Display(card.transform, "İpucu", 18, Theme.FcGreen, TextAlignmentOptions.TopLeft);
            UIFactory.Place(head.rectTransform, Vector2.zero, Vector2.one, new Vector2(26, 12), new Vector2(-22, -12));
            tipText = UIFactory.Label(card.transform, "İpucu", 18, Theme.KitInk, TextAlignmentOptions.Midline);
            tipText.font = UIFactory.DialogFont;
            tipText.name = "Ipucu";
            UIFactory.Place(tipText.rectTransform, Vector2.zero, Vector2.one, new Vector2(26, 10), new Vector2(-22, -36));
            tipText.enableAutoSizing = true;
            tipText.fontSizeMin = 15;
            tipText.fontSizeMax = 22;

            // ilerleme: kalem cizgisi cekerek ilerler
            var bar = lib.kitBarBack != null ? UIFactory.Sliced(root, "Cubuk", lib.kitBarBack, Color.white, 2f) : UIFactory.Panel(root, "Cubuk", new Color(0f, 0f, 0f, 0.35f));
            UIFactory.PlaceAt(bar.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -252), new Vector2(520, 24));
            var f = lib.kitBarFill != null ? UIFactory.Sliced(bar.transform, "Dolgu", lib.kitBarFill, Color.white, 2f) : UIFactory.Panel(bar.transform, "Dolgu", Theme.Hex("E3C160"));
            fill = UIFactory.Place(f.rectTransform, Vector2.zero, new Vector2(0.3f, 1f), Vector2.zero, Vector2.zero);
            var pencil = UIFactory.ImageOf(f.transform, "Kalem", lib.Icon("pencil"), Theme.Hex("F6E3A1"));
            UIFactory.PlaceAt(pencil.rectTransform, new Vector2(1f, 0.5f), new Vector2(0.15f, 0.15f), new Vector2(0, 2), new Vector2(40, 40));
            var lbl = UIFactory.Display(root, "Galeri hazırlanıyor...", 18, new Color(1f, 0.93f, 0.78f, 0.9f));
            lbl.name = "Yukleniyor";
            UIFactory.PlaceAt(lbl.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(0, -282), new Vector2(520, 30));
        }

        IEnumerator Run(string scene)
        {
            float start = Time.unscaledTime;
            float shown = 0f;
            fill.anchorMax = new Vector2(0f, 1f);
            yield return null;
            AsyncOperation op = SceneManager.LoadSceneAsync(scene);
            while (op != null && !op.isDone)
            {
                shown = Mathf.MoveTowards(shown, Mathf.Clamp01(op.progress / 0.9f), Time.unscaledDeltaTime * 2.5f);
                fill.anchorMax = new Vector2(shown, 1f);
                yield return null;
            }
            while (Time.unscaledTime - start < minDuration || shown < 1f)
            {
                shown = Mathf.MoveTowards(shown, 1f, Time.unscaledDeltaTime * 2.5f);
                fill.anchorMax = new Vector2(shown, 1f);
                yield return null;
            }
            float t = 0f;
            while (t < fadeOut)
            {
                t += Time.unscaledDeltaTime;
                group.alpha = 1f - t / fadeOut;
                yield return null;
            }
            busy = false;
            Destroy(gameObject);
        }

        void OnDestroy()
        {
            busy = false;
        }
    }
}
