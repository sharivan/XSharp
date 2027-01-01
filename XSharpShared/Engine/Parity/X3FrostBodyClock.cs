using System;

namespace XSharp.Engine.Parity;

/// <summary>X3 USA $01:A672 on a resident, dry ordinary shield.
/// Charge only the actor's own work. Steering, movement, animation
/// ticks, terrain and visibility have separate service clocks.</summary>
internal readonly record struct X3FrostBodyClock(ushort Page, byte Routine, byte Phase, byte Disabled,
    byte Fragments, byte Timer, byte PreviousFlags, short Speed, byte Acceleration, bool Right, short Limit)
{
    // Routine $0A clears the slot header. Its five direct-page
    // accesses precede the return without a movement or display call.
    internal static int Release(ushort page) => (page & 255) == 0 ? 364 : 394;

    // The caller supplies the terrain flags, the animation flags before
    // any sequence change, and the result of the visibility callback.
    public int CpuMasterCycles(byte contact, byte flags, bool outside)
    {
        int extra = (Page & 255) == 0 ? 0 : 6;
        if (Routine is 4 or 6 && Fragments != 0) return 396 + 7 * extra;
        if (Routine != 2) throw new NotSupportedException("Expected an ordinary resident shield.");

        int clocks = Disabled == 0 ? 0 : 32 + extra;
        if (Phase == 12 && Timer == 1) return clocks + 370 + 6 * extra;
        if (outside) clocks += 34 + extra;

        return clocks + (Phase switch
        {
            2 when (contact & 3) == 0 => Flight(extra),
            4 => Falling(extra, (contact & 4) != 0),
            6 or 8 when (contact & 4) != 0 => Growing(extra, flags),
            10 when Timer != 0 && (contact & 4) != 0 => 674 + 10 * extra,
            12 => 786 + 10 * extra,
            _ => throw new NotSupportedException("The remaining work may allocate fragments.")
        });
    }

    private int Flight(int extra)
    {
        short vx = unchecked((short)(Speed - (sbyte)Acceleration));
        // The left branch stores even at equality. The right branch
        // skips that identical write, so the clocks differ at the cap.
        if (Right ? vx > Limit : vx <= Limit) return 1000 + 13 * extra;
        return (Right ? 974 : 984) + 12 * extra;
    }

    private int Falling(int extra, bool landed)
    {
        short vy = unchecked((short)(Speed - Acceleration));
        int clocks = 794 + 10 * extra;
        if (vy <= Limit) clocks += 26 + extra;
        if (landed) clocks += 70 + 2 * extra;
        return clocks;
    }

    private int Growing(int extra, byte flags)
    {
        int clocks = (Phase == 6 ? 854 : 848) + 10 * extra;
        int cue = flags & 127;
        if (cue > 3) throw new NotSupportedException("Unknown ice growth marker.");
        if (cue != 0)
        {
            clocks += 40 + extra;
            // Only the first cue writes the WRAM command queue.
            if (flags != PreviousFlags) clocks += cue == 1 ? 614 : 92;
        }
        if ((flags & 128) != 0) clocks += Phase == 6 ? 1330 + 16 * extra : 392 + 5 * extra;
        return clocks;
    }
}
