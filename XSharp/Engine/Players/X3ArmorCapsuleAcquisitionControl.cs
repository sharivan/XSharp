using System;
using System.Collections.Generic;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X3 USA13:C278..C45B: accepted acquisition timing and authored
/// walkout input. Admission, dialogue, camera bounds and actor allocation belong
/// to the enclosing world controller. This control does not grant equipment;
/// the separately allocated reward overlay owns that animation callback.</summary>
[Serializable]
public sealed class X3ArmorCapsuleAcquisitionControl
{
    public enum Phase
    {
        Begin, Warmup, Charge, Recede, WaitBeforeExitOverlay, WaitAfterExitOverlay, ReleaseDelay, Walkout, Complete
    }
    public enum Boundary
    {
        None, BeginAcquisition, RestoreObjectLoadSet, CreateIncomingOverlay,
        EndBeam, CreateOutgoingOverlay, RequestExitPose, BeginWalkout, Complete
    }
    [Serializable]
    public readonly record struct State(int Stage, bool Enhanced, Phase Phase, byte Remaining,
        int WalkoutEntry, byte WalkoutRemaining, Keys Held, X3ArmorCapsulePulseControl.State Pulse);
    public readonly record struct Update(Boundary Boundary, IReadOnlyList<X3ArmorCapsulePulseControl.Particle> Particles,
        ushort? PaletteResource = null, Keys? ForcedHeld = null, Keys Pressed = Keys.NONE, byte? SoundCommand = null);
    private State state;
    private readonly X3ArmorCapsulePulseControl pulse = new();
    private X3ArmorCapsuleWalkoutData.Entry[] Script => X3ArmorCapsuleWalkoutData.Get(state.Stage);
    public State Snapshot => state with { Pulse = pulse.Snapshot };
    public bool Active => state.Phase != Phase.Complete;

    public X3ArmorCapsuleAcquisitionControl(int stage, bool enhanced)
    {
        X3ArmorCapsuleWalkoutData.Get(stage); // Validate the stage before constructing state.
        state = new(stage, enhanced, Phase.Begin, 0, 0, 0, Keys.NONE, pulse.Snapshot);
    }

    /// <param name="overlayInAcquisition">True only for a live overlay in native
    /// main state02. Missing/failed allocations and finishing overlays are false.
    /// There is deliberately no fixed timeout on the receding wait.</param>
    public Update Advance(bool overlayInAcquisition, Func<bool> tryAllocateParticle, Func<ushort> randomWord)
    {
        ArgumentNullException.ThrowIfNull(tryAllocateParticle);
        ArgumentNullException.ThrowIfNull(randomWord);
        IReadOnlyList<X3ArmorCapsulePulseControl.Particle> particles = Array.Empty<X3ArmorCapsulePulseControl.Particle>();
        switch (state.Phase)
        {
            case Phase.Begin:
                state = state with
                {
                    Phase = Phase.Warmup,
                    Remaining = 20
                };
                return new(Boundary.BeginAcquisition, particles, 0x100, Keys.NONE, SoundCommand: 0x1B);
            case Phase.Warmup:
                if (Countdown(Phase.Charge, 255))
                {
                    pulse.Reset();
                    return new(Boundary.RestoreObjectLoadSet, particles);
                }
                break;
            case Phase.Charge:
                particles = pulse.AdvanceParticles(false, tryAllocateParticle, randomWord);
                // The expiry update emits particles but DOES NOT advance palette.
                if (Countdown(Phase.Recede, 0))
                    return new(Boundary.None, particles);
                return new(state.Remaining == 20 ? Boundary.CreateIncomingOverlay : Boundary.None,
                    particles, pulse.AdvancePalette(false, state.Enhanced));
            case Phase.Recede:
                particles = pulse.AdvanceParticles(true, tryAllocateParticle, randomWord);
                if (!overlayInAcquisition)
                {
                    state = state with
                    {
                        Phase = Phase.WaitBeforeExitOverlay,
                        Remaining = 30
                    };
                    return new(Boundary.EndBeam, particles, state.Enhanced ? (ushort) 0xD6 : (ushort) 0x162);
                }
                return new(Boundary.None, particles, pulse.AdvancePalette(true, state.Enhanced));
            case Phase.WaitBeforeExitOverlay:
                if (Countdown(Phase.WaitAfterExitOverlay, 30))
                    //13:C3B4 skips the outgoing child for reward08 (Hyper Chip).
                    return new(state.Stage == 10 ? Boundary.None : Boundary.CreateOutgoingOverlay, particles);
                break;
            case Phase.WaitAfterExitOverlay:
                if (Countdown(Phase.ReleaseDelay, 60))
                    return new(Boundary.RequestExitPose, particles);
                break;
            case Phase.ReleaseDelay:
                if (Countdown(Phase.Walkout, 0))
                {
                    state = state with
                    {
                        WalkoutEntry = 0,
                        WalkoutRemaining = 1
                    };
                    return new(Boundary.BeginWalkout, particles);
                }
                break;
            case Phase.Walkout:
                byte remaining = (byte) (state.WalkoutRemaining - 1);
                int entry = state.WalkoutEntry;
                Keys held = state.Held;
                if (remaining == 0)
                {
                    if (entry == Script.Length)
                    {
                        state = state with
                        {
                            Phase = Phase.Complete,
                            WalkoutRemaining = 0
                        };
                        return new(Boundary.Complete, particles);
                    }
                    remaining = Script[entry].Duration;
                    held = Script[entry++].Held;
                }
                Keys pressed = (held ^ state.Held) & held;
                state = state with
                {
                    WalkoutEntry = entry,
                    WalkoutRemaining = remaining,
                    Held = held
                };
                return new(Boundary.None, particles, ForcedHeld: held, Pressed: pressed);
            case Phase.Complete:
                break;
            default:
                throw new InvalidOperationException("Invalid X3 acquisition phase.");
        }
        return new(Boundary.None, particles);
    }

    private bool Countdown(Phase next, byte reload)
    {
        byte remaining = (byte) (state.Remaining - 1);
        state = state with
        {
            Remaining = remaining,
            Phase = remaining == 0 ? next : state.Phase
        };
        if (remaining != 0)
            return false;
        state = state with
        {
            Remaining = reload
        };
        return true;
    }

    public void Restore(State value)
    {
        var entries = X3ArmorCapsuleWalkoutData.Get(value.Stage);
        int max = value.Phase switch
        {
            Phase.Warmup => 20,
            Phase.Charge => 255,
            Phase.WaitBeforeExitOverlay or Phase.WaitAfterExitOverlay => 30,
            Phase.ReleaseDelay => 60,
            _ => 0
        };
        bool validCounter = max == 0 ? value.Remaining == 0 : value.Remaining >= 1 && value.Remaining <= max;
        bool validWalkout = value.Phase is Phase.Walkout or Phase.Complete
            ? value.WalkoutEntry >= 0 && value.WalkoutEntry <= entries.Length &&
                (value.WalkoutEntry == 0 ? value.Phase == Phase.Walkout && value.Held == Keys.NONE && value.WalkoutRemaining == 1 :
                 value.Held == entries[value.WalkoutEntry - 1].Held &&
                    (value.Phase == Phase.Complete ? value.WalkoutEntry == entries.Length && value.WalkoutRemaining == 0 :
                     value.WalkoutRemaining >= 1 && value.WalkoutRemaining <= entries[value.WalkoutEntry - 1].Duration))
            : value.WalkoutEntry == 0 && value.WalkoutRemaining == 0 && value.Held == Keys.NONE;
        if (!Enum.IsDefined(value.Phase) || !validCounter || !validWalkout)
            throw new ArgumentException("Invalid X3 acquisition state.", nameof(value));
        // Validate all nested state before mutating this instance.
        var checkedPulse = new X3ArmorCapsulePulseControl();
        checkedPulse.Restore(value.Pulse);
        pulse.Restore(value.Pulse);
        state = value;
    }
}
