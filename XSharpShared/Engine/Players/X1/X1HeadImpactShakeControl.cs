using System;

namespace XSharp.Engine.Players;

/// <summary>X1 $84:A333 initialization and $80:E19A vertical camera effect.
/// This presentation clock never changes the tracking camera or collision.</summary>
public sealed class X1HeadImpactShakeControl
{
    public readonly record struct State(byte Remaining, bool Phase);

    public State Snapshot
    {
        get; private set;
    }
    public int OffsetY => Snapshot.Remaining != 0 && !Snapshot.Phase ? 3 : 0;
    public void Begin()
    {
        Snapshot = new(15, false);
    }

    public void Advance()
    {
        if (Snapshot.Remaining == 0)
            return;
        byte remaining = (byte) (Snapshot.Remaining - 1);
        Snapshot = remaining == 0 ? default : new(remaining, !Snapshot.Phase);
    }
    public void Restore(State value)
    {
        if (value.Remaining > 15 || value.Remaining == 0 && value.Phase)
            throw new ArgumentException("Invalid X1 head-impact shake state.", nameof(value));
        Snapshot = value;
    }
}
