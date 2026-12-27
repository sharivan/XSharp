using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void X3WalkOffKeepsTheLastWalkingCellUntilTheFirstFallUpdate(bool left, bool firing)
    {
        using var sheet = X2LadderSheet();
        engine.PlayerProfile = PlayerProfile.X3;
        engine.PlayerBuster = BusterProfile.X3;
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManX3;
        var held = left ? Keys.LEFT : Keys.RIGHT;
        var player = StandingPlayer(engine.PlayerPhysics, held);
        if (firing)
            SetX3FiringTimer(player, 7);
        player.Walk(left ? Direction.LEFT : Direction.RIGHT);
        for (int i = 0; i < 7; i++)
            player.Tick(held, true);

        // Catfish begin 1065..1067. The seventh neutral walking
        // visit reached $3F:CEEC and the support check holds it.
        var outgoing = firing ? new Player.X1RequestPose(15, "ShootWalking", 3)
            : new Player.X1RequestPose(6, "Walking", 6);
        byte ticks = firing ? (byte)2 : (byte)3;
        Assert.Equal(outgoing.Index, player.WalkingPresentationIndex);
        Assert.Equal(ticks, player.WalkingPresentationTicks);
        player.Origin = (128, 180);
        player.ClearFloorContact();
        var position = player.Origin;
        var velocity = player.Velocity;
        player.Tick(held, true);
        Assert.True(player.Falling);
        Assert.Equal(position, player.Origin);
        Assert.Equal(velocity, player.Velocity);
        Assert.Equal(firing, player.Shooting);
        Assert.Equal(outgoing, player.MovementRequestPresentation);
        Assert.Equal(ticks, player.X3MovementRequestTicks);
        CheckX2StandingCell(player, sheet, outgoing.Sequence, outgoing.Index);

        player.Tick(held, true);
        Assert.Null(player.MovementRequestPresentation);
        Assert.False(player.Shooting);
        Assert.True(player.AirPresentation is { Image: 25, Ticks: 3 });
        Assert.True(player.Origin.Y > position.Y);
    }

    private Probe UnsupportedWalkAtSide(bool left, string profile = "x3", bool firing = false)
    {
        engine.PlayerProfile = PlayerProfile.FromName(profile);
        engine.PlayerBuster = BusterProfile.FromName(profile);
        engine.PlayerPhysics = PlayerPhysicsProfile.FromName(profile);
        var held = left ? Keys.LEFT : Keys.RIGHT;
        var side = left ? Direction.LEFT : Direction.RIGHT;
        var player = StandingPlayer(engine.PlayerPhysics, held);
        if (firing)
            SetX3FiringTimer(player, 3);
        player.Walk(side);
        for (int i = 0; i < 3; i++)
            player.Tick(held, true);
        player.Origin = (128, 180);
        player.ClearFloorContact();
        player.WalkingResumeUpdates = 8;
        player.ResolvedWallContact = side;
        return player;
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void X3WalkOffMatchingSideRequestsIdleBeforeCheckingTheFloor(bool left, bool firing)
    {
        using var sheet = X2LadderSheet();
        var player = UnsupportedWalkAtSide(left, firing: firing);
        var held = left ? Keys.LEFT : Keys.RIGHT;
        var position = player.Origin;
        var velocity = player.Velocity;
        var outgoing = firing ? new Player.X1RequestPose(14, "ShootWalking", 1)
            : new Player.X1RequestPose(4, "Walking", 1);
        byte ticks = firing ? (byte)3 : (byte)1;
        Assert.Equal(outgoing.Index, player.WalkingPresentationIndex);
        Assert.Equal(ticks, player.WalkingPresentationTicks);

        // $04:8422..842C requests idle with +$4F cleared before $842F.
        player.Tick(held, true);
        Assert.True(player.Standing);
        Assert.Equal(0, player.WalkingResumeUpdates);
        Assert.Equal(position, player.Origin);
        Assert.Equal(velocity, player.Velocity);
        Assert.Equal(firing, player.Shooting);
        Assert.Equal(outgoing, player.MovementRequestPresentation);
        Assert.Equal(ticks, player.X3MovementRequestTicks);
        CheckX2StandingCell(player, sheet, outgoing.Sequence, outgoing.Index);

        // $82D0..82F7 initializes idle without testing support. Only
        // $82F8 on the following visit can now request the fall.
        player.Tick(held, true);
        Assert.True(player.Standing);
        Assert.Equal(position, player.Origin);
        Assert.Equal(Vector.NULL_VECTOR, player.Velocity);
        Assert.Equal(firing, player.Shooting);
        Assert.Null(player.MovementRequestPresentation);
        player.Tick(held, true);
        Assert.True(player.Falling);
        Assert.Equal(position, player.Origin);
        player.Tick(held, true);
        Assert.True(player.Origin.Y > position.Y);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X3WalkOffJumpPrecedesBothSideAndFloorChecks(bool left)
    {
        using var sheet = X2LadderSheet();
        var player = UnsupportedWalkAtSide(left);
        var origin = player.Origin;
        // $04:8416..841F accepts Jump before $8422 and runs it immediately.
        player.Tick((left ? Keys.LEFT : Keys.RIGHT) | Keys.JUMP, true);
        Assert.True(player.NormalJumping);
        Assert.True(player.Origin.Y < origin.Y);
        Assert.True(player.Velocity.Y < 0);
        Assert.Null(player.MovementRequestPresentation);
    }

    [Theory]
    [InlineData(false, Keys.NONE)]
    [InlineData(true, Keys.NONE)]
    [InlineData(false, Keys.LEFT)]
    [InlineData(true, Keys.RIGHT)]
    public void X3WalkOffUsesCurrentInputToMatchThePreviousSide(bool left, Keys input)
    {
        using var sheet = X2LadderSheet();
        var player = UnsupportedWalkAtSide(left);
        var origin = player.Origin;
        player.Tick(input, true);
        Assert.True(player.Falling);
        Assert.Equal(8, player.WalkingResumeUpdates);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(new Player.X1RequestPose(4, "Walking", 1), player.MovementRequestPresentation);
    }

    [Theory]
    [InlineData("x1-strict")]
    [InlineData("x2")]
    public void X3WalkOffSidePriorityLeavesOtherProfilesUnchanged(string profile)
    {
        using var sheet = X2LadderSheet();
        var player = UnsupportedWalkAtSide(false, profile);
        var origin = player.Origin;
        player.Tick(Keys.RIGHT, true);
        Assert.True(player.Falling);
        Assert.Equal(origin, player.Origin);
        Assert.Null(player.X3MovementRequestTicks);
    }
}
