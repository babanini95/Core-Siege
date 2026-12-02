namespace CoreSiege.Simulation.Structures
{
    public class ScrapIncomeEffect : ISupportEffect
    {
        public ScrapIncomeEffect(int scrapPerWave)
        {
            ScrapIncome = scrapPerWave;
        }

        public int ScrapIncome { get; }

        public void Apply(Structure target, StatsModifier modifiers) { }
    }
}
