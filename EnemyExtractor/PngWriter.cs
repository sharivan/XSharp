using System.Buffers.Binary;
using System.IO.Compression;
using System.Text;

namespace XSharp.Tools.Enemies;

public static class PngWriter
{
    public static void Write(string path, int width, int height, byte[] pixels)
    {
        if (width <= 0 || height <= 0 || (long) width * height * 4 != pixels.Length)
            throw new InvalidDataException("Invalid PNG canvas.");
        using var output = File.Create(path);
        output.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 });
        var header = new byte[13];
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(), width);
        BinaryPrimitives.WriteInt32BigEndian(header.AsSpan(4), height);
        header[8] = 8;
        header[9] = 6;
        Chunk(output, "IHDR", header);
        using var compressed = new MemoryStream();
        using (var zlib = new ZLibStream(compressed, CompressionLevel.Optimal, true))
            for (int row = 0; row < height; row++)
            {
                zlib.WriteByte(0);
                zlib.Write(pixels, row * width * 4, width * 4);
            }
        Chunk(output, "IDAT", compressed.ToArray());
        Chunk(output, "IEND", []);
    }

    private static void Chunk(Stream output, string name, byte[] data)
    {
        Span<byte> number = stackalloc byte[4];
        BinaryPrimitives.WriteInt32BigEndian(number, data.Length);
        output.Write(number);
        byte[] kind = Encoding.ASCII.GetBytes(name);
        output.Write(kind);
        output.Write(data);
        uint crc = uint.MaxValue;
        foreach (byte value in kind.Concat(data))
            crc = (crc >> 8) ^ CrcTable[(crc ^ value) & 255];
        BinaryPrimitives.WriteUInt32BigEndian(number, crc ^ uint.MaxValue);
        output.Write(number);
    }

    private static readonly uint[] CrcTable = Enumerable.Range(0, 256).Select(index =>
    {
        uint value = (uint) index;
        for (int bit = 0; bit < 8; bit++)
            value = (value >> 1) ^ ((value & 1) != 0 ? 0xEDB88320u : 0);
        return value;
    }).ToArray();
}
