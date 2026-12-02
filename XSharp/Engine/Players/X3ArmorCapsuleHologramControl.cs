using System;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X3 USA actor5C,05:C837..CA26. The world adapter supplies native
/// dialogue status and handles requests for text, music, player/camera restoration.
/// This actor presents the hologram; it never grants an armor reward.</summary>
[Serializable]
public sealed class X3ArmorCapsuleHologramControl
{
    public enum Phase
    {
        Initialize, MaterializeStart, Materialize, WaitForDialogue, SpeakingFirst,
        ExtensionDecision, SpeakingExtension, RefusalDecision, SpeakingRefusal,
        EndDialogue, DematerializeStart, Dematerialize, Retire, Removed
    }

    /// <param name="Visible">Native1F50: the dialogue window has opened.</param>
    /// <param name="Printing">Native1F3F bit7: text is still being processed.</param>
    /// <param name="Mouth">Native1F51, retained even when speech animation is held.</param>
    /// <param name="AdvanceSpeech">Native0060 allows speech animation this update.</param>
    /// <param name="ContinuationPending">Native1F5F bit2, owned by the dialogue host.</param>
    /// <param name="SuppressVoiceCue">Native1FB2 bits0..1 suppress command5B.</param>
    [Serializable]
    public readonly record struct Dialogue(bool Visible = false, bool Printing = false, byte Mouth = 0,
        bool AdvanceSpeech = false, bool ContinuationPending = false, bool SuppressVoiceCue = false);

    [Serializable]
    public readonly record struct State(int Stage, ArmorCapsuleAdmission Admission, Phase Phase,
        int Animation, int Entry, byte AnimationRemaining, byte BlinkRemaining, bool BlinkHidden, byte PreviousMouth);

    public readonly record struct Update(bool Initialize = false, bool Draw = false, byte Image = 0,
        byte AnimationFlags = 0, byte? DialogueMessage = null, bool? SetContinuation = null,
        byte? SoundCommand = null, byte? AudioControlCommand = null, byte? AudioControlParameter = null,
        ushort? PaletteResource = null, bool RestorePlayerAndCamera = false,
        bool ReleaseSceneLock = false, bool Remove = false);

    public State Snapshot { get; private set; }
    public bool Active => Snapshot.Phase != Phase.Removed;
    public bool MirrorSourceFacing => Message(Snapshot.Stage).MirrorSourceFacing;
    private X3CapsuleHologramData.Entry Frame => X3CapsuleHologramData.Animations[Snapshot.Animation][Snapshot.Entry];

    public X3ArmorCapsuleHologramControl(int stage, ArmorCapsuleAdmission admission = ArmorCapsuleAdmission.Available)
    {
        ValidateAdmission(stage, admission);
        Snapshot = new(stage, admission, Phase.Initialize, -1, -1, 0, 3, false, 0);
    }

    public Update Advance(Dialogue dialogue = default)
    {
        Update step = default;
        switch (Snapshot.Phase)
        {
            case Phase.Initialize:
                Snapshot = Snapshot with { Phase = Phase.MaterializeStart };
                // Source resets player actions/palette, inhibits actions via0A54,
                // sets opposite player facing and queues F6 with parameter02.
                return new(Initialize: true, PaletteResource: 0xE4, AudioControlCommand: 0xF6, AudioControlParameter: 2);
            case Phase.MaterializeStart:
                SetAnimation(0);
                Snapshot = Snapshot with { Phase = Phase.Materialize };
                break;
            case Phase.Materialize:
                AdvanceAnimation();
                if ((Frame.Flags & 0x80) != 0)
                {
                    SetAnimation(1);
                    Snapshot = Snapshot with { Phase = Phase.WaitForDialogue };
                    var message = Message(Snapshot.Stage);
                    step = new(DialogueMessage: message.First, SetContinuation: message.Followup == 0 ? null : true);
                }
                break;
            case Phase.WaitForDialogue:
                if (dialogue.Visible)
                {
                    SetAnimation(2);
                    Snapshot = Snapshot with { Phase = Phase.SpeakingFirst, PreviousMouth = dialogue.Mouth };
                    step = new(SoundCommand: dialogue.SuppressVoiceCue ? null : (byte)0x5B);
                }
                break;
            case Phase.SpeakingFirst:
                Speak(dialogue, Phase.ExtensionDecision);
                break;
            case Phase.ExtensionDecision:
                if (!dialogue.ContinuationPending)
                    Snapshot = Snapshot with { Phase = Phase.DematerializeStart };
                else
                {
                    Snapshot = Snapshot with { Phase = Phase.SpeakingExtension };
                    step = new(DialogueMessage: Message(Snapshot.Stage).Followup,
                        SetContinuation: Snapshot.Admission == ArmorCapsuleAdmission.Available ? false : null);
                }
                break;
            case Phase.SpeakingExtension:
                Speak(dialogue, Phase.RefusalDecision);
                break;
            case Phase.RefusalDecision:
                if (!dialogue.ContinuationPending)
                    Snapshot = Snapshot with { Phase = Phase.DematerializeStart };
                else
                {
                    int reason = X3ArmorCapsulePolicy.NativeRefusalReason(Snapshot.Admission);
                    if (reason == 0)
                        throw new InvalidOperationException("An accepted capsule cannot request a refusal message.");
                    Snapshot = Snapshot with { Phase = Phase.SpeakingRefusal };
                    step = new(DialogueMessage: X3CapsuleHologramData.RefusalMessages[reason - 1], SetContinuation: false);
                }
                break;
            case Phase.SpeakingRefusal:
                Speak(dialogue, Phase.EndDialogue);
                break;
            case Phase.EndDialogue:
                Snapshot = Snapshot with { Phase = Phase.DematerializeStart };
                break;
            case Phase.DematerializeStart:
                SetAnimation(5);
                Snapshot = Snapshot with { Phase = Phase.Dematerialize };
                step = new(AudioControlCommand: 0xF5, AudioControlParameter: 0x10);
                break;
            case Phase.Dematerialize:
                AdvanceAnimation();
                if ((Frame.Flags & 0x40) != 0)
                    step = new(AudioControlCommand: 0xF1);
                if ((Frame.Flags & 0x80) != 0)
                {
                    Snapshot = Snapshot with { Phase = Phase.Retire };
                    step = step with { PaletteResource = 0xA0, RestorePlayerAndCamera = true };
                }
                break;
            case Phase.Retire:
                Snapshot = Snapshot with { Phase = Phase.Removed };
                return new(ReleaseSceneLock: true, Remove: true);
            case Phase.Removed:
                return default;
            default:
                throw new InvalidOperationException("Invalid X3 hologram phase.");
        }
        // C89B draws using the OLD visibility phase, then decrements the clock.
        step = step with { Draw = !Snapshot.BlinkHidden, Image = Frame.Image, AnimationFlags = Frame.Flags };
        byte blink = (byte)(Snapshot.BlinkRemaining - 1);
        bool hidden = Snapshot.BlinkHidden;
        if (blink == 0)
        {
            hidden = !hidden;
            blink = X3CapsuleHologramData.BlinkDurations[hidden ? 1 : 0];
        }
        Snapshot = Snapshot with { BlinkRemaining = blink, BlinkHidden = hidden };
        return step;
    }

    private void Speak(Dialogue dialogue, Phase next)
    {
        if (!dialogue.Printing)
        {
            Snapshot = Snapshot with { Phase = next };
            return;
        }
        if (dialogue.AdvanceSpeech)
        {
            if (dialogue.Mouth != Snapshot.PreviousMouth)
                // C943 loads the OLD37 after comparing the new1F51. Zero to
                // nonzero pauses the mouth; nonzero to zero resumes speaking.
                SetAnimation(Snapshot.PreviousMouth == 0 ? 1 : 2);
            // The native routine advances even when it just changed animation.
            AdvanceAnimation();
        }
        Snapshot = Snapshot with { PreviousMouth = dialogue.Mouth };
    }

    private void SetAnimation(int animation) => Snapshot = Snapshot with
    { Animation = animation, Entry = 0, AnimationRemaining = X3CapsuleHologramData.Animations[animation][0].Duration };

    private void AdvanceAnimation()
    {
        byte remaining = (byte)(Snapshot.AnimationRemaining - 1);
        int entry = Snapshot.Entry;
        if (remaining == 0)
        {
            entry = (Frame.Flags & 0x80) != 0 ? X3CapsuleHologramData.Loops[Snapshot.Animation] : entry + 1;
            remaining = X3CapsuleHologramData.Animations[Snapshot.Animation][entry].Duration;
        }
        Snapshot = Snapshot with { Entry = entry, AnimationRemaining = remaining };
    }

    public void Restore(State state)
    {
        ValidateAdmission(state.Stage, state.Admission);
        bool beforeAnimation = state.Phase is Phase.Initialize or Phase.MaterializeStart;
        bool validAnimation = beforeAnimation ? state.Animation == -1 && state.Entry == -1 && state.AnimationRemaining == 0
            : state.Animation >= 0 && state.Animation < X3CapsuleHologramData.Animations.Length &&
              state.Entry >= 0 && state.Entry < X3CapsuleHologramData.Animations[state.Animation].Length &&
              state.AnimationRemaining >= 1 && state.AnimationRemaining <= X3CapsuleHologramData.Animations[state.Animation][state.Entry].Duration;
        bool validPhaseAnimation = state.Phase switch
        {
            Phase.Initialize or Phase.MaterializeStart => state.Animation == -1,
            Phase.Materialize => state.Animation == 0,
            Phase.WaitForDialogue => state.Animation == 1,
            Phase.Dematerialize or Phase.Retire or Phase.Removed => state.Animation == 5,
            _ => state.Animation is 1 or 2
        };
        bool terminal = validAnimation && !beforeAnimation &&
            (X3CapsuleHologramData.Animations[state.Animation][state.Entry].Flags & 0x80) != 0;
        if (!Enum.IsDefined(state.Phase) || !validAnimation || state.BlinkRemaining < 1 ||
            state.BlinkRemaining > X3CapsuleHologramData.BlinkDurations[state.BlinkHidden ? 1 : 0] || !validPhaseAnimation ||
            state.Phase is Phase.Materialize or Phase.Dematerialize && terminal ||
            state.Phase is Phase.Retire or Phase.Removed && !terminal)
            throw new ArgumentException("Invalid native X3 hologram snapshot.", nameof(state));
        Snapshot = state;
    }

    private static X3CapsuleHologramData.Message Message(int stage) => stage switch
    {
        >= 1 and <= 8 => X3CapsuleHologramData.Messages[stage - 1],
        10 => X3CapsuleHologramData.Messages[8],
        _ => throw new ArgumentOutOfRangeException(nameof(stage))
    };

    private static void ValidateAdmission(int stage, ArmorCapsuleAdmission admission)
    {
        var message = Message(stage);
        if (admission is not (ArmorCapsuleAdmission.Available or ArmorCapsuleAdmission.RequiresBasePart or ArmorCapsuleAdmission.AnotherChipInstalled) ||
            admission != ArmorCapsuleAdmission.Available && message.Followup == 0)
            throw new ArgumentException("Only a present native capsule can create its stage hologram.", nameof(admission));
    }
}
