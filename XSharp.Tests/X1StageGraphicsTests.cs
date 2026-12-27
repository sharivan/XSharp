using System.Buffers.Binary;
using System.IO.Compression;
using System.Reflection;
using System.Text.Json;
using XSharp.Engine;
using XSharp.Engine.Timing;
using Xunit;

namespace XSharp.Tests;

public partial class CommonEnemyIntegrationTests
{
    [Theory]
    [InlineData("cave", 2, 469, 472)]
    [InlineData("post-capsule", 2, 76, 549)]
    [InlineData("ending", 1, 72)]
    public void X1PenguinGraphicsPredictsTheTailBeforeInspectingTheNextVideoRow(
        string clip, int queueCount, params int[] expectedHolds)
    {
        using var trace = new GZipStream(File.OpenRead(Path.Combine(NativeLevelAnimationTests.Root,
            "docs", "parity", "penguin-stage-" + clip, "native", "scene.bin.gz")), CompressionMode.Decompress);
        var previous = new byte[8192];
        var current = new byte[8192];
        trace.ReadExactly(previous);
        var decoder = default(X1HighwayGraphics);
        var predicted = new List<int>();
        bool waiting = false;
        int queues = 0, frame = 0;
        while (trace.Read(current, 0, 1) == 1)
        {
            trace.ReadExactly(current.AsSpan(1));
            frame++;
            if (!decoder.Active && previous[0x40] == 0 && current[0x40] != 0)
            {
                decoder = X1HighwayGraphics.Start(current[0x1F7A], current[0x1F08]);
                Assert.True(decoder.Active);
                queues++;
            }
            if (decoder.Active)
            {
                // The current row supplies workload only. Never use $FA,
                // the task PC, the resulting upload total, or hold flags to
                // advance the decoder. Compare the prediction independently.
                Assert.Equal(waiting, current[0xB9C] == previous[0xB9C]);
                Assert.Equal(unchecked((byte)(previous[0xB9E] + 1)), current[0xB9E]);
                X1GraphicsSample sample;
                if (waiting)
                {
                    Assert.Equal(3, previous[0x90]);
                    Assert.InRange(BinaryPrimitives.ReadUInt16LittleEndian(previous.AsSpan(0xFA)), (ushort)1, (ushort)31);
                    Assert.Equal(0, current[0x90]);
                    Assert.Equal(0, BinaryPrimitives.ReadUInt16LittleEndian(current.AsSpan(0xFA)));
                    Assert.True(previous.AsSpan(0xBA8, 0x1D08 - 0xBA8).SequenceEqual(current.AsSpan(0xBA8, 0x1D08 - 0xBA8)));
                    sample = decoder.CompletedDecode();
                    waiting = false;
                }
                else
                {
                    decoder = decoder.Advance(PenguinGraphicsWork(previous, current), out sample, out waiting);
                    if (waiting)
                        predicted.Add(frame + 1);
                }
                Assert.True(decoder.IsValid());
                Assert.Equal(decoder.Active, current[0x40] != 0);
                if (decoder.Active)
                {
                    Assert.Equal(current[0x1F08], sample.Group);
                    Assert.Equal(current[0x98], sample.Key);
                    Assert.Equal(current[0xF4] != 0, sample.Busy);
                    Assert.Equal(current[0x1F25], sample.Tiles);
                }
            }
            (previous, current) = (current, previous);
        }
        Assert.False(decoder.Active || waiting);
        Assert.Equal(queueCount, queues);
        Assert.Equal(expectedHolds, predicted);
    }

    private static X1HighwayWork PenguinGraphicsWork(byte[] previous, byte[] current)
    {
        static int Word(byte[] row, int offset) => BinaryPrimitives.ReadUInt16LittleEndian(row.AsSpan(offset));
        int left = Word(current, 0x1E4D);
        var work = new X1StageGraphicsWork();
        for (int address = 0xE68; address < 0x1228; address += 64)
        {
            if (current[address] == 0 || current[address + 1] == 0) continue;
            switch (current[address + 10])
            {
                case 0x2D: work.BattonBone(); break;
                case 0x04 or 0x57: work.StationaryController(); break;
                default: Assert.Fail("Unreviewed controller in graphics fixture."); break;
            }
        }
        for (int address = 0x1228; address < 0x1428; address += 64)
        {
            if (current[address] == 0 || current[address + 1] == 0) continue;
            Assert.Equal(0, current[address + 10]);
            work.Shot(1, Word(current, address + 5) - left);
        }

        // $8D:8210 pose parts and $85:A597 DMA lengths. A repeated
        // airborne image requests its graphics again at each cell reload.
        int image = current[0xBBF] & 127;
        bool changed = image != (previous[0xBBF] & 127);
        int parts, tiles;
        if (image is >= 3 and <= 12)
        {
            ReadOnlySpan<byte> walkParts = [5, 5, 6, 9, 7, 5, 9, 10, 9, 10];
            ReadOnlySpan<byte> walkTiles = [23, 25, 31, 31, 28, 24, 25, 32, 31, 29];
            parts = walkParts[image - 3];
            tiles = changed ? walkTiles[image - 3] : 0;
        }
        else
        {
            Assert.InRange(image, 0x19, 0x1B);
            parts = image == 0x1A ? 8 : 10;
            tiles = changed || current[0xBBB] == 4 || previous[0xBAA] != current[0xBAA] ? 32 : 0;
        }
        return work.Measure(Word(previous, 0x1E4D), Word(previous, 0x1E50), left, Word(current, 0x1E50),
            parts, current[0xC00] >= 4, current[0xBAA] == 8, tiles);
    }

    [Fact]
    public void X1PenguinGraphicsYieldsBeforeTheTailWhenAFlightPassConsumesTheSlice()
    {
        var queue = X1HighwayGraphics.Start(8, 2);
        var work = new X1StageGraphicsWork();
        X1HighwayWork Crossing() => work.Measure(1838, 1280, 1840, 1280, 7, false, false, 28);
        queue.Advance(Crossing(), out var idle, out bool quietTail);
        Assert.Equal(0x25, idle.Key);
        Assert.True(quietTail);
        work.BattonBone();
        var busy = queue.Advance(Crossing(), out var flight, out bool flightTail);
        Assert.Equal(idle, flight);
        Assert.False(flightTail);
        Assert.True(busy.Progress > 0);
        Assert.True(busy.IsValid());
        X1HighwayGraphics.Start(2).Advance(Crossing(), out var highway, out _);
        Assert.Equal(0x1F, highway.Key);
    }

    [Fact]
    public void X1PenguinGraphicsRequiresOptInAndPreservesTheStageInSnapshots()
    {
        engine.PlayerPhysics = PlayerPhysicsProfile.MegaManXStrict;
        engine.UpdatePlayerPhysicsBeforeActors = true;
        typeof(BaseEngine).GetProperty(nameof(BaseEngine.CurrentStage), BindingFlags.Instance | BindingFlags.Public)!
            .SetValue(engine, (ushort)8);
        engine.QueueX1ObjectGraphics(2);
        Assert.Null(engine.CaptureX1Transfers());
        engine.UseX1TransferTiming = true;
        engine.QueueX1ObjectGraphics(2);
        var saved = engine.CaptureX1Transfers();
        Assert.NotNull(saved);
        using var doc = JsonDocument.Parse(saved);
        Assert.Equal(8, doc.RootElement.GetProperty("Graphics").GetProperty("Stage").GetInt32());
        engine.RestoreX1Transfers(null);
        engine.RestoreX1Transfers(saved);
        Assert.Equal(saved, engine.CaptureX1Transfers());
        Assert.Throws<InvalidDataException>(() => engine.RestoreX1Transfers(
            """{"Graphics":{"Group":2,"Stage":8,"Page":8}}"""));
        Assert.Throws<InvalidDataException>(() => engine.RestoreX1Transfers(
            """{"Graphics":{"Group":2,"Stage":1}}"""));
        Assert.Equal(saved, engine.CaptureX1Transfers());
        Assert.False(X1HighwayGraphics.Start(8, 6).Active);
        Assert.False(X1HighwayGraphics.Start(1, 2).Active);
    }
}
