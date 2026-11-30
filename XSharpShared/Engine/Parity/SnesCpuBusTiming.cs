using System;

namespace XSharp.Engine.Parity;

/// <summary>Nominal SNES CPU A-bus access clocks, excluding refresh, DMA and coprocessor waits.</summary>
public static class SnesCpuBusTiming
{
    public static int GetAccessMasterCycles(int address, bool fastRom = false)
    {
        if ((uint) address > 0xFFFFFF)
            throw new ArgumentOutOfRangeException(nameof(address));
        if ((address & 0x408000) != 0)
            return (address & 0x800000) != 0 && fastRom ? 6 : 8;
        if (((address + 0x6000) & 0x4000) != 0)
            return 8;
        return ((address - 0x4000) & 0x7E00) != 0 ? 6 : 12;
    }
}
