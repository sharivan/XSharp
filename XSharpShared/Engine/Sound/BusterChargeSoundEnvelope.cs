using System;

namespace XSharp.Engine.Sound;

/// <summary>Optional listening-comfort policy, independent of native charge,
/// rendering, audio devices and the stage-music pause envelope.</summary>
public sealed class BusterChargeSoundEnvelope
{
    public readonly record struct State(int FullUpdates);
    public State Snapshot { get; private set; } = new(-1);
    public void Reset() => Snapshot = new(-1);
    public void Advance(bool maximum)
        => Snapshot = new(maximum ? System.Math.Min(1000000, Snapshot.FullUpdates + 1) : -1);
    public float Gain(float volume, int fullMode, float fullVolume, int fadeUpdates)
    {
        if (!float.IsFinite(volume) || volume is < 0 or > 1 || !float.IsFinite(fullVolume) ||
            fullVolume is < 0 or > 1 || fullMode is < 0 or > 2 || fadeUpdates is < 0 or > 600)
            throw new ArgumentOutOfRangeException(nameof(volume));
        if (fullMode == 0 || Snapshot.FullUpdates < 0) return volume;
        float progress = fadeUpdates == 0 ? 1 : System.Math.Min(1, Snapshot.FullUpdates / (float)fadeUpdates);
        float target = fullMode == 2 ? 0 : fullVolume;
        return volume * (1 + (target - 1) * progress);
    }
    public void Restore(State state)
    {
        if (state.FullUpdates is < -1 or > 1000000)
            throw new ArgumentException("Invalid buster charge sound envelope.", nameof(state));
        Snapshot = state;
    }
}
