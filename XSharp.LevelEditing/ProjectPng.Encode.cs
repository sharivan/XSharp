using System.Buffers.Binary;
using System.IO.Compression;

namespace XSharp.LevelEditing;

internal static partial class ProjectPng
{
    internal delegate void FillRgbaRow(int y, Span<byte> row);

    public static byte[] Encode(int width, int height, uint[] pixels)
    {
        if (pixels is null || (long) width * height != pixels.Length)
            throw new InvalidDataException("The ARGB buffer does not match the PNG dimensions.");

        return EncodeRows(width, height, (y, row) =>
        {
            for (int x = 0; x < width; x++)
            {
                uint argb = pixels[y * width + x];
                row[4 * x] = (byte) (argb >> 16);
                row[4 * x + 1] = (byte) (argb >> 8);
                row[4 * x + 2] = (byte) argb;
                row[4 * x + 3] = (byte) (argb >> 24);
            }
        });
    }

    public static byte[] EncodeRgba(int width, int height, ReadOnlySpan<byte> rgba) =>
        EncodeCore(width, height, rgba, null);

    /// <summary>Pack directly into the encoder with a single reusable row of working memory.</summary>
    internal static byte[] EncodeRows(int width, int height, FillRgbaRow fill) =>
        EncodeCore(width, height, default, fill);

    private static byte[] EncodeCore(int width, int height, ReadOnlySpan<byte> rgba, FillRgbaRow? fill)
    {
        if (width is < 1 or > 65_536 || height is < 1 or > 65_536 ||
            (long) width * height > 16_777_216 || (fill is null && rgba.Length != 4 * width * height))
            throw new InvalidDataException("Invalid PNG dimensions or RGBA buffer length.");

        using var png = new MemoryStream();
        png.Write([137, 80, 78, 71, 13, 10, 26, 10]);
        Span<byte> header = stackalloc byte[13];
        header.Clear();
        BinaryPrimitives.WriteInt32BigEndian(header, width);
        BinaryPrimitives.WriteInt32BigEndian(header[4..], height);
        header[8] = 8;
        header[9] = 6; // Truecolor with straight alpha.
        WriteChunk(png, "IHDR"u8, header);

        // Reserve the length so the zlib stream can write directly into the IDAT chunk.
        int offset = checked((int) png.Position);
        WriteUInt32(png, 0);
        png.Write("IDAT"u8);
        using (var compressed = new ZLibStream(png, CompressionLevel.Optimal, leaveOpen: true))
        {
            int stride = width * 4;
            byte[] row = fill is null ? [] : new byte[stride];
            for (int y = 0; y < height; y++)
            {
                compressed.WriteByte(0); // PNG filter None.
                if (fill is null)
                    compressed.Write(rgba.Slice(y * stride, stride));
                else
                {
                    fill(y, row);
                    compressed.Write(row);
                }
            }
        }

        var chunk = png.GetBuffer().AsSpan(offset, checked((int) png.Position) - offset);
        BinaryPrimitives.WriteInt32BigEndian(chunk, chunk.Length - 8);
        WriteUInt32(png, ChunkCrc("IDAT"u8, chunk[8..]));
        WriteChunk(png, "IEND"u8, []);
        return png.ToArray();
    }

    private static void WriteChunk(Stream png, ReadOnlySpan<byte> type, ReadOnlySpan<byte> data)
    {
        WriteUInt32(png, (uint) data.Length);
        png.Write(type);
        png.Write(data);
        WriteUInt32(png, ChunkCrc(type, data));
    }

    private static void WriteUInt32(Stream output, uint value)
    {
        Span<byte> bytes = stackalloc byte[4];
        BinaryPrimitives.WriteUInt32BigEndian(bytes, value);
        output.Write(bytes);
    }
}
