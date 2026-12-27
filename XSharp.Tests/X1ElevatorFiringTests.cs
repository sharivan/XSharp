using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Fact]
    public void X1ElevatorShotOnWalkReleaseKeepsTheOutgoingEntryAndTicks()
    {
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities();
        engine.PlayerBuster = BusterProfile.X1Strict with { UseRegisteredFactories = true, SourceGame = null };
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Walk(Direction.LEFT);
        for (int tick = 0; tick < 5; ++tick)
            player.Tick(Keys.LEFT, true);
        Assert.Equal(3, player.X1WalkingPresentationIndex);
        Assert.Equal((byte)2, player.X1WalkingPresentationTicks);

        // $81:940C switches $AF:A3A4 to $AF:A42A before the idle request.
        player.Tick(Keys.SHOT, true);
        Assert.Single(shots);
        Assert.True(player.Standing);
        Assert.Equal(new Player.X1RequestPose(0x0F, "ShootWalking", 3), player.X1RequestPresentation);
        Assert.Equal((byte)2, player.X1MovementRequestTicks);
        Assert.Equal(16, player.X1BusterPoseTimer);
        player.Tick(Keys.SHOT, true);
        Assert.Null(player.X1RequestPresentation);
        Assert.Equal((byte)0x31, player.X1StandPresentation?.Image);
        Assert.Equal((byte)2, player.X1StandPresentation?.Ticks);
        Assert.Equal(15, player.X1BusterPoseTimer);
    }

    [Fact]
    public void X1ElevatorResumingWalkHoldsBothTheIdleCellAndTheFiringTimer()
    {
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities();
        engine.PlayerBuster = BusterProfile.X1Strict with { UseRegisteredFactories = true, SourceGame = null };
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Walk(Direction.LEFT);
        for (int tick = 0; tick < 7; ++tick)
            player.Tick(Keys.LEFT | Keys.SHOT, true);
        player.Tick(Keys.SHOT, true);
        Assert.Equal(10, player.WalkingResumeUpdates);
        Assert.Equal(9, player.X1BusterPoseTimer);
        for (int tick = 0; tick < 8; ++tick)
            player.Tick(Keys.NONE, true);
        Assert.Equal(2, player.WalkingResumeUpdates);
        Assert.Equal(1, player.X1BusterPoseTimer);

        // The direct $04/00 request at $81:8368 returns before $81:956A.
        player.Tick(Keys.RIGHT, true);
        Assert.True(player.WalkingOnly);
        Assert.Equal(1, player.WalkingResumeUpdates);
        Assert.Equal(1, player.X1BusterPoseTimer);
        Assert.Equal(new Player.X1RequestPose(0x32, "Shooting", 4), player.X1RequestPresentation);
        Assert.Equal((byte)1, player.X1MovementRequestTicks);
        player.Tick(Keys.RIGHT, true);
        Assert.True(player.Shooting);
        Assert.Equal(0, player.X1BusterPoseTimer);
        Assert.Equal(0, player.X1WalkingPresentationIndex);
        Assert.Equal((byte)2, player.X1WalkingPresentationTicks);
        player.Tick(Keys.RIGHT, true);
        Assert.False(player.Shooting);
        Assert.Equal(0, player.X1WalkingPresentationIndex);
        Assert.Equal((byte)1, player.X1WalkingPresentationTicks);
        Assert.Single(shots);
    }

    [Fact]
    public void X1ElevatorFreshDashJumpRetainsTheFullFirstDashCell()
    {
        var player = StandingPlayer(PlayerPhysicsProfile.MegaManXStrict);
        player.Tick(Keys.JUMP | Keys.DASH, true);
        Assert.True(player.NormalJumping);
        Assert.Equal((byte)0x36, player.HorizontalDashPresentation?.Image);
        Assert.Equal((byte)2, player.HorizontalDashPresentation?.Ticks);
        player.Tick(Keys.JUMP | Keys.DASH | Keys.RIGHT, true);
        Assert.Null(player.HorizontalDashPresentation);
        Assert.Equal(player.Physics.DashSpeed, player.ControllerVelocity.X);
    }
}
