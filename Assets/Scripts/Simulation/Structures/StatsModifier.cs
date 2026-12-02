namespace CoreSiege.Simulation.Structures
{
    public class StatsModifier
    {
        private const float DefaultDamageMultiplier = 1f;

        public float DamageMultiplier = DefaultDamageMultiplier;
        public float HpBonus;

        public void Reset()
        {
            DamageMultiplier = DefaultDamageMultiplier;
            HpBonus = 0f;
        }
    }
}
