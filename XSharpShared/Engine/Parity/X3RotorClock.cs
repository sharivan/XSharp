using System;

namespace XSharp.Engine.Parity;

internal readonly record struct X3ActorBodyStep(byte Active, byte Routine, byte Phase, int CpuMasterCycles);

/// <summary>X3 $04:EB26. Exclude the animation, lifetime check,
/// receiver scan and draw window. Damaging contacts need their own model.</summary>
internal readonly record struct X3RotorClock(ushort Page, byte Routine, byte Phase)
{
    public X3ActorBodyStep Advance(byte ownerRoutine, bool? inRange = null,
        ushort? weapon = null, bool? submitted = null)
    {
        if (Page is < 0x1318 or >= 0x1518 || (Page - 0x1318) % 64 != 0)
            throw new ArgumentOutOfRangeException(nameof(Page));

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
