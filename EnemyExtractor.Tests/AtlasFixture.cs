using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;
using XSharp.Tools.Enemies;
using Xunit;

namespace EnemyExtractor.Tests;

internal static class AtlasFixture
{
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
