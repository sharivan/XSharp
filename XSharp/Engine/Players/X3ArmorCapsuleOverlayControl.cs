using System;
using XSharp.Engine.Games;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>Device-free X3 USA actor4E,05:C6C7..C836, for an ordinary part or
/// enhancement chip. The host owns graphics allocation, positioning and reward
/// application. Hyper Chip cycles through all four prepared parts at05:C76E.</summary>
[Serializable]
public sealed class X3ArmorCapsuleOverlayControl
{
    public enum Phase
    {
        RequestGraphics, WaitForGraphics, InitializePresentation, StartAnimation, Animate, Finish, Removed
    }
    [Serializable]
    public readonly record struct State(ArmorParts Part, bool Enhanced, bool Outbound,
        Phase Phase, byte WaitRemaining, int Entry, byte AnimationRemaining, bool HyperChip = false, byte Cycle = 0);
    public readonly record struct Update(bool RequestGraphics = false, bool InitializePresentation = false,
        bool Draw = false, byte Image = 0, byte AnimationFlags = 0, byte? SoundCommand = null,
        ushort? PaletteResource = null, bool RequestReward = false, bool Remove = false);

    public State Snapshot
    {
        get; private set;
    }
    public ArmorParts Part => Snapshot.HyperChip ? System.Math.Min(Snapshot.Cycle, (byte)3) switch
    {
        0 => ArmorParts.Helmet, 1 => ArmorParts.Arms, 2 => ArmorParts.Body, _ => ArmorParts.Legs
    } : Snapshot.Part;
    public bool HyperChip => Snapshot.HyperChip;
    public bool Enhanced => Snapshot.Enhanced;
    public bool Outbound => Snapshot.Outbound;
    public bool Active => Snapshot.Phase != Phase.Removed;
    /// <summary>The capsule waits while the child is in native main state02,
    /// including its animation-start update. It stops waiting on the terminal
    /// marker, before the child actually removes itself on its following update.</summary>
    public bool IsAcquisitionAnimation => Snapshot.Phase is Phase.StartAnimation or Phase.Animate;
    public byte AnimationSheet => (byte) (0x8D + PartIndex(Part));
    // $03:8FA5..8FCB selects BOTH frame table and image from16/17. The98
    // written to actor+10 at05:C713 is not a frame-table directory index.
    public byte SpriteAssembly => AnimationSheet;
    public ushort GraphicsRequest => (ushort) ((0x60 + PartIndex(Part)) * 2);
    private X3ArmorCapsuleOverlayData.Entry[] Entries => Snapshot.HyperChip && Snapshot.Cycle != 0
        ? X3ArmorCapsuleOverlayData.Animation2 : Snapshot.Outbound
        ? X3ArmorCapsuleOverlayData.Animation1 : X3ArmorCapsuleOverlayData.Animation0;

    public X3ArmorCapsuleOverlayControl(ArmorParts part, bool enhanced = false, bool outbound = false, bool hyperChip = false)
    {
        PartIndex(part);
        if (hyperChip && part != ArmorParts.Helmet)
            throw new ArgumentException("Hyper Chip starts with the helmet overlay.", nameof(part));
        Snapshot = new(part, enhanced || hyperChip, outbound, outbound ? Phase.InitializePresentation : Phase.RequestGraphics, 0, -1, 0, hyperChip);
    }

    public Update Advance()
    {
        switch (Snapshot.Phase)
        {
            case Phase.RequestGraphics:
                Snapshot = Snapshot with
                {
                    Phase = Phase.WaitForGraphics,
                    WaitRemaining = 4
                };
                return new(RequestGraphics: true);
            case Phase.WaitForGraphics:
                byte wait = (byte) (Snapshot.WaitRemaining - 1);
                Snapshot = Snapshot with
                {
                    WaitRemaining = wait,
                    Phase = wait == 0 ? Phase.InitializePresentation : Phase.WaitForGraphics
                };
                return default;
            case Phase.InitializePresentation:
                // C734 samples integer player X/Y once; the host applies (0,-64).
                // Native loading code returns without drawing or advancing animation.
                Snapshot = Snapshot with
                {
                    Phase = Phase.StartAnimation
                };
                return new(InitializePresentation: true, PaletteResource: 0xE4);
            case Phase.StartAnimation:
                Snapshot = Snapshot with
                {
                    Phase = Phase.Animate,
                    Entry = 0,
                    AnimationRemaining = Entries[0].Duration
                };
                // Initial Set does not inspect reward/terminal flags this update.
                return new(Draw: true, Image: Entries[0].Image, AnimationFlags: Entries[0].Flags,
                    SoundCommand: Snapshot.Outbound ? null : (byte) 0x2B);
            case Phase.Animate:
                byte remaining = (byte) (Snapshot.AnimationRemaining - 1);
                int entry = Snapshot.Entry;
                if (remaining == 0)
                {
                    entry = (Entries[entry].Flags & 0x80) != 0
                        ? Snapshot.Outbound ? X3ArmorCapsuleOverlayData.Loop1 : X3ArmorCapsuleOverlayData.Loop0
                        : entry + 1;
                    remaining = Entries[entry].Duration;
                }
                var frame = Entries[entry];
                if (Snapshot.HyperChip && (frame.Flags & 0x80) != 0)
                {
                    byte cycle = (byte)(Snapshot.Cycle + 1);
                    Snapshot = Snapshot with { Cycle = cycle };
                    if (cycle < 4)
                    {
                        //05:C77C selects the next part, queues its graphics and
                        //sets selector02 immediately. No second load wait, sound,
                        //position sample or reward-flag test on this update.
                        frame = X3ArmorCapsuleOverlayData.Animation2[0];
                        Snapshot = Snapshot with { Entry = 0, AnimationRemaining = frame.Duration };
                        return new(RequestGraphics: true, Draw: true, Image: frame.Image, AnimationFlags: frame.Flags);
                    }
                }
                Snapshot = Snapshot with
                {
                    Entry = entry,
                    AnimationRemaining = remaining,
                    Phase = (frame.Flags & 0x80) != 0 ? Phase.Finish : Phase.Animate
                };
                // C794 tests bit40 EVERY update, even while an entry is held.
                // A source reward request is not an unconditional repeat grant:
                // the host must use the acquisition API's ownership admission.
                bool reward = (frame.Flags & 0x40) != 0;
                return new(Draw: true, Image: frame.Image, AnimationFlags: frame.Flags,
                    PaletteResource: reward ? (ushort) 0xA0 : null, RequestReward: reward);
            case Phase.Finish:
                Snapshot = Snapshot with
                {
                    Phase = Phase.Removed
                };
                return new(PaletteResource: 0xA0, Remove: true);
            case Phase.Removed:
                return default;
            default:
                throw new InvalidOperationException("Invalid X3 capsule overlay phase.");
        }
    }

    public void Restore(State value)
    {
        PartIndex(value.Part);
        if (!Enum.IsDefined(value.Phase) || value.Outbound && value.Phase is Phase.RequestGraphics or Phase.WaitForGraphics)
            throw new ArgumentException("Invalid X3 capsule overlay phase.", nameof(value));
        if (!value.HyperChip && value.Cycle != 0 || value.HyperChip &&
            (value.Part != ArmorParts.Helmet || !value.Enhanced || value.Cycle > 4 ||
             value.Cycle > 0 && value.Phase is not (Phase.Animate or Phase.Finish or Phase.Removed) ||
             (value.Cycle == 4) != (value.Phase is Phase.Finish or Phase.Removed)))
            throw new ArgumentException("Invalid Hyper Chip overlay cycle.", nameof(value));
        var entries = value.HyperChip && value.Cycle != 0 ? X3ArmorCapsuleOverlayData.Animation2 :
            value.Outbound ? X3ArmorCapsuleOverlayData.Animation1 : X3ArmorCapsuleOverlayData.Animation0;
        bool hasAnimation = value.Phase is Phase.Animate or Phase.Finish or Phase.Removed;
        bool validAnimation = hasAnimation
            ? value.Entry >= 0 && value.Entry < entries.Length && value.AnimationRemaining >= 1 &&
                value.AnimationRemaining <= entries[value.Entry].Duration &&
                ((entries[value.Entry].Flags & 0x80) != 0) == (value.Phase is Phase.Finish or Phase.Removed)
            : value.Entry == -1 && value.AnimationRemaining == 0;
        bool validWait = value.Phase == Phase.WaitForGraphics
            ? value.WaitRemaining is >= 1 and <= 4 : value.WaitRemaining == 0;
        if (!validAnimation || !validWait)
            throw new ArgumentException("Invalid X3 capsule overlay counters.", nameof(value));
        Snapshot = value;
    }

    private static int PartIndex(ArmorParts part)
    {
        return part switch
        {
            ArmorParts.Helmet => 0,
            ArmorParts.Arms => 1,
            ArmorParts.Body => 2,
            ArmorParts.Legs => 3,
            _ => throw new ArgumentOutOfRangeException(nameof(part), "Select a single armor part.")
        };
    }
}
