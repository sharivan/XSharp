using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, false, false)]
    [InlineData(true,  false, false)]
    [InlineData(false, true,  false)]
    [InlineData(true,  true,  false)]
    [InlineData(false, true,  true)]
    [InlineData(true,  true,  true)]
    public void X3PostDashWalkingJumpDistinguishesNewAndHeldDash(bool left, bool held, bool extension)
    {
        // Catfish Neons 95..98, mirrored on a flat floor to isolate the controller.
        // $20/00 requests $04/00 with the dash VX still visible. $04:83EC
        // loads walking VX before $04:A719 copies its magnitude to +5C.
        var profile = PlayerPhysicsProfile.MegaManX3 with { AllowHeldDashGroundJumps = extension };
        Keys horizontal = left ? Keys.LEFT : Keys.RIGHT;
        Keys prior = horizontal | Keys.UP | (held ? Keys.DASH : Keys.NONE);
        var player = StandingPlayer(profile, prior);
        player.Direction = left ? Direction.LEFT : Direction.RIGHT;
        player.SetFiringPose(PlayerState.POST_DASH, player.Direction, 0);
        player.ConfirmFloorContact();
        player.SetAirSpeed(profile.DashSpeed);
        player.Velocity = (left ? -profile.DashSpeed : profile.DashSpeed, 0);
        var position = player.Origin;
        var priorVelocity = player.Velocity;

        player.Tick(prior);
        Assert.True(player.WalkingOnly);
        Assert.Equal(position, player.Origin);
        Assert.Equal(priorVelocity, player.Velocity);
        Assert.Equal(FixedSingle.FromSubpixels(376), player.AirSpeed);

        var input = horizontal | Keys.DASH | Keys.JUMP;
        player.Tick(input);
        Assert.Equal(!held, player.PressedDash);
        Assert.True(player.PressedJump);
        if (!held)
        {
            // $04:A999 admits only a fresh button. The dash prepares its
            // impulse for one tick before the first displacement.
            Assert.Equal(position, player.Origin);
            Assert.Equal(ArmorAirDashTests.Velocity(0, 1363), player.Velocity);
            player.Tick(input);
        }

        int speed = held && !extension ? 376 : 885;
        Assert.Equal(FixedSingle.FromSubpixels(speed), player.AirSpeed);
        for (int step = 0; step < 2; step++)
        {
            if (step != 0) player.Tick(input);
            var velocity = ArmorAirDashTests.Velocity(left ? -speed : speed, 1299 - step * 64);
            position += velocity;
            Assert.Equal(PlayerState.JUMP, player.State);
            Assert.Equal(position, player.Origin);
            Assert.Equal(velocity, player.Velocity);
            var pose = Assert.IsType<Player.X1AirPose>(player.AirPresentation);
            Assert.Equal(23, (int)pose.Image);
            Assert.Equal(3 - step, (int)pose.Ticks);
        }
    }
}
