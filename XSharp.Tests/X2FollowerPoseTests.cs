using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed partial class LadderGapPhysicsTests
{
    private X2ArmorFollower AttachX2Follower(Probe player)
    {
        engine.UseOriginalObjectSlots = true;
        var ram = new byte[8192];
        ram[0xAE8] = 1;
        ram[0xAE8 + 16] = 0x5D;
        player.RestoreX2ArmorFollowers(ram, new ArmorLoadout { Arms = new(OriginalGame.X2) });
        return player.X2Followers.Arms;
    }

    [Fact]
    public void X2FollowerPoseRebindsTheBeamBeforeDescending()
    {
        using var sheet = X2LadderSheet();
        var player = BeginSpongeTeleport();
        var arms = AttachX2Follower(player);
        for (int tick = 0; tick < 23; tick++)
        {
            player.Tick(Keys.NONE, true);
            player.AdvanceX2ArmorFollowers(reloadArrival: tick == 1);
            Assert.Equal<byte?>(tick < 22 ? (byte)60 : (byte)61, arms.Pose.Image);
            Assert.Equal<bool?>(tick is > 0 and < 22, arms.Pose.Pending);
        }
    }

    [Theory]
    [InlineData(8)]
    [InlineData(11)]
    [InlineData(16)]
    public void X2FollowerPoseRebindsTheOneTickDashCellsAndTheLoop(int moving)
    {
        PrepareX2Boots();
        var player = CapturePlayer();
        player.ApplyConsolePhysics(engine.PlayerPhysics);
        player.Origin = (128, 160);
        player.ClearFloorContact();
        player.Fall();
        player.Direction = Direction.RIGHT;
        player.SetAirSpeed(player.Physics.WalkingSpeed);
        var arms = AttachX2Follower(player);
        const Keys dash = Keys.RIGHT | Keys.DASH;
        for (int elapsed = 1; elapsed <= moving; elapsed++)
        {
            player.Tick(dash);
            player.AdvanceX2ArmorFollowers();
            Assert.Equal<byte?>(elapsed == 1 ? (byte)54 : elapsed < 4 ? (byte)55 : (byte)56, arms.Pose.Image);
            Assert.Equal<byte?>(elapsed >= 4 && elapsed % 2 == 0 ? (byte)2 : (byte)1,
                player.HorizontalDashPresentation?.Ticks);
            Assert.Equal<bool?>(elapsed == 3 || elapsed >= 6, arms.Pose.Pending);
        }

        var outgoing = player.HorizontalDashPresentation;
        player.Tick(moving == 16 ? dash : Keys.RIGHT);
        player.AdvanceX2ArmorFollowers();
        Assert.True(player.RecoveringAirDash);
        Assert.Equal(outgoing, player.HorizontalDashPresentation);
        Assert.True(arms.Pose.Pending);
        player.Tick(Keys.RIGHT);
        player.AdvanceX2ArmorFollowers();
        Assert.False(player.RecoveringAirDash);
        Assert.Equal<byte?>(54, arms.Pose.Image);
        Assert.Equal<byte?>(2, player.HorizontalDashPresentation?.Ticks);
        Assert.False(arms.Pose.Pending);
    }
}
