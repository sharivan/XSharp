using System;

namespace XSharp.Engine.Timing;

/// <summary>Converts elapsed monotonic time to whole simulation ticks, independently
/// of presentation frequency. Fractions carry between calls; no game state or input
/// is consumed by calls which return zero. Manual frame advance bypasses this clock.</summary>
public sealed class FixedRateClock
{
    private readonly long frequency;
    private readonly int rate;
    private long previous, remainder;
    private bool initialized;

    public FixedRateClock(long frequency, int rate)
    {
        if (rate < 1 || frequency < rate || frequency > long.MaxValue / rate)
            throw new ArgumentOutOfRangeException(nameof(frequency));
        this.frequency = frequency;
        this.rate = rate;
    }

    /// <summary>Loading and device resets are host discontinuities, not gameplay time.</summary>
    public void Reset() { initialized = false; remainder = 0; }

    public int Consume(long now)
    {
        if (!initialized)
        {
            initialized = true;
            previous = now;
            return 1;
        }
        long elapsed = now - previous;
        previous = now;
        // Do not replay seconds of updates after a breakpoint, blocking load or
        // suspended window. Ordinary missed refreshes still catch up in full.
        if (elapsed < 0 || elapsed > frequency / 4)
        {
            remainder = 0;
            return 1;
        }
        long accumulated = remainder + elapsed * rate;
        int ticks = (int) (accumulated / frequency);
        remainder = accumulated % frequency;
        return ticks;
    }
}
