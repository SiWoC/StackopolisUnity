using SiWoC.Stackopolis.Globals;
using SiWoC.Stackopolis.Rewards;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SiWoC.Stackopolis.BuildTower
{
    public class BuildTowerController : MonoBehaviour
    {
        [SerializeField] CraneDriver craneDriver;
        [SerializeField] BuildingSite buildingSite;
        [SerializeField] CameraFollow cameraFollow;
        [SerializeField] BackgroundSkyStack backgroundSkyStack;
        [SerializeField] AmbientFlyerSpawner ambientFlyerSpawner;
        [SerializeField] GameObject startButton;
        [SerializeField] GameObject gameOverImage;
        [SerializeField] GameObject finishActionButton;
        [SerializeField] TMP_Text finishActionButtonText;
        [SerializeField] GameObject bottomPanel;
        [SerializeField] GameObject highScorePanel;
        [SerializeField] TMP_Text highScoreText;
        [SerializeField] TMP_Text heightText;
        [SerializeField] TMP_Text difficultyText;
        [SerializeField] GameObject[] backupBlocks;
        [SerializeField] GameObject perfectStreakPanel;
        [SerializeField] Slider perfectStreakTimer;
        [SerializeField] Slider perfectStreakBonusCounter;
        [SerializeField] TMP_Text populationBonusText;
        [SerializeField] TMP_Text populationBonusNotification;
        [SerializeField] float populationBonusNotificationYOffset = 0.25f;
        [SerializeField] float populationBonusNotificationDuration = 0.8f;
        [SerializeField] ScalePulse badgeEarnedDecoration;

        string heightFormat;
        string heightFormatWithoutPopulation;
        string highScoreFormat;
        string populationBonusTextFormat;
        string populationBonusNotificationFormat;
        float populationBonusNotificationX;
        float populationBonusNotificationHideAt;

        void Awake()
        {
            heightFormat = heightText.text;
            heightFormatWithoutPopulation = StripFormatLinesWithPlaceholder(heightFormat, "{2}");
            highScoreFormat = highScoreText.text;
            populationBonusTextFormat = populationBonusText ? populationBonusText.text : "Perfect streak bonus +{0}";
            populationBonusNotificationFormat = populationBonusNotification ? populationBonusNotification.text : "Streak bonus +{0}";
            populationBonusNotificationX = populationBonusNotification
                ? populationBonusNotification.rectTransform.anchoredPosition.x
                : 0f;
            difficultyText.text = BuildSession.Instance.EffectiveDifficulty.ToString();
            RefreshHighScoreText();
        }

        void OnEnable()
        {
            buildingSite.StatusChanged += OnTowerStatusChanged;
            buildingSite.PerfectBonusAwarded += OnPerfectBonusAwarded;
            RewardsService.Instance.BadgesEarned += OnBadgesEarned;
        }

        void OnDisable()
        {
            if (buildingSite)
            {
                buildingSite.StatusChanged -= OnTowerStatusChanged;
                buildingSite.PerfectBonusAwarded -= OnPerfectBonusAwarded;
            }

            RewardsService.Instance.BadgesEarned -= OnBadgesEarned;
        }

        void Start()
        {
            startButton.SetActive(true);
            gameOverImage.SetActive(false);
            finishActionButton.SetActive(false);
            bottomPanel.SetActive(true);
            if (BuildSession.Instance.GameMode == GameMode.Infinite)
            {
                finishActionButtonText.text = "Again";
                highScorePanel.SetActive(true);
            }
            else
            {
                finishActionButtonText.text = "Place Tower";
                highScorePanel.SetActive(false);
            }
            HidePerfectStreakPanel();
            HidePopulationBonusNotification();
            HideBadgeEarnedDecoration();
            OnTowerStatusChanged(buildingSite.Status);
        }

        void Update()
        {
            RefreshPerfectStreakPanel();
            if (populationBonusNotification
                && populationBonusNotification.gameObject.activeSelf
                && Time.time >= populationBonusNotificationHideAt)
            {
                populationBonusNotification.gameObject.SetActive(false);
            }
        }

        public void OnStart()
        {
            startButton.SetActive(false);
            gameOverImage.SetActive(false);
            finishActionButton.SetActive(false);
            bottomPanel.SetActive(false);
            craneDriver.ResetRound();
            buildingSite.Reset();
            cameraFollow.ResetFollow();
            backgroundSkyStack.ResetStack();
            ambientFlyerSpawner.ResetSpawn();
            HidePerfectStreakPanel();
            HidePopulationBonusNotification();
            HideBadgeEarnedDecoration();
            craneDriver.Begin();
        }

        public void OnBack()
        {
            GameFlow.Instance.Back();
        }

        void OnTowerStatusChanged(TowerStatus status)
        {
            int meters = Mathf.RoundToInt(status.Meters);
            heightText.text = BuildSession.Instance.ShowPopulation
                ? string.Format(heightFormat, status.Floors, meters, status.Population)
                : string.Format(heightFormatWithoutPopulation, status.Floors, meters);
            for (int i = 0; i < backupBlocks.Length; i++)
                backupBlocks[i].SetActive(i < status.LivesRemaining);

            if (status.Finished)
            {
                TryStoreClassicPending(status);
                gameOverImage.SetActive(false);
                finishActionButton.SetActive(true);
                bottomPanel.SetActive(true);
                return;
            }

            if (status.GameOver)
            {
                if (BuildSession.Instance.GameMode == GameMode.Infinite)
                {
                    Settings.TrySetHighScoreFloors(status.Floors, status.Population, BuildSession.Instance.EffectiveDifficulty);
                    RefreshHighScoreText();
                }
                else
                {
                    TryStoreClassicPending(status);
                }

                gameOverImage.SetActive(true);
                finishActionButton.SetActive(true);
                bottomPanel.SetActive(true);
            }
        }

        void TryStoreClassicPending(TowerStatus status)
        {
            if (BuildSession.Instance.GameMode != GameMode.Classic || status.Floors <= 0)
                return;

            bool hasRoof = buildingSite.Top && buildingSite.Top.type == BlockType.Roof;
            BuildSession.Instance.SetPendingTower(
                BuildSession.Instance.TowerTypeToBuild,
                status.Floors,
                status.Population,
                hasRoof);
        }

        public void OnFinishAction()
        {
            if (BuildSession.Instance.GameMode == GameMode.Classic)
            {
                GameFlow.Instance.Back();
            }
            else
            {
                OnStart();
            }
        }

        void RefreshHighScoreText()
        {
            Difficulty difficulty = BuildSession.Instance.EffectiveDifficulty;
            int floors = Settings.GetHighScoreFloors(difficulty);
            int meters = Mathf.RoundToInt(floors * buildingSite.MetersPerFloor);
            int population = Settings.GetHighScorePopulation(difficulty);
            highScoreText.text = string.Format(highScoreFormat, floors, meters, population);
        }

        void RefreshPerfectStreakPanel()
        {
            if (!BuildSession.Instance.ShowStreakTimer)
            {
                if (perfectStreakPanel.activeSelf)
                    perfectStreakPanel.SetActive(false);
                return;
            }

            bool active = buildingSite.BonusStreakActive;
            if (perfectStreakPanel.activeSelf != active)
                perfectStreakPanel.SetActive(active);

            if (!active)
                return;

            perfectStreakTimer.value = buildingSite.BonusStreakNormalized;
            perfectStreakBonusCounter.value = buildingSite.BonusStreakBonus;
            if (populationBonusText)
                populationBonusText.text = string.Format(populationBonusTextFormat, buildingSite.BonusStreakBonus);
        }

        void HidePerfectStreakPanel()
        {
            perfectStreakPanel.SetActive(false);
        }

        void OnPerfectBonusAwarded(Vector3 seamWorldPoint, int receivedBonus)
        {
            if (!BuildSession.Instance.ShowStreakTimer || !BuildSession.Instance.ShowPopulation)
                return;

            ShowPopulationBonusNotification(seamWorldPoint, receivedBonus);
        }

        void ShowPopulationBonusNotification(Vector3 seamWorldPoint, int receivedBonus)
        {
            if (receivedBonus <= 0)
                return;

            if (!TryWorldToCanvasPoint(
                    seamWorldPoint + Vector3.up * populationBonusNotificationYOffset,
                    out Vector2 anchoredPosition))
            {
                return;
            }

            anchoredPosition.x = populationBonusNotificationX;
            populationBonusNotification.rectTransform.anchoredPosition = anchoredPosition;
            populationBonusNotification.text = string.Format(populationBonusNotificationFormat, receivedBonus);
            populationBonusNotification.gameObject.SetActive(true);
            populationBonusNotificationHideAt = Time.time + populationBonusNotificationDuration;
        }

        bool TryWorldToCanvasPoint(Vector3 worldPoint, out Vector2 anchoredPosition)
        {
            anchoredPosition = default;
            Canvas canvas = populationBonusNotification.canvas;
            if (!canvas)
                return false;

            RectTransform canvasRect = canvas.transform as RectTransform;
            Camera worldCamera = Camera.main;
            Vector3 screenPoint = worldCamera ? worldCamera.WorldToScreenPoint(worldPoint) : Vector3.zero;
            Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
            return RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect,
                screenPoint,
                uiCamera,
                out anchoredPosition);
        }

        void HidePopulationBonusNotification()
        {
            populationBonusNotificationHideAt = 0f;
            if (populationBonusNotification)
                populationBonusNotification.gameObject.SetActive(false);
        }

        void OnBadgesEarned()
        {
            ShowBadgeEarnedDecoration();
        }

        void ShowBadgeEarnedDecoration()
        {
            badgeEarnedDecoration.gameObject.SetActive(true);
            badgeEarnedDecoration.Pulse();
        }

        void HideBadgeEarnedDecoration()
        {
            badgeEarnedDecoration.gameObject.SetActive(false);
        }

        /// <summary>
        /// Drops lines that contain the placeholder so Height can omit "{2} people".
        /// </summary>
        static string StripFormatLinesWithPlaceholder(string format, string placeholder)
        {
            if (string.IsNullOrEmpty(format))
                return "{0} floors\n{1} m";

            string[] lines = format.Replace("\r\n", "\n").Split('\n');
            var kept = new System.Collections.Generic.List<string>(lines.Length);
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].IndexOf(placeholder, System.StringComparison.Ordinal) >= 0)
                    continue;
                kept.Add(lines[i]);
            }

            return kept.Count > 0 ? string.Join("\n", kept) : "{0} floors\n{1} m";
        }
    }
}
