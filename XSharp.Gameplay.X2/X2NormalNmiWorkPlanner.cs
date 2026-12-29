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
        ReadOnlySpan<byte> tileUploadByteCounts, bool palettePending = false, X2NmiAudioState audio = default) =>
        Run(clock, generalUploadByteCounts, tileUploadByteCounts, 0, palettePending, audio);

    /// <summary>
    /// Normal mode including the six fixed-source requests at $7E:219D..2234.
    /// The low six bits of $A3 are independent of descriptor and tile queues.
    /// </summary>
    public static X2NmiWorkResult Run(SnesNtscCpuClock clock, ReadOnlySpan<ushort> generalUploadByteCounts,
        ReadOnlySpan<byte> tileUploadByteCounts, byte fixedFillMask, bool palettePending = false,
        X2NmiAudioState audio = default) =>
        Run(clock, generalUploadByteCounts, tileUploadByteCounts, fixedFillMask, palettePending, audio, false);

    internal static X2NmiWorkResult Run(SnesNtscCpuClock clock, ReadOnlySpan<ushort> generalUploadByteCounts,
        ReadOnlySpan<byte> tileUploadByteCounts, byte fixedFillMask, bool palettePending,
        X2NmiAudioState audio, bool playerPalettePending)
    {
        ArgumentNullException.ThrowIfNull(clock);
        if (fixedFillMask > 0x3F)
            throw new ArgumentOutOfRangeException(nameof(fixedFillMask));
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
        int prefix = 0;
        if (palettePending)
        {
            Cpu(312);
            Dma(512, 8);
            prefix = 28;
        }
        else if (playerPalettePending)
        {
            // $7E:209A..20B9, only if $A1 was clear. The second test
            // and explicit CGADD cost 46 + 16 more clocks before DMA.
            // Only one STZ remains after it, skipping a further 70 clocks.
            Cpu(374);
            Dma(96, 8);
            prefix = 98;
        }
        if (fixedFillMask != 0)
        {
            // The original 4386-clock route to the first general DMA consists
            // of 3582 clocks before $219D, the empty-mask 64, then 740 from
            // $2236. Replace only the middle section, at its actual phase.
            Cpu(3582 - prefix + 304 + 8); // Include the next opcode fetch.
            for (int bit = 0; bit < 6; bit++)
            {
                if ((fixedFillMask & (1 << bit)) == 0)
                {
                    Cpu(60); // LSR and taken BCC
                    continue;
                }
                // The later destinations reload Y with a smaller count.
                // The next LSR or SEP halts on its second bus cycle.
                Cpu(bit < 3 ? 196 : 220);
                Dma((ushort) (bit < 3 ? 0x1000 : bit == 3 ? 0x400 : 0x300), 8);
            }
            Cpu(22 - 8); // $2234 restores byte indexes. Its opcode was already charged.
            prefix = 3582 + 64;
        }

        bool general = !generalUploadByteCounts.IsEmpty;
        if (general)
        {
            Cpu(4386 - prefix);
            for (int index = 0; index < generalUploadByteCounts.Length; index++)
            {
                if (index != 0)
                    Cpu(548);
                Dma(generalUploadByteCounts[index], 6); // $226D: next TXA halts on its internal cycle.
            }
        }
        if (!tileUploadByteCounts.IsEmpty)
        {
            Cpu(general ? 1064 : 4750 - prefix);
            for (int index = 0; index < tileUploadByteCounts.Length; index++)
            {
                if (index != 0)
                    Cpu(812);
                Dma(tileUploadByteCounts[index], 8);
            }
            Cpu(2168 + audio.AdditionalMasterCycles);
        }
        else
            Cpu((general ? 2270 : 5956 - prefix) + audio.AdditionalMasterCycles);
        return new(cpu, dma, refreshes, clock.MasterCycles - start, transfers, blanks, fields);
    }
}
