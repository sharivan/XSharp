using System;
using XSharp.Engine.Games;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>Ordinary X3 actor4D at13:C000..C5FC. Ports the body's entry,
/// camera wait, opening, inner admission and accepted sequence. The host must
/// supply the native contact results and execute requests; this control does
/// not emulate the text service, collision helpers or camera movement.</summary>
[Serializable]
public sealed class X3ArmorCapsuleWorldControl
{
    public enum Phase { Initialize, Idle, WaitForCamera, OpeningStart, Opening, Open, Acquiring, WaitForDespawn, Removed }
    [Flags]
    public enum Request
    {
        None = 0, InitializeBody = 1, EnterScene = 2, StartOpening = 4,
        CreateHologram = 8, CapturePlayer = 16, CompleteAcquisition = 32
    }

    /// <param name="InteractionSuppressed">Source0A8E !=0. Its broader character
    /// meaning is unconfirmed; it gates both outer and inner contacts.</param>
    /// <param name="OuterContact">Result of04:CB31 using86:CCB6.</param>
    /// <param name="InnerContact">Result of04:CB31 using86:CCBA.</param>
    /// <param name="CameraSettled">Current scroll $1E5D/$1E60 equals previous scroll $1E7A/$1E7C.</param>
    /// <param name="Despawn">The general02:D58A culling result. Not screen visibility.</param>
    /// <param name="OverlayInAcquisition">A live reward child in native main state02.</param>
    public readonly record struct Input(bool InteractionSuppressed = false, bool OuterContact = false,
        bool InnerContact = false, bool CameraSettled = false, bool Despawn = false, bool OverlayInAcquisition = false);

    [Serializable]
    public readonly record struct State(int Stage, ArmorCapsuleAdmission Admission, Phase Phase,
        int Animation, int Entry, byte AnimationRemaining, X3ArmorCapsuleAcquisitionControl.State? Acquisition);

    public readonly record struct Update(bool Draw = false, byte Image = 0, byte AnimationFlags = 0,
        Request Requests = Request.None, byte? SoundCommand = null, byte? AudioControlCommand = null,
        X3ArmorCapsuleAcquisitionControl.Update? Acquisition = null, bool Remove = false);

    private State state;
    private X3ArmorCapsuleAcquisitionControl acquisition;
    public State Snapshot => state with { Acquisition = acquisition?.Snapshot };
    public bool Active => state.Phase != Phase.Removed;
    public ArmorParts Part => Binding.Part;
    public bool Enhanced => Binding.Enhanced;
    public int OriginX => Binding.X;
    public int OriginY => Binding.Y;
    public int CameraTargetX => Binding.CameraX;
    public int CameraTargetY => Binding.CameraY;
    public bool ChangesCameraBounds => Binding.CameraX != 0;
    private X3CapsuleWorldData.Stage Binding => X3CapsuleWorldData.Stages[state.Stage];
    private X3CapsuleWorldData.Entry Frame => X3CapsuleWorldData.Animations[state.Animation][state.Entry];

    public X3ArmorCapsuleWorldControl(int stage, ArmorCapsuleAdmission admission = ArmorCapsuleAdmission.Available)
    {
        ValidateAdmission(stage, admission);
        state = new(stage, admission, Phase.Initialize, -1, -1, 0, null);
    }

    /// <summary>Advance one scheduled actor update. Creation and transition-only
    /// updates remain distinct. Allocation/RNG callbacks are required only while
    /// acquiring; failed child allocations must not consume random numbers.</summary>
    public Update Advance(Input input = default, Func<bool> tryAllocateParticle = null, Func<ushort> randomWord = null)
    {
        Update step = default;
        if (state.Phase == Phase.Removed) return default;
        if (state.Phase != Phase.Initialize && input.Despawn)
        {
            state = state with { Phase = Phase.Removed };
            return new(Remove: true);
        }
        switch (state.Phase)
        {
            case Phase.Initialize:
                if (!X3ArmorCapsulePolicy.IsPresent(state.Admission))
                {
                    state = state with { Phase = Phase.Removed };
                    return new(Remove: true);
                }
                state = state with { Phase = Phase.Idle };
                return new(Requests: Request.InitializeBody);
            case Phase.Idle:
                if (state.Animation == -1) SetAnimation(0);
                if (!input.InteractionSuppressed && input.OuterContact)
                {
                    state = state with { Phase = Phase.WaitForCamera };
                    // Save four bounds even when this stage has no camera override.
                    step = new(Requests: Request.EnterScene, AudioControlCommand: 0xF1);
                }
                AdvanceAnimation();
                break;
            case Phase.WaitForCamera:
                if (!ChangesCameraBounds || input.CameraSettled)
                    state = state with { Phase = Phase.OpeningStart };
                // C1C4 never advances the body animation while waiting.
                break;
            case Phase.OpeningStart:
                SetAnimation(1);
                state = state with { Phase = Phase.Opening };
                step = new(Requests: Request.StartOpening, SoundCommand: 0x5C);
                AdvanceAnimation();
                break;
            case Phase.Opening:
                // C1FE tests the old animation flags before04:B94A. In particular,
                // reaching the terminal entry does not allocate the NPC until next update.
                if ((Frame.Flags & 0x80) != 0)
                {
                    state = state with { Phase = Phase.Open };
                    step = new(Requests: Request.CreateHologram);
                }
                else AdvanceAnimation();
                break;
            case Phase.Open:
                if (state.Animation != 2) SetAnimation(2);
                if (state.Admission != ArmorCapsuleAdmission.Available)
                    state = state with { Phase = Phase.WaitForDespawn };
                else if (!input.InteractionSuppressed && input.InnerContact)
                {
                    state = state with { Phase = Phase.Acquiring };
                    acquisition = new(state.Stage, Enhanced);
                    step = new(Requests: Request.CapturePlayer);
                }
                AdvanceAnimation();
                break;
            case Phase.Acquiring:
                ArgumentNullException.ThrowIfNull(tryAllocateParticle);
                ArgumentNullException.ThrowIfNull(randomWord);
                var result = acquisition.Advance(input.OverlayInAcquisition, tryAllocateParticle, randomWord);
                step = new(Acquisition: result);
                if (result.Boundary == X3ArmorCapsuleAcquisitionControl.Boundary.Complete)
                {
                    state = state with { Phase = Phase.WaitForDespawn };
                    step = step with { Requests = Request.CompleteAcquisition };
                }
                // Acquisition substates do not advance the body animation.
                break;
            case Phase.WaitForDespawn:
                AdvanceAnimation();
                break;
            default:
                throw new InvalidOperationException("Invalid X3 capsule world phase.");
        }
        return step with { Draw = true, Image = Frame.Image, AnimationFlags = Frame.Flags };
    }

    private void SetAnimation(int animation)
    {
        state = state with { Animation = animation, Entry = 0,
            AnimationRemaining = X3CapsuleWorldData.Animations[animation][0].Duration };
    }
    private void AdvanceAnimation()
    {
        int entry = state.Entry;
        byte remaining = (byte)(state.AnimationRemaining - 1);
        if (remaining == 0)
        {
            var entries = X3CapsuleWorldData.Animations[state.Animation];
            entry = (Frame.Flags & 0x80) != 0 ? X3CapsuleWorldData.Loops[state.Animation] : entry + 1;
            remaining = entries[entry].Duration;
        }
        state = state with { Entry = entry, AnimationRemaining = remaining };
    }

    public void Restore(State value)
    {
        ValidateAdmission(value.Stage, value.Admission);
        bool unselected = value.Animation == -1 && value.Entry == -1 && value.AnimationRemaining == 0;
        bool selected = value.Animation is >= 0 and < 3 && value.Entry >= 0 &&
            value.Entry < X3CapsuleWorldData.Animations[value.Animation].Length && value.AnimationRemaining >= 1 &&
            value.AnimationRemaining <= X3CapsuleWorldData.Animations[value.Animation][value.Entry].Duration;
        bool phaseMatches = value.Phase switch
        {
            Phase.Initialize => unselected && value.Acquisition == null,
            Phase.Idle => (unselected || value.Animation == 0) && value.Acquisition == null,
            Phase.WaitForCamera or Phase.OpeningStart => value.Animation == 0 && value.Acquisition == null,
            Phase.Opening => value.Animation == 1 && value.Acquisition == null,
            Phase.Open => (value.Animation == 1 && value.Entry == 6 || value.Animation == 2) && value.Acquisition == null,
            Phase.Acquiring => value.Animation == 2 && value.Admission == ArmorCapsuleAdmission.Available &&
                value.Acquisition is { Phase: not X3ArmorCapsuleAcquisitionControl.Phase.Complete },
            Phase.WaitForDespawn => value.Animation == 2 && (value.Admission != ArmorCapsuleAdmission.Available
                ? value.Acquisition == null : value.Acquisition is { Phase: X3ArmorCapsuleAcquisitionControl.Phase.Complete }),
            Phase.Removed => true,
            _ => false
        };
        X3ArmorCapsuleAcquisitionControl checkedAcquisition = null;
        if (value.Acquisition is { } nested)
        {
            if (nested.Stage != value.Stage || nested.Enhanced != X3CapsuleWorldData.Stages[value.Stage].Enhanced)
                throw new ArgumentException("Capsule reward changed within an acquisition snapshot.", nameof(value));
            checkedAcquisition = new(nested.Stage, nested.Enhanced);
            checkedAcquisition.Restore(nested);
        }
        if (!Enum.IsDefined(value.Phase) || !(unselected || selected) || !phaseMatches ||
            !X3ArmorCapsulePolicy.IsPresent(value.Admission) && value.Phase is not (Phase.Initialize or Phase.Removed))
            throw new ArgumentException("Invalid X3 capsule world state.", nameof(value));
        acquisition = checkedAcquisition;
        state = value with { Acquisition = null };
    }

    private static void ValidateAdmission(int stage, ArmorCapsuleAdmission admission)
    {
        if (stage is not (>= 1 and <= 8 or 10)) throw new ArgumentOutOfRangeException(nameof(stage));
        if (stage == 10)
        {
            if (admission is not (ArmorCapsuleAdmission.Available or ArmorCapsuleAdmission.AlreadyAcquired or ArmorCapsuleAdmission.RequirementsNotMet))
                throw new ArgumentOutOfRangeException(nameof(admission));
            return;
        }
        if (admission == ArmorCapsuleAdmission.RequirementsNotMet) throw new ArgumentOutOfRangeException(nameof(admission));
        if (!Enum.IsDefined(admission) || !X3CapsuleWorldData.Stages[stage].Enhanced &&
            admission is ArmorCapsuleAdmission.RequiresBasePart or ArmorCapsuleAdmission.AnotherChipInstalled)
            throw new ArgumentOutOfRangeException(nameof(admission));
    }
}
