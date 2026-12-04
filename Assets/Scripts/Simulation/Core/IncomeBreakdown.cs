namespace CoreSiege.Simulation.Core
{
    public readonly struct IncomeBreakdown
    {
        public readonly int BaseIncome;
        public readonly int RigIncome;
        public int Total => BaseIncome + RigIncome;

        public IncomeBreakdown(int baseIncome, int rigIncome)
        {
            BaseIncome = baseIncome;
            RigIncome = rigIncome;
        }
    }
}
