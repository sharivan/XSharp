using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2WalkResumeShotUsesTheIdleMuzzleAndTheFullFirstFiringCell(bool charged)
    {
        PrepareNativeChargeResources();
        using var sheet = X2LadderSheet();
        engine.PlayerBuster = BusterProfile.X2;
        List<byte?> poses = [];
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities(p => poses.Add(p.CaptureX2GunPose()));
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2, Keys.NONE);
        player.Direction = Direction.LEFT;
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        // Hold through a walk, then release direction for one update. This
        // establishes the resume window through the normal movement controller.
        int visits = charged ? 87 : 9;
        for (int i = 0; i < visits; i++)
        {
            bool walking = i >= visits - 9 && i < visits - 1;
            player.Tick((charged ? Keys.SHOT : Keys.NONE) | (walking ? Keys.LEFT : Keys.NONE), true);
        }
        Assert.True(player.Standing);
        Assert.Equal(10, player.WalkingResumeUpdates);
        if (charged)
        {
            Assert.Equal(PlayerWeaponKind.Lemon, Assert.Single(shots));
            Assert.True(player.BusterChargeAtMaximum);
            Assert.False(player.Shooting);
            shots.Clear();
            poses.Clear();
        }

        var start = player.Origin;
        player.Tick(Keys.RIGHT | (charged ? Keys.NONE : Keys.SHOT), true);
        Assert.True(player.WalkingOnly);
        Assert.Equal(start, player.Origin);
        Assert.Equal(9, player.WalkingResumeUpdates);
        Assert.Equal(charged ? PlayerWeaponKind.Charged : PlayerWeaponKind.Lemon, Assert.Single(shots));
        Assert.Equal((byte)0, Assert.Single(poses));
        var held = new Player.X1AirPose(49, 5, "Shooting", 0);
        Assert.Equal(held, player.X2GroundRequestPresentation);
        Assert.Equal(held.Ticks, player.X2MovementRequestTicks);
        Assert.Null(player.WalkingPresentationTicks);
        CheckX2StandingCell(player, sheet, "Shooting", 0);
        Assert.Equal(held, RestoreX2Clock(player).X2GroundRequestPresentation);

        for (int age = 1; age <= 16; age++)
        {
            player.Tick(Keys.RIGHT, true);
            Assert.True(player.Shooting);
            Assert.Null(player.X2GroundRequestPresentation);
            if (age == 1)
            {
                Assert.Equal((byte)2, player.WalkingPresentationTicks);
                CheckX2StandingCell(player, sheet, "ShootWalking", 0);
            }
        }
        player.Tick(Keys.RIGHT, true);
        Assert.False(player.Shooting);
        Assert.Single(shots);
    }

    [Fact]
    public void X2WalkResumeShotAlreadyInProgressKeepsItsRemainingTime()
    {
        using var sheet = X2LadderSheet();
        engine.PlayerBuster = BusterProfile.X2;
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2, Keys.NONE);
        player.Direction = Direction.RIGHT;
        player.Tick(Keys.SHOT, true);
        Assert.True(player.X2StandingBusterPresentation is { Image: 49, Ticks: 4 });
        player.WalkingResumeUpdates = 4;
        player.Tick(Keys.RIGHT, true);
        Assert.True(player.WalkingOnly);
        Assert.True(player.X2GroundRequestPresentation is { Image: 49, Ticks: 4 });
        CheckX2StandingCell(player, sheet, "Shooting", 0);
        for (int i = 0; i < 15; i++)
            player.Tick(Keys.RIGHT, true);
        Assert.True(player.Shooting);
        player.Tick(Keys.RIGHT, true);
        Assert.False(player.Shooting);
        Assert.Single(shots);
    }
}
