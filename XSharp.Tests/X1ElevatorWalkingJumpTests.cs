using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(0, true, 0)]
    [InlineData(4, true, 4)]
    [InlineData(0, false, 10)]
    public void X1ElevatorWalkChecksJumpBeforeReleasingTheDirection(int previous, bool jump, int remaining)
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Walk(Direction.RIGHT);
        player.WalkingResumeUpdates = previous;
        var start = player.Origin;
        player.Tick(jump ? Keys.JUMP : Keys.NONE);
        Assert.Equal(remaining, player.WalkingResumeUpdates);
        if (!jump)
        {
            Assert.True(player.Standing);
            Assert.Equal(start, player.Origin);
            player.Tick(Keys.NONE);
            Assert.Equal(9, player.WalkingResumeUpdates);
            return;
        }

        // Stage 7 walking into a vertical jump. The $06/02 launch
        // moves immediately and leaves +$4F untouched.
        Assert.True(player.Jumping);
        var velocity = new Vector(0, FixedSingle.FromSubpixels(-1299));
        Assert.Equal(velocity, player.ControllerVelocity);
        Assert.Equal(start + velocity, player.Origin);
        player.Tick(Keys.JUMP);
        Assert.Equal(remaining, player.WalkingResumeUpdates);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(-1235)), player.ControllerVelocity);
    }
}
