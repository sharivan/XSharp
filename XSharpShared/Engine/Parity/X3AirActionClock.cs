using System;

namespace XSharp.Engine.Parity;

/// <summary>
/// X3 ordinary airborne action. The player has no fresh shot, requested
/// wall contact or pose change. The caller owns the motion and script
/// services as well as the action selector and the common cleanup.
/// </summary>
internal readonly record struct X3AirActionClock(byte Action, byte Direction, byte Timer, ushort Speed,
    short XSpeed, short YSpeed, short Bound, short Shift)
{
    private int Steering => Direction switch { 0 => 330, 1 => 522, _ => 500 };

    // $04:84B0 cancels the rise and installs the fall script.
    // $8508 steers again, bypassing the second indexed JMP.
    // Add this once to an ordinary fall from zero vertical speed.
    internal int JumpRelease(bool right, bool pastApex = false)
    {
        if (Action != 8 || YSpeed != 0 || Direction > 3)
            throw new NotSupportedException("Expected the first fall after releasing jump.");
        // With negative vertical speed $84A4 takes the shorter path
        // to $84DA. Releasing jump then no longer changes the cost.
        int cancel = 52 + 62 + 46 + 38 + 46 + 60 + 42 + 46 + 42 + 24 - (pastApex ? 68 : 0);
        return 394 + Steering + cancel + FallSetup(right);
    }

    // $04:848E tests +$5E bit 3 and tail-calls $A75B. Only the
    // action changes. $84DA installs the strip on the next visit.
    internal const int CeilingRequest = 76 + 114 + 86 + 84 + 102 + 88;

    internal static int FallSetup(bool right)
    {
        // $04:AF79 negates the horizontal speed only when facing left.
        int enter = 76 + 46 + 74 + (right ? 200 : 232) + 238 + 42 + 108 + 46 + 490 + 42 + 22 + 60 + 46;
        return enter + 30 + 62 + X3AnimationStart.BaseCycles + 42 - 76;
    }

    internal (short Vx, short Vy, byte Timer) Advance(out int work)
    {
        if (Action == 0x10 && Timer > 1)
        {
            // $8837, active kick. DEC $4E stays nonzero and the kick
            // retains horizontal speed without calling $AFA6 or $B540.
            work = 500 + 252 + 42;
            return (XSpeed, YSpeed, (byte)(Timer - 1));
        }
        if (Action is not (6 or 8) || Action == 6 && YSpeed < 0 || Direction > 3)
            throw new NotSupportedException("Expected a continuing jump or fall.");

        // $AFA6 checks left before right. Both movement paths clear
        // horizontal velocity before steering and call $B540 afterwards.
        short vx = unchecked((short)(Direction switch { 0 => 0, 1 => Speed, _ => -Speed }));
        work = Steering + (Shift < 0 ? 56 : 0) + 42;
        short vy = YSpeed;
        if (Action == 6)
        {
            // $847F. Jump remains held and Up is clear.
            work += 394 + 266 + 652;
        }
        else
        {
            // $8508. Clamp before the accelerated movement at $B86C.
            work += 606 + 206 + 742;
            if (unchecked((short)(Bound - YSpeed)) >= 0)
            {
                vy = Bound;
                work += 32;
            }
        }
        return (vx, vy, Timer);
    }
}
