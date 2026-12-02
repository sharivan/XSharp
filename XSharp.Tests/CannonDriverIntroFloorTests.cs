using XSharp.Enemies.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed class CannonDriverIntroFloorTests
{
    [Theory]
    [InlineData(false, -12)]
    [InlineData(true, 12)]
    public void FloorQueriesCenterThenLeftThenRightAndStopsAfterTheFirstHit(bool right, int center)
    {
        var queries = new List<Vector>();
        var y = CannonDriverIntroFloor.Resolve((100, 200), (102.5, 203.75), -512, right, false, p =>
        {
            queries.Add(p);
            return queries.Count == 2 ? (byte) 0xBB : (byte) 0;
        });
        Assert.Equal(new Vector[] { (102 + center, 207), (86 + center, 207) }, queries);
        Assert.Equal((FixedSingle) 191.75, y);
    }

    [Theory]
    [InlineData(false, 4, 207.25)]
    [InlineData(true, 0, 191.25)]
    public void FourPixelToleranceIsDisabledByAirborneFieldAndFractionsArePreserved(bool airborne, int tolerance, double expected)
    {
        Vector query = default;
        var y = CannonDriverIntroFloor.Resolve((100, 202), (100, 204.25), -512, false, airborne, p => { query = p; return 0x3B; });
        Assert.Equal(new Vector(88, 204 + tolerance), query);
        Assert.Equal((FixedSingle) expected, y);
    }

    [Theory]
    [InlineData(200, 199.75, -64, false)]
    [InlineData(200, 200.75, 64, false)]
    [InlineData(200, 200.75, 0, true)]
    [InlineData(200, 201.75, 64, true)]
    public void IntegerDisplacementPrecedesTheVelocitySign(double before, double moved, short upward, bool floor)
    {
        int queries = 0;
        CannonDriverIntroFloor.Resolve((100, before), (100, moved), upward, false, false, _ => { queries++; return 0; });
        Assert.Equal(floor ? 3 : 0, queries);
    }

    [Fact]
    public void UnsupportedShapesCannotSilentlyBeTreatedAsFlatGround()
    {
        Assert.Throws<NotSupportedException>(() => CannonDriverIntroFloor.Resolve((100, 200), (100, 204), -512, false, false, _ => 1));
    }
}
