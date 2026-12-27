using System.Buffers.Binary;
using System.IO.Compression;
using System.Reflection;
using System.Security.Cryptography;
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
        VerifyPenguinDispatches(trace, queueCount, expectedHolds);
    }

    [BizHawkCaptureTheory("XSHARP_TEST_X1_CAPTURES")]
    [InlineData("Penguin Stage",
        "BDE56202C5682849F3B26274502C6453D6EB7116F152B6169595B29AF56E72D9", 1234)]
    [InlineData("Penguin Stage (non stop ostrich)",
        "2010B10710B1801060F0D02B5CA9B3521214D5E723DFE4A4AAB20D5D3193E9CB", 79, 528, 545)]
    public void X1PenguinGraphicsFollowsTheOtherRoutes(string movie, string sceneSha256, params int[] holds)
    {
        using var trace = File.OpenRead(Path.Combine(
            Environment.GetEnvironmentVariable("XSHARP_TEST_X1_CAPTURES")!, movie, "scene.bin"));
        Assert.Equal(sceneSha256, Convert.ToHexString(SHA256.HashData(trace)));
        trace.Position = 0;
        VerifyPenguinDispatches(trace, 2, holds);
    }

    private static void VerifyPenguinDispatches(Stream trace, int queueCount, int[] expectedHolds)
    {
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
            Assert.True(current[address + 10] is 0 or 6, "Unreviewed projectile in graphics fixture.");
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
        else if (image is >= 0x0D and <= 0x16)
        {
            ReadOnlySpan<byte> firingParts = [5, 7, 8, 6, 8, 7, 10, 7, 6, 8];
            ReadOnlySpan<byte> firingTiles = [24, 28, 29, 31, 29, 27, 27, 31, 29, 28];
            parts = firingParts[image - 0x0D];
            tiles = changed ? firingTiles[image - 0x0D] : 0;
        }
        else if (image is >= 0x36 and <= 0x38)
        {
            // Use the native cell pointer and countdown independently of
            // the engine's dash counter. Equal images can request new DMA.
            parts = image == 0x36 ? 5 : image == 0x37 ? 4 : 1;
            bool reload = Word(previous, 0xBBC) != Word(current, 0xBBC) || previous[0xBBB] < current[0xBBB];
            tiles = reload ? 32 : 0;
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
    public void X1PenguinGraphicsTwoBatsMoveTheTailIntoTheSecondSlice()
    {
        // Penguin Stage 1232–1233. Page $4A follows a 25-tile walk cell.
        var queue = new X1HighwayGraphics(2, 4, 0, 0, 25) { Stage = 8 };
        var work = new X1StageGraphicsWork();
        work.BattonBone();
        work.BattonBone();
        queue = queue.Advance(work.Measure(1855, 1280, 1857, 1280, 5, false, false, 0),
            out var first, out bool held);
        Assert.False(held);
        Assert.Equal(new X1GraphicsSample(2, 0x4A, true, 0), first);
        queue = queue.Advance(work.Measure(1857, 1280, 1858, 1280, 6, false, false, 31),
            out var last, out held);
        Assert.True(held);
        Assert.Equal(new X1GraphicsSample(2, 0x4A, true, 31), last);
        Assert.Equal(new X1GraphicsSample(2, 0x4A, false, 0), queue.CompletedDecode());
    }

    [Fact]
    public void X1PenguinGraphicsClippedLemonStillLeavesTimeForTheFinalPoll()
    {
        // Non stop ostrich 76–78. The lemon exits the pool on the last
        // update. $FA reaches precisely 31, the first uninterruptible group.
        var queue = new X1HighwayGraphics(3, 2, 0, 0, 16) { Stage = 8 };
        var work = new X1StageGraphicsWork();
        work.Shot(1, 280);
        queue = queue.Advance(work.Measure(2727, 512, 2730, 512, 10, true, true, 0),
            out _, out bool held);
        Assert.False(held);
        work = default;
        work.Shot(1, 282);
        queue = queue.Advance(work.Measure(2730, 512, 2734, 512, 8, true, true, 32),
            out _, out held);
        Assert.False(held);
        work = default;
        queue = queue.Advance(work.Measure(2734, 512, 2737, 512, 8, true, true, 0),
            out var last, out held);
        Assert.True(held);
        Assert.Equal(new X1GraphicsSample(3, 0x02, true, 0), last);
        Assert.Equal(new X1GraphicsSample(3, 0x02, false, 0), queue.CompletedDecode());
    }

    [Fact]
    public void X1PenguinGraphicsDashSubmitsRepeatedCellsBeforeTheObjectUpload()
    {
        // Non stop ostrich 546–552. $8B needs 27 tiles. The first
        // four player submissions leave the object queue waiting.
        var queue = new X1HighwayGraphics(4, 2, 0, 1, 31) { Stage = 8 };
        var work = new X1StageGraphicsWork();
        ReadOnlySpan<int> expectedParts = [5, 4, 4, 1, 1, 1];
        ReadOnlySpan<int> expectedTotals = [32, 32, 32, 32, 27, 32];
        for (int age = 1; age <= expectedParts.Length; age++)
        {
            var (parts, tiles) = X1StageGraphicsWork.GroundDashPose(age, false);
            Assert.Equal(expectedParts[age - 1], parts);
            queue = queue.Advance(work.Measure(0, 0, 0, 0, parts, false, false, tiles),
                out var sample, out bool held);
            Assert.False(held);
            Assert.Equal(age <= 5 ? 0x8B : 0x36, sample.Key);
            Assert.Equal(expectedTotals[age - 1], sample.Tiles);
        }
        var release = X1StageGraphicsWork.GroundDashPose(0, true);
        queue.Advance(work.Measure(0, 0, 0, 0, release.Parts, false, false, release.Tiles),
            out var upload, out bool late);
        Assert.False(late);
        Assert.Equal(new X1GraphicsSample(4, 0x36, false, 12), upload);
        Assert.Equal((5, 32), X1StageGraphicsWork.GroundDashPose(1, true));
        Assert.Equal((5, 32), X1StageGraphicsWork.GroundDashPose(2, true));
        Assert.Equal((5, 0), X1StageGraphicsWork.GroundDashPose(3, true));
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
        Assert.True(X1HighwayGraphics.Start(8, 6).Active);
        Assert.False(X1HighwayGraphics.Start(8, 7).Active);
        Assert.False(X1HighwayGraphics.Start(1, 2).Active);
    }
}
