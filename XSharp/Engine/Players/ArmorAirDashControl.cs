using System;
using XSharp.Engine.Content;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Players;

public enum ArmorAirDashPhase
{
    Inactive, Dash, Recovery
}

/// <summary>X2 $08:9D04/9DD2 and X3 $04:8AB6/8C05 airborne dash. Stored velocity and displacement are
/// separate: the horizontal dispatcher does not integrate its retained Y speed.</summary>
public sealed class ArmorAirDashControl
{
    public static FixedSingle Speed => FixedSingle.FromSubpixels(0x375);
    public readonly record struct State(ArmorAirDashPhase Phase, bool Right, bool Initialized,
        byte Timer, byte RecoveryRemaining, Vector Velocity, Vector Motion,
        OriginalGame Game = OriginalGame.X2, bool Upward = false, byte AnimationEntry = 0,
        byte AnimationRemaining = 0, bool BudgetInitialized = false, bool ExtraReady = false, bool SoundRequested = false);

    public State Snapshot
    {
        get; private set;
    }
    public ArmorAirDashPhase Phase => Snapshot.Phase;
    public bool Active => Snapshot.Phase != ArmorAirDashPhase.Inactive;
    public bool UsesDashPose => !Snapshot.Upward && (Phase == ArmorAirDashPhase.Dash || Phase == ArmorAirDashPhase.Recovery && !Snapshot.Initialized);
    public bool UsesUpwardPose => Snapshot.Upward && (Phase == ArmorAirDashPhase.Dash || Phase == ArmorAirDashPhase.Recovery && !Snapshot.Initialized);
    public byte UpwardImage => X3ArmorDashData.Images[Snapshot.AnimationEntry];
    // $04:8BCA selects $3F:D25F on the first recovery update. Steering
    // or expiry exits before advancing that script, retaining its last image.
    private int UpwardRecoveryRemaining => Snapshot.RecoveryRemaining + (Active ? 0 : 1);

    // $3F:D25F, D262 and D265 have three ticks each. Entry starts
    // at eight, and $04:8BF0 skips the tick on the fall request.
    internal byte UpwardGunTicks => UsesUpwardPose ? Snapshot.AnimationRemaining :
        (byte)(UpwardRecoveryRemaining % 3 + 1);

    internal byte UpwardGunImage => UsesUpwardPose ? UpwardImage :
        UpwardRecoveryRemaining switch
        {
            >= 6 => (byte)27,
            >= 3 => (byte)26,
            _ => (byte)40
        };
    public bool Upward => Snapshot.Upward;
    public OriginalGame Game => Snapshot.Game;
    public bool ExtraDashReady => !Snapshot.BudgetInitialized || Snapshot.ExtraReady;
    public bool SoundRequested => Snapshot.SoundRequested;
    public byte UpwardAnimationFlags => X3ArmorDashData.Flags[Snapshot.AnimationEntry];
    public Vector Velocity => Snapshot.Velocity;
    public Vector Motion => Snapshot.Motion;
    public byte NativeState => Phase switch
    {
        ArmorAirDashPhase.Dash => Snapshot.Upward ? (byte) 0x68 : (byte) 0x54,
        ArmorAirDashPhase.Recovery => Snapshot.Upward ? (byte) 0x6A : (byte) 0x56,
        _ => 8
    };
    public byte NativeSubstate => Snapshot.Initialized ? (byte) 1 : (byte) 0;

    /// <summary>The X2 gate compares +5C to 0375, so a dash jump already consumes
    /// this opportunity. X3 $04:A973 consumes chip bit +C2/01 before testing the
    /// facing-side obstruction, including on a rejected request.</summary>
    public bool TryBegin(ArmorPartEquipment boots, FixedSingle airSpeed, bool facingRight, Vector velocity,
        bool upward = false, bool admissionBlocked = false)
    {
        if (Active || boots?.Game is not (OriginalGame.X2 or OriginalGame.X3))
            return false;
        boots.Validate();
        if (airSpeed == Speed)
        {
            if (boots.Game != OriginalGame.X3 || !boots.Enhanced || !ExtraDashReady)
                return false;
            Snapshot = Snapshot with
            {
                BudgetInitialized = true,
                ExtraReady = false
            };
        }
        if (admissionBlocked)
            return false;
        upward &= boots.Game == OriginalGame.X3;
        Snapshot = new(ArmorAirDashPhase.Dash, facingRight, false, upward ? (byte) 0x20 : (byte) 0x10, 0,
            velocity, Vector.NULL_VECTOR, boots.Game, upward, BudgetInitialized: Snapshot.BudgetInitialized, ExtraReady: Snapshot.ExtraReady);
        return true;
    }

    /// <summary>One accepted simulation update; inputs and contacts belong to the
    /// preceding sweep, as in the native state dispatcher. Engine Y grows downward.</summary>
    public void Advance(bool dashHeld, bool oppositeHeld, bool horizontalHeld, bool sideBlocked,
        FixedSingle gravity, FixedSingle terminalSpeed, bool ceilingBlocked = false)
    {
        Snapshot = Snapshot with
        {
            SoundRequested = false
        };
        if (!Active)
        {
            Snapshot = Snapshot with
            {
                Motion = Vector.NULL_VECTOR
            };
            return;
        }
        if (Phase == ArmorAirDashPhase.Dash)
        {
            if (!Snapshot.Initialized)
            {
                // Entry writes FF to +1D without clearing +1C. Retain the native
                // low byte, even though this velocity is ignored by horizontal motion.
                int nativeY = -(Snapshot.Velocity.Y.RawValue >> 8);
                short retained = unchecked((short) (0xFF00 | (nativeY & 255)));
                Snapshot = Snapshot with
                {
                    Initialized = true,
                    Velocity =
                    new(Snapshot.Upward ? Snapshot.Velocity.X : Snapshot.Right ? Speed : -Speed, FixedSingle.FromSubpixels(-retained)),
                    SoundRequested = !Snapshot.Upward,
                    AnimationEntry = 0,
                    AnimationRemaining = Snapshot.Upward ? (byte) 3 : (byte) 0
                };
            }
            if (!dashHeld || oppositeHeld || (Snapshot.Upward ? ceilingBlocked : sideBlocked))
            {
                Snapshot = Snapshot with
                {
                    Phase = ArmorAirDashPhase.Recovery,
                    Initialized = false,
                    Motion = Vector.NULL_VECTOR
                };
                return;
            }
            byte remaining = unchecked((byte) (Snapshot.Timer - 1));
            if (Snapshot.Upward)
            {
                var vy = -FixedSingle.FromSubpixels(X3ArmorDashData.UpwardSpeeds[Snapshot.AnimationEntry]);
                Snapshot = Snapshot with
                {
                    Velocity = new(Snapshot.Velocity.X, vy),
                    Motion = new(0, vy)
                };
            }
            else
                Snapshot = Snapshot with
                {
                    Motion = Snapshot.Velocity.XVector
                };
            Snapshot = Snapshot with
            {
                Timer = remaining
            };
            if ((remaining & 0x80) != 0)
                Snapshot = Snapshot with
                {
                    Phase = ArmorAirDashPhase.Recovery,
                    Initialized = false
                };
            else if (Snapshot.Upward)
            {
                Snapshot = Snapshot with
                {
                    SoundRequested = (X3ArmorDashData.Flags[Snapshot.AnimationEntry] & 0x40) != 0
                };
                byte countdown = (byte) (Snapshot.AnimationRemaining - 1), entry = Snapshot.AnimationEntry;
                if (countdown == 0)
                {
                    entry = (byte) System.Math.Min(entry + 1, 6);
                    countdown = X3ArmorDashData.Durations[entry];
                }
                Snapshot = Snapshot with
                {
                    AnimationEntry = entry,
                    AnimationRemaining = countdown
                };
            }
            return;
        }
        if (!Snapshot.Initialized)
            Snapshot = Snapshot with
            {
                Initialized = true,
                RecoveryRemaining = 8,
                Velocity = Vector.NULL_VECTOR
            };
        byte recovery = (byte) (Snapshot.RecoveryRemaining - 1);
        Snapshot = Snapshot with
        {
            RecoveryRemaining = recovery
        };
        if (recovery == 0 || horizontalHeld)
        {
            Snapshot = Snapshot with
            {
                Phase = ArmorAirDashPhase.Inactive,
                Initialized = false,
                Motion = Vector.NULL_VECTOR
            };
            return;
        }
        var vertical = XSharp.Physics.VerticalPhysics.Step(Snapshot.Velocity.Y, gravity, terminalSpeed, false, false);
        Snapshot = Snapshot with
        {
            Velocity = new(0, vertical.Velocity),
            Motion = new(0, vertical.Velocity)
        };
    }

    public void ResetUsage()
    {
        if (Snapshot.BudgetInitialized)
            Snapshot = Snapshot with
            {
                ExtraReady = true
            };
    }
    public void Cancel(bool resetBudget = false)
    {
        Snapshot = resetBudget ? default : default(State) with
        {
            BudgetInitialized = Snapshot.BudgetInitialized,
            ExtraReady = Snapshot.ExtraReady
        };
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
        Snapshot = snapshot;
    }
}
