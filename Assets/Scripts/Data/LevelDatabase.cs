using System.Collections.Generic;
using UnityEngine;

namespace Renkalemun
{
    /// <summary>
    /// Tum bolumlerin sirali listesi. Resources/LevelDatabase.asset olarak durur.
    /// </summary>
    [CreateAssetMenu(fileName = "LevelDatabase", menuName = "Renkalemun/Bolum Listesi")]
    public class LevelDatabase : ScriptableObject
    {
        public List<LevelData> levels = new List<LevelData>();

        static LevelDatabase instance;

        public static LevelDatabase Instance
        {
            get
            {
                if (instance == null) instance = Resources.Load<LevelDatabase>("LevelDatabase");
                return instance;
            }
        }

        public int Count => levels != null ? levels.Count : 0;

        public LevelData Get(int index)
        {
            if (Count == 0) return null;
            return levels[Mathf.Clamp(index, 0, Count - 1)];
        }
    }
}
