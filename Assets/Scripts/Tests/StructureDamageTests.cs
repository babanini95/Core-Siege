using System.Collections.Generic;
using CoreSiege.Simulation.Grid;
using CoreSiege.Simulation.Structures;
using NUnit.Framework;

public class StructureDamageTests
{
    private const int StructureId = 1;
    private const float MaxHp = 50f;
    private const float Tolerance = 0.0001f;

    private static readonly GridPos Cell = new(5, 3);

    private Structure structure;
    private int hpChangedCount;
    private int destroyedCount;
    private List<string> eventOrder;

    [SetUp]
    public void SetUp()
    {
        var definition = new StructureDefinition { Category = StructureCategory.Weapon, MaxHp = MaxHp };
        structure = new Structure(StructureId, definition, Cell);

        hpChangedCount = 0;
        destroyedCount = 0;
        eventOrder = new List<string>();

        structure.OnHpChanged += _ =>
        {
            hpChangedCount++;
            eventOrder.Add("HpChanged");
        };
        structure.OnDestroyed += _ =>
        {
            destroyedCount++;
            eventOrder.Add("Destroyed");
        };
    }

    [Test]
    public void NewStructure_StartsAtFullHp_AndIsNotDestroyed()
    {
        Assert.AreEqual(MaxHp, structure.CurrentHp, Tolerance);
        Assert.IsFalse(structure.IsDestroyed);
    }

    [Test]
    public void Constructor_StoresIdDefinitionAndCell()
    {
        Assert.AreEqual(StructureId, structure.Id);
        Assert.AreEqual(Cell, structure.Cell);
        Assert.IsNotNull(structure.Definition);
    }

    [Test]
    public void Damage_ReducesCurrentHp()
    {
        structure.Damage(20f);

        Assert.AreEqual(MaxHp - 20f, structure.CurrentHp, Tolerance);
        Assert.IsFalse(structure.IsDestroyed);
    }

    [Test]
    public void Damage_Repeated_Accumulates()
    {
        structure.Damage(10f);
        structure.Damage(15f);

        Assert.AreEqual(MaxHp - 25f, structure.CurrentHp, Tolerance);
    }

    [Test]
    public void Damage_NonLethal_FiresHpChangedOnly()
    {
        structure.Damage(20f);

        Assert.AreEqual(1, hpChangedCount);
        Assert.AreEqual(0, destroyedCount);
    }

    [Test]
    public void Damage_ExactlyMaxHp_DestroysStructure()
    {
        structure.Damage(MaxHp);

        Assert.AreEqual(0f, structure.CurrentHp, Tolerance);
        Assert.IsTrue(structure.IsDestroyed);
        Assert.AreEqual(1, destroyedCount);
    }

    [Test]
    public void Damage_Overkill_ClampsHpToZero()
    {
        structure.Damage(MaxHp * 10f);

        Assert.AreEqual(0f, structure.CurrentHp, Tolerance);
        Assert.IsTrue(structure.IsDestroyed);
    }

    [Test]
    public void Damage_Lethal_FiresHpChangedBeforeDestroyed()
    {
        structure.Damage(MaxHp);

        CollectionAssert.AreEqual(new[] { "HpChanged", "Destroyed" }, eventOrder);
    }

    [Test]
    public void Damage_AfterDestroyed_IsIgnored_AndFiresNoEvents()
    {
        structure.Damage(MaxHp);
        hpChangedCount = 0;
        destroyedCount = 0;

        structure.Damage(10f);

        Assert.AreEqual(0f, structure.CurrentHp, Tolerance);
        Assert.AreEqual(0, hpChangedCount);
        Assert.AreEqual(0, destroyedCount);
    }

    [Test]
    public void OnDestroyed_FiresExactlyOnce_AcrossManyHits()
    {
        structure.Damage(MaxHp);
        structure.Damage(MaxHp);
        structure.Damage(MaxHp);

        Assert.AreEqual(1, destroyedCount);
    }

    [Test]
    public void Events_PassTheDamagedStructure()
    {
        Structure hpChangedSender = null;
        Structure destroyedSender = null;
        structure.OnHpChanged += sender => hpChangedSender = sender;
        structure.OnDestroyed += sender => destroyedSender = sender;

        structure.Damage(MaxHp);

        Assert.AreSame(structure, hpChangedSender);
        Assert.AreSame(structure, destroyedSender);
    }

    [Test]
    public void MaxHp_IncludesHpBonusFromModifiers()
    {
        const float hpBonus = 20f;
        structure.Modifiers.HpBonus = hpBonus;

        Assert.AreEqual(MaxHp + hpBonus, structure.MaxHp, Tolerance);
    }

    [Test]
    public void Damage_WithoutSubscribers_DoesNotThrow()
    {
        var lonelyStructure = new Structure(
            StructureId + 1,
            new StructureDefinition { MaxHp = MaxHp },
            Cell);

        Assert.DoesNotThrow(() => lonelyStructure.Damage(MaxHp));
    }
}
