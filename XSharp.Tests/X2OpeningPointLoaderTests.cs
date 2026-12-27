using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2OpeningPointLoaderTests
{
    private static readonly X2LayoutLayerCounts Foreground = new(30, 8, 42, 68, 145);
    private static readonly X2LayoutLayerCounts Background = new(7, 10, 15, 14, 19);

    [Fact]
    public void LayoutWorkFollowsBothCompressedRunsAndTheFullSceneDirectory()
    {
        // Independent instruction counts at $B83A for the two opening routes.
        int zero = X2OpeningLayoutWork.Estimate(Foreground, Background);
        Assert.Equal(3_367_228, zero);
        Assert.Equal(4_593_688, X2OpeningLayoutWork.Estimate(
            new(31, 16, 63, 44, 77), new(16, 10, 14, 40, 31), stage: 5));
        Assert.Equal(zero, X2OpeningLayoutWork.Estimate(Foreground, Background, stage: 2));
        Assert.Equal(zero + 12, X2OpeningLayoutWork.Estimate(Foreground, Background, stage: 3));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            X2OpeningLayoutWork.Estimate(Foreground, Background, stage: 13));
        Assert.Equal(zero + 8, X2OpeningLayoutWork.Estimate(Foreground with { IncrementingCells = 146 }, Background));
        Assert.Equal(zero + 236, X2OpeningLayoutWork.Estimate(Foreground, Background with { Runs = 15 }));
        Assert.Equal(zero + 55_398, X2OpeningLayoutWork.Estimate(Foreground with { Scenes = 43 }, Background));
        Assert.Throws<ArgumentOutOfRangeException>(() => X2OpeningLayoutWork.Estimate(default, Background));
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            X2OpeningLayoutWork.Estimate(Foreground, Background with { IncrementingCells = 71 }));
    }

    [Fact]
    public void ADisplayEdgeInsideTheClearCannotReenterTheRequester()
    {
        var reads = new List<byte>();
        var loader = Create(reads);
        var clock = new SnesNtscCpuClock(200 * 1364, scanline: 200);
        Assert.False(loader.Advance(clock));
        Assert.True(loader.BusyNmi);
        Assert.False(loader.AdmittedPass);
        Assert.Empty(reads);
        Service(clock, loader);
        Assert.False(loader.Advance(clock));
        Assert.False(loader.BusyNmi);
        Assert.False(loader.AdmittedPass);
        Assert.Equal(new byte[] { 0x20 }, reads);
        Assert.True(loader.PendingUploads.IsEmpty);
        Service(clock, loader);
        Assert.False(loader.Advance(clock));
        Assert.True(loader.AdmittedPass);
        Assert.Equal(new ushort[] { 4 }, loader.PendingUploads.ToArray());
    }

    [Theory]
    [InlineData(false, 0)]
    [InlineData(true, 4)]
    public void AutomaticPadWaitKeepsTheTenthBlockedInterruptInsideTheMaskedReset(bool odd, int residue)
    {
        static (int Busy, int Masked, int Admissions) Run(bool odd, int residue, bool immediate)
        {
            var loader = Create([]);
            var clock = new SnesNtscCpuClock(225 * 1364 + residue, scanline: 225, oddField: odd);
            int busy = 0, masked = 0, admitted = 0, visits = 0;
            while (loader.CameraY == 0)
            {
                Assert.True(++visits < 32);
                Assert.False(loader.Advance(clock));
                if (loader.BusyNmi)
                {
                    busy++;
                    if (loader.DisplayResetCrossing)
                        masked++;
                    if (loader.AdmittedPass)
                        admitted++;
                }
                if (immediate && loader.BusyNmi)
                    X2OpeningWorkClock.BusyNmi(clock, 0);
                else
                    Service(clock, loader);
            }
            return (busy, masked, admitted);
        }

        Assert.Equal((10, 1, 1), Run(odd, residue, immediate: false));
        Assert.Equal((9, 0, 1), Run(odd, residue, immediate: true));
    }

    [Fact]
    public void TheLastForegroundPairAndFirstBackgroundPairShareOneQueue()
    {
        var reads = new List<byte>();
        var loader = Create(reads);
        var clock = new SnesNtscCpuClock(225 * 1364, scanline: 225);
        int pairs = 0, shifted = 0, visits = 0, objectUploads = 0;
        while (!loader.Advance(clock))
        {
            Assert.True(++visits < 100);
            if (!loader.PendingTiles.IsEmpty)
            {
                int count = pairs == 7 ? 4 : 2;
                Assert.Equal(0x600, loader.CameraY);
                Assert.Equal(count * 160, loader.TileQueueBytes);
                Assert.Equal(Enumerable.Repeat(new byte[] { 64, 64, 8, 8 }, count).SelectMany(x => x),
                    loader.PendingTiles.ToArray());
                if (loader.BackgroundX != 0)
                {
                    Assert.Equal(0x100, loader.BackgroundX);
                    shifted++;
                }
                pairs++;
            }
            if (loader.ObjectActive && !loader.PendingUploads.IsEmpty)
            {
                Assert.Equal(new ushort[] { 16 }, loader.PendingUploads.ToArray());
                Assert.True(loader.PendingPalette);
                objectUploads++;
            }
            Service(clock, loader);
        }
        Assert.Equal(new byte[] { 0x20, 0 }, reads);
        Assert.Equal((23, 8, 1), (pairs, shifted, objectUploads));
        Assert.Equal(0, loader.BackgroundX);
        Assert.True(loader.CamerasActive);
        Assert.True(loader.AdmittedPass);
        Assert.False(loader.PendingPalette);
        Assert.Throws<InvalidOperationException>(() => loader.Advance(clock));
    }

    [Fact]
    public void AFillStartingAtTheLastCellSplitsThreeWaysAndRetainsPreviousRows()
    {
        var queue = new X2CameraTileQueue();
        int first = queue.AppendFillPair(0x1FF4);
        Assert.Equal(336, queue.QueueBytes);
        Assert.Equal(new byte[] { 4, 4, 64, 64, 4, 4, 4, 4, 64, 64, 4, 4 }, queue.Sizes.ToArray());
        Assert.True(queue.AppendFillPair(0) < first);
        Assert.Equal(656, queue.QueueBytes);
        queue.Clear();
        Assert.True(queue.Sizes.IsEmpty);
    }

    [PointSourceFact]
    public void PreparedJobsAndTheImageReaderAgreeAtEachObjectAndDecoderBoundary()
    {
        byte[] image = BootstrapGraphicsSource.ReadImage();
        var source = X2OpeningPointSourceReader.Read(image);
        var original = new X2ObjectGraphicsLoader();
        var prepared = new X2ObjectGraphicsLoader();
        original.Request(0, 0);
        prepared.Request(0, 0);
        int visits = 0, registrations = 0, uploads = 0;
        do
        {
            Assert.True(++visits < 64);
            original.Queue.Acknowledge();
            prepared.Queue.Acknowledge();
            original.PostDisplaySignal();
            prepared.PostDisplaySignal();
            var expected = original.Visit(image);
            Assert.Equal(expected, prepared.VisitPrepared(source.Objects.Span, 0));
            Assert.Equal(original.Phase, prepared.Phase);
            Assert.Equal(original.Queue.Transfers.ToArray(), prepared.Queue.Transfers.ToArray());
            Assert.Equal(original.Queue.PalettePending, prepared.Queue.PalettePending);
            Assert.Equal(original.Queue.UsedUnits, prepared.Queue.UsedUnits);
            Assert.Equal(original.Resource, prepared.Resource);
            Assert.Equal(original.LoadedBase, prepared.LoadedBase);
            Assert.Equal(original.TilePage(original.Resource), prepared.TilePage(prepared.Resource));
            Assert.Equal(original.Attributes(original.Resource), prepared.Attributes(prepared.Resource));
            if (expected.RegisteredDecoder)
                registrations++;
            if (expected.UploadCompleted)
                uploads++;

            Assert.Equal(original.DispatchDecoder(), prepared.DispatchDecoder());
            while (original.DecoderBoundary != X2GraphicsDispatchBoundary.BetweenPasses)
            {
                Assert.Equal(original.AdvanceDecoder(), prepared.AdvanceDecoder());
                Assert.Equal(original.DecoderBoundary, prepared.DecoderBoundary);
                Assert.Equal(original.RemainingBytes, prepared.RemainingBytes);
            }
        }
        while (original.Phase != X2ObjectGraphicsPhase.Inactive);
        Assert.Equal((3, 3), (registrations, uploads));
    }

    [PointSourceFact(requireCapture: true)]
    public void PublishedCommonListThroughTheFinalPointWaitMatchesTheOpeningQueues()
    {
        byte[] image = BootstrapGraphicsSource.ReadImage();
        var source = X2OpeningPointSourceReader.Read(image);
        Assert.Equal(Foreground, source.Foreground);
        Assert.Equal(Background, source.Background);
        using var capture = X2OpeningCapture.Open("BSNESv115+", "637079014421563283CDED6AEAA0604597B2E33C");
        var loader = new X2OpeningPointLoader(i => X2OpeningListSource.Read(image, i), source, 0);
        // Start at an idle display edge. The earlier port transfer is outside
        // this test. Align once on publication of $20, then compare every edge.
        var clock = new SnesNtscCpuClock(225 * 1364, scanline: 225);
        int warmup = 0;
        while (loader.PendingUploads.IsEmpty)
        {
            Assert.True(++warmup < 16);
            Assert.False(loader.Advance(clock));
            if (loader.PendingUploads.IsEmpty)
                Service(clock, loader);
        }
        while (true)
        {
            Assert.True(capture.ReadNext());
            if (capture.Ram[0x1FB4] == 3 && capture.Ram[0x1F23] == 4 &&
                capture.Ram[0x98] == 0x0F && capture.Ram[0xA4] == 8)
                break;
        }

        int checkedEdges = 0;
        while (true)
        {
            Assert.True(++checkedEdges < 128);
            byte[] ram = capture.Ram;
            Assert.Equal(ram[0x9CE] != 0, loader.BusyNmi);
            Assert.Equal(ram[0xB4] == 0x80, loader.DisplayResetCrossing);
            Assert.Equal(ram[0xA1] != 0, loader.PendingPalette);
            Assert.Equal(ram[0xA4], loader.PendingUploads.Length * 8);
            for (int i = 0; i < loader.PendingUploads.Length; i++)
                Assert.Equal(capture.Word(0x503 + 8 * i), loader.PendingUploads[i]);
            Assert.Equal(capture.Word(0xA6), loader.TileQueueBytes);
            Assert.Equal(capture.Word(0x1E60), loader.CameraY);
            Assert.Equal(capture.Word(0x1E9D), loader.BackgroundX);
            Assert.Equal(ram[0x40] != 0, loader.ObjectActive);
            Assert.Equal(ram[0xF5] != 0, loader.ActiveResource.HasValue);
            if (loader.ActiveResource is byte resource)
                Assert.Equal(ram[0x98], resource);
            Assert.Equal(ram[0x1E58] != 0, loader.CamerasActive);
            Assert.Equal(ram[0x1E98] != 0, loader.CamerasActive);
            byte pass = ram[0x9CB];
            Service(clock, loader);
            if (loader.Advance(clock))
                break;
            Assert.True(capture.ReadNext());
            Assert.Equal(unchecked((byte) (pass + (loader.AdmittedPass ? 1 : 0))), ram[0x9CB]);
        }
        Assert.True(loader.CamerasActive);
        Assert.True(loader.AdmittedPass);
        Assert.True(capture.ReadNext());
        Assert.Equal(4, capture.Ram[0x1F22]); // The caller's $A1F8..A1FE after the last wait.
    }

    private static X2OpeningPointLoader Create(List<byte> reads)
    {
        var job = new X2ObjectGraphicsJob(new(1, 0x1100, 0, 0x40), new(0x018000, 16),
            new byte[] { 0x60, 42, 28, 1, 32, 1 }, new byte[] { 1, 128 }, new byte[] { 16 });
        return new(selector =>
        {
            reads.Add(selector);
            return new(7, new(0x018000, 7), new byte[] { 64, 42, 24, 1 }, 4);
        }, new(Foreground, Background, new[] { job }), 0);
    }

    private static void Service(SnesNtscCpuClock clock, X2OpeningPointLoader loader)
    {
        if (loader.BusyNmi)
            X2OpeningWorkClock.BusyNmi(clock);
        else
            X2OpeningWorkClock.NormalNmi(clock, loader.PendingUploads, loader.PendingTiles, loader.PendingPalette);
    }

    private sealed class PointSourceFactAttribute : FactAttribute
    {
        public PointSourceFactAttribute(bool requireCapture = false)
        {
            if (!BootstrapGraphicsSource.Available)
                Skip = "Set XSHARP_TEST_ROM_X2 to the X2 USA image.";
            else if (requireCapture &&
                string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(X2OpeningCapture.Root)))
                Skip = "Set XSHARP_TEST_ROM_X2 and XSHARP_TEST_X2_OPENING for the X2 USA point service.";
        }
    }
}
