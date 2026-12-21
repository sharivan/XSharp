using System;

namespace XSharp.Engine.Levels;

/// <summary>Shared SNES camera clock: decrement duration, toggle phase at the
/// requested interval and alternate between the given offset and zero.</summary>
[XSharp.Serialization.Serializable]
public class SteppedShakeControl
{
    private byte remaining, interval, countdown, amplitude;
    private bool alternate;
    public bool Active => remaining != 0;
    public int Offset => Active && !alternate ? amplitude : 0;
    public int Remaining => remaining;
    public void Begin(byte duration, byte strength, byte period)
    {
        if (period == 0) throw new ArgumentOutOfRangeException(nameof(period));
        remaining = duration; amplitude = strength; interval = countdown = period; alternate = false;
    }
    public void Restore(byte duration, byte strength, byte period, byte untilToggle, bool alternatePhase)
    {
        if (untilToggle == 0 || untilToggle > period) throw new ArgumentOutOfRangeException(nameof(untilToggle));
        Begin(duration, strength, period);
        countdown = untilToggle;
        alternate = alternatePhase;
    }

    public void Advance()
    {
        if (!Active || --remaining == 0) return;
        if (--countdown == 0) { alternate = !alternate; countdown = interval; }
    }
}
