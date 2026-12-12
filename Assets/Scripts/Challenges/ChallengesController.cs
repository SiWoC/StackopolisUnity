using SiWoC.Stackopolis.Globals;
using UnityEngine;

namespace SiWoC.Stackopolis.Challenges
{
    public class ChallengesController : MonoBehaviour
    {
        [SerializeField] ChallengeView challengePrefab;
        [SerializeField] Transform gridPanel;
        [SerializeField] string buildTowerSceneName = "BuildTower";

        void Start()
        {
            for (int i = gridPanel.childCount - 1; i >= 0; i--)
                Destroy(gridPanel.GetChild(i).gameObject);

            foreach (ChallengeDefinition definition in ChallengesService.Instance.Challenges)
            {
                ChallengeView view = Instantiate(challengePrefab, gridPanel);
                view.Bind(definition, OnChallengeSelected);
            }
        }

        public void OnBack()
        {
            GameFlow.Instance.Back();
        }

        void OnChallengeSelected(ChallengeDefinition definition)
        {
            BuildSession.Instance.PrepareChallenge(definition);
            GameFlow.Instance.Forward(buildTowerSceneName);
        }
    }
}
