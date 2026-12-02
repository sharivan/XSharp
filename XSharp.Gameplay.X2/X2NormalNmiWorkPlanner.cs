using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

public readonly record struct X2NmiAudioState(bool Pending, bool Ready, byte Command)
{
    // $7E:23C3..2407. Pending commands are semantic inputs from the sound queue,
    // independent of whether a host has an audio playback device.
    public int AdditionalMasterCycles => !Pending ? 0 : !Ready ? 86 : Command < 0xF0 ? 386 : Command < 0xFE ? 478 : 510;
}

public readonly record struct X2NmiWorkResult(long CpuMasterCycles, long DmaMasterCycles, long RefreshStalls,
    long ElapsedMasterCycles, int DmaTransfers, long VBlankEdges, long FieldEdges);

/// <summary>
/// Device-independent work planner for X2 USA's normal video-mode-0 NMI, from
/// $7E:2000 to the RTI at $2042. Inputs describe pending uploads and sound work;
/// no original instruction commands, elapsed times or movie frame numbers drive it.
/// Assumes clear 09CE/09D0, ordinary OAM, no HDMA, enabled P1 and valid SNES pads.
/// Interrupt entry/vectoring, RTI and further interrupts are caller work.
/// This experimental component is not connected to default engine pacing.
/// </summary>
public static class X2NormalNmiWorkPlanner
{
    public const int ReturnFromInterruptMasterCycles = 52;

    public static X2NmiWorkResult Run(SnesNtscCpuClock clock, ReadOnlySpan<ushort> generalUploadByteCounts,
        ReadOnlySpan<byte> tileUploadByteCounts, bool palettePending = false, X2NmiAudioState audio = default)
    {
        ArgumentNullException.ThrowIfNull(clock);
        if (generalUploadByteCounts.Length > 31)
            throw new ArgumentOutOfRangeException(nameof(generalUploadByteCounts));
        foreach (ushort bytes in generalUploadByteCounts)
            if (bytes == 0)
                throw new ArgumentOutOfRangeException(nameof(generalUploadByteCounts));
        int tileQueueBytes = 0;
        foreach (byte bytes in tileUploadByteCounts)
        {
            if (bytes == 0)
                throw new ArgumentOutOfRangeException(nameof(tileUploadByteCounts));
            tileQueueBytes += 4 + bytes;
        }
        if (tileQueueBytes >= 0x800)
            throw new ArgumentOutOfRangeException(nameof(tileUploadByteCounts));

        long start = clock.MasterCycles, cpu = 0, dma = 0, refreshes = 0, blanks = 0, fields = 0;
        int transfers = 0;
        void Advance(int cycles)
        {
            var step = clock.AdvanceCpuWork(cycles);
            refreshes += step.RefreshStalls;
            blanks += step.VBlankEdges;
            fields += step.FieldEdges;
        }
        void Cpu(int cycles)
        {
            cpu += cycles;
            Advance(cycles);
        }
        void Dma(ushort bytes, int haltedCycle)
        {
            var work = SnesDmaTiming.GetWork((int) (clock.MasterCycles & 7), haltedCycle, [bytes]);
            dma += work.TotalMasterCycles;
            transfers++;
            Advance(work.TotalMasterCycles);
        }

        // Compiled instruction-path costs include the first opcode fetch of the
        // instruction halted by DMA. They are work between transfers, not fixed
        // per-frame delays. DMA alignment and refresh depend on the live clock.
        Cpu(1436);
        Dma(544, 8); // $2043..2076 OAM.
        if (palettePending)
        {
            Cpu(312);
            Dma(512, 8);
        }
        bool general = !generalUploadByteCounts.IsEmpty;
        if (general)
        {
            Cpu(4386 - (palettePending ? 28 : 0));
            for (int index = 0; index < generalUploadByteCounts.Length; index++)
            {
                if (index != 0)
                    Cpu(548);
                Dma(generalUploadByteCounts[index], 6); // $226D: next TXA halts on its internal cycle.
            }
        }
        if (!tileUploadByteCounts.IsEmpty)
        {
            Cpu(general ? 1064 : 4750 - (palettePending ? 28 : 0));
            for (int index = 0; index < tileUploadByteCounts.Length; index++)
            {
                if (index != 0)
                    Cpu(812);
                Dma(tileUploadByteCounts[index], 8);
            }
            Cpu(2168 + audio.AdditionalMasterCycles);
        }
        else
            Cpu((general ? 2270 : 5956 - (palettePending ? 28 : 0)) + audio.AdditionalMasterCycles);
        return new(cpu, dma, refreshes, clock.MasterCycles - start, transfers, blanks, fields);
    }
}
