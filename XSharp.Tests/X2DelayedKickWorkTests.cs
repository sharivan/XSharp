using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2DelayedKickWorkTests
{
    [Fact]
    public void DashOnThePreparationVisitSearchesAgainAndTheKickKeepsItsFacingAgainstTheOppositeWall()
    {
        var player = new X2PlayerDispatchState(new(1419313, 89485, 0, -128, 376, -1408, 64),
            new(2, 10, 2, 1, 27, 2, 0, 0x40, 2), new(2, 0, 0x99, 0xA52A), 25,
            0x10, 0, 0xA153, 0x22, 0, 0x12, SideTile2D: 0x12, Wall: new(5, 2, -512));
        var tile = X2LatePlayerWorkPlannerTests.WireStage();
        int[] clocks = [28544, 11124, 11124, 15796, 11938, 12612, 12612, 12612,
            12530, 12518, 12544, 12544, 16426, 13604];
        ushort held = 0x8000;
        int x = player.Motion.XRaw;
        for (int i = 0; i < clocks.Length; i++)
        {
            var clock = new X2NormalGameplayClock(new(), new(), new(), [0x40, 0x80, 0x20, 8, 4, 1],
                held, 0, (byte) (102 + i), player, 5376, 252, 2688, 126);
            held = (ushort) (i < 8 ? 0x8080 : 0x8280);
            clock.BeginDisplay(held);
            var work = clock.DispatchPlayer(0x8F, tile);
            Assert.Equal(clocks[i], work.IntrinsicMasterCycles);
            if (i == 0)
                Assert.Equal(new X2WallKickFlash(4, 5558, 333, 0x64), work.WallKick);
            if (i is >= 5 and < 12 or 13)
                x -= 885;
            Assert.Equal(x, work.Player.Motion.XRaw);
            clock.ResolvePlayer(8, 0, tile);
            player = clock.Player;
            if (i >= 5)
                x = (5542 << 8) | (x & 255);
            Assert.Equal(x, player.Motion.XRaw);
            Assert.Equal(i is >= 5 and < 12 or 13 ? 2 : 0, player.Contacts2B);
            Assert.Equal(i == 13 ? 0x22 : 0x62, player.Flags11);
            Assert.Equal(i < 12 ? 0x10 : 6, player.Mode);
            Assert.Equal(16 - i, player.Wall.DashWindow56);
        }
        Assert.Equal(80885, player.Motion.YRaw);
        Assert.Equal(851, player.Motion.VelocityY);
    }

    [Fact]
    public void DirectionPressedWhileAnticipatingAKickStartsTheTapWindowWithoutMoving()
    {
        var actor = new X2PlayerDispatchState(new(1386576, 54788, 0, -128, 376, -1408, 64),
            new(2, 3, 0, 0, 19, 3, 1, 64, 1), new(1, 0, 42, 0xA5EE), 42,
            0x10, 2, 0xA153, 0x62, 0, 0x12, SideTile2D: 0x12, Wall: new(7, 2, -512));
        var tile = X2LatePlayerWorkPlannerTests.WireStage();
        var held = X2PlayerDispatchWorkPlanner.MeasureNormal(actor, new(0x8100, 0, 204, 0), tile);
        var fresh = X2PlayerDispatchWorkPlanner.MeasureNormal(actor, new(0x8100, 0x100, 204, 0), tile);
        Assert.Equal(held.IntrinsicMasterCycles + 350 - 234, fresh.IntrinsicMasterCycles);
        Assert.Equal(2, fresh.Player.Timers.Tap);
        Assert.Equal(12, fresh.Player.Timers.TapTime);
        Assert.Equal(0, fresh.Player.Timers.StepTime);
        Assert.Equal(actor.Motion, fresh.Player.Motion);
    }

    [Fact]
    public void TheHeldDirectionLandingOnALadderTopDoesNotDependOnDashBoost()
    {
        var actor = new X2PlayerDispatchState(new(1386864, 44953, 376, -64, 376, -1408, 64),
            new(2, 11, 0, 0, 19, 3, 0, 64, 1), new(3, 0, 153, 0xA52A), 25,
            8, 2, 0xA153, 0x62, 4, 0x13, Wall: new(7, 2, -512));
        var tile = X2LatePlayerWorkPlannerTests.WireStage();
        var walk = X2PlayerDispatchWorkPlanner.MeasureNormal(actor, new(0x100, 0, 217, 0), tile);
        var boost = X2PlayerDispatchWorkPlanner.MeasureNormal(actor with { DashBoost55 = 16 },
            new(0x100, 0, 217, 0), tile);
        Assert.Equal(boost.Player, walk.Player);
        Assert.Equal(boost.IntrinsicMasterCycles, walk.IntrinsicMasterCycles);
        Assert.Equal(4, walk.Player.Mode);
        Assert.Equal(3, walk.Player.Timers.StepTime);
        Assert.Equal(actor.Motion.XRaw + 376, walk.Player.Motion.XRaw);
    }

    [Fact]
    public void DashOnAnActiveSlideProbesTheWallBeforeTheJumpAndStartsATenVisitWindow()
    {
        var actor = new X2PlayerDispatchState(new(1407456, 31638, 256, 0, 376, -1408, 64),
            new(2, 5, 0, 0, 26, 2, 64, 64, 1), new(5, 0, 39, 0xA5F6), 39,
            0x12, 2, 0xA153, 0x62, 1, 0, SideTile2D: 0x3B, Wall: new(7, 2, -512));
        var tile = X2LatePlayerWorkPlannerTests.WireStage();
        var held = X2PlayerDispatchWorkPlanner.MeasureNormal(actor, new(0x180, 0, 244, 0), tile);
        var fresh = X2PlayerDispatchWorkPlanner.MeasureNormal(actor, new(0x180, 0x80, 244, 0), tile);
        Assert.Equal(held.IntrinsicMasterCycles + 786 + 3122, fresh.IntrinsicMasterCycles);
        Assert.Equal(0, fresh.Player.Wall.Probe81);
        Assert.Equal(10, fresh.Player.Wall.DashWindow56);
        Assert.Equal(6, fresh.Player.Wall.SlideDelay77);
        Assert.Equal(held.Player.Motion, fresh.Player.Motion);
    }
}
