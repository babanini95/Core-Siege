namespace CoreSiege.Simulation.Structures
{
    public readonly struct WeaponStats
    {
        public readonly int Range;
        public readonly int MinRange;
        public readonly float Dps;

        public WeaponStats(int range, int minRange, float dps)
        {
            Range = range;
            MinRange = minRange;
            Dps = dps;
        }
    }
}
