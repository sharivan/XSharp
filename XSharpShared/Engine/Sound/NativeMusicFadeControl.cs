using System;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Sound;

/// <summary>Capcom SPC F5/F6 music fade at066E and03DA, expressed independently
/// of output devices. F6 fades out; F5 fades in. Effects bypass this multiplier.</summary>
[Serializable]
public sealed class NativeMusicFadeControl
{
    [Serializable]
    public readonly record struct State(byte Direction, ushort Step, ushort Accumulator,
        int TimerPhase = 0, byte PendingCommand = 0, byte PendingParameter = 0, int Delay = 0);
    private State state;
    public State Snapshot => state;
    public float Gain => state.Direction == 0 ? 1 : EvaluateCurve(EffectiveLevel) / 256f;
    public ushort EffectiveLevel => state.Direction == 0 ? ushort.MaxValue : state.Direction == 1 ? (ushort)(65535 - state.Accumulator) : state.Accumulator;
    /// <summary>SPC0C44's interpolated amplitude byte, before MUL's /256.
    /// The same curve is verified in the three source drivers.</summary>
    public static byte EvaluateCurve(ushort level)
    {
        int index = level >> 12, fraction = (level >> 4) & 255;
        return (byte)(NativeMusicFadeData.Curve[index] +
            ((NativeMusicFadeData.Curve[index + 1] - NativeMusicFadeData.Curve[index]) * fraction >> 8));
    }
    public void Submit(byte command, byte parameter, int delay = 0)
    {
        if (command is not (0xF5 or 0xF6) || delay is < 0 or > 1024)
            throw new ArgumentOutOfRangeException(nameof(command));
        if (delay == 0) { state = state with { PendingCommand = 0, PendingParameter = 0, Delay = 0 }; Apply(command, parameter); }
        else state = state with { PendingCommand = command, PendingParameter = parameter, Delay = delay };
    }
    private void Apply(byte command, byte parameter)
    {
        byte direction = command == 0xF5 ? (byte)255 : (byte)1;
        if (direction == state.Direction) return; //Same-direction requests do not change the native step.
        if (parameter == 0) { state = state with { Direction = 0, Step = 0, Accumulator = 0 }; return; }
        ushort accumulated = state.Direction == 0 ? (ushort)0 : (ushort)(65535 - state.Accumulator);
        state = state with { Direction = direction, Step = (ushort)(parameter << 8), Accumulator = accumulated };
    }
    public void Advance()
    {
        if (state.Delay > 0)
        {
            state = state with { Delay = state.Delay - 1 };
            if (state.Delay == 0)
            {
                byte command = state.PendingCommand, parameter = state.PendingParameter;
                state = state with { PendingCommand = 0, PendingParameter = 0 };
                Apply(command, parameter);
            }
        }
        int phase = state.TimerPhase + 125, ticks = phase / 120;
        state = state with { TimerPhase = phase % 120 };
        for (int i = 0; i < ticks; i++) AdvanceTick();
    }
    public void AdvanceTick()
    {
        int sum = state.Accumulator + state.Step;
        if (sum > 65535)
            state = state with { Accumulator = 65535, Step = 0, Direction = state.Direction == 255 ? (byte)0 : state.Direction };
        else state = state with { Accumulator = (ushort)sum };
    }
    public void Restore(State value)
    {
        if (value.Direction is not (0 or 1 or 255) || (value.Step & 255) != 0 || value.TimerPhase is < 0 or >= 120 ||
            value.Delay is < 0 or > 1024 || value.PendingCommand is not (0 or 0xF5 or 0xF6) ||
            (value.Delay == 0) != (value.PendingCommand == 0) || value.PendingCommand == 0 && value.PendingParameter != 0)
            throw new ArgumentException("Invalid native music fade state.", nameof(value));
        state = value;
    }
}
