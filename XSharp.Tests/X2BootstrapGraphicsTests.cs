using System.Buffers.Binary;
using System.Security.Cryptography;
using XSharp.Engine;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2BootstrapGraphicsTests
{
    [Fact]
    public void AWorkerRequiresAFreshRequestAndAnotherPostBeforeContinuing()
    {
        var boot = new X2BootstrapControl(headerMatches: true);
        Assert.Throws<InvalidOperationException>(() => new X2BootstrapGraphics(boot, [], 0));
        boot.PostNmi(Keys.NONE);
        Assert.True(boot.TryRunPass());
        // Literal-only stream, with a known lower bound on the work to retire it.
        var worker = new X2BootstrapGraphics(boot, new byte[0xA00 + 0x140], 0);
        var clock = new SnesNtscCpuClock(scanline: 236);
        Assert.False(worker.Advance(clock));
        Assert.Equal(1, boot.PassCount);
        Assert.True(boot.GraphicsRunning);
        Assert.Throws<InvalidOperationException>(() => worker.Advance(clock));
        boot.PostNmi(Keys.START);
        Assert.False(worker.Advance(clock));
        Assert.Equal(2, boot.PassCount);
        Assert.Equal(Keys.START, boot.Pad.Pressed);
        while (boot.GraphicsRunning)
        {
            boot.PostNmi(Keys.NONE);
            worker.Advance(clock);
            Assert.InRange(boot.PassCount, 3, 5);
        }
        Assert.Equal(4, boot.PassCount);
        Assert.Equal(0xB40, worker.ConsumedBytes);
        Assert.Throws<InvalidOperationException>(() => worker.Advance(clock));
        Assert.Equal(0, boot.UploadBytes);
        boot.PostNmi(Keys.NONE);
        Assert.True(boot.TryRunPass());
        Assert.Equal(0xA00, boot.UploadBytes);
    }

    [SourceRomFact]
    public void StartupPaletteWorkUsesTheSuppliedRecordLengths()
    {
        var image = BootstrapGraphicsSource.ReadImage();
        var bank = image.AsSpan(6 * 0x8000, 0x8000);
        int first = BinaryPrimitives.ReadUInt16LittleEndian(bank[(0x017A + 0x5E)..]) - 0x8000;
        int second = BinaryPrimitives.ReadUInt16LittleEndian(bank[(0x017A + 0x12)..]) - 0x8000;
        Assert.Equal(16, bank[first]);
        Assert.Equal(64, bank[first + 4]);
        Assert.Equal(0, bank[first + 8]);
        Assert.Equal(32, bank[second]);
        Assert.Equal(0, bank[second + 4]);
    }

    [SourceRomFact]
    public void EachStartupCopySavesEightIntrinsicClocksOnlyOnItsOwnValidationMatch()
    {
        var image = BootstrapGraphicsSource.ReadImage();
        // Bounds and reference counts come from native-resource-streams/x2.json.
        // Count uninterrupted CPU work here. The connected clock additionally
        // charges refresh, dispatch, suspension and interrupt service.
        Check(X2OpeningListSource.Read(image, 0x20), 1635, 632, 506, 1321442);
        Check(X2OpeningListSource.Read(image, 0x2C), 982, 285, 199, 635778);

        static void Check(X2OpeningListRequest request, int inputBytes, int polls, int copies, long ordinaryWork)
        {
            var source = request.Source;
            var summary = X2BootstrapListWork.For(request.Resource);
            Assert.Equal(ordinaryWork, summary.UninterruptedCycles);
            Assert.Equal(copies, summary.BackReferences);
            X2GraphicsDecodeCpuTask Create(ushort word) => new(request.Compressed.Span, source.OutputSize,
                source.SourceAddress, validationWord: word);
            var different = Create(ushort.MaxValue);
            var matching = Create(source.OutputSize);
            int calls = 0, references = 0;
            while (!different.Completed)
            {
                var ordinary = different.Resume();
                var equal = matching.Resume();
                Assert.Equal(ordinary.Work, equal.Work);
                Assert.Equal(8 * ordinary.Work.BackReferences,
                    ordinary.IntrinsicMasterCycles - equal.IntrinsicMasterCycles);
                calls++;
                references += ordinary.Work.BackReferences;
            }
            Assert.True(matching.Completed);
            Assert.Equal((inputBytes, polls, copies), (different.ConsumedBytes, calls, references));
            Assert.Equal(ordinaryWork, different.IntrinsicMasterCycles);
            Assert.Equal(ordinaryWork - 8 * copies, matching.IntrinsicMasterCycles);
        }
    }

    [SourceRomFact]
    public void StartupListsRetireWithoutFeedingObservedBusyFlags()
    {
        byte[] image = BootstrapGraphicsSource.ReadImage();
        // Unknown initial poll phase, field parity and high-WRAM validation word.
        // Exercise the extremes without importing an interrupted CPU context.
        foreach (bool odd in new[] { false, true })
        foreach (int residual in new[] { 0, 54 })
        foreach (bool match in new[] { false, true })
        {
            var source = new BootstrapGraphicsSource(image, odd, residual, match);
            var boot = new X2BootstrapControl(headerMatches: false);
            int[] active = [0x0F, 0x0F, 0x0F, 0, 0, 0x24, 0, 0];
            for (int index = 0; index < active.Length; index++)
            {
                source.Advance(boot, Keys.NONE);
                Assert.Equal(index + 1, boot.PassCount);
                Assert.Equal(index + 1, boot.NmiCount);
                Assert.Equal(active[index], boot.GraphicsResource.GetValueOrDefault());
                Assert.Equal(active[index] != 0, boot.GraphicsRunning);
                Assert.Equal(index == 4 ? 0xA00 : index == 7 ? 0x480 : 0, boot.UploadBytes);
            }
        }
    }

    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (!BootstrapGraphicsSource.Available)
                Skip = "Set XSHARP_TEST_ROM_X2 to the X2 USA image.";
        }
    }
}

internal sealed class BootstrapGraphicsSource(byte[] image, bool oddField = false,
    int pollResidual = 0, bool validationMatches = false)
{
    private const string Variable = "XSHARP_TEST_ROM_X2";
    private X2BootstrapGraphics? worker;
    private SnesNtscCpuClock? clock;

    internal static bool Available => !string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(Variable));

    internal static byte[] ReadImage()
    {
        byte[] image = File.ReadAllBytes(Environment.GetEnvironmentVariable(Variable)!);
        if (image.Length % 0x8000 == 512)
            image = image[512..];
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(image)));
        return image;
    }

    internal static X2OpeningListRequest ReadRequest(byte[] image, byte id)
    {
        ReadOnlySpan<byte> bank = image.AsSpan(6 * 0x8000, 0x8000);
        int list = id == 0x0F ? 0x20 : 0x2C;
        int pointer = BinaryPrimitives.ReadUInt16LittleEndian(bank[(0x7831 + list)..]) - 0x8000;
        Assert.Equal(id, bank[pointer]);
        Assert.Equal(0xFF, bank[pointer + 5]);
        var resource = X2ObjectGraphicsMetadata.ReadResource(bank, id);
        ushort upload = BinaryPrimitives.ReadUInt16LittleEndian(bank[(pointer + 1)..]);
        Assert.Equal(resource.OutputSize, upload);
        int offset = (resource.SourceAddress >> 16) * 0x8000 + (resource.SourceAddress & 0x7FFF);
        int size = 2 * resource.OutputSize + (resource.OutputSize + 7) / 8;
        return new X2OpeningListRequest(id, resource, image.AsMemory(offset, size), upload);
    }

    internal void Advance(X2BootstrapControl boot, Keys sample)
    {
        ushort upload = boot.UploadBytes;
        boot.PostNmi(sample);
        if (worker == null)
        {
            boot.TryRunPass();
            if (boot.GraphicsResource is not byte id)
                return;

            var request = ReadRequest(image, id);
            Assert.Equal(request.Source, boot.GraphicsSource.GetValueOrDefault());
            worker = new X2BootstrapGraphics(boot, request.Compressed.Span,
                validationMatches ? request.Source.OutputSize : (ushort) 0);
            // Each list follows a free-running $8100 wait. Start at its opening display
            // edge. There is no calibrated reset counter or previous field offset.
            clock = new SnesNtscCpuClock(scanline: 225, oddField: oddField);
        }

        // $1FEF vector and normal mode-zero handler, no other queues in this interval.
        // After a crossing, the previous worker step already includes the remaining
        // work to the next poll. This is a nominal admission model, not a CPU trace.
        clock!.AdvanceCpuWork(62 + 32);
        X2NormalNmiWorkPlanner.Run(clock, upload == 0 ? [] : [upload], []);
        clock.AdvanceCpuWork(X2NormalNmiWorkPlanner.ReturnFromInterruptMasterCycles);
        if (worker.ConsumedBytes == 0)
            clock.AdvanceCpuWork(pollResidual);
        if (worker.Advance(clock))
            worker = null;
    }
}
