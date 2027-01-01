using System;

namespace XSharp.Engine.Parity;

internal readonly record struct X3ActorBodyStep(byte Active, byte Routine, byte Phase, int CpuMasterCycles);

/// <summary>X3 $04:EBD2 and $07:9B5E. Both dispatches make the
/// fragment requests before the positional explosion.</summary>
internal readonly record struct X3CommanderBreakClock(bool Rotor, ushort X, ushort PlayerX)
{
    public static int ReleaseBody(bool linked) => linked ? 784 : 636;

    public (ulong Pieces, ulong Explosion) Advance(ulong occupied, out int clocks, bool blastOnly = false)
    {
        if (occupied >> 40 != 0) throw new ArgumentOutOfRangeException(nameof(occupied));
        if (blastOnly && Rotor) throw new ArgumentException("Only a running body can expire.");
        clocks = blastOnly ? 368 : Rotor ? 564 : 770;
        ulong pieces = 0;
        for (int i = 0; i < (blastOnly ? 0 : Rotor ? 2 : 4); ++i)
        {
            int index = System.Numerics.BitOperations.TrailingZeroCount(~(occupied | pieces));
            // Each $02:D9C0 starts at the beginning of the pool and
            // keeps the selector supplied by the dying actor.
            if (index == 40) clocks += 7398;
            else
            {
                clocks += 1330 + 174 * index;
                pieces |= 1UL << index;
            }
        }
        // $04:D6E0 emits the positional cue before looking for a slot.
        clocks += unchecked((short)(X - PlayerX)) switch
        {
            < -254 => 58,
            < 0 or >= 254 => 18,
            _ => 0
        };
        int blast = System.Numerics.BitOperations.TrailingZeroCount(~(occupied | pieces));
        clocks += blast == 40 ? 8456 : 2026 + 174 * blast;
        return (pieces, blast == 40 ? 0 : 1UL << blast);
    }
}

/// <summary>X3 $04:EB26. Exclude the animation, lifetime check,
/// receiver scan and draw window. Damaging contacts need their own model.</summary>
internal readonly record struct X3RotorClock(ushort Page, byte Routine, byte Phase)
{
    private void CheckPage()
    {
        if (Page is < 0x1318 or >= 0x1518 || (Page - 0x1318) % 64 != 0)
            throw new ArgumentOutOfRangeException(nameof(Page));
    }

    public X3ActorBodyStep FrostDefeat(X3PairResult impact, short vx, bool right, bool weaponAtOrRight = false, bool carried = false)
    {
        CheckPage();
        int radiusX = carried ? 10 : 5;
        int radiusY = carried ? 17 : 7;
        if (Routine != 2 || Phase != 0 || impact is not { Hit: true, OverlapX: short x, OverlapY: short y } ||
            x == 0 || y == 0 || System.Math.Abs((int)x) > 13 + radiusX || System.Math.Abs((int)y) > 5 + radiusY)
            throw new NotSupportedException("Expected an ice hit on an active rotor.");
        // $04:EBB6 jumps to $EBCB before the draw window. The
        // explosion is deferred to the next projectile dispatch.
        int feedback = new X3DefeatFeedbackClock(vx, right, weaponAtOrRight).Cycles(impact, radiusX, radiusY, raised: true);
        return new(1, 4, 0, 114 + 414 + feedback + 38 + 118 + 44);
    }

    public X3ActorBodyStep Advance(byte ownerRoutine, bool? inRange = null,
        ushort? weapon = null, bool? submitted = null)
    {
        CheckPage();
        return (Routine, Phase, ownerRoutine, inRange, weapon, submitted) switch
        {
            (0, 0, 2, null, null, null) => new(1, 2, 0, 2086),
            // An owner entering its death routine bypasses the scan
            // even when the rotor is still inside the lifetime rectangle.
            (2, 0, 4, true, null, null) => new(1, 4, 4, 634),
            (2, 0, 2, true, 0, true) => new(1, 2, 0, 750),
            (2, 0, 2, true, 0, false) => new(1, 4, 4, 820),
            (4, 1 or 4, _, null, null, null) => new(0, 0, 0, 554),
            _ => throw new NotSupportedException("Unmodeled rotor contact or lifecycle.")
        };
    }
}
