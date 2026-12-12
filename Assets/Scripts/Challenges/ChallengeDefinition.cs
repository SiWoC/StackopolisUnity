using SiWoC.Stackopolis.BuildTower;
using UnityEngine;

namespace SiWoC.Stackopolis.Challenges
{
    /// <summary>
    /// One selectable challenge: menu card, theme, block feel per role, and win target.
    /// </summary>
    [CreateAssetMenu(fileName = "NewChallenge", menuName = "Stackopolis/Challenge Definition")]
    public class ChallengeDefinition : ScriptableObject
    {
        [Tooltip("Stable id used in PlayerPrefs. Do not rename after shipping.")]
        public string id;
        public string title;
        [TextArea]
        public string description;
        public Sprite icon;

        [Header("Presentation")]
        public BuildingTheme theme;

        [Header("Block feel")]
        [Tooltip("Leave empty to use the BuildTower floor prefab defaults.")]
        public BlockProfile bottomProfile;
        public BlockProfile middleProfile;
        public BlockProfile roofProfile;

        [Header("Goal")]
        [Tooltip("Middles that must stay on the tower to clear (e.g. 10 chicks). Bottom is not counted.")]
        public int targetMiddleCount = 10;

        [Header("Build Tower features")]
        [Tooltip("Population scoring, people spawn, and population in the height UI.")]
        public bool showPopulation = true;
        [Tooltip("Perfect speed-bonus streak timer and extra population.")]
        public bool showStreakTimer = true;
        [Tooltip("Confetti burst on a perfect landing.")]
        public bool showConfetti = true;

        public BlockProfile ProfileFor(BlockType type) => type switch
        {
            BlockType.Bottom => bottomProfile,
            BlockType.Middle => middleProfile,
            BlockType.Roof => roofProfile,
            _ => middleProfile
        };
    }
}
