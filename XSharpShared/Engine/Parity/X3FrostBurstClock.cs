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

    // $01:A672, phase $0A with the timer already zero. The four
    // searches run before any terrain scan or visibility callback.
    public (ulong Occupied, byte Count) GroundTimeout(out int clocks)
    {
        int extra = (Page & 255) == 0 ? 0 : 6;
        clocks = 3202 + 7 * extra;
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

    // $01:BC07 expires on the last decrement, before the receiver
    // scan. $BD43 reserves the second weapon slot after the fragments.
    public (ulong Occupied, byte Count) Detach(byte routine, out int clocks)
    {
        if (Page != 0x10D8 || routine is not (2 or 6)) throw new NotSupportedException();
        clocks = 76 + (routine == 6 ? 254 : 0) + 76 + 350;
        clocks += 542 + 4 * 438 + 466 + 70;
        clocks += 46 + 846 + 44;
        return Allocate(6, ref clocks);
    }

    // $01:BAD9, detached $21 with a valid gun. Animation setup and
    // the ordinary window check remain with the shared services.
    internal static int StartIce(bool right, bool negativeX, bool negativeY)
    {
        int origin = 1448 + (negativeX ? 18 : 0) + (negativeY ? 18 : 0) + (right ? 32 : 0);
        return 76 + 444 + origin + 328 + (right ? 208 : 176) + 522 + 32;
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
