using UnityEngine;

namespace Renkalemun
{
    /// <summary>
    /// Muzik ve ses efektleri. Sahnedeki "SesYoneticisi" nesnesidir ve sahneler arasinda yasar.
    /// Klipler Varlik Kutuphanesi'ndeki Muzikler / Ses efektleri listelerinden ada gore bulunur.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        [Header("Kaynaklar")]
        [SerializeField] AudioSource music;
        [SerializeField] AudioSource sfx;

        [Header("Ses seviyeleri")]
        [Range(0f, 1f)] public float musicVolume = 0.4f;
        [Range(0f, 1f)] public float sfxVolume = 0.85f;

        static AudioManager instance;

        public static string CurrentMusic { get; private set; }

        static AudioManager I
        {
            get
            {
                if (instance == null)
                {
                    instance = FindAnyObjectByType<AudioManager>();
                    if (instance == null) instance = new GameObject("SesYoneticisi").AddComponent<AudioManager>();
                    instance.Setup();
                }
                return instance;
            }
        }

        void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            Setup();
        }

        void Setup()
        {
            if (Application.isPlaying)
            {
                // Sahneler arasinda yasamasi icin kok nesne olmali
                if (transform.parent != null) transform.SetParent(null);
                DontDestroyOnLoad(gameObject);
            }
            if (music == null) music = gameObject.AddComponent<AudioSource>();
            if (sfx == null) sfx = gameObject.AddComponent<AudioSource>();
            music.loop = true;
            music.playOnAwake = false;
            music.volume = musicVolume;
            sfx.playOnAwake = false;
            sfx.volume = sfxVolume;
        }

        void OnValidate()
        {
            if (music != null && Application.isPlaying) ApplyMusicVolume();
            else if (music != null) music.volume = musicVolume;
            if (sfx != null) sfx.volume = sfxVolume;
        }

        public static void PlayMusic(string name)
        {
            CurrentMusic = name;
            var m = I;
            SoundEntry e = AssetLibrary.I.FindMusic(name);
            if (e == null || e.clip == null) return;
            m.currentEntryVolume = e.volume;
            m.ApplyMusicVolume();
            if (m.music.clip == e.clip && m.music.isPlaying) return;
            m.music.clip = e.clip;
            if (SaveSystem.Data.musicOn) m.music.Play();
        }

        public static void Sfx(string name, float volume = 1f)
        {
            if (!SaveSystem.Data.sfxOn) return;
            SoundEntry e = AssetLibrary.I.FindSfx(name);
            if (e == null || e.clip == null) return;
            I.sfx.PlayOneShot(e.clip, volume * e.volume * SaveSystem.Data.sfxVolume);
        }

        public static void SetMusic(bool on)
        {
            SaveSystem.Data.musicOn = on;
            SaveSystem.Save();
            var m = I;
            if (on)
            {
                if (m.music.clip != null && !m.music.isPlaying) m.music.Play();
            }
            else m.music.Stop();
        }

        float currentEntryVolume = 1f;

        void ApplyMusicVolume()
        {
            if (music != null) music.volume = musicVolume * currentEntryVolume * SaveSystem.Data.musicVolume;
        }

        /// <summary>0-1 arasi muzik sesi (Ayarlar kaydiricisi).</summary>
        public static void SetMusicVolume(float v)
        {
            SaveSystem.Data.musicVolume = Mathf.Clamp01(v);
            SaveSystem.Save();
            I.ApplyMusicVolume();
        }

        /// <summary>0-1 arasi efekt sesi (Ayarlar kaydiricisi).</summary>
        public static void SetSfxVolume(float v)
        {
            SaveSystem.Data.sfxVolume = Mathf.Clamp01(v);
            SaveSystem.Save();
        }

        public static void SetSfx(bool on)
        {
            SaveSystem.Data.sfxOn = on;
            SaveSystem.Save();
        }
    }
}
