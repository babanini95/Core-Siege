using CoreSiege.Simulation.Core;
using NUnit.Framework;

public class EconomySpendTests
{
    private const int StartingScrap = 100;

    private Economy economy;
    private int eventCallCount;
    private int lastReportedScrap;

    [SetUp]
    public void SetUp()
    {
        economy = new(StartingScrap);
        eventCallCount = 0;
        lastReportedScrap = -1;
        economy.OnScrapChanged += scrap =>
        {
            eventCallCount++;
            lastReportedScrap = scrap;
        };
    }

    [Test]
    public void Constructor_SetsStartingScrap()
    {
        Assert.AreEqual(StartingScrap, economy.Scrap);
    }

    [TestCase(0, true)]
    [TestCase(99, true)]
    [TestCase(StartingScrap, true)]
    [TestCase(StartingScrap + 1, false)]
    public void CanAfford_ComparesCostToScrap(int cost, bool expected)
    {
        Assert.AreEqual(expected, economy.CanAfford(cost));
    }

    [Test]
    public void TrySpend_WithEnoughScrap_DeductsAndReturnsTrue()
    {
        bool result = economy.TrySpend(30);

        Assert.IsTrue(result);
        Assert.AreEqual(StartingScrap - 30, economy.Scrap);
    }

    [Test]
    public void TrySpend_ExactBalance_IsAllowedAndLeavesZero()
    {
        bool result = economy.TrySpend(StartingScrap);

        Assert.IsTrue(result);
        Assert.AreEqual(0, economy.Scrap);
    }

    [Test]
    public void TrySpend_MoreThanBalance_ReturnsFalse_AndChangesNothing()
    {
        bool result = economy.TrySpend(StartingScrap + 1);

        Assert.IsFalse(result);
        Assert.AreEqual(StartingScrap, economy.Scrap);
        Assert.AreEqual(0, eventCallCount);
    }

    [Test]
    public void TrySpend_NegativeCost_IsRejected()
    {
        bool result = economy.TrySpend(-5);

        Assert.IsFalse(result);
        Assert.AreEqual(StartingScrap, economy.Scrap);
        Assert.AreEqual(0, eventCallCount);
    }

    [Test]
    public void TrySpend_ZeroCost_SucceedsWithoutChangingScrap()
    {
        bool result = economy.TrySpend(0);

        Assert.IsTrue(result);
        Assert.AreEqual(StartingScrap, economy.Scrap);
    }

    [Test]
    public void TrySpend_Success_FiresEventWithNewScrap()
    {
        economy.TrySpend(30);

        Assert.AreEqual(1, eventCallCount);
        Assert.AreEqual(StartingScrap - 30, lastReportedScrap);
    }

    [Test]
    public void Add_IncreasesScrap_AndFiresEvent()
    {
        economy.Add(25);

        Assert.AreEqual(StartingScrap + 25, economy.Scrap);
        Assert.AreEqual(1, eventCallCount);
        Assert.AreEqual(StartingScrap + 25, lastReportedScrap);
    }

    [Test]
    public void Reset_RestoresGivenScrap_AndFiresEvent()
    {
        economy.TrySpend(60);
        eventCallCount = 0;

        economy.Reset(StartingScrap);

        Assert.AreEqual(StartingScrap, economy.Scrap);
        Assert.AreEqual(1, eventCallCount);
        Assert.AreEqual(StartingScrap, lastReportedScrap);
    }
}
