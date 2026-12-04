using CoreSiege.Simulation.Structures;
using System;
using System.Collections.Generic;

namespace CoreSiege.Simulation.Grid
{
    public class GridModel
    {
        private const int SpawnZoneColumns = 2;

        private readonly Dictionary<GridPos, Structure> structuresByCell = new();
        private int nextStructureId = 1;

        public int Width { get; }
        public int Height { get; }

        public IEnumerable<Structure> AllStructures => structuresByCell.Values;

        public event Action<Structure> OnStructurePlaced;
        public event Action<Structure> OnStructureRemoved;

        public GridModel(int width, int height)
        {
            Width = width;
            Height = height;
        }

        public bool IsInside(GridPos pos) =>
            pos.X >= 0 && pos.X < Width && pos.Y >= 0 && pos.Y < Height;

        public bool IsBuildable(GridPos pos) => IsInside(pos) && pos.X >= SpawnZoneColumns;

        public Structure GetAt(GridPos pos)
        {
            structuresByCell.TryGetValue(pos, out Structure structure);
            return structure;
        }

        public PlaceResult TryPlace(StructureDefinition definition, GridPos pos, out Structure placed)
        {
            placed = null;
            if (!IsInside(pos)) return PlaceResult.OutOfBounds;
            if (!IsBuildable(pos)) return PlaceResult.NotBuildable;
            if (structuresByCell.ContainsKey(pos)) return PlaceResult.Occupied;

            placed = new Structure(nextStructureId++, definition, pos);
            structuresByCell[pos] = placed;
            OnStructurePlaced?.Invoke(placed);
            return PlaceResult.Success;
        }

        // Used for the Core at setup, which sits in a non-restricted cell but is placed by the game
        public Structure ForcePlace(StructureDefinition definition, GridPos pos)
        {
            var structure = new Structure(nextStructureId++, definition, pos);
            structuresByCell[pos] = structure;
            OnStructurePlaced?.Invoke(structure);
            return structure;
        }

        public void Remove(Structure structure)
        {
            if (structure == null) return;
            if (GetAt(structure.Cell) != structure) return;
            if (structuresByCell.Remove(structure.Cell))
            {
                OnStructureRemoved?.Invoke(structure);
            }
        }

        public IEnumerable<GridPos> GetNeighbours4(GridPos pos)
        {
            var candidates = new[]
            {
                new GridPos(pos.X + 1, pos.Y),
                new GridPos(pos.X - 1, pos.Y),
                new GridPos(pos.X, pos.Y + 1),
                new GridPos(pos.X, pos.Y - 1),
            };
            foreach (GridPos candidate in candidates)
            {
                if (IsInside(candidate)) yield return candidate;
            }
        }
    }
}