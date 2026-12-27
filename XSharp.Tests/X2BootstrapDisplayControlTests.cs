using XSharp.Engine;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2BootstrapDisplayControlTests
{
    [Fact]
    public void BothValidationOutcomesAndAllDmaPhasesAdmitTheSameRequesters()
    {
        var first = X2BootstrapListWork.For(0x0F);
        var second = X2BootstrapListWork.For(0x24);
        Assert.Equal(new X2BootstrapListWork(1321442, 506), first);
        Assert.Equal(new X2BootstrapListWork(635778, 199), second);
        Assert.Equal(4, first.Admissions(fresh: true, upload: 0));
        Assert.Equal(2, second.Admissions(fresh: false, upload: 0xA00));
        Assert.Throws<ArgumentOutOfRangeException>(() => X2BootstrapListWork.For(0xFF));

        // This synthetic copy would be close enough to the edge for the
        // last BIT or the release to observe the post. No guess is valid.
        var uncertain = new X2BootstrapListWork(331150, 0);
        Assert.Throws<NotSupportedException>(() => uncertain.Admissions(fresh: true, upload: 0));
        Assert.Equal(1, new X2BootstrapListWork(300000, 0).Admissions(fresh: true, upload: 0));
        Assert.Equal(2, new X2BootstrapListWork(400000, 0).Admissions(fresh: true, upload: 0));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void StructuralCountsMatchActualDecoderWorkAcrossPairedPollsAndBothExitKinds(bool finalCopy)
    {
        // Synthetic grammar only. The eighth token is a copy, followed
        // by the independent group checkpoint. Group two ends either
        // immediately after its copy or one literal later.
        byte[] bytes = [0x41, 0, 4, 1, 0, 0, 0, 0, 0, 12, 1, 0x40, 0, 8, 1, 0];
        var source = new X2CompressedGraphicsResource(0x1C8000, (ushort) (finalCopy ? 13 : 14));
        var summary = X2BootstrapListWork.Measure(source, 2, finalCopy ? 7 : 8, 3, 1, finalCopy);
        foreach (ushort word in new ushort[] { 0, source.OutputSize })
        {
            var decoder = new X2GraphicsDecodeCpuTask(bytes, source.OutputSize,
                source.SourceAddress, validationWord: word);
            while (!decoder.Completed)
                decoder.Resume();
            int saving = word == source.OutputSize ? 8 * summary.BackReferences : 0;
            Assert.Equal(summary.UninterruptedCycles - saving, decoder.IntrinsicMasterCycles);
        }
        Assert.Throws<NotSupportedException>(() => X2BootstrapListWork.Measure(
            source with { SourceAddress = 0x1CFFFE }, 2, finalCopy ? 7 : 8, 3, 1, finalCopy));
    }

    [Fact]
    public void PhysicalRowsReachTheDiagnosticWithoutAStreamOrRetainedWord()
    {
        var displays = new X2BootstrapDisplayControl();
        displays.Advance(Keys.START);
        Assert.Null(displays.Control);
        Assert.Equal(0x1466, displays.FirstClearedAddress);
        displays.Advance(Keys.JUMP);
        var boot = Assert.IsType<X2BootstrapControl>(displays.Control);
        Assert.Equal(default(X2OpeningPad), boot.Pad);
        Assert.Equal(0, boot.PassCount);
        Assert.Equal(0, boot.NmiCount);
        Assert.False(boot.HeaderKnown);

        // A separate instruction clock uses synthetic all-literal streams.
        // Its admission sequence agrees although its worker costs differ.
        var connected = X2BootstrapEntryTests.WithLiteralLists();
        for (int pass = 1; pass <= 19; pass++)
        {
            var keys = pass % 3 == 0 ? Keys.NONE : pass % 3 == 1 ? Keys.START : Keys.RIGHT;
            Assert.False(displays.AtDiagnostic);
            displays.Advance(keys);
            connected.AdvanceField(keys);
            var other = connected.Control!;
            Assert.Equal(pass, boot.NmiCount);
            Assert.Equal(pass, boot.PassCount);
            Assert.Equal(other.Pad, boot.Pad);
            Assert.Equal(other.SlotState, boot.SlotState);
            Assert.Equal(other.Delay, boot.Delay);
            Assert.Equal(other.GraphicsRunning, boot.GraphicsRunning);
            Assert.Equal(other.GraphicsResource, boot.GraphicsResource);
            Assert.Equal(other.UploadBytes, boot.UploadBytes);
            Assert.Equal(other.Brightness, boot.Brightness);
            Assert.Equal(other.Service, boot.Service);
            Assert.Equal(other.DisplaySignalPending, boot.DisplaySignalPending);
            Assert.Equal(pass is 9 or 11, displays.PalettePending);
            Assert.Equal(pass == 9 ? 7 : 0, displays.FixedFillMask);
            Assert.False(boot.HeaderKnown);
        }

        Assert.True(displays.AtDiagnostic);
        Assert.Equal(X2BootstrapStop.Diagnostic, connected.Stop);
        Assert.Equal(X2BootstrapService.Diagnostic, boot.Service);
        Assert.True(boot.DisplaySignalPending);
        Assert.Equal(15, boot.Brightness);
        var pad = boot.Pad;
        Assert.Throws<InvalidOperationException>(() => displays.Advance(Keys.JUMP));
        Assert.Equal(pad, boot.Pad);
        Assert.Equal(19, boot.NmiCount);
        Assert.Equal(19, boot.PassCount);
    }
}
