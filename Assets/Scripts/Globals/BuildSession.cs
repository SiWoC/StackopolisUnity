using SiWoC.Stackopolis.BuildTower;
using SiWoC.Stackopolis.Challenges;
using UnityEngine;

namespace SiWoC.Stackopolis.Globals
{
    /// <summary>
    /// Run settings for a Build Tower session. Lives next to GameFlow (Boot / DontDestroyOnLoad).
    /// </summary>
    public class BuildSession : MonoBehaviour
    {
        public static BuildSession Instance { get; private set; }

        [SerializeField] GameMode gameMode = GameMode.Infinite;
        [SerializeField] TowerType towerTypeToBuild = TowerType.Residential;
        [SerializeField] Difficulty difficulty = Difficulty.Hard;
        [Tooltip("Default theme for Build Tower. Assign on Boot; always available after Awake.")]
        [SerializeField] BuildingTheme currentTheme;
        [SerializeField] ChallengeDefinition activeChallenge;

        BuildingTheme defaultTheme;

        /// <summary>
        /// When true, the chosen <see cref="Difficulty"/> applies (Infinite).
        /// When false, the run uses Hard (Classic / Challenge for now).
        /// </summary>
        public bool DifficultyActive { get; private set; } = true;

        public GameMode GameMode
        {
            get => gameMode;
            set => gameMode = value;
        }

        public TowerType TowerTypeToBuild
        {
            get => towerTypeToBuild;
            set => towerTypeToBuild = value;
        }

        public Difficulty Difficulty
        {
            get => difficulty;
            set
            {
                difficulty = value;
                Settings.SetDifficulty(value);
            }
        }

        /// <summary>
        /// Difficulty used by the run: the chosen value when <see cref="DifficultyActive"/>, otherwise Hard.
        /// </summary>
        public Difficulty EffectiveDifficulty =>
            DifficultyActive ? difficulty : Difficulty.Hard;

        public BuildingTheme CurrentTheme
        {
            get => currentTheme;
            set
            {
                if (value)
                    currentTheme = value;
            }
        }

        public ChallengeDefinition ActiveChallenge => activeChallenge;

        /// <summary>
        /// Challenge block feel for this role, or null when not in a challenge / role has no profile.
        /// </summary>
        public BlockProfile ProfileFor(BlockType type) =>
            activeChallenge ? activeChallenge.ProfileFor(type) : null;

        /// <summary>Infinite/Classic always; Challenge follows the definition flag.</summary>
        public bool ShowPopulation =>
            activeChallenge == null || activeChallenge.showPopulation;

        /// <summary>Infinite/Classic always; Challenge follows the definition flag.</summary>
        public bool ShowStreakTimer =>
            activeChallenge == null || activeChallenge.showStreakTimer;

        /// <summary>Infinite/Classic always; Challenge follows the definition flag.</summary>
        public bool ShowConfetti =>
            activeChallenge == null || activeChallenge.showConfetti;

        public bool HasPendingTower { get; private set; }

        public TowerStats PendingTower { get; private set; }

        public void SetPendingTower(TowerType towerType, int floors, int population, bool hasRoof)
        {
            PendingTower = new TowerStats(towerType, floors, population, hasRoof);
            HasPendingTower = true;
            Settings.SaveClassicPending(towerType, floors, population, hasRoof);
        }

        public void ClearPendingTower()
        {
            HasPendingTower = false;
            PendingTower = default;
            Settings.ClearClassicPending();
        }

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            difficulty = Settings.GetDifficulty();
            defaultTheme = currentTheme;

            if (Settings.TryLoadClassicPending(out TowerStats pending))
            {
                PendingTower = pending;
                HasPendingTower = true;
            }
        }

        public void PrepareInfinite()
        {
            gameMode = GameMode.Infinite;
            DifficultyActive = true;
            difficulty = Settings.GetDifficulty();
            ClearChallenge();
        }

        public void PrepareClassic()
        {
            gameMode = GameMode.Classic;
            DifficultyActive = false;
            difficulty = Difficulty.Hard;
            ClearChallenge();
        }

        public void PrepareChallenge(ChallengeDefinition definition)
        {
            gameMode = GameMode.Challenge;
            DifficultyActive = false;
            difficulty = Difficulty.Hard;
            activeChallenge = definition;
            if (definition && definition.theme)
                currentTheme = definition.theme;
        }

        void ClearChallenge()
        {
            activeChallenge = null;
            if (defaultTheme)
                currentTheme = defaultTheme;
        }
    }
}
