using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X1ElevatorJammingerAimsAfterIntegerCarryAndBeforeTheSideCorrection()
    {
        // Stage 7, translated by 86 columns and 226 rows of 16-pixel
        // cells. The requested X and the clipped X straddle a sector edge.
        var player = PrepareSpikeContact(PlayerPhysicsProfile.MegaManXStrict, Direction.RIGHT);
        player.StartRecoil();
        player.Direction = Direction.LEFT;
        player.Origin = Point(30958, 29110);
        player.Velocity = Point(138, 0);
        player.Tick(Keys.NONE);
        Assert.Equal(Point(31096, 29174), player.RequestedPhysicsOrigin);
        Assert.Equal(Point(30840, 29174), player.Origin);

        // The earlier $3D slot has now lifted the player by two pixels.
        player.Origin += (0, -2);
        Assert.Equal(Point(31096, 28662), player.X1PursuitTarget);
        var body = new X1JammingerControl();
        body.Initialize(Point(20292, 272));
        body.Advance(player.X1PursuitTarget);
        Assert.Equal(Point(20634, 958), body.Origin);
        Assert.Equal(Point(342, 686), body.Velocity);
        Assert.Equal(Point(30840, 28662), player.Origin);
        Assert.Equal((FixedSingle)16, player.Health);

        // Feeding the already-published position would change both components.
        body.Initialize(Point(20292, 272));
        body.Advance(player.Origin);
        Assert.Equal(Point(186, 744), body.Velocity);

        static Vector Point(int x, int y) => new(FixedSingle.FromSubpixels(x), FixedSingle.FromSubpixels(y));
    }
}
