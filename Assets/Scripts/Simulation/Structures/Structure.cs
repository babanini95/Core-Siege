using System;
using CoreSiege.Simulation.Grid;

namespace CoreSiege.Simulation.Structures
{
    public class Structure
    {
        public readonly int Id;
        public readonly StructureDefinition Definition;
        public readonly GridPos Cell;
        public readonly StatsModifier Modifiers = new();

        public float CurrentHp { get; private set; }
        public bool IsDestroyed => CurrentHp <= 0f;
        public float MaxHp => Definition.MaxHp + Modifiers.HpBonus;

        public event Action<Structure> OnDestroyed;
        public event Action<Structure> OnHpChanged;

        public Structure(int id, StructureDefinition definition, GridPos cell)
        {
            Id = id;
            Definition = definition;
            Cell = cell;
            CurrentHp = definition.MaxHp;
        }

        public void Damage(float amount)
        {
            if (IsDestroyed) return;

            CurrentHp -= amount;
            OnHpChanged?.Invoke(this);

            if (CurrentHp <= 0f)
            {
                CurrentHp = 0f;
                OnDestroyed?.Invoke(this);
            }
        }
    }
}
