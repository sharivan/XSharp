using System;
using System.Buffers.Binary;
using System.IO;

namespace XSharp.Engine.Parity;

/// <summary>The yaw-only form of CX4 command $08. The two fixed rotations
/// still multiply by 65535 before the final projection. Output is a grid
/// of 12 by 12 SNES two-plane tiles, in device order.</summary>
public static class Cx4Wireframe
{
    public const int Width = 96;
    public const int BufferSize = Width * Width / 4;

    private static readonly int[] Sine = BuildSine();

    private static int[] BuildSine()
    {
        var phases = new int[128];
        for (int i = 0; i < phases.Length; i++)
        {
            int magnitude = System.Math.Min(65535,
                (int)(System.Math.Sin((i & 63) * System.Math.PI / 64) * 65536));
            phases[i] = i < 64 ? magnitude : -magnitude;
        }
        return phases;
    }

    /// <summary>Read one list at its original near address. Its point
    /// records follow the five-byte segment records. An append preserves
    /// the planes but starts a new sequence of endpoints.</summary>
    public static void Draw(ReadOnlySpan<byte> data, int address, int count, byte angle, byte scale,
        Span<byte> tiles, bool append = false)
    {
        if (tiles.Length != BufferSize) throw new ArgumentException("Expected 144 two-plane tiles.", nameof(tiles));
        if (count is <= 0 or > 255 || count * 5 > data.Length || (uint)address > ushort.MaxValue)
            throw new InvalidDataException("Invalid CX4 segment list.");
        if (!append) tiles.Clear();
        int sine = Sine[angle & 127], cosine = Sine[(angle + 32) & 127];
        (int X, int Y) last = default;
        for (int i = 0; i < count * 5; i += 5)
        {
            int a = BinaryPrimitives.ReadUInt16BigEndian(data[i..]);
            int b = BinaryPrimitives.ReadUInt16BigEndian(data[(i + 2)..]);
            if (a == 0xFFFF && i == 0) throw new InvalidDataException("Missing initial CX4 endpoint.");
            var first = a == 0xFFFF ? last : Project(data, a - address, count * 5, sine, cosine, scale);
            last = Project(data, b - address, count * 5, sine, cosine, scale);
            int color = data[i + 4];
            DrawLine(tiles, first.X, first.Y, last.X, last.Y, ((color & 1) << 7) | ((color & 2) << 14));
        }
    }

    private static int Signed24(int v) => (v << 8) >> 8;
    private static int Product(int a, int b) => (int)(((long)a * b) >> 16);

    private static (int X, int Y) Project(ReadOnlySpan<byte> source, int offset, int start, int sin, int cos, int scale)
    {
        if (offset < start || offset > source.Length - 6) throw new InvalidDataException("Invalid CX4 endpoint.");
        int x = BinaryPrimitives.ReadInt16BigEndian(source[offset..]) << 8;
        int y = BinaryPrimitives.ReadInt16BigEndian(source[(offset + 2)..]) << 8;
        int z = BinaryPrimitives.ReadInt16BigEndian(source[(offset + 4)..]) << 8;
        z = Product(Signed24(z - (16 << 8)), 65535);
        x = Signed24(Product(x, cos) - Product(z, sin));
        x = Product(x, 65535);
        y = Product(Product(y, 65535), 65535);
        int u = (48 + Product(x, scale)) & 255;
        int v = (48 + Product(y, scale)) & 255;
        if (u >= Width || v >= Width) throw new InvalidDataException("CX4 endpoint outside the tile buffer.");
        return (u, v);
    }

    private static void DrawLine(Span<byte> tiles, int x, int y, int endX, int endY, int mask)
    {
        int dx = System.Math.Abs(endX - x), dy = System.Math.Abs(endY - y);
        int length = System.Math.Max(dx, dy), minor = System.Math.Min(dx, dy);
        // The reciprocal loses its fractional bits before the multiply.
        int skew = minor == 0 ? 0 : (256 / length) * minor;
        int stepX = dx > dy ? 256 : skew;
        int stepY = dx > dy ? skew : 256;
        if (x >= endX) stepX = -stepX;
        if (y >= endY) stepY = -stepY;

        for (int i = 0; i <= length; i++)
        {
            int u = x + ((i * stepX) >> 8);
            int v = y + ((i * stepY) >> 8);
            int dest = 192 * (v >> 3) + 16 * (u >> 3) + 2 * (v & 7);
            int bits = mask >> (u & 7);
            tiles[dest] |= (byte)bits;
            tiles[dest + 1] |= (byte)(bits >> 8);
        }
    }
}
