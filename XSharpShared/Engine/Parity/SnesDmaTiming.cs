using System;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Parity;

[Serializable]
public readonly record struct SnesDmaWork(int SynchronizationMasterCycles, int TransferMasterCycles, int ResumeMasterCycles)
{
    public int TotalMasterCycles => SynchronizationMasterCycles + TransferMasterCycles + ResumeMasterCycles;
}

/// <summary>
/// Nominal SNES general-DMA bus work: divider synchronization, startup, selected
/// channels, bytes and alignment to the CPU cycle halted by DMA. Refresh is added
/// by the work clock; HDMA interactions and the pending-DMA activation edge are
/// separate caller responsibilities. No renderer, audio or cartridge is needed.
/// </summary>
public static class SnesDmaTiming
{
    /// <param name="masterClockPhase">The CPU clock modulo eight at the actual DMA activation edge.</param>
    /// <param name="haltedCpuCycleMasterClocks">Length of the interrupted CPU bus/internal cycle (6, 8 or 12).</param>
    /// <param name="channelByteCounts">Enabled channels only, in hardware order; register value zero means 65,536 bytes.</param>
    public static SnesDmaWork GetWork(int masterClockPhase, int haltedCpuCycleMasterClocks, ReadOnlySpan<ushort> channelByteCounts)
    {
        if (masterClockPhase is < 0 or > 7 || (masterClockPhase & 1) != 0)
            throw new ArgumentOutOfRangeException(nameof(masterClockPhase));
        if (haltedCpuCycleMasterClocks is not (6 or 8 or 12))
            throw new ArgumentOutOfRangeException(nameof(haltedCpuCycleMasterClocks));
        if (channelByteCounts.Length > 8)
            throw new ArgumentOutOfRangeException(nameof(channelByteCounts));
        if (channelByteCounts.IsEmpty)
            return new(0, 0, 0);
        int transfer = 8 + channelByteCounts.Length * 8;
        foreach (ushort bytes in channelByteCounts)
            transfer += (bytes == 0 ? 0x10000 : bytes) * 8;
        int synchronization = 8 - masterClockPhase;
        // The CPU resumes after a full aligned cycle even when the remainder is zero.
        int resume = haltedCpuCycleMasterClocks - (synchronization + transfer) % haltedCpuCycleMasterClocks;
        return new(synchronization, transfer, resume);
    }
}
