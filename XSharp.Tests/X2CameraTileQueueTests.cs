using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using Xunit;

namespace XSharp.Tests;

public sealed class X2CameraTileQueueTests
{
    [Fact]
    public void PendingDescriptorsUseTheirOwnSizesAndOnlyTheDeclaredRegion()
    {
        byte[] records = [1, 2, 3, 4, 5, 6, 7, 8, 10, 11, 12, 2, 13, 14];
        var tiles = X2CameraTileQueue.FromDescriptors(records);
        Array.Clear(records);
        Assert.Equal(new byte[] { 4, 2 }, tiles.Sizes.ToArray());
        Assert.Equal(14, tiles.QueueBytes);
        Assert.Equal(0, X2CameraTileQueue.FromDescriptors([]).QueueBytes);
        Assert.Throws<ArgumentException>(() => X2CameraTileQueue.FromDescriptors([1, 2, 3]));
        Assert.Throws<ArgumentException>(() => X2CameraTileQueue.FromDescriptors([1, 2, 3, 0]));
        Assert.Throws<ArgumentException>(() => X2CameraTileQueue.FromDescriptors([1, 2, 3, 2, 1]));
        Assert.Throws<ArgumentException>(() => X2CameraTileQueue.FromDescriptors(new byte[0x800]));
    }

    [Theory]
    [InlineData(4641889236L, 880, 45, true, 4641922426L)]
    [InlineData(4767321714L, 622, 43, false, 4767354904L)]
    public void BothCameraLayersQueueTwoColumnsAndMatchTheOriginalBackgroundInterval(
        long start, int horizontal, int line, bool odd, long end)
    {
        // $CF2C..CF2F in gap-graphics-workload-phases.csv. Both cameras
        // cross a column. The foreground JSR and tracking work precede $CF2C.
        var queue = new X2CameraTileQueue();
        Assert.Equal(30640, queue.AppendLayer(5261, 280, 5264, 280));
        var clock = new SnesNtscCpuClock(start, horizontal, line, odd);
        var background = queue.AppendHalfSpeedBackground(2630, 140, 5264, 280);
        Assert.Equal(new X2BackgroundCameraWork(2632, 140, 32230), background);
        clock.AdvanceCpuWork(background.IntrinsicMasterCycles);
        Assert.Equal(end, clock.MasterCycles);
        Assert.Equal(new byte[] { 64, 64, 64, 64 }, queue.Sizes.ToArray());
        Assert.Equal(272, queue.QueueBytes);

        queue.Clear();
        Assert.Equal(1654, queue.AppendLayer(5264, 280, 5264, 280));
        Assert.Equal(3244, queue.AppendHalfSpeedBackground(2632, 140, 5264, 280).IntrinsicMasterCycles);
        Assert.True(queue.Sizes.IsEmpty);
        Assert.Equal(0, queue.QueueBytes);
    }

    [Fact]
    public void ColumnUsesOnePairPerVisitAndRowsSplitAtTheNextSixteenBlockBoundary()
    {
        var queue = new X2CameraTileQueue();
        queue.AppendLayer(5, 4, 7, 7);
        Assert.True(queue.Sizes.IsEmpty);
        queue.AppendLayer(7, 7, 240, 8);
        Assert.Equal(new byte[] { 64, 64, 4, 4, 64, 64, 4, 4 }, queue.Sizes.ToArray());
        Assert.Equal(304, queue.QueueBytes);
        queue.Clear();
        queue.AppendLayer(5376, 272, 5376, 269);
        queue.AppendHalfSpeedBackground(2688, 136, 5376, 269);
        Assert.Equal(new byte[] { 64, 64, 8, 8, 32, 32, 40, 40 }, queue.Sizes.ToArray());
        Assert.Equal(320, queue.QueueBytes);
    }

    [Theory]
    [InlineData(15, 15)]
    [InlineData(17, 16)]
    [InlineData(-17, -16)]
    [InlineData(263, 16)]
    [InlineData(264, 8)]
    [InlineData(-264, -8)]
    public void ModeTwoAppliesOffsetsAndTheOriginalPageCorrection(int displacement, int result)
    {
        var queue = new X2CameraTileQueue();
        var camera = queue.AppendHalfSpeedBackground(300, 300, 601, 600, (short) displacement, (short) -displacement);
        Assert.Equal(300 + result, camera.X);
        Assert.Equal(300 - result, camera.Y);
    }

    [SceneFact]
    public void IndependentCameraPositionsProduceEveryQueueLengthAndAllFiftyTwoNmiLists()
    {
        // docs/parity/gap-scene-source.json. Read only camera inputs and
        // compare the resulting queue against $A6 and the independent DMA trace.
        using var stream = File.OpenRead(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_GAP_SCENE")!);
        Assert.Equal("3DFE1ABA99C90586329A32C0422C949CD2B7FD7D45F0442892B4042B6F0936A8",
            Convert.ToHexString(SHA256.HashData(stream)));
        stream.Position = 0;
        using var cases = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures", "X2", "x2-nmi-work-gap.json")));
        var uploads = cases.RootElement.EnumerateArray().ToDictionary(row => row.GetProperty("frame").GetInt32(),
            row => row.GetProperty("tile_sizes").EnumerateArray().Select(size => size.GetByte()).ToArray());

        var queue = new X2CameraTileQueue();
        byte[] memory = new byte[X2SceneMemory.BytesPerFrame];
        ushort Read(int address) => BinaryPrimitives.ReadUInt16LittleEndian(memory.AsSpan(address));
        stream.ReadExactly(memory);
        ushort x = Read(0x1E5D), y = Read(0x1E60), bx = Read(0x1E9D), by = Read(0x1EA0);
        int transitions = 0, checks = 0, transfers = 0, total = 0;
        while (stream.Position < stream.Length)
        {
            stream.ReadExactly(memory);
            transitions++;
            ushort nextX = Read(0x1E5D), nextY = Read(0x1E60);
            queue.AppendLayer(x, y, nextX, nextY);
            var background = queue.AppendHalfSpeedBackground(bx, by, nextX, nextY);
            Assert.Equal((Read(0x1E9D), Read(0x1EA0)), (background.X, background.Y));
            Assert.Equal(Read(0xA6), queue.QueueBytes);
            if (uploads.TryGetValue(transitions + 1, out var expected))
            {
                Assert.Equal(expected, queue.Sizes.ToArray());
                checks++;
            }
            transfers += queue.Sizes.Length;
            total += queue.QueueBytes - 4 * queue.Sizes.Length;
            queue.Clear();
            (x, y, bx, by) = (nextX, nextY, background.X, background.Y);
        }
        Assert.Equal((4186, 52, 2434, 106048), (transitions, checks, transfers, total));
    }

    private sealed class SceneFactAttribute : FactAttribute
    {
        public SceneFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_X2_GAP_SCENE")))
                Skip = "Set XSHARP_TEST_X2_GAP_SCENE to the original Gap scene-memory.bin.";
        }
    }
}
