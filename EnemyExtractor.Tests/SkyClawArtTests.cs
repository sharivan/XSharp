using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

public sealed class SkyClawArtTests
{
    private sealed class SourceTheoryAttribute : TheoryAttribute
    {
        public SourceTheoryAttribute()
        {
            if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1"))) Skip = "Provide pinned X1 ROM.";
        }
    }
    [SourceTheory]
    [InlineData(0x80,0x78,"SkyClaw",15)]
    [InlineData(0x25,0x22,"SkyClawBlast",10)]
    public void BodyAndBlastRegenerateTheirOwnPixelsPaletteAndOrigins(int sheet,int graphics,string name,int count)
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X1")!);
        Assert.Equal("449A00631208FBCC8D58209E66D0D488674B7FB1", rom.Sha1);
        Assert.Contains(SpriteExtractor.ResourceContexts(rom)[graphics], c => c.Level == 4 && c.PaletteIndex == 0x156);
        int record = rom.Profile.Graphics + graphics * 5;
        var raw = GraphicsDecoder.Decompress(rom.Data.ToArray(), rom.Offset(rom.Number(record + 2, 3)), rom.Number(record, 2), "x1").Bytes;
        var palette = GraphicsDecoder.Palette(SpriteExtractor.ReadPalette(rom, 0x156).Raw);
        var result = SpriteExtractor.ComposeSheet(SpriteExtractor.Frames(rom, sheet).Frames, GraphicsDecoder.Tiles4Bpp(raw), palette);
        Assert.Equal(count, result.Frames.Count); Assert.All(result.Frames, f => Assert.Empty(f.MissingTiles));
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures/SkyClaw");
        byte[] png = File.ReadAllBytes(Path.Combine(root, name+".png"));
        Assert.Equal(result.Canvas.Width, BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(16)));
        Assert.Equal(result.Canvas.Height, BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(20)));
        Assert.Equal(new byte[] { 8, 6, 0, 0, 0 }, png[24..29]);
        using var compressed = new MemoryStream();
        for (int p = 8; p < png.Length;)
        {
            int length = BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(p));
            if (Encoding.ASCII.GetString(png, p + 4, 4) == "IDAT") compressed.Write(png, p + 8, length);
            p += length + 12;
        }
        compressed.Position = 0;
        using var zlib = new ZLibStream(compressed, CompressionMode.Decompress);
        using var scanlines = new MemoryStream(); zlib.CopyTo(scanlines); byte[] rows = scanlines.ToArray();
        int stride = result.Canvas.Width * 4;
        Assert.Equal((stride + 1) * result.Canvas.Height, rows.Length);
        for (int y = 0; y < result.Canvas.Height; y++)
        {
            Assert.Equal(0, rows[y * (stride + 1)]); // This retained fixture uses PNG filter0.
            Assert.Equal(result.Canvas.Pixels.AsSpan(y * stride, stride).ToArray(), rows.AsSpan(y * (stride + 1) + 1, stride).ToArray());
        }
        using var metadata = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, name+".json")));
        foreach (var frame in result.Frames)
        {
            var f = metadata.RootElement.GetProperty("Frames")[frame.Index];
            Assert.Equal(new[] { frame.Left, frame.Top, frame.Width, frame.Height, frame.Origin[0], frame.Origin[1] },
                new[] { "Left", "Top", "Width", "Height", "OriginX", "OriginY" }.Select(key => f.GetProperty(key).GetInt32()));
        }
    }
}
