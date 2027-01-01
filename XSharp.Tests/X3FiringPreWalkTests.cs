using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(12)]
    [InlineData(13)]
    [InlineData(14)]
    [InlineData(15)]
    public void X3PreWalkExpiryRestartsTheEightTickRowWithoutDelayingMovement(int standing)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        PrepareTornadoFang();
        using var sheet = X2LadderSheet();
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX3;
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, Keys.NONE);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        for (int i = 0; i < standing; i++)
            player.Tick(i == 0 ? Keys.SHOT : Keys.NONE, animate: true);
        player.Tick(Keys.RIGHT, animate: true);
        Assert.True(player.PreWalking && player.Shooting);

        // $04:A61F binds the new row after the last firing tick.
        // The separate movement counter keeps its original deadline.
        int firstNeutral = 16 - standing;
        for (int i = 1; i <= 4; i++)
        {
            player.Tick(Keys.RIGHT, animate: true);
            Assert.True(player.PreWalking);
            Assert.Equal(i < firstNeutral, player.Shooting);
            if (i >= firstNeutral)
                Assert.Equal((byte)(8 - i + firstNeutral), player.X3PreWalkTicks);
        }
        player.Tick(Keys.RIGHT, animate: true);
        Assert.True(player.WalkingOnly);
        Assert.True(player.MovementRequestPresentation is { Image: 81 });
        Assert.Equal((byte)(4 + firstNeutral), player.X3MovementRequestTicks);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3PreWalkFiringUsesTheStandingShotRowThroughTheWalkRequest(bool attached)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        PrepareTornadoFang();
        using var sheet = X2LadderSheet();
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX3;
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, Keys.NONE);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        var held = attached ? Keys.SHOT : Keys.NONE;
        if (attached)
        {
            player.PushKeys(Keys.SHOT);
            Assert.True(engine.TryFireSelectedWeapon(player, true));
            var shot = Assert.Single(FangShots());
            shot.CreateResources();
            shot.NotifySpawn();
            shot.PostSpawn();
        }
        for (int i = 0; i < 6; i++)
            player.Tick(i == 0 ? Keys.SHOT : held, animate: true);
        var right = held | Keys.RIGHT;
        player.Tick(right, animate: true);
        Assert.True(player.PreWalking);
        CheckX2StandingCell(player, sheet, "Shooting", 4);
        for (int i = 1; i <= 4; i++)
        {
            player.Tick(right, animate: true);
            Assert.True(player.PreWalking);
            Assert.Equal("PreWalking", player.CurrentAnimationName);
            var shot = Assert.IsType<Player.X1StandPose>(player.X3StandingShotPresentation);
            Assert.Equal(49, shot.Image);
            Assert.Equal(5 - i, shot.Ticks);
            CheckX2StandingCell(player, sheet, "Shooting", 0);
        }
        player.Tick(right, animate: true);
        Assert.True(player.WalkingOnly);
        Assert.True(player.MovementRequestPresentation is { Image: 49 });
        Assert.Equal((byte)1, player.X3MovementRequestTicks);
        CheckX2StandingCell(player, sheet, "Shooting", 0);
        for (int i = 0; i < 5; i++)
        {
            player.Tick(right, animate: true);
            Assert.True(player.Shooting);
        }
        player.Tick(right, animate: true);
        Assert.Equal(attached, player.Shooting);
    }
}
