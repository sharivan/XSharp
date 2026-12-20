using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

// The descriptor in +$20 persists until the next explicit write. Recoil,
// defeat and the first tick after an interception retain the previous shape.
public enum WheelGatorShape { Normal, Jump, Drill, Guard, Digest }

public static class WheelGatorContact
{
    public const int ColumnCount = 38;
    public const byte Reflect = 0x80;

    private static Box Bounds(int x, int y, int rx, int ry) =>
        new(Vector.NULL_VECTOR, new Vector(x - rx, y - ry), new Vector(x + rx, y + ry));

    // $06:D390..D3CB. Local rectangles face left. Sprite.Hitbox mirrors them.
    public static Box Capture => Bounds(0, -18, 10, 14);
    public static Box Guard => Bounds(-38, 0, 5, 17);

    public static Box Hitbox(WheelGatorControl body) => Hitbox(body.Shape);

    public static Box Hitbox(WheelGatorShape shape) => shape switch
    {
        WheelGatorShape.Normal => Bounds(-4, 2, 16, 18),
        WheelGatorShape.Jump => Bounds(0, 14, 16, 23),
        WheelGatorShape.Drill => Bounds(0, 0, 25, 10),
        WheelGatorShape.Guard => Guard,
        WheelGatorShape.Digest => Bounds(-12, 5, 26, 14),
        _ => throw new ArgumentOutOfRangeException(nameof(shape))
    };

    public static Box CollisionBox(WheelGatorControl body) =>
        Bounds(0, 0, WheelGatorTerrain.RadiusX(body.Shape), WheelGatorTerrain.RadiusY);

    // The two extra passes happen inside an action, before the host sprite
    // has been moved and turned. Use the controller's current coordinates.
    public static bool CanCapture(WheelGatorControl body, Box player) =>
        player.IsValid() && X2BusterControl.Intersects(Capture + new Vector(body.X, body.Y), player);

    public static bool CanIntercept(WheelGatorControl body, Box weapon)
    {
        var mouth = body.FacingRight ? Guard.Mirror(Vector.NULL_VECTOR) : Guard;
        return weapon.IsValid() && X2BusterControl.Intersects(mouth + new Vector(body.X, body.Y), weapon);
    }

    // $08:DA9B resolves a row relative to $06:F3A4. Guard changes the row
    // throughout the action. The flash row overrides both ordinary rows.
    public static byte Response(int row, int column)
    {
        if ((uint)column >= ColumnCount) return 0;
        return row switch
        {
            5 => column switch { 4 => 8, 7 => Reflect, 29 => 1, _ => 0 },
            15 or 16 => column switch
            {
                3 or 29 => 2,
                4 => 16,
                7 => Reflect,
                12 => row == 15 ? (byte)3 : (byte)5,
                21 => 5,
                36 => 7,
                37 => 127,
                0 or 1 or 2 or 5 or 6 or 8 or 9 or 10 or 11 or 13 or 14 or 15 or 24 or 30 when row == 16 => Reflect,
                5 or 6 or 8 => 2,
                _ => 1
            },
            _ => 0
        };
    }
}
