using UnityEngine;

namespace Renkalemun
{
    /// <summary>
    /// Ekran modu. Bilgisayar surumu ilk acilista tam ekran (kenarliksiz) baslar; boylece kucuk
    /// ekranli dizustu bilgisayarlarda pencerenin alt kismi gorev cubugunun arkasinda kalmaz.
    /// Pencere modunda pencere, ekrana sigacak 16:9 boyuta ayarlanir.
    /// </summary>
    public static class EkranAyari
    {
        static bool applied;

        /// <summary>Oyun acildiginda bir kez cagrilir (ana menu).</summary>
        public static void ApplyOnce()
        {
            if (applied || Application.isEditor) return;
            applied = true;
#if !UNITY_WEBGL
            var d = SaveSystem.Data;
            if (!d.displayChosen) d.fullscreen = true;
            Set(d.fullscreen);
#endif
        }

        /// <summary>Su an tam ekranda mi (web surumunde tarayicinin durumu).</summary>
        public static bool IsFull
        {
            get
            {
#if UNITY_WEBGL
                return Screen.fullScreen;
#else
                return SaveSystem.Data.fullscreen;
#endif
            }
        }

        public static void Set(bool full)
        {
            if (Application.isEditor) return;
#if UNITY_WEBGL
            Screen.fullScreen = full;
#else
            Resolution desk = Screen.currentResolution;
            if (full)
            {
                Screen.SetResolution(desk.width, desk.height, FullScreenMode.FullScreenWindow);
                return;
            }
            // pencere: masaustunun %90 genisligine ve %80 yuksekligine sigan en buyuk 16:9 boyut
            int maxW = Mathf.RoundToInt(desk.width * 0.9f);
            int maxH = Mathf.RoundToInt(desk.height * 0.8f);
            int w = Mathf.Min(maxW, Mathf.RoundToInt(maxH * 16f / 9f));
            int h = Mathf.RoundToInt(w * 9f / 16f);
            w = Mathf.Max(w, 640);
            h = Mathf.Max(h, 360);
            Screen.SetResolution(w, h, FullScreenMode.Windowed);
#endif
        }
    }
}
