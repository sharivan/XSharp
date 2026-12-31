using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Bosses.X1;

public sealed class RangdaWall : Sprite, IPlayerSolidContactSource
{
    private EntityReference<RangdaRoom> owner;
    private bool east, closing, front;
    private int remaining, column;

    private Direction blocking, wallJump;
    protected override byte? OriginalObjectQueue => 4;
    protected override int? ObjectSubmissionIndex => CameraEventSlotAddress == 0 ? owner?.Target?.SubmissionIndex(this) : null;
    public override byte? OriginalObjectPriority => front ? (byte)3 : (byte)2;
    public override byte? OriginalObjectPalette => 7;

    // $88:B604 raises the edge as soon as the first filler column
    // is stamped. $B684 lowers it on the final restoration.
    private void SetFront(bool value)
    {
        if (value == front) return;
        front = value;
        Layer = front ? 1 : 0;
    }

    public PlayerSolidContact GetPlayerSolidContact(Player player) => player == Engine.Player
        ? new(blocking, wallJump) : default;

    // $88:B610 clamps the integer coordinate only. An airborne player
    // keeps a one-pixel overlap. $88:B5A9 then tests the wider $D579
    // descriptor with both axes, independently of that correction.
    private void ResolvePlayer()
    {
        blocking = wallJump = Direction.NONE;
        if (Engine.Player is not { Alive: true, Dying: false, NoClip: false } player) return;
        var correction = Contact(Origin, east, player.Origin.X.Floor(), player.Landed, player.Hitbox);
        if (correction.Offset != 0) player.Origin += new Vector(correction.Offset, 0);
        blocking = correction.Contact.BlockingSides;
        wallJump = correction.Contact.WallJumpSide;
    }

    internal static (int Offset, PlayerSolidContact Contact) Contact(
        Vector origin, bool east, int playerX, bool landed, Box box)
    {
        int x = origin.X.Floor(), y = origin.Y.Floor();
        int edge = x + (east ? -16 : 16);
        var blocked = Direction.NONE;
        int offset = 0;
        if (east ? playerX >= edge : playerX <= edge)
        {
            if (!landed) edge += east ? 1 : -1;
            offset = edge - playerX;
            blocked = east ? Direction.RIGHT : Direction.LEFT;
            box += new Vector(offset, 0);
        }
        var jump = Direction.NONE;
        if (box.Left.Floor() <= x + 22 && box.Right.Floor() >= x - 22 &&
            box.Top.Floor() <= y + 88 && box.Bottom.Floor() >= y - 88)
            jump = box.Center.X.Floor() > x ? Direction.LEFT : Direction.RIGHT;
        return (offset, new(blocked, jump));
    }

    internal static EntityReference<RangdaWall> Start(RangdaRoom room, SnesObjectPoolController pool, bool east, bool closing)
    {
        var reference = Engine.Entities.Create<RangdaWall>();
        var wall = reference.Target;
        var origin = room.At(closing ? (east ? 246 : 8) : (east ? 183 : 72), 103);
        if (!pool.TryAdmitX1Actor(wall, origin)) throw new InvalidOperationException("Lost Rangda wall slot.");
        wall.owner = Engine.Entities.GetReferenceTo(room);
        wall.east = east;
        wall.closing = closing;
        wall.SetFront(!closing);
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
        // The wall already resolves the player's position and side flags.
        // Ordinary platform transport would move the player a second time.
        CollisionData = CollisionData.NONE;
        blocking = wallJump = Direction.NONE;
        MirrorAnimationFromDirection = false;
        CurrentAnimation.Mirrored = east;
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
        {
            WriteColumn(room, column--, null);
            if (column == 0) SetFront(false);
        }
        Origin += Velocity;
        if (closing && column <= 4 && ((Origin.X.Floor() - room.RoomLeft) & 15) == (east ? 7 : 8))
        {
            SetFront(true);
            WriteColumn(room, column++, 600);
        }
        ResolvePlayer();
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
