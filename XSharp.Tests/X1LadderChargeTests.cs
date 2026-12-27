using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe PrepareX1LadderCharge(bool strict = true)
    {
        var player = PrepareNativeChargeHost();
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManXStrict;
        player.CapturePhysics(engine.PlayerPhysics);
        engine.PlayerBuster = (strict ? BusterProfile.X1Strict : BusterProfile.X1) with
        {
            UseRegisteredFactories = true, SourceGame = null
        };
        var layout = engine.World.ForegroundLayout;
        layout.AddMap((64, 288), CollisionData.LADDER);
        layout.AddMap((64, 272), CollisionData.LADDER);
        layout.AddMap((64, 256), CollisionData.TOP_LADDER);
        player.ClearFloorContact();
        player.AscendingJump(15);
        player.Origin = (72, FixedSingle.FromPixelsAndSubPixels(298, 56));
        player.Velocity = (0, FixedSingle.FromSubpixels(-467));
        player.PushKeys(Keys.JUMP | Keys.SHOT);
        player.PushKeys(Keys.JUMP | Keys.SHOT);
        player.RestoreX1BusterCharge(new(135, 4, 3, 1, 0, true));
        player.Tick(Keys.JUMP | Keys.UP | Keys.SHOT, true);
        Assert.True(player.PreLadderClimbing);
        Assert.Equal(134, player.X1BusterChargeState.Countdown);
        return player;
    }

    [Fact]
    public void X1LadderChargeAdvancesOnceThroughMountClimbAndTopExitBeforeFullRelease()
    {
        var requests = ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = PrepareX1LadderCharge();
        // USA Rev 1, two ladder cells and a top. The eight mount visits
        // include the request for the regular ladder controller.
        for (int i = 1; i <= 8; i++)
        {
            player.Tick(Keys.UP | Keys.SHOT, true);
            Assert.Equal(134 - i, player.X1BusterChargeState.Countdown);
        }
        Assert.True(player.OnLadderOnly);
        Assert.Equal(new X1BusterChargeControl.State(126, 4, 3, 2, 2, true), player.X1BusterChargeState);

        // The first regular visit and the top request use the normal tail.
        for (int i = 1; i <= 19; i++)
        {
            player.Tick(Keys.UP | Keys.SHOT, true);
            Assert.Equal(126 - i, player.X1BusterChargeState.Countdown);
        }
        Assert.True(player.TopLadderClimbing);
        Assert.Equal(new X1BusterChargeControl.State(107, 4, 3, 1, 0, true), player.X1BusterChargeState);
        for (int i = 1; i <= 14; i++)
        {
            player.Tick(Keys.UP | Keys.SHOT, true);
            Assert.Equal(107 - i, player.X1BusterChargeState.Countdown);
        }
        Assert.True(player.Standing);
        Assert.Equal(new X1BusterChargeControl.State(93, 4, 3, 1, 2, true), player.X1BusterChargeState);

        for (int i = 0; i < 17; i++)
            player.Tick(Keys.SHOT, true);
        Assert.Equal(new X1BusterChargeControl.State(76, 4, 2, 1, 2, true), player.X1BusterChargeState);
        Assert.Empty(requests);
        player.Tick(Keys.NONE, true);
        Assert.Equal(PlayerWeaponKind.Charged, Assert.Single(requests));
        Assert.Equal(0, player.X1BusterChargeState.Phase);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X1LadderChargeReleaseOnLastTransitionVisitCannotFireThroughTheNextPose(bool top)
    {
        var requests = ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = PrepareX1LadderCharge();
        int visitsBeforeRelease = top ? 8 + 19 + 13 : 7;
        for (int i = 0; i < visitsBeforeRelease; i++)
            player.Tick(Keys.UP | Keys.SHOT, true);
        Assert.True(top ? player.TopLadderClimbing : player.PreLadderClimbing);
        player.Tick(Keys.UP, true);
        Assert.True(top ? player.Standing : player.OnLadderOnly);
        Assert.Equal(0, player.X1BusterChargeState.Phase);
        Assert.False(player.X1BusterChargeState.SoundActive);
        Assert.Empty(requests);
        player.Tick(Keys.NONE, true);
        Assert.Empty(requests);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X1LadderChargeRespectsOwnedChargedShotsAndLeavesRelaxedRulesAlone(bool strict)
    {
        var player = PrepareX1LadderCharge(strict);
        player.shootingCharged = strict;
        var incoming = player.X1BusterChargeState;
        for (int i = 0; i < 8; i++)
            player.Tick(Keys.UP | Keys.SHOT, true);
        Assert.True(player.OnLadderOnly);
        Assert.Equal(incoming, player.X1BusterChargeState);
    }
}
