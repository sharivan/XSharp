using XSharp.Enemies.X1;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

internal static class KuwangerContact
{
    // $86:C58D has separate combat and terrain rectangles. The horn is $86:C319.
    internal static readonly X1TerrainCollider Terrain = new(0, 2, 12, 21, 12);
    internal static Box Hitbox => new(Vector.NULL_VECTOR, new Vector(-10, -14), new Vector(10, 22));
    internal static Box CollisionBox => new(Vector.NULL_VECTOR,
        new Vector(Terrain.X - Terrain.HalfWidth, Terrain.Y - Terrain.HalfHeight),
        new Vector(Terrain.X + Terrain.HalfWidth, Terrain.Y + Terrain.HalfHeight));
    internal static Box HornHitbox => new(Vector.NULL_VECTOR, new Vector(-5, -5), new Vector(5, 5));

    // $84:9E10 indexes relative to $86:EF37. Keep $7F intact, including
    // during the immune interval, until the controller debits HP.
    internal const int ColumnCount = 30;
    internal static byte Response(int row, int column)
    {
        if ((uint)column >= ColumnCount) return 0;
        return row switch
        {
            5 => column == 0x1B ? (byte)127 : (byte)0,
            13 => column switch
            {
                1 or 5 or 6 or >= 17 and <= 23 => 2,
                2 or 3 or 7 => 3,
                4 => 32,
                16 => 4,
                27 => 127,
                _ => 1
            },
            _ => throw new ArgumentOutOfRangeException(nameof(row))
        };
    }

    internal static bool ExtendedHurt(int column) => column is 0x07 or 0x10;

    // $84:9EA4 selects direction from signed velocity, falling back to X
    // only for stationary hits. Equality faces right.
    internal static bool FromRight(int horizontal, int attackerX, int bodyX) =>
        horizontal < 0 || horizontal == 0 && attackerX >= bodyX;

    // $87:8D94, $87:8EB5 and $87:8FF4. Hurt changes the integer X
    // directly, independent of the speed left by the interrupted phase.
    internal static int? WallX(BoomerKuwangerControl body, Func<int, int, CollisionData> materialAt)
    {
        int dx = body.Phase switch
        {
            KuwangerPhase.Dash or KuwangerPhase.Warp => body.Horizontal >> 8,
            KuwangerPhase.Hurt => body.FacingRight ? -2 : 2,
            _ => 0
        };
        if (dx == 0) return null;
        var result = Resolve(body.X, body.Y, dx, materialAt);
        return (result.Contact & 3) != 0 ? result.Origin.X.Floor() : null;
    }

    internal static X1TerrainResult Resolve(int x, int y, int dx, Func<int, int, CollisionData> materialAt) =>
        X1EnemyTerrain.Resolve(new Vector(x + dx, y), (ushort)x, (ushort)y, 0, 0, 0, false, Terrain,
            p => (byte)materialAt(p.X, p.Y));
}
