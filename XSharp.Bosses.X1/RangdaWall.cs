using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

public sealed class RangdaWall : Sprite
{
    private EntityReference<RangdaRoom> owner;
    private bool east, closing;
    private int remaining, column;

    internal static EntityReference<RangdaWall> Start(RangdaRoom room, SnesObjectPoolController pool, bool east, bool closing)
    {
        var reference = Engine.Entities.Create<RangdaWall>();
        var wall = reference.Target;
        if (!pool.TryReserveUntilDeath(wall, out _)) throw new InvalidOperationException("Lost Rangda wall slot.");
        wall.owner = Engine.Entities.GetReferenceTo(room);
        wall.east = east;
        wall.closing = closing;
        wall.Origin = room.At(closing ? (east ? 246 : 8) : (east ? 183 : 72), 103);
        wall.Spawn();
        return reference;
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpriteSheetName = "Rangda";
        SetAnimationNames("West", "East");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        SetCurrentAnimationByName(east ? "East" : "West", 0);
        KillOnOffscreen = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        CollisionData = CollisionData.SOLID;
        Velocity = (east == closing ? -1 : 1, 0);
        remaining = closing ? (east ? 63 : 65) : 64;
        column = closing ? 1 : 4;
    }

    protected override Box GetHitbox() => new(Vector.NULL_VECTOR, (-8, -88), (8, 88));
    protected override Box GetCollisionBox() => GetHitbox();
    protected override void DoPhysics() { }

    protected override void OnThink()
    {
        base.OnThink();
        if (owner?.Target is not { Alive: true, MarkedToRemove: false } room) { Kill(); return; }
        // $88:B668 restores a column immediately before moving away from it.
        if (!closing && column > 0 && (remaining & 15) == (east ? 0 : 15))
            WriteColumn(room, column--, null);
        Origin += Velocity;
        if (closing && column <= 4 && ((Origin.X.Floor() - room.RoomLeft) & 15) == (east ? 7 : 8))
            WriteColumn(room, column++, 600);
        var player = Engine.Player;
        if (!player.NoClip)
        {
            var edge = Origin.X + (east ? -16 : 16);
            if (east ? player.Origin.X > edge : player.Origin.X < edge)
                player.Origin = (edge, player.Origin.Y);
        }
        if (--remaining != 0) return;
        if (closing) WriteColumn(room, 4, east ? 599 : 601);
        Kill();
    }

    private void WriteColumn(RangdaRoom room, int index, int? fill)
    {
        int x = (east ? 15 - index : index) * 16;
        for (int y = 0; y < 11; y++)
            room.Replace(x, 16 + y * 16, fill ?? RestoredMap(index, east, y));
    }

    // $84:B953 commands 4..7 restore both 11-cell columns from the inside out.
    internal static int RestoredMap(int column, bool east, int row)
    {
        ReadOnlySpan<byte> maps =
        [
            104,115,120,126,140,154,168,168,192,192,192, 114,115,125,139,153,167,168,168,203,203,203,
            105,116,120,127,141,155,169,181,193,204,213, 107,116,125,138,152,166,180,191,202,212,219,
            106,116,120,128,142,156,170,182,194,205,205, 106,116,125,137,151,165,179,190,201,211,211,
            107,116,120,129,143,157,171,183,195,206,214, 105,116,125,136,150,164,178,189,200,210,218
        ];
        return maps[(column - 1) * 22 + (east ? 11 : 0) + row];
    }
}
