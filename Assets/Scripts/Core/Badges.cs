using System;
using System.Collections.Generic;
using UnityEngine;

namespace Renkalemun
{
    /// <summary>Bir bolumun sonucunu rozet ve gorev kontrolune tasir.</summary>
    public struct LevelResultInfo
    {
        public int levelIndex;
        public int levelCount;
        public bool passed;
        public float camo;
        public float complexity;
        public float timeUsedRatio;
        public int eyedropperUses;
        public int stars;
        public int pose;
    }

    /// <summary>Rozet bilgisi: ad, aciklama ve simge Oyun Ayarlari > Rozetler listesinden gelir.</summary>
    public class BadgeDef
    {
        public readonly string id;

        public BadgeDef(string id)
        {
            this.id = id;
        }

        BadgeConfig Cfg => GameSettings.I.Badge(id);
        public string name => Cfg != null ? Cfg.displayName : id;
        public string description => Cfg != null ? Cfg.description : "";
        public Sprite icon => Cfg != null ? Cfg.icon : null;
    }

    /// <summary>Dokuz rozet ve kazanma kosullari.</summary>
    public static class Badges
    {
        public static readonly BadgeDef[] All =
        {
            new BadgeDef("ilk_firca"),
            new BadgeDef("usta_ressam"),
            new BadgeDef("hizli_firca"),
            new BadgeDef("damlaliksiz"),
            new BadgeDef("goz_onunde"),
            new BadgeDef("uc_yildiz"),
            new BadgeDef("galeri_gezgini"),
            new BadgeDef("muze_sampiyonu"),
            new BadgeDef("gorev_avcisi")
        };

        public static BadgeDef Get(string id)
        {
            foreach (var b in All) if (b.id == id) return b;
            return null;
        }

        public static Sprite Icon(string id)
        {
            var b = Get(id);
            return b != null ? b.icon : null;
        }

        /// <summary>Kosulu saglanan ve daha once alinmamis rozetleri profile ekler, yenileri dondurur.</summary>
        public static List<BadgeDef> Evaluate(PlayerProfile p, LevelResultInfo r)
        {
            var earned = new List<BadgeDef>();
            if (r.passed)
            {
                Try(p, "ilk_firca", true, earned);
                Try(p, "usta_ressam", r.camo >= 0.90f, earned);
                Try(p, "hizli_firca", r.timeUsedRatio <= 0.5f, earned);
                Try(p, "damlaliksiz", r.eyedropperUses == 0, earned);
                Try(p, "goz_onunde", r.complexity >= 0.55f, earned);
                Try(p, "uc_yildiz", r.stars >= 3, earned);
            }
            Try(p, "galeri_gezgini", p.PassedCount >= 5, earned);
            Try(p, "muze_sampiyonu", r.levelCount > 0 && p.PassedCount >= r.levelCount, earned);
            Try(p, "gorev_avcisi", p.questsCompleted >= 3, earned);
            return earned;
        }

        static void Try(PlayerProfile p, string id, bool condition, List<BadgeDef> earned)
        {
            if (!condition || p.HasBadge(id)) return;
            p.badges.Add(id);
            earned.Add(Get(id));
        }
    }

    /// <summary>
    /// Gunun gorevleri: her gun 3 kucuk gorev acilir (sirayla gosterilir, ama hangisi once yapilirsa o sayilir).
    /// Her tamamlanan gorev +300 puan verir ve Gorev Avcisi rozetine sayilir.
    /// </summary>
    public static class DailyQuest
    {
        public const int PerDay = 3;
        public static int Bonus => GameSettings.I.dailyQuestBonus;

        static readonly string[] Ids = { "damlaliksiz", "uc_yildiz", "yildiz_poz", "hizli", "kamuflaj85", "unlu_tablo", "top_poz" };

        static readonly string[] Texts =
        {
            "Damlalık kullanmadan bir bölüm geç.",
            "Bir bölümü 3 yıldızla bitir.",
            "'Yıldız' pozunda saklanarak bir bölüm geç.",
            "Sürenin yarısı dolmadan bir bölüm geç.",
            "Bir bölümde en az %85 kamuflaj yap.",
            "Ünlü bir tabloda (2. bölüm ve sonrası) bir bölüm geç.",
            "'Top' pozunda saklanarak bir bölüm geç."
        };

        static int TodayIndex
        {
            get
            {
                int days = (int)(DateTime.Now.Date - new DateTime(2026, 1, 1)).TotalDays;
                return ((days % Ids.Length) + Ids.Length) % Ids.Length;
            }
        }

        /// <summary>Gunun k. gorevinin listedeki yeri (3 gorev hep farkli olur).</summary>
        static int QuestAt(int k)
        {
            return (TodayIndex + k * 3) % Ids.Length;
        }

        public static string TodayKey => DateTime.Now.ToString("yyyy-MM-dd");
        public static string TodayText => Texts[QuestAt(0)];

        /// <summary>Bugun tamamlanan gorevlerin bit maskesi (eski kayitlardaki tek gorev = 1. bit).</summary>
        static int Mask(PlayerProfile p)
        {
            if (p.questDate != TodayKey) return 0;
            return p.questMask | (p.questDone ? 1 : 0);
        }

        public static int DoneCountToday(PlayerProfile p)
        {
            int m = Mask(p), n = 0;
            for (int k = 0; k < PerDay; k++) if ((m & (1 << k)) != 0) n++;
            return n;
        }

        public static bool IsDoneToday(PlayerProfile p)
        {
            return DoneCountToday(p) >= PerDay;
        }

        /// <summary>Siradaki (henuz yapilmamis) gorevin metni; hepsi bittiyse bos.</summary>
        public static string CurrentText(PlayerProfile p)
        {
            int m = Mask(p);
            for (int k = 0; k < PerDay; k++) if ((m & (1 << k)) == 0) return Texts[QuestAt(k)];
            return "";
        }

        static bool Check(string id, LevelResultInfo r)
        {
            if (!r.passed) return false;
            switch (id)
            {
                case "damlaliksiz": return r.eyedropperUses == 0;
                case "uc_yildiz": return r.stars >= 3;
                case "yildiz_poz": return r.pose == 1;
                case "hizli": return r.timeUsedRatio <= 0.5f;
                case "kamuflaj85": return r.camo >= 0.85f;
                case "unlu_tablo": return r.levelIndex >= 1;
                case "top_poz": return r.pose == 3;
            }
            return false;
        }

        /// <summary>Bu sonucla tamamlanan yeni gorev sayisini dondurur (puan ve sayac profile eklenir).</summary>
        public static int TryComplete(PlayerProfile p, LevelResultInfo r)
        {
            int m = Mask(p);
            int added = 0;
            for (int k = 0; k < PerDay; k++)
            {
                if ((m & (1 << k)) != 0) continue;
                if (!Check(Ids[QuestAt(k)], r)) continue;
                m |= 1 << k;
                added++;
            }
            if (added == 0) return 0;
            p.questDate = TodayKey;
            p.questMask = m;
            p.questDone = (m & 1) != 0;
            p.questBonus += Bonus * added;
            p.questsCompleted += added;
            return added;
        }
    }
}
