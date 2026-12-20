using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Body = XSharp.Bosses.X2.CrystalSnailControl;

namespace XSharp.Bosses.X2;

/// <summary>X2 $1D uses two independent receivers on one body. The shell
/// can repel a weapon on a turn in which the body still checks for hits.</summary>
public static class CrystalSnailContact
{
    public const int ColumnCount = 38;
    public const byte Reflect = 0x80;

    private static Box Bounds(int x, int y, int rx, int ry) =>
        new(Vector.NULL_VECTOR, new Vector(x - rx, y - ry), new Vector(x + rx, y + ry));

    // $07:B5E8 runs BIT $39 in 16-bit mode. V reads bit 6 of $3A.
    // $08:D865 separately mirrors the horizontal offset through $11.
    public static Box Hitbox(bool armor, bool sheltered, bool right = false) =>
        !armor ? Bounds(right ? 3 : -3, 4, 12, 18) :
        sheltered ? Bounds(0, 0, 12, 16) : Bounds(right ? -6 : 6, -4, 11, 16);

    // $06:C60A, $06:C614 and $06:C61E. Emerge switches to the taller
    // terrain rectangle even before the health gauge appears.
    public static Box CollisionBox(Body body) =>
        Bounds(0, 0, 18, body.State < Body.Phase.Emerge ? 17 : 22);

    public static bool Overlaps(Body body, bool armor, Box target) =>
        Overlaps(body, armor, target, body.Right);

    public static bool Overlaps(Body body, bool armor, Box target, bool right)
    {
        if ((armor ? body.Separated : body.Sheltered) || !target.IsValid()) return false;
        var position = body.Position;
        var origin = new Vector(position.X >> 8, position.Y >> 8);
        return X2BusterControl.Intersects(Hitbox(armor, body.Sheltered, right) + origin, target);
    }

    // $07:B441 initializes the shared +$26 once for both receivers.
    public static byte Damage(bool armor, bool sheltered) => 4;
    public static bool DislodgesShell(int column) => column is 0x0D or 0x16;

    // $08:DA9B indexes $06:F3A4. The hurt row accepts two weapons.
    public static byte Response(int row, int column)
    {
        if ((uint)column >= ColumnCount) return 0;
        return row switch
        {
            0 => Reflect,
            5 => column switch { 4 => 8, 7 => Reflect, 29 => 1, _ => 0 },
            7 => column switch
            {
                3 or 5 or 6 or 19 or 29 => 2,
                4 => 16,
                7 => Reflect,
                9 or 13 => 3,
                18 => 5,
                22 => 4,
                36 => 7,
                37 => 127,
                _ => 1
            },
            _ => 0
        };
    }
}
