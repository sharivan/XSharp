using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2StrikeChainKeepsAllSixteenTicksOnAJumpOrCeilingRequest(bool ceiling)
    {
        // Moth (slope jumps) 396..398 and 409..412. Both stationary
        // requests leave +$50 at $10, unlike ordinary moving updates.
        var player = PrepareX2Launch(BaseEngine.StrikeChainWeaponId);
        const Keys held = Keys.RIGHT | Keys.DASH;
        const Keys jump = held | Keys.JUMP;
        if (ceiling)
        {
            for (int x = 96; x <= 128; x += 16)
                engine.World.ForegroundLayout.AddMap((x, 64), CollisionData.SOLID);
            player.Origin = X2SlopeVector(26680, 25413);
            player.AscendingJump(12);
            player.ClearFloorContact();
            player.SetAirSpeed(player.Physics.DashSpeed);
            player.Velocity = X2SlopeVector(885, -595);
        }
        else
        {
            for (int x = 96; x <= 128; x += 16)
                engine.World.ForegroundLayout.AddMap((x, 128), CollisionData.SOLID);
            player.Origin = X2SlopeVector(28348, 28585);
            player.Dash(Direction.RIGHT);
            player.ConfirmFloorContact();
            player.Velocity = X2SlopeVector(885, 0);
        }

        var chain = FireX2DepartureAttack<X2StrikeChainWeapon>(player, false);
        TickOnlyWeaponInput(player, ceiling ? jump : held);
        Assert.True(player.Shooting);
        if (ceiling)
        {
            player.Tick(jump);
            Assert.Equal(X2SlopeVector(27565, 24882), player.RequestedPhysicsOrigin);
            Assert.Equal(X2SlopeVector(27565, 25138), player.Origin);
        }

        var before = player.Origin;
        player.Tick(jump);
        Assert.Equal(ceiling ? PlayerState.FALL : PlayerState.JUMP, player.State);
        Assert.Equal(before, player.Origin);
        Assert.Equal(ceiling ? X2SlopeVector(885, -531) : X2SlopeVector(0, -1363), player.Velocity);

        // End ownership on the request itself so another refresh cannot
        // conceal a decrement. Only the next sixteen services keep the pose.
        chain.Kill();
        player.Tick(jump);
        Assert.Equal(ceiling ? X2SlopeVector(28450, 25202) : X2SlopeVector(29233, 27286), player.Origin);
        Assert.True(player.Shooting);
        for (int tick = 1; tick < 16; tick++)
        {
            TickOnlyWeaponInput(player, jump);
            Assert.True(player.Shooting);
        }
        TickOnlyWeaponInput(player, jump);
        Assert.False(player.Shooting);
    }
}
