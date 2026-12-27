using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

/// <summary>
/// X2 USA normal video mode with $09CE already posted. Both transfer gates
/// are closed, but $7E:2596 still waits for the automatic port read. Assumes
/// BSNESv115+ noninterlaced NTSC timing, enabled port one and valid pads.
/// Delivery can be deferred within VBlank by a masked interval. As with the normal
/// planner, the host owns interrupt entry, the relocated jump and RTI.
/// </summary>
public static class X2BlockedNmiWorkPlanner
{
    public static X2NmiWorkResult Run(SnesNtscCpuClock clock)
    {
        ArgumentNullException.ThrowIfNull(clock);
        long start = clock.MasterCycles;
        long origin = start - clock.HorizontalMasterCycles - (clock.Scanline - 225) * 1364;
        if (clock.OddField && clock.Scanline > 240)
            origin += 4; // Scanline 240 is short on noninterlaced odd fields.
        if (clock.Scanline is < 225 or > 261 || origin < 225 * 1364 || (start & 1) != 0 || (origin & 3) != 0)
            throw new ArgumentException("Expected an absolute NTSC clock within VBlank.", nameof(clock));

        // The first divider edge in H=130..384 starts the automatic poll.
        // HVBJOY bit zero remains set while the 128-clock counter is below 33.
        long first = (origin + 130 + 255) & ~255L;
        long ready = first + 33 * 128;
        const int entry = 536;   // $2000..2024
        const int display = 616; // $22E0..233E taking the $2309 skip
        const int input = 212;   // $2027..203A taking the $202D skip
        const int sample = 26;   // $2596 LDA $4212 through the I/O read strobe
        const int portWords = 784; // $259C..25DB
        const int restore = 172; // $203D..2041
        int cpu = entry + display + input + sample;
        SnesCpuClockAdvance entryWork = clock.AdvanceCpuWork(cpu);
        long stalls = entryWork.RefreshStalls;
        while (clock.MasterCycles < ready)
        {
            stalls += clock.AdvanceCpuWork(66).RefreshStalls; // LDA, LSR, taken BCS
            cpu += 66;
        }
        const int tail = 60 - sample + portWords + restore;
        SnesCpuClockAdvance tailWork = clock.AdvanceCpuWork(tail);
        // Only an early handler can retry, well before the end of the field.
        return new(cpu + tail, 0, stalls + tailWork.RefreshStalls, clock.MasterCycles - start,
            0, 0, entryWork.FieldEdges + tailWork.FieldEdges);
    }
}
