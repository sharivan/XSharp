using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, Keys.NONE, 885)]
    [InlineData(true, Keys.NONE, 885)]
    [InlineData(false, Keys.LEFT, 376)]
    [InlineData(true, Keys.RIGHT, 376)]
    [InlineData(false, Keys.RIGHT, 0)]
    public void X2DirectFallKickRetainsIncomingMotionUntilTheImpulse(bool left, Keys steering, int speed)
    {
        // Gator Capsule 951..958. Active fall tests Jump before $08:994D
        // can clear VX and apply steering. The first five visits keep +$5C.
        engine.PlayerProfile = PlayerProfile.X2;
        var player = PrepareAirWall(false, left);
        player.Fall();
        player.ClearFloorContact();
        player.Direction = left ? Direction.LEFT : Direction.RIGHT;
        player.ResolvedWallContact = player.Direction;
        var toward = left ? Keys.LEFT : Keys.RIGHT;
        player.PushKeys(toward);
        player.PushKeys(toward);
        var origin = player.Origin;
        var incoming = ArmorAirDashTests.Velocity(left ? -speed : speed, -128);
        var magnitude = speed == 885 ? player.Physics.DashSpeed : player.Physics.WalkingSpeed;
        player.SetAirSpeed(magnitude);
        player.Velocity = incoming;

        for (int age = 1; age <= 5; age++)
        {
            player.Tick(steering | Keys.JUMP);
            Assert.Equal(PlayerState.WALL_JUMP, player.State);
            Assert.Equal(age, player.WallJumpAge);
            Assert.Equal(origin, player.Origin);
            Assert.Equal(incoming, player.Velocity);
            Assert.Equal(magnitude, player.AirSpeed);
            if (age > 1)
                Assert.Equal(Player.WallKickPose(age, false), player.AirPresentation);
        }

        player.Tick(Keys.JUMP);
        Assert.Equal(6, player.WallJumpAge);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(ArmorAirDashTests.Velocity(left ? 376 : -376, 1363), player.Velocity);
        Assert.Equal(player.Physics.WalkingSpeed, player.AirSpeed);
        player.Tick(Keys.JUMP);
        var step = ArmorAirDashTests.Velocity(left ? 376 : -376, 1299);
        Assert.Equal(origin + step, player.Origin);
        Assert.Equal(step, player.Velocity);
    }

    [Theory]
    [InlineData(Keys.NONE, 0)]
    [InlineData(Keys.LEFT, -885)]
    public void X2DirectFallWithoutAKickStillSteersOnThisVisit(Keys keys, int vx)
    {
        engine.PlayerProfile = PlayerProfile.X2;
        var player = PrepareAirWall(false, false);
        player.Fall();
        player.ClearFloorContact();
        player.SetAirSpeed(player.Physics.DashSpeed);
        player.Velocity = ArmorAirDashTests.Velocity(885, -128);
        var origin = player.Origin;
        player.Tick(keys);
        var step = ArmorAirDashTests.Velocity(vx, -192);
        Assert.True(player.Falling);
        Assert.Equal(step, player.Velocity);
        Assert.Equal(origin + step, player.Origin);
    }
}
