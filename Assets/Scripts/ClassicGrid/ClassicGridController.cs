using SiWoC.Stackopolis.Globals;
using SiWoC.Stackopolis.Rewards;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SiWoC.Stackopolis.ClassicGrid
{
    public class ClassicGridController : MonoBehaviour
    {
        enum ConfirmScrapKind
        {
            None,
            ScrapNew,
            ReplaceExisting
        }

        [SerializeField] string buildTowerSceneName = "BuildTower";
        [SerializeField] ClassicRules rules = new ClassicRules();
        [SerializeField] TowerTypeVisuals visuals;
        [SerializeField] GridCell[] cells;
        [SerializeField] Toggle residentialToggle;
        [SerializeField] Toggle commercialToggle;
        [SerializeField] Toggle officeToggle;
        [SerializeField] Toggle luxuryToggle;
        [SerializeField] Image miniature;
        [SerializeField] TMP_Text cityInfoText;
        [SerializeField] GameObject towerTypePanel;
        [SerializeField] TMP_Text towerTypeText;
        [SerializeField] GameObject placePanel;
        [SerializeField] TMP_Text newTowerInfoText;
        [SerializeField] GameObject currentTowerInfoPanel;
        [SerializeField] TMP_Text currentTowerInfoText;
        [SerializeField] GameObject confirmScrapPanel;
        [SerializeField] TMP_Text confirmScrapText;
        [SerializeField] Button goButton;
        [SerializeField] Button yesScrapButton;
        [SerializeField] Button dontScrapButton;
        [SerializeField] float efficiencyThreshold = 0.74f;
        [SerializeField] Color positiveColor = new Color32(0x4F, 0xC8, 0x93, 0xFF);
        [SerializeField] Color cautionColor = new Color32(0xE8, 0x7E, 0x5D, 0xFF);
        [SerializeField] ScalePulse badgeEarnedDecoration;

        CityState city;
        TowerType selectedTowerType = TowerType.Residential;
        bool placing;
        ConfirmScrapKind confirmKind;
        GridCell pendingReplaceCell;
        string cityInfoFormat = "City population: {0}";
        string towerInfoFormat = "Tower type: {0}\nPopulation: {1}\nEfficiency: {2:P0}";
        string confirmScrapNewText = "Are you sure you want to scrap this new tower?";
        string confirmScrapExistingFormat = "Are you sure you want place your new tower here and scrap the existing tower?\nThis will take the city population\nfrom {0} to {1}.";

        void OnEnable()
        {
            RewardsService.Instance.BadgesEarned += OnBadgesEarned;
        }

        void OnDisable()
        {
            RewardsService.Instance.BadgesEarned -= OnBadgesEarned;
        }

        void Start()
        {
            city = CityState.FromJson(Settings.LoadClassicCityJson());
            confirmScrapPanel.SetActive(false);
            badgeEarnedDecoration.gameObject.SetActive(false);

            for (int i = 0; i < cells.Length; i++)
                cells[i].Bind(OnCellClicked);

            ApplyCityVisuals();

            if (BuildSession.Instance.HasPendingTower)
                EnterPlaceMode();
            else
                EnterSelectMode();
        }

        public void OnResidential(bool on)
        {
            if (!on)
                return;

            selectedTowerType = TowerType.Residential;
            ShowTowerTypePanel();
            RefreshTypePresentation(selectedTowerType);
            RefreshPlacementIndicators();
        }

        public void OnCommercial(bool on)
        {
            if (!on)
                return;

            selectedTowerType = TowerType.Commercial;
            ShowTowerTypePanel();
            RefreshTypePresentation(selectedTowerType);
            RefreshPlacementIndicators();
        }

        public void OnOffice(bool on)
        {
            if (!on)
                return;

            selectedTowerType = TowerType.Office;
            ShowTowerTypePanel();
            RefreshTypePresentation(selectedTowerType);
            RefreshPlacementIndicators();
        }

        public void OnLuxury(bool on)
        {
            if (!on)
                return;

            selectedTowerType = TowerType.Luxury;
            ShowTowerTypePanel();
            RefreshTypePresentation(selectedTowerType);
            RefreshPlacementIndicators();
        }

        public void OnCurrentInfoClick()
        {
            ShowTowerTypePanel();
            RefreshTypePresentation(selectedTowerType);
        }

        public void OnGo()
        {
            BuildSession.Instance.TowerTypeToBuild = selectedTowerType;
            GameFlow.Instance.Forward(buildTowerSceneName);
        }

        public void OnScrap()
        {
            confirmKind = ConfirmScrapKind.ScrapNew;
            pendingReplaceCell = null;
            confirmScrapText.text = confirmScrapNewText;
            // Scrapping the pending tower: positive when efficiency is below the threshold.
            ApplyScrapButtonColors(BuildSession.Instance.PendingTower.Efficiency < efficiencyThreshold);
            confirmScrapPanel.SetActive(true);
        }

        public void OnConfirmScrap()
        {
            if (confirmKind == ConfirmScrapKind.ScrapNew)
            {
                HideConfirmScrap();
                TowerStats pending = BuildSession.Instance.PendingTower;
                RewardsService.Instance.ReportScrap(pending.TowerType, pending.Efficiency);
                BuildSession.Instance.ClearPendingTower();
                EnterSelectMode();
                return;
            }

            GridCell cell = pendingReplaceCell;
            HideConfirmScrap();
            CityState.Lot lot = city.GetLot(cell.X, cell.Y);
            TowerStats scrapped = new TowerStats(lot.TowerType, lot.Floors, lot.Population, lot.HasRoof);
            Debug.Log("scrapped.Efficiency:" +  scrapped.Efficiency);
            RewardsService.Instance.ReportScrap(scrapped.TowerType, scrapped.Efficiency);
            PlacePendingOn(cell);
        }

        public void OnDontScrap()
        {
            HideConfirmScrap();
        }

        public void OnBack()
        {
            GameFlow.Instance.Back();
        }

        void OnBadgesEarned()
        {
            badgeEarnedDecoration.gameObject.SetActive(true);
            badgeEarnedDecoration.Pulse();
        }

        void OnCellClicked(GridCell cell)
        {
            if (!placing)
            {
                ShowExistingTowerInfo(cell);
                return;
            }

            TowerStats pending = BuildSession.Instance.PendingTower;
            if (!rules.CanPlace(pending.TowerType, cell.X, cell.Y, city))
                return;

            CityState.Lot lot = city.GetLot(cell.X, cell.Y);
            if (lot.Occupied)
            {
                OpenConfirmReplaceExisting(cell, lot, pending);
                return;
            }

            PlacePendingOn(cell);
        }

        void ShowExistingTowerInfo(GridCell cell)
        {
            CityState.Lot lot = city.GetLot(cell.X, cell.Y);
            if (!lot.Occupied)
                return;

            TowerStats info = new TowerStats(lot.TowerType, lot.Floors, lot.Population, lot.HasRoof);
            miniature.sprite = visuals.Miniature(lot.TowerType);
            currentTowerInfoText.text = string.Format(towerInfoFormat, info.TowerType, info.Population, info.Efficiency);
            ShowCurrentTowerInfoPanel();
        }

        void PlacePendingOn(GridCell cell)
        {
            TowerStats pending = BuildSession.Instance.PendingTower;
            city.Place(cell.X, cell.Y, pending.TowerType, pending.Floors, pending.Population, pending.HasRoof);
            cell.SetTowerSquare(visuals.GridSquare(pending.TowerType));
            RewardsService.Instance.ReportPopulation(city.Population);
            Settings.SaveClassicCity(city.ToJson());
            BuildSession.Instance.ClearPendingTower();
            EnterSelectMode();
        }

        void OpenConfirmReplaceExisting(GridCell cell, CityState.Lot lot, TowerStats pending)
        {
            confirmKind = ConfirmScrapKind.ReplaceExisting;
            pendingReplaceCell = cell;
            int populationAfter = city.Population - lot.Population + pending.Population;
            confirmScrapText.text = string.Format(confirmScrapExistingFormat, city.Population, populationAfter);
            ApplyScrapButtonColors(ReplaceIsPositive(pending, lot));
            confirmScrapPanel.SetActive(true);
        }

        /// <summary>
        /// Higher tier always wins. Same tier uses absolute population.
        /// </summary>
        static bool ReplaceIsPositive(TowerStats pending, CityState.Lot lot)
        {
            int pendingTier = (int)pending.TowerType;
            int lotTier = (int)lot.TowerType;
            if (pendingTier != lotTier)
                return pendingTier > lotTier;

            return pending.Population >= lot.Population;
        }

        void HideConfirmScrap()
        {
            confirmKind = ConfirmScrapKind.None;
            pendingReplaceCell = null;
            confirmScrapPanel.SetActive(false);
        }

        void ApplyScrapButtonColors(bool yesIsPositive)
        {
            Color yes = yesIsPositive ? positiveColor : cautionColor;
            Color dont = yesIsPositive ? cautionColor : positiveColor;
            SetButtonColor(yesScrapButton, yes);
            SetButtonColor(dontScrapButton, dont);
        }

        static void SetButtonColor(Button button, Color color)
        {
            ColorBlock block = button.colors;
            block.normalColor = color;
            block.highlightedColor = color;
            block.selectedColor = color;
            block.pressedColor = color * 0.85f;
            button.colors = block;
            button.targetGraphic.color = color;
        }

        void EnterPlaceMode()
        {
            placing = true;
            HideConfirmScrap();
            TowerStats pending = BuildSession.Instance.PendingTower;
            selectedTowerType = pending.TowerType;

            SetTypeToggleOn(pending.TowerType);
            newTowerInfoText.text = string.Format(towerInfoFormat, pending.TowerType, pending.Population, pending.Efficiency);

            SetTypeTogglesInteractable(false);
            goButton.interactable = false;
            ShowPlacePanel();

            RefreshTypePresentation(pending.TowerType);
            RefreshCityInfo();
            RefreshPlacementIndicators();
        }

        void EnterSelectMode()
        {
            placing = false;
            HideConfirmScrap();
            ShowTowerTypePanel();

            RefreshTypeToggles();
            SetTypeTogglesInteractable(true);
            goButton.interactable = true;
            SyncSelectedFromToggles();

            RefreshTypePresentation(selectedTowerType);
            RefreshCityInfo();
            RefreshPlacementIndicators();
        }

        void ShowTowerTypePanel()
        {
            towerTypePanel.SetActive(true);
            placePanel.SetActive(false);
            currentTowerInfoPanel.SetActive(false);
        }

        void ShowPlacePanel()
        {
            towerTypePanel.SetActive(false);
            placePanel.SetActive(true);
            currentTowerInfoPanel.SetActive(false);
        }

        void ShowCurrentTowerInfoPanel()
        {
            towerTypePanel.SetActive(false);
            placePanel.SetActive(false);
            currentTowerInfoPanel.SetActive(true);
        }

        void RefreshTypePresentation(TowerType towerType)
        {
            miniature.sprite = visuals.Miniature(towerType);
            towerTypeText.text = visuals.Description(towerType);
        }

        void RefreshCityInfo()
        {
            cityInfoText.text = string.Format(cityInfoFormat, city.Population);
        }

        void ApplyCityVisuals()
        {
            for (int i = 0; i < cells.Length; i++)
            {
                GridCell cell = cells[i];
                CityState.Lot lot = city.GetLot(cell.X, cell.Y);
                if (lot.Occupied)
                    cell.SetTowerSquare(visuals.GridSquare(lot.TowerType));
                else
                    cell.ClearTowerSquare();
            }
        }

        void RefreshTypeToggles()
        {
            SetToggleUnlocked(residentialToggle, rules.IsUnlocked(TowerType.Residential, city.Population));
            SetToggleUnlocked(commercialToggle, rules.IsUnlocked(TowerType.Commercial, city.Population));
            SetToggleUnlocked(officeToggle, rules.IsUnlocked(TowerType.Office, city.Population));
            SetToggleUnlocked(luxuryToggle, rules.IsUnlocked(TowerType.Luxury, city.Population));
        }

        void SetTypeTogglesInteractable(bool interactable)
        {
            residentialToggle.interactable = interactable && rules.IsUnlocked(TowerType.Residential, city.Population);
            commercialToggle.interactable = interactable && rules.IsUnlocked(TowerType.Commercial, city.Population);
            officeToggle.interactable = interactable && rules.IsUnlocked(TowerType.Office, city.Population);
            luxuryToggle.interactable = interactable && rules.IsUnlocked(TowerType.Luxury, city.Population);
        }

        void RefreshPlacementIndicators()
        {
            TowerType type = placing && BuildSession.Instance.HasPendingTower
                ? BuildSession.Instance.PendingTower.TowerType
                : selectedTowerType;
            Color color = ColorFor(type);

            for (int i = 0; i < cells.Length; i++)
            {
                GridCell cell = cells[i];
                if (rules.CanPlace(type, cell.X, cell.Y, city))
                    cell.OptionIndicator.Show(color);
                else
                    cell.OptionIndicator.Hide();
            }
        }

        Color ColorFor(TowerType towerType) => ToggleFor(towerType).graphic.color;

        Toggle ToggleFor(TowerType towerType) => towerType switch
        {
            TowerType.Residential => residentialToggle,
            TowerType.Commercial => commercialToggle,
            TowerType.Office => officeToggle,
            TowerType.Luxury => luxuryToggle,
            _ => residentialToggle
        };

        void SetTypeToggleOn(TowerType towerType)
        {
            residentialToggle.SetIsOnWithoutNotify(towerType == TowerType.Residential);
            commercialToggle.SetIsOnWithoutNotify(towerType == TowerType.Commercial);
            officeToggle.SetIsOnWithoutNotify(towerType == TowerType.Office);
            luxuryToggle.SetIsOnWithoutNotify(towerType == TowerType.Luxury);
        }

        static void SetToggleUnlocked(Toggle toggle, bool unlocked)
        {
            toggle.interactable = unlocked;
            if (!unlocked && toggle.isOn)
                toggle.SetIsOnWithoutNotify(false);
        }

        void SyncSelectedFromToggles()
        {
            if (luxuryToggle.isOn)
                selectedTowerType = TowerType.Luxury;
            else if (officeToggle.isOn)
                selectedTowerType = TowerType.Office;
            else if (commercialToggle.isOn)
                selectedTowerType = TowerType.Commercial;
            else
                selectedTowerType = TowerType.Residential;
        }
    }
}
