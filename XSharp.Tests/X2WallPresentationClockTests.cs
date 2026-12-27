using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private static Probe RestoreX2Clock(Probe player)
    {
        using var stream = new MemoryStream();
        using var serializer = new EngineBinarySerializer(stream);
        serializer.WriteSnapshotHeader();
        serializer.WriteObject(player, ignoreItems: true);
        stream.Position = 0;
        Assert.True(serializer.ReadSnapshotHeader());
        var restored = Assert.IsType<Probe>(serializer.ReadObject(ignoreItems: true));
        serializer.Resolve();
        Assert.Equal(stream.Length, stream.Position);
        return restored;
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2KickAndShotUseTheOutgoingSlideMuzzleBeforeTheKickRow(bool left)
    {
        using var sheet = X2LadderSheet();
        engine.PlayerBuster = BusterProfile.X2;
        var shots = new List<(byte? Pose, Direction Facing)>();
        ObserveWeaponRequestsWithoutAllocatingEntities(p => shots.Add((p.CaptureX2GunPose(), p.X2ShotDirection)));
        var player = PrepareAirWall(false, left);
        player.Fall();
        var toward = left ? Keys.LEFT : Keys.RIGHT;
        player.PushKeys(toward);
        player.PushKeys(toward);
        player.Velocity = (left ? -player.Physics.WalkingSpeed : player.Physics.WalkingSpeed, 1);
        for (int i = 0; i < 7; i++)
            player.Tick(toward, true);
        Assert.Equal((byte)1, player.X2WallSlideTicks);
        var origin = player.Origin;
        player.Tick(toward | Keys.JUMP | Keys.SHOT, true);
        // $08:9BD9 tests the gun before $9BEA advances the slide. The
        // sixth tick changes the displayed cell and flips the firing side.
        var shot = Assert.Single(shots);
        Assert.Equal((byte)48, shot.Pose);
        var wall = left ? Direction.LEFT : Direction.RIGHT;
        Assert.Equal(wall.Oposite(), shot.Facing);
        Assert.Equal(shot.Facing, player.Direction);
        Assert.Equal(wall, player.WallAtlasDirection(player.WallSlidePresentation!.Value));
        Assert.Equal(PlayerState.WALL_JUMP, player.State);
        Assert.Equal(origin, player.Origin);
        Assert.True(player.WallSlidePresentation is { Image: 45 });
        Assert.Equal((byte)6, player.X2WallSlideTicks);
        CheckX2StandingCell(player, sheet, "ShootWallSliding", 5);

        player.Tick(Keys.JUMP, true);
        Assert.Equal(PlayerState.WALL_JUMP, player.State);
        Assert.Equal(origin, player.Origin);
        Assert.Equal(wall, player.Direction);
        Assert.Null(player.WallSlidePresentation);
        Assert.True(player.AirPresentation is { Image: 47, Ticks: 3 });
        CheckX2StandingCell(player, sheet, "ShootWallJumping", 0);
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void X2WallClockRetainsAirAndWallRequestsAcrossSaveAndDraw(bool left, bool loseContact)
    {
        using var sheet = X2LadderSheet();
        var wall = left ? Direction.LEFT : Direction.RIGHT;
        var player = PrepareAirWall(false, left);
        player.Fall();
        var toward = left ? Keys.LEFT : Keys.RIGHT;
        player.PushKeys(toward);
        player.PushKeys(toward);
        player.Velocity = (left ? -player.Physics.WalkingSpeed : player.Physics.WalkingSpeed, 1);

        player.Tick(toward, true);
        Assert.True(player.AirPresentation is { Image: 25, Ticks: 3 });
        player.Tick(toward, true);
        Assert.True(player.WallSliding);
        Assert.Null(player.X2WallSlideTicks);
        Assert.Equal((byte)2, player.X2MovementRequestTicks);
        CheckX2StandingCell(player, sheet, "GoingUp", 0);
        var enter = RestoreX2Clock(player);
        Assert.Equal(player.MovementRequestPresentation, enter.MovementRequestPresentation);
        Assert.Equal((byte)2, enter.X2MovementRequestTicks);

        byte[] expected = [5, 4, 3, 2, 1, 6, 5, 4, 3];
        for (int age = 1; age <= expected.Length; age++)
        {
            player.Tick(toward, true);
            Assert.Null(player.X2MovementRequestTicks);
            Assert.Equal(expected[age - 1], player.X2WallSlideTicks);
            // +$4E remains the contact side. +$69 and +$11 turn on visit six.
            Assert.Equal(wall, player.WallSlideDirection);
            Assert.Equal(age < 6 ? wall : wall.Oposite(), player.Direction);
            Assert.Equal(wall, player.WallAtlasDirection(player.WallSlidePresentation!.Value));
        }
        CheckX2StandingCell(player, sheet, "WallSliding", 5);
        Assert.Equal(wall.Oposite(), player.NativeArmShotDirection);
        Assert.Equal(wall.Oposite(), player.X2ShotDirection);
        var active = RestoreX2Clock(player);
        Assert.Equal((byte)3, active.X2WallSlideTicks);
        Assert.Equal(wall.Oposite(), active.Direction);
        Assert.Equal(wall, active.WallSlideDirection);

        // $08:9C32 also requests a fall when steering into a missing wall.
        if (loseContact)
            player.ResolvedWallContact = Direction.NONE;
        var exit = loseContact ? toward : Keys.NONE;
        player.Tick(exit, true);
        Assert.True(player.Falling);
        Assert.Null(player.X2WallSlideTicks);
        Assert.Equal((byte)2, player.X2MovementRequestTicks);
        Assert.Equal(wall.Oposite(), player.Direction);
        Assert.Equal(wall, player.WallAtlasDirection(player.MovementRequestPresentation!.Value));
        CheckX2StandingCell(player, sheet, "WallSliding", 5);
        var leave = RestoreX2Clock(player);
        Assert.Equal(player.MovementRequestPresentation, leave.MovementRequestPresentation);
        Assert.Equal((byte)2, leave.X2MovementRequestTicks);
        Assert.Equal(wall.Oposite(), leave.Direction);
        player.Tick(exit, true);
        Assert.Equal(loseContact ? wall : wall.Oposite(), player.Direction);
        Assert.Null(player.X2MovementRequestTicks);
        Assert.True(player.AirPresentation is { Image: 25, Ticks: 3 });
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void X2WallClockAdvancesBeforeAJumpAndSurvivesTheFiringRowChange(bool x3)
    {
        using var sheet = X2LadderSheet();
        engine.PlayerBuster = BusterProfile.X2;
        var shots = ObserveWeaponRequestsWithoutAllocatingEntities();
        var player = PrepareAirWall(x3, false);
        player.Fall();
        player.PushKeys(Keys.RIGHT);
        player.PushKeys(Keys.RIGHT);
        player.Velocity = (player.Physics.WalkingSpeed, 1);
        for (int i = 0; i < 3; i++)
            player.Tick(Keys.RIGHT, true);
        Assert.True(player.WallSlidePresentation is { Image: 39 });
        Assert.Equal(x3 ? (byte?)null : (byte)5, player.X2WallSlideTicks);
        player.Tick(Keys.RIGHT | Keys.SHOT, true);
        Assert.Single(shots);
        Assert.True(player.WallSlidePresentation is { Image: 44 });
        Assert.Equal(x3 ? (byte?)null : (byte)4, player.X2WallSlideTicks);
        player.Tick(Keys.RIGHT | Keys.JUMP, true);
        Assert.Equal(1, player.WallJumpAge);
        Assert.Equal(x3 ? PlayerState.WALL_SLIDE : PlayerState.WALL_JUMP, player.State);
        Assert.Equal("ShootWallSliding", player.CurrentAnimationName);
        if (!x3)
        {
            var restored = RestoreX2Clock(player);
            Assert.Equal(PlayerState.WALL_JUMP, restored.State);
            Assert.False(restored.WallSliding);
            Assert.Equal(player.WallSlidePresentation, restored.WallSlidePresentation);
            Assert.Equal(player.X2WallSlideTicks, restored.X2WallSlideTicks);
        }
        Assert.Equal(x3 ? (byte?)null : (byte)3, player.X2WallSlideTicks);
        CheckX2StandingCell(player, sheet, "ShootWallSliding", 0);
        player.Tick(Keys.JUMP, true);
        Assert.Equal(x3 ? PlayerState.WALL_SLIDE : PlayerState.WALL_JUMP, player.State);
        Assert.Equal(x3 ? "ShootWallSliding" : "ShootWallJumping", player.CurrentAnimationName);
        Assert.Null(player.X2WallSlideTicks);
        Assert.True(player.AirPresentation is { Image: 47, Ticks: 3 });
    }
}
