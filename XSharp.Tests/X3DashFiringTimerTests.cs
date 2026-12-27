using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private static void SetX3FiringTimer(Probe player, int remaining)
    {
        typeof(Player).GetProperty(nameof(Player.Shooting))!.SetValue(player, true);
        typeof(Player).GetField("shotFrameCounter", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(player, Consts.SHOT_DURATION - remaining);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3GroundDashFiringTimerWaitsForTheFirstWalkingJumpUpdate(bool left)
    {
        // Neons 94..100. The wall requests post-dash, then steering
        // requests walking. Charge advances while +$50 remains at three.
        engine.PlayerProfile = PlayerProfile.X3;
        engine.PlayerBuster = BusterProfile.X3;
        var profile = PlayerPhysicsProfile.MegaManX3 with { AllowHeldDashGroundJumps = false };
        var side = left ? Direction.LEFT : Direction.RIGHT;
        var held = (left ? Keys.LEFT : Keys.RIGHT) | Keys.DASH | Keys.SHOT;
        var player = StandingPlayer(profile, held);
        SetX3FiringTimer(player, 3);
        player.Dash(side, 1);
        player.ConfirmFloorContact();
        player.ResolvedWallContact = side;
        player.RestoreNativeBusterCharge(new(12, 2, 0, 0, 12));
        player.Tick(held);
        Assert.True(player.PostDashing);
        Assert.Equal(13, player.NativeBusterChargeState.Counter);
        player.Tick(held);
        Assert.True(player.WalkingOnly);
        Assert.Equal(14, player.NativeBusterChargeState.Counter);
        for (int tick = 1; tick <= 4; tick++)
        {
            player.Tick(held | Keys.JUMP);
            Assert.Equal(14 + tick, player.NativeBusterChargeState.Counter);
            Assert.Equal(tick <= 3, player.Shooting);
            var air = Assert.IsType<Player.X1AirPose>(player.AirPresentation);
            Assert.Equal(tick <= 3 ? 0x20 : 0x18, air.Image);
        }
    }
}
