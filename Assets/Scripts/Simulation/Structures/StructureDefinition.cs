using System;

namespace CoreSiege.Simulation.Structures
{
    public class StructureDefinition
    {
        public string Id;
        public string DisplayName;
        public StructureCategory Category;
        public int Cost;
        public float MaxHp;
        public WeaponStats Weapon;
        public ISupportEffect[] SupportEffects = Array.Empty<ISupportEffect>();
    }
}
