using UnityEngine;

namespace Renkalemun
{
    /// <summary>
    /// Bir bolumun (tablonun) tum ayarlari.
    /// </summary>
    [CreateAssetMenu(fileName = "Level", menuName = "Renkalemun/Bolum Verisi")]
    public class LevelData : ScriptableObject
    {
        [Header("Genel")]
        public string levelName = "Yeni Bolum";
        [TextArea(2, 5)] public string description;

        [Header("Tablo")]
        public Texture2D painting;
        public bool isFamousPainting;
        public string artist;
        public string paintingTitle;
        public string year;
        [TextArea(2, 5)] public string funFact;

        [Header("Zorluk")]
        [Tooltip("Saniye cinsinden boyama suresi")]
        public float timeLimit = 90f;
        [Range(0f, 1f), Tooltip("Gecmek icin gereken kamuflaj orani")]
        public float passThreshold = 0.6f;
        [Range(1, 6)] public int difficulty = 1;
        [Tooltip("Renk karakterinin tablo uzerindeki buyuklugu")]
        public float characterScale = 0.9f;

        [Header("Sahne")]
        [Tooltip("Bu bolumun oynandigi sahnenin adi (Scenes/Bolumler). Bos birakilirsa Game sablon sahnesi kullanilir.")]
        public string sceneName;
    }
}
