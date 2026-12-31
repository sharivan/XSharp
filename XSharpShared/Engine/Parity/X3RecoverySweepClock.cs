using System;
using System.Numerics;

namespace XSharp.Engine.Parity;

/// <summary>The sign and visibility branches in the restricted $00:D957
/// walkers. Positions in all four masks refer to the same visit order.</summary>
internal readonly record struct X3RecoveryPool(ulong Active, ulong Frozen, ulong Positive, ulong Visible, int Switches);

internal static class X3RecoverySweepClock
{
    public static int CpuMasterCycles(bool snapshot, bool fixedHeld, bool camera, ReadOnlySpan<X3RecoveryPool> pools)
    {
        ReadOnlySpan<int> sizes = [9, 12, 8, 16, 15, 40, 16, 3];
        if (pools.Length != sizes.Length)
            throw new ArgumentException("Expected one complete traversal of the eight pools.", nameof(pools));

        // The initial snapshot, fixed actor and final camera sample
        // their gates at different times. Recovery can end mid-pass.
        int work = (snapshot ? 0 : -154) + (fixedHeld ? 16 : 0) + (camera ? 0 : -188);
        Span<ulong> ordinary = stackalloc ulong[8];
        for (int i = 0; i < pools.Length; i++)
        {
            var p = pools[i];
            ulong mask = (1UL << sizes[i]) - 1;
            if (((p.Frozen | p.Active) & ~mask) != 0 || (p.Positive & ~p.Frozen) != 0 ||
                (p.Visible & ~p.Positive) != 0 || (p.Active & p.Positive) != 0 ||
                (i >= 6 && p.Positive != 0) || (i == 7 && p.Frozen != 0))
                throw new ArgumentException("Invalid recovery masks.", nameof(pools));

            int changes = BitOperations.PopCount((p.Frozen ^ (p.Frozen << 1)) & mask & ~1UL);
            if (p.Switches < changes || p.Switches > changes + 1 || p.Switches != 0 && i is not (0 or 2 or 3 or 4))
                throw new ArgumentException("Unexpected recovery transition.", nameof(pools));

            // Starting in the restricted walker takes the extra BRA.
            // A later switch repeats the gate test, even at the last slot.
            if ((p.Frozen & 1) != 0) work += 16;
            work += 54 * p.Switches;
            ordinary[i] = p.Active & ~p.Frozen;
            int running = i < 5 ? 78 : i == 5 ? 212 : 114;
            work += running * BitOperations.PopCount(p.Active & p.Frozen);
            work += 68 * BitOperations.PopCount(p.Positive) + 56 * BitOperations.PopCount(p.Visible);
        }

        // Both walkers use the same empty iteration and pool lengths.
        return work + X3ActorSweepClock.CpuMasterCycles(ordinary);
    }
}
