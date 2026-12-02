using System.IO.Compression;
using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Parity;
using XSharp.Gameplay.X2;
using XSharp.Serialization;
using Xunit;

namespace XSharp.Tests;

public sealed class X2CameraBoundsTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RecordedStagBoundaryTransitionsMatchEveryNativeLogicUpdate(bool restoreBeforeCrossing)
    {
        using var file = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "stag-camera-bounds.json.gz"));
        using var provenance = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures", "X2", "stag-camera-bounds-source.json")));
        Assert.Equal(provenance.RootElement.GetProperty("sha256").GetString(), Convert.ToHexString(SHA256.HashData(file)));
        file.Position = 0;
        using var stream = new GZipStream(file, CompressionMode.Decompress);
        using var document = JsonDocument.Parse(stream);
        var rows = document.RootElement.GetProperty("rows");
        Assert.Equal(provenance.RootElement.GetProperty("states").GetInt32(), rows.GetArrayLength());
        var memory = new byte[X2SceneMemory.BytesPerFrame];
        Convert.FromHexString(document.RootElement.GetProperty("initial_camera_hex").GetString()!).CopyTo(memory, 0x1E58);
        var control = new X2CameraBoundsControl();
        control.ImportInitialState(memory);
        Assert.Equal(Limits(rows[0], 8), control.Effective);
        for (int index = 1; index < rows.GetArrayLength(); index++)
        {
            if (restoreBeforeCrossing && index == 1272)
            {
                using var saved = new MemoryStream();
                using var serializer = new BinarySerializer(saved);
                serializer.WriteObject(control);
                saved.Position = 0;
                control = (X2CameraBoundsControl) serializer.ReadObject();
            }
            var previous = rows[index - 1];
            var row = rows[index];
            if (row[1].GetInt32() != previous[1].GetInt32())
            {
                // Independent native camera/player coordinates isolate the boundary
                // model. Hosted replay must obtain these from its own controllers.
                control.Request(Limits(previous, 12));
                control.CompleteUpdate(row[2].GetInt32(), row[3].GetInt32(), row[4].GetInt32(), row[5].GetInt32(),
                    row[6].GetInt32(), row[7].GetInt32());
            }
            Assert.True(Limits(row, 8) == control.Effective,
                $"Stag {row[0].GetInt32()}: expected {Limits(row, 8)}, actual {control.Effective}");
        }
    }

    [Theory]
    [InlineData(0, -3, false)]
    [InlineData(0, -2, true)]
    [InlineData(0, -1, true)]
    [InlineData(0, 0, true)]
    [InlineData(0, 1, false)]
    [InlineData(0, 2, false)]
    [InlineData(1, -3, false)]
    [InlineData(1, -2, true)]
    [InlineData(1, -1, true)]
    [InlineData(1, 0, true)]
    [InlineData(1, 1, false)]
    [InlineData(1, 2, false)]
    [InlineData(2, -3, false)]
    [InlineData(2, -2, true)]
    [InlineData(2, -1, true)]
    [InlineData(2, 0, true)]
    [InlineData(2, 1, false)]
    [InlineData(2, 2, false)]
    [InlineData(3, -3, false)]
    [InlineData(3, -2, true)]
    [InlineData(3, -1, true)]
    [InlineData(3, 0, true)]
    [InlineData(3, 1, false)]
    [InlineData(3, 2, false)]
    public void NativeCarryMakesTheBoundaryReleaseWindowAsymmetric(int axis, int delta, bool releases)
    {
        var limits = new X2CameraLimits(100, 800, 100, 800);
        var requested = axis switch
        {
            0 => limits with { MinX = 0 },
            1 => limits with { MaxX = 1000 },
            2 => limits with { MinY = 0 },
            _ => limits with { MaxY = 1000 }
        };
        var control = new X2CameraBoundsControl();
        control.Initialize(limits, requested);
        int playerX = 400 + 128 + (axis < 2 ? delta : 0);
        int playerY = 400 + (axis == 2 ? 96 : 128) + (axis >= 2 ? delta : 0);
        control.CompleteUpdate(400, 400, playerX, playerY, playerX, playerY);
        int actual = axis switch
        {
            0 => control.Effective.MinX,
            1 => control.Effective.MaxX,
            2 => control.Effective.MinY,
            _ => control.Effective.MaxY
        };
        Assert.Equal(releases ? axis % 2 == 0 ? 0 : 1000 : axis % 2 == 0 ? 398 : 402, actual);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(8191)]
    [InlineData(8193)]
    public void NativeInitializationRejectsIncompleteRecords(int length)
    {
        Assert.Throws<ArgumentException>(() => new X2CameraBoundsControl().ImportInitialState(new byte[length]));
    }

    private static X2CameraLimits Limits(JsonElement row, int first)
    {
        return new(row[first].GetInt32(), row[first + 1].GetInt32(), row[first + 2].GetInt32(), row[first + 3].GetInt32());
    }
}
