using System;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X1 USA81:900D..9050 player action42. Native43-update standing
/// cast, separated from projectile allocation and renderer/audio devices.</summary>
[Serializable]
public sealed class X1HadoukenActionControl
{
    public enum Phase { Begin, Prepare, Release, Complete }
    [Serializable]
    public readonly record struct State(Phase Phase, int Entry, byte Remaining);
    public readonly record struct Update(byte Image = 0, byte AnimationFlags = 0,
        bool EmitProjectile = false, byte? SoundCommand = null, bool Complete = false);
    public State Snapshot { get; private set; }
    public bool Active => Snapshot.Phase != Phase.Complete;
    private X1HadoukenData.Entry Frame => Script[Snapshot.Entry];
    private X1HadoukenData.Entry[] Script => Snapshot.Phase == Phase.Prepare ? X1HadoukenData.Prepare : X1HadoukenData.Release;

    /// <summary>The +33 buster-selection check occurs at emission, independently
    /// of initial command admission. SoundAF is requested before slot allocation;
    /// a failed projectile allocation must not retry or cancel this animation.</summary>
    public Update Advance(bool busterSelected = true)
    {
        switch (Snapshot.Phase)
        {
            case Phase.Begin:
                Select(Phase.Prepare);
                break;
            case Phase.Prepare:
                if ((Frame.Flags & 128) != 0)
                {
                    Select(Phase.Release);
                    if (busterSelected) return new(Frame.Image, Frame.Flags, true, 0xAF);
                    // The non-buster branch reaches the normal animation tick.
                    AdvanceAnimation();
                }
                else AdvanceAnimation();
                break;
            case Phase.Release:
                if ((Frame.Flags & 128) != 0)
                {
                    Snapshot = Snapshot with { Phase = Phase.Complete };
                    return new(Complete: true);
                }
                AdvanceAnimation();
                break;
            case Phase.Complete: return default;
            default: throw new InvalidOperationException("Invalid Hadouken cast phase.");
        }
        return new(Frame.Image, Frame.Flags);
    }
    private void Select(Phase phase)
    {
        Snapshot = new(phase, 0, phase == Phase.Prepare ? X1HadoukenData.Prepare[0].Duration : X1HadoukenData.Release[0].Duration);
    }
    private void AdvanceAnimation()
    {
        byte remaining = (byte)(Snapshot.Remaining - 1); int entry = Snapshot.Entry;
        if (remaining == 0)
        {
            entry = (Frame.Flags & 128) == 0 ? entry + 1 : Snapshot.Phase == Phase.Prepare
                ? X1HadoukenData.PrepareLoop : X1HadoukenData.ReleaseLoop;
            remaining = Script[entry].Duration;
        }
        Snapshot = Snapshot with { Entry = entry, Remaining = remaining };
    }
    public void Restore(State state)
    {
        var script = state.Phase == Phase.Prepare ? X1HadoukenData.Prepare : X1HadoukenData.Release;
        bool begin = state.Phase == Phase.Begin;
        if (!Enum.IsDefined(state.Phase) || (begin ? state.Entry != 0 || state.Remaining != 0 :
            state.Entry < 0 || state.Entry >= script.Length || state.Remaining < 1 || state.Remaining > script[state.Entry].Duration) ||
            state.Phase == Phase.Complete && state.Entry != X1HadoukenData.ReleaseLoop)
            throw new ArgumentException("Invalid Hadouken cast snapshot.", nameof(state));
        Snapshot = state;
    }
}
