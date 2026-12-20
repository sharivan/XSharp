using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>Body descriptor $06:CEC8 and receiver rows for X2 event $34.</summary>
public static class MagnaCentipedeContact
{
    public const int ColumnCount = 38;
    public const byte Reflect = 0x80;
    private const int TerrainRadiusX = 35, TerrainRadiusY = 20;

    public static Box Hitbox => new(Vector.NULL_VECTOR, new Vector(-11, -20), new Vector(11, 20));
    public static Box CollisionBox => new(Vector.NULL_VECTOR,
        new Vector(-TerrainRadiusX, -TerrainRadiusY), new Vector(TerrainRadiusX, TerrainRadiusY));

    public readonly record struct Result(int X256, int Y256, bool Ground, bool Ceiling, bool Flight);

    public static Result Resolve(MagnaCentipedeControl body, int previousX256, int previousY256,
        Func<int, int, CollisionData> materialAt, bool previousFlight = false)
    {
        // $04:ACAE calls $08:CD5E without requesting +$2F flight mode.
        var hit = X2FlatTerrain.Resolve(body.X256, body.Y256, previousX256, previousY256,
            body.Upward, 0, 0, TerrainRadiusX, TerrainRadiusY, 5, materialAt, previousFlight);
        return new(hit.X256 & 0xFFFFFF, hit.Y256 & 0xFFFFFF, hit.Floor, hit.Ceiling, previousFlight && !hit.Floor);
    }

    // $06:F430 and $06:F4EE via $06:F3A4. The hurt row is not entirely immune.
    public static byte Response(int row, int column)
    {
        if ((uint)column >= ColumnCount) return 0;
        return row switch
        {
            5 => column switch { 4 => 8, 7 => Reflect, 29 => 1, _ => 0 },
            6 => column switch
            {
                3 or 5 or 6 or 9 or 12 or 21 or 24 or 27 or 29 or 30 or 33 => 2,
                4 => 16,
                7 => Reflect,
                18 or 31 or 32 or 34 => 4,
                36 => 7,
                37 => 127,
                _ => 1
            },
            _ => 0
        };
    }
}
