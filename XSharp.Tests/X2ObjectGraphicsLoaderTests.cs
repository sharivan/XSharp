using System.Security.Cryptography;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2ObjectGraphicsLoaderTests
{
    [Fact]
    public void ReplacingACompletedDecodeBeforeUploadSkipsItsTransferAndTheRemainingList()
    {
        byte[] rom = SmallImage();
        var loader = new X2ObjectGraphicsLoader();
        loader.Request(0, 0);
        var first = Pass(loader, rom);
        Assert.True(first.RegisteredDecoder);
        Assert.Equal(2276, first.IntrinsicMasterCycles);
        Assert.False(loader.DecoderBusy);
        Assert.Equal(X2ObjectGraphicsPhase.WaitingForDecoder, loader.Phase);
        Assert.Empty(loader.Queue.Transfers.ToArray());
        loader = Restore(loader);

        loader.Request(0, 1);
        Assert.True(Pass(loader, rom).RegisteredDecoder);
        Assert.Equal(3, loader.Resource);
        Assert.Equal(0, loader.LoadedBase);
        Assert.False(loader.Queue.PalettePending);
        Assert.Empty(loader.Queue.Transfers.ToArray());
        Assert.Equal(3288, Pass(loader, rom).IntrinsicMasterCycles);
        Assert.Equal(X2ObjectGraphicsPhase.ScriptMarker, loader.Phase);
        Assert.Equal(new X2SpriteTileTransfer(128, 0x1200, 0x7F0000, 16), Assert.Single(loader.Queue.Transfers.ToArray()));
        Assert.Equal(0, loader.Attributes(1));
    }

    [Fact]
    public void AStillSuspendedDecoderDelaysUploadAndCanBeReplacedByAnotherJob()
    {
        var loader = new X2ObjectGraphicsLoader();
        byte[] rom = SmallImage();
        loader.Request(0, 0);
        for (int i = 0; i < 2; i++)
        {
            if (i == 0) loader.PostDisplaySignal();
            var work = loader.Visit(rom);
            Assert.Equal(i == 0, work.RegisteredDecoder);
            Assert.Equal(i == 0 ? 2276 : 1072, work.IntrinsicMasterCycles);
            Assert.True(loader.DecoderBusy);
            Assert.Throws<InvalidOperationException>(() => loader.Visit(rom));
            Assert.Equal(i == 0 ? 310 : 360, loader.DispatchDecoder().IntrinsicMasterCycles);
            while (loader.DecoderBoundary != X2GraphicsDispatchBoundary.Poll)
                loader.AdvanceDecoder();
            loader.PostDisplaySignal();
            loader.AdvanceDecoder();
            loader.AdvanceDecoder();
            Assert.Equal(X2GraphicsSlotState.Suspended, loader.DecoderState);
            loader = Restore(loader);
        }
        Assert.True(loader.DisplaySignalPending);
        loader.Request(0, 1);
        Assert.True(loader.Visit(rom).RegisteredDecoder);
        Assert.Equal(3, loader.Resource);
        Assert.Equal(310, loader.DispatchDecoder().IntrinsicMasterCycles);
        Assert.Equal(768, loader.AdvanceDecoder().IntrinsicMasterCycles);
        Assert.Throws<InvalidOperationException>(() => loader.Request(0, 0));
    }

    [Fact]
    public void EachCompletionPublishesItsPageAndPaletteThenYieldsBeforeTheNextResource()
    {
        var loader = new X2ObjectGraphicsLoader();
        byte[] rom = SmallImage();
        loader.Request(0, 0);
        Pass(loader, rom);
        var first = Pass(loader, rom);
        Assert.True(first.UploadCompleted);
        Assert.Equal(9272, first.IntrinsicMasterCycles);
        Assert.Equal(X2ObjectGraphicsPhase.NextResource, loader.Phase);
        Assert.Equal(0x10, loader.TilePage(1));
        Assert.Equal(0x29, loader.Attributes(1));
        Assert.True(loader.Queue.PalettePending);
        Assert.Equal(0x7F0000, Assert.Single(loader.Queue.Transfers.ToArray()).SourceAddress);

        var next = Pass(loader, rom);
        Assert.True(next.RegisteredDecoder);
        Assert.Equal(2, loader.Resource);
        Assert.Equal(16, loader.LoadedBase);
        Assert.False(loader.Queue.PalettePending);
        Assert.True(Pass(loader, rom).UploadCompleted);
        Assert.Equal(0x7F0010, Assert.Single(loader.Queue.Transfers.ToArray()).SourceAddress);
        Assert.Equal(852, Pass(loader, rom).IntrinsicMasterCycles);
        Assert.Equal(X2ObjectGraphicsPhase.Inactive, loader.Phase);
        Assert.Equal(4, loader.Attributes(10));
        Assert.Equal(100, Pass(loader, rom).IntrinsicMasterCycles);
        loader.Request(0, 2);
        Assert.Equal(1206, Pass(loader, rom).IntrinsicMasterCycles);
        Assert.Equal(X2ObjectGraphicsPhase.Inactive, loader.Phase);
        Assert.False(loader.DecoderBusy);
    }

    [Fact]
    public void OtherProducersShareTheBudgetAndOnlyASuccessfulNmiDrainsTheQueue()
    {
        byte[] rom = SmallImage();
        var loader = new X2ObjectGraphicsLoader();
        loader.Request(0, 1);
        Pass(loader, rom);
        X2SpriteTileTransfer full = new(128, 0x6000, 0x2D8000, 2048);
        Pass(loader, rom, [full]);
        Assert.Equal(X2ObjectGraphicsPhase.UploadBudget, loader.Phase);
        Assert.Equal(64, loader.Queue.UsedUnits);
        Assert.Single(loader.Queue.Transfers.ToArray());
        Pass(loader, rom);
        Assert.Equal(X2ObjectGraphicsPhase.ScriptMarker, loader.Phase);
        Assert.Single(loader.Queue.Transfers.ToArray());
        loader = Restore(loader);
        Assert.Equal(1096, Pass(loader, rom, [full]).IntrinsicMasterCycles);
        Assert.Equal(X2ObjectGraphicsPhase.ScriptMarker, loader.Phase);
        var half = full with { ByteCount = 48 };
        Assert.True(Pass(loader, rom, [half, half]).UploadCompleted);
        Assert.Equal(3, loader.Queue.UsedUnits); // 48, 48 and 32, individually shifted.
        Assert.Equal(0x7F0010, loader.Queue.Transfers[2].SourceAddress);
        Assert.True(loader.Queue.PalettePending);

        var clock = new SnesNtscCpuClock();
        Assert.Throws<ArgumentOutOfRangeException>(() => loader.ServiceNormalNmi(clock, [0]));
        Assert.Equal(0, clock.MasterCycles);
        Assert.Equal(3, loader.Queue.Transfers.Length);
        Assert.False(loader.DisplaySignalPending);
        var nmi = loader.ServiceNormalNmi(clock, [64, 64]);
        Assert.Equal(7, nmi.DmaTransfers); // OAM, CGRAM, three general transfers and two tiles.
        Assert.Equal(0, loader.Queue.UsedUnits);
        Assert.True(loader.Queue.Transfers.IsEmpty);
        Assert.False(loader.Queue.PalettePending);
        Assert.True(loader.DisplaySignalPending);
    }

    private static X2ObjectGraphicsVisit Pass(X2ObjectGraphicsLoader loader, byte[] rom,
        X2SpriteTileTransfer[]? sprites = null)
    {
        loader.ServiceNormalNmi(new SnesNtscCpuClock());
        if (sprites != null)
            loader.Queue.Append(sprites);
        var result = loader.Visit(rom);
        FinishDecoder(loader);
        return result;
    }

    private static void FinishDecoder(X2ObjectGraphicsLoader loader)
    {
        loader.DispatchDecoder();
        while (loader.DecoderBoundary != X2GraphicsDispatchBoundary.BetweenPasses)
            loader.AdvanceDecoder();
    }

    private static X2ObjectGraphicsLoader Restore(X2ObjectGraphicsLoader loader)
    {
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(loader);
        stream.Position = 0;
        return (X2ObjectGraphicsLoader) serializer.ReadObject();
    }

    private static byte[] SmallImage()
    {
        byte[] rom = new byte[0x2B * 0x8000];
        void Put(int bank, int address, params byte[] bytes) =>
            bytes.CopyTo(rom, bank * 0x8000 + address - 0x8000);
        Put(0x2A, 0xB2D4, 2, 0, 8, 0, 21, 0, 28, 0);
        Put(0x2A, 0xB2DC, 1, 0, 0x11, 0, 0, 0x40, 2, 0, 0x12, 0, 0, 0x50, 255,
            3, 0, 0x12, 0, 0, 0x60, 255, 255);
        Put(6, 0x817A, 0, 0x84);
        Put(6, 0x8400, 16, 0, 0x80, 0, 0);
        Put(6, 0xFA06, 0, 0x80, 1, 16, 0, 16, 0x80, 1, 32, 0, 32, 0x80, 1, 48, 0);
        Put(1, 0x8000, 0x60, 42, 28, 1, 32, 1);
        Put(1, 0x8010, 0x40, 42, 124, 1);
        Put(1, 0x8020, 0x40, 42, 188, 1);
        Put(0x2A, 0xFB04, 0, 1, 2, 1, 4, 1);
        Put(0x2A, 0xFC02, 1, 128, 2, 128, 1, 0, 255, 2, 128);
        return rom;
    }

    [Fact]
    public void ChargedBusterRebindsRepeatedPicturesOnlyOnNewAnimationEntries()
    {
        var queue = new X2GraphicsTransferQueue();
        byte[] bank05 = new byte[0x8000];
        bank05[0x1CC1 + 2] = 0x20;
        byte[] record = [6, 0, 0x80, 0x2F, 0x80, 0xE2];
        record.CopyTo(bank05, 0x1CE1);
        var shot = new X2BusterControl();
        shot.Initialize(3, 2, true, (125, 94));
        shot.Step((100, 100), 0, 0); // Select the first preparation entry.
        foreach (int count in new[] { 1, 1, 2, 2 })
        {
            var before = shot.OriginalState;
            shot.Step((100, 100), 0, 0);
            var after = shot.OriginalState;
            Assert.Equal(1, after.AnimationFrame);
            queue.AppendChargedBusterFlight(before with { Id = 1 }, after with { Id = 1 }, bank05);
            queue.AppendChargedBusterFlight(before with { Routine = 8 }, after, bank05);
            queue.AppendChargedBusterFlight(before, after, bank05);
            Assert.Equal(count, queue.Transfers.Length);
        }
        Assert.Equal(6, queue.UsedUnits);
        Assert.Equal(new X2SpriteTileTransfer(128, 0x6280, 0x2F8000, 96), queue.Transfers[0]);
        Assert.Equal(queue.Transfers[0], queue.Transfers[1]);
    }

    [Theory]
    [InlineData(4641978550L, 170, 111, true, 4641980906L, 4641981954L, 4641982264L)]
    [InlineData(4767401724L, 156, 102, false, 4767404080L, 4767405128L, 4767405438L)]
    public void NonemptyRequestReachesObservedSlotSixEntryFromTheOrdinarySlotTest(
        long start, int horizontal, int line, bool odd, long yielded, long tested, long entered)
    {
        // The two instruction traces have inactive slots two through five.
        // No resource data is consumed before $B25E, so use a synthetic list.
        var clock = new SnesNtscCpuClock(start, horizontal, line, odd);
        var loader = new X2ObjectGraphicsLoader();
        loader.Request(0, 0);
        loader.PostDisplaySignal();
        clock.AdvanceCpuWork(loader.Visit(SmallImage()).IntrinsicMasterCycles);
        Assert.Equal(yielded, clock.MasterCycles);
        clock.AdvanceCpuWork(X2ObjectGraphicsLoader.ScanInactiveSlotsToDecoderMasterCycles);
        Assert.Equal(tested, clock.MasterCycles);
        clock.AdvanceCpuWork(loader.DispatchDecoder().IntrinsicMasterCycles);
        Assert.Equal(entered, clock.MasterCycles);
        Assert.Equal(X2GraphicsDispatchBoundary.DecoderEntry, loader.DecoderBoundary);
    }

    private static Dictionary<int, (X2BusterState Before, X2BusterState After)> ChargedBusterSteps(string directory)
    {
        static Vector Position(int x, int y) => new(FixedSingle.FromRawValue(x << 8), FixedSingle.FromRawValue(y << 8));
        var result = new Dictionary<int, (X2BusterState, X2BusterState)>();
        var shots = File.ReadLines(Path.Combine(directory, "buster-flight-gap.csv")).Skip(1)
            .Select(line => line.Split(',').Select(value => int.Parse(value)).ToArray())
            .Where(r => r[3] == 3).GroupBy(r => r[0]);
        foreach (var shot in shots)
        {
            var model = new X2BusterControl();
            foreach (var row in shot)
            {
                if (row[0] == row[1])
                    model.Initialize(3, (byte) row[4], row[5] != 0, Position(row[6], row[7]));
                else
                {
                    var before = model.OriginalState;
                    model.Step(Position(row[15], row[16]), row[17], row[18]);
                    result.Add(row[1], (before, model.OriginalState));
                }
            }
        }
        return result;
    }

    [SourceRomFact]
    public void OriginalRequestsAndActorsReproduceAllBudgetsJobsAndObjectUploads()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        if (rom.Length % 0x8000 == 512)
            rom = rom[512..];
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(rom)));
        string directory = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2");
        var sprite = new X2SpriteGraphicsControl();
        var requests = File.ReadLines(Path.Combine(directory, "player-graphics-transfers-gap.csv")).Skip(1)
            .Select(line => line.Split(',')).ToDictionary(r => r[0], r => sprite.Step(byte.Parse(r[1]), r[3] == "1",
                byte.Parse(r[4]), ushort.Parse(r[5]), ushort.Parse(r[6]), X2PlayerGraphicsData.Bank05).Transfers);
        var shots = ChargedBusterSteps(directory);
        var observations = File.ReadLines(Path.Combine(directory, "object-graphics-load-gap.csv")).Skip(1)
            .Select(line => line.Split(',')).GroupBy(r => r[1]);

        // The four streamed requests are component inputs. Run each decode to
        // completion. Compare task order and queue contents independently of
        // display pacing, with no restored pending flags or $1F38 counter.
        byte[] selectors = [5, 6, 5, 6];
        var loader = new X2ObjectGraphicsLoader();
        int budgets = 0, sets = 0, decodes = 0, completed = 0, entries = 0, yields = 0, ended = 0;
        foreach (var group in observations)
        {
            var preceding = new X2GraphicsTransferQueue();
            preceding.Append(requests[group.Key]);
            if (shots.TryGetValue(int.Parse(group.Key), out var shot))
                preceding.AppendChargedBusterFlight(shot.Before, shot.After, rom.AsSpan(5 * 0x8000, 0x8000));
            var first = group.First();
            Assert.Equal(byte.Parse(first[6]), preceding.UsedUnits);
            if (!preceding.Transfers.IsEmpty)
                Assert.Equal(new X2SpriteTileTransfer(byte.Parse(first[12]), ushort.Parse(first[13]),
                    int.Parse(first[15]), ushort.Parse(first[14])), preceding.Transfers[^1]);
            budgets++;
            if (first[0] == "set")
                loader.Request(2, selectors[sets++]);
            var expected = group.SingleOrDefault(r => r[0] == "decode");
            if (expected == null && group.Any(r => r[0] == "yield" && int.Parse(r[11]) == 0xAD74))
                continue; // The isolated decoder has already completed these busy waits.

            var work = Pass(loader, rom, preceding.Transfers.ToArray());
            if (expected != null)
            {
                Assert.True(work.RegisteredDecoder);
                Assert.Equal(byte.Parse(expected[3]), loader.Resource);
                Assert.Equal(ushort.Parse(expected[5]), loader.LoadedBase);
                decodes++;
            }
            else
                Assert.False(work.RegisteredDecoder);

            var transfers = group.Where(r => r[0] is "queued" or "end").Select(r =>
                new X2SpriteTileTransfer(byte.Parse(r[12]), ushort.Parse(r[13]), int.Parse(r[15]), ushort.Parse(r[14]))).ToArray();
            Assert.Equal(transfers, loader.Queue.Transfers[preceding.Transfers.Length..].ToArray());
            entries += transfers.Length;
            Assert.Equal(group.Any(r => r[0] == "end"), work.UploadCompleted);
            if (work.UploadCompleted)
                completed++;
            if (group.Last()[0] == "set-end")
            {
                Assert.Equal(X2ObjectGraphicsPhase.Inactive, loader.Phase);
                ended++;
            }
            foreach (var row in group.Where(r => r[0] == "yield" && int.Parse(r[11]) is 0xAE5A or 0xAE6C))
            {
                Assert.Equal(int.Parse(row[11]) == 0xAE5A ? X2ObjectGraphicsPhase.UploadBudget :
                    X2ObjectGraphicsPhase.ScriptMarker, loader.Phase);
                yields++;
            }
        }
        Assert.Equal(92, budgets);
        Assert.Equal((4, 13, 12, 24, 13, 3), (sets, decodes, completed, entries, yields, ended));
    }

    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to check the original object load sequence.";
        }
    }
}
