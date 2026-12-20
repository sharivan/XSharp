using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;
using Shot = XSharp.Bosses.X3.VoltCatfishProjectile;

namespace XSharp.Bosses.X3;

/// <summary>X3 $58 body and $27 projectiles. The body selects a receiver after its action.</summary>
public static class VoltCatfishContact
{
    public const int ColumnCount = 38;
    public const byte Reflect = 0x80;

    // $13:EB30 points to $06:ECF2. The second descriptor has identical extents.
    public static Box Hitbox => Centered(24, 24);
    public static Box CollisionBox => Hitbox;

    private static Box Centered(int x, int y) =>
        new(Vector.NULL_VECTOR, new Vector(-x, -y), new Vector(x, y));

    public static bool Overlaps(Vector origin, Box target) =>
        target.IsValid() && X3BusterControl.Intersects(Hitbox + origin, target);

    // $06:EFF7 and $06:F001. Only the charge pair scans weapons.
    public static Box ProjectileHitbox(Shot kind) => kind switch
    {
        Shot.Single or Shot.FirstVolley or Shot.SecondVolley or Shot.Pulse => Centered(6, 6),
        Shot.Finisher or Shot.ChargePair => Centered(6, 24),
        _ => Box.EMPTY_BOX
    };

    public static bool ProjectileOverlaps(Shot kind, Vector origin, Box target)
    {
        Box local = ProjectileHitbox(kind);
        return local.IsValid() && target.IsValid() && X3BusterControl.Intersects(local + origin, target);
    }

    // $08:AF02..AFA5. Player damage is +$26, distinct from +$27 (HP) and +$12.
    public static byte ProjectileDamage(Shot kind) => kind switch
    {
        Shot.Single or Shot.FirstVolley or Shot.SecondVolley or Shot.Pulse => 2,
        Shot.Finisher => 6,
        Shot.ChargePair => 4,
        _ => 0
    };

    // $04:CB98..CBA8 skips $12 only when +$2F is nonzero.
    public static bool SkipsWeapon(int column) => column == 0x12;
    public static bool StopsWeaponScan(int column) => column is 0x0C or 0x15;
    public static bool IsWeakness(int column) => column is 0x0E or 0x17;

    /// <summary>Raw receiver response at $06:E4A5. A reflection is a reaction, not HP damage.</summary>
    public static byte Response(int receiver, int column)
    {
        if (column is < 0 or >= ColumnCount)
            return 0;

        return receiver switch
        {
            0x01 => column == 0x04 ? Reflect : (byte)0,
            0x0D => column is 0x08 or 0x0C or 0x15 or 0x1E ? (byte)0 : Reflect,
            0x16 => column switch
            {
                0x0C or 0x15 or 0x25 => 0,
                0x09 or 0x0B or 0x0F or 0x1B or 0x1E => Reflect,
                0x02 => 16,
                0x04 => 8,
                0x05 => 4,
                0x17 or 0x1A or 0x1F => 3,
                0x03 or 0x0E or 0x10 or 0x13 or 0x19 or 0x1D or 0x20 or 0x22 => 2,
                _ => 1
            },
            _ => 0
        };
    }

    public readonly record struct ResolvedHit(byte Weapon, byte Damage, bool Reflected)
    {
        // $13:EC7F tests the weapon ID. The body alone applies the two-point reflection penalty.
        public bool Weakness => IsWeakness(Weapon);
    }

    public static ResolvedHit? ResolveHit(int receiver, byte column, bool airborne = false)
    {
        if (receiver is not (0x01 or 0x0D or 0x16) || column >= ColumnCount ||
            StopsWeaponScan(column) || airborne && SkipsWeapon(column))
            return null;

        byte code = Response(receiver, column);
        return new ResolvedHit(column, code == Reflect ? (byte)0 : code, code == Reflect);
    }

    // $13:EBFD..EC12. BVS diverts even a non-weakness reflection away from the player pass.
    public static bool AllowsBodyContact(ResolvedHit? hit) => hit is null or { Damage: 0, Reflected: false };
}
