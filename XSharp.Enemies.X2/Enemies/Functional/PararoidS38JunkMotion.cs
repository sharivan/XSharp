using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Enemies.X2;

/// <summary>The movement and sound gates of the linked type 14/00 chassis.</summary>
[Serializable]
internal sealed class PararoidS38JunkMotion(Vector origin, Direction facing = Direction.LEFT)
{
    private enum Phase : byte
    {
        Parked, Waking = 2, Emerging = 4, Fighting = 6
    }
    private enum Action : byte
    {
        Select = 2, ShortJump = 4, LongJump = 6, TrackJump = 8, BackJump = 10, Shoot = 12, Wait = 14
    }

    // $06:C3D2 and $06:C3EA. The first table selects a script start,
    // and the final Select entry in each script chooses the next script.
    private static readonly byte[] Openers =
    [
        0, 0, 7, 7, 7, 13, 13, 17,
        0, 4, 7, 15, 15, 9, 13, 17,
        0, 0, 4, 15, 9, 11, 11, 17
    ];
    private static readonly Action[] Actions =
    [
        Action.ShortJump, Action.ShortJump, Action.LongJump, Action.Select,
        Action.TrackJump, Action.BackJump, Action.Select, Action.ShortJump, Action.Select,
        Action.LongJump, Action.Select, Action.TrackJump, Action.Select, Action.BackJump, Action.Select,
        Action.Shoot, Action.Select, Action.Wait, Action.Select
    ];

    private Phase phase;
    private Action action;
    private int timer;
    private int script;
    private int scriptStep;
    private int horizontal;
    private int upward;
    private int shake = 2;
    private int emergence;
    internal enum Drop { None, Arms, Sides, Guard, TrySides, TryArms }
    private const int SideDelay = 60, GuardDelay = SideDelay + 30;
    private const int FreeDelay = GuardDelay + 40, HeaderExpiry = FreeDelay + 128;
    [XSharp.Serialization.NamedSnapshotOnly] private bool releasePending;
    [field: XSharp.Serialization.NamedSnapshotOnly] internal Drop RequestedDrop { get; private set; }
    [XSharp.Serialization.NamedSnapshotOnly] private int releaseClock;

    // $04:85D6 consumes the acceptance bit on each dispatch. The receiver
    // posts its own signal later in the enemy pass, after any current jump.
    internal void RequestRelease() => releasePending = true;
    internal bool Dismantling => releaseClock != 0;
    internal int ReleaseAge => releaseClock - 1;
    internal bool LoweringFeet => ReleaseAge >= GuardDelay;
    internal bool ReleaseBody => ReleaseAge == FreeDelay;
    internal bool Retired => ReleaseAge > HeaderExpiry;

    private void AcceptRelease()
    {
        if (!releasePending) return;
        releasePending = false;
        releaseClock = 1;
    }

    private void Dismantle()
    {
        if (Retired) return;
        releaseClock++;
        RequestedDrop = ReleaseAge switch
        {
            1 => Drop.Arms,
            SideDelay => Drop.Sides,
            GuardDelay => Drop.Guard,
            _ => Drop.None
        };
        // The first descending update initializes and consumes one step
        // of the forty-update timer. The following 128 include the step
        // on which $00:DB5C clears the header, before the final draw.
        if (ReleaseAge is <= GuardDelay or > HeaderExpiry) return;
        horizontal = 0;
        upward = -128;
        Origin += Velocity;
    }

    internal Vector Origin { get; private set; } = origin;
    internal Vector Velocity => (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
    internal Direction Facing { get; private set; } = facing;
    internal int Pose { get; private set; } = 2;
    internal int NativeState => (int) phase;
    internal int NativeAction => phase == Phase.Emerging ? emergence : (int) action;
    internal int NativeStep
    {
        get; private set;
    }
    internal bool Fighting => phase == Phase.Fighting;

    internal byte Advance(int playerX, int cameraY, byte tick, Func<ushort> draw, Func<Vector, CollisionData> collisionAt,
        Func<bool> fire, int gravity = 64)
    {
        RequestedDrop = Drop.None;
        if (Dismantling)
        {
            Dismantle();
            return 0;
        }
        switch (phase)
        {
            case Phase.Parked:
                phase = Phase.Waking;
                timer = 60;
                return 0;
            case Phase.Waking:
                if (--timer == 0)
                    phase = Phase.Emerging;
                return 0;
            case Phase.Emerging:
                Emerge(cameraY, tick, collisionAt);
                return 0;
        }

        if (action is 0 or Action.Select)
        {
            int distance = playerX - Origin.X.Floor();
            Face(distance);
            int unsignedDistance = System.Math.Abs(distance);
            int band = unsignedDistance < 48 ? 0 : unsignedDistance < 104 ? 8 : 16;
            script = Openers[band + (draw() & 7)];
            scriptStep = 0;
            action = Actions[script];
            return 0;
        }
        if (action is Action.Wait or Action.Shoot)
        {
            byte cue = WaitOrFire(fire);
            AcceptRelease();
            return cue;
        }
        return Jump(playerX, draw, collisionAt, gravity);
    }

    private void Emerge(int cameraY, byte tick, Func<Vector, CollisionData> collisionAt)
    {
        if (emergence == 0)
        {
            emergence = 2;
            upward = 0x80;
            timer = 128;
        }
        switch (emergence)
        {
            case 2:
                if (--timer == 0)
                    emergence = 4;
                break;
            case 4:
                Origin += Velocity;
                if (Origin.Y.Floor() + 1 - cameraY < 226)
                    emergence = 6;
                break;
            case 6:
                Origin += Velocity;
                var point = Origin.RoundToFloor();
                if (collisionAt(point + (0, -2)) == CollisionData.NONE && collisionAt(point + (5, 41)) == CollisionData.NONE)
                {
                    phase = Phase.Fighting;
                }
                break;
        }
        if ((tick & 4) != 0)
            return;
        Origin += (shake, 0);
        shake = -shake;
    }

    private byte Jump(int playerX, Func<ushort> draw, Func<Vector, CollisionData> collisionAt, int gravity)
    {
        bool longJump = action == Action.LongJump;
        int fall = longJump ? 8 : 6;
        switch (NativeStep)
        {
            case 0:
                PrepareJump(playerX);
                break;
            case 2:
                Pose = 4;
                if (--timer == 0)
                {
                    NativeStep = 4;
                    return 0x31;
                }
                break;
            case 4:
                Pose = 6;
                Direction risingContact = Move(collisionAt, gravity);
                if ((risingContact & (Direction.LEFT | Direction.RIGHT)) != 0)
                    horizontal = 0;
                if ((risingContact & Direction.UP) != 0)
                    upward = 0;
                if (upward < 0 || (risingContact & Direction.UP) != 0)
                {
                    NativeStep = 6;
                    timer = 16;
                }
                break;
            case 6 when longJump:
                Face(playerX - Origin.X.Floor());
                if (--timer == 0)
                {
                    upward = gravity;
                    horizontal = gravity * Facing.GetHorizontalSignal();
                    NativeStep = fall;
                }
                break;
            case var value when value == fall:
                Pose = 8;
                if (longJump)
                    horizontal += gravity * Facing.GetHorizontalSignal();
                Direction fallingContact = Move(collisionAt, gravity);
                if ((fallingContact & Direction.DOWN) != 0)
                {
                    NativeStep = fall + 2;
                    timer = 64;
                    return 0x32;
                }
                if ((fallingContact & (Direction.LEFT | Direction.RIGHT)) != 0)
                    horizontal = 0;
                break;
            case 10 when longJump:
                // $04:8821 first tries the sides, arms or guard. A failed
                // choice continues down the chain in the component pass.
                RequestedDrop = (draw() & 15) switch
                {
                    0 or 1 => Drop.TrySides,
                    2 => Drop.TryArms,
                    3 => Drop.Guard,
                    _ => Drop.None
                };
                NativeStep = 12;
                break;
            case var value when value == fall + 2 + (longJump ? 2 : 0):
                Pose = 10;
                if (--timer == 0)
                    NativeStep += 2;
                break;
            default:
                NextAction();
                break;
        }
        return 0;
    }

    private void PrepareJump(int playerX)
    {
        int direction = Facing.GetHorizontalSignal();
        int distance = playerX - Origin.X.Floor();
        (horizontal, upward) = action switch
        {
            Action.LongJump => (272 * direction, 1940),
            Action.TrackJump => ((distance - (distance >= 0 ? 54 : -54)) * 8, 1024),
            Action.BackJump => (-320 * direction, 1312),
            _ => (140 * direction, 1312)
        };
        if (action == Action.ShortJump)
            Pose = 2;
        NativeStep = 2;
        timer = 16;
    }

    private Direction Move(Func<Vector, CollisionData> collisionAt, int gravity)
    {
        // $04:85C9 loads $06:C3CF[$1F53] on each combat update.
        upward -= gravity;
        var before = Origin.RoundToFloor();
        Vector desired = Origin + Velocity;
        var next = desired.RoundToFloor();
        var fraction = desired - next;
        int x = next.X.Floor(), y = next.Y.Floor();
        int xSign = (next.X - before.X).Signal;
        int ySign = upward > 0 ? -1 : 1;
        int center = 4 * Facing.GetHorizontalSignal();
        const int halfWidth = 16;
        const int halfHeight = 41;
        Direction contact = Direction.NONE;

        if (xSign != 0)
        {
            // The native box probes center and the two ends on the moving edge.
            int edge = center + xSign * halfWidth;
            int oldEdge = before.X.Floor() + edge;
            int newEdge = x + edge;
            if (EnteredSolid(oldEdge, newEdge, y) || EnteredSolid(oldEdge, newEdge, y - halfHeight) ||
                EnteredSolid(oldEdge, newEdge, y + halfHeight))
            {
                x = BeforeBoundary(newEdge, xSign) - edge;
                contact |= xSign < 0 ? Direction.LEFT : Direction.RIGHT;
            }
        }

        int foot = y + ySign * halfHeight;
        int centerX = x + center;
        if (Solid(centerX, foot) || Solid(centerX - halfWidth, foot) || Solid(centerX + halfWidth, foot))
        {
            y = BeforeBoundary(foot, ySign) - ySign * halfHeight;
            contact |= ySign < 0 ? Direction.UP : Direction.DOWN;
        }

        // $08:CD5E corrects the integer coordinate and leaves its fraction in place.
        Origin = new Vector(x, y) + fraction;
        return contact;

        bool Solid(int px, int py) => collisionAt((px, py)).IsSolidBlock();
        bool EnteredSolid(int previousX, int nextX, int py) => !Solid(previousX, py) && Solid(nextX, py);
    }

    private static int BeforeBoundary(int point, int sign)
    {
        return (point & ~15) + (sign < 0 ? 16 : -1);
    }

    private byte WaitOrFire(Func<bool> fire)
    {
        if (NativeStep == 0)
        {
            NativeStep = 2;
            if (action == Action.Shoot)
            {
                bool launched = fire();
                timer = launched ? 60 : 1;
                return launched ? (byte) 0x13 : (byte) 0;
            }
            Pose = 2;
            timer = 39; // The initial update advances the native 40-update timer.
        }
        else if (NativeStep == 2)
        {
            if (--timer == 0)
                NativeStep = 4;
        }
        else
            NextAction();
        return 0;
    }

    private void NextAction()
    {
        action = Actions[script + ++scriptStep];
        AcceptRelease();
        NativeStep = 0;
    }

    private void Face(int distance)
    {
        Facing = distance >= 0 ? Direction.RIGHT : Direction.LEFT;
    }
}
