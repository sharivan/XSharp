using System;
using System.Numerics;

namespace XSharp.Engine.Parity;

/// <summary>X3 USA $01:A672, queued first impact through $01:A80E.
/// Includes the four effect searches and starts. Each fragment draws
/// its velocities on a later dispatch. Visibility is clocked separately.</summary>
internal readonly record struct X3FrostBurstClock(ushort Page, ulong Occupied, byte Count)
{
    public (ulong Occupied, byte Count) Advance(bool outside, out int clocks)
    {
        int extra = (Page & 255) == 0 ? 0 : 6;
        clocks = 5278 + 35 * extra;
        if (outside) clocks += 34 + extra;
        return Allocate(extra, ref clocks);
    }

    // $01:BCFE calls $BD9E directly for family $21. Each of the
    // four $02:D9A8 calls pays its entry even when the pool is full.
    public (ulong Occupied, byte Count) DetachedImpact(out int clocks)
    {
        int extra = (Page & 255) == 0 ? 0 : 6;
        clocks = 1436 + 7 * extra + 4 * 438;
        return Allocate(extra, ref clocks);
    }

    // $01:BC2D after the late scan. $018C24 cannot find a muzzle
    // for the new pose. $01:BD9E allocates from the old location.
    public (ulong Occupied, byte Count) MissingGun(out int clocks)
    {
        int extra = (Page & 255) == 0 ? 0 : 6;
        clocks = 1804 + 6 * extra + 4 * 438;
        return Allocate(extra, ref clocks);
    }

    private (ulong Occupied, byte Count) Allocate(int extra, ref int clocks)
    {
        if ((Occupied >> 40) != 0) throw new ArgumentOutOfRangeException(nameof(Occupied));
        ulong mask = Occupied;
        byte count = Count;
        for (int piece = 0; piece < 4; piece++)
        {
            // Each invocation of $02:D859 starts at $1818. The caller
            // still loops after an unsuccessful search of all 40 records.
            int slot = BitOperations.TrailingZeroCount(~mask);
            clocks += 174 * slot;
            if (slot == 40) continue;
            clocks += 930 + 5 * extra;
            mask |= 1UL << slot;
            count = unchecked((byte)(count + 1));
        }
        return (mask, count);
    }
}
