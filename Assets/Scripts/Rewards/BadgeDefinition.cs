using SiWoC.Stackopolis.Globals;
using UnityEngine;

namespace SiWoC.Stackopolis.Rewards
{
    [CreateAssetMenu(fileName = "NewBadge", menuName = "Stackopolis/Badge Definition")]
    public class BadgeDefinition : ScriptableObject
    {
        [Tooltip("Stable id used in PlayerPrefs. Do not rename after shipping.")]
        public string id;
        public string title;
        [TextArea]
        public string description;
        public bool hideDescription;
        public Sprite icon;

        [Header("Unlock rule")]
        public BadgeRuleKind ruleKind;
        [Tooltip("Perfect streak, floors, scrap count, blue-cap count, etc.")]
        public int intThreshold;
        [Tooltip("Height meters, scrap efficiency (0-1), etc.")]
        public float floatThreshold;
        [Tooltip("Used by PerfectTower and BlueCap (and later type-specific scrap rules).")]
        public TowerType towerType;
    }
}
