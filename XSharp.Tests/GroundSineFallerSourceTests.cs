using System.Security.Cryptography;
using System.Text.Json;
using XSharp.Enemies.X1;
using XSharp.Tools.Enemies;
using Xunit;

namespace XSharp.Tests;

public sealed class GroundSineFallerSourceTests
{
    private sealed class SourceRomFactAttribute : FactAttribute
    {
        public SourceRomFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")))
                Skip = "Set XSHARP_TEST_ROM_X1 to the pinned source.";
        }
    }
    [SourceRomFact]
    public void NativeGroundOverrideCodePaletteAndAllAnimationBytesMatchTheSource()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        using var source = JsonDocument.Parse(File.ReadAllText(Path.Combine(AppContext.BaseDirectory, "Fixtures/Enemies/ground-sine-faller-source.json")));
        Assert.Equal(source.RootElement.GetProperty("romSha1").GetString(), rom.Sha1);
        foreach (var span in source.RootElement.GetProperty("spans").EnumerateArray())
            Assert.Equal(span.GetProperty("sha256").GetString(), Convert.ToHexString(SHA256.HashData(rom.Read(
                Convert.ToInt32(span.GetProperty("address").GetString(), 16), span.GetProperty("length").GetInt32()))));
        foreach (var segment in GroundSineFaller.Data.Art.OriginalAnimation.Segments)
            Assert.Equal(rom.Read(segment.Address, segment.Bytes.Length), segment.Bytes);
        var terrain = rom.Read(0x86C8DA, 5);
        Assert.Equal(new X1TerrainCollider(unchecked((sbyte) terrain[0]), unchecked((sbyte) terrain[1]), terrain[2], terrain[3], terrain[4]),
            GroundSineFaller.TerrainCollider);
        Assert.Equal(25, SpriteExtractor.Frames(rom, 0x13).Frames.Count);
        var colors = GraphicsDecoder.Palette(SpriteExtractor.ReadPalette(rom, 0xC6).Raw);
        for (int i = 0; i < colors.Length; i++)
            Assert.Equal(new[] { (int) colors[i].R, colors[i].G, colors[i].B, i == 0 ? 0 : 255 }, GroundSineFaller.Data.Art.Palette[i]);
        Assert.Contains(SpriteExtractor.ResourceContexts(rom)[0x11], context => context.Level == 1 && context.LoadSet == 0 && context.PaletteIndex == 0xC6);
        Assert.True(GroundSineFaller.Data.HasNativeAnimation);
        Assert.False(new GroundSineFaller().UsesGenericController);
    }
}
