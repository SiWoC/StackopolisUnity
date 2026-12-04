using System;
using System.Collections.Generic;
using SiWoC.Stackopolis.Globals;
using UnityEngine;

namespace SiWoC.Stackopolis.Rewards
{
    /// <summary>
    /// Evaluates badge rules from gameplay reports and records unlocks in Settings.
    /// Singleton started at boot (DontDestroyOnLoad).
    /// </summary>
    public class RewardsService : MonoBehaviour
    {
        public static RewardsService Instance { get; private set; }

        [SerializeField] List<BadgeDefinition> badges = new List<BadgeDefinition>();

        public IReadOnlyList<BadgeDefinition> Badges => badges;

        /// <summary>Raised after one or more badges newly unlock and progress is saved.</summary>
        public event Action BadgesEarned;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void ReportPerfectStreak(int count)
        {
            TryUnlockMatching(BadgeRuleKind.PerfectStreak, def => count >= def.intThreshold);
        }

        public void ReportFloors(int floors)
        {
            TryUnlockMatching(BadgeRuleKind.Floors, def => floors >= def.intThreshold);
        }

        public void ReportHeight(float meters)
        {
            TryUnlockMatching(BadgeRuleKind.Height, def => meters >= def.floatThreshold);
        }

        public void ReportPerfectTower(TowerType towerType)
        {
            TryUnlockMatching(BadgeRuleKind.PerfectTower, def => def.towerType == towerType);
        }

        /// <summary>
        /// One scrapped tower: increments lifetime scrap count and may unlock
        /// scrap-count and scrap-efficiency badges.
        /// </summary>
        public void ReportScrap(TowerType towerType, float efficiency)
        {
            int scrapCount = Settings.IncrementScrapCount();

            TryUnlockMatching(BadgeRuleKind.ScrapCount, def => scrapCount >= def.intThreshold);
            TryUnlockMatching(BadgeRuleKind.ScrapEfficiency, def => efficiency >= def.floatThreshold);
            // towerType reserved for later type-specific scrap rules
            _ = towerType;
        }

        public void ReportBlueCap(int topBlueCount)
        {
            TryUnlockMatching(BadgeRuleKind.BlueCap, def => topBlueCount >= def.intThreshold);
        }

        public void ReportMoon()
        {
            TryUnlockMatching(BadgeRuleKind.Moon, _ => true);
        }

        void TryUnlockMatching(BadgeRuleKind kind, Func<BadgeDefinition, bool> matches)
        {
            bool changed = false;
            foreach (BadgeDefinition def in badges)
            {
                if (def.ruleKind != kind)
                    continue;
                if (!matches(def))
                    continue;
                if (!Settings.TryEarnBadge(def.id))
                    continue;

                changed = true;
                Debug.Log($"Badge unlocked: {def.id} ({def.title})");
            }

            if (changed)
            {
                Settings.SaveBadgeProgress();
                BadgesEarned?.Invoke();
            }
        }
    }
}
