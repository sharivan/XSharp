using System;
using XSharp.Engine.Content;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Players;

public enum ArmorAirDashPhase { Inactive, Dash, Recovery }

/// <summary>X2 $08:9D04/9DD2 and X3 $04:8AB6/8C05 airborne dash. Stored velocity and displacement are
/// separate: the horizontal dispatcher does not integrate its retained Y speed.</summary>
public sealed class ArmorAirDashControl
{
    public static FixedSingle Speed => FixedSingle.FromSubpixels(0x375);
    public readonly record struct State(ArmorAirDashPhase Phase, bool Right, bool Initialized,
        byte Timer, byte RecoveryRemaining, Vector Velocity, Vector Motion,
        OriginalGame Game = OriginalGame.X2, bool Upward = false, byte AnimationEntry = 0,
        byte AnimationRemaining = 0, bool BudgetInitialized = false, bool ExtraReady = false, bool SoundRequested = false);
    private State state;
    public State Snapshot => state;
    public ArmorAirDashPhase Phase => state.Phase;
    public bool Active => state.Phase != ArmorAirDashPhase.Inactive;
    public bool UsesDashPose => !state.Upward && (Phase == ArmorAirDashPhase.Dash || Phase == ArmorAirDashPhase.Recovery && !state.Initialized);
    public bool UsesUpwardPose => state.Upward && (Phase == ArmorAirDashPhase.Dash || Phase == ArmorAirDashPhase.Recovery && !state.Initialized);
    public byte UpwardImage => X3ArmorDashData.Images[state.AnimationEntry];
    public bool Upward => state.Upward;
    public OriginalGame Game => state.Game;
    public bool ExtraDashReady => !state.BudgetInitialized || state.ExtraReady;
    public bool SoundRequested => state.SoundRequested;
    public byte UpwardAnimationFlags => X3ArmorDashData.Flags[state.AnimationEntry];
    public Vector Velocity => state.Velocity;
    public Vector Motion => state.Motion;
    public byte NativeState => Phase switch
    {
        ArmorAirDashPhase.Dash => state.Upward ? (byte)0x68 : (byte)0x54,
        ArmorAirDashPhase.Recovery => state.Upward ? (byte)0x6A : (byte)0x56, _ => 8
    };
    public byte NativeSubstate => state.Initialized ? (byte)1 : (byte)0;

    /// <summary>The X2 gate compares +5C to 0375, so a dash jump already consumes
    /// this opportunity. X3 $04:A973 consumes chip bit +C2/01 before testing the
    /// facing-side obstruction, including on a rejected request.</summary>
    public bool TryBegin(ArmorPartEquipment boots, FixedSingle airSpeed, bool facingRight, Vector velocity,
        bool upward = false, bool admissionBlocked = false)
    {
        if (Active || boots?.Game is not (OriginalGame.X2 or OriginalGame.X3)) return false;
        boots.Validate();
        if (airSpeed == Speed)
        {
            if (boots.Game != OriginalGame.X3 || !boots.Enhanced || !ExtraDashReady) return false;
            state = state with { BudgetInitialized = true, ExtraReady = false };
        }
        if (admissionBlocked) return false;
        upward &= boots.Game == OriginalGame.X3;
        state = new(ArmorAirDashPhase.Dash, facingRight, false, upward ? (byte)0x20 : (byte)0x10, 0,
            velocity, Vector.NULL_VECTOR, boots.Game, upward, BudgetInitialized: state.BudgetInitialized, ExtraReady: state.ExtraReady);
        return true;
    }

    /// <summary>One accepted simulation update; inputs and contacts belong to the
    /// preceding sweep, as in the native state dispatcher. Engine Y grows downward.</summary>
    public void Advance(bool dashHeld, bool oppositeHeld, bool horizontalHeld, bool sideBlocked,
        FixedSingle gravity, FixedSingle terminalSpeed, bool ceilingBlocked = false)
    {
        state = state with { SoundRequested = false };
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
                    new(state.Upward ? state.Velocity.X : state.Right ? Speed : -Speed, FixedSingle.FromSubpixels(-retained)),
                    SoundRequested = !state.Upward, AnimationEntry = 0, AnimationRemaining = state.Upward ? (byte)3 : (byte)0 };
            }
            if (!dashHeld || oppositeHeld || (state.Upward ? ceilingBlocked : sideBlocked))
            {
                state = state with { Phase = ArmorAirDashPhase.Recovery, Initialized = false, Motion = Vector.NULL_VECTOR };
                return;
            }
            byte remaining = unchecked((byte)(state.Timer - 1));
            if (state.Upward)
            {
                var vy = -FixedSingle.FromSubpixels(X3ArmorDashData.UpwardSpeeds[state.AnimationEntry]);
                state = state with { Velocity = new(state.Velocity.X, vy), Motion = new(0, vy) };
            }
            else state = state with { Motion = state.Velocity.XVector };
            state = state with { Timer = remaining };
            if ((remaining & 0x80) != 0)
                state = state with { Phase = ArmorAirDashPhase.Recovery, Initialized = false };
            else if (state.Upward)
            {
                state = state with { SoundRequested = (X3ArmorDashData.Flags[state.AnimationEntry] & 0x40) != 0 };
                byte countdown = (byte)(state.AnimationRemaining - 1), entry = state.AnimationEntry;
                if (countdown == 0)
                {
                    entry = (byte)System.Math.Min(entry + 1, 6);
                    countdown = X3ArmorDashData.Durations[entry];
                }
                state = state with { AnimationEntry = entry, AnimationRemaining = countdown };
            }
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

    public void ResetUsage()
    {
        if (state.BudgetInitialized) state = state with { ExtraReady = true };
    }
    public void Cancel(bool resetBudget = false)
    {
        state = resetBudget ? default : default(State) with { BudgetInitialized = state.BudgetInitialized, ExtraReady = state.ExtraReady };
    }
    public void Restore(State snapshot)
    {
        if (!Enum.IsDefined(snapshot.Phase) || snapshot.RecoveryRemaining > 8 ||
            snapshot.Phase != ArmorAirDashPhase.Inactive && snapshot.Game is not (OriginalGame.X2 or OriginalGame.X3) ||
            snapshot.Upward && snapshot.Game != OriginalGame.X3 || snapshot.AnimationEntry > 6 ||
            snapshot.AnimationRemaining > X3ArmorDashData.Durations[snapshot.AnimationEntry] ||
            snapshot.Phase == ArmorAirDashPhase.Dash && snapshot.Timer > (snapshot.Upward ? 32 : 16) ||
            snapshot.Phase == ArmorAirDashPhase.Recovery && snapshot.Initialized && snapshot.RecoveryRemaining == 0)
            throw new ArgumentException("Invalid airborne armor dash state.");
        state = snapshot;
    }
}
