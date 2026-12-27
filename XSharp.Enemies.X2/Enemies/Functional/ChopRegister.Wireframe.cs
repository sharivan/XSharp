using System.Buffers.Binary;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Graphics;
using XSharp.Graphics.Snes;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

public sealed partial class ChopRegister
{
    [NamedSnapshotOnly] private int feedbackTicks;

    protected override void OnDamaged(Sprite attacker, FixedSingle damage)
    {
        base.OnDamaged(attacker, damage);
        // $29:86E7..86F7. A lethal hit suppresses the palette timer.
        if (Health > 0 && Motion?.Phase != ChopPhase.Dying) feedbackTicks = 30;
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (Motion == null || Engine.Editing || !ChopWireframe.Available)
        {
            base.RenderAnimation(target, animation);
            return;
        }

        // $29:8534 submits the current angles to command 08. $29:85CE
        // locates the BG plane using its transformed Z=-128 reference.
        const int side = ChopWireframe.Side;
        Span<byte> pixels = stackalloc byte[side * side];
        var reference = ChopWireframe.Draw(Motion.Pitch, Motion.Yaw, Motion.Angle, Motion.Scale, pixels);
        Vector topLeft = Motion.Anchor.RoundToFloor() - reference;
        for (int y = 0; y < side; y++)
        {
            int x = 0;
            while (x < side)
            {
                int start = x;
                byte index = pixels[y * side + x++];
                if (index == 0) continue;
                while (x < side && pixels[y * side + x] == index) x++;
                var color = ChopWireframe.Palette(index, (feedbackTicks & 2) != 0);
                Engine.FillRectangle(topLeft + new Box(start, y, x - start, 1), color, FadingControl);
            }
        }
    }
}

/// <summary>Command 08 projection and OR writes for the 96×96 two-plane surface.
/// The 73 records and 45 points are resolved from the build resource once.</summary>
internal static class ChopWireframe
{
    private const int Segments = 73, Points = 45;
    internal const int Side = 96;
    private static readonly byte[] Data = Load();
    private static readonly Color Blue = Color.FromBgra(SnesTileRenderer.Color(0x7D08));
    private static readonly Color Green = Color.FromBgra(SnesTileRenderer.Color(0x23E8));
    private static readonly Color Hit = Color.FromBgra(SnesTileRenderer.Color(0x295E));

    internal static bool Available => Data.Length != 0;
    internal static void Prepare() => _ = Data;
    internal static Color Palette(byte index, bool hit) => hit ? Hit : index == 2 ? Green : Blue;

    private static byte[] Load()
    {
        using var stream = typeof(ChopWireframe).Assembly.GetManifestResourceStream("Objects/X2/ChopRegisterGeometry.bin");
        if (stream == null) return [];
        if (stream.Length != Segments * 5 + Points * 6)
            throw new InvalidDataException("Unexpected Chop Register geometry length.");
        var data = new byte[stream.Length];
        stream.ReadExactly(data);
        return data;
    }

    private static int Word(int offset) => BinaryPrimitives.ReadUInt16BigEndian(Data.AsSpan(offset));
    private static int Coordinate(int offset) => BinaryPrimitives.ReadInt16BigEndian(Data.AsSpan(offset)) << 8;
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

    internal static Vector Draw(int pitch, int yaw, int angle, int scale, Span<byte> pixels)
    {
        pixels.Clear();
        var a = Rotation.At(pitch);
        var b = Rotation.At(yaw);
        var c = Rotation.At(angle);

        // The Cx4 folds one turn into 128 phases and shifts each product
        // independently. Coordinates are signed 16.8, with depth origin 16.
        (int X, int Y) Project(int x, int y, int z)
        {
            z = Wrap(z - (16 << 8));
            (y, z) = (Wrap(Product(y, a.Cos) + Product(z, a.Sin)), Wrap(Product(z, a.Cos) - Product(y, a.Sin)));
            x = Wrap(Product(x, b.Cos) - Product(z, b.Sin));
            (x, y) = (Wrap(Product(x, c.Cos) + Product(y, c.Sin)), Wrap(Product(y, c.Cos) - Product(x, c.Sin)));
            return (48 + Product(x, scale), 48 + Product(y, scale));
        }

        Span<(int X, int Y)> points = stackalloc (int, int)[Points];
        for (int i = 0; i < Points; i++)
        {
            int k = Segments * 5 + 6 * i;
            points[i] = Project(Coordinate(k), Coordinate(k + 2), Coordinate(k + 4));
        }
        (int X, int Y) last = default;
        for (int k = 0; k < Segments * 5; k += 5)
        {
            var first = Word(k) == 0xFFFF ? last : points[Word(k) / 6];
            last = points[Word(k + 2) / 6];
            Line(pixels, first, last, (byte)(Data[k + 4] & 3));
        }
        var pivot = Project(0, 0, -128 << 8);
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
