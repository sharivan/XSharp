using System;

namespace XSharp.Engine.Parity;

/// <summary>US X3 $04:82C7 for ordinary X. The action caller owns both
/// indexed calls and cleanup. The display clock owns an existing tick.</summary>
internal readonly record struct X3PlayerIdleClock(byte Phase, byte Resume, byte Fire,
    byte Offset, byte Selector, ushort Velocity, X3AnimationTick Frame)
{
    public X3PlayerIdleClock Advance(byte facing, X3AnimationTick? tick,
        ReadOnlySpan<byte> bank3F, out int clocks)
    {
        if (Frame.Page != 0x09D8 || Phase is not (0 or 2))
            throw new NotSupportedException("Expected a grounded X3 player idle action.");

        if (Phase == 0)
        {
            if (Offset != 0x50 || tick.HasValue)
                throw new NotSupportedException("Expected the neutral X selector on idle setup.");
            // $82D0..82F7 calls $B645, $AF67, $B905 and $A63C. The
            // negation at $AF7B runs for left-facing X even at zero speed.
            clocks = Setup((facing & 0x40) != 0);
            return this with { Phase = 2, Velocity = 0, Selector = 0x50, Frame = StartIdle(bank3F, ref clocks) };
        }

        // $82F8..8376. No pose, direction or jump request. A nonzero
        // resume counter decrements even on the last firing update.
        byte resume = Resume == 0 ? (byte)0 : (byte)(Resume - 1);
        if (Fire == 0)
        {
            if (tick.HasValue)
                throw new NotSupportedException("Firing expiry installs a new script.");
            // $A61F..A626, including the $B8F4 wrapper. The timer wraps.
            clocks = FiringExpiry(Resume != 0);
            return this with
            {
                Resume = resume, Fire = 255, Offset = 0x50, Selector = 0x50,
                Frame = StartIdle(bank3F, ref clocks)
            };
        }
        if (tick is not { Page: 0x09D8 } next)
            throw new NotSupportedException("Expected one player animation tick.");
        // $A617 branches on the sign before DEC. Include the call at
        // $B8FB and the RTS at $B8FF around the separate tick.
        clocks = Continuing(Resume != 0, Fire < 128);
        return this with { Resume = resume, Fire = Fire >= 128 ? Fire : (byte)(Fire - 1), Frame = next };
    }

    internal static int Setup(bool right) => 286 + 246 + 546 + 216 + 632 + 242 + 84 + (right ? 0 : 32);

    private static int BeforeFire(bool resuming) => 326 + (resuming ? 90 : 52) + 216 + 136 + 84;

    internal static int WalkRequest(bool wasRight, bool right, bool firing, bool expiry, int remaining)
    {
        // $04:A62A stores the request in +$69. $C9E3 still reads the
        // incoming facing from +$11 for both corner probes. Terrain
        // owns their lookups. $8331..8363 commits action 2, phase 0.
        int select = 98 + (right ? 188 : 134);
        int corners = 78 + (wasRight ? 450 : 474) + 336 + 114;
        // $8338 uses the decremented +$4F. With time remaining
        // $833E returns directly to walking, without a tick or DEC +$50.
        int request = 326 + select + corners;
        return remaining > 1 ? request + 406 :
            request + (remaining == 1 ? 38 : 0) + 78 + 102 + 120 + 68 + 84 + FireTail(firing, expiry);
    }

    private static int FireTail(bool firing, bool expiry) =>
        expiry ? 106 + 138 + 130 : (firing ? 112 : 52) + 24 + 62 + 42;

    internal static int FiringExpiry(bool resuming) => BeforeFire(resuming) + FireTail(false, true);

    internal static int Continuing(bool resuming, bool firing) =>
        BeforeFire(resuming) + FireTail(firing, false);

    private static X3AnimationTick StartIdle(ReadOnlySpan<byte> bank3F, ref int clocks) =>
        X3AnimationStart.Install(0x09D8, 0, 0x50, bank3F, ref clocks);
}
