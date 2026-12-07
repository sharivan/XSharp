using System;

namespace XSharp.Engine.Timing;

/// <summary>Monotonic presentation deadlines with an exact rational period.
/// The host supplies clock ticks and performs the wait; no device, sleep or
/// simulation state is retained here.</summary>
public sealed class FrameDeadlineClock
{
    private readonly long frequency, whole, fraction;
    private readonly int rate;
    private long remainder;
    public long NextDeadline { get; private set; }
    public FrameDeadlineClock(long frequency, int rate)
    {
        if(rate<1 || frequency<rate)throw new ArgumentOutOfRangeException(nameof(rate));
        this.frequency=frequency;this.rate=rate;whole=frequency/rate;fraction=frequency%rate;
    }
    public void Reset(long now)
    {
        NextDeadline=now;remainder=0;ScheduleNext();
    }
    public long Remaining(long now)=>System.Math.Max(0,NextDeadline-now);
    public void Complete(long now)
    {
        // Long stalls (debugger, device reset, blocking presentation) should
        // not trigger an unthrottled burst of catch-up renders.
        if(now-NextDeadline>=whole+1)Reset(now);
        else ScheduleNext();
    }
    private void ScheduleNext()
    {
        NextDeadline+=whole;remainder+=fraction;
        if(remainder>=rate){NextDeadline++;remainder-=rate;}
    }
}
