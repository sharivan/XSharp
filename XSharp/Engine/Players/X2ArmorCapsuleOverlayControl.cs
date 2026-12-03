using System;
using XSharp.Engine.Games;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X2 actor4E,01:CD45..CE55. Graphics98 supplies the shared effect;
/// bit01 selects the part graphics, while bit40 requests its idempotent reward.</summary>
[Serializable]
public sealed class X2ArmorCapsuleOverlayControl
{
    public enum Phase { Initialize, StartAnimation, Animate, Retire, Removed }
    [Serializable]
    public readonly record struct State(ArmorParts Part, bool Outbound, Phase Phase, int Entry, byte Remaining);
    public readonly record struct Update(bool InitializePresentation = false, bool Draw = false, byte Image = 0,
        byte AnimationFlags = 0, bool SwitchPartGraphics = false, bool RequestReward = false,
        bool ClearPaletteBits = false, byte? SoundCommand = null, bool Remove = false);
    public State Snapshot { get; private set; }
    public bool Active => Snapshot.Phase != Phase.Removed;
    private X2CapsuleOverlayData.Entry[] Entries => Snapshot.Outbound
        ? X2CapsuleOverlayData.Animation1 : X2CapsuleOverlayData.Animation0;
    public X2ArmorCapsuleOverlayControl(ArmorParts part, bool outbound = false)
    {
        ValidatePart(part);
        Snapshot = new(part, outbound, Phase.Initialize, -1, 0);
    }
    private static void ValidatePart(ArmorParts part)
    {
        if (part is not (ArmorParts.Helmet or ArmorParts.Arms or ArmorParts.Body or ArmorParts.Legs))
            throw new ArgumentOutOfRangeException(nameof(part), "Select one ordinary X2 armor part.");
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
                    SwitchPartGraphics: (Entries[0].Flags & 1) != 0, SoundCommand: Snapshot.Outbound ? null : (byte)0x2B);
            case Phase.Animate:
                int entry = Snapshot.Entry;
                byte remaining = (byte)(Snapshot.Remaining - 1);
                if (remaining == 0)
                {
                    entry = (Entries[entry].Flags & 128) != 0
                        ? Snapshot.Outbound ? X2CapsuleOverlayData.Loop1 : X2CapsuleOverlayData.Loop0 : entry + 1;
                    remaining = Entries[entry].Duration;
                }
                var frame = Entries[entry];
                Snapshot = Snapshot with { Entry = entry, Remaining = remaining,
                    Phase = (frame.Flags & 128) != 0 ? Phase.Retire : Phase.Animate };
                // CDCC advances before testing terminal/reward flags. CD98
                // restores the saved attributes on every update; the palette
                // clear belongs to these reward updates, not all later frames.
                bool reward = (frame.Flags & 64) != 0;
                return new(Draw: true, Image: frame.Image, AnimationFlags: frame.Flags,
                    SwitchPartGraphics: (frame.Flags & 1) != 0, RequestReward: reward, ClearPaletteBits: reward);
            case Phase.Retire:
                Snapshot = Snapshot with { Phase = Phase.Removed };
                return new(Remove: true);
            case Phase.Removed: return default;
            default: throw new InvalidOperationException("Invalid X2 capsule overlay phase.");
        }
    }
    public void Restore(State state)
    {
        ValidatePart(state.Part);
        var entries = state.Outbound ? X2CapsuleOverlayData.Animation1 : X2CapsuleOverlayData.Animation0;
        bool unselected = state.Entry == -1 && state.Remaining == 0;
        bool selected = state.Entry >= 0 && state.Entry < entries.Length && state.Remaining >= 1 && state.Remaining <= entries[state.Entry].Duration;
        bool valid = state.Phase switch
        {
            Phase.Initialize or Phase.StartAnimation => unselected,
            Phase.Animate => selected && (entries[state.Entry].Flags & 128) == 0,
            Phase.Retire or Phase.Removed => selected && (entries[state.Entry].Flags & 128) != 0,
            _ => false
        };
        if (!valid) throw new ArgumentException("Invalid X2 capsule overlay snapshot.", nameof(state));
        Snapshot = state;
    }
}
