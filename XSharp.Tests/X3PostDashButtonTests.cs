using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(true, false)]
    [InlineData(false, false)]
    [InlineData(true, true)]
    [InlineData(false, true)]
    public void X3PostDashRejectsAFreshDashUntilTheNextWalkingVisit(bool left, bool steerImmediately)
    {
        // Catfish Heart Tank 395..400. A on the first recovery visit has
        // a fresh edge. Steering later requests walking without moving.
        engine.PlayerProfile = PlayerProfile.X3;
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, Keys.DASH);
        var side = left ? Direction.LEFT : Direction.RIGHT;
        var held = left ? Keys.LEFT : Keys.RIGHT;
        var dash = left ? -player.Physics.DashSpeed : player.Physics.DashSpeed;
        var walk = left ? -player.Physics.WalkingSpeed : player.Physics.WalkingSpeed;
        player.Dash(side, 18);
        player.ConfirmFloorContact();
        player.Velocity = (dash, 0);
        var position = player.Origin;
        player.Tick(Keys.NONE);
        Assert.True(player.PostDashing);
        Assert.Equal(position, player.Origin);

        if (!steerImmediately)
        {
            player.Tick(Keys.DASH);
            Assert.True(player.PressedDash);
            Assert.True(player.PostDashing);
            Assert.Equal(position, player.Origin);
            Assert.Equal(new Vector(dash, 0), player.Velocity);
            player.Tick(Keys.DASH);
            Assert.True(player.PostDashing);
            Assert.Equal(position, player.Origin);
        }
        player.Tick(Keys.DASH | held);
        Assert.Equal(steerImmediately, player.PressedDash);
        Assert.True(player.WalkingOnly);
        Assert.Equal(position, player.Origin);
        Assert.Equal(new Vector(dash, 0), player.Velocity);
        player.Tick(Keys.DASH | held);
        Assert.True(player.WalkingOnly);
        Assert.Equal(position + new Vector(walk, 0), player.Origin);
        Assert.Equal(new Vector(walk, 0), player.Velocity);

        player.Tick(held);
        var before = player.Origin;
        player.Tick(held | Keys.DASH);
        Assert.True(player.Dashing);
        Assert.Equal(before + new Vector(dash, 0), player.Origin);
    }

    [Theory]
    [InlineData("x3", "x3", false)]
    [InlineData("x2", "x2", true)]
    [InlineData("x2", "x3", true)]
    [InlineData("x3", "x2", true)]
    public void X3PostDashButtonRuleIsLimitedToAnX3PlayerAndPhysics(
        string game, string physics, bool startsDash)
    {
        engine.PlayerProfile = PlayerProfile.FromName(game);
        var player = StandingPlayer(PlayerPhysicsProfile.FromName(physics), Keys.NONE);
        player.Direction = Direction.RIGHT;
        player.SetFiringPose(PlayerState.POST_DASH, Direction.RIGHT, 0);
        player.ConfirmFloorContact();
        var origin = player.Origin;
        player.Tick(Keys.DASH);
        Assert.True(player.PressedDash);
        Assert.Equal(startsDash, player.Dashing);
        Assert.Equal(!startsDash, player.PostDashing);
        Assert.Equal(startsDash ? origin + new Vector(player.Physics.DashSpeed, 0) : origin, player.Origin);
    }
}
