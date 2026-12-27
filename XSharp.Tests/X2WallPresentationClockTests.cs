using XSharp.Engine;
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
    public void X2WallClockRetainsAirAndWallRequestsAcrossSaveAndDraw(bool left)
    {
        using var sheet = X2LadderSheet();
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
        foreach (byte ticks in expected)
        {
            player.Tick(toward, true);
            Assert.Null(player.X2MovementRequestTicks);
            Assert.Equal(ticks, player.X2WallSlideTicks);
        }
        CheckX2StandingCell(player, sheet, "WallSliding", 5);
        Assert.Equal((byte)3, RestoreX2Clock(player).X2WallSlideTicks);

        player.Tick(Keys.NONE, true);
        Assert.True(player.Falling);
        Assert.Null(player.X2WallSlideTicks);
        Assert.Equal((byte)2, player.X2MovementRequestTicks);
        CheckX2StandingCell(player, sheet, "WallSliding", 5);
        var leave = RestoreX2Clock(player);
        Assert.Equal(player.MovementRequestPresentation, leave.MovementRequestPresentation);
        Assert.Equal((byte)2, leave.X2MovementRequestTicks);
        player.Tick(Keys.NONE, true);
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
        Assert.Equal(x3 ? (byte?)null : (byte)3, player.X2WallSlideTicks);
        CheckX2StandingCell(player, sheet, "ShootWallSliding", 0);
        player.Tick(Keys.JUMP, true);
        Assert.Null(player.X2WallSlideTicks);
        Assert.True(player.AirPresentation is { Image: 47, Ticks: 3 });
    }
}
