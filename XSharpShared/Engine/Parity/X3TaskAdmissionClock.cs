using System;

namespace XSharp.Engine.Parity;

internal ref partial struct X3TaskReturnClock
{
    // The first line boundary after the page write is the earliest
    // possible successful page strobe. The command follows 90 clocks
    // later on that same line. Only a later synchronization can expose
    // its result. Ending at H0 omits the nonnegative poll alignment.
    internal static int EarliestCommandPoll(SnesNtscCpuClock phase, int deviceCycles)
    {
        int lines = Cx4DeviceTiming.EarliestCompletionLine(deviceCycles);
        if (lines > 30)
            throw new NotSupportedException("The command exceeds the masked single-post window.");
        int remaining = phase.MasterCyclesPerLine - phase.HorizontalMasterCycles;
        if (phase.HorizontalMasterCycles < phase.RefreshPosition) remaining -= 40;
        int clocks = remaining + lines * (1364 - 40);
        if (phase.OddField && phase.Scanline < 240 && phase.Scanline + lines >= 240)
            clocks -= 4;
        return clocks;
    }

    /// <summary>
    /// Given the physical VBlank edge opening an ordinary post, can even
    /// the earliest possible acknowledgement clear the next one in time?
    /// The service projection must only include known CPU work. Missing
    /// transfers, event visits and extra page polls contribute zero. A negative
    /// answer to MustDiscard leaves the scheduler's normal admission intact.
    /// </summary>
    internal static bool MustDiscard(long edge, byte[] state, int front, int deviceCycles)
    {
        var phase = SnesNtscCpuClock.FromNonInterlacedPowerOn(edge);
        if (phase.Scanline != 225 || phase.HorizontalMasterCycles != 0)
            throw new ArgumentException("Expected the physical NTSC VBlank edge.", nameof(edge));
        ArgumentOutOfRangeException.ThrowIfNegative(front);
        var path = new X3TaskReturnClock(phase, state, 0, 0, Entry.CameraEvents, 0x13B);
        var handler = path.PlanNormal(default, default, portReady: false);
        // Ignore the last instruction before vectoring. Each DMA includes
        // 16 clocks of startup and at least two clocks each of alignment
        // and resume. Even a previously posted task needs the successful
        // $8103 load, untaken BEQ and the descriptor resume.
        const int fetch = 32 + 16 + 46 + 16 + 160 + 292;
        phase.AdvanceCpuWork(checked(handler.CpuCycles + 8 * handler.Bytes + 20 * handler.Transfers + fetch + front));
        if (phase.Scanline > 225 || phase.Scanline == 225 && phase.HorizontalMasterCycles > 6)
            throw new NotSupportedException("The front must return before a second pending post.");

        path.SubmitFromCameraEvents(state, default, default, null, deviceCycles);
        return path.Yield().Interrupt?.BlockedHandler.HasValue == true;
    }
}
