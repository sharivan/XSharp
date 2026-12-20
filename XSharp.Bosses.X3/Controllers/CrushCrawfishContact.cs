using XSharp.Engine;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>X3 event $54. Both dashes probe the player with the ordinary body after moving.</summary>
public static class CrushCrawfishContact
{
    public const int ColumnCount = 38;
    public const byte Reflect = 0x80;

    // $06:EC65 and $06:EC6A. The trailing terrain inset affects probes, not the rectangle.
    public static Box Hitbox => new(Vector.NULL_VECTOR, new Vector(-34, -24), new Vector(34, 24));
    public static Box CollisionBox => Hitbox;

    public static bool Overlaps(Vector origin, Box target) =>
        target.IsValid() && X3BusterControl.Intersects(Hitbox + origin, target);

    // $08:85EF..8607 produces $AC. $03:D695 counts at most one new press per update.
    public static bool EscapeInput(Keys current, Keys previous) => (current & ~previous) != Keys.NONE;

    // $04:CB98..CBA8. +$2F disables only the single $12 slot.
    public static bool SkipsWeapon(int column) => column == 0x12;
    public static bool StopsWeaponScan(int column) => column is 0x0C or 0x15;
    public static bool IsWeakness(int column) => column is 0x09 or 0x0F or 0x1B or 0x12;

    /// <summary>Raw $06:E4A5 lookup for body, recovery and detached claw.</summary>
    public static byte Response(int receiver, int column)
    {
        if (column is < 0 or >= ColumnCount)
            return 0;

        return receiver switch
        {
            0x01 => column == 0x04 ? Reflect : (byte)0,
            0x0D => column is 0x08 or 0x0C or 0x15 or 0x1E ? (byte)0 : Reflect,
            0x17 => column switch
            {
                0x0C or 0x15 or 0x25 => 0,
                0x08 or 0x0A or 0x0E or 0x11 or 0x13 or 0x17 or 0x1E => Reflect,
                0x02 => 16,
                0x04 => 8,
                0x05 => 4,
                0x09 or 0x0F or 0x12 or 0x1A or 0x1F => 3,
                0x03 or 0x16 or 0x19 or 0x1B or 0x1D or 0x20 or 0x22 => 2,
                _ => 1
            },
            _ => 0
        };
    }

    public readonly record struct ResolvedHit(byte WeaponId, byte Damage, bool Reflected);

    public static ResolvedHit? ResolveHit(int receiver, byte column, bool airborne = false)
    {
        if (receiver is not (0x01 or 0x0D or 0x17) || column >= ColumnCount ||
            StopsWeaponScan(column) || airborne && SkipsWeapon(column))
            return null;

        byte code = Response(receiver, column);
        return new ResolvedHit(column, code == Reflect ? (byte)0 : code, code == Reflect);
    }

    // $03:D1F3 tests BMI and BNE only. $04:CFEC returns zero even with overflow set.
    public static bool AllowsBodyContact(ResolvedHit? hit) => hit is null or { Damage: 0 };
}
