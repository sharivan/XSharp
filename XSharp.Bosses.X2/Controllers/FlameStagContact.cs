using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Shape = XSharp.Bosses.X2.FlameStagControl.Shape;

namespace XSharp.Bosses.X2;

/// <summary>X2 event $38 body. Contact is evaluated after motion, before the weapon scan.</summary>
public static class FlameStagContact
{
    public const int ColumnCount = 38;
    public const byte Reflect = 0x80;

    // $06:D044..D06B. Each ten-byte pair has a body descriptor followed by terrain.
    public static Box Hitbox(Shape shape) => shape switch
    {
        Shape.Standing => Bounds(5, 17, 22),
        Shape.Air => Bounds(-3, 13, 12),
        Shape.Dash => Bounds(8, 13, 12),
        Shape.Carry => Bounds(-2, 25, 29),
        _ => throw new ArgumentOutOfRangeException(nameof(shape))
    };

    public static Box CollisionBox(Shape shape) => shape switch
    {
        Shape.Standing or Shape.Air or Shape.Dash or Shape.Carry => Bounds(5, 10, 19),
        _ => throw new ArgumentOutOfRangeException(nameof(shape))
    };

    private static Box Bounds(int y, int w, int h) =>
        new(Vector.NULL_VECTOR, new Vector(-w, y - h), new Vector(w, y + h));

    public static bool Overlaps(Shape shape, Vector origin, Box target) =>
        target.IsValid() && X2BusterControl.Intersects(Hitbox(shape) + origin, target);

    // $08:D752/D963. A non-damaging contact during the catch can still set +$3A.
    public static bool CanGrab(bool onScreen, bool playerCanBeCaptured, bool damageImmune) =>
        onScreen && playerCanBeCaptured && !damageImmune;

    // $04:C785 calls $08:F625 after moving and consumes last tick's +$3A.
    public static bool CanCatch(bool previousContact, bool facingRight, int bodyX, int playerX) =>
        previousContact && facingRight == (bodyX < playerX);

    // $04:C0BE tests the raw player health byte. A fresh lethal contact leaves
    // $80 until the player update, so use the death state from before contact.
    public static bool CanScanWeapons(bool onScreen, bool playerDead, int health) =>
        onScreen && !playerDead && !Defeated(health);

    public static bool Defeated(int healthAfterHit) => (healthAfterHit & 0x7F) == 0;

    // $08:DB39 sets $1F2D for a leftward shot or a stationary hit from the right.
    public static bool HitFacesRight(int shotVelocityX256, int shotX, int bodyX) =>
        shotVelocityX256 < 0 || shotVelocityX256 == 0 && shotX >= bodyX;

    public static int Receiver(int flash) => flash == 0 ? 14 : 5;
    public static bool IsWeakness(int column) => column is 0x08 or 0x11;

    // $06:F61D. Only native X2 weapon columns index this table. Cross-game
    // attacks such as the X3 saber use the host's boss policy instead.
    private static ReadOnlySpan<byte> Ordinary =>
    [
        1, 1, 1, 2, 8, 2, 2, Reflect, 2, 1, 1, 2, 1, 1, 1, 1,
        1, 2, 1, 1, 2, 1, 1, 1, 1, 1, 1, 1, 3, 2, 1, 1,
        1, 5, 1, 1, 7, 127
    ];

    public static byte Response(int receiver, int column)
    {
        if ((uint)column >= ColumnCount)
            return 0;

        return receiver switch
        {
            14 => Ordinary[column],
            5 => column switch { 4 => 8, 7 => Reflect, 0x1D => 1, _ => 0 },
            _ => 0
        };
    }

    public readonly record struct ResolvedHit(byte WeaponId, byte Damage, bool Reflected);

    public static ResolvedHit? ResolveHit(int receiver, byte column)
    {
        if (receiver is not (14 or 5) || column >= ColumnCount)
            return null;
        byte code = Response(receiver, column);
        return new ResolvedHit(column, code == Reflect ? (byte)0 : code, code == Reflect);
    }
}
