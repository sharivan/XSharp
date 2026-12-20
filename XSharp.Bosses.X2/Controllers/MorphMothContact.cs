using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>X2 events $3B and $4B use distinct body records but the same damage rows.</summary>
public static class MorphMothContact
{
    public const int ColumnCount = 38;
    public const byte Reflect = 0x80;

    public static byte ContactDamage(bool adult) => adult ? (byte)8 : (byte)4;

    // $06:D300 and $06:D5FD. Shape is a record index, not an animation number.
    public static Box Hitbox(bool adult, int shape, bool right = false)
    {
        if (!adult && (uint)shape < 8)
            return Bounds(0, 0, 10 + shape, 10 + shape);
        return (adult, shape) switch
        {
            (true, 0) => Bounds(right ? 4 : -4, 7, 11, 22),
            (true, 1) => Bounds(right ? 4 : -4, 8, 11, 16),
            (true, 2) => Bounds(0, 7, 25, 10),
            (true, 3) => Bounds(right ? 4 : -4, 2, 14, 31),
            _ => throw new ArgumentOutOfRangeException(nameof(shape))
        };
    }

    public static Box CollisionBox(bool adult, int shape, bool right = false)
    {
        if (!adult && (uint)shape < 8)
            return Bounds(0, -8 - shape, shape == 6 ? 18 : 10 + shape, 8 + shape);
        return (adult, shape) switch
        {
            (true, 0) => Bounds(0, 7, 26, 22),
            (true, 1) => Bounds(0, 8, 26, 16),
            (true, 2) => Bounds(0, 16, 26, 42),
            (true, 3) => Hitbox(true, 3, right),
            _ => throw new ArgumentOutOfRangeException(nameof(shape))
        };
    }

    private static Box Bounds(int x, int y, int rx, int ry) =>
        new(Vector.NULL_VECTOR, new Vector(x - rx, y - ry), new Vector(x + rx, y + ry));

    public static bool Overlaps(bool adult, int shape, bool right, Vector origin, Box target) =>
        target.IsValid() && X2BusterControl.Intersects(Hitbox(adult, shape, right) + origin, target);

    public static bool CanScanWeapons(bool onScreen, bool playerDead, int health) =>
        onScreen && !playerDead && !Defeated(health);

    public static bool Defeated(int healthAfterHit) => (healthAfterHit & 0x7F) == 0;

    public static bool HitFacesRight(int shotVelocityX256, int shotX, int bodyX) =>
        shotVelocityX256 < 0 || shotVelocityX256 == 0 && shotX >= bodyX;

    public static bool IsWeakness(int column) => column is 0x0E or 0x17 or 0x23;

    // $06:F6DB (row $16), $06:F430 (flashing) and $06:F456 (closed).
    public static byte Response(int receiver, int column)
    {
        if ((uint)column >= ColumnCount)
            return 0;
        return receiver switch
        {
            0x16 => column switch
            {
                0x03 or 0x16 => 2,
                0x04 => 16,
                0x07 => Reflect,
                0x0E or 0x23 => 3,
                0x17 => 6,
                0x24 => 7,
                0x25 => 127,
                _ => 1
            },
            5 => column switch { 4 => 8, 7 => Reflect, 0x1D => 1, _ => 0 },
            0 => Reflect,
            _ => 0
        };
    }

    public readonly record struct ResolvedHit(byte WeaponId, byte Damage, bool Reflected)
    {
        public bool Weakness => Damage > 0 && IsWeakness(WeaponId);
    }

    public static ResolvedHit? ResolveHit(int receiver, byte column)
    {
        if (receiver is not (0 or 5 or 0x16) || column >= ColumnCount)
            return null;
        byte code = Response(receiver, column);
        return new ResolvedHit(column, code == Reflect ? (byte)0 : code, code == Reflect);
    }
}
