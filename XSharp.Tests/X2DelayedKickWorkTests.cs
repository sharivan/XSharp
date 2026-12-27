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
}
