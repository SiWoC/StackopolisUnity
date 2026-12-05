using System.Collections.Generic;
using SiWoC.Stackopolis.Globals;
using SiWoC.Stackopolis.Rewards;
using UnityEngine;

namespace SiWoC.Stackopolis.BuildTower
{
    /// <summary>
    /// Listens to the building site and reports each ended run (finished or game over)
    /// to <see cref="RewardsService"/>.
    /// </summary>
    public class TowerBadgeReporter : MonoBehaviour
    {
        [SerializeField] BuildingSite buildingSite;

        int bottomOnlyStreak;

        void OnEnable()
        {
            buildingSite.StatusChanged += OnTowerStatusChanged;
        }

        void OnDisable()
        {
            if (buildingSite)
                buildingSite.StatusChanged -= OnTowerStatusChanged;
        }

        /// <summary>
        /// Reports on the status change that ends the run; the building site raises it once per run.
        /// </summary>
        void OnTowerStatusChanged(TowerStatus status)
        {
            if (!status.Finished && !status.GameOver)
                return;

            ReportBottomOnlyStreak(status);
            if (status.Finished)
                ReportFinishedTower();
        }

        /// <summary>
        /// Counts game overs in a row that left only the bottom standing; any other ending restarts the count.
        /// The count lives as long as this scene.
        /// </summary>
        void ReportBottomOnlyStreak(TowerStatus status)
        {
            if (status.GameOver && status.Floors == 1)
                bottomOnlyStreak++;
            else
                bottomOnlyStreak = 0;

            RewardsService.Instance.ReportBottomOnlyStreak(bottomOnlyStreak);
        }

        void ReportFinishedTower()
        {
            RewardsService.Instance.ReportBlueCap(
                BuildSession.Instance.TowerTypeToBuild,
                TopMainMiddleCount(buildingSite.Blocks));
        }

        /// <summary>
        /// Run of main-variant middles directly under the roof.
        /// </summary>
        static int TopMainMiddleCount(IReadOnlyList<Block> blocks)
        {
            int count = 0;
            for (int i = blocks.Count - 1; i >= 0; i--)
            {
                Block block = blocks[i];
                if (block.type == BlockType.Roof)
                    continue;
                if (block.type != BlockType.Middle || block.alternate)
                    break;

                count++;
            }

            return count;
        }
    }
}
