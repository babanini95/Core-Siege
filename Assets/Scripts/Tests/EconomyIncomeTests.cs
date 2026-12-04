using CoreSiege.Simulation.Core;
using CoreSiege.Simulation.Grid;
using CoreSiege.Simulation.Structures;
using NUnit.Framework;

public class EconomyIncomeTests
{
    private const int GridWidth = 12;
    private const int GridHeight = 8;
    private const int BaseIncome = 40;
    private const int RigIncomePerWave = 15;
    private const float DestroyingDamage = 9999f;

    private Economy economy;
    private GridModel grid;
    private StructureDefinition rigDefinition;
    private StructureDefinition wallDefinition;

    [SetUp]
    public void SetUp()
    {
        economy = new(0);
        grid = new GridModel(GridWidth, GridHeight);
        rigDefinition = new StructureDefinition
        {
            Category = StructureCategory.Supporter,
            MaxHp = 50,
            SupportEffects = new[] { new ScrapIncomeEffect(RigIncomePerWave) }
        };
        wallDefinition = new StructureDefinition
        {
            Category = StructureCategory.Supporter,
            MaxHp = 100
        };
    }

    [Test]
    public void EmptyGrid_ReturnsBaseIncomeOnly()
    {
        IncomeBreakdown income = economy.CalculateIncome(grid, BaseIncome);

        Assert.AreEqual(BaseIncome, income.BaseIncome);
        Assert.AreEqual(0, income.RigIncome);
        Assert.AreEqual(BaseIncome, income.Total);
    }

    [Test]
    public void OneRig_AddsRigIncome()
    {
        grid.TryPlace(rigDefinition, new(5, 3), out _);

        IncomeBreakdown income = economy.CalculateIncome(grid, BaseIncome);

        Assert.AreEqual(RigIncomePerWave, income.RigIncome);
        Assert.AreEqual(BaseIncome + RigIncomePerWave, income.Total);
    }

    [Test]
    public void TwoRigs_StackIncome_EvenWhenNotAdjacent()
    {
        grid.TryPlace(rigDefinition, new(3, 0), out _);
        grid.TryPlace(rigDefinition, new(9, 7), out _);

        IncomeBreakdown income = economy.CalculateIncome(grid, BaseIncome);

        Assert.AreEqual(2 * RigIncomePerWave, income.RigIncome);
        Assert.AreEqual(BaseIncome + 2 * RigIncomePerWave, income.Total);
    }

    [Test]
    public void DestroyedRig_NoLongerCounts()
    {
        grid.TryPlace(rigDefinition, new(5, 3), out Structure destroyedRig);
        grid.TryPlace(rigDefinition, new(5, 4), out _);
        destroyedRig.Damage(DestroyingDamage);

        IncomeBreakdown income = economy.CalculateIncome(grid, BaseIncome);

        Assert.AreEqual(RigIncomePerWave, income.RigIncome);
    }

    [Test]
    public void StructuresWithoutIncomeEffects_AddNothing()
    {
        grid.TryPlace(wallDefinition, new(5, 3), out _);

        IncomeBreakdown income = economy.CalculateIncome(grid, BaseIncome);

        Assert.AreEqual(0, income.RigIncome);
        Assert.AreEqual(BaseIncome, income.Total);
    }

    [Test]
    public void CalculateIncome_DoesNotChangeScrap()
    {
        grid.TryPlace(rigDefinition, new(5, 3), out _);

        economy.CalculateIncome(grid, BaseIncome);

        Assert.AreEqual(0, economy.Scrap);
    }

    [Test]
    public void AddingBreakdownTotal_GrantsExactlyTheReportedIncome()
    {
        grid.TryPlace(rigDefinition, new(5, 3), out _);
        IncomeBreakdown income = economy.CalculateIncome(grid, BaseIncome);

        economy.Add(income.Total);

        Assert.AreEqual(BaseIncome + RigIncomePerWave, economy.Scrap);
    }
}
