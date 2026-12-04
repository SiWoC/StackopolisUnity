using SiWoC.Stackopolis.Globals;
using UnityEngine;

namespace SiWoC.Stackopolis.Rewards
{
    public class RewardsController : MonoBehaviour
    {
        [SerializeField] BadgeView badgePrefab;
        [SerializeField] Transform gridPanel;

        void Start()
        {
            for (int i = gridPanel.childCount - 1; i >= 0; i--)
            {
                Destroy(gridPanel.GetChild(i).gameObject);
            }

            foreach (BadgeDefinition definition in RewardsService.Instance.Badges)
            {
                BadgeView view = Instantiate(badgePrefab, gridPanel);
                view.Bind(definition, Settings.IsBadgeEarned(definition.id), Settings.IsBadgeNew(definition.id));
            }
        }

        public void OnBack()
        {
            Settings.ClearNewBadgeFlags();
            GameFlow.Instance.Back();
        }
    }
}
