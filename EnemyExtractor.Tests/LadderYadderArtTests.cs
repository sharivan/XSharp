using System.Text.Json;
using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

public sealed class LadderYadderArtTests
{
    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1"))) Skip = "Provide pinned X1 ROM.";
        }
    }
    [SourceFact]
    public void NineExistingAtlasFramesRegeneratePixelForPixelWithNativePaletteAndOrigins()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal("449A00631208FBCC8D58209E66D0D488674B7FB1", rom.Sha1);
        Assert.Contains(SpriteExtractor.ResourceContexts(rom)[0x6C], c => c.Level == 7 && c.PaletteIndex == 0x148);
        int record = rom.Profile.Graphics + 0x6C * 5;
        var raw = GraphicsDecoder.Decompress(rom.Data.ToArray(), rom.Offset(rom.Number(record + 2, 3)), rom.Number(record, 2), "x1").Bytes;
        var palette = GraphicsDecoder.Palette(SpriteExtractor.ReadPalette(rom, 0x148).Raw);
        var result = SpriteExtractor.ComposeSheet(SpriteExtractor.Frames(rom, 0x78).Frames, GraphicsDecoder.Tiles4Bpp(raw), palette);
        Assert.Equal(9, result.Frames.Count); Assert.All(result.Frames, f => Assert.Empty(f.MissingTiles));
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures/LadderYadder");
        var atlas = AtlasFixture.ReadUnfilteredRgba(Path.Combine(root, "LadderYadder.png"));
        Assert.Equal(result.Canvas.Width, atlas.Width);
        Assert.Equal(result.Canvas.Height, atlas.Height);
        Assert.Equal(result.Canvas.Pixels, atlas.Pixels);
        using var metadata = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "LadderYadder.json")));
        foreach (var frame in result.Frames)
        {
            var f = metadata.RootElement.GetProperty("Frames")[frame.Index];
            Assert.Equal(new[] { frame.Left, frame.Top, frame.Width, frame.Height, frame.Origin[0], frame.Origin[1] },
                new[] { "Left", "Top", "Width", "Height", "OriginX", "OriginY" }.Select(key => f.GetProperty(key).GetInt32()));
        }
    }
}
