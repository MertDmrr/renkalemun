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
        [Tooltip("Rozet kutlamasindaki donen isik huzmeleri")]
        public Sprite rays;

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
