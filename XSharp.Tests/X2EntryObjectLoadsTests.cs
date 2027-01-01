using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2EntryObjectLoadsTests
{
    private sealed class WithImageAttribute : FactAttribute
    {
        public WithImageAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the X2 USA source.";
        }
    }

    [Fact]
    public void TokenLengthsRejectImpossibleJobsAndNeverStandInForVideo()
    {
        Assert.Throws<InvalidDataException>(() => new X2GraphicsDecodeTask([], 1, true));
        Assert.Throws<InvalidDataException>(() => new X2GraphicsDecodeTask([1], 1, true));
        Assert.Throws<InvalidDataException>(() => new X2GraphicsDecodeTask([0, 64], 65, true));
        Assert.Throws<InvalidDataException>(() => new X2GraphicsDecodeTask([0, 5], 4, true));
        Assert.Throws<NotSupportedException>(() => { _ = X2EntryObjectLoads.Read(0, 12); });
        Assert.Throws<NotSupportedException>(() => { _ = X2EntryObjectLoads.Read(1, 0); });

        var loader = new X2ObjectGraphicsLoader();
        loader.Queue.Video = new(default, new byte[65536], new byte[512], new byte[512]);
        loader.Request(1, 12);
        loader.PostDisplaySignal();
        Assert.Throws<NotSupportedException>(() => loader.VisitPrepared(X2EntryObjectLoads.Read(1, 12), 0));
    }

    [WithImage]
    public void EveryTokenBoundaryAndResumeCostMatchesTheFourResources()
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        var bank2A = image.AsSpan(0x2A * 32768, 32768);
        var bank06 = image.AsSpan(6 * 32768, 32768);
        var jobs = X2EntryObjectLoads.Read(1, 12);
        var list = X2ObjectGraphicsMetadata.ReadLoadSet(bank2A, 1, 12);
        Assert.Equal(4, list.Length);
        Assert.Equal(list.Length, jobs.Length);
        for (int i = 0; i < list.Length; ++i)
        {
            var job = jobs[i];
            Assert.Equal(list[i], job.Load);
            Assert.True(job.Compressed.IsEmpty);
            var source = X2ObjectGraphicsMetadata.ReadResource(bank06, list[i].Resource);
            Assert.Equal(source, job.Source);
            Assert.Equal(X2ObjectGraphicsMetadata.ReadTransferScript(bank2A, list[i].Resource),
                job.TransferScript.ToArray());
            int offset = (source.SourceAddress >> 16) * 32768 + (source.SourceAddress & 32767);
            var bytes = image.AsSpan(offset, 3 * source.OutputSize);
            foreach (ushort guard in new ushort[] { 0, source.OutputSize })
            {
                var reader = new X2GraphicsDecodeCpuTask(bytes, source.OutputSize, source.SourceAddress, 0, guard);
                var timer = new X2GraphicsDecodeCpuTask(job.TokenLengths.Span, source.OutputSize,
                    source.SourceAddress, 0, guard, lengthsOnly: true);
                int step = 0;
                while (!reader.Completed)
                {
                    bool resume = step++ % 3 == 1;
                    Assert.Equal(reader.Resume(resume), timer.Resume(resume));
                    Assert.Equal(reader.Boundary, timer.Boundary);
                    Assert.Equal(reader.ConsumedBytes, timer.ConsumedBytes);
                    Assert.Equal(reader.ProducedBytes, timer.ProducedBytes);
                    Assert.Equal(reader.RemainingBytes, timer.RemainingBytes);
                    Assert.Equal(reader.IntrinsicMasterCycles, timer.IntrinsicMasterCycles);
                    Assert.True(timer.Output.IsEmpty);
                }
            }
        }
    }

    [WithImage]
    public void SlotOnePublishesTheSamePagesTransferDescriptorsAndPaletteWork()
    {
        var image = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        var source = new X2ObjectGraphicsLoader();
        var timer = new X2ObjectGraphicsLoader();
        source.Request(1, 12);
        timer.Request(1, 12);
        int uploads = 0, passes = 0;
        while (source.Phase != X2ObjectGraphicsPhase.Inactive)
        {
            Assert.InRange(++passes, 1, 32);
            source.Queue.Acknowledge();
            timer.Queue.Acknowledge();
            source.PostDisplaySignal();
            timer.PostDisplaySignal();
            var visit = source.Visit(image);
            Assert.Equal(visit, timer.VisitPrepared(X2EntryObjectLoads.Read(1, 12), 0));
            Assert.Equal(source.LoadedBase, timer.LoadedBase);
            Assert.Equal(source.Queue.Transfers.ToArray(), timer.Queue.Transfers.ToArray());
            Assert.Equal(source.Queue.PalettePending, timer.Queue.PalettePending);
            if (visit.UploadCompleted)
            {
                ++uploads;
                Assert.Equal(source.TilePage(source.Resource), timer.TilePage(timer.Resource));
                Assert.Equal(source.Attributes(source.Resource), timer.Attributes(timer.Resource));
            }
            Assert.Equal(source.DispatchDecoder(), timer.DispatchDecoder());
            while (source.DecoderBoundary != X2GraphicsDispatchBoundary.BetweenPasses)
                Assert.Equal(source.AdvanceDecoder(), timer.AdvanceDecoder());
            Assert.Equal(source.Phase, timer.Phase);
            Assert.Equal(source.DecoderState, timer.DecoderState);
            Assert.True(timer.Decoder.Output.IsEmpty);
        }
        Assert.Equal(4, uploads);
    }
}
