namespace CoreSiege.Simulation.Structures
{
    public interface ISupportEffect
    {
        // Adjacency-based effects modify the neighbour's stats     
        void Apply(Structure target, StatsModifier modifiers);

        // Not adjacency based. 0 for the others
        int ScrapIncome { get; }
    }
}
