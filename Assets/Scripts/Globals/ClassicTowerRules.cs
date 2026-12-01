namespace SiWoC.Stackopolis.Globals
{
    /// <summary>
    /// Classic build sizes: middles after the bottom, before the roof.
    /// </summary>
    public static class ClassicTowerRules
    {
        public const int ResidentialMiddleCount = 9;
        public const int CommercialMiddleCount = 19;
        public const int OfficeMiddleCount = 29;
        public const int LuxuryMiddleCount = 39;

        public static int MiddleCount(TowerType towerType) => towerType switch
        {
            TowerType.Residential => ResidentialMiddleCount,
            TowerType.Commercial => CommercialMiddleCount,
            TowerType.Office => OfficeMiddleCount,
            TowerType.Luxury => LuxuryMiddleCount,
            _ => ResidentialMiddleCount
        };
    }
}
