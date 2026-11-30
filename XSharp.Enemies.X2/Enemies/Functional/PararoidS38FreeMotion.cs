using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Detached type-12 actions from $01:C48F through $01:C822.</summary>
[XSharp.Serialization.Serializable]
internal sealed class PararoidS38FreeMotion
{
    private static readonly byte[] Starts = [0, 0, 0, 0, 4, 4, 6, 6, 6, 6, 6, 6, 6, 6, 9, 9];
    private static readonly byte[] Program = [2, 2, 4, 0, 2, 0, 6, 8, 0, 10, 0, 12, 0];
    private static readonly int[] Delays = [32, 64, 64, 128];
    private static readonly int[] ExitSpeeds = [224, 304, 480, 480];
    private static readonly int[] ExitProbes = [48, 64, 96, 96];
    private int horizontal;
    private int upward;
    private int timer;
    internal Vector Origin
    {
        get; private set;
    }
    internal Vector Velocity => (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
    internal Direction Facing
    {
        get; private set;
    }
    internal int Action
    {
        get; private set;
    }
    internal int Step
    {
        get; private set;
    }
    internal int Gate
    {
        get; private set;
    }
    internal int Script
    {
        get; private set;
    }
    internal int Cursor
    {
        get; private set;
    }
    internal NativeSpriteAnimation Animation { get; } = new();
    internal bool Rebuild => Action == 8 && Step == 6;

    internal PararoidS38FreeMotion(Vector origin, Direction facing, int script)
    {
        Script = script;
        Restart(origin, facing);
    }

    internal void Restart(Vector origin, Direction facing)
    {
        Origin = origin;
        Facing = facing;
        Action = 4;
        Step = Gate = horizontal = upward = 0;
        Set(0x18);
        Animate();
    }

    internal void Advance(int playerX, Vector camera, Func<ushort> draw, Func<Vector, CollisionData> collisionAt,
        Func<Vector, bool>? spawnDebris = null)
    {
        if (Rebuild)
            return;
        switch (Action)
        {
            case 0:
                Face(playerX);
                Cursor = 0;
                Script = Starts[(draw() >> 8) & 15];
                Action = Program[Script];
                break;
            case 2 or 4 or 6 when Step == 0:
                horizontal = 320 * Facing.GetHorizontalSignal();
                upward = Action == 2 ? 1024 : 1280;
                Set(0x0D);
                Step = 2;
                break;
            case 2 or 4 or 6 when Step == 2:
                Rise(camera, collisionAt);
                break;
            case 2 or 4 when Step == 4:
                var contact = Move(collisionAt);
                if ((contact & Direction.DOWN) != 0)
                {
                    Set(0x0E);
                    Step = 6;
                }
                else
                {
                    if ((contact & (Direction.LEFT | Direction.RIGHT)) != 0)
                        horizontal = 0;
                    upward = System.Math.Max(upward, -2048);
                    Animate();
                }
                break;
            case 2 or 4:
                Animate();
                if ((Animation.Flags & 128) != 0)
                {
                    Face(playerX);
                    Next();
                    Set(0x18);
                }
                break;
            case 6:
                Exit(camera, draw);
                break;
            case 8:
                Descend(camera, draw, spawnDebris);
                break;
            case 10:
                if (Step == 0)
                {
                    Set(0x18);
                    timer = 40;
                    Step = 2;
                }
                if (--timer == 0)
                    Next();
                break;
        }
        Animate();
    }

    private void Rise(Vector camera, Func<Vector, CollisionData> collisionAt)
    {
        if (Gate == 0)
        {
            Gate = 2;
            if (Outside(camera, 64))
            {
                Facing = Facing.Oposite();
                horizontal = -horizontal;
            }
        }
        if (Gate == 2)
        {
            if ((Animation.Flags & 64) != 0)
                Gate = 4;
            return;
        }
        var contact = Move(collisionAt);
        if ((contact & (Direction.UP | Direction.LEFT | Direction.RIGHT)) != 0 || upward < 0)
        {
            if ((contact & (Direction.LEFT | Direction.RIGHT)) != 0)
                horizontal = 0;
            upward = 0;
            Step = 4;
            Gate = 0;
        }
    }

    private void Exit(Vector camera, Func<ushort> draw)
    {
        if (Gate == 0)
        {
            Set(0x0A);
            Gate = 2;
            timer = 80;
        }
        if (Gate == 2 && --timer == 0)
        {
            if (Outside(camera, 96))
                Facing = Facing.Oposite();
            int choice = draw() & 3;
            horizontal = ExitSpeeds[choice] * Facing.GetHorizontalSignal();
            upward = -512;
            if (Outside(camera, ExitProbes[choice]))
                timer = 10;
            else
            {
                Set(0x0B);
                Gate = 4;
            }
            return;
        }
        if (Gate != 4)
            return;
        Origin += Velocity;
        if (Origin.Y.Floor() > camera.Y + 192)
            Next();
    }

    private void Descend(Vector camera, Func<ushort> draw, Func<Vector, bool>? spawnDebris)
    {
        if (Step == 0)
        {
            for (int i = 0; i < 3; i++)
            {
                // $C9D9 allocates before drawing. Failed attempts still advance the action.
                // Standalone trace replay assumes success when no content factory is supplied.
                if (spawnDebris != null)
                    spawnDebris(Origin);
                else
                {
                    _ = draw();
                    _ = draw();
                }
            }
            horizontal = 0;
            Step = 2;
        }
        if (Step == 2)
        {
            Origin += Velocity;
            if (Origin.Y.Floor() > camera.Y + 256)
            {
                timer = Delays[(draw() & 6) >> 1];
                Step = 4;
            }
        }
        else if (Step == 4 && --timer == 0)
            Step = 6;
    }

    private bool Outside(Vector camera, int distance)
    {
        int x = Origin.X.Floor() + distance * Facing.GetHorizontalSignal() - camera.X.Floor();
        int y = Origin.Y.Floor() - camera.Y.Floor();
        return x < 0 || x >= 256 || y < 0 || y >= 224;
    }

    private Direction Move(Func<Vector, CollisionData> collisionAt)
    {
        upward -= 48;
        var previous = Origin.RoundToFloor();
        Vector desired = Origin + Velocity;
        var integer = desired.RoundToFloor();
        int x = integer.X.Floor(), y = integer.Y.Floor();
        // $C32A contains the damage box first, then the movement box at $C32F.
        const int center = 0;
        const int halfWidth = 6;
        int signX = horizontal > 0 ? 1 : -1;
        int edge = center + signX * halfWidth;
        Direction contact = Direction.NONE;
        int oldEdge = previous.X.Floor() + edge;
        int oldY = previous.Y.Floor();
        bool Entered(int offset) => !Solid(oldEdge, oldY + offset) && Solid(x + edge, y + offset);
        // The final byte of $C32F insets both horizontal end probes by two pixels.
        if (horizontal != 0 && (Entered(0) || Entered(-3) || Entered(3)))
        {
            x = Boundary(x + edge, signX) - edge;
            contact |= signX < 0 ? Direction.LEFT : Direction.RIGHT;
        }
        int signY = upward > 0 ? -1 : 1;
        int foot = y + signY * 5;
        if (Solid(x + center, foot) || Solid(x + center - halfWidth, foot) || Solid(x + center + halfWidth, foot))
        {
            y = Boundary(foot, signY) - signY * 5;
            contact |= signY < 0 ? Direction.UP : Direction.DOWN;
        }
        Origin = new Vector(x, y) + (desired - integer);
        return contact;
        bool Solid(int px, int py) => collisionAt((px, py)).IsSolidBlock();
    }

    private static int Boundary(int point, int sign)
    {
        return (point & ~15) + (sign < 0 ? 16 : -1);
    }

    private void Face(int playerX)
    {
        Facing = playerX >= Origin.X.Floor() ? Direction.RIGHT : Direction.LEFT;
    }

    private void Next()
    {
        Action = Program[Script + ++Cursor];
        Step = Gate = 0;
    }
    private void Set(int selector)
    {
        var scripts = PararoidS38.Data.Art.OriginalAnimation;
        Animation.Set(scripts.Table, selector, scripts.Read);
    }
    private void Animate()
    {
        var scripts = PararoidS38.Data.Art.OriginalAnimation;
        Animation.Advance(scripts.Table & 0xFF0000, scripts.Read);
    }
}
