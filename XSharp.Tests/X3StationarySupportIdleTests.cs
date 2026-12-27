using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X3StationarySupportDoesNotLandTwiceAfterStoppingAndResumingAWalk()
    {
        // Climb 769..780, translated by (960, 768). The player pass runs
        // before the platform. Each visit has actor support and no floor tile.
        var (player, platform) = PrepareStationaryGravitySupport();
        player.Origin = (134.64453125, 99.44921875);
        player.Direction = Direction.LEFT;
        player.Velocity = (-3.45703125, 1.25);
        player.ClearFloorContact();
        player.PushKeys(Keys.LEFT);
        StepGravityPlatform(platform); // initialize
        StepGravityPlatform(platform); // acquire the top face
        var position = player.Origin;
        void CheckVisit(Keys keys, PlayerState state, int dx)
        {
            player.Tick(keys);
            StepGravityPlatform(platform);
            position += new Vector(FixedSingle.FromSubpixels(dx), 0);
            Assert.Equal(Direction.DOWN, GravityPlatformContact(player));
            Assert.Equal(position, player.Origin);
            Assert.Equal(state, player.State);
        }

        for (int visit = 0; visit < 3; visit++)
            CheckVisit(Keys.LEFT, PlayerState.WALK, -376);
        CheckVisit(Keys.UP, PlayerState.STAND, 0);
        Assert.Equal(FixedSingle.FromSubpixels(-376), player.Velocity.X);
        CheckVisit(Keys.NONE, PlayerState.STAND, 0);
        CheckVisit(Keys.RIGHT, PlayerState.WALK, 0);
        for (int visit = 0; visit < 4; visit++)
            CheckVisit(Keys.RIGHT, PlayerState.WALK, 376);
        Assert.Equal(new Vector(136.11328125, 99.44921875), player.Origin);
        player.Tick(Keys.RIGHT | Keys.JUMP);
        StepGravityPlatform(platform);
        Assert.Equal(Direction.NONE, GravityPlatformContact(player));
        Assert.Equal(new Vector(137.58203125, 94.375), player.Origin);
    }
}
