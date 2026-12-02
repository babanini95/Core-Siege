using System;
using CoreSiege.Simulation.Structures;

namespace CoreSiege.Simulation.Grid
{
    public class AdjacencyResolver
    {
        public event Action OnModifiersChanged;
        public void Recompute(GridModel grid)
        {
            foreach (Structure structure in grid.AllStructures)
            {
                structure.Modifiers.Reset();
            }

            foreach(Structure supporter in grid.AllStructures)
            {
                if (supporter.Definition.Category != StructureCategory.Supporter) continue;

                foreach (GridPos neighbourCell in grid.GetNeighbours4(supporter.Cell))
                {
                    Structure neighbour = grid.GetAt(neighbourCell);
                    if (neighbour == null) continue;

                    foreach (ISupportEffect effect in supporter.Definition.SupportEffects)
                    {
                        effect.Apply(neighbour, neighbour.Modifiers);
                    }
                }
            }
            OnModifiersChanged?.Invoke();
        }
    }
}
