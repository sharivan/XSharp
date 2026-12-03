using System;
using XSharp.Engine.Games;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

public enum X1CapsuleReward { Helmet, Arms, Body, Legs, Hadouken }

/// <summary>X1 USA actor4E,87:D012..D117. A source marker commits the
/// reward; the enclosing capsule scene owns admission and player control.</summary>
[Serializable]
public sealed class X1ArmorCapsuleOverlayControl
{
    public enum Phase { Initialize, StartAnimation, Animate, Retire, Removed }
    [Serializable]
    public readonly record struct State(X1CapsuleReward Reward, bool Outbound, Phase Phase, int Entry, byte Remaining);
    public readonly record struct Update(bool InitializePresentation = false, bool Draw = false, byte Image = 0,
        byte AnimationFlags = 0, bool RequestReward = false, byte? SoundCommand = null, bool Remove = false);
    public State Snapshot { get; private set; }
    public bool Active => Snapshot.Phase != Phase.Removed;
    public bool GrantsHadouken => Snapshot.Reward == X1CapsuleReward.Hadouken;
    public ArmorParts Part => Snapshot.Reward switch
    {
        X1CapsuleReward.Helmet => ArmorParts.Helmet,
        X1CapsuleReward.Arms or X1CapsuleReward.Hadouken => ArmorParts.Arms,
        X1CapsuleReward.Body => ArmorParts.Body,
        _ => ArmorParts.Legs
    };
    private X1CapsuleOverlayData.Entry[] Entries => Snapshot.Outbound ? X1CapsuleOverlayData.Animation1 : X1CapsuleOverlayData.Animation0;

    public X1ArmorCapsuleOverlayControl(X1CapsuleReward reward, bool outbound = false)
    {
        if (!Enum.IsDefined(reward)) throw new ArgumentOutOfRangeException(nameof(reward));
        Snapshot = new(reward, outbound, Phase.Initialize, -1, 0);
    }

    public Update Advance()
    {
        switch (Snapshot.Phase)
        {
            case Phase.Initialize:
                Snapshot = Snapshot with { Phase = Phase.StartAnimation };
                return new(InitializePresentation: true);
            case Phase.StartAnimation:
                Snapshot = Snapshot with { Phase = Phase.Animate, Entry = 0, Remaining = Entries[0].Duration };
                return new(Draw: true, Image: Entries[0].Image, AnimationFlags: Entries[0].Flags,
                    SoundCommand: Snapshot.Outbound ? null : (byte)0x44);
            case Phase.Animate:
                int entry = Snapshot.Entry;
                byte remaining = (byte)(Snapshot.Remaining - 1);
                if (remaining == 0)
                {
                    entry = (Entries[entry].Flags & 128) != 0
                        ? Snapshot.Outbound ? X1CapsuleOverlayData.Loop1 : X1CapsuleOverlayData.Loop0 : entry + 1;
                    remaining = Entries[entry].Duration;
                }
                var frame = Entries[entry];
                Snapshot = Snapshot with { Phase = (frame.Flags & 128) != 0 ? Phase.Retire : Phase.Animate,
                    Entry = entry, Remaining = remaining };
                return new(Draw: true, Image: frame.Image, AnimationFlags: frame.Flags, RequestReward: (frame.Flags & 64) != 0);
            case Phase.Retire:
                Snapshot = Snapshot with { Phase = Phase.Removed };
                return new(Remove: true);
            case Phase.Removed:
                return default;
            default:
                throw new InvalidOperationException("Invalid X1 capsule overlay phase.");
        }
    }

    public void Restore(State state)
    {
        if (!Enum.IsDefined(state.Reward) || !Enum.IsDefined(state.Phase))
            throw new ArgumentException("Invalid X1 capsule overlay identity.", nameof(state));
        var entries = state.Outbound ? X1CapsuleOverlayData.Animation1 : X1CapsuleOverlayData.Animation0;
        bool unselected = state.Entry == -1 && state.Remaining == 0;
        bool selected = state.Entry >= 0 && state.Entry < entries.Length && state.Remaining >= 1 && state.Remaining <= entries[state.Entry].Duration;
        bool valid = state.Phase switch
        {
            Phase.Initialize or Phase.StartAnimation => unselected,
            Phase.Animate => selected && (entries[state.Entry].Flags & 128) == 0,
            Phase.Retire or Phase.Removed => selected && (entries[state.Entry].Flags & 128) != 0,
            _ => false
        };
        if (!valid) throw new ArgumentException("Invalid X1 capsule overlay clock.", nameof(state));
        Snapshot = state;
    }
}
