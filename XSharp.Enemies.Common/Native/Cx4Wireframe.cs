using System.Buffers.Binary;
using System.Reflection;
using XSharp.Engine;
using XSharp.Graphics;
using XSharp.Graphics.Snes;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.Common.Native;

/// <summary>Command 08 projection and OR writes for the 96×96 two-plane surface.</summary>
public sealed class Cx4Wireframe
{
    public const int Side = 96;
    private readonly int segments, pointsCount;
    private readonly byte[] data = [];
    private static readonly Color Blue = Color.FromBgra(SnesTileRenderer.Color(0x7D08));
    private static readonly Color Green = Color.FromBgra(SnesTileRenderer.Color(0x23E8));
    private static readonly Color Hit = Color.FromBgra(SnesTileRenderer.Color(0x295E));

    public bool Available => data.Length != 0;

    public Cx4Wireframe(Assembly assembly, string path, int segments, int points)
    {
        using var stream = assembly.GetManifestResourceStream(path);
        if (stream == null) return;
        if (segments <= 0 || points is <= 0 or > 256 || stream.Length != segments * 5 + points * 6)
            throw new InvalidDataException($"Unexpected wireframe dimensions for {path}.");
        this.segments = segments;
        pointsCount = points;
        data = new byte[stream.Length];
        stream.ReadExactly(data);
    }

    public void Render(BaseEngine engine, FadingControl fade, Vector anchor, int pitch, int yaw, int angle,
        int scale, bool hit, bool usePivot)
    {
        const int side = Side;
        Span<byte> pixels = stackalloc byte[side * side];
        var pivot = Draw(pitch, yaw, angle, scale, pixels);
        Vector topLeft = anchor.RoundToFloor() - (usePivot ? pivot : new Vector(48, 49));
        for (int y = 0; y < side; y++)
        {
            int x = 0;
            while (x < side)
            {
                int start = x;
                byte index = pixels[y * side + x++];
                if (index == 0) continue;
                while (x < side && pixels[y * side + x] == index) x++;
                var color = hit ? Hit : index == 2 ? Green : Blue;
                engine.FillRectangle(topLeft + new Box(start, y, x - start, 1), color, fade);
            }
        }
    }

    private int Word(int offset) => BinaryPrimitives.ReadUInt16BigEndian(data.AsSpan(offset));
    private int Coordinate(int offset) => BinaryPrimitives.ReadInt16BigEndian(data.AsSpan(offset)) << 8;
    private static int Wrap(int value) => (value << 8) >> 8;
    private static int Product(int value, int factor) => (int)(((long)value * factor) >> 16);

    private readonly record struct Rotation(int Sin, int Cos)
    {
        internal static Rotation At(int angle)
        {
            int phase = angle & 127;
            int index = (phase & 32) == 0 ? phase & 31 : 32 - (phase & 31);
            int sin = System.Math.Min(65535, (int)(65536 * double.SinPi(index / 64.0)));
            int cos = System.Math.Min(65535, (int)(65536 * double.CosPi(index / 64.0)));
            return new(phase >= 64 ? -sin : sin, phase is >= 32 and < 96 ? -cos : cos);
        }
    }

    // $2D projects a single signed 16.8 point without the wireframe
    // surface's 48-pixel center offset. $2A:DB83 uses it for the muzzle.
    public static (int X, int Y) ProjectPoint(int pitch, int yaw, int angle, int scale, int x, int y, int z)
    {
        var transform = new Transform(Rotation.At(pitch), Rotation.At(yaw), Rotation.At(angle), scale);
        var point = transform.Project(x << 8, y << 8, z << 8);
        return (point.X - 48, point.Y - 48);
    }

    private readonly record struct Transform(Rotation A, Rotation B, Rotation C, int Scale)
    {
        // The Cx4 folds one turn into 128 phases and shifts each product
        // independently. Coordinates are signed 16.8, with depth origin 16.
        internal (int X, int Y) Project(int x, int y, int z)
        {
            z = Wrap(z - (16 << 8));
            (y, z) = (Wrap(Product(y, A.Cos) + Product(z, A.Sin)), Wrap(Product(z, A.Cos) - Product(y, A.Sin)));
            x = Wrap(Product(x, B.Cos) - Product(z, B.Sin));
            (x, y) = (Wrap(Product(x, C.Cos) + Product(y, C.Sin)), Wrap(Product(y, C.Cos) - Product(x, C.Sin)));
            return (48 + Product(x, Scale), 48 + Product(y, Scale));
        }
    }

    public Vector Draw(int pitch, int yaw, int angle, int scale, Span<byte> pixels) =>
        Draw(pitch, yaw, angle, scale, pixels, segments, append: false);

    /// <summary>Each of the two Cx4 rows has its own live segment count.
    /// The second command appends its row without clearing the first.</summary>
    public Vector Draw(int pitch, int yaw, int angle, int scale, Span<byte> pixels, int count, bool append)
    {
        if ((uint)count > segments) throw new ArgumentOutOfRangeException(nameof(count));
        if (pixels.Length < Side * Side) throw new ArgumentException("Incomplete Cx4 surface.", nameof(pixels));
        if (!append) pixels.Clear();
        var transform = new Transform(Rotation.At(pitch), Rotation.At(yaw), Rotation.At(angle), scale);

        Span<(int X, int Y)> points = stackalloc (int, int)[pointsCount];
        for (int i = 0; i < pointsCount; i++)
        {
            int k = segments * 5 + 6 * i;
            points[i] = transform.Project(Coordinate(k), Coordinate(k + 2), Coordinate(k + 4));
        }
        (int X, int Y) last = default;
        for (int k = 0; k < count * 5; k += 5)
        {
            var first = Word(k) == 0xFFFF ? last : points[Word(k) / 6];
            last = points[Word(k + 2) / 6];
            Line(pixels, first, last, (byte)(data[k + 4] & 3));
        }
        var pivot = transform.Project(0, 0, -128 << 8);
        return (pivot.X, pivot.Y);
    }

    // $0A:00 steps along the dominant axis, ties going to Y. The minor
    // step multiplies by the reciprocal truncated to eight fractional bits.
    private static void Line(Span<byte> pixels, (int X, int Y) first, (int X, int Y) last, byte color)
    {
        int dx = System.Math.Abs(last.X - first.X), dy = System.Math.Abs(last.Y - first.Y);
        int distance = System.Math.Max(dx, dy);
        int minor = distance == 0 ? 0 : System.Math.Min(dx, dy) * (256 / distance);
        int sx = dx > dy ? 256 : minor;
        int sy = dx > dy ? minor : 256;
        if (first.X >= last.X) sx = -sx;
        if (first.Y >= last.Y) sy = -sy;
        for (int i = 0; i <= distance; i++)
        {
            int x = first.X + ((i * sx) >> 8), y = first.Y + ((i * sy) >> 8);
            if ((uint)x < Side && (uint)y < Side)
                pixels[y * Side + x] |= color;
        }
    }
}
