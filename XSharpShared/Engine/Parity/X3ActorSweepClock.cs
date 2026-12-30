using System;
using System.Numerics;

namespace XSharp.Engine.Parity;

/// <summary>
/// X3 USA $00:D957 through $00:DA3A on the ordinary unfrozen path.
/// Keep each call and its dispatch. The caller accounts for the work
/// done by the called actors, fixed actors, player and camera routines.
/// Each bit records the active byte as the walker reaches that slot,
/// including any change made by an earlier actor in the same pass.
/// </summary>
internal static class X3ActorSweepClock
{
    public static int CpuMasterCycles(ReadOnlySpan<ulong> visits) => CpuMasterCycles(visits, default);

    public static int CpuMasterCycles(ReadOnlySpan<ulong> visits, ReadOnlySpan<ulong> repeated)
    {
        // Pool mask order is $10D8, $0B48, $1318, $1518, $0D18, $1818,
        // $1D18 and $0AE8. $1F35 moves the first two after $0D18 with
        // equal dispatch cost. No direct page is aligned.
        ReadOnlySpan<int> sizes = [9, 12, 8, 16, 15, 40, 16, 3];
        if (visits.Length != sizes.Length)
            throw new ArgumentException("Expected the eight ordinary X3 passes.", nameof(visits));

        // Save and snapshot, fixed actor and player, five early calls,
        // post-pass player work, three camera calls, three late passes
        // and the final flag clear and register pulls.
        int clocks = 458 + 188 + 580 + 212 + 218 + 246 + 168;
        for (int i = 0; i < sizes.Length; i++)
            clocks += Walk(i, sizes[i], visits[i]);

        if (!repeated.IsEmpty)
        {
            if (repeated.Length != 2)
                throw new ArgumentException("A second weapon pass must cover both pools.", nameof(repeated));
            // $D9DB falls through (-6). Each $1F25 test, branch and
            // JSR takes 100. Both pools can have changed since $D995.
            clocks += 194 + Walk(0, sizes[0], repeated[0]) + Walk(1, sizes[1], repeated[1]);
        }
        return clocks;
    }

    private static int Walk(int pool, int size, ulong visits)
    {
        if ((visits >> size) != 0)
            throw new ArgumentOutOfRangeException(nameof(visits), "Activity beyond an X3 pool.");
        // Start the direct page (46), leave the final branch untaken
        // (-6), restore widths and return (64). The empty iteration
        // costs 194. Four pools check their stop byte after each slot.
        bool gate = pool is 0 or 2 or 3 or 4;
        int clocks = 104 + size * (gate ? 242 : 194);
        // An active slot avoids a taken BEQ. The first five pools
        // call their own wrappers. The late pools index the table
        // here, and $1818 also clears the marker at +$0E.
        int dispatch = pool switch { < 5 => 40, 5 => 174, _ => 114 };
        clocks += BitOperations.PopCount(visits) * dispatch;
        return clocks;
    }
}
