using System;
using XSharp.Engine.Games;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X2 USA29:9300..97E6 ordinary capsule body. The host supplies contacts,
/// terrain material, camera convergence and presentation. Unlike the X3 body,
/// it has a rising Legs program and no overlay-dependent acquisition wait.</summary>
[Serializable]
public sealed class X2ArmorCapsuleWorldControl
{
    public enum Phase { Initialize, Rising, Idle, WaitForCamera, OpeningStart, Opening, Open, Acquiring, WaitForDespawn, Removed }
    [Flags]
    public enum Request { None = 0, InitializeBody = 1, BeginRising = 2, EnterScene = 4,
        StartOpening = 8, CreateHologram = 16, CapturePlayer = 32, CompleteAcquisition = 64 }
    public readonly record struct Input(bool InteractionSuppressed = false, bool OuterContact = false,
        bool InnerContact = false, bool CameraSettled = false, bool Despawn = false, byte MaterialAtRiseProbe = 0x33);
    [Serializable]
    public readonly record struct State(int Stage, bool AlreadyAcquired, Phase Phase, ushort Y,
        bool RisingStarted, int Animation, int Entry, byte AnimationRemaining,
        X2ArmorCapsuleAcquisitionControl.State? Acquisition);
    public readonly record struct Update(bool Draw = false, byte Image = 0, byte AnimationFlags = 0,
        Request Requests = Request.None, int MotionY = 0, byte? SoundCommand = null,
        byte? AudioControlCommand = null, byte? ShakeAmplitude = null,
        X2ArmorCapsuleAcquisitionControl.Update? Acquisition = null, bool Remove = false);
    private State state;
    private X2ArmorCapsuleAcquisitionControl acquisition;
    private X2CapsuleWorldData.Stage Binding => X2CapsuleWorldData.Get(state.Stage);
    private X2CapsuleWorldData.Entry Frame => X2CapsuleWorldData.Animations[state.Animation][state.Entry];
    public State Snapshot => state with { Acquisition = acquisition?.Snapshot };
    public ArmorParts Part => Binding.Part;
    public int OriginX => Binding.X;
    public int OriginY => state.Y;
    public int CameraTargetX => Binding.CameraX;
    public int CameraTargetY => Binding.CameraY;
    public int? InitialCameraMinimumX => Binding.InitialCameraMinimumX;
    public bool ChangesCameraBounds => Binding.CameraX != 0;
    public bool Active => state.Phase != Phase.Removed;
    public X2ArmorCapsuleWorldControl(int stage, bool alreadyAcquired = false)
    {
        var binding = X2CapsuleWorldData.Get(stage);
        state = new(stage, alreadyAcquired, Phase.Initialize, (ushort)binding.Y, false, -1, -1, 0, null);
    }
    public Update Advance(Input input = default, Func<bool> tryAllocateParticle = null, Func<ushort> randomWord = null)
    {
        if (state.Phase == Phase.Removed) return default;
        if (state.Phase != Phase.Initialize && input.Despawn)
        { state = state with { Phase = Phase.Removed }; return new(Remove: true); }
        Update step = default;
        switch (state.Phase)
        {
            case Phase.Initialize:
                if (state.AlreadyAcquired)
                { state = state with { Phase = Phase.Removed }; return new(Remove: true); }
                state = state with { Phase = Binding.Rises ? Phase.Rising : Phase.Idle };
                return new(Requests: Request.InitializeBody);
            case Phase.Rising:
                if (!state.RisingStarted)
                {
                    state = state with { RisingStarted = true }; SetAnimation(0);
                    step = new(Requests: Request.BeginRising, ShakeAmplitude: 0x40);
                }
                //29:9402 compares before00:DA02 subtracts0200 from 24-bit Y.
                //The material threshold is33, not X1's34; the final update
                //still moves two pixels even when it selects the idle phase.
                state = state with { Y = unchecked((ushort)(state.Y - 2)),
                    Phase = input.MaterialAtRiseProbe < 0x33 ? Phase.Idle : Phase.Rising };
                step = step with { MotionY = -2 }; AdvanceAnimation();
                break;
            case Phase.Idle:
                if (state.Animation == -1 || state.RisingStarted)
                { SetAnimation(0); state = state with { RisingStarted = false }; }
                if (!input.InteractionSuppressed && input.OuterContact)
                { state = state with { Phase = Phase.WaitForCamera }; step = new(Requests: Request.EnterScene, AudioControlCommand: 0xF1); }
                AdvanceAnimation(); break;
            case Phase.WaitForCamera:
                if (!ChangesCameraBounds || input.CameraSettled) state = state with { Phase = Phase.OpeningStart };
                break;
            case Phase.OpeningStart:
                SetAnimation(1); state = state with { Phase = Phase.Opening };
                step = new(Requests: Request.StartOpening, SoundCommand: 0x5C); AdvanceAnimation(); break;
            case Phase.Opening:
                if ((Frame.Flags & 0x80) != 0)
                { state = state with { Phase = Phase.Open }; step = new(Requests: Request.CreateHologram); }
                else AdvanceAnimation();
                break;
            case Phase.Open:
                if (state.Animation != 2) SetAnimation(2);
                if (!input.InteractionSuppressed && input.InnerContact)
                {
                    // $29:94F9 selects $08/00 and still calls $08:C673. X gets
                    // one more ordinary player pass before $29:9522 takes control.
                    state = state with { Phase = Phase.Acquiring };
                    acquisition = new(state.Stage);
                }
                AdvanceAnimation(); break;
            case Phase.Acquiring:
                var update = acquisition.Advance(tryAllocateParticle, randomWord);
                step = new(Acquisition: update);
                if (update.Boundary == X2ArmorCapsuleAcquisitionControl.Boundary.BeginAcquisition)
                    step = step with { Requests = Request.CapturePlayer };
                if (update.Boundary == X2ArmorCapsuleAcquisitionControl.Boundary.Complete)
                { state = state with { Phase = Phase.WaitForDespawn }; step = step with { Requests = Request.CompleteAcquisition }; }
                break;
            case Phase.WaitForDespawn:
                AdvanceAnimation(); break;
            default: throw new InvalidOperationException("Invalid X2 capsule body phase.");
        }
        return step with { Draw = true, Image = Frame.Image, AnimationFlags = Frame.Flags };
    }
    private void SetAnimation(int animation) => state = state with { Animation = animation, Entry = 0,
        AnimationRemaining = X2CapsuleWorldData.Animations[animation][0].Duration };
    private void AdvanceAnimation()
    {
        int entry = state.Entry; byte remaining = (byte)(state.AnimationRemaining - 1);
        if (remaining == 0)
        {
            entry = (Frame.Flags & 0x80) != 0 ? X2CapsuleWorldData.Loops[state.Animation] : entry + 1;
            remaining = X2CapsuleWorldData.Animations[state.Animation][entry].Duration;
        }
        state = state with { Entry = entry, AnimationRemaining = remaining };
    }
    public void Restore(State value)
    {
        var binding = X2CapsuleWorldData.Get(value.Stage);
        bool unselected = value.Animation == -1 && value.Entry == -1 && value.AnimationRemaining == 0;
        bool selected = value.Animation is >= 0 and < 3 && value.Entry >= 0 &&
            value.Entry < X2CapsuleWorldData.Animations[value.Animation].Length && value.AnimationRemaining >= 1 &&
            value.AnimationRemaining <= X2CapsuleWorldData.Animations[value.Animation][value.Entry].Duration;
        bool matches = value.Phase switch
        {
            Phase.Initialize => unselected && value.Acquisition == null && !value.RisingStarted && value.Y == binding.Y,
            Phase.Rising => binding.Rises && value.Acquisition == null && (value.RisingStarted ? value.Animation == 0 : unselected),
            Phase.Idle => (unselected || value.Animation == 0) && value.Acquisition == null,
            Phase.WaitForCamera or Phase.OpeningStart => value.Animation == 0 && value.Acquisition == null,
            Phase.Opening => value.Animation == 1 && value.Acquisition == null,
            Phase.Open => (value.Animation == 1 && value.Entry == 6 || value.Animation == 2) && value.Acquisition == null,
            Phase.Acquiring => value.Animation == 2 && value.Acquisition is { Phase: not X2ArmorCapsuleAcquisitionControl.Phase.Complete },
            Phase.WaitForDespawn => value.Animation == 2 && value.Acquisition is { Phase: X2ArmorCapsuleAcquisitionControl.Phase.Complete },
            Phase.Removed => true,
            _ => false
        };
        X2ArmorCapsuleAcquisitionControl nested = null;
        if (value.Acquisition is { } saved)
        {
            if (saved.Stage != value.Stage) throw new ArgumentException("X2 capsule reward changed in saved state.", nameof(value));
            nested = new(value.Stage); nested.Restore(saved);
        }
        if (!(unselected || selected) || !matches ||
            value.AlreadyAcquired && value.Phase is not (Phase.Initialize or Phase.Removed) ||
            !binding.Rises && (value.Y != binding.Y || value.RisingStarted) ||
            ((value.Y - binding.Y) & 1) != 0 ||
            value.RisingStarted && value.Phase is not (Phase.Rising or Phase.Idle or Phase.Removed))
            throw new ArgumentException("Invalid X2 capsule world snapshot.", nameof(value));
        state = value with { Acquisition = null }; acquisition = nested;
    }
}
