using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3LandingAndIdleSetupBothLeaveTheFiringTimerAlone(bool special)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        if (special)
            PrepareTornadoFang();
        else
            PrepareNativeChargeHost();
        using var sheet = X2LadderSheet();
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX3;
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, Keys.NONE);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));
        player.Fall();
        player.Velocity = (0, player.Physics.MaximumFallSpeed);
        player.Tick(Keys.SHOT, animate: true);
        Assert.True(player.Landing && player.Shooting);
        if (special)
            Assert.Single(FangShots());
        Assert.True(player.X3LandingPresentation is { Image: 37, Ticks: 2 });
        CheckX2StandingCell(player, sheet, "ShootLanding", 0);
        var origin = player.Origin;
        var velocity = player.Velocity;
        player.Tick(Keys.NONE, animate: true);
        Assert.True(player.X3LandingPresentation is { Image: 37, Ticks: 1 });
        CheckX2StandingCell(player, sheet, "ShootLanding", 0);
        player.Tick(Keys.NONE, animate: true);
        Assert.True(player.X3LandingPresentation is { Image: 38, Ticks: 3 });
        Assert.True(player.Landing && player.Shooting);
        player.Tick(Keys.NONE, animate: true);
        Assert.True(player.Standing);
        Assert.True(player.X3LandingPresentation is { Image: 38, Ticks: 3 });
        Assert.Null(player.X3StandingShotPresentation);
        CheckX2StandingCell(player, sheet, "ShootLanding", 2);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(velocity, player.Velocity);

        // Three active landing updates consume +$50 from 16 to 13.
        // Request and setup both retain 13. Then 13 active updates
        // consume it through zero before the following underflow.
        for (int i = 0; i <= 13; i++)
        {
            player.Tick(Keys.NONE, animate: true);
            Assert.True(player.Shooting);
            Assert.Null(player.X3LandingPresentation);
            var expected = i < 5 ? new Player.X1StandPose(49, (byte)(5 - i), "Shooting", 0, 0xCF4B)
                : new Player.X1StandPose(50, (byte)(1 + i % 2), "Shooting", 4, 0xCF4E);
            Assert.Equal(expected, player.X3StandingShotPresentation);
            CheckX2StandingCell(player, sheet, expected.Sequence, expected.Index);
            Assert.Equal(origin, player.Origin);
            Assert.Equal("Shooting", player.CurrentAnimationName);
        }
        player.Tick(Keys.NONE, animate: true);
        Assert.False(player.Shooting);
        Assert.Null(player.X3StandingShotPresentation);
        Assert.Equal("Stand", player.CurrentAnimationName);
        Assert.Equal(0, player.CurrentAnimation.CurrentFrame);
        player.Tick(Keys.NONE, animate: true);
        Assert.Equal(1, player.CurrentAnimation.CurrentFrame);
    }

    [Fact]
    public void X3LandingKeepsItsLastImageOnTheIdleRequest()
    {
        using var sheet = X2LadderSheet();
        engine.PlayerProfile = PlayerProfile.X3;
        var player = BeginLanding(PlayerPhysicsProfile.MegaManX3);
        foreach (int index in new[] { 0, 0, 2, 2 })
        {
            CheckX2StandingCell(player, sheet, "Landing", index);
            player.Tick(Keys.NONE, animate: true);
        }
        Assert.True(player.Standing);
        Assert.Equal(0, player.CurrentAnimation.CurrentFrame);
        CheckX2StandingCell(player, sheet, "Stand", 0);
        player.Tick(Keys.NONE, animate: true);
        Assert.Equal(1, player.CurrentAnimation.CurrentFrame);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3StandingFangReloadsTheFiringRowOnlyOnAcceptedShots(bool animate)
    {
        engine.PlayerProfile = PlayerProfile.X3;
        PrepareTornadoFang();
        using var sheet = X2LadderSheet();
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX3;
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, Keys.NONE);
        Set("player", engine.Entities.GetReferenceTo<Player>(player));

        player.Tick(Keys.SHOT, animate);
        var shot = Assert.Single(FangShots());
        shot.CreateResources();
        shot.NotifySpawn();
        shot.PostSpawn();
        Assert.True(player.X3StandingShotPresentation is { Image: 49, Ticks: 4 });
        for (int i = 1; i < 10; i++)
            player.Tick(Keys.NONE, animate);
        Assert.True(player.X3StandingShotPresentation is { Image: 50, Ticks: 1 });
        CheckX2StandingCell(player, sheet, "Shooting", 4);
        player.Tick(Keys.SHOT, animate);
        Assert.Equal(3, FangShots().Length);
        Assert.True(player.X3StandingShotPresentation is { Image: 49, Ticks: 4 });
        CheckX2StandingCell(player, sheet, "Shooting", 0);
        player.Tick(Keys.NONE, animate);
        player.Tick(Keys.SHOT, animate);
        Assert.Equal(3, FangShots().Length);
        Assert.True(player.X3StandingShotPresentation is { Image: 49, Ticks: 2 });
    }

    [Theory]
    [InlineData(0, 1, 4)]
    [InlineData(2, 0, 1)]
    public void X3PreWalkAdvancesTheOutgoingBlinkButFastResumeHoldsIt(int resume, int image, int ticks)
    {
        using var sheet = X2LadderSheet();
        engine.PlayerProfile = PlayerProfile.X3;
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, Keys.NONE);
        player.CurrentAnimation.CurrentFrame = 79;
        player.WalkingResumeUpdates = resume;
        player.Tick(Keys.RIGHT, animate: true);
        Assert.Equal(image, player.MovementRequestPresentation!.Value.Image);
        Assert.Equal(ticks, player.X3MovementRequestTicks!.Value);
        Assert.Null(player.X2MovementRequestTicks);
        Assert.Null(player.X3PreWalkTicks);
        CheckX2StandingCell(player, sheet, "Stand", image == 1 ? 80 : 0);
        if (resume == 0)
        {
            for (int t = 7; t >= 4; t--)
            {
                player.Tick(Keys.RIGHT, animate: true);
                Assert.Null(player.MovementRequestPresentation);
                Assert.Equal(t, player.X3PreWalkTicks!.Value);
            }
            player.Tick(Keys.RIGHT, animate: true);
            Assert.True(player.MovementRequestPresentation is { Image: 81 });
            Assert.Equal(4, player.X3MovementRequestTicks!.Value);
        }
        Assert.True(player.WalkingOnly);
        player.Tick(Keys.RIGHT, animate: true);
        Assert.Null(player.X3MovementRequestTicks);
        Assert.Null(player.X3PreWalkTicks);
    }

    [Fact]
    public void X3PostDashRequestHoldsTheRecoveryCellBeforeIdleSetup()
    {
        using var sheet = X2LadderSheet();
        engine.PlayerProfile = PlayerProfile.X3;
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, Keys.DASH);
        player.Dash(Direction.RIGHT, 18);
        player.ConfirmFloorContact();
        var origin = player.Origin;
        for (int i = 0; i < 8; i++)
        {
            player.Tick(Keys.NONE, animate: true);
            Assert.True(player.PostDashing);
            int ticks = i == 0 ? 2 : i == 1 ? 1 : 8 - i;
            Assert.Equal(ticks, player.HorizontalDashPresentation!.Value.Ticks!.Value);
        }
        player.Tick(Keys.NONE, animate: true);
        Assert.True(player.Standing);
        Assert.True(player.HorizontalDashPresentation is { Image: 54, Ticks: 1 });
        Assert.Equal(origin, player.Origin);
        player.Tick(Keys.NONE, animate: true);
        Assert.Null(player.HorizontalDashPresentation);
        Assert.Equal(0, player.CurrentAnimation.CurrentFrame);
        player.Tick(Keys.NONE, animate: true);
        Assert.Equal(1, player.CurrentAnimation.CurrentFrame);
    }
}
