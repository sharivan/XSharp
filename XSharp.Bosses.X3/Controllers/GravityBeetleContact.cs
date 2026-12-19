using XSharp.Math.Fixed.Geometry;
using Hit = XSharp.Bosses.X3.GravityBeetleControl.ResolvedHit;

namespace XSharp.Bosses.X3;

/// <summary>Native X3 event $59. Local rectangles and the receiver selected after the action.</summary>
public static class GravityBeetleContact
{
    public const int ColumnCount = 38;
    public const byte Reflect = 0x80;

    // $04:CB98..CBA8. Apply the skip only while the airborne flag (+$2F) is set.
    public static bool SkipsWeapon(int column) => column == 0x12;
    public static bool StopsWeaponScan(int column) => column is 0x0C or 0x15;
    public static bool IsWeakness(int column) => column is 0x0B or 0x14 or 0x1C;

    /// <summary>Raw $04:CEDC lookup. The high bit selects a weapon reaction, never an HP debit.</summary>
    public static byte Response(int receiver, int column)
    {
        if (column is < 0 or >= ColumnCount)
            return 0;

        return receiver switch
        {
            0x01 => column == 0x04 ? Reflect : (byte)0,
            0x0D => column is 0x08 or 0x0C or 0x15 or 0x1E ? (byte)0 : Reflect,
            0x14 => column switch
            {
                0x0C or 0x15 or 0x25 => 0,
                0x0E or 0x17 or 0x1E => Reflect,
                0x02 => 16,
                0x04 => 8,
                0x05 => 4,
                0x14 => 5,
                0x1A or 0x1C or 0x1F => 3,
                0x03 or 0x08 or 0x0B or 0x11 or 0x19 or 0x1D or 0x20 or 0x22 => 2,
                _ => 1
            },
            _ => 0
        };
    }

    /// <summary>
    /// Resolve an eligible overlap. Null means no ordinary contact. A zero response still
    /// records weapon impact. An alternate response can interrupt a dash without HP loss.
    /// </summary>
    public static Hit? ResolveHit(int receiver, byte column)
    {
        if (receiver is not (0x01 or 0x0D or 0x14) || column >= ColumnCount || StopsWeaponScan(column))
            return null;

        byte code = Response(receiver, column);
        return code == Reflect ? new Hit(column, 0, true) : new Hit(column, code);
    }

    // $13:F3FB..F409. Both nonzero damage and the alternate path bypass the player pass.
    public static bool AllowsBodyContact(Hit? hit) => hit is null or { Damage: 0, AlternateResponse: false };

    // $06:ED06 and $06:ED10. DashWindup has already switched receiver but still uses the normal box.
    public static Box Hitbox(bool dash) => dash ? Shape(0, 4, 22, 20) : Shape(0, 0, 22, 24);
    public static Box CollisionBox(bool dash) => Shape(0, 0, 22, dash ? 20 : 24);

    // $13:F639..F64C uses $06:ED1A only for this direct player check.
    public static Box DashProbe(bool facingRight) => Shape(facingRight ? 32 : -32, 10, 14, 14);

    public static bool Overlaps(Vector origin, bool dash, Box target) =>
        Overlaps(origin, Hitbox(dash), target);

    public static bool CanDashCapture(Vector origin, bool facingRight, Box target, bool wall) =>
        !wall && Overlaps(origin, DashProbe(facingRight), target);

    private static Box Shape(int x, int y, int halfWidth, int halfHeight) =>
        new(Vector.NULL_VECTOR, new Vector(x - halfWidth, y - halfHeight), new Vector(x + halfWidth, y + halfHeight));

    // $04:CC5C drops subpixels before comparing the centers and includes exact edge contact.
    private static bool Overlaps(Vector origin, Box local, Box target)
    {
        if (!target.IsValid())
            return false;

        int x = origin.X.Floor(), y = origin.Y.Floor();
        return target.Left.Floor() <= x + local.Right.Floor() && target.Right.Floor() >= x + local.Left.Floor() &&
               target.Top.Floor() <= y + local.Bottom.Floor() && target.Bottom.Floor() >= y + local.Top.Floor();
    }
}
