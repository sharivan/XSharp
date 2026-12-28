using System.Reflection;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private Probe X1TransitionPlayer()
    {
        ObserveWeaponRequestsWithoutAllocatingEntities();
        engine.PlayerBuster = BusterProfile.X1Strict with { UseRegisteredFactories = true, SourceGame = null };
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.WalkingResumeUpdates = 0;
        return player;
    }

    [Theory]
    [InlineData(0, 80)]
    [InlineData(1, 2)]
    [InlineData(2, 2)]
    public void X1LandingRequestPreservesExpiryAtTheFirstIdleVisit(int remaining, int ticks)
    {
        using var sheet = X2LadderSheet();
        var player = X1TransitionPlayer();
        player.Tick(Keys.SHOT, true);
        player.SetFiringPose(PlayerState.LAND, Direction.RIGHT, 0);
        typeof(Player).GetField("landingFramesRemaining", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(player, 1);
        typeof(Player).GetField("shotFrameCounter", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(player, Consts.SHOT_DURATION - remaining);
        player.Tick(Keys.NONE, true);
        Assert.True(player.Standing);
        Assert.Null(player.X1StandPresentation);
        Assert.Equal(remaining, player.X1BusterPoseTimer);
        player.Tick(Keys.NONE, true);
        var stand = player.X1StandPresentation!.Value;
        Assert.Equal(remaining > 0 ? 0x31 : 0, stand.Image);
        Assert.Equal(ticks, stand.Ticks);
        Assert.Equal(remaining > 0 ? remaining - 1 : (int?)null, player.X1BusterPoseTimer);
        player.Tick(Keys.NONE, true);
        stand = player.X1StandPresentation!.Value;
        Assert.Equal(remaining == 2 ? 0x31 : 0, stand.Image);
        Assert.Equal(remaining switch { 0 => 79, 1 => 80, _ => 1 }, stand.Ticks);
        Assert.Equal(remaining == 2 ? 0 : (int?)null, player.X1BusterPoseTimer);
    }

    [Fact]
    public void X1BusterPoseTimerReadsTheFiringCounterOnlyWhileOwned()
    {
        var player = X1TransitionPlayer();
        Assert.Null(player.X1BusterPoseTimer);
        for (int left = Consts.SHOT_DURATION - 1; left >= 0; left--)
        {
            player.Tick(left == Consts.SHOT_DURATION - 1 ? Keys.SHOT : Keys.NONE, true);
            Assert.True(player.Shooting);
            Assert.Equal(left, player.X1BusterPoseTimer);
            Assert.Equal(left, player.X1BusterPoseTimer);
        }
        player.Tick(Keys.NONE, true);
        Assert.False(player.Shooting);
        Assert.Null(player.X1BusterPoseTimer);
    }

    [Fact]
    public void X1FiringPreparationRestartsTheSlowerRowWithoutRestartingMotion()
    {
        var player = X1TransitionPlayer();
        player.Tick(Keys.RIGHT, true);
        var origin = player.Origin;
        for (int age = 1; age <= 3; age++)
        {
            player.Tick(Keys.RIGHT | (age == 1 ? Keys.SHOT : Keys.NONE), true);
            Assert.True(player.PreWalking);
            Assert.Equal(origin.X + age, player.Origin.X);
            var expected = age < 3 ? new Player.X1AirPose(0x31, (byte)(3 - age), "Shooting", 0)
                : new Player.X1AirPose(0x32, 2, "Shooting", 4);
            Assert.Equal(expected, player.X1PreWalkFiringPresentation);
            Assert.Equal(expected, player.X1PreWalkFiringPresentation);
        }
        player.Tick(Keys.NONE, true);
        Assert.True(player.Standing);
        Assert.Equal(new Player.X1RequestPose(0x32, "Shooting", 4), player.X1RequestPresentation);
        Assert.Equal((byte)2, player.X1MovementRequestTicks);
        player.Tick(Keys.NONE, true);
        Assert.Equal(new Player.X1StandPose(0x31, 2, "Shooting", 0, 0xA3E7), player.X1StandPresentation);
    }

    [Fact]
    public void X1FiringPreparationUnderflowRetainsTheFullFirstNeutralTick()
    {
        var player = X1TransitionPlayer();
        player.Tick(Keys.SHOT, true);
        for (int i = 1; i < Consts.SHOT_DURATION - 1; i++)
            player.Tick(Keys.NONE, true);
        player.Tick(Keys.RIGHT, true);
        Assert.True(player.PreWalking && player.Shooting);
        Assert.Equal(new Player.X1RequestPose(0x32, "Shooting", 4), player.X1RequestPresentation);
        Assert.Equal((byte)1, player.X1MovementRequestTicks);
        for (byte ticks = 8; ticks >= 5; ticks--)
        {
            player.Tick(Keys.RIGHT, true);
            Assert.False(player.Shooting);
            Assert.Null(player.X1PreWalkFiringPresentation);
            Assert.Equal(ticks, player.X1PreWalkTicks);
        }
        player.Tick(Keys.RIGHT, true);
        Assert.True(player.WalkingOnly);
        Assert.Equal(new Player.X1RequestPose(0x51, "PreWalking", 0), player.X1RequestPresentation);
        Assert.Equal((byte)5, player.X1MovementRequestTicks);
    }

    [Fact]
    public void X1FiringPreparationKeepsTheFirstCellOnAnImmediateJump()
    {
        var player = X1TransitionPlayer();
        player.Tick(Keys.RIGHT | Keys.SHOT, true);
        Assert.True(player.PreWalking && player.Shooting);
        Assert.Equal((byte)2, player.X1MovementRequestTicks);
        Assert.Equal(15, player.X1BusterPoseTimer);
        player.Tick(Keys.RIGHT | Keys.JUMP, true);
        Assert.True(player.NormalJumping);
        Assert.Equal(15, player.X1BusterPoseTimer);
        Assert.Equal(new Player.X1RequestPose(0x31, "Shooting", 0), player.X1RequestPresentation);
        Assert.Equal((byte)3, player.X1MovementRequestTicks);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void X1RecoilKeepsTheBusterSelectorAndFinalCellThroughTheIdleRequest(bool firing)
    {
        var player = X1TransitionPlayer();
        PutCommandPlayerOnFloor(player);
        player.Direction = Direction.RIGHT;
        player.Tick(firing ? Keys.SHOT : Keys.NONE, true);
        player.Tick(Keys.NONE, true);
        var before = player.X1StandPresentation!.Value;
        // Exercise the same entry capture and the fixture's sound-free
        // recoil transition. The attacker reverses the next applied flip.
        typeof(Player).GetMethod("CaptureX1RecoilEntry", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(player, null);
        player.Direction = Direction.LEFT;
        player.StartRecoil();
        Assert.Equal(Direction.RIGHT, player.X1RecoilFacing);
        Assert.Equal(firing ? 14 : (int?)null, player.X1BusterPoseTimer);
        Assert.Equal(before.Image, player.X1RecoilPresentation!.Value.Image);
        Assert.Equal(before.Ticks, player.X1RecoilPresentation!.Value.Ticks);
        int age = 0;
        foreach (var (image, duration) in new[]
        {
            (0x33, 4), (0x34, 1), (0x34, 1), (0x35, 2), (0x34, 2),
            (0x35, 2), (0x34, 2), (0x35, 2), (0x34, 13), (0x33, 4)
        })
        {
            for (int ticks = duration; ticks > 0 && age < 30; ticks--)
            {
                player.Tick(Keys.NONE, true);
                Assert.Equal(++age, player.TakingDamageFrameCounter);
                Assert.Equal(firing, player.Shooting);
                Assert.Equal(firing ? 0 : (int?)null, player.X1BusterPoseTimer);
                Assert.Equal(Direction.LEFT, player.X1RecoilFacing);
                var cell = player.X1RecoilPresentation!.Value;
                Assert.Equal((byte)image, cell.Image);
                Assert.Equal((byte)ticks, cell.Ticks);
                Assert.Equal(cell, player.X1RecoilPresentation);
            }
        }
        Assert.Equal(30, age);
        player.Tick(Keys.NONE, true);
        Assert.True(player.Standing);
        Assert.Equal(firing, player.Shooting);
        Assert.Null(player.X1RecoilPresentation);
        Assert.Equal(firing ? 0 : (int?)null, player.X1BusterPoseTimer);
        Assert.Equal(new Player.X1RequestPose(0x33, "TakingDamage", 26), player.X1RequestPresentation);
        Assert.Equal((byte)4, player.X1MovementRequestTicks);
        player.Tick(Keys.NONE, true);
        Assert.False(player.Shooting);
        Assert.Equal(new Player.X1StandPose(0, 80, "Stand", 0, 0xA378), player.X1StandPresentation);
    }
}
