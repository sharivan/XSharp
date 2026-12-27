using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData("x2", 15)]
    [InlineData("x3", 16)]
    public void X2StrikeChainLastFiringPoseCountsItsOwnUpdateOnlyWithX2Physics(string profile, int remaining)
    {
        // Moth (slope jumps) 428..444. The chain releases after the player
        // pass. The X2 fall controller has already decremented +$50 to $0F.
        var player = PrepareX2Launch(BaseEngine.StrikeChainWeaponId);
        player.CapturePhysics(PlayerPhysicsProfile.FromName(profile));
        player.Fall();
        player.ClearFloorContact();
        var hook = FireX2DepartureAttack<X2StrikeChainWeapon>(player, false);
        TickOnlyWeaponInput(player, Keys.NONE);
        Assert.True(player.Shooting);
        hook.Kill();
        Assert.False(engine.HasPlayerFiringPoseSource(player));

        for (int tick = 1; tick <= remaining; tick++)
        {
            TickOnlyWeaponInput(player, Keys.NONE);
            Assert.True(player.Shooting);
        }

        TickOnlyWeaponInput(player, Keys.NONE);
        Assert.False(player.Shooting);
        Assert.DoesNotContain(engine.Entities.OfType<X2StrikeChainWeapon>(), shot => !shot.MarkedToRemove);
    }

    [Fact]
    public void X2StrikeChainPoseWaitsForBothWalkingRequestsAndKeepsTheWalkPhase()
    {
        // Moth (slope jumps) 65..74. The previous shot has six ticks
        // left. Only the idle update between the two requests consumes one.
        var player = PrepareX2Launch(BaseEngine.StrikeChainWeaponId);
        for (int x = 64; x <= 128; x += 16)
            engine.World.ForegroundLayout.AddMap((x, 128), CollisionData.SOLID);
        player.Origin = (100, 111);
        player.Walk(Direction.RIGHT);
        player.ConfirmFloorContact();
        player.PushKeys(Keys.RIGHT);
        player.PushKeys(Keys.RIGHT);
        byte[] slot = new byte[0x80];
        slot[3] = 2;
        slot[0x0F] = 2;
        slot[0x13] = 1;
        slot[0x50] = 6;
        player.RestoreWalkingPresentation(slot);
        Assert.True(player.Shooting);

        player.Tick(Keys.NONE);
        Assert.True(player.Standing);
        player.Tick(Keys.NONE);
        player.Tick(Keys.LEFT);
        Assert.True(player.WalkingOnly);
        for (int tick = 1; tick <= 5; tick++)
        {
            player.Tick(Keys.LEFT);
            Assert.True(player.Shooting);
        }

        Assert.Equal(1, player.WalkingPresentationIndex);
        Assert.Equal((byte)1, player.WalkingPresentationTicks);
        player.Tick(Keys.LEFT);
        Assert.False(player.Shooting);
        Assert.Equal(3, player.WalkingPresentationIndex);
        Assert.Equal((byte)3, player.WalkingPresentationTicks);
    }
}
