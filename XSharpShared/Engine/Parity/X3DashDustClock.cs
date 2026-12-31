using System;

namespace XSharp.Engine.Parity;

/// <summary>Ordinary X3 USA $01:FE20. Excludes the common script tick,
/// motion and submission services when the actor is active.</summary>
internal readonly record struct X3DashDustClock(ushort Page, byte Routine, byte Kind, byte Flags)
{
    public int Work(out byte routine)
    {
        if (Page is < 0x1818 or >= 0x1D18 || (Page - 0x1818) % 32 != 0 || Kind > 1 || Routine > 1)
            throw new NotSupportedException("Expected a short dash dust actor.");

        routine = 1;
        // The initial tail jump to $04:B967 includes script setup.
        if (Routine == 0) return Kind == 0 ? 1762 : 1780;
        // Inspect the marker from the preceding tick, before $04:B94A.
        if ((Flags & 0x80) == 0) return 260;
        routine = 0;
        return 332;
    }
}
