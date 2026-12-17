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
        /// <summary>Ilk acilistaki "hos geldin, kaydol" penceresi gosterildi mi.</summary>
        public bool welcomed;
    }

    /// <summary>Ziyaretci ekleme / ad degistirme sonucu.</summary>
    public enum NameResult
    {
        Ok,
        Empty,
        Exists,
        Same,
        Full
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
            if (data.players.Count == 0) data.players.Add(new PlayerProfile { name = DefaultName });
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

        public const string DefaultName = "Oyuncu";
        public const int MaxPlayers = 12;
        public const int MaxNameLength = 14;

        /// <summary>Hic oynamamis, varsayilan adli kayit mi (ilk kayitta yeni kayit acmak yerine buna isim verilir).</summary>
        public static bool IsUnusedDefault(PlayerProfile p)
        {
            return p != null && p.name == DefaultName && p.levelsPlayed == 0 && p.PassedCount == 0
                && p.badges.Count == 0 && p.questBonus == 0 && p.questsCompleted == 0;
        }

        /// <summary>Yeni ziyaretci ekler ve secer.</summary>
        public static NameResult AddPlayer(string name)
        {
            name = CleanName(name);
            if (name.Length == 0) return NameResult.Empty;
            if (Find(name) != null) return NameResult.Exists;
            var cur = Current;
            if (Data.players.Count == 1 && IsUnusedDefault(cur))
            {
                cur.name = name;
                Data.current = name;
                Save();
                return NameResult.Ok;
            }
            if (Data.players.Count >= MaxPlayers) return NameResult.Full;
            Data.players.Add(new PlayerProfile { name = name });
            Data.current = name;
            Save();
            return NameResult.Ok;
        }

        /// <summary>Su anki ziyaretcinin adini degistirir (ilerleme korunur).</summary>
        public static NameResult RenameCurrent(string name)
        {
            name = CleanName(name);
            if (name.Length == 0) return NameResult.Empty;
            var cur = Current;
            if (name == cur.name) return NameResult.Same;
            var other = Find(name);
            if (other != null && other != cur) return NameResult.Exists;
            cur.name = name;
            Data.current = name;
            Save();
            return NameResult.Ok;
        }

        public static bool SelectPlayer(string name)
        {
            var p = Find(name);
            if (p == null) return false;
            Data.current = p.name;
            Save();
            return true;
        }

        /// <summary>Ziyaretciyi siler. Son kalan ziyaretci silinemez.</summary>
        public static bool DeletePlayer(string name)
        {
            var p = Find(name);
            if (p == null || Data.players.Count <= 1) return false;
            bool wasCurrent = p == Current;
            Data.players.Remove(p);
            if (wasCurrent || Find(Data.current) == null) Data.current = Data.players[0].name;
            Save();
            return true;
        }

        /// <summary>Bas/son bosluklari ve cift bosluklari temizler, en fazla 14 harf.</summary>
        public static string CleanName(string name)
        {
            if (name == null) return "";
            name = System.Text.RegularExpressions.Regex.Replace(name.Trim(), @"\s+", " ");
            if (name.Length > MaxNameLength) name = name.Substring(0, MaxNameLength).Trim();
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
            data.players.Add(new PlayerProfile { name = DefaultName });
            data.musicOn = music;
            data.sfxOn = sfx;
            Save();
        }
    }
}
