using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using XSharp.Gameplay.X2;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2ObjectGraphicsTransferTaskTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void NativeQueueCaptureMatchesAll24UploadsAnd13Suspensions(bool restoreAtEverySuspension)
    {
        string directory = Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2");
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(directory, "x2-object-graphics-source.json")));
        var scripts = source.RootElement.GetProperty("resources").EnumerateArray().ToDictionary(
            row => row.GetProperty("resource").GetInt32(), row => Convert.FromHexString(row.GetProperty("transfer_script").GetString()!));
        string capture = File.ReadAllText(Path.Combine(directory, "object-graphics-load-gap.csv")).Replace("\r\n", "\n");
        Assert.Equal(source.RootElement.GetProperty("fixture_sha256").GetString(), Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(capture))));
        X2ObjectGraphicsTransferTask? task = null;
        X2ObjectGraphicsBatch batch = default;
        int index = 0, completed = 0, transfers = 0, totalBytes = 0, suspensions = 0;
        bool waiting = false;
        foreach (string line in capture.Split('\n', StringSplitOptions.RemoveEmptyEntries).Skip(1))
        {
            string[] row = line.Split(',');
            int resource = int.Parse(row[3]), budget = int.Parse(row[6]);
            switch (row[0])
            {
                case "begin":
                    Assert.Null(task);
                    task = new(scripts[resource], ushort.Parse(row[5]), ushort.Parse(row[4]));
                    batch = task.Resume((byte) budget);
                    index = 0;
                    break;
                case "queued":
                case "end":
                    Assert.NotNull(task);
                    Assert.False(waiting);
                    var native = new X2SpriteTileTransfer(byte.Parse(row[12]), ushort.Parse(row[13]), int.Parse(row[15]), ushort.Parse(row[14]));
                    Assert.True(index < batch.Transfers.Count, $"Unexpected upload at native frame {row[1]}.");
                    Assert.Equal(native, batch.Transfers[index++]);
                    transfers++;
                    totalBytes += native.ByteCount;
                    if (row[0] == "end")
                    {
                        Assert.Equal(X2ObjectGraphicsYield.Completed, batch.Boundary);
                        Assert.Equal(budget, batch.UsedUnits);
                        Assert.Equal(index, batch.Transfers.Count);
                        Assert.True(task.Completed);
                        completed++;
                        task = null;
                    }
                    break;
                case "yield" when task != null:
                    int caller = int.Parse(row[11]);
                    Assert.True(caller is 0xAE5A or 0xAE6C);
                    Assert.False(waiting);
                    Assert.Equal(index, batch.Transfers.Count);
                    Assert.Equal(caller == 0xAE5A ? X2ObjectGraphicsYield.UploadBudget : X2ObjectGraphicsYield.ScriptMarker, batch.Boundary);
                    Assert.Equal(budget, batch.UsedUnits);
                    waiting = true;
                    suspensions++;
                    if (restoreAtEverySuspension)
                    {
                        using var stream = new MemoryStream();
                        using var serializer = new BinarySerializer(stream);
                        serializer.WriteObject(task);
                        stream.Position = 0;
                        task = (X2ObjectGraphicsTransferTask) serializer.ReadObject();
                    }
                    break;
                case "resume" when task != null:
                    Assert.True(waiting);
                    waiting = false;
                    // The shared budget is an explicit component input; CPU/DMA cadence is not inferred here.
                    batch = task.Resume((byte) budget);
                    index = 0;
                    break;
            }
        }
        Assert.Null(task);
        Assert.False(waiting);
        Assert.Equal(12, completed);
        Assert.Equal(24, transfers);
        Assert.Equal(13, suspensions);
        Assert.Equal(source.RootElement.GetProperty("transfer_bytes").GetInt32(), totalBytes);
    }

    [Fact]
    public void ExplicitMarkerYieldsEvenWithAnEmptySharedQueue()
    {
        var task = new X2ObjectGraphicsTransferTask([4, 0, 255, 2, 129], 0x1234, 0x1067);
        var first = task.Resume(0);
        Assert.Equal(X2ObjectGraphicsYield.ScriptMarker, first.Boundary);
        Assert.Equal(2, first.UsedUnits);
        Assert.Equal(new X2SpriteTileTransfer(128, 0x1067, 0x7F1234, 64), Assert.Single(first.Transfers));
        Assert.False(task.Completed);
        var last = task.Resume(0);
        Assert.Equal(X2ObjectGraphicsYield.Completed, last.Boundary);
        Assert.Equal(new X2SpriteTileTransfer(128, 0x1167, 0x7F1274, 32), Assert.Single(last.Transfers));
        Assert.Equal(96, task.ConsumedBytes);
        Assert.Equal(6, task.TilePage);
        Assert.Equal(1, task.PaletteBank);
    }

    [Fact]
    public void NativeBudgetChecksBeforeAnEntryAndCanOvershootTheLimit()
    {
        var task = new X2ObjectGraphicsTransferTask([64, 0, 4, 128], 0, 0x1000);
        var full = task.Resume(64);
        Assert.Equal(X2ObjectGraphicsYield.UploadBudget, full.Boundary);
        Assert.Empty(full.Transfers);
        Assert.Equal(0, task.ConsumedBytes);
        var first = task.Resume(63);
        Assert.Equal(95, first.UsedUnits);
        Assert.Single(first.Transfers);
        Assert.Equal(X2ObjectGraphicsYield.UploadBudget, first.Boundary);
        var last = task.Resume(0);
        Assert.Equal(X2ObjectGraphicsYield.Completed, last.Boundary);
        Assert.Equal(0x7F0400, Assert.Single(last.Transfers).SourceAddress);
    }

    [Fact]
    public void BudgetIsCheckedBeforeAMarkerAndMarkerWaitRetainsItsOwnLoop()
    {
        var task = new X2ObjectGraphicsTransferTask([64, 0, 255, 2, 128], 0, 0x1000);
        Assert.Equal(X2ObjectGraphicsYield.UploadBudget, task.Resume(32).Boundary);
        Assert.Equal(X2ObjectGraphicsYield.ScriptMarker, task.Resume(0).Boundary);
        // AE6A..AE72 suspends again without consuming the marker when other work fills the queue.
        var wait = task.Resume(64);
        Assert.Equal(X2ObjectGraphicsYield.ScriptMarker, wait.Boundary);
        Assert.Empty(wait.Transfers);
        Assert.Equal(X2ObjectGraphicsYield.Completed, task.Resume(0).Boundary);
    }

    [Fact]
    public void LastEntryCompletesDespiteAFullResultingBudget()
    {
        var task = new X2ObjectGraphicsTransferTask([64, 128], 0, 0);
        var result = task.Resume(63);
        Assert.Equal(X2ObjectGraphicsYield.Completed, result.Boundary);
        Assert.Equal(95, result.UsedUnits);
        Assert.Throws<InvalidOperationException>(() => task.Resume(0));
    }

    [Fact]
    public void AddressArithmeticRetainsNativeByteAndWordWrapping()
    {
        var task = new X2ObjectGraphicsTransferTask([3, 127, 3, 129], 0xFFF0, 0xFFFA);
        var result = task.Resume(0);
        Assert.Equal(2, result.UsedUnits); // Each odd size is individually shifted right.
        Assert.Collection(result.Transfers,
            item => Assert.Equal(new X2SpriteTileTransfer(128, 0x7EFA, 0x7FFFF0, 48), item),
            item => Assert.Equal(new X2SpriteTileTransfer(128, 0x00FA, 0x7F0020, 48), item));
    }

    [Theory]
    [InlineData(new byte[] { })]
    [InlineData(new byte[] { 255 })]
    [InlineData(new byte[] { 255, 255, 128 })]
    [InlineData(new byte[] { 255, 0, 128 })]
    [InlineData(new byte[] { 1 })]
    [InlineData(new byte[] { 0, 128 })]
    [InlineData(new byte[] { 1, 0 })]
    [InlineData(new byte[] { 1, 128, 0 })]
    public void MalformedScriptsFailBeforePartialExecution(byte[] script)
    {
        Assert.Throws<InvalidDataException>(() => new X2ObjectGraphicsTransferTask(script, 0, 0));
    }

    [Fact]
    public void EmptyScriptAndSuppressedDestinationDoNotQueueTransfers()
    {
        Assert.True(new X2ObjectGraphicsTransferTask([0], 0, 0).Completed);
        var suppressed = new X2ObjectGraphicsTransferTask([4, 128], 0, 0x8000);
        Assert.True(suppressed.Completed);
        Assert.Equal(0, suppressed.ConsumedBytes);
        Assert.Equal(0, suppressed.TilePage);
        Assert.Equal(8, suppressed.PaletteBank);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void SnapshotPreservesBudgetAndMarkerSuspension(int suspension)
    {
        byte[] script = [64, 0, 255, 4, 128];
        var task = new X2ObjectGraphicsTransferTask(script, 0xFFF0, 0x1000);
        task.Resume(32);
        if (suspension >= 1)
            task.Resume(0);
        if (suspension >= 2)
            task.Resume(64);
        script[0] = 1; // The task owns its script.
        using var stream = new MemoryStream();
        using var serializer = new BinarySerializer(stream);
        serializer.WriteObject(task);
        stream.Position = 0;
        var restored = (X2ObjectGraphicsTransferTask) serializer.ReadObject();
        while (!task.Completed)
        {
            var original = task.Resume(0);
            var replay = restored.Resume(0);
            Assert.Equal(original.Boundary, replay.Boundary);
            Assert.Equal(original.UsedUnits, replay.UsedUnits);
            Assert.Equal(original.Transfers, replay.Transfers);
        }
        Assert.True(restored.Completed);
        Assert.Equal(task.ConsumedBytes, restored.ConsumedBytes);
    }
}
