using System;
using System.Collections.Generic;
using UnityEngine;

namespace Renkalemun
{
    public enum StorySpeaker
    {
        Anlatici,
        Renk,
        Bilge,
        Kutu
    }

    [Serializable]
    public class StoryPage
    {
        [Tooltip("Bu sayfada ekranda gorunen sahne resmi")]
        public Sprite image;
        [Tooltip("Konusan karakter (portresi ve adi Oyun Ayarlari > Hikaye bolumunden gelir)")]
        public StorySpeaker speaker;
        [TextArea(3, 6)] public string text;
    }

    /// <summary>
    /// Bir hikaye sekansi: baslik ve sirali sayfalar. Metinleri ve resimleri Inspector'dan degistirebilirsin.
    /// </summary>
    [CreateAssetMenu(fileName = "HikayeSekansi", menuName = "Renkalemun/Hikaye Sekansi")]
    public class StorySequence : ScriptableObject
    {
        public string title = "Sekans";
        public List<StoryPage> pages = new List<StoryPage>();

        public int Count => pages != null ? pages.Count : 0;
    }
}
