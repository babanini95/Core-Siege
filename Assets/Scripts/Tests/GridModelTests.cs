using System.Collections.Generic;
using System.Linq;
using CoreSiege.Simulation.Grid;
using CoreSiege.Simulation.Structures;
using NUnit.Framework;

public class GridModelTests
{
    private const int GridWidth = 12;
    private const int GridHeight = 8;
    private const int FirstBuildableColumn = 2; // SpawnZoneColumns in GridModel
    private const int ExpectedPlaceResultCount = 4;

    private static readonly GridPos BuildableCell = new(5, 3);
    private static readonly GridPos CorePosition = new(11, 3);

    private GridModel grid;
    private StructureDefinition weaponDefinition;
    private StructureDefinition coreDefinition;

    [SetUp]
    public void SetUp()
    {
        grid = new GridModel(GridWidth, GridHeight);
        weaponDefinition = new StructureDefinition { Category = StructureCategory.Weapon, MaxHp = 50 };
        coreDefinition = new StructureDefinition { Category = StructureCategory.Core, MaxHp = 200 };
    }

    // Constructor and bounds

    [Test]
    public void Constructor_StoresWidthAndHeight()
    {
        Assert.AreEqual(GridWidth, grid.Width);
        Assert.AreEqual(GridHeight, grid.Height);
    }

    [TestCase(0, 0, true)]
    [TestCase(GridWidth - 1, GridHeight - 1, true)]
    [TestCase(-1, 0, false)]
    [TestCase(0, -1, false)]
    [TestCase(GridWidth, 0, false)]
    [TestCase(0, GridHeight, false)]
    public void IsInside_ChecksGridBounds(int x, int y, bool expected)
    {
        Assert.AreEqual(expected, grid.IsInside(new GridPos(x, y)));
    }

    [TestCase(0, 0, false)]
    [TestCase(FirstBuildableColumn - 1, 4, false)]
    [TestCase(FirstBuildableColumn, 0, true)]
    [TestCase(GridWidth - 1, GridHeight - 1, true)]
    [TestCase(GridWidth, 0, false)]
    [TestCase(FirstBuildableColumn, -1, false)]
    public void IsBuildable_ExcludesSpawnZoneAndOutOfBounds(int x, int y, bool expected)
    {
        Assert.AreEqual(expected, grid.IsBuildable(new GridPos(x, y)));
    }

    // Queries

    [Test]
    public void GetAt_EmptyCell_ReturnsNull()
    {
        Assert.IsNull(grid.GetAt(BuildableCell));
    }

    [Test]
    public void GetAt_OutOfBounds_ReturnsNull()
    {
        Assert.IsNull(grid.GetAt(new GridPos(-5, 100)));
    }

    [Test]
    public void AllStructures_ListsEveryPlacedStructure()
    {
        grid.TryPlace(weaponDefinition, new GridPos(3, 0), out Structure first);
        grid.TryPlace(weaponDefinition, new GridPos(4, 0), out Structure second);

        List<Structure> all = grid.AllStructures.ToList();

        Assert.AreEqual(2, all.Count);
        Assert.Contains(first, all);
        Assert.Contains(second, all);
    }

    [Test]
    public void PlacedStructures_GetUniqueIds()
    {
        grid.TryPlace(weaponDefinition, new GridPos(3, 0), out Structure first);
        grid.TryPlace(weaponDefinition, new GridPos(4, 0), out Structure second);
        Structure core = grid.ForcePlace(coreDefinition, CorePosition);

        var ids = new HashSet<int> { first.Id, second.Id, core.Id };

        Assert.AreEqual(3, ids.Count);
    }

    // TryPlace results

    [Test]
    public void TryPlace_Success_PlacesStructureAndReturnsIt()
    {
        var pos = new GridPos(FirstBuildableColumn, 0);

        PlaceResult result = grid.TryPlace(weaponDefinition, pos, out Structure placed);

        Assert.AreEqual(PlaceResult.Success, result);
        Assert.IsNotNull(placed);
        Assert.AreSame(placed, grid.GetAt(pos));
        Assert.AreEqual(pos, placed.Cell);
        Assert.AreSame(weaponDefinition, placed.Definition);
    }

    [TestCase(-1, 0)]
    [TestCase(0, -1)]
    [TestCase(GridWidth, 0)]
    [TestCase(0, GridHeight)]
    public void TryPlace_OutOfBounds_ReturnsOutOfBounds_AndPlacesNothing(int x, int y)
    {
        PlaceResult result = grid.TryPlace(weaponDefinition, new GridPos(x, y), out Structure placed);

        Assert.AreEqual(PlaceResult.OutOfBounds, result);
        Assert.IsNull(placed);
    }

    [TestCase(0, 0)]
    [TestCase(FirstBuildableColumn - 1, GridHeight - 1)]
    public void TryPlace_SpawnZone_ReturnsNotBuildable(int x, int y)
    {
        PlaceResult result = grid.TryPlace(weaponDefinition, new GridPos(x, y), out Structure placed);

        Assert.AreEqual(PlaceResult.NotBuildable, result);
        Assert.IsNull(placed);
    }

    [Test]
    public void TryPlace_SameCellTwice_ReturnsOccupied_AndKeepsOriginal()
    {
        grid.TryPlace(weaponDefinition, BuildableCell, out Structure first);

        PlaceResult result = grid.TryPlace(weaponDefinition, BuildableCell, out Structure second);

        Assert.AreEqual(PlaceResult.Occupied, result);
        Assert.IsNull(second);
        Assert.AreSame(first, grid.GetAt(BuildableCell));
    }

    [Test]
    public void EveryPlaceResult_HasATest()
    {
        // Reminder to add a TryPlace test for any new PlaceResult value
        Assert.AreEqual(ExpectedPlaceResultCount, System.Enum.GetValues(typeof(PlaceResult)).Length);
    }

    // Placement events

    [Test]
    public void TryPlace_Success_FiresOnStructurePlaced()
    {
        Structure eventStructure = null;
        int callCount = 0;
        grid.OnStructurePlaced += s =>
        {
            eventStructure = s;
            callCount++;
        };

        grid.TryPlace(weaponDefinition, BuildableCell, out Structure placed);

        Assert.AreEqual(1, callCount);
        Assert.AreSame(placed, eventStructure);
    }

    [Test]
    public void TryPlace_Failure_DoesNotFireOnStructurePlaced()
    {
        grid.TryPlace(weaponDefinition, BuildableCell, out _);
        int callCount = 0;
        grid.OnStructurePlaced += _ => callCount++;

        grid.TryPlace(weaponDefinition, BuildableCell, out _);      // occupied
        grid.TryPlace(weaponDefinition, new GridPos(0, 0), out _);  // spawn zone
        grid.TryPlace(weaponDefinition, new GridPos(-1, 0), out _); // out of bounds

        Assert.AreEqual(0, callCount);
    }

    // ForcePlace

    [Test]
    public void ForcePlace_PlacesStructure_AndFiresEvent()
    {
        int callCount = 0;
        grid.OnStructurePlaced += _ => callCount++;

        Structure core = grid.ForcePlace(coreDefinition, CorePosition);

        Assert.AreSame(core, grid.GetAt(CorePosition));
        Assert.AreEqual(1, callCount);
    }

    [Test]
    public void ForcePlace_BypassesSpawnZoneRestriction()
    {
        var spawnZoneCell = new GridPos(0, 0);

        Structure placed = grid.ForcePlace(coreDefinition, spawnZoneCell);

        Assert.AreSame(placed, grid.GetAt(spawnZoneCell));
    }

    // Remove

    [Test]
    public void Remove_RemovesStructure_AndFreesCell()
    {
        grid.TryPlace(weaponDefinition, BuildableCell, out Structure placed);

        grid.Remove(placed);

        Assert.IsNull(grid.GetAt(BuildableCell));
        Assert.AreEqual(0, grid.AllStructures.Count());
    }

    [Test]
    public void Remove_FiresOnStructureRemoved()
    {
        grid.TryPlace(weaponDefinition, BuildableCell, out Structure placed);
        Structure eventStructure = null;
        int callCount = 0;
        grid.OnStructureRemoved += s =>
        {
            eventStructure = s;
            callCount++;
        };

        grid.Remove(placed);

        Assert.AreEqual(1, callCount);
        Assert.AreSame(placed, eventStructure);
    }

    [Test]
    public void Remove_Null_DoesNothing()
    {
        int callCount = 0;
        grid.OnStructureRemoved += _ => callCount++;

        Assert.DoesNotThrow(() => grid.Remove(null));
        Assert.AreEqual(0, callCount);
    }

    [Test]
    public void Remove_SameStructureTwice_FiresEventOnce()
    {
        grid.TryPlace(weaponDefinition, BuildableCell, out Structure placed);
        int callCount = 0;
        grid.OnStructureRemoved += _ => callCount++;

        grid.Remove(placed);
        grid.Remove(placed);

        Assert.AreEqual(1, callCount);
    }

    [Test]
    public void Remove_ThenPlaceAgain_Succeeds()
    {
        grid.TryPlace(weaponDefinition, BuildableCell, out Structure first);
        grid.Remove(first);

        PlaceResult result = grid.TryPlace(weaponDefinition, BuildableCell, out Structure second);

        Assert.AreEqual(PlaceResult.Success, result);
        Assert.AreNotSame(first, second);
    }

    [Test]
    public void Remove_StaleStructure_DoesNotRemoveNewOccupantOfTheCell()
    {
        grid.TryPlace(weaponDefinition, BuildableCell, out Structure old);
        grid.Remove(old);
        grid.TryPlace(weaponDefinition, BuildableCell, out Structure current);

        grid.Remove(old); // stale reference to a structure that is no longer on the grid

        Assert.AreSame(current, grid.GetAt(BuildableCell));
    }

    // Neighbours

    private HashSet<GridPos> NeighboursOf(int x, int y) =>
        new HashSet<GridPos>(grid.GetNeighbours4(new GridPos(x, y)));

    [Test]
    public void GetNeighbours4_InTheMiddle_ReturnsFourCells()
    {
        HashSet<GridPos> neighbours = NeighboursOf(5, 3);

        Assert.AreEqual(4, neighbours.Count);
        Assert.IsTrue(neighbours.Contains(new GridPos(6, 3)));
        Assert.IsTrue(neighbours.Contains(new GridPos(4, 3)));
        Assert.IsTrue(neighbours.Contains(new GridPos(5, 4)));
        Assert.IsTrue(neighbours.Contains(new GridPos(5, 2)));
    }

    [TestCase(0, 0, 2)]
    [TestCase(GridWidth - 1, 0, 2)]
    [TestCase(0, GridHeight - 1, 2)]
    [TestCase(GridWidth - 1, GridHeight - 1, 2)]
    [TestCase(5, 0, 3)]
    [TestCase(5, GridHeight - 1, 3)]
    [TestCase(0, 3, 3)]
    [TestCase(GridWidth - 1, 3, 3)]
    public void GetNeighbours4_AtEdgesAndCorners_ExcludesOutOfBoundsCells(int x, int y, int expectedCount)
    {
        HashSet<GridPos> neighbours = NeighboursOf(x, y);

        Assert.AreEqual(expectedCount, neighbours.Count);
        Assert.IsTrue(neighbours.All(grid.IsInside));
    }

    [Test]
    public void GetNeighbours4_DoesNotIncludeTheCellItself()
    {
        Assert.IsFalse(NeighboursOf(5, 3).Contains(new GridPos(5, 3)));
    }

    [Test]
    public void GetNeighbours4_IncludesSpawnZoneCells()
    {
        // Neighbours are about adjacency, not buildability
        HashSet<GridPos> neighbours = NeighboursOf(FirstBuildableColumn, 3);

        Assert.IsTrue(neighbours.Contains(new GridPos(FirstBuildableColumn - 1, 3)));
    }
}
