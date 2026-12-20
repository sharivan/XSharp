using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>X3 event $57. The actor supplies the post-action receiver and the previous visibility flag.</summary>
public static class ToxicSeahorseContact
{
    public const int ColumnCount = 38;
    public const byte Reflect = 0x80;

    // $13:E570 loads $06:ECE0 once. Liquid moves the origin by a page without changing either box.
    public static Box Hitbox => new(Vector.NULL_VECTOR, new Vector(-30, -29), new Vector(30, 25));
    public static Box CollisionBox => Hitbox; // $06:ECE5

    public static bool Overlaps(Vector origin, Box target) =>
        target.IsValid() && X3BusterControl.Intersects(Hitbox + origin, target);

    // $04:CB98..CBA8. Column $12 skips one slot only when +$2F is set.
    public static bool SkipsWeapon(int column) => column == 0x12;
    public static bool StopsWeaponScan(int column) => column is 0x0C or 0x15;

    // $13:E660 checks these only for accepted, nonlethal damage outside stagger.
    public static bool IsWeakness(int column) => column is 0x0D or 0x16 or 0x21;

    /// <summary>Raw response from the three rows reached via $04:CEDC and $06:E4A5.</summary>
    public static byte Response(int receiver, int column)
    {
        if (column is < 0 or >= ColumnCount)
            return 0;

        return receiver switch
        {
            0x01 => column == 0x04 ? Reflect : (byte)0,
            0x0D => column is 0x08 or 0x0C or 0x15 or 0x1E ? (byte)0 : Reflect,
            0x15 => column switch
            {
                0x0C or 0x15 or 0x25 => 0,
                0x0E or 0x17 or 0x1E => Reflect,
                0x02 => 16,
                0x04 => 8,
                0x05 => 4,
                0x16 => 5,
                0x0D or 0x1A or 0x1F => 3,
                0x03 or 0x0F or 0x19 or 0x1D or 0x20 or 0x22 => 2,
                _ => 1
            },
            _ => 0
        };
    }

    public readonly record struct ResolvedHit(byte Weapon, byte Damage, bool Reflected);

    /// <summary>Resolve one overlap after scan eligibility. A blocked shot still ends the search.</summary>
    public static ResolvedHit? ResolveHit(int receiver, byte column, bool airborne = false)
    {
        if (receiver is not (0x01 or 0x0D or 0x15) || column >= ColumnCount ||
            StopsWeaponScan(column) || airborne && SkipsWeapon(column))
            return null;

        byte code = Response(receiver, column);
        return new ResolvedHit(column, code == Reflect ? (byte)0 : code, code == Reflect);
    }

    // $04:CFEC returns zero with overflow set. $13:E652 tests negative and zero only,
    // so reflection still permits the passive player check on a live, visible body.
    public static bool AllowsBodyContact(ResolvedHit? hit) => hit is null or { Damage: 0 };
}
