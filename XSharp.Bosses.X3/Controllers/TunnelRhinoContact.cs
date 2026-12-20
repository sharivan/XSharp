using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Bosses.X3.TunnelRhinoControl;

namespace XSharp.Bosses.X3;

/// <summary>X3 event $55 and projectile $26. Local boxes and native weapon responses.</summary>
public static class TunnelRhinoContact
{
    public const int ColumnCount = 38;
    public const byte Reflect = 0x80;

    // $06:EC87 and $06:EC8C. Only the terrain inset differs between records.
    public static Box Hitbox => new(Vector.NULL_VECTOR, new Vector(-30, -29), new Vector(30, 23));
    public static Box CollisionBox => Hitbox;

    // $06:EFB8, $06:EFC2 and $06:EFCC. Carry uses the descriptor only for terrain.
    public static Box DrillHitbox(Drill drill) => drill.Kind switch
    {
        DrillKind.Carry => Centered(8, 16),
        DrillKind.Spread when drill.Number != 1 => Centered(8, 8),
        _ => Centered(12, 8)
    };

    public static Box DrillCollisionBox(Drill drill) => DrillHitbox(drill);

    private static Box Centered(int x, int y) =>
        new(Vector.NULL_VECTOR, new Vector(-x, -y), new Vector(x, y));

    // $3F:E97C probes the attempted position before $04:C0F7 corrects the rush.
    public static bool Overlaps(Vector origin, Box target) =>
        target.IsValid() && X3BusterControl.Intersects(Hitbox + origin, target);

    // $3F:E7A7..E7C5 still attempts contact after a nonlethal hit.
    public static bool AllowsBodyContact(int remainingHealth, int playerState, bool playerBusy) =>
        remainingHealth > 0 && playerState != 0x74 && !playerBusy;

    // $04:CB98..CBA8. Only the single $12 slot is skipped when +$2F is set.
    public static bool SkipsWeapon(int column) => column == 0x12;
    public static bool StopsWeaponScan(int column) => column is 0x0C or 0x15;
    public static bool IsWeakness(int column) => column is 0x07 or 0x10 or 0x18 or 0x21;

    /// <summary>Raw $06:E4A5 lookup for flash, rush or damaging drill, and ordinary body.</summary>
    public static byte Response(int receiver, int column)
    {
        if (column is < 0 or >= ColumnCount)
            return 0;

        return receiver switch
        {
            0x01 => column == 0x04 ? Reflect : (byte)0,
            0x0D => column is 0x08 or 0x0C or 0x15 or 0x1E ? (byte)0 : Reflect,
            0x18 => column switch
            {
                0x0C or 0x15 or 0x25 => 0,
                0x08 or 0x09 or 0x0E or 0x0F or 0x17 or 0x1B or 0x1E => Reflect,
                0x02 => 16,
                0x04 => 8,
                0x05 => 4,
                0x10 => 5,
                0x07 or 0x1A or 0x1F => 3,
                0x03 or 0x12 or 0x14 or 0x18 or 0x19 or 0x1D or 0x20 or 0x22 => 2,
                _ => 1
            },
            _ => 0
        };
    }

    public readonly record struct ResolvedHit(byte WeaponId, byte Damage, bool Reflected);

    /// <summary>Null excludes a slot. A zero response is still an eligible weapon impact.</summary>
    public static ResolvedHit? ResolveHit(int receiver, byte column, bool airborne = false)
    {
        if (receiver is not (0x01 or 0x0D or 0x18) || column >= ColumnCount ||
            StopsWeaponScan(column) || airborne && SkipsWeapon(column))
            return null;

        byte code = Response(receiver, column);
        return new ResolvedHit(column, code == Reflect ? (byte)0 : code, code == Reflect);
    }
}
