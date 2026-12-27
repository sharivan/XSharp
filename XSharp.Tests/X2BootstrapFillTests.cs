using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2BootstrapFillTests
{
    [Theory]
    [InlineData(1, 8150, 37176, 2, 34, 259, 404)]
    [InlineData(7, 8422, 102768, 4, 84, 47, 68)]
    [InlineData(8, 8174, 12592, 2, 16, 240, 1040)]
    [InlineData(16, 8174, 10552, 2, 14, 239, 284)]
    [InlineData(32, 8174, 10544, 2, 14, 239, 276)]
    [InlineData(63, 8902, 123328, 7, 100, 62, 1288)]
    public void FixedFillsUseTheSelectedSizesAndEachTransfersOwnAlignment(int mask, int cpu, int dma,
        int transfers, int refreshes, int line, int horizontal)
    {
        var clock = new SnesNtscCpuClock(306994, 94, 225);
        var work = X2NormalNmiWorkPlanner.Run(clock, [], [], fixedFillMask: (byte) mask);
        Assert.Equal(cpu, work.CpuMasterCycles);
        Assert.Equal(dma, work.DmaMasterCycles);
        Assert.Equal(transfers, work.DmaTransfers);
        Assert.Equal(refreshes, work.RefreshStalls);
        Assert.Equal(cpu + dma + 40 * refreshes, work.ElapsedMasterCycles);
        Assert.Equal(0, work.VBlankEdges);
        Assert.Equal(line < 225 ? 1 : 0, work.FieldEdges);
        Assert.Equal(line, clock.Scanline);
        Assert.Equal(horizontal, clock.HorizontalMasterCycles);
    }

    [Fact]
    public void RefreshFollowsPaletteAndPrecedesDescriptorAndTileQueues()
    {
        var clock = new SnesNtscCpuClock(306994, 94, 225);
        var work = X2NormalNmiWorkPlanner.Run(clock, [512], [64], fixedFillMask: 7, palettePending: true);
        Assert.Equal(new X2NmiWorkResult(10368, 111538, 92, 125586, 7, 0, 1), work);
        Assert.Equal(55, clock.Scanline);
        Assert.Equal(192, clock.HorizontalMasterCycles);
    }

    [Fact]
    public void EmptyMaskKeepsExistingTimingAndUnsupportedBitsFailBeforeDma()
    {
        var legacy = new SnesNtscCpuClock();
        var explicitMask = new SnesNtscCpuClock();
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            X2NormalNmiWorkPlanner.Run(explicitMask, [], [], fixedFillMask: 64));
        Assert.Equal(0, explicitMask.MasterCycles);
        Assert.Equal(X2NormalNmiWorkPlanner.Run(legacy, [512], [64], true),
            X2NormalNmiWorkPlanner.Run(explicitMask, [512], [64], fixedFillMask: 0, palettePending: true));
    }
}
