using System.Buffers.Binary;
using System.Text.Json;
using XSharp.Engine.Players;
using Xunit;

namespace XSharp.Tests;

public sealed class X1CapsulePresentationTests
{
    private static string Asset(string name) => Path.Combine(AppContext.BaseDirectory, "Fixtures/Capsules", name);
    [Theory]
    [InlineData("ArmorCapsuleBodyX1", 0x26, 14)]
    [InlineData("ArmorCapsuleHologramX1", 0x9A, 11)]
    [InlineData("ArmorCapsuleHadoukenHologramX1", 0xAC, 11)]
    [InlineData("ArmorCapsuleCrystalX1", 0xA3, 4)]
    public void NativeAtlasesHaveResolvedFramesWithinTheirPngAndPassPrecacheValidation(string name, int assembly, int count)
    {
        var atlas = JsonSerializer.Deserialize<CapsuleAtlasMetadata>(File.ReadAllText(Asset(name + ".json")))!;
        Assert.Equal(assembly, atlas.SpriteAssembly);
        Assert.Equal(count, atlas.Frames.Length);
        if (assembly == 0x26) X1CapsulePresentation.ValidateBody(atlas);
        else CapsuleAtlasPresentation.Validate(atlas, assembly, count, "X1");
        byte[] png = File.ReadAllBytes(Asset(name + ".png"));
        Assert.Equal(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }, png[..8]);
        int width = BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(16, 4));
        int height = BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(20, 4));
        foreach (var frame in atlas.Frames)
        {
            Assert.InRange(frame.Left + frame.Width, 1, width);
            Assert.InRange(frame.Top + frame.Height, 1, height);
            Assert.Empty(frame.MissingTiles);
        }
        atlas.Game = "X3";
        Assert.Throws<InvalidDataException>(() => X1CapsulePresentation.ValidateBody(atlas));
        atlas.Game = "X1"; atlas.Frames[0].MissingTiles = [64];
        Assert.Throws<InvalidDataException>(() => CapsuleAtlasPresentation.Validate(atlas, assembly, count, "X1"));
    }

    [Fact]
    public void CrystalUsesTheNativeWhiteObjZeroBankRatherThanTheHologramPalette()
    {
        using var atlas = JsonDocument.Parse(File.ReadAllText(Asset("ArmorCapsuleCrystalX1.json")));
        var recipe = atlas.RootElement.GetProperty("Source");
        Assert.Equal(0xA0, recipe.GetProperty("PaletteResource").GetInt32());
        Assert.Equal(0x16, recipe.GetProperty("GraphicsRequest").GetInt32());
        Assert.Equal(8, recipe.GetProperty("TileOffset").GetInt32());
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Armor/x1-capsule-player-source.json")));
        byte[] colors = Convert.FromHexString(source.RootElement.GetProperty("source").EnumerateArray()
            .Single(s => s.GetProperty("address").GetString() == "85B7E0").GetProperty("bytes").GetString()!);
        var palette = atlas.RootElement.GetProperty("Palette");
        for (int i = 0; i < 16; i++)
        {
            int word = colors[i * 2] | colors[i * 2 + 1] << 8;
            for (int channel = 0; channel < 3; channel++)
            {
                int component = word >> (channel * 5) & 31;
                Assert.Equal(component * 8 + component / 4, palette[i][channel].GetInt32());
            }
            Assert.Equal(i == 0 ? 0 : 255, palette[i][3].GetInt32());
        }
    }

    [Fact]
    public void SourceBodyAnimationNeverReferencesOutsideItsFourteenFrames()
    {
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,
            "Fixtures/Armor/x1-capsule-world-source.json")));
        var animations = source.RootElement.GetProperty("animations").EnumerateArray().ToArray();
        Assert.Equal(3, animations.Length);
        Assert.Equal(new[] { 0, 6, 0 }, animations.Select(a => a.GetProperty("loop").GetInt32()));
        foreach (var animation in animations)
        foreach (var entry in animation.GetProperty("entries").EnumerateArray())
            Assert.InRange(entry.GetProperty("image").GetInt32(), 0, 13);
    }
}
