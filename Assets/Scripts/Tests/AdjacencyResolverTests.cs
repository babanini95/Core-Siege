using CoreSiege.Simulation.Grid;
using CoreSiege.Simulation.Structures;
using NUnit.Framework;

public class AdjacencyResolverTests
{
    private const int GridWidth = 12;
    private const int GridHeight = 8;
    private const float BuffFraction = 0.25f;
    private const float DefaultMultiplier = 1f;
    private const float Tolerance = 0.0001f;

    private static readonly GridPos Centre = new(5, 3);

    private GridModel grid;
    private AdjacencyResolver resolver;
    private StructureDefinition amplifierDefinition;
    private StructureDefinition weaponDefinition;
    private StructureDefinition coreDefinition;
    private StructureDefinition wallDefinition;

    [SetUp]
    public void SetUp()
    {
        grid = new GridModel(GridWidth, GridHeight);
        resolver = new AdjacencyResolver();

        amplifierDefinition = new StructureDefinition
        {
            Category = StructureCategory.Supporter,
            MaxHp = 50,
            SupportEffects = new ISupportEffect[] { new DamageBuffEffect(BuffFraction) }
        };
        weaponDefinition = new StructureDefinition { Category = StructureCategory.Weapon, MaxHp = 50 };
        coreDefinition = new StructureDefinition { Category = StructureCategory.Core, MaxHp = 200 };
        wallDefinition = new StructureDefinition { Category = StructureCategory.Supporter, MaxHp = 100 };
    }

    private Structure Place(StructureDefinition definition, GridPos pos)
    {
        grid.TryPlace(definition, pos, out Structure placed);
        Assert.IsNotNull(placed, $"Test setup failed to place a structure at {pos}");
        return placed;
    }

    [Test]
    public void Recompute_WithNoStructures_DoesNotThrow()
    {
        Assert.DoesNotThrow(() => resolver.Recompute(grid));
    }

    [Test]
    public void Weapon_WithoutNeighbours_KeepsDefaultMultiplier()
    {
        Structure weapon = Place(weaponDefinition, Centre);

        resolver.Recompute(grid);

        Assert.AreEqual(DefaultMultiplier, weapon.Modifiers.DamageMultiplier, Tolerance);
    }

    [TestCase(1, 0)]
    [TestCase(-1, 0)]
    [TestCase(0, 1)]
    [TestCase(0, -1)]
    public void Amplifier_BuffsWeaponInEachOrthogonalDirection(int offsetX, int offsetY)
    {
        Place(amplifierDefinition, Centre);
        Structure weapon = Place(weaponDefinition, new GridPos(Centre.X + offsetX, Centre.Y + offsetY));

        resolver.Recompute(grid);

        Assert.AreEqual(DefaultMultiplier + BuffFraction, weapon.Modifiers.DamageMultiplier, Tolerance);
    }

    [TestCase(1, 1)]
    [TestCase(-1, 1)]
    [TestCase(1, -1)]
    [TestCase(-1, -1)]
    public void Amplifier_DoesNotBuffDiagonalWeapon(int offsetX, int offsetY)
    {
        Place(amplifierDefinition, Centre);
        Structure weapon = Place(weaponDefinition, new GridPos(Centre.X + offsetX, Centre.Y + offsetY));

        resolver.Recompute(grid);

        Assert.AreEqual(DefaultMultiplier, weapon.Modifiers.DamageMultiplier, Tolerance);
    }

    [Test]
    public void Amplifier_DoesNotBuffWeaponTwoCellsAway()
    {
        Place(amplifierDefinition, Centre);
        Structure weapon = Place(weaponDefinition, new GridPos(Centre.X + 2, Centre.Y));

        resolver.Recompute(grid);

        Assert.AreEqual(DefaultMultiplier, weapon.Modifiers.DamageMultiplier, Tolerance);
    }

    [Test]
    public void TwoAmplifiers_StackAdditively()
    {
        Structure weapon = Place(weaponDefinition, Centre);
        Place(amplifierDefinition, new GridPos(Centre.X - 1, Centre.Y));
        Place(amplifierDefinition, new GridPos(Centre.X + 1, Centre.Y));

        resolver.Recompute(grid);

        Assert.AreEqual(DefaultMultiplier + 2 * BuffFraction, weapon.Modifiers.DamageMultiplier, Tolerance);
    }

    [Test]
    public void OneAmplifier_BuffsAllAdjacentWeapons()
    {
        Place(amplifierDefinition, Centre);
        Structure left = Place(weaponDefinition, new GridPos(Centre.X - 1, Centre.Y));
        Structure right = Place(weaponDefinition, new GridPos(Centre.X + 1, Centre.Y));

        resolver.Recompute(grid);

        Assert.AreEqual(DefaultMultiplier + BuffFraction, left.Modifiers.DamageMultiplier, Tolerance);
        Assert.AreEqual(DefaultMultiplier + BuffFraction, right.Modifiers.DamageMultiplier, Tolerance);
    }

    [Test]
    public void Amplifier_BuffsAdjacentCore()
    {
        Structure core = Place(coreDefinition, Centre);
        Place(amplifierDefinition, new GridPos(Centre.X - 1, Centre.Y));

        resolver.Recompute(grid);

        Assert.AreEqual(DefaultMultiplier + BuffFraction, core.Modifiers.DamageMultiplier, Tolerance);
    }

    [Test]
    public void Amplifier_DoesNotBuffAdjacentSupporter()
    {
        Place(amplifierDefinition, Centre);
        Structure neighbourAmplifier = Place(amplifierDefinition, new GridPos(Centre.X + 1, Centre.Y));

        resolver.Recompute(grid);

        Assert.AreEqual(DefaultMultiplier, neighbourAmplifier.Modifiers.DamageMultiplier, Tolerance);
    }

    [Test]
    public void Wall_NextToWeapon_HasNoEffect()
    {
        Place(wallDefinition, Centre);
        Structure weapon = Place(weaponDefinition, new GridPos(Centre.X + 1, Centre.Y));

        resolver.Recompute(grid);

        Assert.AreEqual(DefaultMultiplier, weapon.Modifiers.DamageMultiplier, Tolerance);
    }

    [Test]
    public void Weapon_DoesNotBuffNeighbours()
    {
        Structure first = Place(weaponDefinition, Centre);
        Structure second = Place(weaponDefinition, new GridPos(Centre.X + 1, Centre.Y));

        resolver.Recompute(grid);

        Assert.AreEqual(DefaultMultiplier, first.Modifiers.DamageMultiplier, Tolerance);
        Assert.AreEqual(DefaultMultiplier, second.Modifiers.DamageMultiplier, Tolerance);
    }

    [Test]
    public void Recompute_CalledTwice_DoesNotDoubleTheBuff()
    {
        Place(amplifierDefinition, Centre);
        Structure weapon = Place(weaponDefinition, new GridPos(Centre.X + 1, Centre.Y));

        resolver.Recompute(grid);
        resolver.Recompute(grid);

        Assert.AreEqual(DefaultMultiplier + BuffFraction, weapon.Modifiers.DamageMultiplier, Tolerance);
    }

    [Test]
    public void Recompute_ResetsStaleModifiers()
    {
        Structure weapon = Place(weaponDefinition, Centre);
        weapon.Modifiers.DamageMultiplier = 3f;
        weapon.Modifiers.HpBonus = 40f;

        resolver.Recompute(grid);

        Assert.AreEqual(DefaultMultiplier, weapon.Modifiers.DamageMultiplier, Tolerance);
        Assert.AreEqual(0f, weapon.Modifiers.HpBonus, Tolerance);
    }

    [Test]
    public void RemovingAmplifier_ThenRecompute_RemovesBuff()
    {
        Structure amplifier = Place(amplifierDefinition, Centre);
        Structure weapon = Place(weaponDefinition, new GridPos(Centre.X + 1, Centre.Y));
        resolver.Recompute(grid);

        grid.Remove(amplifier);
        resolver.Recompute(grid);

        Assert.AreEqual(DefaultMultiplier, weapon.Modifiers.DamageMultiplier, Tolerance);
    }

    [Test]
    public void AmplifierAtGridEdge_DoesNotThrow_AndStillBuffsInBoundsNeighbour()
    {
        var edgeCell = new GridPos(GridWidth - 1, 0);
        Place(amplifierDefinition, edgeCell);
        Structure weapon = Place(weaponDefinition, new GridPos(edgeCell.X - 1, edgeCell.Y));

        Assert.DoesNotThrow(() => resolver.Recompute(grid));
        Assert.AreEqual(DefaultMultiplier + BuffFraction, weapon.Modifiers.DamageMultiplier, Tolerance);
    }

    [Test]
    public void Recompute_FiresOnModifiersChangedOncePerCall()
    {
        int callCount = 0;
        resolver.OnModifiersChanged += () => callCount++;

        resolver.Recompute(grid);
        resolver.Recompute(grid);

        Assert.AreEqual(2, callCount);
    }
}
