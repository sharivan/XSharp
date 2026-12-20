using XSharp.Enemies.X1;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using Phase = XSharp.Bosses.X1.SparkMandrillState;

namespace XSharp.Bosses.X1;

internal static class MandrillContact
{
    // $86:CF75, $86:CF94. The sprite mirrors this rectangle about its origin.
    internal static ReadOnlySpan<byte> Shapes =>
        [0,0,0,1,1,1,1,2,2,2,3,0,3,4,0,0,8,7,6,5,3,0,3,3,4,0,0,0,0,0,0];
    internal static ReadOnlySpan<sbyte> Boxes =>
        [-3,3,15,23, 2,2,15,25, -1,-3,18,29, -13,1,16,24, 0,-13,16,39,
            5,-27,16,29, 0,-19,14,36, -14,-19,17,36, -22,-28,17,31];

    internal static Box Body(byte pose)
    {
        int i = Shapes[pose] * 4;
        return Rectangle(Boxes[i], Boxes[i + 1], Boxes[i + 2], Boxes[i + 3]);
    }

    internal static Box Rectangle(int x, int y, int w, int h) =>
        new(Vector.NULL_VECTOR, new Vector(x - w, y - h), new Vector(x + w, y + h));

    internal static Box Fist(bool right) => Rectangle(right ? 24 : -24, -4, 24, 7);

    // $86:F08B. Row 5 remains shared across the X1 boss receivers.
    internal static ReadOnlySpan<byte> Damage =>
        [1,2,3,3,32,2,2,1,1,1,1,1,1,1,3,1,2,0,2,2,2,2,2,4,1,1,1,127,1,1];

    internal static readonly X1TerrainCollider Spark = new(0, 0, 5, 5, 4);

    // $86:CFB8 and the four traverse shapes at $86:CFBD, indexed by the
    // *new* marker. The preceding marker determines whether the stride occurs.
    internal static X1TerrainCollider Collider(Phase state, byte marker) => state switch
    {
        Phase.DashRun => new(-29, -28, 12, 15, 0),
        Phase.Traverse => (marker & 3) switch
        {
            0 => new(0, 0, 18, 29, 8),
            1 => new(-16, -27, 12, 15, 0),
            2 => new(-16, -23, 12, 15, 0),
            _ => new(-20, -27, 12, 15, 0)
        },
        _ => new(0, 0, 18, 29, 0)
    };

    internal static Vector Position(int x, int y) =>
        new(FixedSingle.FromRawValue(x << 8), FixedSingle.FromRawValue(y << 8));

    internal static SparkMandrillContact Resolve(int x, int y, int oldX, int oldY, short upward,
        bool airborne, bool right, X1TerrainCollider shape, Func<int, int, CollisionData> sample, out int probeX)
    {
        var result = X1EnemyTerrain.Resolve(Position(x, y), (ushort)(oldX >> 8), (ushort)(oldY >> 8),
            upward, 0, airborne ? (byte)255 : (byte)0, right, shape, p => (byte)sample(p.X, p.Y));
        probeX = result.ProbeOffsetX;
        return new((result.Contact & 3) != 0, (result.Contact & 4) != 0, (result.Contact & 8) != 0,
            result.Origin.X.RawValue >> 8, result.Origin.Y.RawValue >> 8);
    }
}
