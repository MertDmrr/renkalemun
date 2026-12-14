using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Renkalemun
{
    [Serializable]
    public class NamedSprite
    {
        public string name;
        public Sprite sprite;
    }

    [Serializable]
    public class SoundEntry
    {
        [Tooltip("Kodda kullanilan ad (or. click, success, menu)")]
        public string name;
        public AudioClip clip;
        [Range(0f, 1f)] public float volume = 1f;
    }

    /// <summary>
    /// Oyunun kullandigi tum gorseller, yazi tipleri, sesler ve prefablar.
    /// Resources/VarlikKutuphanesi.asset: bir gorseli ya da sesi degistirmek icin buradaki kutucuga yenisini surukle.
    /// </summary>
    [CreateAssetMenu(fileName = "VarlikKutuphanesi", menuName = "Renkalemun/Varlik Kutuphanesi")]
    public class AssetLibrary : ScriptableObject
    {
        public const string ResourcePath = "VarlikKutuphanesi";

        [Header("Marka")]
        public Sprite logo;
        public Sprite logoWhite;

        [Header("Arka planlar")]
        public Sprite menuBackground;
        public Sprite galleryWall;

        [Header("Renk karakteri")]
        public Sprite figureColorful;
        public Sprite figureWhite;
        [Tooltip("Sahne gorunumunde karakterin yerinde gorunen onizleme")]
        public Sprite characterPreview;
        [Tooltip("Poz dugmelerindeki kucuk resimler (CharacterArt poz sirasiyla)")]
        public Sprite[] poseThumbnails = new Sprite[6];

        [Header("Muze menusu")]
        [Tooltip("Oyun logosu (Renkalemun yazisi)")]
        public Sprite gameLogo;
        public Sprite museumBackground;
        public Sprite renkMenu;
        public Sprite bilgeFull;
        [Tooltip("Yatay kalem buton: renge boyanan govde")]
        public Sprite pencilButtonBody;
        [Tooltip("Yatay kalem buton: ahsap, yazi, golge")]
        public Sprite pencilButtonOverlay;
        [Tooltip("Kisa kalem butonlari icin Faber-Castell yazisiz ust katman (yazi etiketle carpismasin)")]
        public Sprite pencilButtonOverlayPlain;
        [Tooltip("Altin cerceveli kagit panel (9 dilim)")]
        public Sprite panel;
        [Tooltip("Pirinc baslik plakasi (9 dilim)")]
        public Sprite plaque;
        public Sprite closeButton;
        [Tooltip("Kucuk altin tablo cercevesi (9 dilim, ortasi bos)")]
        public Sprite frameSmall;
        [Tooltip("Muze etiketi karti (9 dilim)")]
        public Sprite label;
        public Sprite drape;
        public Sprite lockIcon;
        public Sprite ticket;
        public Sprite visitorCard;
        [Tooltip("Ana menudeki ziyaretci kartinda gorunen fotograf (vesikalik). Bos ise Resources/ZiyaretciFotografi klasorundeki ilk resim, o da yoksa Renk'in kucuk resmi gorunur. Sahne yeniden kurulsa da korunur.")]
        public Sprite visitorPhoto;
        [Tooltip("Rozet kutlamasindaki donen isik huzmeleri")]
        public Sprite rays;

        [Header("Baykus Bilge (canli)")]
        [Tooltip("Gozleri kapali kare (goz kirpma)")]
        public Sprite bilgeBlink;
        [Tooltip("Fenerin isik halesi (titresim icin ayri katman)")]
        public Sprite bilgeGlow;
        [Tooltip("Buyutecle arayan Bilge (degerlendirme)")]
        public Sprite bilgeSearch;
        public Sprite bilgeSearchBlink;

        [Header("Atolye arayuz kiti (Kenney UI Pack Adventure, CC0)")]
        [Tooltip("Ahsap cerceveli krem kagit panel (9 dilim)")]
        public Sprite kitPanel;
        [Tooltip("Kose demirli panel: buyuk pencereler (9 dilim)")]
        public Sprite kitPanelFancy;
        public Sprite kitPanelDark;
        [Tooltip("Kareli defter deseni (doseme)")]
        public Sprite kitGrid;
        [Tooltip("Krem buton (9 dilim, renge boyanabilir)")]
        public Sprite kitButton;
        public Sprite kitClose;
        [Tooltip("Baslik kurdelesi (kirmizi)")]
        public Sprite kitBanner;
        [Tooltip("Baslik kurdelesi (Faber-Castell yesili)")]
        public Sprite kitBannerGreen;
        public Sprite kitRound;
        [Tooltip("Ilerleme cubugu zemini (9 dilim)")]
        public Sprite kitBarBack;
        [Tooltip("Ilerleme cubugu dolgusu (9 dilim, renge boyanabilir)")]
        public Sprite kitBarFill;
        [Tooltip("Kaydirici tutamagi")]
        public Sprite kitKnob;

        [Header("Arayuz parcalari")]
        public Sprite rounded;
        public Sprite circle;
        public Sprite star;
        public Sprite ring;
        public Sprite dot;
        public Sprite frame;
        public Sprite lens;

        [Header("Simgeler")]
        public List<NamedSprite> icons = new List<NamedSprite>();

        [Header("Yazi tipleri")]
        public TMP_FontAsset bodyFont;
        public TMP_FontAsset heavyFont;
        public TMP_FontAsset titleFont;
        [Tooltip("Muze basliklari icin tirnakli yazi tipi")]
        public TMP_FontAsset displayFont;
        [Tooltip("Hikaye konusmalari icin el yazisi (Patrick Hand)")]
        public TMP_FontAsset dialogFont;

        [Header("Muzikler")]
        public List<SoundEntry> music = new List<SoundEntry>();

        [Header("Ses efektleri")]
        public List<SoundEntry> sfx = new List<SoundEntry>();

        [Header("Prefablar")]
        public GameObject loadingScreenPrefab;
        public GameObject storyPlayerPrefab;

        static AssetLibrary instance, fallback;

        public static AssetLibrary I
        {
            get
            {
                if (instance == null) instance = Resources.Load<AssetLibrary>(ResourcePath);
                if (instance != null) return instance;
                if (fallback == null) fallback = CreateInstance<AssetLibrary>();
                return fallback;
            }
        }

        public Sprite Icon(string iconName)
        {
            foreach (var n in icons)
                if (n.name == iconName) return n.sprite;
            return null;
        }

        public Sprite PoseThumb(int pose)
        {
            if (poseThumbnails == null || pose < 0 || pose >= poseThumbnails.Length) return null;
            return poseThumbnails[pose];
        }

        public SoundEntry FindMusic(string soundName)
        {
            foreach (var s in music)
                if (s.name == soundName) return s;
            return null;
        }

        public SoundEntry FindSfx(string soundName)
        {
            foreach (var s in sfx)
                if (s.name == soundName) return s;
            return null;
        }
    }
}
