using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>Native X3 event $53 body receivers and contact geometry. All hitboxes returned here are local.</summary>
public static class BlastHornetContact
{
    public const int ColumnCount = 38;
    public const byte Reflect = 0x80;

    // $04:CB98..CBA8. Hornet sets $2F at $39:9CDF. The two Gravity Well slots end the entire scan.
    public static bool SkipsWeapon(int column) => column == 0x12;
    public static bool StopsWeaponScan(int column) => column is 0x0C or 0x15;

    /// <summary>Raw response after slot eligibility. Reflect sends the projectile down its own reaction path.</summary>
    public static byte Response(int receiver, int column)
    {
        if (column is < 0 or >= ColumnCount)
            return 0;

        // $04:CEDC adds the receiver's relative offset to $06:E4A5.
        if (receiver == 1)
            return column == 4 ? Reflect : (byte)0;
        if (receiver != 0x12)
            return 0;
        return column switch
        {
            0x25 => 0,
            0x0E or 0x17 or 0x1E => Reflect,
            0x02 => 16,
            0x04 => 8,
            0x05 => 4,
            0x0C or 0x13 or 0x15 or 0x1A or 0x1F => 3,
            0x03 or 0x0A or 0x10 or 0x19 or 0x1D or 0x20 or 0x22 => 2,
            _ => 1
        };
    }

    // $39:9E0F. The selector stays at 6 throughout the dive. Flight and return use 4.
    public static bool UsesSplitHitbox(int animation) => animation == 4;

    /// <summary>Use the saved split flag from the last completed player pass and the current facing.</summary>
    public static Box WeaponHitbox(bool split, bool facingRight) => split
        ? Shape(facingRight ? -2 : 2, -6, 18, 18) // $06:EAD1
        : Shape(0, 0, 14, 24);                   // $06:EAC7

    public static Box LowerHitbox(bool facingRight) => Shape(facingRight ? -2 : 2, 22, 10, 14); // $06:EADB

    private static Box Shape(int x, int y, int halfWidth, int halfHeight) =>
        new(Vector.NULL_VECTOR, new Vector(x - halfWidth, y - halfHeight), new Vector(x + halfWidth, y + halfHeight));

    public static bool OverlapsWeapon(Vector origin, bool split, bool facingRight, Box target) =>
        Overlaps(origin, WeaponHitbox(split, facingRight), target);

    /// <summary>Use the current post-action selector. Only the player pass checks the lower part.</summary>
    public static bool OverlapsPlayer(Vector origin, int animation, bool facingRight, Box player)
    {
        bool split = UsesSplitHitbox(animation);
        return (split && Overlaps(origin, LowerHitbox(facingRight), player)) ||
               Overlaps(origin, WeaponHitbox(split, facingRight), player);
    }

    // $04:CC5C compares integer coordinates and accepts exact edge contact.
    private static bool Overlaps(Vector origin, Box local, Box target)
    {
        if (!target.IsValid())
            return false;

        int x = origin.X.Floor(), y = origin.Y.Floor();
        return target.Left.Floor() <= x + local.Right.Floor() && target.Right.Floor() >= x + local.Left.Floor() &&
               target.Top.Floor() <= y + local.Bottom.Floor() && target.Bottom.Floor() >= y + local.Top.Floor();
    }
}
