using System;
using XSharp.Engine.Content;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Players;

public enum ArmorAirDashPhase { Inactive, Dash, Recovery }

/// <summary>X2 $08:9D04/9DD2 airborne dash. Stored velocity and displacement are
/// separate: the horizontal dispatcher does not integrate its retained Y speed.</summary>
public sealed class ArmorAirDashControl
{
    public static FixedSingle Speed => FixedSingle.FromSubpixels(0x375);
    public readonly record struct State(ArmorAirDashPhase Phase, bool Right, bool Initialized,
        byte Timer, byte RecoveryRemaining, Vector Velocity, Vector Motion);
    private State state;
    public State Snapshot => state;
    public ArmorAirDashPhase Phase => state.Phase;
    public bool Active => state.Phase != ArmorAirDashPhase.Inactive;
    public bool UsesDashPose => Phase == ArmorAirDashPhase.Dash || Phase == ArmorAirDashPhase.Recovery && !state.Initialized;
    public Vector Velocity => state.Velocity;
    public Vector Motion => state.Motion;
    public byte NativeState => Phase switch { ArmorAirDashPhase.Dash => 0x54, ArmorAirDashPhase.Recovery => 0x56, _ => 8 };
    public byte NativeSubstate => state.Initialized ? (byte)1 : (byte)0;

    /// <summary>The X2 gate compares +5C to 0375, so a dash jump already consumes
    /// this opportunity. X3's chip/upward variants require their own controller review.</summary>
    public bool TryBegin(ArmorPartEquipment boots, FixedSingle airSpeed, bool facingRight, Vector velocity)
    {
        if (Active || boots?.Game != OriginalGame.X2 || airSpeed == Speed) return false;
        boots.Validate();
        state = new(ArmorAirDashPhase.Dash, facingRight, false, 0x10, 0, velocity, Vector.NULL_VECTOR);
        return true;
    }

    /// <summary>One accepted simulation update; inputs and contacts belong to the
    /// preceding sweep, as in the native state dispatcher. Engine Y grows downward.</summary>
    public void Advance(bool dashHeld, bool oppositeHeld, bool horizontalHeld, bool sideBlocked,
        FixedSingle gravity, FixedSingle terminalSpeed)
    {
        if (!Active) { state = state with { Motion = Vector.NULL_VECTOR }; return; }
        if (Phase == ArmorAirDashPhase.Dash)
        {
            if (!state.Initialized)
            {
                // Entry writes FF to +1D without clearing +1C. Retain the native
                // low byte, even though this velocity is ignored by horizontal motion.
                int nativeY = -(state.Velocity.Y.RawValue >> 8);
                short retained = unchecked((short)(0xFF00 | (nativeY & 255)));
                state = state with { Initialized = true, Velocity =
                    new(state.Right ? Speed : -Speed, FixedSingle.FromSubpixels(-retained)) };
            }
            if (!dashHeld || oppositeHeld || sideBlocked)
            {
                state = state with { Phase = ArmorAirDashPhase.Recovery, Initialized = false, Motion = Vector.NULL_VECTOR };
                return;
            }
            byte remaining = unchecked((byte)(state.Timer - 1));
            state = state with { Timer = remaining, Motion = state.Velocity.XVector };
            if ((remaining & 0x80) != 0)
                state = state with { Phase = ArmorAirDashPhase.Recovery, Initialized = false };
            return;
        }
        if (!state.Initialized)
            state = state with { Initialized = true, RecoveryRemaining = 8, Velocity = Vector.NULL_VECTOR };
        byte recovery = (byte)(state.RecoveryRemaining - 1);
        state = state with { RecoveryRemaining = recovery };
        if (recovery == 0 || horizontalHeld)
        {
            state = state with { Phase = ArmorAirDashPhase.Inactive, Initialized = false, Motion = Vector.NULL_VECTOR };
            return;
        }
        var vertical = XSharp.Physics.VerticalPhysics.Step(state.Velocity.Y, gravity, terminalSpeed, false, false);
        state = state with { Velocity = new(0, vertical.Velocity), Motion = new(0, vertical.Velocity) };
    }

    public void Cancel() => state = default;
    public void Restore(State snapshot)
    {
        if (!Enum.IsDefined(snapshot.Phase) || snapshot.RecoveryRemaining > 8 ||
            snapshot.Phase == ArmorAirDashPhase.Dash && snapshot.Timer > 16 ||
            snapshot.Phase == ArmorAirDashPhase.Recovery && snapshot.Initialized && snapshot.RecoveryRemaining == 0)
            throw new ArgumentException("Invalid airborne armor dash state.");
        state = snapshot;
    }
}
