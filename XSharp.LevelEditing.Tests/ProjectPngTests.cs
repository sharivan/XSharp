using System.Buffers.Binary;
using System.IO.Compression;
using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class ProjectPngTests
{
    [Fact]
    public void IndexedPixelsHonorAllRowFiltersPackedSamplesAndTransparency()
    {
        // Every row reconstructs indices 01233210. The second byte depends on the left byte.
        byte[] png = Png(8, 5, 2, 3, [0, 27, 228, 1, 27, 201, 2, 0, 0, 3, 14, 101, 4, 0, 0],
            palette: [255, 0, 0, 0, 255, 0, 0, 0, 255, 255, 255, 0], transparency: [0, 127, 128]);
        var result = ProjectPng.Decode(png);
        Assert.Equal((8, 5), (result.Width, result.Height));
        uint[] row = [0x00FF0000, 0x7F00FF00, 0x800000FF, 0xFFFFFF00, 0xFFFFFF00, 0x800000FF, 0x7F00FF00, 0x00FF0000];
        Assert.Equal(Enumerable.Range(0, 5).SelectMany(_ => row), result.Pixels);
    }

    [Fact]
    public void GrayscaleAndRgbColorKeysCompareOriginalSamplesBeforeScaling()
    {
        byte[] gray = Png(2, 1, 16, 0, [0, 32, 33, 32, 32], transparency: [32, 33]);
        Assert.Equal(new uint[] { 0x00202020, 0xFF202020 }, ProjectPng.Decode(gray).Pixels);
        byte[] rgb = Png(2, 1, 8, 2, [0, 1, 2, 3, 1, 2, 4], transparency: [0, 1, 0, 2, 0, 3]);
        Assert.Equal(new uint[] { 0x00010203, 0xFF010204 }, ProjectPng.Decode(rgb).Pixels);
        byte[] grayAlpha = Png(1, 1, 8, 4, [0, 36, 128]);
        Assert.Equal(0x80242424u, Assert.Single(ProjectPng.Decode(grayAlpha).Pixels));
    }

    [Fact]
    public void Adam7SkipsEmptyPassesAndRestoresSpatialOrder()
    {
        byte[] png = Png(3, 2, 8, 0, [0, 1, 0, 3, 0, 2, 0, 4, 5, 6], interlace: 1);
        Assert.Equal(Enumerable.Range(1, 6).Select(i => 0xFF000000u | (uint)i * 0x010101u), ProjectPng.Decode(png).Pixels);
    }

    [Fact]
    public void RejectsBadChunkCrcInvalidScanlinesMissingColorsAndOversizedHeaders()
    {
        byte[] valid = Png(2, 1, 8, 0, [0, 10, 11]);
        Assert.Throws<InvalidDataException>(() => ProjectPng.Decode(valid, maxPixels: 1));
        Assert.Throws<InvalidDataException>(() => ProjectPng.Decode(valid[..^1]));
        valid[^1] ^= 1;
        Assert.Throws<InvalidDataException>(() => ProjectPng.Decode(valid));
        Assert.Throws<InvalidDataException>(() => ProjectPng.Decode(Png(1, 1, 8, 0, [5, 7])));
        Assert.Throws<InvalidDataException>(() => ProjectPng.Decode(Png(2, 1, 8, 0, [0, 7])));
        Assert.Throws<InvalidDataException>(() => ProjectPng.Decode(Png(1, 1, 8, 0, [0, 7, 8])));
        Assert.Throws<InvalidDataException>(() => ProjectPng.Decode(Png(1, 1, 8, 3, [0, 0])));
        Assert.Throws<InvalidDataException>(() => ProjectPng.Decode(Png(1, 1, 8, 3, [0, 1], palette: [0, 0, 0])));
        Assert.Throws<InvalidDataException>(() => ProjectPng.Decode(Png(int.MaxValue, int.MaxValue, 8, 0, [0, 0])));
    }

    private static byte[] Png(int width, int height, byte depth, byte color, byte[] rows,
        byte[]? palette = null, byte[]? transparency = null, byte interlace = 0)
    {
        using var output = new MemoryStream();
        output.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        byte[] header = new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(header, width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), height);
        header[8] = depth;
        header[9] = color;
        header[12] = interlace;
        TiledTestPng.Chunk(output, "IHDR", header);
        if (palette != null)
            TiledTestPng.Chunk(output, "PLTE", palette);
        if (transparency != null)
            TiledTestPng.Chunk(output, "tRNS", transparency);
        using var compressed = new MemoryStream();
        using (var zlib = new ZLibStream(compressed, CompressionLevel.Optimal, true))
            zlib.Write(rows);
        byte[] payload = compressed.ToArray();
        TiledTestPng.Chunk(output, "IDAT", payload[..2]);
        TiledTestPng.Chunk(output, "IDAT", payload[2..]);
        TiledTestPng.Chunk(output, "IEND", []);
        return output.ToArray();
    }
}
