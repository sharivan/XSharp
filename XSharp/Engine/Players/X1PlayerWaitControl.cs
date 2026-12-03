using System;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X1 action1E at81:8B4D. Q8 speeds here are positive-down; the
/// source stores positive-up. Air updates move with gravity without a terminal
/// clamp and do not advance animation. The scene owner cancels the action.</summary>
[Serializable]
public sealed class X1PlayerWaitControl
{
    public enum Phase { Pending, Air, Grounded, Reinitialize, Done }
    [Serializable]
    public readonly record struct State(Phase Phase, int Entry, byte Remaining);
    public readonly record struct Input(bool Floor, short VelocityX, short VelocityY, byte HorizontalDeceleration = 0);
    public readonly record struct Update(short VelocityX, short VelocityY, short MotionX, short MotionY,
        bool GroundPose, byte Image, bool ResetMovement = false);
    private State state = new(Phase.Pending, -1, 0);
    public State Snapshot => state;
    public bool Active => state.Phase != Phase.Done;
    public bool Waiting => state.Phase is Phase.Air or Phase.Grounded or Phase.Reinitialize;
    private X1CapsulePlayerData.Entry[] Script => state.Phase == Phase.Air ? X1CapsulePlayerData.Air : X1CapsulePlayerData.Ground;
    public byte Image => state.Entry < 0 ? (byte)0 : Script[state.Entry].Image;
    public void Cancel() => state = new(Phase.Done, -1, 0);

    public Update Advance(Input input)
    {
        switch (state.Phase)
        {
            case Phase.Done: return default;
            case Phase.Pending:
            case Phase.Reinitialize:
                state = new(input.Floor ? Phase.Grounded : Phase.Air, 0,
                    (input.Floor ? X1CapsulePlayerData.Ground : X1CapsulePlayerData.Air)[0].Duration);
                return new(input.Floor ? input.VelocityX : (short)0, input.Floor ? input.VelocityY : (short)0,
                    0, 0, input.Floor, Image, ResetMovement: true);
            case Phase.Air:
                if (input.Floor)
                {
                    state = new(Phase.Grounded, 0, X1CapsulePlayerData.Ground[0].Duration);
                    return new(input.VelocityX, input.VelocityY, 0, 0, true, Image, ResetMovement: true);
                }
                short vx = unchecked((short)(input.VelocityX - input.HorizontalDeceleration));
                short vy = unchecked((short)(input.VelocityY + X1CapsulePlayerData.Gravity));
                return new(vx, vy, vx, vy, false, Image);
            case Phase.Grounded:
                if (!input.Floor) state = state with { Phase = Phase.Reinitialize };
                AdvanceGroundAnimation();
                return new(input.VelocityX, input.VelocityY, 0, 0, true, Image);
            default: throw new InvalidOperationException("Invalid X1 player wait phase.");
        }
    }
    private void AdvanceGroundAnimation()
    {
        byte remaining = (byte)(state.Remaining - 1); int entry = state.Entry;
        if (remaining == 0)
        {
            entry = (X1CapsulePlayerData.Ground[entry].Flags & 128) != 0 ? X1CapsulePlayerData.GroundLoop : entry + 1;
            remaining = X1CapsulePlayerData.Ground[entry].Duration;
        }
        state = state with { Entry = entry, Remaining = remaining };
    }
    public void Restore(State value)
    {
        var script = value.Phase == Phase.Air ? X1CapsulePlayerData.Air : X1CapsulePlayerData.Ground;
        bool valid = value.Phase switch
        {
            Phase.Pending or Phase.Done => value.Entry == -1 && value.Remaining == 0,
            Phase.Air => value.Entry == 0 && value.Remaining == script[0].Duration,
            Phase.Grounded or Phase.Reinitialize => value.Entry >= 0 && value.Entry < script.Length &&
                value.Remaining >= 1 && value.Remaining <= script[value.Entry].Duration,
            _ => false
        };
        if (!valid) throw new ArgumentException("Invalid X1 player wait state.", nameof(value));
        state = value;
    }
}
