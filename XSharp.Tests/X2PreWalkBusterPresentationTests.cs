using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void X2PreWalkBusterExpiryRestartsOnlyTheNeutralCell(int expiry)
    {
        using var sheet = X2LadderSheet();
        engine.PlayerBuster = BusterProfile.X2;
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2, Keys.NONE);
        player.Direction = Direction.RIGHT;
        for (int i = 0; i < Consts.SHOT_DURATION - expiry; i++)
            player.Tick(i == 0 ? Keys.SHOT : Keys.NONE, true);

        var origin = player.Origin;
        player.Tick(Keys.RIGHT, true);
        Assert.True(player.PreWalking && player.Shooting);
        Assert.Equal(origin, player.Origin);
        Assert.True(player.MovementRequestPresentation is { Image: 50 });
        Assert.Null(player.X2PreWalkTicks);
        for (int step = 1; step <= 4; step++)
        {
            player.Tick(Keys.RIGHT, true);
            Assert.True(player.PreWalking);
            Assert.Equal(step, player.CurrentAnimation.CurrentFrame);
            Assert.Equal(origin.X + step, player.Origin.X);
            Assert.Null(player.X2GroundRequestPresentation);
            Assert.Equal(step < expiry, player.Shooting);
            if (step < expiry)
            {
                var shot = new Player.X1StandPose(49, (byte)(5 - step), "Shooting", 0, 0xA540);
                Assert.Equal(shot, player.X2StandingBusterPresentation);
                Assert.Null(player.X2PreWalkTicks);
                CheckX2StandingCell(player, sheet, "Shooting", 0);
            }
            else
            {
                Assert.Null(player.X2StandingBusterPresentation);
                Assert.Equal((byte)(8 - (step - expiry)), player.X2PreWalkTicks);
                CheckX2StandingCell(player, sheet, "PreWalking", step);
                if (step == expiry)
                    Assert.Equal((byte)8, RestoreX2Clock(player).X2PreWalkTicks);
            }
        }

        var end = player.Origin;
        player.Tick(Keys.RIGHT, true);
        Assert.True(player.WalkingOnly);
        Assert.Equal(end, player.Origin);
        var held = new Player.X1AirPose(81, (byte)(4 + expiry), "PreWalking", 4);
        Assert.Equal(held, player.X2GroundRequestPresentation);
        Assert.Equal(held.Ticks, player.X2MovementRequestTicks);
        player.Tick(Keys.RIGHT, true);
        Assert.Null(player.X2GroundRequestPresentation);
        Assert.Equal((byte)1, player.WalkingPresentationTicks);
        Assert.Single(shots);
    }

    [Theory]
    [InlineData(1, false)]
    [InlineData(2, true)]
    [InlineData(4, false)]
    public void X2PreWalkBusterRestartSurvivesAnEarlyExitButNotTheNextStartup(int moved, bool jump)
    {
        using var sheet = X2LadderSheet();
        engine.PlayerBuster = BusterProfile.X2;
        ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2, Keys.NONE);
        player.Direction = Direction.LEFT;
        for (int i = 0; i < Consts.SHOT_DURATION - 1; i++)
            player.Tick(Keys.SHOT, true);
        player.Tick(Keys.SHOT | Keys.LEFT, true);
        for (int i = 0; i < moved; i++)
            player.Tick(Keys.LEFT, true);
        var end = player.Origin;
        player.Tick(jump ? Keys.JUMP | Keys.LEFT : Keys.NONE, true);
        Assert.Equal(end, player.Origin);
        Assert.Equal(jump, player.NormalJumping);
        Assert.Equal(!jump, player.Standing);
        var held = new Player.X1AirPose(81, (byte)(9 - moved), "PreWalking", moved);
        Assert.Equal(held, player.X2GroundRequestPresentation);
        if (jump)
            return;

        // Let the short walk resume and double-tap windows lapse.
        for (int i = 0; i < 16; i++)
            player.Tick(Keys.NONE, true);
        player.Tick(Keys.LEFT, true);
        player.Tick(Keys.LEFT, true);
        Assert.True(player.PreWalking);
        Assert.Equal((byte)7, player.X2PreWalkTicks);
    }

    [Theory]
    [InlineData(0, 0, 80)]
    [InlineData(1, 50, 1)]
    [InlineData(2, 50, 2)]
    [InlineData(12, 50, 2)]
    [InlineData(15, 49, 3)]
    public void X2PreWalkRequestConsumesOneIdleShotTick(int timer, byte image, byte ticks)
    {
        using var sheet = X2LadderSheet();
        engine.PlayerBuster = BusterProfile.X2;
        ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2, Keys.NONE);
        player.Direction = Direction.RIGHT;
        for (int i = 0; i < Consts.SHOT_DURATION - timer; i++)
            player.Tick(i == 0 ? Keys.SHOT : Keys.NONE, true);
        player.Tick(Keys.RIGHT, true);
        Assert.True(player.PreWalking);
        Assert.Equal(timer > 0, player.Shooting);
        Assert.Equal(image, player.MovementRequestPresentation!.Value.Image);
        Assert.Equal(ticks, player.X2MovementRequestTicks);
        CheckX2StandingCell(player, sheet, image == 0 ? "Stand" : "Shooting", image == 50 ? 4 : 0);
        player.Tick(Keys.RIGHT, true);
        if (timer == 0)
            Assert.Equal((byte)7, player.X2PreWalkTicks);
        else if (timer == 1)
            Assert.Equal((byte)8, player.X2PreWalkTicks);
        else
            Assert.True(player.X2StandingBusterPresentation is { Image: 49, Ticks: 4 });
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(4)]
    [InlineData(5)]
    public void X2PreWalkNewShotBindsTheFiringCellWithoutRestartingTheStride(int firedAt)
    {
        using var sheet = X2LadderSheet();
        engine.PlayerBuster = BusterProfile.X2;
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2, Keys.NONE);
        player.Direction = Direction.RIGHT;
        var origin = player.Origin;
        for (int step = 0; step <= 5; step++)
        {
            player.Tick(Keys.RIGHT | (step == firedAt ? Keys.SHOT : Keys.NONE), true);
            Assert.Equal(origin.X + System.Math.Min(step, 4), player.Origin.X);
            Assert.Equal(step >= firedAt, player.Shooting);
            if (step < firedAt)
                continue;
            if (step == 0)
            {
                Assert.True(player.MovementRequestPresentation is { Image: 49 });
                Assert.Equal((byte)4, player.X2MovementRequestTicks);
            }
            else if (step < 5)
            {
                int age = step - System.Math.Max(1, firedAt) + 1;
                var pose = new Player.X1StandPose(49, (byte)(5 - age), "Shooting", 0, 0xA540);
                Assert.Equal(pose, player.X2StandingBusterPresentation);
            }
            else
            {
                Assert.True(player.WalkingOnly);
                Assert.True(player.MovementRequestPresentation is { Image: 49 });
                Assert.Equal((byte)System.Math.Max(1, firedAt), player.X2MovementRequestTicks);
            }
            CheckX2StandingCell(player, sheet, "Shooting", 0);
        }
        Assert.Single(shots);
    }

    [Fact]
    public void X2PreWalkProjectionDoesNotReplaceTheX1FiringCell()
    {
        var player = X1TransitionPlayer();
        player.Tick(Keys.RIGHT, true);
        player.Tick(Keys.RIGHT | Keys.SHOT, true);
        Assert.True(player.X1PreWalkFiringPresentation is { Image: 49, Ticks: 2 });
        Assert.Null(player.X2StandingBusterPresentation);
        Assert.Null(player.X2PreWalkTicks);
        Assert.Null(player.X2GroundRequestPresentation);
    }

    [Fact]
    public void X2PreWalkProjectionDoesNotReplaceTheX3FiringCell()
    {
        engine.PlayerProfile = PlayerProfile.X3;
        engine.PlayerBuster = BusterProfile.X3;
        using var sheet = X2LadderSheet();
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX3;
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX3, Keys.NONE);
        player.Direction = Direction.RIGHT;
        SetX3FiringTimer(player, 8);
        player.Tick(Keys.RIGHT, true);
        player.Tick(Keys.RIGHT, true);
        Assert.True(player.X3StandingShotPresentation is { Image: 49, Ticks: 4 });
        Assert.Null(player.X2StandingBusterPresentation);
        Assert.Null(player.X2PreWalkTicks);
        Assert.Null(player.X2GroundRequestPresentation);
        CheckX2StandingCell(player, sheet, "Shooting", 0);
    }

    [Fact]
    public void X2PreWalkCompletionKeepsTheZeroShotTimerUntilTheFirstWalkingUpdate()
    {
        using var sheet = X2LadderSheet();
        engine.PlayerBuster = BusterProfile.X2;
        ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManX2, Keys.NONE);
        player.Direction = Direction.RIGHT;
        for (int i = 0; i < Consts.SHOT_DURATION - 5; i++)
            player.Tick(i == 0 ? Keys.SHOT : Keys.NONE, true);
        for (int i = 0; i < 5; i++)
            player.Tick(Keys.RIGHT, true);
        Assert.True(player.PreWalking && player.Shooting);
        var end = player.Origin;
        player.Tick(Keys.RIGHT, true);
        Assert.True(player.WalkingOnly && player.Shooting);
        Assert.Equal(end, player.Origin);
        Assert.Equal(new Player.X1AirPose(49, 1, "Shooting", 0), player.X2GroundRequestPresentation);
        Assert.Equal((byte)1, player.X2MovementRequestTicks);
        CheckX2StandingCell(player, sheet, "Shooting", 0);
        player.Tick(Keys.RIGHT, true);
        Assert.False(player.Shooting);
        Assert.Equal((byte)2, player.WalkingPresentationTicks);
    }
}
