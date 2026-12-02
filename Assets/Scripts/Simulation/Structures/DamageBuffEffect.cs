namespace CoreSiege.Simulation.Structures
{
    public class DamageBuffEffect : ISupportEffect
    {
        private readonly float bonusFraction;

        public DamageBuffEffect(float bonusFraction = 0.25f)
        {
            this.bonusFraction = bonusFraction;
        }

        public int ScrapIncome => 0;

        public void Apply(Structure target, StatsModifier modifiers)
        {
            // only apply to non-supporter structures
            if (target.Definition.Category == StructureCategory.Supporter) return;
            modifiers.DamageMultiplier += bonusFraction;
        }
    }
}
