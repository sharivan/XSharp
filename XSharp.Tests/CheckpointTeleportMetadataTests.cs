using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.IO;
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

    [Theory]
    [InlineData(0, 0, false)]
    [InlineData(1, 0, true)]
    [InlineData(1, 0x40, false)]
    [InlineData(2, 0, true)]
    [InlineData(2, 0x40, false)]
    public void OnlyTheSelectedX2OrX3RecordSetsFacing(byte game, byte attribute, bool left)
    {
        using var core = new Probe();
        Assert.False(core.CheckpointFacesLeft);
        byte[] record = new byte[32];
        record[29] = 9;
        record[30] = attribute;
        record[31] = (byte)(attribute ^ 0x40);
        core.SelectRecord(record, game);
        Assert.Equal(left, core.CheckpointFacesLeft);
        if (game != 0) Assert.Equal(9, core.TeleportCollisionDelay);
        core.SetLevel(0, 0);
        Assert.False(core.CheckpointFacesLeft);
    }

    [Theory]
    [InlineData(OriginalGame.X2, "637079014421563283CDED6AEAA0604597B2E33C", 31)]
    [InlineData(OriginalGame.X3, "B226F7EC59283B05C1E276E2F433893F45027CAC", 32)]
    public void ImportedFacingRequiresTheMatchingRecordAndSource(OriginalGame game, string sourceSha1, int size)
    {
        var level = JsonSerializer.SerializeToElement(new { sourceSha1 });
        var other = JsonSerializer.SerializeToElement(new { sourceSha1 = "custom" });
        var record = new byte[size];
        record[^1] = 0x40;
        record[30] = 0;
        var point = JsonSerializer.SerializeToElement(new { nativeRecord = Convert.ToHexString(record) });
        Assert.True(JsonLevelLoader.ReadCheckpointFacesLeft(game, level, point));
        Assert.False(JsonLevelLoader.ReadCheckpointFacesLeft(game, other, point));
        Assert.False(JsonLevelLoader.ReadCheckpointFacesLeft(OriginalGame.X1, level, point));
        Assert.False(JsonLevelLoader.ReadCheckpointFacesLeft(game, level, other));
        record[30] = 0x40;
        Assert.False(JsonLevelLoader.ReadCheckpointFacesLeft(game, level,
            JsonSerializer.SerializeToElement(new { nativeRecord = Convert.ToHexString(record) })));
        foreach (string nativeRecord in new[] { new string('z', size * 2), new string('0', 2 * (size - 1)), new string('0', 2 * (size + 1)) })
            Assert.False(JsonLevelLoader.ReadCheckpointFacesLeft(game, level, JsonSerializer.SerializeToElement(new { nativeRecord })));
    }

    private sealed class Probe : MMXCore
    {
        public void SelectRecord(byte[] record, byte game = 0)
        {
            byte[] payload = new byte[0x20000];
            payload[65] = 0x40;
            record.CopyTo(payload, 128);
            LoadNewRom(new MemoryStream(payload));
            typeof(MMXCore).GetProperty(nameof(Type))!.SetValue(this, game);
            checkpointInfoTable.Add(new CheckPointInfo { telDwn = 64, byte1 = 65 });
            checkpointInfoTable.Add(new CheckPointInfo { telDwn = game == 0 ? 156u : 157u, byte1 = 158 });
            SetLevel(0, 1);
        }
    }
}
