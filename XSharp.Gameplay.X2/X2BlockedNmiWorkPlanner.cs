using XSharp.Engine.Parity;

namespace XSharp.Gameplay.X2;

internal readonly record struct X2BlockedNmiArrivals(long Gate, long Post, long Return);

/// <summary>
/// X2 USA normal video mode with $09CE already posted. Both transfer gates
/// are closed, but $7E:2596 still waits for the automatic port read. Assumes
/// BSNESv115+ noninterlaced NTSC timing, enabled port one and valid pads.
/// Delivery can be deferred within VBlank by a masked interval. As with the normal
/// planner, the host owns interrupt entry, the relocated jump and RTI.
/// </summary>
public static class X2BlockedNmiWorkPlanner
{
    public static X2NmiWorkResult Run(SnesNtscCpuClock clock) => Run(clock, out _);

    internal static X2NmiWorkResult Run(SnesNtscCpuClock clock, out X2BlockedNmiArrivals arrivals)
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
        const int gate = 32 + 32 + 22 + 16; // $2027..2032, BNE skips the reader
        const int post = 32 + 32 + 46;      // $2034..203A, STA / STZ / JSR
        const int sample = 26;   // $2596 LDA $4212 through the I/O read strobe
        const int portWords = 784; // $259C..25DB
        const int restore = 172; // $203D..2041
        int cpu = entry + display + gate + post + sample;
        var entryWork = clock.AdvanceCpuWork(entry + display);
        long atGate = clock.MasterCycles;
        var gateWork = clock.AdvanceCpuWork(gate);
        long atPost = clock.MasterCycles;
        var postWork = clock.AdvanceCpuWork(post + sample);
        long stalls = entryWork.RefreshStalls + gateWork.RefreshStalls + postWork.RefreshStalls;
        while (clock.MasterCycles < ready)
        {
            stalls += clock.AdvanceCpuWork(66).RefreshStalls; // LDA, LSR, taken BCS
            cpu += 66;
        }
        const int tail = 60 - sample + portWords + restore;
        SnesCpuClockAdvance tailWork = clock.AdvanceCpuWork(tail);
        arrivals = new(atGate, atPost, clock.MasterCycles);
        // Only an early handler can retry, well before the end of the field.
        return new(cpu + tail, 0, stalls + tailWork.RefreshStalls, clock.MasterCycles - start,
            0, 0, entryWork.FieldEdges + gateWork.FieldEdges + postWork.FieldEdges + tailWork.FieldEdges);
    }
}
