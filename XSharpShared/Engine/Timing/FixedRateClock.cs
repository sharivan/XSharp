using System;

namespace XSharp.Engine.Timing;

/// <summary>Converts elapsed monotonic time to whole simulation ticks, independently
/// of presentation frequency up to the simulation rate. At most one tick is
/// admitted per presentation: a slow renderer slows gameplay instead of hiding
/// intermediate updates. Fractions carry; repeated presentations consume no input.
/// Manual frame advance bypasses this clock.</summary>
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
    public void Reset() { initialized = false; remainder = rate - 1; }

    public int Consume(long now)
    {
        if (!initialized)
        {
            initialized = true;
            previous = now;
            // Integer timestamps/deadlines round fractional periods down. Admit
            // within one clock quantum so 60 Hz does not alternate 0/2 due ticks.
            remainder = rate - 1;
            return 1;
        }
        long elapsed = now - previous;
        previous = now;
        // Do not replay seconds of updates after a breakpoint, blocking load or
        // suspended window. A slow presentation never accumulates catch-up work.
        if (elapsed < 0 || elapsed > frequency / 4)
        {
            remainder = rate - 1;
            return 1;
        }
        long accumulated = remainder + elapsed * rate;
        int ticks = (int) (accumulated / frequency);
        remainder = accumulated % frequency;
        return System.Math.Min(1, ticks);
    }
}
