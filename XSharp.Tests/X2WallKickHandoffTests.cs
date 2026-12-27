using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void X2FirstControlledRiseAcceptsBootsUnlessTheKickAlreadyUsedDash(bool command, bool dashKick)
    {
        // $08:BB33 and $08:BBC4 both call $BB65. The incoming action is
        // already $06, but +$5C == $0375 still forbids another dash.
        var player = PrepareRepeatedKick(PlayerProfile.X2, PlayerPhysicsProfile.MegaManX2);
        PrepareX2Boots();
        for (int age = 1; age <= 14; age++)
        {
            var input = Keys.JUMP;
            if (age == 1)
                input |= Keys.LEFT;
            if (dashKick && age == 6)
                input |= Keys.DASH;
            if (command && age == 13)
                input |= Keys.RIGHT;
            player.Tick(input);
        }
        Assert.Equal(14, player.WallJumpAge);
        Assert.Equal(ArmorAirDashTests.Velocity(dashKick ? 885 : 376, 915), player.Velocity);
        var origin = player.Origin;

        player.Tick(Keys.JUMP | (command ? Keys.RIGHT : Keys.DASH));
        Assert.False(player.WallJumping);
        Assert.Equal(!dashKick, player.AirDashing);
        if (!dashKick)
        {
            Assert.Equal(origin.Y, player.Origin.Y);
            Assert.Equal(command ? Direction.RIGHT : Direction.LEFT, player.Direction);
            Assert.Equal(origin.X + (command ? ArmorAirDashControl.Speed : -ArmorAirDashControl.Speed), player.Origin.X);
        }
        else
        {
            Assert.True(player.GoingUp);
            Assert.Equal(ArmorAirDashTests.Velocity(command ? 885 : 0, 851), player.Velocity);
            Assert.Equal(origin + player.Velocity, player.Origin);
        }
    }

    [Fact]
    public void X2ReleaseAfterHeldKickHandoffEntersFallBeforeTheNextKick()
    {
        // Gator Capsule 3619..3643 mirrored against a flat left wall.
        // $08:9B7A selects $06/02. Release on the next visit runs
        // $08:9868..987B and enters active fall without another request.
        var player = PrepareRepeatedKick(PlayerProfile.X2, PlayerPhysicsProfile.MegaManX2);
        player.Slide(Direction.LEFT);
        for (int age = 1; age <= 13; age++)
            player.Tick(Keys.JUMP | (age <= 4 ? Keys.LEFT : Keys.NONE));

        var position = player.Origin;
        player.Tick(Keys.LEFT | Keys.JUMP);
        Assert.Equal(14, player.WallJumpAge);
        Assert.True(player.GoingUp);
        Assert.False(player.AirborneForEnemyReaction);
        Assert.Equal(position, player.Origin);
        Assert.Equal(ArmorAirDashTests.Velocity(376, 915), player.Velocity);
        Assert.True(player.AirPresentation is { Image: 25, Ticks: 4 });

        for (int tick = 1; tick <= 5; tick++)
        {
            player.Tick(Keys.LEFT | (tick == 5 ? Keys.DASH : Keys.NONE));
            Assert.Equal(0, player.WallJumpAge);
            Assert.True(player.Falling);
            Assert.True(player.AirborneForEnemyReaction);
            var speed = ArmorAirDashTests.Velocity(-376, -64 * tick);
            position += speed;
            Assert.Equal(speed, player.Velocity);
            Assert.Equal(position, player.Origin);
            var pose = Assert.IsType<Player.X1AirPose>(player.AirPresentation);
            Assert.Equal(tick < 4 ? 25 : 26, pose.Image);
            Assert.Equal(4 - tick % 4, pose.Ticks);
        }

        // The new kick holds the outgoing fall cell, then samples Dash
        // for the impulse. No steering or displacement during preparation.
        var outgoing = player.AirPresentation;
        for (int age = 1; age <= 6; age++)
        {
            player.Tick(Keys.JUMP | Keys.DASH | (age <= 3 ? Keys.LEFT : Keys.NONE));
            Assert.Equal(age, player.WallJumpAge);
            Assert.Equal(position, player.Origin);
            Assert.True(player.AirborneForEnemyReaction);
            if (age == 1)
                Assert.Equal(outgoing, player.AirPresentation);
            Assert.Equal(age < 6 ? ArmorAirDashTests.Velocity(-376, -320) :
                ArmorAirDashTests.Velocity(885, 1363), player.Velocity);
        }
    }
}
