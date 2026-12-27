using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

internal enum BarWayingPhase
{
    Left, Right, Reverse, Watching, Opening, Extending, Linked
}

/// <summary>X2 $04:94DE..96FD. Animation durations and frame numbers follow $2F:B709.</summary>
[XSharp.Serialization.Serializable]
internal sealed class BarWayingMotion
{
    private readonly bool sentry;
    private readonly int supportOffset;
    private bool entered;
    private int selectionTimer = 1;
    private int walkTicks, openingTicks;

    internal int Age { get; private set; }
    internal BarWayingPhase Phase { get; private set; }
    internal Vector Origin { get; private set; }
    internal Vector Velocity { get; private set; }
    internal int Frame { get; private set; }

    internal BarWayingMotion(Vector origin, bool sentry, bool inverted)
    {
        Origin = origin;
        this.sentry = sentry;
        supportOffset = inverted ? -24 : 24;
        Phase = sentry ? BarWayingPhase.Watching : BarWayingPhase.Left;
    }

    internal void Advance(int playerX, Func<ushort> random, Func<Vector, bool> solid, Func<bool> extend)
    {
        Age++;
        switch (Phase)
        {
            case BarWayingPhase.Watching:
                if (System.Math.Abs(playerX - Origin.X.Floor()) < 112)
                    Select(BarWayingPhase.Opening);
                return;

            case BarWayingPhase.Opening:
                Velocity = Vector.NULL_VECTOR;
                // $04:9661 tests the end flag before advancing the animation.
                // The final pose loops on itself while allocation fails.
                if (openingTicks == 52 && extend())
                {
                    Phase = BarWayingPhase.Extending;
                    Frame = 12;
                }
                else if (openingTicks < 52)
                    Frame = OpeningFrame(++openingTicks);
                return;

            case BarWayingPhase.Extending:
            case BarWayingPhase.Linked:
                return;
        }

        if (entered || Phase == BarWayingPhase.Reverse)
        {
            if (!entered)
                Velocity = (-Velocity.X, 0);
            entered = true;
            Vector candidate = Origin + Velocity;
            bool wall = solid(candidate + (Velocity.X < 0 ? -9 : 9, 0));
            if (!wall)
                Origin = candidate;
            if (wall || !solid(Origin + (18, supportOffset)) || !solid(Origin + (-18, supportOffset)))
                Select((random() & 15) < 9 ? BarWayingPhase.Opening : BarWayingPhase.Reverse);
            walkTicks = (walkTicks + 1) % 18;
            Frame = walkTicks < 6 ? 0 : walkTicks < 12 ? 21 : 22;
        }
        else
        {
            Velocity = (Phase == BarWayingPhase.Left ? -1 : 1, 0);
            entered = true;
        }

        if (!sentry && --selectionTimer == 0)
        {
            selectionTimer = 16;
            Select(Choose(Origin.X.Floor() - playerX, random()));
        }
    }

    private void Select(BarWayingPhase phase)
    {
        Phase = phase;
        entered = false;
    }

    // $04:9892..98C4 indexes $06:C5A7 with ADC after a carry-preserving RNG.
    internal static BarWayingPhase Choose(int delta, int sample)
    {
        int index = (sample & 15) + (delta switch
        {
            < 0 => 49,
            < 64 => 32,
            < 96 => 17,
            _ => 1
        });
        return index switch
        {
            < 5 or (>= 16 and < 21) or (>= 32 and < 36) or (>= 49 and < 57) => BarWayingPhase.Left,
            < 14 or (>= 21 and < 26) or 36 => BarWayingPhase.Right,
            _ => BarWayingPhase.Opening
        };
    }

    private static int OpeningFrame(int tick) => tick switch
    {
        < 8 => 0,
        < 11 => 1,
        < 15 => 2,
        < 18 => 3,
        < 21 => 4,
        < 24 => 5,
        < 26 => 6,
        < 28 => 7,
        < 33 => 8,
        < 38 => 9,
        < 43 => 23,
        < 46 => 10,
        < 49 => 23,
        < 52 => 11,
        _ => 23
    };

    internal bool Link()
    {
        if (Phase != BarWayingPhase.Extending)
            return false;
        Phase = BarWayingPhase.Linked;
        return true;
    }
}

/// <summary>Linked subobject $04:9740..9831. Extension length keeps the accumulated half-pixels.</summary>
[XSharp.Serialization.Serializable]
internal sealed class BarWayingTipMotion
{
    private readonly int sign;
    private int halfPixels, animationTick;
    private bool stopped;

    internal Vector Origin { get; private set; }
    internal Vector Velocity { get; private set; }
    internal int Extension => halfPixels / 2;
    internal int Frame => Linked ? 15 : 15 + animationTick / 2;
    internal bool Linked { get; private set; }

    internal BarWayingTipMotion(Vector anchor, bool inverted, bool bodyPivot = false)
    {
        sign = inverted ? 1 : -1;
        // $04:9684..9691. BIT $10 reads the sign of +$11. The initial
        // pivot is behind the body in the direction opposite travel.
        // Directly spawned extensions retain their external mount anchor.
        Origin = anchor + (0, sign * (bodyPivot ? -48 : 48));
        Velocity = (0, sign * 3.5);
    }

    internal void Advance(Func<Vector, bool> solid)
    {
        if (Linked)
            return;
        if (!stopped)
        {
            halfPixels += 7;
            int previous = Origin.Y.Floor();
            Origin += Velocity;
            int edge = sign < 0 ? -63 : 64;
            var probe = Origin.RoundToFloor() + (0, edge);
            if (solid(probe) || solid(probe + (-12, 0)) || solid(probe + (12, 0)))
            {
                // $04:979B precedes terrain correction. Back out a crossed
                // tile boundary without reducing the extension accumulator.
                int boundary = (probe.Y.Floor() & ~15) + (sign < 0 ? 16 : 0);
                if ((boundary - edge - previous) * sign > 0)
                    Origin = (Origin.X, boundary - edge + (Origin.Y - Origin.Y.Floor()));
                Velocity = Vector.NULL_VECTOR;
                stopped = true;
            }
        }
        else if (animationTick < 2)
            Linked = true; // $04:97BE tests flag 40 on pose 15.
        animationTick = (animationTick + 1) % 12;
    }
}
