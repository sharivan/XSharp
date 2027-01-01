using System;

namespace XSharp.Engine.Parity;

internal readonly record struct SnesControllerClock(ushort Held, ushort Pressed, int CpuMasterCycles)
{
    internal const int FullyBoundMasterCycles = 2004;

    // X2 $00:E52E and X3 $00:E49E. The six game actions use byte masks
    // over B,Y,A,X,L,R,Select,Start in descending order. Keep the D-pad.
    public static SnesControllerClock Decode(ushort pad, ushort previous, ReadOnlySpan<byte> bindings)
    {
        if (bindings.Length != 6)
            throw new ArgumentException("Expected six control masks.", nameof(bindings));
        int buttons = ((pad >> 8) & 0xC0) | ((pad >> 2) & 0x3C) | ((pad >> 12) & 3);
        int held = pad & 0x0F00;
        ReadOnlySpan<ushort> actions = [0x4000, 0x8000, 0x80, 0x20, 0x10, 0x1000];
        int mapping = FullyBoundMasterCycles;
        for (int i = 0; i < bindings.Length; i++)
        {
            int mask = bindings[i];
            if (mask == 0)
                mapping -= 34; // Untaken BNE, CLC and BRA instead of AND/CMP.
            else if ((buttons & mask) == mask)
                held |= actions[i];
        }

        return new((ushort)held, (ushort)(held & ~previous), mapping);
    }
}
