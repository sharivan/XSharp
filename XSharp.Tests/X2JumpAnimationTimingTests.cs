using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X2OnlyAPreparedGroundJumpHoldsTheBusterPoseCountdown(bool dash)
    {
        // X2 USA +$50 after firing, holding, then requesting a dash jump is
        // 15, 14, 14. A walking jump runs its first movement immediately.
        engine.PlayerBuster = BusterProfile.X2;
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities();
        var travel = Keys.RIGHT | (dash ? Keys.DASH : Keys.NONE);
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2, travel);
        if (dash)
        {
            player.Dash(Direction.RIGHT);
            player.Velocity = (player.Physics.DashSpeed, 0);
        }
        else
            player.Walk(Direction.RIGHT);

        player.Tick(travel | Keys.SHOT);
        player.Tick(travel | Keys.SHOT);
        var before = player.Origin;
        player.Tick(travel | Keys.JUMP | Keys.SHOT);
        Assert.Equal(dash, player.Origin == before);
        Assert.Single(shots);
        for (int age = 3; age <= 15; age++)
        {
            var jump = age < 14 ? Keys.JUMP : Keys.NONE;
            player.Tick(travel | jump);
            Assert.True(player.Shooting);
        }
        player.Tick(Keys.RIGHT);
        Assert.Equal(dash, player.Shooting);
        if (dash)
            Assert.True(player.AirPresentation is { Image: 34, Ticks: 1 });
        player.Tick(Keys.RIGHT);
        Assert.False(player.Shooting);
        if (dash)
            Assert.True(player.AirPresentation is { Image: 26, Ticks: 4 });
        Assert.Single(shots);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2ReleasingJumpAtWallKickExitRequestsFallBeforeVerticalSpeedClears(bool left)
    {
        var player = PrepareAirWall(false, left);
        player.Fall();
        var toward = left ? Keys.LEFT : Keys.RIGHT;
        player.PushKeys(toward);
        player.PushKeys(toward);
        player.Velocity = (left ? -player.Physics.WalkingSpeed : player.Physics.WalkingSpeed, 1);
        for (int i = 0; i < 4; i++)
            player.Tick(toward);
        Assert.True(player.WallSliding);
        player.Tick(toward | Keys.JUMP);
        for (int age = 2; age <= 13; age++)
            player.Tick(Keys.JUMP);
        Assert.Equal(13, player.WallJumpAge);
        Assert.True(player.AirPresentation is { Image: 43, Ticks: 248 });
        var before = player.Origin;
        var velocity = player.Velocity;
        Assert.Equal(FixedSingle.FromSubpixels(-915), velocity.Y);

        player.Tick(Keys.NONE);
        Assert.True(player.Falling);
        Assert.Equal(before, player.Origin);
        Assert.Equal(velocity, player.Velocity);
        Assert.True(player.AirPresentation is { Image: 43, Ticks: 248 });

        player.Tick(Keys.NONE);
        Assert.True(player.Falling);
        Assert.False(player.WallJumping);
        Assert.Equal(before + new Vector(0, FixedSingle.FromSubpixels(64)), player.Origin);
        Assert.Equal(new Vector(0, FixedSingle.FromSubpixels(64)), player.Velocity);
        Assert.True(player.AirPresentation is { Image: 25, Ticks: 3 });
        player.Tick(Keys.NONE);
        Assert.True(player.AirPresentation is { Image: 25, Ticks: 2 });
    }
}
