using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Engine.Entities.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class AclandaSpriteFramesTests
{
    [Fact]
    public void NativeSheetAndAllAssemblyOriginsMatchTheValidatedExtractionPacket()
    {
        using var metadata = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures", "X2", "aclanda-sprite-source.json")));
        var root = metadata.RootElement;
        var assembly = typeof(Aclanda).Assembly;
        string name = assembly.GetManifestResourceNames().Single(name => name.EndsWith("Assets.Sprites.Enemies.X2.aclanda-native.png"));
        using var stream = assembly.GetManifestResourceStream(name)!;
        Assert.Equal(root.GetProperty("sprite_sheet_sha256").GetString(), Convert.ToHexString(SHA256.HashData(stream)));
        var frames = root.GetProperty("frames").EnumerateArray().ToArray();
        Assert.Equal(48, frames.Length);
        Assert.Equal(48, AclandaSpriteFrames.Frames.Length);
        for (int index = 0; index < frames.Length; index++)
        {
            var frame = frames[index];
            Assert.Equal((frame.GetProperty("left").GetInt32(), frame.GetProperty("top").GetInt32(),
                frame.GetProperty("width").GetInt32(), frame.GetProperty("height").GetInt32(),
                frame.GetProperty("origin")[0].GetInt32(), frame.GetProperty("origin")[1].GetInt32()), AclandaSpriteFrames.Frames[index]);
            Assert.Empty(frame.GetProperty("missing_tiles").EnumerateArray());
        }
    }
}
