using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3GroundDashJumpRetainsTheFiringTimerUntilTheFirstAscent(bool special)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        if (special)
            PrepareTornadoFang();
        else
            PrepareNativeChargeHost();
        using var sheet = X2LadderSheet();
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX3;
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, Keys.DASH);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        SetX3FiringTimer(player, 1);
        player.Dash(Direction.RIGHT, 4);
        player.ConfirmFloorContact();
        var position = player.Origin;
        const Keys held = Keys.DASH | Keys.JUMP;
        player.Tick(held, animate: true);
        Assert.True(player.NormalJumping);
        Assert.Equal(position, player.Origin);
        Assert.True(player.HorizontalDashPresentation is { Image: 59 });
        player.Tick(held, animate: true);
        Assert.True(player.Shooting);
        Assert.True(player.AirPresentation is { Image: 32, Ticks: 3 });
        player.Tick(held, animate: true);
        Assert.False(player.Shooting);
        Assert.True(player.AirPresentation is { Image: 23, Ticks: 2 });
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3DrillReleaseCountsThePlayerUpdateBeforeTheActorRetires(bool animate)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        PrepareTornadoFang();
        using var sheet = X2LadderSheet();
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX3;
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, Keys.SHOT);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        Assert.True(engine.TryFireSelectedWeapon(player, true));
        var shot = Assert.Single(FangShots());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        typeof(X3TornadoFangWeapon).GetField("initializedFrame", flags)!.SetValue(shot, -1L);
        var think = typeof(X3TornadoFangWeapon).GetMethod("OnThink", flags)!;
        for (int held = 0; held < 20; held++)
        {
            player.Tick(Keys.SHOT, animate);
            think.Invoke(shot, null);
            Assert.True(player.Shooting);
        }

        // The Player dispatch precedes the drill. On release the old
        // actor still has its attachment but no longer refreshes +$50.
        player.Tick(Keys.NONE, animate);
        Assert.True(shot.ChargedState.Attached);
        Assert.True(player.Shooting);
        think.Invoke(shot, null);
        Assert.False(shot.ChargedState.Attached);
        for (int i = 1; i < Consts.SHOT_DURATION; i++)
        {
            player.Tick(Keys.NONE, animate);
            Assert.True(player.Shooting);
        }
        player.Tick(Keys.NONE, animate);
        Assert.False(player.Shooting);
        Assert.Equal("Stand", player.CurrentAnimationName);
    }
}
