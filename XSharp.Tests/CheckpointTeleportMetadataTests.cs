using System.Text.Json;
using XSharp.MegaEDX;
using Xunit;

namespace XSharp.Tests;

public sealed class CheckpointTeleportMetadataTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(6)]
    [InlineData(7)]
    public void MegaEdxReadsTheTeleportCounterFromTheSelectedCheckpoint(int level)
    {
        using var data = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X1", "checkpoint-spawn.json")));
        var stage = data.RootElement.GetProperty("stages").EnumerateArray().Single(s => s.GetProperty("level").GetInt32() == level);
        byte[] record = Convert.FromHexString(stage.GetProperty("checkpoint_bytes").GetString()!);
        using var core = new Probe();
        Assert.Equal((byte) 0, core.TeleportCollisionDelay);
        core.SelectRecord(record);
        Assert.Equal((byte) stage.GetProperty("delay").GetInt32(), core.TeleportCollisionDelay);
        core.SetLevel((ushort) level, 0);
        Assert.Equal((byte) 0, core.TeleportCollisionDelay);
    }

    private sealed class Probe : MMXCore
    {
        public void SelectRecord(byte[] record)
        {
            byte[] payload = new byte[0x20000];
            record.CopyTo(payload, 128);
            LoadNewRom(new MemoryStream(payload));
            checkpointInfoTable.Add(new CheckPointInfo { telDwn = 64 });
            checkpointInfoTable.Add(new CheckPointInfo { telDwn = 128 + 28 });
            SetLevel(0, 1);
        }
    }
}
