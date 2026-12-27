using XSharp.Engine;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2BootstrapClockTests
{
    [Fact]
    public void FirstDisplayInterruptsTheClearAndNextDisplayFindsTheRegisteredTask()
    {
        var reset = new X2BootstrapReset(headerMatches: false);
        Assert.Null(reset.Control);
        Assert.Equal(0x1FDE, reset.FirstClearedAddress);
        Assert.Equal(0, reset.Clock.MasterCycles);
        Assert.Throws<InvalidOperationException>(() => reset.BeginFirstPass(Keys.START));

        reset.AdvanceToDisplay();
        Assert.Equal(225 * 1364, reset.Clock.MasterCycles);
        Assert.Equal(225, reset.Clock.Scanline);
        Assert.Equal(0, reset.Clock.HorizontalMasterCycles);
        Assert.Equal(0x1466, reset.FirstClearedAddress);
        Assert.Null(reset.Control);

        reset.AdvanceToDisplay();
        Assert.Equal((225 + 262) * 1364, reset.Clock.MasterCycles);
        Assert.True(reset.Clock.OddField);
        Assert.Equal(0, reset.FirstClearedAddress);
        var boot = Assert.IsType<X2BootstrapControl>(reset.Control);
        Assert.Equal(0, boot.NmiCount);
        Assert.Equal(0, boot.PassCount);
        Assert.Equal(1, boot.SlotState);
        Assert.Equal(default(X2OpeningPad), boot.Pad);
        Assert.Throws<InvalidOperationException>(() => reset.AdvanceToDisplay());

        reset.BeginFirstPass(Keys.START);
        Assert.Equal(676562, reset.Clock.MasterCycles);
        Assert.Equal(1, boot.PassCount);
        Assert.Equal(1, boot.NmiCount);
        Assert.Equal(Keys.START, boot.Pad.Pressed);
        Assert.True(boot.GraphicsRunning);
        Assert.Equal(0x0F, boot.GraphicsResource.GetValueOrDefault());
        Assert.Throws<InvalidOperationException>(() => reset.BeginFirstPass(Keys.NONE));
    }

    [Fact]
    public void BothInitialRequestsUseTheSameClockAndPublishOnlyOnTheFollowingPass()
    {
        var reset = new X2BootstrapReset(headerMatches: false);
        var first = new X2OpeningListRequest(0x0F, new(0x1CC180, 0xA00), new byte[0xB40], 0xA00);
        var second = new X2OpeningListRequest(0x24, new(0x1EBD79, 0x480), new byte[0x510], 0x480);
        Assert.Throws<InvalidOperationException>(() => new X2BootstrapListClock(reset, first, second, 0));
        while (reset.Control == null)
            reset.AdvanceToDisplay();
        var boot = reset.Control;
        var lists = new X2BootstrapListClock(reset, first, second, 0);
        Assert.Throws<InvalidOperationException>(() => lists.AdvanceSetup(Keys.NONE));
        long initial = reset.Clock.MasterCycles;
        int[] uploads = [0, 0, 0, 0, 0xA00, 0, 0, 0x480];
        for (int index = 0; index < uploads.Length; index++)
        {
            Assert.False(lists.Completed);
            long before = reset.Clock.MasterCycles;
            lists.Advance(index == 3 ? Keys.START : Keys.NONE);
            Assert.True(reset.Clock.MasterCycles > before);
            Assert.Equal(uploads[index], boot.UploadBytes);
            Assert.Equal(index + 1, boot.PassCount);
            Assert.Equal(index + 1, boot.NmiCount);
            Assert.Equal(index == 3 ? Keys.START : Keys.NONE, boot.Pad.Pressed);
        }
        Assert.True(lists.Completed);
        Assert.InRange(reset.Clock.MasterCycles - initial, 7L * 357364, 8L * 357368);
        Assert.Equal(3182000, reset.Clock.MasterCycles); // Literal-only streams above.
        Assert.Throws<InvalidOperationException>(() => lists.Advance(Keys.START));

        lists.AdvanceSetup(Keys.NONE);
        Assert.Equal(0, boot.UploadBytes);
        Assert.Equal(3645690, reset.Clock.MasterCycles);
        Assert.True(lists.PalettePending);
        Assert.Equal(7, lists.FixedFillMask);
        Assert.Equal(0, boot.Brightness);
        lists.AdvanceSetup(Keys.NONE);
        Assert.Equal(4002140, reset.Clock.MasterCycles);
        Assert.False(lists.PalettePending);
        Assert.Equal(0, lists.FixedFillMask);
        Assert.Equal(0, boot.Brightness);
        foreach (byte value in new byte[] { 2, 4, 6, 8, 10, 12, 14, 15 })
        {
            lists.AdvanceSetup(Keys.NONE);
            Assert.Equal(value == 2, lists.PalettePending);
            Assert.Equal(0, lists.FixedFillMask);
            Assert.Equal(value, boot.Brightness);
            Assert.False(lists.AtDiagnostic);
            Assert.False(boot.DisplaySignalPending);
        }

        lists.AdvanceSetup(Keys.START);
        Assert.True(lists.AtDiagnostic);
        Assert.Equal(7109902, reset.Clock.MasterCycles);
        Assert.Equal(X2BootstrapService.Diagnostic, boot.Service);
        Assert.Equal(19, boot.PassCount);
        Assert.Equal(19, boot.NmiCount);
        Assert.Equal(Keys.START, boot.Pad.Pressed);
        Assert.True(boot.DisplaySignalPending);
        Assert.Throws<InvalidOperationException>(() => lists.AdvanceSetup(Keys.NONE));
    }

    [Theory]
    [InlineData(306900, 5350, 229, 148)]
    [InlineData(2451096, 5416, 229, 214)]
    [InlineData(3880560, 5152, 228, 1314)]
    public void PendingDisplaySkipsUploadsButPollsUntilTheAutomaticReadIsDone(
        int lineOrigin, int cpuWork, int endLine, int endHorizontal)
    {
        var clock = new SnesNtscCpuClock(lineOrigin + 94, 94, 225);
        var result = X2BlockedNmiWorkPlanner.Run(clock);
        Assert.Equal(cpuWork, result.CpuMasterCycles);
        Assert.Equal(4, result.RefreshStalls);
        Assert.Equal(cpuWork + 160, result.ElapsedMasterCycles);
        Assert.Equal(0, result.DmaTransfers);
        Assert.Equal(0, result.DmaMasterCycles);
        Assert.Equal(0, result.VBlankEdges);
        Assert.Equal(0, result.FieldEdges);
        Assert.Equal(endLine, clock.Scanline);
        Assert.Equal(endHorizontal, clock.HorizontalMasterCycles);
    }

    [Theory]
    [InlineData(241, false)]
    [InlineData(241, true)]
    [InlineData(242, true)]
    [InlineData(261, true)]
    public void LateMaskedEntryHasNoBusyRetryAndReportsFieldCrossings(int scanline, bool oddField)
    {
        int lineStart = ((oddField ? 262 : 0) + scanline) * 1364 - (oddField ? 4 : 0);
        var clock = new SnesNtscCpuClock(lineStart + 94, 94, scanline, oddField);
        var result = X2BlockedNmiWorkPlanner.Run(clock);
        Assert.Equal(2380, result.CpuMasterCycles);
        Assert.Equal(2, result.RefreshStalls);
        Assert.Equal(2460, result.ElapsedMasterCycles);
        Assert.Equal(0, result.VBlankEdges);
        Assert.Equal(scanline == 261 ? 1 : 0, result.FieldEdges);
        Assert.Equal((scanline + 1) % 262, clock.Scanline);
        Assert.Equal(1190, clock.HorizontalMasterCycles);
    }

    [Fact]
    public void BlockedHandlerRequiresAnAbsoluteClockInVBlank()
    {
        var wrongLine = new SnesNtscCpuClock();
        Assert.Throws<ArgumentException>(() => X2BlockedNmiWorkPlanner.Run(wrongLine));
        Assert.Equal(0, wrongLine.MasterCycles);
        var unaligned = new SnesNtscCpuClock(306901, 0, 225);
        Assert.Throws<ArgumentException>(() => X2BlockedNmiWorkPlanner.Run(unaligned));
        Assert.Equal(306901, unaligned.MasterCycles);
    }
}
