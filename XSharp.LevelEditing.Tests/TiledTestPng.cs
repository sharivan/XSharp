using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;

namespace XSharp.LevelEditing.Tests;

/// <summary>Creates tiny lossless test atlases from ARGB values without a platform image library.</summary>
internal static class TiledTestPng
{
    internal static void Write(string path, int width, int height, Func<int, int, uint> argb)
    {
        File.WriteAllBytes(path, Bytes(width, height, argb));
    }

    internal static byte[] Bytes(int width, int height, Func<int, int, uint> argb)
    {
        using var png = new MemoryStream();
        png.Write([137, 80, 78, 71, 13, 10, 26, 10]);
        byte[] header = new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(header, width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), height);
        header[8] = 8;
        header[9] = 6; // RGBA
        Chunk(png, "IHDR", header);

        using var compressed = new MemoryStream();
        using (var stream = new ZLibStream(compressed, CompressionLevel.Fastest, leaveOpen: true))
        {
            byte[] row = new byte[1 + width * 4]; // Filter byte 0 followed by RGBA pixels.
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    uint color = argb(x, y);
                    BinaryPrimitives.WriteUInt32BigEndian(row.AsSpan(1 + x * 4), (color << 8) | (color >> 24));
                }
                stream.Write(row);
            }
        }
        Chunk(png, "IDAT", compressed.ToArray());
        Chunk(png, "IEND", []);
        return png.ToArray();
    }

    internal static void Chunk(Stream output, string name, byte[] data)
    {
        Span<byte> word = stackalloc byte[4];
        BinaryPrimitives.WriteInt32BigEndian(word, data.Length);
        output.Write(word);
        byte[] type = Encoding.ASCII.GetBytes(name);
        output.Write(type);
        output.Write(data);
        uint crc = uint.MaxValue;
        foreach (byte value in type.Concat(data))
        {
            crc ^= value;
            for (int bit = 0; bit < 8; bit++)
                crc = (crc >> 1) ^ ((crc & 1) != 0 ? 0xEDB88320u : 0u);
        }
        BinaryPrimitives.WriteUInt32BigEndian(word, ~crc);
        output.Write(word);
    }
}
