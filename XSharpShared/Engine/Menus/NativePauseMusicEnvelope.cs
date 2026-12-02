using System;
using XSharp.Engine.Sound;

namespace XSharp.Engine.Menus;

/// <summary>Native SPC music attenuation: target $80/$FF, step $0200 at 62.5 Hz.
/// This clock is independent of stage simulation and the graphics fade.</summary>
public sealed class NativePauseMusicEnvelope
{
    public readonly record struct State(int Level, int Target, int Delay, int TimerPhase, int PendingTarget = 0);
    public State Snapshot { get; private set; } = new(255, 255, 0, 0);
    //DD's low byte staysFF in the retained trilogy captures. Decoded music
    //already includes the full-scale DD curve, so apply a relative amplitude.
    public float Gain => NativeMusicFadeControl.EvaluateCurve((ushort)((Snapshot.Level << 8) | 255)) /
        (float)NativeMusicFadeControl.EvaluateCurve(ushort.MaxValue);
    public void Reduce(int delay)
    {
        Schedule(128, delay);
    }

    public void Resume()
    {
        Schedule(255, 2); // CPU queue/NMI handoff before the first SPC change.
    }

    private void Schedule(int target, int delay)
    {
        if (delay < 0 || delay > 1024)
            throw new ArgumentOutOfRangeException(nameof(delay));
        Snapshot = delay == 0 ? Snapshot with
        {
            Target = target,
            Delay = 0,
            PendingTarget = 0
        } :
            Snapshot with
            {
                PendingTarget = target,
                Delay = delay
            };
    }
    public void Reset()
    {
        Snapshot = new(255, 255, 0, 0);
    }

    public void Advance()
    {
        var state = Snapshot;
        int phase = state.TimerPhase + 125, ticks = phase / 120;
        phase %= 120;
        int delay = System.Math.Max(0, state.Delay - 1), level = state.Level, target = state.Target, pending = state.PendingTarget;
        if (delay == 0 && pending != 0)
        {
            target = pending;
            pending = 0;
        }
        // The APU keeps running the previous command until the queued one arrives.
        level = level > target ? System.Math.Max(target, level - ticks * 2) : System.Math.Min(target, level + ticks * 2);
        Snapshot = new(level, target, delay, phase, pending);
    }
    public void Restore(State state)
    {
        if (state.Level is < 0 or > 255 || state.Target is not (128 or 255) || state.Delay is < 0 or > 1024 || state.TimerPhase is < 0 or >= 120 ||
            state.PendingTarget is not (0 or 128 or 255) || (state.Delay == 0) != (state.PendingTarget == 0))
            throw new ArgumentException("Invalid native pause music envelope.", nameof(state));
        Snapshot = state;
    }
}
