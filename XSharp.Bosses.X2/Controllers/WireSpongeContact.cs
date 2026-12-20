using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X2;

/// <summary>Wire Sponge, X2 event $23. The host resolves contacts after the current action.</summary>
public static class WireSpongeContact
{
    public enum Shape { Standing, Pull, Ceiling }
    public const int ColumnCount = 38;
    public const byte Reflect = 0x80;

    // $06:C989/C993/C99D. Offsets are authored facing left. Mirror once.
    public static Box Hitbox(Shape shape, bool right = false) => shape switch
    {
        Shape.Standing => Bounds(0, 0, 17, 25),
        Shape.Pull => Bounds(right ? 8 : -8, -4, 14, 23),
        Shape.Ceiling => Bounds(right ? 1 : -1, -3, 14, 29),
        _ => throw new ArgumentOutOfRangeException(nameof(shape))
    };

    public static Box CollisionBox(Shape shape, bool right = false) =>
        Hitbox(shape == Shape.Pull ? Shape.Standing : shape, right);

    private static Box Bounds(int x, int y, int width, int height) =>
        new(Vector.NULL_VECTOR, new Vector(x - width, y - height), new Vector(x + width, y + height));

    public static bool Overlaps(Shape shape, bool right, Vector origin, Box target) =>
        target.IsValid() && X2BusterControl.Intersects(Hitbox(shape, right) + origin, target);

    // $04:9CC4 and $08:D79A. Player death suppresses the scan, player blinking does not.
    public static bool CanScanWeapons(bool onScreen, bool playerDead, int health) =>
        onScreen && !playerDead && !Defeated(health);

    public static bool Defeated(int healthAfterHit) => (healthAfterHit & 0x7F) == 0;

    public static bool HitFacesRight(int shotVelocityX256, int shotX, int bodyX) =>
        shotVelocityX256 < 0 || shotVelocityX256 == 0 && shotX >= bodyX;

    public static bool IsWeakness(int column) => column is 0x0B or 0x14;

    // $04:A507 selects row zero. $04:9CD1 leaves it in effect until the action ends.
    public static int Receiver(int flash, bool chargingShield) => chargingShield ? 0 : flash == 0 ? 9 : 5;

    // $06:F560, addressed via receiver 9 at $06:F3A4.
    private static ReadOnlySpan<byte> Ordinary =>
    [
        1, 1, 1, 2, 16, 2, 2, Reflect, 1, 1, 1, 2, 1, 1, 2, 1,
        1, 1, 2, 1, 5, 1, 2, 1, 1, 1, 1, 1, 1, 2, 3, 2,
        2, 1, 5, 1, 7, 127
    ];

    public static byte Response(int receiver, int column)
    {
        if ((uint)column >= ColumnCount)
            return 0;
        return receiver switch
        {
            9 => Ordinary[column],
            5 => column switch { 4 => 8, 7 => Reflect, 0x1D => 1, _ => 0 },
            0 => Reflect,
            _ => 0
        };
    }

    public readonly record struct ResolvedHit(byte WeaponId, byte Damage, bool Reflected);

    public static ResolvedHit? ResolveHit(int receiver, byte column)
    {
        if (receiver is not (0 or 5 or 9) || column >= ColumnCount)
            return null;
        byte code = Response(receiver, column);
        return new ResolvedHit(column, code == Reflect ? (byte)0 : code, code == Reflect);
    }
}
