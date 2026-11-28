using System;

namespace XSharp.Engine.Players;

/// <summary>X1 $84:A333 initialization and $80:E19A vertical camera effect.
/// This presentation clock never changes the tracking camera or collision.</summary>
public sealed class X1HeadImpactShakeControl
{
    public readonly record struct State(byte Remaining, bool Phase);
    private State state;
    public State Snapshot => state;
    public int OffsetY => state.Remaining != 0 && !state.Phase ? 3 : 0;
    public void Begin() => state = new(15,false);
    public void Advance()
    {
        if(state.Remaining==0)return;
        byte remaining=(byte)(state.Remaining-1);
        state=remaining==0?default:new(remaining,!state.Phase);
    }
    public void Restore(State value)
    {
        if(value.Remaining>15||value.Remaining==0&&value.Phase)
            throw new ArgumentException("Invalid X1 head-impact shake state.",nameof(value));
        state=value;
    }
}
