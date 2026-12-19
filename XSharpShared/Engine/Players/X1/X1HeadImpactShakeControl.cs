using System;

namespace XSharp.Engine.Players;

/// <summary>X1 $84:A333 initialization and $80:E19A vertical camera effect.
/// This presentation clock never changes the tracking camera or collision.</summary>
public sealed class X1HeadImpactShakeControl
{
    public readonly record struct State(byte Remaining, bool Phase, byte Duration = 15);

    public State Snapshot
    {
        get; private set;
    }
    public int OffsetY => Snapshot.Remaining != 0 && !Snapshot.Phase ? 3 : 0;
    public void Begin()
    {
        Snapshot = new(15, false);
    }

    // $82:87A9 calls the same vertical channel with A = 30.
    public void BeginCrusherImpact() => Snapshot = new(30, false, 30);

    // $82:BAD7 and $82:E68D restart the same pulse at different lengths.
    public void BeginBeeBladerImpact(bool landing)
    {
        byte duration = landing ? (byte)48 : (byte)32;
        Snapshot = new(duration, false, duration);
    }

    public void Advance()
    {
        if (Snapshot.Remaining == 0)
            return;
        byte remaining = (byte) (Snapshot.Remaining - 1);
        Snapshot = remaining == 0 ? default : new(remaining, !Snapshot.Phase, Snapshot.Duration);
    }
    public void Restore(State value)
    {
        // Older snapshots predate Duration and only supported helmet impacts.
        if (value.Duration == 0 && value.Remaining > 0)
            value = value with { Duration = 15 };
        if (value.Duration is not (0 or 15 or 30 or 32 or 48) || value.Remaining > value.Duration ||
            value.Remaining == 0 && value.Phase)
            throw new ArgumentException("Invalid X1 head-impact shake state.", nameof(value));
        Snapshot = value.Remaining == 0 ? default : value;
    }
}
