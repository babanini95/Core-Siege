using System.Collections.Generic;
using CoreSiege.Simulation.Grid;
using NUnit.Framework;

public class GridPosTests
{
    [Test]
    public void Constructor_StoresCoordinates()
    {
        var pos = new GridPos(3, 7);

        Assert.AreEqual(3, pos.X);
        Assert.AreEqual(7, pos.Y);
    }

    // Distance

    [TestCase(0, 0, 0, 0, 0)]
    [TestCase(0, 0, 3, 0, 3)]
    [TestCase(0, 0, 0, 4, 4)]
    [TestCase(1, 1, 4, 5, 7)]
    [TestCase(5, 5, 2, 1, 7)]
    [TestCase(-2, -3, 2, 3, 10)]
    public void GetDistance_IsManhattan(int x1, int y1, int x2, int y2, int expected)
    {
        Assert.AreEqual(expected, new GridPos(x1, y1).GetDistance(new GridPos(x2, y2)));
    }

    [Test]
    public void GetDistance_IsSymmetric()
    {
        var a = new GridPos(2, 6);
        var b = new GridPos(9, 1);

        Assert.AreEqual(a.GetDistance(b), b.GetDistance(a));
    }

    [Test]
    public void GetDistance_Diagonal_CountsBothAxes()
    {
        Assert.AreEqual(2, new GridPos(0, 0).GetDistance(new GridPos(1, 1)));
    }

    // Equality

    [Test]
    public void Equals_SameCoordinates_IsTrue()
    {
        Assert.IsTrue(new GridPos(4, 2).Equals(new GridPos(4, 2)));
    }

    [TestCase(4, 3)]
    [TestCase(5, 2)]
    [TestCase(2, 4)]
    public void Equals_DifferentCoordinates_IsFalse(int x, int y)
    {
        Assert.IsFalse(new GridPos(4, 2).Equals(new GridPos(x, y)));
    }

    [Test]
    public void Equals_ObjectOverload_ComparesByValue()
    {
        object other = new GridPos(4, 2);

        Assert.IsTrue(new GridPos(4, 2).Equals(other));
    }

    [Test]
    public void Equals_Null_IsFalse()
    {
        Assert.IsFalse(new GridPos(4, 2).Equals(null));
    }

    [Test]
    public void Equals_UnrelatedType_IsFalse()
    {
        Assert.IsFalse(new GridPos(4, 2).Equals("(4, 2)"));
    }

    // Hashing

    [Test]
    public void GetHashCode_EqualPositions_ShareAHash()
    {
        Assert.AreEqual(new GridPos(4, 2).GetHashCode(), new GridPos(4, 2).GetHashCode());
    }

    [Test]
    public void Dictionary_TreatsEqualPositionsAsTheSameKey()
    {
        var values = new Dictionary<GridPos, string> { [new GridPos(4, 2)] = "first" };

        values[new GridPos(4, 2)] = "second";

        Assert.AreEqual(1, values.Count);
        Assert.AreEqual("second", values[new GridPos(4, 2)]);
    }

    [Test]
    public void HashSet_DistinguishesNeighbouringPositions()
    {
        var set = new HashSet<GridPos>
        {
            new(4, 2),
            new(2, 4),
            new(4, 3),
            new(5, 2),
        };

        Assert.AreEqual(4, set.Count);
    }

    // Formatting

    [Test]
    public void ToString_FormatsAsTuple()
    {
        Assert.AreEqual("(4, 2)", new GridPos(4, 2).ToString());
    }

    [Test]
    public void EqualityOperators_CompareByValue()
    {
        Assert.IsTrue(new GridPos(4, 2) == new GridPos(4, 2));
        Assert.IsTrue(new GridPos(4, 2) != new GridPos(4, 3));
    }
}
