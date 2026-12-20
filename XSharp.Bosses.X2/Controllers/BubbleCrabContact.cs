using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
using Receiver = XSharp.Bosses.X2.BubbleCrabControl.Receiver;

namespace XSharp.Bosses.X2;

/// <summary>X2 $1E body and barrier, $09 bubbles and $25 summons.
/// Contact and terrain use consecutive five-byte records in bank $06.</summary>
public static class BubbleCrabContact
{
    public const int ColumnCount = 38;
    public const byte Reflect = 0x80;

    private static Box Bounds(int x, int y, int rx, int ry) =>
        new(Vector.NULL_VECTOR, new Vector(x - rx, y - ry), new Vector(x + rx, y + ry));

    // $06:C644/C64E/C6A0. Guard expands only the combat box.
    public static Box Hitbox(bool barrier, bool expanded, bool right = false) =>
        barrier ? Bounds(0, 0, 28, 28) :
        expanded ? Bounds(right ? 3 : -3, -13, 22, 29) : CollisionBox(right);

    public static Box Hitbox(Receiver receiver) =>
        Hitbox(receiver.Barrier, receiver.Expanded, receiver.Right);

    public static Box CollisionBox(bool right) => Bounds(right ? 2 : -2, 0, 16, 16);

    public static bool Overlaps(Receiver receiver, Box target) =>
        target.IsValid() && X2BusterControl.Intersects(
            Hitbox(receiver) + new Vector((short)(receiver.X >> 8), (short)(receiver.Y >> 8)), target);

    // $06:DEB6/DEC0/DECA and $06:C9F0 have no horizontal offset.
    public static Box ChildHitbox(int id, int subtype = 0, bool right = false) => (id, subtype) switch
    {
        (9, 0) => Bounds(0, 0, 14, 9),
        (9, 4) or (0x25, _) => Bounds(0, -1, 8, 6),
        (9, 6) => Bounds(0, 0, 12, 12),
        _ => throw new ArgumentOutOfRangeException(nameof(id))
    };

    public static Box ChildCollisionBox(int id, int subtype = 0, bool right = false) =>
        ChildHitbox(id, subtype, right);

    public static int ChildInset(int id, int subtype = 0) => id == 9 && subtype == 0 ? 0 : 3;

    public static byte ChildResponse(int id, int subtype, int column) => (id, subtype) switch
    {
        (9, 0 or 4 or 6) => Response(3, column),
        (0x25, _) => Response(8, column),
        _ => 0
    };

    public static bool Defeated(int healthAfterHit) => (healthAfterHit & 0x7F) == 0;

    public static bool HitFacesRight(int shotVelocityX256, int shotX, int bodyX) =>
        shotVelocityX256 < 0 || shotVelocityX256 == 0 && shotX >= bodyX;

    // $08:DA9B indexes each row independently via $06:F3A4. Row 11
    // starts only 37 bytes before row 12, so its last column reflects.
    public static byte Response(int receiver, int column)
    {
        if ((uint)column >= ColumnCount) return 0;
        return receiver switch
        {
            3 => WireSpongeProjectile.Response(column), // Shared $06:F4C8.
            5 => column switch { 4 => 8, 7 => Reflect, 29 => 1, _ => 0 },
            8 => column switch
            {
                3 or 5 or 6 or 29 => 2,
                4 => 16,
                7 => Reflect,
                10 => 3,
                19 => 4,
                36 => 7,
                37 => 127,
                _ => 1
            },
            11 => column switch
            {
                1 or 5 or 6 => 6,
                2 => 12,
                3 => 9,
                4 => 16,
                7 or 37 => Reflect,
                10 or 19 or 36 => 127,
                35 => 7,
                _ => 3
            },
            _ => 0
        };
    }
}
