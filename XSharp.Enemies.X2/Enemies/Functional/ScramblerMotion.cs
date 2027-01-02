using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Scrambler $02:B19F..B43B. Velocities use signed 8.8 subpixels, positive up internally.</summary>
[XSharp.Serialization.Serializable]
internal sealed class ScramblerMotion
{
    private int anchorX, hoverY, targetY;
    private int horizontal, upward;
    private bool hovering, touched;
    private Direction contact;
    internal int Age { get; private set; }
    internal byte State { get; private set; }
    internal byte Step { get; private set; }
    internal int Wait { get; private set; }
    internal bool Expanded { get; private set; }
    internal Vector Origin { get; private set; }
    internal Vector Velocity => (FixedSingle.FromSubpixels(horizontal), FixedSingle.FromSubpixels(-upward));
    internal ScramblerAnimation Animation { get; } = new();

    internal ScramblerMotion(Vector origin)
    {
        Origin = origin;
        anchorX = origin.X.Floor();
        Animation.Set(0);
    }

    internal void RegisterContact() => touched = true;

    internal void Advance(Vector player, bool wasVisible, bool rotorAllocated, Func<ushort> draw, Func<Vector, CollisionData> terrain)
    {
        Age++;
        switch (State)
        {
            case 0: // $B235 retains the allocation state while the small object pool is full.
                if (rotorAllocated)
                    State = 2;
                break;
            case 2:
                if (Step == 0)
                {
                    targetY = unchecked((ushort)(player.Y.Floor() - 64));
                    horizontal = 0;
                    upward = 256;
                    Animation.Set(0);
                    Step = 2;
                }
                else if (Step == 2)
                {
                    if (wasVisible)
                        Step = 4;
                }
                else
                {
                    bool ready = unchecked((ushort)Origin.Y.Floor()) < targetY;
                    if (!ready)
                    {
                        Origin += Velocity;
                        Resolve(terrain);
                        ready = contact.HasFlag(Direction.UP);
                    }
                    if (ready)
                        Enter(4);
                }
                break;
            case 4:
                Attack(player, terrain);
                break;
            case 6:
                if (Step == 0)
                {
                    Animation.Set(3);
                    Wait = 2;
                    Step = 1;
                }
                else
                {
                    Hover();
                    Resolve(terrain);
                    if (Animation.EndMarker && --Wait == 0)
                        Enter(8);
                }
                break;
            case 8:
                if (Step == 0)
                {
                    Animation.Set(2);
                    Step = 2;
                }
                else
                {
                    Hover();
                    Resolve(terrain);
                    if (Step == 2 && Animation.EndMarker)
                    {
                        Expanded = false;
                        ushort roll = draw();
                        horizontal = Confine((roll & 16) != 0 ? 64 : -64, Origin.X.Floor() - anchorX);
                        Animation.Set(0);
                        Wait = (roll & 127) + 16;
                        Step = 4;
                    }
                    else if (Step == 4 && --Wait == 0)
                        Enter(4);
                }
                break;
        }
        Animation.Advance();
    }

    private void Enter(byte state)
    {
        State = state;
        Step = 0;
        hovering = false;
    }

    private void Attack(Vector player, Func<Vector, CollisionData> terrain)
    {
        if (Step == 0)
        {
            touched = false;
            Animation.Set(1);
            Step = 2;
        }
        else if (Step == 2)
        {
            Hover();
            if (!Animation.EndMarker)
                return;
            int x = Origin.X.Floor();
            (horizontal, int downward) = Aim(player.X.Floor() - x, player.Y.Floor() - Origin.Y.Floor(), x - anchorX);
            upward = -downward;
            Expanded = true;
            Step = 4;
        }
        else
        {
            upward += 64;
            Origin += Velocity;
            Resolve(terrain);
            if ((contact & (Direction.LEFT | Direction.RIGHT)) != 0)
                horizontal = 0;
            if (contact.HasFlag(Direction.DOWN))
                upward = 0;
            // $B36A clears carry before SBC. The gap must exceed 64, including equality at 65.
            if (contact.HasFlag(Direction.UP) || (upward >= 0 && player.Y.Floor() - Origin.Y.Floor() > 64))
                Enter(touched ? (byte)6 : (byte)8);
        }
    }

    private void Hover()
    {
        if (!hovering)
        {
            hovering = true;
            hoverY = Origin.Y.Floor();
            upward = 384;
            horizontal = 0;
            return;
        }
        if (contact.HasFlag(Direction.UP))
            hoverY++;
        else if (contact.HasFlag(Direction.DOWN))
            hoverY--;
        upward += Origin.Y.Floor() > hoverY ? 32 : -32;
        Origin += Velocity;
    }

    private static int Confine(int speed, int offset) =>
        offset >= 384 ? -System.Math.Abs(speed) : offset < -384 ? System.Math.Abs(speed) : speed;

    // $04:81C1 first tries 45 degrees, then bisects the remaining quadrant.
    // $06:B332 contains truncated Q13 sin/cos pairs. Scale by $0680 >> 5 before shifting.
    internal static (int X, int Down) Aim(int dx, int dy, int offset)
    {
        static (int X, int Y) Launch(int angle)
        {
            double radians = (64 + angle) * (System.Math.PI / 256);
            return ((int)(8192 * System.Math.Cos(radians)) * 52 >> 8,
                (int)(8192 * System.Math.Sin(radians)) * 52 >> 8);
        }

        bool FallsShort(int angle)
        {
            var (x, y) = Launch(angle);
            int delta = System.Math.Abs(System.Math.Max(dy, -255));
            int height = ((delta & 255) << 8) | (delta >> 8); // XBA at $04:81FB.
            int speed = y, steps = 0;
            for (int distance = speed; distance < height; distance += speed)
            {
                steps++;
                speed += dy > 0 ? 64 : -64;
                if (speed < 0)
                    return false;
                if (speed >= 8192)
                    break;
            }
            int frames = 2 * (y / 64) + (dy > 0 ? steps : -steps);
            return (x * frames >> 8) < System.Math.Abs(dx);
        }

        int angle = 0;
        if (!FallsShort(0))
        {
            angle = 32;
            for (int adjustment = 16; adjustment > 0; adjustment >>= 1)
                angle += FallsShort(angle) ? -adjustment : adjustment;
        }
        var (speed, down) = Launch(angle);
        return (Confine(dx < 0 ? -speed : speed, offset), down);
    }

    // $06:C175/C17F/C189 share the same terrain probes, separate from the damage zones.
    internal bool ProbedTerrain { get; private set; }

    private void Resolve(Func<Vector, CollisionData> terrain)
    {
        ProbedTerrain = true;
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        bool Solid(int px, int py) => terrain((px, py)).IsSolidBlock();
        contact = Direction.NONE;
        if (horizontal != 0)
        {
            bool left = horizontal < 0;
            int edge = x + (left ? -8 : 8);
            if (Solid(edge, y - 16) || Solid(edge, y - 20) || Solid(edge, y - 12))
            {
                contact = left ? Direction.LEFT : Direction.RIGHT;
                x = (edge & ~15) + (left ? 24 : -9);
            }
        }
        bool rising = upward > 0;
        int probe = y - (rising ? 28 : 4);
        if (Solid(x, probe) || Solid(x - 8, probe) || Solid(x + 8, probe))
        {
            contact |= rising ? Direction.UP : Direction.DOWN;
            y = (probe & ~15) + (rising ? 44 : 3);
        }
        Origin = new Vector(x, y) + (Origin - Origin.RoundToFloor());
    }

    private static readonly Box Body = new(-8, -20, 16, 32);
    private static readonly Box Crossbar = new(-34, -8, 68, 10);
    private static readonly Box Stem = new(-8, -21, 16, 16);
    internal Box Bounds => Expanded ? new(-34, -21, 68, 23) : Body;
    internal bool Overlaps(Box target)
    {
        bool Touch(Box box) => (Origin + box).RoundOriginToFloor().IsOverlaping(target.RoundOriginToFloor());
        return Expanded ? Touch(Crossbar) || Touch(Stem) : Touch(Body);
    }
}
