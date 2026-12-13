using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Renkalemun
{
    /// <summary>
    /// Tam ekran hikaye anlaticisi: yavas yakinlasan (Ken Burns) sahne gorseli, gecisler,
    /// konusan karakterin portresi ve adi, daktilo efektli yazi, Ileri / Gec.
    /// Gorunumu Prefabs/UI/HikayeOynatici prefabindan duzenleyebilirsin; metinler Data/Story altindaki sekanslardadir.
    /// </summary>
    public class StoryPlayer : MonoBehaviour
    {
        [Header("Sahne")]
        [SerializeField] Image picBack;
        [SerializeField] Image picFront;
        [SerializeField] CanvasGroup frontGroup;

        [Header("Yazi kutusu")]
        [SerializeField] TextMeshProUGUI title;
        [SerializeField] RectTransform portraitHolder;
        [SerializeField] Image portrait;
        [SerializeField] Image nameTag;
        [SerializeField] TextMeshProUGUI nameText;
        [SerializeField] TextMeshProUGUI body;
        [SerializeField] TextMeshProUGUI counter;
        [SerializeField] TextMeshProUGUI nextLabel;

        [Header("Ayarlar")]
        [Tooltip("Harf basina bekleme (saniye)")]
        public float typeDelay = 0.021f;
        public float crossFadeTime = 0.7f;
        public float kenBurnsTime = 14f;
        [Range(1f, 1.3f)] public float kenBurnsZoom = 1.1f;
        public string music = "story";

        List<StoryPage> pages;
        Action onDone;
        int index;
        string previousMusic;
        Coroutine typing, fading, kenBurns, portraitPop;
        bool typingDone;
        string fullText;
        Sprite currentImage;
        bool hasImage;
        StorySpeaker? currentSpeaker;
        int kbDir = 1;

        public static StoryPlayer Show(Transform root, string heading, List<StoryPage> pages, Action onDone)
        {
            StoryPlayer sp;
            GameObject prefab = AssetLibrary.I.storyPlayerPrefab;
            if (prefab != null)
            {
                var go = Instantiate(prefab, root, false);
                go.name = "Hikaye";
                sp = go.GetComponent<StoryPlayer>();
            }
            else sp = CreateRuntime(root);
            var rt = (RectTransform)sp.transform;
            UIFactory.Stretch(rt);
            rt.SetAsLastSibling();
            sp.Play(heading, pages, onDone);
            return sp;
        }

        static StoryPlayer CreateRuntime(Transform root)
        {
            var rt = UIFactory.Rect("Hikaye", root);
            var sp = rt.gameObject.AddComponent<StoryPlayer>();
            sp.Build();
            return sp;
        }

        void Play(string heading, List<StoryPage> list, Action done)
        {
            pages = list ?? new List<StoryPage>();
            onDone = done;
            index = 0;
            title.text = heading;
            previousMusic = AudioManager.CurrentMusic;
            AudioManager.PlayMusic(music);
            AudioManager.Sfx("whoosh", 0.7f);
            if (pages.Count == 0)
            {
                Finish();
                return;
            }
            ShowPage();
        }

        /// <summary>Gorunumu kurar (editorde prefab olustururken de kullanilir).</summary>
        public void Build()
        {
            var rt = (RectTransform)transform;
            UIFactory.Stretch(rt);
            for (int i = rt.childCount - 1; i >= 0; i--) DestroyImmediate(rt.GetChild(i).gameObject);
            var bg = GetComponent<Image>();
            if (bg == null) bg = gameObject.AddComponent<Image>();
            bg.color = new Color(0.04f, 0.05f, 0.07f, 1f);

            var stage = UIFactory.Rect("Sahne", rt);
            UIFactory.Stretch(stage);
            stage.gameObject.AddComponent<RectMask2D>();
            var inner = UIFactory.Rect("Kadraj", stage);
            var fit = inner.gameObject.AddComponent<AspectRatioFitter>();
            fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fit.aspectRatio = 16f / 9f;
            picBack = UIFactory.ImageOf(inner, "Arka", null, Color.white, false);
            UIFactory.Stretch(picBack.rectTransform);
            picFront = UIFactory.ImageOf(inner, "On", null, Color.white, false);
            UIFactory.Stretch(picFront.rectTransform);
            frontGroup = picFront.gameObject.AddComponent<CanvasGroup>();
            frontGroup.alpha = 0f;

            var shade = UIFactory.Panel(rt, "AltGolge", new Color(0, 0, 0, 0.35f), false);
            UIFactory.Place(shade.rectTransform, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 230));
            shade.raycastTarget = false;

            var chip = UIFactory.Panel(rt, "Baslik", new Color(0.05f, 0.07f, 0.09f, 0.72f));
            UIFactory.PlaceAt(chip.rectTransform, new Vector2(0, 1), new Vector2(0, 1), new Vector2(20, -18), new Vector2(430, 46));
            title = UIFactory.Label(chip.transform, "Sekans", 21, Color.white, TextAlignmentOptions.MidlineLeft, true);
            UIFactory.Place(title.rectTransform, Vector2.zero, Vector2.one, new Vector2(18, 0), new Vector2(-12, 0));
            title.textWrappingMode = TextWrappingModes.NoWrap;
            title.overflowMode = TextOverflowModes.Ellipsis;

            var skip = UIFactory.Button(rt, "Hikayeyi Geç  ›", new Color(0.05f, 0.07f, 0.09f, 0.72f), Color.white, 17, Skip);
            UIFactory.PlaceAt((RectTransform)skip.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-20, -18), new Vector2(190, 46));

            var box = UIFactory.Panel(rt, "YaziKutusu", Theme.Cream);
            UIFactory.Place(box.rectTransform, Vector2.zero, new Vector2(1, 0), new Vector2(24, 18), new Vector2(-24, 178));
            UIFactory.Shadow(box, 5f, 0.35f);
            var trim = UIFactory.Panel(box.transform, "AltinSerit", Theme.Yellow, false);
            UIFactory.Place(trim.rectTransform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(18, -4), new Vector2(-18, -1));

            portraitHolder = UIFactory.Rect("Portre", box.transform);
            UIFactory.PlaceAt(portraitHolder, Vector2.zero, Vector2.zero, new Vector2(20, 18), new Vector2(150, 150));
            var ring = UIFactory.CircleImage(portraitHolder, "Halka", Theme.Yellow, 150);
            UIFactory.Stretch(ring.rectTransform);
            UIFactory.Shadow(ring, 4f, 0.3f);
            var face = UIFactory.CircleImage(portraitHolder, "Zemin", Theme.Hex("FDF3DF"), 140);
            UIFactory.Place(face.rectTransform, Vector2.zero, Vector2.one, new Vector2(6, 6), new Vector2(-6, -6));
            portrait = UIFactory.ImageOf(portraitHolder, "Yuz", null, Color.white);
            UIFactory.Place(portrait.rectTransform, Vector2.zero, Vector2.one, new Vector2(8, 8), new Vector2(-8, -8));

            nameTag = UIFactory.Panel(box.transform, "Isim", Theme.Orange);
            UIFactory.PlaceAt(nameTag.rectTransform, new Vector2(0, 1), new Vector2(0, 0.5f), new Vector2(190, 0), new Vector2(190, 40));
            UIFactory.Shadow(nameTag, 3f, 0.25f);
            nameText = UIFactory.Label(nameTag.transform, "Anlatıcı", 20, Color.white, TextAlignmentOptions.Center, true);
            UIFactory.Stretch(nameText.rectTransform);

            body = UIFactory.Label(box.transform, "", 22, Theme.Ink, TextAlignmentOptions.TopLeft);
            body.name = "Metin";
            UIFactory.Place(body.rectTransform, Vector2.zero, Vector2.one, new Vector2(190, 18), new Vector2(-250, -28));
            body.enableAutoSizing = true;
            body.fontSizeMin = 16;
            body.fontSizeMax = 22;

            counter = UIFactory.Label(box.transform, "1 / 1", 15, Theme.InkSoft, TextAlignmentOptions.BottomRight, true);
            counter.name = "SayfaNo";
            UIFactory.PlaceAt(counter.rectTransform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-24, 12), new Vector2(200, 24));

            var next = UIFactory.Button(box.transform, "İleri", Theme.Orange, Color.white, 26, Next);
            UIFactory.PlaceAt((RectTransform)next.transform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-24, 12), new Vector2(200, 64));
            UIFactory.Shadow(next.GetComponent<Image>(), 3f, 0.25f);
            nextLabel = UIFactory.ButtonLabel(next);
        }

        void ShowPage()
        {
            var p = pages[index];

            if (!hasImage || p.image != currentImage)
            {
                bool first = !hasImage;
                hasImage = true;
                currentImage = p.image;
                if (fading != null) StopCoroutine(fading);
                fading = StartCoroutine(CrossFade(p.image, first));
                if (kenBurns != null) StopCoroutine(kenBurns);
                kbDir = -kbDir;
                kenBurns = StartCoroutine(KenBurns());
                if (!first) AudioManager.Sfx("sparkle", 0.45f);
            }

            var speaker = GameSettings.I.Speaker(p.speaker);
            bool hasPortrait = p.speaker != StorySpeaker.Anlatici && speaker.portrait != null;
            portraitHolder.gameObject.SetActive(hasPortrait);
            if (hasPortrait)
            {
                portrait.sprite = speaker.portrait;
                if (!currentSpeaker.HasValue || p.speaker != currentSpeaker.Value)
                {
                    if (portraitPop != null) StopCoroutine(portraitPop);
                    portraitPop = StartCoroutine(Pop(portraitHolder));
                }
            }
            currentSpeaker = p.speaker;
            nameTag.color = speaker.color;
            nameText.text = speaker.displayName;
            float left = hasPortrait ? 190f : 34f;
            body.rectTransform.offsetMin = new Vector2(left, body.rectTransform.offsetMin.y);
            nameTag.rectTransform.anchoredPosition = new Vector2(left, 0f);

            fullText = p.text ?? "";
            counter.text = (index + 1) + " / " + pages.Count;
            nextLabel.text = index == pages.Count - 1 ? "Başla!" : "İleri";
            if (typing != null) StopCoroutine(typing);
            typing = StartCoroutine(Type());
        }

        IEnumerator CrossFade(Sprite s, bool instant)
        {
            if (instant)
            {
                picBack.sprite = s;
                picBack.enabled = s != null;
                frontGroup.alpha = 0f;
                yield break;
            }
            picFront.sprite = s;
            picFront.enabled = s != null;
            float t = 0f;
            while (t < crossFadeTime)
            {
                t += Time.unscaledDeltaTime;
                frontGroup.alpha = Mathf.SmoothStep(0f, 1f, t / crossFadeTime);
                yield return null;
            }
            picBack.sprite = s;
            picBack.enabled = s != null;
            frontGroup.alpha = 0f;
        }

        IEnumerator KenBurns()
        {
            float t = 0f;
            while (true)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / Mathf.Max(0.1f, kenBurnsTime));
                float e = k * k * (3f - 2f * k);
                float sc = Mathf.Lerp(1.02f, kenBurnsZoom, e);
                Vector2 pos = new Vector2(Mathf.Lerp(-14f, 14f, e) * kbDir, Mathf.Lerp(6f, -6f, e));
                picBack.rectTransform.localScale = new Vector3(sc, sc, 1f);
                picBack.rectTransform.anchoredPosition = pos;
                picFront.rectTransform.localScale = picBack.rectTransform.localScale;
                picFront.rectTransform.anchoredPosition = pos;
                yield return null;
            }
        }

        IEnumerator Pop(RectTransform rt)
        {
            float t = 0f;
            while (t < 0.32f)
            {
                t += Time.unscaledDeltaTime;
                float k = Mathf.Clamp01(t / 0.32f);
                float s = k < 0.7f ? Mathf.Lerp(0.6f, 1.08f, k / 0.7f) : Mathf.Lerp(1.08f, 1f, (k - 0.7f) / 0.3f);
                rt.localScale = new Vector3(s, s, 1f);
                yield return null;
            }
            rt.localScale = Vector3.one;
        }

        IEnumerator Type()
        {
            typingDone = false;
            body.text = fullText;
            body.maxVisibleCharacters = 0;
            int n = fullText.Length;
            for (int i = 0; i <= n; i++)
            {
                body.maxVisibleCharacters = i;
                char c = i > 0 ? fullText[i - 1] : ' ';
                float wait = c == '.' || c == '!' || c == '?' ? typeDelay * 7.5f : c == ',' ? typeDelay * 3.3f : typeDelay;
                yield return new WaitForSecondsRealtime(wait);
            }
            typingDone = true;
        }

        /// <summary>Ileri butonu: yazi bitmediyse tamamlar, bittiyse sonraki sayfa.</summary>
        public void Next()
        {
            if (!typingDone)
            {
                if (typing != null) StopCoroutine(typing);
                body.maxVisibleCharacters = fullText.Length;
                typingDone = true;
                return;
            }
            index++;
            if (index >= pages.Count) Finish();
            else
            {
                AudioManager.Sfx("whoosh", 0.4f);
                ShowPage();
            }
        }

        /// <summary>"Hikayeyi Gec" butonu.</summary>
        public void Skip()
        {
            Finish();
        }

        void Finish()
        {
            Action cb = onDone;
            onDone = null;
            if (!string.IsNullOrEmpty(previousMusic)) AudioManager.PlayMusic(previousMusic);
            Destroy(gameObject);
            if (cb != null) cb();
        }

        void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && (kb.spaceKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame)) Next();
        }
    }
}
