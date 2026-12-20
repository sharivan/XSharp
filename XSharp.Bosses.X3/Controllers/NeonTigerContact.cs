using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X3;

/// <summary>X3 event $56 and hostile projectile $25. Local geometry and weapon response.</summary>
public static class NeonTigerContact
{
    public const int ColumnCount = 38;
    public const byte Reflect = 0x80;

    // $06:ECA1 and $06:ECA6. The terrain descriptor is narrower than the body.
    public static Box Hitbox => Bounds(0, 0, 20, 24);
    public static Box CollisionBox => Bounds(0, 0, 14, 24);

    // $06:EF9A/$06:EFA4/$06:EFAE. The default orientation faces left.
    // Leave right false when the host sprite mirrors the local box itself.
    public static Box ProjectileHitbox(NeonTigerProjectileKind kind, bool right = false) => kind switch
    {
        NeonTigerProjectileKind.Ray => Bounds(0, 0, 8, 8),
        NeonTigerProjectileKind.GroundClaw => Bounds(right ? 26 : -26, -2, 30, 40),
        NeonTigerProjectileKind.AirClaw => Bounds(right ? 26 : -26, -8, 28, 46),
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };

    public static Box ProjectileCollisionBox(NeonTigerProjectileKind kind, bool right = false) =>
        ProjectileHitbox(kind, right);

    private static Box Bounds(int x, int y, int halfWidth, int halfHeight) =>
        new(Vector.NULL_VECTOR, new Vector(x - halfWidth, y - halfHeight), new Vector(x + halfWidth, y + halfHeight));

    public static bool Overlaps(Vector origin, Box target) =>
        target.IsValid() && X3BusterControl.Intersects(Hitbox + origin, target);

    // $13:DEF2. The counter belongs to live shots, not to charge held by X.
    public static bool GuardRequested(bool busterEquipped, bool chargedProjectileActive) =>
        busterEquipped && chargedProjectileActive;

    public static bool IsWeakness(int column) => column is 0x0A or 0x13;
    public static bool SkipsWeapon(int column) => column == 0x12;
    public static bool StopsWeaponScan(int column) => column is 0x0C or 0x15;

    // $06:E855, row $19. A reflected shot and an absorbed shot both debit zero.
    private static ReadOnlySpan<byte> Ordinary =>
    [
        1, 1, 16, 2, 8, 4, 1, 1, 1, 1, 2, Reflect, 0, 1, Reflect, 1,
        1, 1, 1, 4, Reflect, 0, 2, Reflect, 1, 2, 3, 1, Reflect, 2, Reflect, 3,
        2, 1, 2, 1, 1, 0
    ];

    public static byte Response(int receiver, int column)
    {
        if (column is < 0 or >= ColumnCount)
            return 0;

        return receiver switch
        {
            0x01 => column == 0x04 ? Reflect : (byte)0,
            0x0D => column is 0x08 or 0x0C or 0x15 or 0x1E ? (byte)0 : Reflect,
            0x19 => Ordinary[column],
            _ => 0
        };
    }

    public readonly record struct ResolvedHit(byte WeaponId, byte Damage, bool Reflected);

    /// <summary>$04:CB74. A skipped or terminating slot has no hit. Zero-damage contacts still resolve.</summary>
    public static ResolvedHit? ResolveHit(int receiver, byte column, bool airborne = false)
    {
        if (receiver is not (1 or 0x0D or 0x19) || column >= ColumnCount ||
            StopsWeaponScan(column) || airborne && SkipsWeapon(column))
            return null;
        byte response = Response(receiver, column);
        return new ResolvedHit(column, response == Reflect ? (byte)0 : response, response == Reflect);
    }
}
