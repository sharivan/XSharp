using System;
using System.Collections.Generic;
using XSharp.Engine.Games;
using SerializableAttribute = XSharp.Serialization.SerializableAttribute;

namespace XSharp.Engine.Players;

/// <summary>X2 USA29:9522..96BD. Ordinary acquisition uses a fixed 128-update
/// recede, palette base162 and 16-bit walkout inputs. The reward belongs to the
/// separately allocated overlay's animation marker, not this body's contact.</summary>
[Serializable]
public sealed class X2ArmorCapsuleAcquisitionControl
{
    public enum Phase { Begin, Warmup, Charge, Recede, WaitBeforeExitOverlay, WaitAfterExitOverlay, ReleaseDelay, Walkout, Complete }
    public enum Boundary { None, BeginAcquisition, BeginCharge, CreateIncomingOverlay, EndBeam, CreateOutgoingOverlay, RequestExitPose, BeginWalkout, Complete }
    [Serializable]
    public readonly record struct State(int Stage, Phase Phase, byte Remaining, int WalkoutEntry,
        byte WalkoutRemaining, Keys Held, X3ArmorCapsulePulseControl.State Pulse);
    public readonly record struct Update(Boundary Boundary, IReadOnlyList<X3ArmorCapsulePulseControl.Particle> Particles,
        ushort? PaletteResource = null, Keys? ForcedHeld = null, Keys Pressed = Keys.NONE, byte? SoundCommand = null);
    private State state;
    //29:96D1..97B5 and13:C46F..C587 have the same counter order, allocation/RNG
    //contract and normal palette base. Reuse that pure implementation only;
    //X3's overlay-dependent recede and chip admission are deliberately separate.
    private readonly X3ArmorCapsulePulseControl pulse = new();
    private X2CapsuleWorldData.WalkoutEntry[] Script => X2CapsuleWorldData.Walkout(state.Stage);
    public State Snapshot => state with { Pulse = pulse.Snapshot };
    public bool Active => state.Phase != Phase.Complete;
    public ArmorParts Part => X2CapsuleWorldData.Get(state.Stage).Part;
    public X2ArmorCapsuleAcquisitionControl(int stage)
    {
        X2CapsuleWorldData.Get(stage);
        state = new(stage, Phase.Begin, 0, 0, 0, Keys.NONE, pulse.Snapshot);
    }
    public Update Advance(Func<bool> tryAllocateParticle, Func<ushort> randomWord)
    {
        ArgumentNullException.ThrowIfNull(tryAllocateParticle); ArgumentNullException.ThrowIfNull(randomWord);
        IReadOnlyList<X3ArmorCapsulePulseControl.Particle> particles = Array.Empty<X3ArmorCapsulePulseControl.Particle>();
        switch (state.Phase)
        {
            case Phase.Begin:
                state = state with { Phase = Phase.Warmup, Remaining = 20 };
                return new(Boundary.BeginAcquisition, particles, 0x100, Keys.NONE, SoundCommand: 0x1B);
            case Phase.Warmup:
                if (Countdown(Phase.Charge, 255)) { pulse.Reset(); return new(Boundary.BeginCharge, particles); }
                break;
            case Phase.Charge:
                particles = pulse.AdvanceParticles(false, tryAllocateParticle, randomWord);
                if (Countdown(Phase.Recede, 128)) return new(Boundary.None, particles);
                return new(state.Remaining == 20 ? Boundary.CreateIncomingOverlay : Boundary.None,
                    particles, pulse.AdvancePalette(false, false));
            case Phase.Recede:
                particles = pulse.AdvanceParticles(true, tryAllocateParticle, randomWord);
                if (Countdown(Phase.WaitBeforeExitOverlay, 30)) return new(Boundary.EndBeam, particles, 0x162);
                return new(Boundary.None, particles, pulse.AdvancePalette(true, false));
            case Phase.WaitBeforeExitOverlay:
                if (Countdown(Phase.WaitAfterExitOverlay, 30)) return new(Boundary.CreateOutgoingOverlay, particles);
                break;
            case Phase.WaitAfterExitOverlay:
                if (Countdown(Phase.ReleaseDelay, 60)) return new(Boundary.RequestExitPose, particles);
                break;
            case Phase.ReleaseDelay:
                if (Countdown(Phase.Walkout, 0))
                {
                    state = state with { WalkoutEntry = 0, WalkoutRemaining = 1 };
                    return new(Boundary.BeginWalkout, particles);
                }
                break;
            case Phase.Walkout:
                byte remaining = (byte)(state.WalkoutRemaining - 1); int entry = state.WalkoutEntry; Keys held = state.Held;
                if (remaining == 0)
                {
                    if (entry == Script.Length)
                    {
                        state = state with { Phase = Phase.Complete, WalkoutRemaining = 0 };
                        return new(Boundary.Complete, particles);
                    }
                    remaining = Script[entry].Duration; held = Script[entry++].Held;
                }
                Keys pressed = held & ~state.Held;
                state = state with { WalkoutEntry = entry, WalkoutRemaining = remaining, Held = held };
                return new(Boundary.None, particles, ForcedHeld: held, Pressed: pressed);
            case Phase.Complete: break;
            default: throw new InvalidOperationException("Invalid X2 capsule acquisition phase.");
        }
        return new(Boundary.None, particles);
    }
    private bool Countdown(Phase next, byte reload)
    {
        byte remaining = (byte)(state.Remaining - 1);
        state = state with { Remaining = remaining, Phase = remaining == 0 ? next : state.Phase };
        if (remaining != 0) return false;
        state = state with { Remaining = reload }; return true;
    }
    public void Restore(State value)
    {
        var script = X2CapsuleWorldData.Walkout(value.Stage);
        int max = value.Phase switch { Phase.Warmup => 20, Phase.Charge => 255, Phase.Recede => 128,
            Phase.WaitBeforeExitOverlay or Phase.WaitAfterExitOverlay => 30, Phase.ReleaseDelay => 60, _ => 0 };
        bool counter = max == 0 ? value.Remaining == 0 : value.Remaining >= 1 && value.Remaining <= max;
        bool walkout = value.Phase is Phase.Walkout or Phase.Complete
            ? value.WalkoutEntry >= 0 && value.WalkoutEntry <= script.Length &&
              (value.WalkoutEntry == 0 ? value.Held == Keys.NONE &&
                (value.Phase == Phase.Complete ? script.Length == 0 && value.WalkoutRemaining == 0 : value.WalkoutRemaining == 1) :
               value.Held == script[value.WalkoutEntry - 1].Held && (value.Phase == Phase.Complete
                ? value.WalkoutEntry == script.Length && value.WalkoutRemaining == 0 :
                value.WalkoutRemaining >= 1 && value.WalkoutRemaining <= script[value.WalkoutEntry - 1].Duration))
            : value.WalkoutEntry == 0 && value.WalkoutRemaining == 0 && value.Held == Keys.NONE;
        if (!Enum.IsDefined(value.Phase) || !counter || !walkout) throw new ArgumentException("Invalid X2 capsule acquisition state.", nameof(value));
        var checkedPulse = new X3ArmorCapsulePulseControl(); checkedPulse.Restore(value.Pulse);
        pulse.Restore(value.Pulse); state = value;
    }
}
