using System;
using XSharp.Gameplay;

namespace XSharp.Engine.Parity;

// Order of the ten service entries in $02:D6F8..D831.
internal enum X3MotionKind : byte
{
    SubtractBoth, AddXSubtractY, SubtractXAddY, AddBoth, SubtractY, AddY,
    VelocityOnly, SubtractSigned, HorizontalOnly, VerticalOnly
}

internal readonly record struct X3ActorMotionClock(ushort Page, X3MotionKind Kind, byte Ax, byte Ay)
{
    public X3ActorMotion Advance(X3ActorMotion before, out int clocks)
    {
        int penalty = (Page & 255) == 0 ? 0 : 6;
        if (Kind == X3MotionKind.HorizontalOnly)
        {
            clocks = 338 + 6 * penalty + (before.Vx < 0 ? 6 : 0);
            return before.Advance(vertical: false);
        }
        if (Kind == X3MotionKind.VerticalOnly)
        {
            clocks = 352 + 6 * penalty + (before.Vy < 0 ? 6 : 0);
            return before.Advance(horizontal: false);
        }

        // The signed pair at $D7C2 extends the two acceleration bytes
        // independently. All other accelerated paths mask them to a byte.
        (int x, int y, int setup) = Kind switch
        {
            X3MotionKind.SubtractBoth => (-Ax, -Ay, 388 + 6 * penalty),
            X3MotionKind.AddXSubtractY => (Ax, -Ay, 350 + 6 * penalty),
            X3MotionKind.SubtractXAddY => (-Ax, Ay, 350 + 6 * penalty),
            X3MotionKind.AddBoth => (Ax, Ay, 312 + 6 * penalty),
            X3MotionKind.SubtractY => (0, -Ay, 216 + 3 * penalty),
            X3MotionKind.AddY => (0, Ay, 178 + 3 * penalty),
            X3MotionKind.VelocityOnly => (0, 0, 0),
            X3MotionKind.SubtractSigned => (-unchecked((sbyte)Ax), -unchecked((sbyte)Ay),
                480 + 6 * penalty + (Ax >= 128 ? 18 : 0) + (Ay >= 128 ? 18 : 0)),
            _ => throw new ArgumentOutOfRangeException(nameof(Kind))
        };

        // $D78F tests the new speed signs. X extends through the
        // accumulator and Y decrements a temporary in low WRAM.
        var after = before.Advance(x, y);
        clocks = setup + 656 + 12 * penalty + (after.Vx < 0 ? 8 : 0) + (after.Vy < 0 ? 40 : 0);
        return after;
    }
}
