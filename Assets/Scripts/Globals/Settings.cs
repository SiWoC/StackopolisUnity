using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace SiWoC.Stackopolis.Globals
{
    public static class Settings
    {
        const string PrefHighScoreFloors = "HighScoreFloors";
        const string PrefHighScorePopulation = "HighScorePopulation";
        const string PrefDifficulty = "Difficulty";
        const string PrefClassicCity = "ClassicCity";
        const string PrefClassicPending = "ClassicPending";
        const string PrefClassicPendingHas = "ClassicPendingHas";
        const string PrefEarnedBadges = "EarnedBadges";
        const string PrefNewBadges = "NewBadges";
        const string PrefScrapCount = "ScrapCount";
        const char BadgeIdSeparator = ',';

        public static Difficulty GetDifficulty()
        {
            return (Difficulty)PlayerPrefs.GetInt(PrefDifficulty, (int)Difficulty.Hard);
        }

        public static void SetDifficulty(Difficulty difficulty)
        {
            PlayerPrefs.SetInt(PrefDifficulty, (int)difficulty);
            PlayerPrefs.Save();
        }

        public static int GetHighScoreFloors(Difficulty difficulty)
        {
            return PlayerPrefs.GetInt(PrefHighScoreFloors + difficulty, 0);
        }

        public static int GetHighScorePopulation(Difficulty difficulty)
        {
            return PlayerPrefs.GetInt(PrefHighScorePopulation + difficulty, 0);
        }

        /// <summary>
        /// Writes the high score for <paramref name="difficulty"/> only when
        /// <paramref name="floors"/> is higher than the stored value.
        /// Stores <paramref name="population"/> beside that floors record.
        /// </summary>
        /// <returns>True if a new high score was stored.</returns>
        public static bool TrySetHighScoreFloors(int floors, int population, Difficulty difficulty)
        {
            if (floors <= GetHighScoreFloors(difficulty))
                return false;

            PlayerPrefs.SetInt(PrefHighScoreFloors + difficulty, floors);
            PlayerPrefs.SetInt(PrefHighScorePopulation + difficulty, population);
            PlayerPrefs.Save();
            return true;
        }

        public static void SaveClassicCity(string json)
        {
            PlayerPrefs.SetString(PrefClassicCity, json);
            PlayerPrefs.Save();
        }

        public static string LoadClassicCityJson()
        {
            return PlayerPrefs.GetString(PrefClassicCity, string.Empty);
        }

        public static void SaveClassicPending(TowerType towerType, int floors, int population, bool hasRoof)
        {
            PlayerPrefs.SetInt(PrefClassicPendingHas, 1);
            PlayerPrefs.SetInt(PrefClassicPending + "Type", (int)towerType);
            PlayerPrefs.SetInt(PrefClassicPending + "Floors", floors);
            PlayerPrefs.SetInt(PrefClassicPending + "Population", population);
            PlayerPrefs.SetInt(PrefClassicPending + "HasRoof", hasRoof ? 1 : 0);
            PlayerPrefs.Save();
        }

        public static void ClearClassicPending()
        {
            PlayerPrefs.SetInt(PrefClassicPendingHas, 0);
            PlayerPrefs.Save();
        }

        public static bool TryLoadClassicPending(out TowerStats pending)
        {
            if (PlayerPrefs.GetInt(PrefClassicPendingHas, 0) == 0)
            {
                pending = default;
                return false;
            }

            pending = new TowerStats(
                (TowerType)PlayerPrefs.GetInt(PrefClassicPending + "Type", 0),
                PlayerPrefs.GetInt(PrefClassicPending + "Floors", 0),
                PlayerPrefs.GetInt(PrefClassicPending + "Population", 0),
                PlayerPrefs.GetInt(PrefClassicPending + "HasRoof", 0) != 0);
            return true;
        }

        static HashSet<string> earnedBadgeIds;
        static HashSet<string> newBadgeIds;
        static int scrapCount;
        static bool scrapCountLoaded;

        public static bool IsBadgeEarned(string badgeId)
        {
            EnsureBadgeProgressLoaded();
            return earnedBadgeIds.Contains(badgeId);
        }

        public static bool IsBadgeNew(string badgeId)
        {
            EnsureBadgeProgressLoaded();
            return newBadgeIds.Contains(badgeId);
        }

        public static bool AnyNewBadges()
        {
            EnsureBadgeProgressLoaded();
            return newBadgeIds.Count > 0;
        }
        /// <summary>Marks a badge earned and new in memory. Call <see cref="SaveBadgeProgress"/> after a batch.</summary>
        /// <returns>True when this id was not earned yet.</returns>
        public static bool TryEarnBadge(string badgeId)
        {
            EnsureBadgeProgressLoaded();
            if (!earnedBadgeIds.Add(badgeId))
                return false;

            newBadgeIds.Add(badgeId);
            return true;
        }

        public static void ClearNewBadgeFlags()
        {
            EnsureBadgeProgressLoaded();
            if (newBadgeIds.Count == 0)
                return;

            newBadgeIds.Clear();
            SaveBadgeProgress();
        }

        public static void SaveBadgeProgress()
        {
            EnsureBadgeProgressLoaded();
            PlayerPrefs.SetString(PrefEarnedBadges, JoinIds(earnedBadgeIds));
            PlayerPrefs.SetString(PrefNewBadges, JoinIds(newBadgeIds));
            PlayerPrefs.Save();
        }

        public static int ScrapCount
        {
            get
            {
                EnsureScrapCountLoaded();
                return scrapCount;
            }
        }

        public static int IncrementScrapCount()
        {
            EnsureScrapCountLoaded();
            scrapCount++;
            PlayerPrefs.SetInt(PrefScrapCount, scrapCount);
            PlayerPrefs.Save();
            return scrapCount;
        }

        static void EnsureBadgeProgressLoaded()
        {
            if (earnedBadgeIds != null)
                return;

            earnedBadgeIds = new HashSet<string>(SplitIds(PlayerPrefs.GetString(PrefEarnedBadges, string.Empty)));
            newBadgeIds = new HashSet<string>(SplitIds(PlayerPrefs.GetString(PrefNewBadges, string.Empty)));
        }

        static void EnsureScrapCountLoaded()
        {
            if (scrapCountLoaded)
                return;

            scrapCount = PlayerPrefs.GetInt(PrefScrapCount, 0);
            scrapCountLoaded = true;
        }

        static string[] SplitIds(string raw)
        {
            if (string.IsNullOrEmpty(raw))
                return System.Array.Empty<string>();

            return raw.Split(BadgeIdSeparator);
        }

        static string JoinIds(IEnumerable<string> ids)
        {
            StringBuilder sb = new StringBuilder();
            foreach (string id in ids)
            {
                if (sb.Length > 0)
                    sb.Append(BadgeIdSeparator);
                sb.Append(id);
            }

            return sb.ToString();
        }
    }
}
