using System.Text.Json;
using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

public sealed class DrimoleWArtTests
{
    private sealed class SourceFactAttribute : FactAttribute
    {
        public SourceFactAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
                Skip = "Set XSHARP_TEST_ROM_X3 to the supported local X3 USA ROM.";
        }
    }

    [SourceFact]
    public void ExistingAtlasMatchesAllPartsOriginsAndPaletteInTunnelRhino()
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures/DrimoleW");
        var atlas = AtlasFixture.ReadUnfilteredRgba(Path.Combine(root, "DrimoleW.png"));
        using var metadata = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "DrimoleW.json")));
        var data = metadata.RootElement;
        Assert.Equal(rom.Sha1, data.GetProperty("RomSha1").GetString());

        // $06:E2C5 selects assembly 15 and graphics 03. Load set 1 binds its palette.
        int graphics = rom.Number(0x06E2C6);
        var context = Assert.Single(SpriteExtractor.ResourceContexts(rom)[graphics],
            c => c.Level == 7 && c.LoadSet == 1);
        Assert.Equal(0x1E, context.PaletteIndex);
        var palette = GraphicsDecoder.Palette(SpriteExtractor.ReadPalette(rom, context.PaletteIndex).Raw);
        Assert.Equal(palette, data.GetProperty("Palette").EnumerateArray()
            .Select(p => new Rgba(p[0].GetByte(), p[1].GetByte(), p[2].GetByte(), p[3].GetByte())));
        int record = rom.Profile.Graphics + graphics * 5;
        var raw = GraphicsDecoder.Decompress(rom.Data.ToArray(), rom.Offset(rom.Number(record + 2, 3)),
            rom.Number(record + 5, 2), "x3").Bytes;
        var tiles = GraphicsDecoder.Tiles4Bpp(raw);
        var frames = SpriteExtractor.Frames(rom, rom.Number(0x06E2C5)).Frames;
        Assert.Equal(24, frames.Count);
        Assert.Equal(frames.Count, data.GetProperty("Frames").GetArrayLength());
        foreach (var frame in frames)
        {
            var crop = data.GetProperty("Frames")[frame.Index];
            int left = crop.GetProperty("Left").GetInt32(), top = crop.GetProperty("Top").GetInt32();
            int x0 = frame.Parts.Min(p => p.X), y0 = frame.Parts.Min(p => p.Y);
            int width = frame.Parts.Max(p => p.X + p.Size) - x0;
            int height = frame.Parts.Max(p => p.Y + p.Size) - y0;
            Assert.Equal(new[] { width, height, -x0, -y0 },
                new[] { "Width", "Height", "OriginX", "OriginY" }.Select(k => crop.GetProperty(k).GetInt32()));
            Assert.InRange(left, 0, atlas.Width - width);
            Assert.InRange(top, 0, atlas.Height - height);
            for (int y = 0; y < height; y++)
            for (int x = 0; x < width; x++)
            {
                int pos = ((top + y) * atlas.Width + left + x) * 4;
                var actual = new Rgba(atlas.Pixels[pos], atlas.Pixels[pos + 1], atlas.Pixels[pos + 2], atlas.Pixels[pos + 3]);
                var expected = Sample(frame, x + x0, y + y0);
                Assert.True(expected == actual, $"Frame {frame.Index} at ({x},{y}) expected {expected}, got {actual}.");
            }
        }

        Rgba Sample(SpriteFrame frame, int x, int y)
        {
            foreach (var part in frame.Parts)
            {
                int u = x - part.X, v = y - part.Y;
                if (u < 0 || u >= part.Size || v < 0 || v >= part.Size) continue;
                if ((part.Flags & 0x40) != 0) u = part.Size - 1 - u;
                if ((part.Flags & 0x80) != 0) v = part.Size - 1 - v;
                int color = tiles[part.Tile + u / 8 + 16 * (v / 8)][u % 8 + 8 * (v % 8)];
                if (color != 0) return palette[color];
            }
            return default;
        }
    }
}
