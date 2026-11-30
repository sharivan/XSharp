using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Entities.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class ScriverSpriteFramesTests
{
    [Fact]
    public void NativeSheetAndAllAssemblyOriginsMatchTheValidatedExtractionPacket()
    {
        using var metadata = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures", "X2", "scriver-sprite-source.json")));
        var root = metadata.RootElement;
        var assembly = typeof(Scriver).Assembly;
        string name = assembly.GetManifestResourceNames().Single(name => name.EndsWith("Assets.Sprites.Enemies.X2.scriver-native.png"));
        using var stream = assembly.GetManifestResourceStream(name)!;
        Assert.Equal(root.GetProperty("sprite_sheet_sha256").GetString(), Convert.ToHexString(SHA256.HashData(stream)));
        var frames = root.GetProperty("frames").EnumerateArray().ToArray();
        Assert.Equal(20, frames.Length);
        Assert.Equal(20, ScriverSpriteFrames.Frames.Length);
        for (int index = 0; index < frames.Length; index++)
        {
            var frame = frames[index];
            var expected = ScriverSpriteFrames.Frames[index];
            Assert.Equal((frame.GetProperty("left").GetInt32(), frame.GetProperty("top").GetInt32(),
                frame.GetProperty("width").GetInt32(), frame.GetProperty("height").GetInt32(),
                frame.GetProperty("origin")[0].GetInt32(), frame.GetProperty("origin")[1].GetInt32()), expected);
            Assert.Empty(frame.GetProperty("missing_tiles").EnumerateArray());
        }
    }
}
