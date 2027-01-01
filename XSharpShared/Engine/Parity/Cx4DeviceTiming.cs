using System;

namespace XSharp.Engine.Parity;

/// <summary>NTSC CPU line at which page selection or command completion becomes visible.</summary>
internal static class Cx4DeviceTiming
{
    internal const int CacheFill = 256 * (1 + 4); // One wait per program word.
    private const long cpuHz = 21_477_272;
    private const long deviceHz = 20_000_000;

    // BSNES advances an idle Hitachi DSP to the first tick at or after
    // each sync. Rounding the interval instead loses the divider phase.
    internal static long ElapsedTicks(long first, long last)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(first);
        ArgumentOutOfRangeException.ThrowIfLessThan(last, first);
        return TicksAt(last) - TicksAt(first);

        // Split off whole seconds to avoid overflowing the product.
        static long TicksAt(long n) => n / cpuHz * deviceHz +
            (n % cpuHz * deviceHz + cpuHz - 1) / cpuHz;
    }

    // An idle bus cannot publish completion in the middle of a scanline.
    // Bound the earliest possible line across all divider and CPU phases,
    // including a full six-clock step debited at the last synchronization.
    internal static int EarliestCompletionLine(int deviceCycles)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(deviceCycles);
        int lines = 1;
        while (((1364L * lines + 6) * deviceHz + cpuHz - 1) / cpuHz <= deviceCycles)
            lines++;
        return lines;
    }

    internal static long Completion(SnesNtscCpuClock clock, int deviceCycles, bool followsPageRead)
    {
        // The core defers coprocessor synchronization to scanline boundaries.
        // An idle device first observes a host write on the next synchronization
        // and may consume the clocks accumulated since the preceding one.
        long origin = clock.MasterCycles - clock.HorizontalMasterCycles;
        int line = clock.Scanline;
        bool odd = clock.OddField;
        // $26B8..$26C4. From the last successful LDA's start to the
        // command write takes 40 + 16 + 16 + 14 + 40. Its strobe is at +36.
        // After the line edge that strobe is at H=0..76. No refresh or
        // interrupt intervenes between it and the write on this path.
        const int pageReadToWrite = 126;
        int h = clock.HorizontalMasterCycles;
        bool knownPoll = followsPageRead && h is >= 90 and <= 166 && (h & 1) == 0;
        int firstOverrun = knownPoll ? PollOverrun(pageReadToWrite - h) : 0;
        long elapsed = 0;
        for (int lines = 1; ; lines++)
        {
            elapsed += odd && line == 240 ? 1360 : 1364;
            if (++line == 262)
            {
                odd = !odd;
                line = 0;
            }

            // The core debits the entire CPU step before ticking the
            // counters. For a masked command wait both crossings are
            // in known loops. Refresh stalls the CPU but not the device.
            long earliest = elapsed - 6, latest = elapsed + 6;
            if (knownPoll)
            {
                long intrinsic = elapsed - 40L * lines - h;
                earliest = latest = elapsed + PollOverrun(intrinsic) - firstOverrun;
                if (clock.HasAbsoluteOrigin)
                {
                    long first = origin + firstOverrun;
                    if (ElapsedTicks(first, checked(first + earliest)) <= deviceCycles)
                        continue;
                    return origin + elapsed;
                }
            }

            // With unknown divider phase the device can have received
            // either floor or ceiling of the debit at the frequency ratio.
            long maximum = (latest * deviceHz + cpuHz - 1) / cpuHz;
            if (maximum <= deviceCycles)
                continue;
            long minimum = earliest * deviceHz / cpuHz;
            if (minimum <= deviceCycles)
                throw new NotSupportedException("Device retirement needs the exact coprocessor phase at this edge.");
            return origin + elapsed;
        }
    }

    // Both $7F5E loops execute a 40-clock long LDA, 16-clock AND and
    // 22-clock taken BNE. The nine eight-clock reads split into two
    // four-clock steps each. The last six clocks are a single idle.
    // A negative offset is in the iteration before the successful LDA.
    private static int PollOverrun(long offset)
    {
        int phase = (int) (offset % 78);
        if (phase < 0) phase += 78;
        return phase <= 72 ? (4 - phase % 4) % 4 : 78 - phase;
    }
}
