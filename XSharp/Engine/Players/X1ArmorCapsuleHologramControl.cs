using System;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X1 USA actor5C,88:A793..A983. Dialogue status is supplied by the
/// scene host. This actor displays Light and requests a portrait; actor4E,
/// rather than the hologram, is responsible for granting the capsule reward.</summary>
[Serializable]
public sealed class X1ArmorCapsuleHologramControl
{
    public enum Phase
    {
        Initialize, MaterializeStart, Materialize, WaitForDialogue, Speaking,
        DematerializeStart, Dematerialize, PortraitStart, Portrait, Retire, Removed
    }

    /// <param name="Visible">Native1F3C: the text window is open.</param>
    /// <param name="Printing">Native1F2C bit7: text processing remains active.</param>
    /// <param name="Mouth">Native1F3D, sampled even on held world-speech updates.</param>
    /// <param name="AdvanceSpeech">Native0060 permits world-speech animation.</param>
    [Serializable]
    public readonly record struct Dialogue(bool Visible = false, bool Printing = false, byte Mouth = 0, bool AdvanceSpeech = false);
    [Serializable]
    public readonly record struct State(int Stage, bool IsPortrait, Phase Phase, int Animation, int Entry,
        byte AnimationRemaining, byte BlinkRemaining, bool BlinkHidden, byte PreviousMouth);
    public readonly record struct Update(bool Initialize = false, bool Draw = false, byte Image = 0,
        byte AnimationFlags = 0, byte? DialogueMessage = null, bool CreatePortrait = false,
        byte? SoundCommand = null, byte? AudioControlCommand = null, byte? AudioControlParameter = null,
        bool RestorePlayerAndCamera = false, bool Remove = false);

    public State Snapshot { get; private set; }
    public bool Active => Snapshot.Phase != Phase.Removed;
    public bool UseHadoukenGraphics => Snapshot.Stage == 3;
    public bool MirrorSourceFacing => !Snapshot.IsPortrait && Snapshot.Stage == 4;
    private X1CapsuleHologramData.Entry Frame => X1CapsuleHologramData.Animations[Snapshot.Animation][Snapshot.Entry];

    public X1ArmorCapsuleHologramControl(int stage, bool isPortrait = false)
    {
        _ = X1CapsuleHologramData.Message(stage);
        Snapshot = new(stage, isPortrait, Phase.Initialize, -1, -1, 0, 3, false, 0);
    }

    public Update Advance(Dialogue dialogue = default)
    {
        Update step = default;
        switch (Snapshot.Phase)
        {
            case Phase.Initialize:
                Snapshot = Snapshot with { Phase = Snapshot.IsPortrait ? Phase.PortraitStart : Phase.MaterializeStart };
                return Snapshot.IsPortrait ? new(Initialize: true) :
                    new(Initialize: true, AudioControlCommand: 0xF6, AudioControlParameter: 2);
            case Phase.MaterializeStart:
                SetAnimation(0);
                Snapshot = Snapshot with { Phase = Phase.Materialize };
                break;
            case Phase.Materialize:
                AdvanceAnimation();
                if ((Frame.Flags & 128) != 0)
                {
                    SetAnimation(1);
                    Snapshot = Snapshot with { Phase = Phase.WaitForDialogue };
                    step = new(DialogueMessage: X1CapsuleHologramData.Message(Snapshot.Stage));
                }
                break;
            case Phase.WaitForDialogue:
                if (dialogue.Visible)
                {
                    SetAnimation(2);
                    Snapshot = Snapshot with { Phase = Phase.Speaking, PreviousMouth = dialogue.Mouth };
                    // A single allocation attempt atA953; the host must not
                    // retry a failed portrait allocation in following updates.
                    step = new(SoundCommand: 0xAE, CreatePortrait: true);
                }
                break;
            case Phase.Speaking:
                if (!dialogue.Printing)
                    Snapshot = Snapshot with { Phase = Phase.DematerializeStart };
                else
                {
                    if (dialogue.AdvanceSpeech) Speak(dialogue.Mouth, 1, 2);
                    Snapshot = Snapshot with { PreviousMouth = dialogue.Mouth };
                }
                break;
            case Phase.DematerializeStart:
                SetAnimation(5);
                Snapshot = Snapshot with { Phase = Phase.Dematerialize };
                step = new(AudioControlCommand: 0xF5, AudioControlParameter: 0x10);
                break;
            case Phase.Dematerialize:
                AdvanceAnimation();
                if ((Frame.Flags & 64) != 0) step = new(AudioControlCommand: 0xF1);
                if ((Frame.Flags & 128) != 0)
                {
                    Snapshot = Snapshot with { Phase = Phase.Retire };
                    step = step with { RestorePlayerAndCamera = true };
                }
                break;
            case Phase.PortraitStart:
                SetAnimation(4);
                Snapshot = Snapshot with { Phase = Phase.Portrait, PreviousMouth = dialogue.Mouth };
                break;
            case Phase.Portrait:
                if (!dialogue.Visible)
                    Snapshot = Snapshot with { Phase = Phase.Retire };
                else
                {
                    Speak(dialogue.Mouth, 3, 4); // Portrait ignores0060.
                    Snapshot = Snapshot with { PreviousMouth = dialogue.Mouth };
                }
                break;
            case Phase.Retire:
                Snapshot = Snapshot with { Phase = Phase.Removed };
                return new(Remove: true);
            case Phase.Removed:
                return default;
            default:
                throw new InvalidOperationException("Invalid X1 hologram phase.");
        }
        step = step with { Draw = Snapshot.IsPortrait || !Snapshot.BlinkHidden, Image = Frame.Image, AnimationFlags = Frame.Flags };
        if (!Snapshot.IsPortrait)
        {
            // A805 draws using OLD35, thenA809 decrements34. The absolute
            // tableD4E1 is in data bank86, not the actor's code bank88.
            byte remaining = (byte)(Snapshot.BlinkRemaining - 1);
            bool hidden = Snapshot.BlinkHidden;
            if (remaining == 0)
            {
                hidden = !hidden;
                remaining = X1CapsuleHologramData.BlinkDurations[hidden ? 1 : 0];
            }
            Snapshot = Snapshot with { BlinkRemaining = remaining, BlinkHidden = hidden };
        }
        return step;
    }

    private void Speak(byte mouth, int closed, int talking)
    {
        if (mouth != Snapshot.PreviousMouth)
            SetAnimation(Snapshot.PreviousMouth == 0 ? closed : talking);
        AdvanceAnimation(); // Native advances even after selecting a script.
    }
    private void SetAnimation(int animation) => Snapshot = Snapshot with
    { Animation = animation, Entry = 0, AnimationRemaining = X1CapsuleHologramData.Animations[animation][0].Duration };
    private void AdvanceAnimation()
    {
        byte remaining = (byte)(Snapshot.AnimationRemaining - 1);
        int entry = Snapshot.Entry;
        if (remaining == 0)
        {
            entry = (Frame.Flags & 128) != 0 ? X1CapsuleHologramData.Loops[Snapshot.Animation] : entry + 1;
            remaining = X1CapsuleHologramData.Animations[Snapshot.Animation][entry].Duration;
        }
        Snapshot = Snapshot with { Entry = entry, AnimationRemaining = remaining };
    }

    public void Restore(State state)
    {
        _ = X1CapsuleHologramData.Message(state.Stage);
        bool before = state.Phase is Phase.Initialize or Phase.MaterializeStart or Phase.PortraitStart;
        bool clock = before ? state.Animation == -1 && state.Entry == -1 && state.AnimationRemaining == 0 :
            state.Animation >= 0 && state.Animation < X1CapsuleHologramData.Animations.Length && state.Entry >= 0 &&
            state.Entry < X1CapsuleHologramData.Animations[state.Animation].Length && state.AnimationRemaining >= 1 &&
            state.AnimationRemaining <= X1CapsuleHologramData.Animations[state.Animation][state.Entry].Duration;
        bool phase = state.Phase switch
        {
            Phase.Initialize => true,
            Phase.PortraitStart => state.IsPortrait,
            Phase.MaterializeStart => !state.IsPortrait,
            Phase.Portrait => state.IsPortrait && state.Animation is 3 or 4,
            Phase.Materialize => !state.IsPortrait && state.Animation == 0,
            Phase.WaitForDialogue => !state.IsPortrait && state.Animation == 1,
            Phase.Speaking or Phase.DematerializeStart => !state.IsPortrait && state.Animation is 1 or 2,
            Phase.Dematerialize => !state.IsPortrait && state.Animation == 5,
            Phase.Retire or Phase.Removed => state.IsPortrait ? state.Animation is 3 or 4 : state.Animation == 5,
            _ => false
        };
        bool terminal = clock && !before && (X1CapsuleHologramData.Animations[state.Animation][state.Entry].Flags & 128) != 0;
        if (!clock || !phase || state.BlinkRemaining < 1 ||
            state.BlinkRemaining > X1CapsuleHologramData.BlinkDurations[state.BlinkHidden ? 1 : 0] ||
            state.IsPortrait && (state.BlinkHidden || state.BlinkRemaining != 3) ||
            state.Phase is Phase.Materialize or Phase.Dematerialize && terminal ||
            !state.IsPortrait && state.Phase is Phase.Retire or Phase.Removed && !terminal)
            throw new ArgumentException("Invalid native X1 hologram snapshot.", nameof(state));
        Snapshot = state;
    }
}
