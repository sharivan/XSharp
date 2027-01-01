using System;

namespace XSharp.Engine.Parity;

internal ref partial struct X3TaskReturnClock
{
    // $26B8..$26C4 observes the page at H0..76. The command follows
    // 90 clocks later. Subtract one refresh per line, reserve the
    // short line and let the first successful read sample at +36.
    // A cold page or a later device retirement can only add polls.
    internal static int MinimumCommandRetries(int deviceCycles)
    {
        int lines = Cx4DeviceTiming.EarliestCompletionLine(deviceCycles);
        int latestWrite = Retry - 2 + Trigger - StatusStrobe;
        int work = checked(lines * (1364 - 40) - 4 - latestWrite - StatusStrobe);
        return (work + Retry - 1) / Retry;
    }

    /// <summary>
    /// Given the physical VBlank edge opening an ordinary post, can even
    /// the earliest possible acknowledgement clear the next one in time?
    /// The service projection must only include known CPU work. Missing
    /// transfers, event visits and page waits contribute zero. A negative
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

        int busy = MinimumCommandRetries(deviceCycles);
        path.SubmitFromCameraEvents(state, default, new(0, 0, busy), null);
        return path.Yield().Interrupt?.BlockedHandler.HasValue == true;
    }
}
