using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using XSharp.Gameplay.X2;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2GraphicsDecodeTaskTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(0x20001)]
    public void InvalidOutputBoundsAreRejectedBeforeAllocating(int outputSize)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new X2GraphicsDecodeTask([], outputSize));
    }

    [Fact]
    public void LiteralGroupsOnlyYieldAfterEightTokensAndCompletionHasNoCheckpoint()
    {
        byte[] bytes = [0, 1, 2, 3, 4, 5, 6, 7, 8, 0, 9];
        var task = new X2GraphicsDecodeTask(bytes, 9);
        Assert.Equal(new X2GraphicsDecodeWork(1, 8, 0, 0), task.Resume());
        Assert.Equal(X2GraphicsYieldPoint.BeforeGroup, task.Boundary);
        Assert.Equal(1, task.RemainingBytes);
        Assert.Equal(new X2GraphicsDecodeWork(1, 1, 0, 0), task.Resume());
        Assert.Equal(Enumerable.Range(1, 9).Select(value => (byte) value), task.Output.ToArray());
        Assert.True(task.Completed);
        Assert.Equal(bytes.Length, task.ConsumedBytes);
        Assert.Throws<InvalidOperationException>(() => task.Resume());
    }

    [Fact]
    public void EighthTokenCopyKeepsBothDistinctCooperativeCheckpoints()
    {
        var task = new X2GraphicsDecodeTask([1, 1, 2, 3, 4, 5, 6, 7, 8, 1, 0, 99], 10);
        Assert.Equal(new X2GraphicsDecodeWork(1, 7, 1, 2), task.Resume());
        Assert.Equal(X2GraphicsYieldPoint.AfterBackReference, task.Boundary);
        Assert.Equal(1, task.RemainingBytes);
        int source = task.ConsumedBytes;
        Assert.Equal(new X2GraphicsDecodeWork(0, 0, 0, 0), task.Resume());
        Assert.Equal(source, task.ConsumedBytes);
        Assert.Equal(X2GraphicsYieldPoint.BeforeGroup, task.Boundary);
        task.Resume();
        Assert.True(task.Completed);
        Assert.Equal(new byte[] { 1, 2, 3, 4, 5, 6, 7, 7, 7, 99 }, task.Output.ToArray());
    }

    [Fact]
    public void FinalOverlappingCopyCompletesWithoutOfferingAnotherYield()
    {
        var task = new X2GraphicsDecodeTask([64, 42, 24, 1], 7);
        Assert.Equal(new X2GraphicsDecodeWork(1, 1, 1, 6), task.Resume());
        Assert.True(task.Completed);
        Assert.Equal(Enumerable.Repeat((byte) 42, 7), task.Output.ToArray());
    }

    [Theory]
    [InlineData(new byte[] { 128, 4, 0 }, 2)] // Zero distance.
    [InlineData(new byte[] { 128, 4, 1 }, 2)] // Reference before output begins.
    [InlineData(new byte[] { 64, 1, 0, 1 }, 2)] // Zero-length copy.
    [InlineData(new byte[] { 64, 1, 8, 1 }, 2)] // Copy exceeds the remaining destination.
    [InlineData(new byte[] { 0 }, 1)] // Truncated literal.
    [InlineData(new byte[] { 64, 1, 4 }, 2)] // Truncated reference.
    public void InvalidBoundedStreamsFailExplicitly(byte[] compressed, int size)
    {
        Assert.Throws<InvalidDataException>(() => new X2GraphicsDecodeTask(compressed, size).Resume());
    }

    [Fact]
    public void PausedTaskRestoresItsPartialGroupAndOutputIndependentlyOfCallerBuffers()
    {
        byte[] bytes = [64, 42, 8, 1, 99];
        var task = new X2GraphicsDecodeTask(bytes, 4);
        bytes[1] = 0;
        task.Resume();
        Assert.Equal(X2GraphicsYieldPoint.AfterBackReference, task.Boundary);
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(task);
        stream.Position = 0;
        var restored = (X2GraphicsDecodeTask) serializer.ReadObject();
        Assert.Equal(task.Output.ToArray(), restored.Output.ToArray());
        Assert.Equal(task.Resume(), restored.Resume());
        Assert.True(restored.Completed);
        Assert.Equal(new byte[] { 42, 42, 42, 99 }, restored.Output.ToArray());
    }

    [SourceRomFact]
    public void OriginalResource19MatchesAll64IndependentlyObservedYieldBoundaries()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        if (rom.Length % 0x8000 == 512)
            rom = rom[512..];
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(rom)));
        string directory = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2");
        string fixture = File.ReadAllText(Path.Combine(directory, "graphics-resource-19-yields-gap.csv")).Replace("\r\n", "\n");
        using var metadata = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, "x2-graphics-scheduler-source.json")));
        Assert.Equal(metadata.RootElement.GetProperty("yield_fixture_sha256").GetString(), Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(fixture))));
        int offset = ((0x1DC7C9 & 0x7F0000) >> 1) | (0x1DC7C9 & 0x7FFF);
        var task = new X2GraphicsDecodeTask(rom.AsSpan(offset, 4096), 352);
        int checkpoints = 0;
        foreach (string line in fixture.Split('\n', StringSplitOptions.RemoveEmptyEntries).Skip(1))
        {
            int[] row = line.Split(',').Select(int.Parse).ToArray();
            Assert.False(task.Completed);
            Assert.Equal(checkpoints++, row[0]);
            Assert.Equal(row[1], task.RemainingBytes);
            Assert.Equal(row[2], task.ConsumedBytes);
            // Suspended states must preserve even empty consecutive checkpoints.
            using var stream = new MemoryStream();
            using var serializer = new BinarySerializer(stream);
            serializer.WriteObject(task);
            stream.Position = 0;
            task = (X2GraphicsDecodeTask) serializer.ReadObject();
            task.Resume();
        }
        Assert.Equal(64, checkpoints);
        Assert.True(task.Completed);
        Assert.Equal(352, task.ProducedBytes);
        Assert.Equal(metadata.RootElement.GetProperty("original_output_sha256").GetString(),
            Convert.ToHexString(SHA256.HashData(task.Output)));
    }

    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the documented X2 USA ROM to check native yield boundaries.";
        }
    }
}
