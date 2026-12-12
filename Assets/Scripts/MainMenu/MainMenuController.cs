using SiWoC.Stackopolis.Globals;
using UnityEngine;
using UnityEngine.UI;

namespace SiWoC.Stackopolis.MainMenu
{
    public class MainMenuController : MonoBehaviour
    {
        [SerializeField] string buildTowerSceneName = "BuildTower";
        [SerializeField] string classicGridSceneName = "ClassicGrid";
        [SerializeField] string rewardsSceneName = "Rewards";
        [SerializeField] string challengesSceneName = "Challenges";
        [SerializeField] GameObject difficultyBlur;
        [SerializeField] Toggle difficultyEasy;
        [SerializeField] Toggle difficultyMedium;
        [SerializeField] Toggle difficultyHard;
        [SerializeField] GameObject newRewardsDecoration;

        void Start()
        {
            difficultyBlur.SetActive(false);
            newRewardsDecoration.SetActive(Settings.AnyNewBadges());
            SyncDifficultyToggles();
        }

        public void OnDifficultyEasy(bool on)
        {
            if (on)
                BuildSession.Instance.Difficulty = Difficulty.Easy;
        }

        public void OnDifficultyMedium(bool on)
        {
            if (on)
                BuildSession.Instance.Difficulty = Difficulty.Medium;
        }

        public void OnDifficultyHard(bool on)
        {
            if (on)
                BuildSession.Instance.Difficulty = Difficulty.Hard;
        }

        public void OnInfinite()
        {
            BuildSession.Instance.PrepareInfinite();
            BuildSession.Instance.TowerTypeToBuild = TowerType.Residential;

            SyncDifficultyToggles();
            difficultyBlur.SetActive(true);
        }

        public void OnClassic()
        {
            BuildSession.Instance.PrepareClassic();
            GameFlow.Instance.Forward(classicGridSceneName);
        }

        public void OnChallenges()
        {
            GameFlow.Instance.Forward(challengesSceneName);
        }

        public void OnRewards()
        {
            GameFlow.Instance.Forward(rewardsSceneName);
        }

        public void OnGo()
        {
            difficultyBlur.SetActive(false);
            GameFlow.Instance.Forward(buildTowerSceneName);
        }

        public void OnExit()
        {
            Application.Quit();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
        }

        void SyncDifficultyToggles()
        {
            Difficulty difficulty = BuildSession.Instance.Difficulty;
            difficultyEasy.SetIsOnWithoutNotify(difficulty == Difficulty.Easy);
            difficultyMedium.SetIsOnWithoutNotify(difficulty == Difficulty.Medium);
            difficultyHard.SetIsOnWithoutNotify(difficulty == Difficulty.Hard);
        }
    }
}
