using System.Text.Json;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.Tests;

public sealed class DopplerBackgroundControls
{
    [Fact]
    public void TheLegacyReaderUsesAllOrNoneOfTheCheckpointPrograms()
    {
        var metadata = JsonSerializer.SerializeToElement(new { sourceSha1 = "B226F7EC59283B05C1E276E2F433893F45027CAC" });
        var other = JsonSerializer.SerializeToElement(new { sourceSha1 = new string('0', 40) });
        var empty = JsonSerializer.SerializeToElement(Array.Empty<object>());
        string? GetModes(params byte[] modes) =>
            LevelEntityLoader.X3CheckpointModes(metadata,
                JsonSerializer.SerializeToElement(modes.Select(v => new { nativeRecord = new string('0', 62) + v.ToString("X2") })), empty);
        Assert.Equal("HalfX", GetModes(14));
        Assert.Equal("Half,Full,Hold,HalfX,HalfY", GetModes(2, 4, 12, 14, 16));
        Assert.Null(GetModes(2));
        Assert.Null(GetModes(14, 1));
        Assert.Null(GetModes());
        var points = JsonSerializer.SerializeToElement(new[] { new { nativeRecord = new string('0', 62) + "0E" } });
        Assert.Null(LevelEntityLoader.X3CheckpointModes(other, points, empty));
        foreach (string name in new[] { "env_background_follow", "env_background_scroll" })
        {
            var authored = JsonSerializer.SerializeToElement(new[] { new { ClassName = name } });
            Assert.Null(LevelEntityLoader.X3CheckpointModes(metadata, points, authored));
        }
        foreach (string broken in new[] { "0E", new string('0', 61) + "Z0E" })
            Assert.Null(LevelEntityLoader.X3CheckpointModes(metadata,
                JsonSerializer.SerializeToElement(new[] { new { nativeRecord = broken } }), empty));
    }
}
