using System;

namespace SiWoC.Stackopolis.Globals
{
    /// <summary>
    /// Floors / population / roof for a Classic tower (pending or placed), plus efficiency.
    /// </summary>
    public readonly struct TowerStats
    {
        // Match BuildingSite perfectPopulation / maxPerfectPopulation defaults (Infinite + Classic).
        const int PerfectPopulation = 10;
        const int MaxPerfectPopulation = 20;

        public readonly TowerType TowerType;
        public readonly int Floors;
        public readonly int Population;
        public readonly bool HasRoof;

        public TowerStats(TowerType towerType, int floors, int population, bool hasRoof)
        {
            TowerType = towerType;
            Floors = floors;
            Population = population;
            HasRoof = hasRoof;
        }

        /// <summary>
        /// Population relative to an ultimate Classic tower of this type (0..1).
        /// Max = bottom at perfect pop plus middles on an unbroken speed streak; roof does not score.
        /// </summary>
        public float Efficiency
        {
            get
            {
                int max = MaxPopulation(TowerType);
                return max > 0 ? (float)Population / max : 0f;
            }
        }

        public static int MaxPopulation(TowerType towerType) =>
            MaxPopulationForMiddles(
                ClassicTowerRules.MiddleCount(towerType),
                PerfectPopulation,
                MaxPerfectPopulation);

        /// <summary>
        /// Bottom at <paramref name="perfectPopulation"/> + streak awards per middle
        /// (<paramref name="perfectPopulation"/>, +1, … capped at <paramref name="maxPerfectPopulation"/>).
        /// </summary>
        public static int MaxPopulationForMiddles(
            int middleCount,
            int perfectPopulation,
            int maxPerfectPopulation)
        {
            int sum = perfectPopulation;
            for (int i = 0; i < middleCount; i++)
                sum += Math.Min(perfectPopulation + i, maxPerfectPopulation);
            return sum;
        }
    }
}
