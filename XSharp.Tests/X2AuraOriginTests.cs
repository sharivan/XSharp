using XSharp.Engine;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, 0, -8)]
    [InlineData(true, 0, -8)]
    [InlineData(true, -3, 0)]
    [InlineData(true, 2, 1)]
    [InlineData(true, 0, 0)]
    public void X2AuraCopiesTheDashRequestBeforeTerrainPushout(bool earlyPhysics, int x, int y)
    {
        var (player, shot) = LaunchBurnerInAir(false);
        engine.UpdatePlayerPhysicsBeforeActors = earlyPhysics;
        player.Tick(Keys.NONE, true);
        var requested = player.RequestedPhysicsOrigin;
        player.Origin = requested + new Vector(x, y);
        AdvanceSpecialSlot(shot);
        Assert.True(shot.Burning);
        Assert.Equal((earlyPhysics ? requested : player.Origin).RoundToFloor(), shot.Origin.RoundToFloor());
        Assert.Equal(requested + new Vector(x, y), player.Origin);
    }
}
