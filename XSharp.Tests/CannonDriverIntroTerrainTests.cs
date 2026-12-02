using XSharp.Enemies.X2;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class CannonDriverIntroTerrainTests
{
    [Fact]
    public void AscendingBodyQueriesItsHorizontalEdgeBeforeItsCeiling()
    {
        var queries = new List<Vector>();
        var result = CannonDriverIntroTerrain.Resolve((4096, 644), (4098, 642.25), 448, false, false,
            p => { queries.Add(p); return 0; });
        Assert.Equal(new Vector[] { (4102, 626), (4102, 610), (4102, 642), (4086, 610), (4070, 610), (4102, 610) }, queries);
        Assert.Equal(new Vector(4098, 642.25), result.Origin);
        Assert.Equal(0, result.Contact);
    }

    [Theory]
    [InlineData(false, 102.5, 91.5, 1)]
    [InlineData(false, 98.5, 108.5, 2)]
    [InlineData(true, 102.5, 99.5, 1)]
    [InlineData(true, 98.5, 100.5, 2)]
    public void FlatWallPreservesFractionAndTheVerticalQueriesUseCorrectedX(bool right, double movedX, double expectedX, byte contact)
    {
        var queries = new List<Vector>();
        var result = CannonDriverIntroTerrain.Resolve((100, 200), (movedX, 202.75), -512, right, false,
            p => { queries.Add(p); return queries.Count == 1 ? (byte) 0x3B : (byte) 0; });
        Assert.Equal(new Vector(expectedX, 202.75), result.Origin);
        Assert.Equal(contact, result.Contact);
        Assert.Equal(4, queries.Count);
        Assert.Equal(new Vector(System.Math.Floor(expectedX) + (right ? 12 : -12), 206), queries[1]);
    }

    [Fact]
    public void CeilingHitStopsRemainingCeilingQueriesAndPreservesFraction()
    {
        int count = 0;
        var result = CannonDriverIntroTerrain.Resolve((100, 200), (102.25, 198.5), 448, false, false,
            _ => ++count == 4 ? (byte) 0xBB : (byte) 0);
        Assert.Equal(4, count);
        Assert.Equal(new Vector(102.25, 208.5), result.Origin);
        Assert.Equal(8, result.Contact);
    }

    [Fact]
    public void WallAndFloorContactsAreCombinedInNativeOrder()
    {
        int count = 0;
        var result = CannonDriverIntroTerrain.Resolve((100, 200), (102.5, 202.75), -512, false, false,
            _ => { count++; return 0x3B; });
        Assert.Equal(2, count);
        Assert.Equal(new Vector(91.5, 191.75), result.Origin);
        Assert.Equal(5, result.Contact);
    }

    [Fact]
    public void NoIntegerXDisplacementSkipsHorizontalQueries()
    {
        var queries = new List<Vector>();
        CannonDriverIntroTerrain.Resolve((100.25, 200), (100.75, 202), -512, false, false,
            p => { queries.Add(p); return 0; });
        Assert.Equal(new Vector[] { (88, 206), (72, 206), (104, 206) }, queries);
    }
}
