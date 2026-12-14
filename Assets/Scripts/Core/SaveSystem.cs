using System;
using System.Collections.Generic;
using UnityEngine;

namespace Renkalemun
{
    /// <summary>Bir oyuncunun tum ilerlemesi.</summary>
    [Serializable]
    public class PlayerProfile
    {
        public string name = "Oyuncu";
        public int unlocked = 1;
        public List<int> bestScores = new List<int>();
        public List<float> bestCamo = new List<float>();
        public List<int> stars = new List<int>();
        public List<string> badges = new List<string>();
        public int questBonus;
        public string questDate = "";
        public bool questDone;
        /// <summary>Bugun tamamlanan gunluk gorevler (bit maskesi, 3 gorev).</summary>
        public int questMask;
        public int questsCompleted;
        public int levelsPlayed;
        public int storyFlags;

        public int TotalScore
        {
            get
            {
                int t = questBonus;
                foreach (int s in bestScores) t += s;
                return t;
            }
        }

        public int TotalStars
        {
            get
            {
                int t = 0;
                foreach (int s in stars) t += s;
                return t;
            }
        }

        public int PassedCount
        {
            get
            {
                int t = 0;
                foreach (int s in bestScores) if (s > 0) t++;
                return t;
            }
        }

        public bool HasBadge(string id)
        {
            return badges.Contains(id);
        }
    }

    [Serializable]
    public class SaveData
    {
        public string current = "Oyuncu";
        public List<PlayerProfile> players = new List<PlayerProfile>();
        public bool musicOn = true;
        public bool sfxOn = true;
        public float musicVolume = 0.8f;
        public float sfxVolume = 0.9f;
        public bool fullscreen;
        /// <summary>Oyuncu ekran modunu kendisi sectiyse true (yoksa bilgisayar surumu tam ekran baslar).</summary>
        public bool displayChosen;
    }

    /// <summary>
    /// PlayerPrefs uzerinde JSON olarak tutulan kayit. WebGL'de tarayicida, Windows'ta kayit defterinde saklanir.
    /// </summary>
    public static class SaveSystem
    {
        const string Key = "renkalemun_kayit_v1";
        public const int StoryIntro = 1;
        public const int StoryGallery = 2;
        public const int StoryEnding = 4;

        static SaveData data;

        public static SaveData Data
        {
            get
            {
                if (data == null) Load();
                return data;
            }
        }

        public static void Load()
        {
            string json = PlayerPrefs.GetString(Key, "");
            data = null;
            if (!string.IsNullOrEmpty(json))
            {
                try { data = JsonUtility.FromJson<SaveData>(json); }
                catch (Exception) { data = null; }
            }
            if (data == null) data = new SaveData();
            if (data.players == null) data.players = new List<PlayerProfile>();
            if (data.players.Count == 0) data.players.Add(new PlayerProfile { name = "Oyuncu" });
            if (Find(data.current) == null) data.current = data.players[0].name;
        }

        public static void Save()
        {
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(Data));
            PlayerPrefs.Save();
        }

        static PlayerProfile Find(string name)
        {
            if (data == null || string.IsNullOrEmpty(name)) return null;
            foreach (var p in data.players)
                if (string.Equals(p.name, name, StringComparison.OrdinalIgnoreCase)) return p;
            return null;
        }

        public static PlayerProfile Current
        {
            get
            {
                var p = Find(Data.current);
                if (p == null)
                {
                    p = Data.players[0];
                    Data.current = p.name;
                }
                return p;
            }
        }

        /// <summary>Verilen isimde oyuncuyu secer; yoksa olusturur.</summary>
        public static PlayerProfile SelectOrCreate(string name)
        {
            name = Clean(name);
            if (string.IsNullOrEmpty(name)) return Current;
            var p = Find(name);
            if (p == null)
            {
                p = new PlayerProfile { name = name };
                Data.players.Add(p);
            }
            Data.current = p.name;
            Save();
            return p;
        }

        /// <summary>Su anki oyuncunun adini degistirir.</summary>
        public static void RenameCurrent(string name)
        {
            name = Clean(name);
            if (string.IsNullOrEmpty(name)) return;
            if (Find(name) != null) { SelectOrCreate(name); return; }
            Current.name = name;
            Data.current = name;
            Save();
        }

        static string Clean(string name)
        {
            if (name == null) return "";
            name = name.Trim();
            if (name.Length > 14) name = name.Substring(0, 14);
            return name;
        }

        public static void EnsureSize(PlayerProfile p, int levelCount)
        {
            while (p.bestScores.Count < levelCount) p.bestScores.Add(0);
            while (p.bestCamo.Count < levelCount) p.bestCamo.Add(0f);
            while (p.stars.Count < levelCount) p.stars.Add(0);
            p.unlocked = Mathf.Clamp(p.unlocked, 1, Mathf.Max(1, levelCount));
        }

        /// <summary>
        /// Liderlik tablosu: toplam puana gore; esitlikte daha cok yildizi olan, sonra alfabetik isim one gecer.
        /// </summary>
        public static List<PlayerProfile> Leaderboard(int count)
        {
            var list = new List<PlayerProfile>(Data.players);
            list.Sort((a, b) =>
            {
                int c = b.TotalScore.CompareTo(a.TotalScore);
                if (c != 0) return c;
                c = b.TotalStars.CompareTo(a.TotalStars);
                if (c != 0) return c;
                return string.Compare(a.name, b.name, StringComparison.OrdinalIgnoreCase);
            });
            if (list.Count > count) list.RemoveRange(count, list.Count - count);
            return list;
        }

        public static void ResetAll()
        {
            bool music = Data.musicOn, sfx = Data.sfxOn;
            data = new SaveData();
            data.players.Add(new PlayerProfile { name = "Oyuncu" });
            data.musicOn = music;
            data.sfxOn = sfx;
            Save();
        }
    }
}
