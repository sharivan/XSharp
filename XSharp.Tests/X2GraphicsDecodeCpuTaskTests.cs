using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using XSharp.Gameplay.X2;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2GraphicsDecodeCpuTaskTests
{
    [Fact]
    public void LiteralGroupAndFinalLiteralUseTheirDistinctNativePaths()
    {
        var task = new X2GraphicsDecodeCpuTask([0, 1, 2, 3, 4, 5, 6, 7, 8, 0, 9], 9, 0x008000);
        Assert.Equal(768, task.IntrinsicMasterCycles);
        Assert.Equal(new X2GraphicsDecodeCpuStep(new(1, 8, 0, 0), 3760), task.Resume());
        Assert.Equal(X2GraphicsYieldPoint.BeforeGroup, task.Boundary);
        Assert.Equal(new X2GraphicsDecodeCpuStep(new(1, 1, 0, 0), 754), task.Resume());
        Assert.True(task.Completed);
        Assert.Equal(5282, task.IntrinsicMasterCycles);
        Assert.Equal(Enumerable.Range(1, 9).Select(value => (byte) value), task.Output.ToArray());
        Assert.Throws<InvalidOperationException>(() => task.Resume());
    }

    [Fact]
    public void EighthTokenCopyRetainsTheSeparateEmptyCheckpointCost()
    {
        var task = new X2GraphicsDecodeCpuTask([1, 1, 2, 3, 4, 5, 6, 7, 8, 1, 0, 99], 10, 0x008000);
        Assert.Equal(new X2GraphicsDecodeCpuStep(new(1, 7, 1, 2), 4726), task.Resume());
        Assert.Equal(X2GraphicsYieldPoint.AfterBackReference, task.Boundary);
        Assert.Equal(new X2GraphicsDecodeCpuStep(new(0, 0, 0, 0), 382), task.Resume());
        Assert.Equal(X2GraphicsYieldPoint.BeforeGroup, task.Boundary);
        Assert.Equal(754, task.Resume().IntrinsicMasterCycles);
        Assert.True(task.Completed);
    }

    [Fact]
    public void FinalCopyHasNoPostCopyCheckpointAndValidationBranchChangesItsCost()
    {
        var ordinary = new X2GraphicsDecodeCpuTask([64, 42, 24, 1], 7, 0x008000);
        var matchingWord = new X2GraphicsDecodeCpuTask([64, 42, 24, 1], 7, 0x008000, validationWord: 7);
        Assert.Equal(new X2GraphicsDecodeCpuStep(new(1, 1, 1, 6), 2870), ordinary.Resume());
        Assert.Equal(2862, matchingWord.Resume().IntrinsicMasterCycles);
        Assert.True(ordinary.Completed);
        Assert.True(matchingWord.Completed);
        Assert.Equal(ordinary.Output.ToArray(), matchingWord.Output.ToArray());
    }

    [Theory]
    [InlineData(0x1DFFFD, 754)]
    [InlineData(0x1DFFFE, 810)]
    [InlineData(0x1DFFFF, 810)]
    public void SourceIncrementBankCrossingChargesTheNativeLoRomWrapPath(int source, int expectedCycles)
    {
        var task = new X2GraphicsDecodeCpuTask([0, 42], 1, source);
        Assert.Equal(expectedCycles, task.Resume().IntrinsicMasterCycles);
        Assert.True(task.Completed);
    }

    [Fact]
    public void CopySourceBankCrossingIncludesIncrementAfterItsLastEncodedByte()
    {
        var task = new X2GraphicsDecodeCpuTask([64, 42, 24, 1], 7, 0x1DFFFC);
        Assert.Equal(2926, task.Resume().IntrinsicMasterCycles);
        Assert.Equal(Enumerable.Repeat((byte) 42, 7), task.Output.ToArray());
    }

    [Fact]
    public void ReturningFromSchedulerDoesNotRepeatTheAlreadyExecutedCheckpointPoll()
    {
        var uninterrupted = new X2GraphicsDecodeCpuTask([0, 42], 1, 0x008000);
        var resumed = new X2GraphicsDecodeCpuTask([0, 42], 1, 0x008000);
        Assert.Equal(754, uninterrupted.Resume().IntrinsicMasterCycles);
        Assert.Equal(684, resumed.Resume(returningFromScheduler: true).IntrinsicMasterCycles);
        Assert.Equal(70, uninterrupted.IntrinsicMasterCycles - resumed.IntrinsicMasterCycles);
        Assert.Equal(uninterrupted.Output.ToArray(), resumed.Output.ToArray());
    }

    [Theory]
    [InlineData(0, 0x008000, 0)]
    [InlineData(0x8001, 0x008000, 0)]
    [InlineData(2, 0x008000, 0x7FFF)]
    [InlineData(1, 0x808000, 0)]
    [InlineData(1, 0x408000, 0)]
    [InlineData(1, 0x007FFF, 0)]
    public void UnsupportedCpuContextsAreRejectedBeforeExecution(int size, int source, ushort destination)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new X2GraphicsDecodeCpuTask([0, 42], size, source, destination));
    }

    [Fact]
    public void SnapshotsPreservePartialGroupsDataAndAccumulatedCpuWork()
    {
        var task = new X2GraphicsDecodeCpuTask([1, 1, 2, 3, 4, 5, 6, 7, 8, 1, 0, 99], 10, 0x00FFFF);
        while (!task.Completed)
        {
            task.Resume();
            using var stream = new MemoryStream();
            using var serializer = new BinarySerializer(stream);
            serializer.WriteObject(task);
            stream.Position = 0;
            var restored = (X2GraphicsDecodeCpuTask) serializer.ReadObject();
            Assert.Equal(task.IntrinsicMasterCycles, restored.IntrinsicMasterCycles);
            Assert.Equal(task.Output.ToArray(), restored.Output.ToArray());
            if (!task.Completed)
            {
                Assert.Equal(task.Resume(), restored.Resume());
                Assert.Equal(task.IntrinsicMasterCycles, restored.IntrinsicMasterCycles);
                Assert.Equal(task.Output.ToArray(), restored.Output.ToArray());
            }
            task = restored;
        }
    }

    [SourceRomFact]
    public void BothOriginalRequestsMatchAll128IndependentlyExecutedCpuPaths()
    {
        byte[] rom = File.ReadAllBytes(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")!);
        if (rom.Length % 0x8000 == 512)
            rom = rom[512..];
        Assert.Equal("637079014421563283CDED6AEAA0604597B2E33C", Convert.ToHexString(SHA1.HashData(rom)));
        string directory = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2");
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, "x2-graphics-decode-cpu-source.json")));
        foreach (var startup in source.RootElement.GetProperty("startup").EnumerateArray())
            Assert.Equal(X2GraphicsDecodeCpuTask.StartupMasterCycles, startup.GetProperty("cpu_master_cycles").GetInt32());
        string fixture = File.ReadAllText(Path.Combine(directory, "graphics-decode-cpu-gap.csv")).Replace("\r\n", "\n");
        Assert.Equal(source.RootElement.GetProperty("fixture_sha256").GetString(), Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(fixture))));
        X2GraphicsDecodeCpuTask? task = null;
        int request = -1, checkpoints = 0, resumed = 0;
        long expectedCycles = 0;
        foreach (string line in fixture.Split('\n', StringSplitOptions.RemoveEmptyEntries).Skip(1))
        {
            int[] row = line.Split(',').Select(int.Parse).ToArray();
            if (request != row[0])
            {
                if (task != null)
                    Assert.True(task.Completed);
                request = row[0];
                checkpoints = 0;
                task = new(rom.AsSpan(0xEC7C9, 4096), 352, 0x1DC7C9);
                expectedCycles = X2GraphicsDecodeCpuTask.StartupMasterCycles;
            }
            Assert.Equal(checkpoints++, row[1]);
            using var stream = new MemoryStream();
            using var serializer = new BinarySerializer(stream);
            serializer.WriteObject(task!);
            stream.Position = 0;
            task = (X2GraphicsDecodeCpuTask) serializer.ReadObject();
            bool fromScheduler = row[2] != 0;
            if (fromScheduler)
                resumed++;
            var step = task.Resume(fromScheduler);
            Assert.Equal(row[3], task.RemainingBytes);
            Assert.Equal(row[4], task.ConsumedBytes);
            Assert.Equal(row[5], step.IntrinsicMasterCycles);
            expectedCycles += row[5];
            Assert.Equal(expectedCycles, task.IntrinsicMasterCycles);
            Assert.True(row[6] >= step.IntrinsicMasterCycles); // Refresh/NMI are separate hardware work, not a fitted constant.
        }
        Assert.Equal(1, request);
        Assert.Equal(64, checkpoints);
        Assert.Equal(1, resumed);
        Assert.True(task!.Completed);
        Assert.Equal("E6B86AADCF70D1B83A65C311C3AAF4815D98EA14978A671B045EC0BCC125BEB3",
            Convert.ToHexString(SHA256.HashData(task.Output)));
    }

    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X2")))
                Skip = "Set XSHARP_TEST_ROM_X2 to the pinned X2 USA ROM to compare original CPU execution paths.";
        }
    }
}
