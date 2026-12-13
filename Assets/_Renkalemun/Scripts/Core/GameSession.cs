using UnityEngine;

namespace Renkalemun
{
    /// <summary>
    /// Sahneler arasinda tasinan kucuk oturum bilgisi ve bolum sahnesi secimi.
    /// </summary>
    public static class GameSession
    {
        /// <summary>Kendi sahnesi olmayan bolumlerin oynandigi sablon sahne.</summary>
        public const string TemplateScene = "Game";

        public static int SelectedLevel = 0;

        /// <summary>
        /// Bolumun oynanacagi sahnenin adi: bolumun kendi sahnesi (LevelData > Sahne Adi) Build listesinde
        /// varsa o, yoksa verilen yedek sahne.
        /// </summary>
        public static string SceneFor(int index, string fallback = TemplateScene)
        {
            var db = LevelDatabase.Instance;
            if (db != null && index >= 0 && index < db.Count)
            {
                var lv = db.Get(index);
                if (lv != null && !string.IsNullOrEmpty(lv.sceneName) && Application.CanStreamedLevelBeLoaded(lv.sceneName))
                    return lv.sceneName;
            }
            return fallback;
        }

        /// <summary>Bolumu kendi sahnesinde (yukleme ekraniyla) acar.</summary>
        public static void Play(int index)
        {
            SelectedLevel = index;
            Time.timeScale = 1f;
            LoadingScreen.Load(SceneFor(index));
        }
    }
}
