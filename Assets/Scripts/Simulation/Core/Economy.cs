using CoreSiege.Simulation.Grid;
using CoreSiege.Simulation.Structures;
using System;

namespace CoreSiege.Simulation.Core
{
    public class Economy
    {
        public int Scrap { get; private set; }

        public event Action<int> OnScrapChanged;

        public Economy(int startingScrap)
        {
            Scrap = startingScrap;
        }

        public bool CanAfford(int cost) => Scrap >= cost;

        public bool TrySpend(int cost)
        {
            if (cost < 0 || Scrap < cost) return false;
            Scrap -= cost;
            OnScrapChanged?.Invoke(Scrap);
            return true;
        }

        public void Add(int amount)
        {
            Scrap += amount;
            OnScrapChanged?.Invoke(Scrap);
        }

        public void Reset(int startingScrap)
        {
            Scrap = startingScrap;
            OnScrapChanged?.Invoke(Scrap);
        }

        public IncomeBreakdown CalculateIncome(GridModel grid, int baseIncome)
        {
            int rigIncome = 0;
            foreach (Structure structure in grid.AllStructures)
            {
                if (structure.IsDestroyed) continue;
                foreach (ISupportEffect effect in structure.Definition.SupportEffects)
                {
                    rigIncome += effect.ScrapIncome;
                }
            }
            return new IncomeBreakdown(baseIncome, rigIncome);
        }
    }
}
