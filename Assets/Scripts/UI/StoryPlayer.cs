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
            UIFactory.SetBanner(title, heading);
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
            var lib = AssetLibrary.I;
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

            var shade = UIFactory.Panel(rt, "AltGolge", new Color(0, 0, 0, 0.3f), false);
            UIFactory.Place(shade.rectTransform, Vector2.zero, new Vector2(1, 0), Vector2.zero, new Vector2(0, 240));
            shade.raycastTarget = false;

            // sol ust: sekans adi yesil kurdelede
            title = UIFactory.Banner(rt, "Sekans", 380, 58, 19);
            var trt = (RectTransform)title.transform.parent;
            UIFactory.PlaceAt(trt, new Vector2(0, 1), new Vector2(0, 1), new Vector2(14, -10), trt.sizeDelta);
            title.overflowMode = TextOverflowModes.Ellipsis;

            var skip = UIFactory.Button(rt, "Hikayeyi Geç", Theme.Paper, Theme.KitInk, 16, Skip);
            UIFactory.PlaceAt((RectTransform)skip.transform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-18, -16), new Vector2(178, 40));

            // konusma kutusu: Faber-Castell eskiz defteri sayfasi
            var box = UIFactory.KitPanel(rt, "YaziKutusu", false, 2f);
            UIFactory.Place(box.rectTransform, Vector2.zero, new Vector2(1, 0), new Vector2(22, 14), new Vector2(-22, 184));
            UIFactory.GridPaper(box.transform, 12f, 0.45f);
            if (lib.logo != null)
            {
                var fc = UIFactory.ImageOf(box.transform, "FaberCastell", lib.logo, new Color(1f, 1f, 1f, 0.9f));
                UIFactory.PlaceAt(fc.rectTransform, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-34, -12), new Vector2(140, 45));
            }

            portraitHolder = UIFactory.Rect("Portre", rt);
            UIFactory.PlaceAt(portraitHolder, Vector2.zero, Vector2.zero, new Vector2(40, 30), new Vector2(156, 156));
            var ring = lib.kitRound != null ? UIFactory.ImageOf(portraitHolder, "Cerceve", lib.kitRound, Color.white) : UIFactory.CircleImage(portraitHolder, "Cerceve", Theme.Yellow, 156);
            UIFactory.Stretch(ring.rectTransform);
            portrait = UIFactory.ImageOf(portraitHolder, "Yuz", null, Color.white);
            UIFactory.Place(portrait.rectTransform, Vector2.zero, Vector2.one, new Vector2(17, 17), new Vector2(-17, -17));

            // konusanin adi: kendi renginde bir Faber-Castell kalemi
            var tag = UIFactory.Rect("Isim", rt);
            UIFactory.PlaceAt(tag, Vector2.zero, new Vector2(0, 0.5f), new Vector2(214, 184), new Vector2(250, 44));
            nameTag = UIFactory.ImageOf(tag, "Kalem", lib.pencilButtonBody, Theme.Orange, false);
            UIFactory.Stretch(nameTag.rectTransform);
            if (lib.pencilButtonOverlay != null)
            {
                var over = UIFactory.ImageOf(tag, "Ust", lib.pencilButtonOverlay, Color.white, false);
                UIFactory.Stretch(over.rectTransform);
            }
            var nsh = UIFactory.Label(tag, "Anlatıcı", 19, new Color(0, 0, 0, 0.35f), TextAlignmentOptions.MidlineLeft, true);
            nsh.font = UIFactory.TitleFont;
            nsh.name = "YaziGolgesi";
            UIFactory.Place(nsh.rectTransform, Vector2.zero, Vector2.one, new Vector2(22, -2), new Vector2(-50, -2));
            nameText = UIFactory.Label(tag, "Anlatıcı", 19, Color.white, TextAlignmentOptions.MidlineLeft, true);
            nameText.font = UIFactory.TitleFont;
            nameText.name = "Yazi";
            UIFactory.Place(nameText.rectTransform, Vector2.zero, Vector2.one, new Vector2(20, 0), new Vector2(-52, 0));

            body = UIFactory.Label(box.transform, "", 27, Theme.KitInk, TextAlignmentOptions.TopLeft);
            body.font = UIFactory.DialogFont;
            body.name = "Metin";
            UIFactory.Place(body.rectTransform, Vector2.zero, Vector2.one, new Vector2(196, 22), new Vector2(-206, -30));
            body.enableAutoSizing = true;
            body.fontSizeMin = 20;
            body.fontSizeMax = 27;
            body.lineSpacing = -6;

            var next = UIFactory.Button(box.transform, "İleri", Theme.FcGreen, Color.white, 22, Next);
            UIFactory.PlaceAt((RectTransform)next.transform, new Vector2(1, 0.5f), new Vector2(1, 0.5f), new Vector2(-24, 4), new Vector2(160, 54));
            nextLabel = UIFactory.ButtonLabel(next);
            nextLabel.font = UIFactory.TitleFont;

            counter = UIFactory.Label(box.transform, "1 / 1", 13, Theme.WoodDark, TextAlignmentOptions.Bottom, true);
            counter.name = "SayfaNo";
            UIFactory.PlaceAt(counter.rectTransform, new Vector2(1, 0), new Vector2(1, 0), new Vector2(-24, 14), new Vector2(160, 20));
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
            var nameShadow = nameText.transform.parent.Find("YaziGolgesi");
            if (nameShadow != null) nameShadow.GetComponent<TextMeshProUGUI>().text = speaker.displayName;
            float left = hasPortrait ? 196f : 30f;
            body.rectTransform.offsetMin = new Vector2(left, body.rectTransform.offsetMin.y);
            var tagRt = (RectTransform)nameText.transform.parent;
            tagRt.anchoredPosition = new Vector2(hasPortrait ? 214f : 44f, tagRt.anchoredPosition.y);
            tagRt.sizeDelta = new Vector2(Mathf.Clamp(speaker.displayName.Length * 12f + 110f, 190f, 330f), tagRt.sizeDelta.y);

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
