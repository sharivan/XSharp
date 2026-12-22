using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;
using System.Text.Json;
using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

internal sealed class X3ArtFactAttribute : FactAttribute
{
    public X3ArtFactAttribute()
    {
        if (!File.Exists(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")))
            Skip = "Set XSHARP_TEST_ROM_X3 to the supported local X3 USA ROM.";
    }
}

internal static class AtlasFixture
{
    internal static void AssertX3(string name, int attributes, int level, int loadSet, int paletteIndex, int frameCount)
    {
        var rom = RomImage.Load(Environment.GetEnvironmentVariable("XSHARP_TEST_ROM_X3")!);
        string root = Path.Combine(AppContext.BaseDirectory, "Fixtures", name);
        var atlas = ReadUnfilteredRgba(Path.Combine(root, name + ".png"));
        using var metadata = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, name + ".json")));
        var data = metadata.RootElement;
        Assert.Equal(rom.Sha1, data.GetProperty("RomSha1").GetString());

        int graphics = rom.Number(attributes + 1);
        var context = Assert.Single(SpriteExtractor.ResourceContexts(rom)[graphics],
            c => c.Level == level && c.LoadSet == loadSet);
        Assert.Equal(paletteIndex, context.PaletteIndex);
        var palette = GraphicsDecoder.Palette(SpriteExtractor.ReadPalette(rom, context.PaletteIndex).Raw);
        Assert.Equal(palette, data.GetProperty("Palette").EnumerateArray()
            .Select(p => new Rgba(p[0].GetByte(), p[1].GetByte(), p[2].GetByte(), p[3].GetByte())));
        int record = rom.Profile.Graphics + graphics * 5;
        var raw = GraphicsDecoder.Decompress(rom.Data.ToArray(), rom.Offset(rom.Number(record + 2, 3)),
            rom.Number(record + 5, 2), "x3").Bytes;
        var tiles = GraphicsDecoder.Tiles4Bpp(raw);
        var frames = SpriteExtractor.Frames(rom, rom.Number(attributes)).Frames;
        Assert.Equal(frameCount, frames.Count);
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

    // Only the retained, non-interlaced RGBA8 atlases with PNG filter 0.
    internal static RgbaCanvas ReadUnfilteredRgba(string path)
    {
        byte[] png = File.ReadAllBytes(path);
        int width = BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(16));
        int height = BinaryPrimitives.ReadInt32BigEndian(png.AsSpan(20));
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
        int stride = checked(width * 4);
        Assert.Equal(checked((stride + 1) * height), rows.Length);
        var pixels = new byte[stride * height];
        for (int y = 0; y < height; y++)
        {
            int offset = y * (stride + 1);
            Assert.Equal(0, rows[offset]);
            rows.AsSpan(offset + 1, stride).CopyTo(pixels.AsSpan(y * stride));
        }
        return new(width, height, pixels);
    }
}
