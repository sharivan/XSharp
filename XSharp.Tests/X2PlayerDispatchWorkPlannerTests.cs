using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2PlayerDispatchWorkPlannerTests
{
    // Before the two measured control sequences. Positions are unsigned
    // 16.8 words, with the original 8.8 upward-positive Y velocity.
    internal static X2PlayerDispatchState WalkStart => new(
        new(1376054, 110529, 376, 0, 376, -1408, 0),
        new(2, 3, 0, 0, 22, 2), new(3, 3, 6, 0xA500), 6,
        4, 2, 0xA153, 0x62, 4, 0x3B);

    internal static X2PlayerDispatchState AirStart => new(
        new(1377057, 101210, 885, -512, 885, -1408, 64),
        new(2, 20, 2, 11, 8, 6), new(4, 0x82, 27, 0xA530), 27,
        8, 2, 0xA153, 0x62, 0, 0);

    private static byte Dry(ushort x, ushort y) => 0;

    [Fact]
    public void WalkToDashIncludesSpriteChangesDustAndSparkBeforeTheSmallPoolRuns()
    {
        int[] clocks = [26110, 23960, 13138, 18902, 12540, 20318, 12540];
        int[] sizes = [1184, 1184, 0, 1248, 0, 0, 0];
        int?[] dust = [null, 4, null, null, null, 6, null];
        var player = WalkStart;
        ulong occupied = 0x8F;
        for (int i = 0; i < clocks.Length; i++)
        {
            var input = new X2PlayerDispatchInput(0x180, (ushort) (i == 0 ? 0x80 : 0), (byte) (3 + i), occupied);
            var work = X2PlayerDispatchWorkPlanner.MeasureNormal(player, input, Dry);
            player = work.Player;
            occupied = work.SmallSlots;
            Assert.Equal(clocks[i], work.IntrinsicMasterCycles);
            Assert.Equal(dust[i], work.DustSlot);
            Assert.Equal(i == 3 ? (int?) 5 : null, work.SparkSlot);
            Assert.Equal(sizes[i], work.Transfers.Sum(t => (int) t.ByteCount));
            Assert.Equal(0xB045, player.Descriptor20);
            Assert.Equal(0x14, player.Mode);
        }
        Assert.Equal(0xFFUL, occupied);
        Assert.Equal(new X2PlayerAnimationState(1, 0x83, 0xB8, 0xA61D), player.Animation);
        Assert.Equal(56, player.CachedFrame);
        Assert.Equal(1382249, player.Motion.XRaw);
        Assert.Equal(110529, player.Motion.YRaw);
        Assert.Equal(2, player.Timers.DustCount);
    }

    [Fact]
    public void ALoopCanConsumeCpuWithoutPostingASecondCopyOfTheSameFrame()
    {
        var player = AirStart;
        for (int i = 0; i < 6; i++)
        {
            var work = X2PlayerDispatchWorkPlanner.MeasureNormal(player, new(0x100, 0, (byte) (99 + i), 0x8F), Dry);
            player = work.Player;
            Assert.Equal(i == 3 ? 14438 : 13756, work.IntrinsicMasterCycles);
            Assert.Equal(i >= 3 ? 0x9B : 0x1B, player.Animation.FrameFlags);
            Assert.Empty(work.Transfers);
            Assert.Equal(-512 - (i + 1) * 64, player.Motion.VelocityY);
        }
        Assert.Equal(1382367, player.Motion.XRaw);
        Assert.Equal(105626, player.Motion.YRaw);
        Assert.Equal(5, player.Timers.TapTime);
    }

    [Fact]
    public void LeftwardMotionSpeedCapAndAnUnoccupiedSlotChangeOnlyTheirOwnPaths()
    {
        var air = AirStart;
        var right = X2PlayerDispatchWorkPlanner.MeasureNormal(air, new(0x100, 0, 1, 0), Dry);
        var left = X2PlayerDispatchWorkPlanner.MeasureNormal(air, new(0x200, 0, 1, 0), Dry);
        Assert.Equal(-885, left.Player.Motion.VelocityX);
        Assert.Equal(air.Motion.XRaw - 885, left.Player.Motion.XRaw);
        Assert.Equal(0x22, left.Player.Flags11);
        Assert.Equal(right.IntrinsicMasterCycles - 14, left.IntrinsicMasterCycles);
        var capped = air with { Motion = air.Motion with { VelocityY = -1536 } };
        var limit = X2PlayerDispatchWorkPlanner.MeasureNormal(capped, new(0x100, 0, 1, 0), Dry);
        Assert.Equal(-1472, limit.Player.Motion.VelocityY);
        Assert.Equal(right.IntrinsicMasterCycles + 32, limit.IntrinsicMasterCycles);

        var dash = X2PlayerDispatchWorkPlanner.MeasureNormal(WalkStart, new(0x180, 0x80, 3, 0), Dry).Player;
        var first = X2PlayerDispatchWorkPlanner.MeasureNormal(dash, new(0x180, 0, 4, 0), Dry);
        var later = X2PlayerDispatchWorkPlanner.MeasureNormal(dash, new(0x180, 0, 4, 7), Dry);
        var full = X2PlayerDispatchWorkPlanner.MeasureNormal(dash, new(0x180, 0, 4, (1UL << 40) - 1), Dry);
        Assert.Equal(0, first.DustSlot);
        Assert.Equal(3, later.DustSlot);
        Assert.Equal(first.IntrinsicMasterCycles + 3 * 174, later.IntrinsicMasterCycles);
        Assert.Null(full.DustSlot);
        Assert.Equal(0, full.Player.Timers.DustCount);
    }

    [Fact]
    public void UnsupportedBranchesCannotFallBackToAnOrdinaryDashOrJumpBudget()
    {
        Assert.Throws<NotSupportedException>(() =>
            X2PlayerDispatchWorkPlanner.MeasureNormal(WalkStart, new(0x180, 0x80, 3, 0), (x, y) => 0x33));
        Assert.Throws<NotSupportedException>(() =>
            X2PlayerDispatchWorkPlanner.MeasureNormal(AirStart, new(0x100, 0, 3, 0), (x, y) => 0x0E));
        Assert.Throws<NotSupportedException>(() =>
            X2PlayerDispatchWorkPlanner.MeasureNormal(AirStart, new(0x4100, 0, 3, 0), Dry));
        Assert.Throws<NotSupportedException>(() =>
            X2PlayerDispatchWorkPlanner.MeasureNormal(AirStart with { Contacts2B = 4 }, new(0x100, 0, 3, 0), Dry));
    }
}
