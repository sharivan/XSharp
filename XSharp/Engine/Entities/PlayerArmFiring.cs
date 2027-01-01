using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    [XSharp.Serialization.NotSerializable] private SnesArmFiringControl nativeArmFiring;
    [XSharp.Serialization.NotSerializable] private bool nativeArmMotionPrepared;
    [XSharp.Serialization.NotSerializable] private Vector nativeArmMotion;

    // Ground actions $4A and $4C return through $00/00 with their
    // terminal arm marker intact. $04:82D0 binds idle on the next visit.
    private bool X3GroundArmIdleRequest => Standing && x3WalkIdlePending &&
        x1RequestImage is 0x55 or 0x5A && HasX3ArmUpgrade && UsesX3GroundPresentation;

    private bool PreservingNativeArmFall => NativeArmFallRemainder && (Falling || GoingUp) && !jumping &&
        !TakingDamage && !Dying && !NoClip && !spawning && !teleporting && !CrossingBossDoor && MountedVehicle == null;
    [field: XSharp.Serialization.NotSerializable]
    internal bool NativeArmFallRemainder
    {
        get; private set;
    }
    internal void RestoreNativeArmFallRemainder(bool value)
    {
        NativeArmFallRemainder = value;
    }

    private void PrepareNativeArmFallMotion()
    {
        if (!PreservingNativeArmFall)
            return;
        // Native fall reads this update's input, including the release after the
        // firing script has ended. The legacy profile may otherwise delay it.
        var horizontal = InputLocked ? 0 : Keys.HasLeft() ? -baseHSpeed : Keys.HasRight() ? baseHSpeed : 0;
        Velocity = (horizontal, Velocity.Y);
    }
    private SnesArmFiringControl NativeArmFiring => nativeArmFiring?.Game == NativeChargeGame ? nativeArmFiring :
        nativeArmFiring = NativeChargeGame == Content.OriginalGame.X2 ? new X2ArmFiringControl() : new X3ArmFiringControl();
    public bool IsGroundArmFiring => NativeArmFiringState is { Active: true, Air: false };

    internal SnesArmFiringControl.State NativeArmFiringState => nativeArmFiring?.Snapshot ?? default;
    internal byte? NativeArmGunImage
    {
        get
        {
            if (nativeArmFiring?.Active == true)
                return nativeArmFiring.Image;
            if (!HasNativeArmUpgrade || !WallSliding || !Shooting)
                return null;
            return (byte) (44 + NativeWallShotPhase);
        }
    }
    internal void RestoreNativeArmFiring(SnesArmFiringControl.State state)
    {
        NativeArmFiring.Restore(state);
        nativeArmMotionPrepared = false;
    }

    private bool CanRequestNativeArmShot => !InputLocked && HasNativeArmUpgrade && UsesNativeCharge &&
        Engine.SelectedSpecialWeapon == null && !Engine.SaberWeaponsActive &&
        shots < Engine.PlayerBuster.MaximumShots && Engine.CanEmitPlayerWeaponFamily(this, "buster");

    private bool CanRequestNativeDashShot => !shootingCharged && CanRequestNativeArmShot;

    // $08:9602 / $04:8207 dispatch charge before the movement controller.
    // The arm's own jump test ($08:A7E1 / $04:942C) precedes its support
    // check, even when a newly accepted dash would also accept Jump.
    private bool NativeDashJumpRelease => NativeBusterChargeState.Phase is 8 or 10 &&
        Engine.PlayerProfile.SourceGame is Content.OriginalGame.X2 or Content.OriginalGame.X3 &&
        !PressingShot && !PressedShot && PressedJump &&
        !PressedLWeaponSwitch && !PressedRWeaponSwitch && CanRequestNativeDashShot;

    private bool UpdateNativeArmFiringControl()
    {
        DispatchX2InterruptedArm();
        DispatchX3InterruptedArm();
        if (nativeArmFiring?.Active != true && (!PreservingNativeArmFall || Landed))
            NativeArmFallRemainder = false;
        bool wasActive = nativeArmFiring?.Active == true;
        // X2 $08:BDDF (stored shot) and $08:BD21 (release) both use
        // $08:BD9A before support loss replaces the incoming dash with FALL.
        // A held button must not consume the second stock.
        bool groundDash = Dashing || PostDashing;
        bool releaseBeforeJump = !wasActive && NativeDashJumpRelease &&
            (groundDash || (Standing || Walking || Landing) && PressedUnblockedDash ||
             (AirDashing || RecoveringAirDash) && Landed);
        bool dashShot = releaseBeforeJump || !wasActive && groundDash && !Landed &&
            ((!PressingShot && NativeBusterChargeState.Phase is 8 or 10) ||
             (NativeChargeGame == Content.OriginalGame.X2 && PressedShot &&
              NativeBusterChargeState is { FirstStored: 0, SecondStored: > 0 })) &&
            CanRequestNativeDashShot;
        // X2 $08:BDDF can enter $50 directly before normal air control.
        // $AF09 retains both velocity words and the incoming facing.
        // $AF48 accepts steering on the next visit. The second press
        // precedes the charged projectile gate at $BBD7.
        bool secondAirShot = !wasActive && PressedShot && (Falling || GoingUp || NormalJumping) &&
            !Landed && !WallJumping && !PressedLWeaponSwitch && !PressedRWeaponSwitch &&
            UsesX2ArmInterruptions && NativeBusterChargeState is { FirstStored: 0, SecondStored: > 0 } &&
            !x2ArmGateBeforeDispatch.HasValue && CanRequestNativeArmShot;
        if (!wasActive && !dashShot && !secondAirShot)
            return false;
        if (!HasNativeArmUpgrade || NoClip || TakingDamage || Dying || spawning || teleporting || CrossingBossDoor || MountedVehicle != null)
        {
            nativeArmFiring?.Cancel();
            return false;
        }
        if (Engine.Paused)
            return false;
        // Consuming the charge here bypasses UpdateArmorAirDash on landing.
        if (releaseBeforeJump && Landed)
            armorAirDashControl?.ResetUsage();
        UpdateNativeBusterInput();
        UpdateNativeChargeEffects();
        if (PressedStart)
            Engine.PauseGame();
        return wasActive || nativeArmFiring?.Active == true;
    }

    private void AdvanceNativeArmFiring()
    {
        // The air shot checks latched side contact before emitting or moving
        // (X2 $08:AE8C/AFDE, X3 $04:9984/9AD9), even during ascent.
        if (Physics.UseOriginalWallSlideTiming && NativeArmFiring.ChecksAirContact &&
            !Landed && !InputLocked)
        {
            if (TryInterruptX2ArmWithKick() || TryInterruptX3ArmWithKick())
                return;
            Direction side = Keys.HasLeft() ? Direction.LEFT : Keys.HasRight() ? Direction.RIGHT : Direction.NONE;
            if ((PreviousHorizontalContact & side) != 0 && GetWallJumpDir() == side)
            {
                byte wallRequestImage = NativeArmFiring.Image;
                byte wallRequestTicks = NativeArmFiring.Snapshot.Remaining;
                if (UsesX3ArmInterruptions)
                    QueueX3InterruptedArm();
                else if (UsesX2ArmInterruptions)
                    QueueX2InterruptedArm();
                else if (!NativeArmFiring.Emitted)
                    EmitNativeArmShot(NativeArmFiring.Second, wallRequestImage);
                NativeArmFiring.Cancel();
                NativeArmFallRemainder = false;
                nativeArmMotionPrepared = true;
                nativeArmMotion = Vector.NULL_VECTOR;
                wallSlideFrameCounter = 0;
                SetState(PlayerState.WALL_SLIDE, side, 0);
                // $08:C664 / $04:B900 only request $12/00. The slide
                // script replaces the outgoing arm cell on the next tick.
                x1RequestImage = wallRequestImage;
                if (UsesX3ArmInterruptions || UsesX2ArmInterruptions)
                    x2MovementRequestTicks = wallRequestTicks;
                PlaySound("X Land");
                return;
            }
        }
        byte outgoingImage = NativeArmFiring.Image;
        byte outgoingTicks = NativeArmFiring.Snapshot.Remaining;
        var action = NativeArmFiring.Step(!InputLocked && PressedShot, !InputLocked && PressedJump, Landed,
            HasX2ArmUpgrade ? Engine.CanAllocateX2ArmPart(this) : Engine.CanAllocateX3ArmPart(this),
            allowUnsupportedJump:Engine.IsNeonJumpEnabled(NativeArmFiring.Game,NativeArmFiring.UpwardDash));
        if (action.Emit != 0)
            EmitNativeArmShot(action.Emit == 2, NativeArmFiring.Image);
        if (action.JumpImpulse)
        {
            Velocity = (Velocity.X, FixedSingle.FromSubpixels(-0x553));
            jumping = false;
            WallJumping = false;
            baseHSpeed = FixedSingle.FromSubpixels(0x178);
            Engine.TryPlayPlayerJumpSound(false);
        }
        else if (action.ClearVertical)
        {
            Velocity = Velocity.XVector;
            baseHSpeed = FixedSingle.FromSubpixels(0x178);
        }
        nativeArmMotionPrepared = true;
        if (action.DeferredMotion)
        {
            nativeArmMotion = Vector.NULL_VECTOR;
            SetState(NativeArmFiring.Air ? PlayerState.FALL : PlayerState.STAND, Direction, -1);
            return;
        }
        if (action.Finished)
        {
            nativeArmMotion = Vector.NULL_VECTOR;
            SetState(Landed ? PlayerState.STAND : PlayerState.FALL, Direction, 0);
            if (Landed && HasX3ArmUpgrade && !PlayingX3Zero && UsesX3GroundPresentation &&
                NativeArmFiring.Game == Content.OriginalGame.X3)
            {
                x1RequestImage = outgoingImage;
                x2MovementRequestTicks = outgoingTicks;
                x3WalkIdlePending = true;
            }
            else if (PreservingNativeArmFall)
            {
                // X2 $08:AED4/B014 and X3 $04:99CC/9B0F set +87 bit 2.
                // Keep the arm image for the request. The next fall update
                // enters $2F:A530 / $3F:CF2A directly, skipping two cells.
                x1RequestImage = outgoingImage;
                if (UsesX2ArmInterruptions || UsesX3GroundPresentation && NativeChargeGame == Content.OriginalGame.X3)
                    x2MovementRequestTicks = outgoingTicks;
                x1FallGunAge = X1RiseScriptAge;
            }
            // X2 $08:ADF6 and X3 $04:98EE/$04:9A42 process direction and
            // jump release before branching to fall without another move.
            if (PreservingNativeArmFall && !PressingJump && Velocity.Y < 0)
                Velocity = Velocity.XVector;
            PrepareNativeArmFallMotion();
            return;
        }
        // X3 $4E/$50 airborne actions own their animation without
        // starting the ordinary +$50 firing timer. At $04:99CC/$9B0F
        // the next fall selects $57 (image $1B), even on short shots.
        if (!NativeArmFiring.Air || NativeArmFiring.Game != Content.OriginalGame.X3)
            Shooting = true;
        if (!NativeArmFiring.Air)
        {
            Velocity = nativeArmMotion = Vector.NULL_VECTOR;
            SetState(PlayerState.STAND, Direction, -1);
        }
        else
        {
            // The airborne arm script replaces the regular jump controller.
            // Keep its vertical speed, but do not resume the rise script on exit.
            jumping = false;
            NativeArmFallRemainder = true;
            if (!PressingJump && Velocity.Y < 0)
                Velocity = Velocity.XVector;
            // $04:AFA6 reads horizontal input and reapplies the retained +5C speed
            // after $04:98EE clears VX. The jump/support-loss helper $04:986B
            // separately resets +5C to $0178 through $04:B905.
            FixedSingle horizontal = ReadNativeArmSteering();
            var step = XSharp.Physics.VerticalPhysics.Step(Velocity.Y, MovementGravity(),
                Underwater ? Physics.WaterMaximumFallSpeed : Physics.MaximumFallSpeed, false, BlockedUp, false);
            Velocity = (horizontal, step.Velocity);
            nativeArmMotion = Velocity;
            SetState(PlayerState.FALL, Direction, -1);
        }
    }

    private FixedSingle ReadNativeArmSteering()
    {
        // Catfish 207 turns on the first moving tick after the stored shot.
        if (InputLocked) return 0;
        if (Keys.HasLeft())
        {
            Direction = Direction.LEFT;
            return -baseHSpeed;
        }
        if (Keys.HasRight())
        {
            Direction = Direction.RIGHT;
            return baseHSpeed;
        }
        return 0;
    }

    // $08:9ADA and $08:9B21 share the ordinary kick's muzzle selector.
    // Capture the outgoing action even if this update changes direction.
    private (byte Pose, Direction Facing)? X2KickArmShot =>
        HasX2ArmUpgrade && X2ContactShot is { Pose: 54 or 56 } kick ? kick : null;

    private void EmitNativeArmShot(bool second, byte image)
    {
        byte level = second ? NativeBusterChargeState.SecondStored : NativeBusterChargeState.FirstStored;
        if (level == 0 || !Engine.CanEmitHyperShot)
            return;
        byte x2Pose = X2KickArmShot?.Pose ?? (WallSliding ? (byte) (48 + 2 * NativeWallShotPhase) :
            OnLadderOnly ? (byte) 62 : (byte) (second ? NativeArmFiring.Air ? 132 : 94 : NativeArmFiring.Air ? 120 : 82));
        bool emitted = HasX2ArmUpgrade
            ? Engine.FireX2StoredArmShot(this, second, level, x2Pose)
            : Engine.FireX3StoredArmShot(this, second, level, image);
        if (emitted)
        {
            var palette = NativeCharge.Snapshot;
            NativeCharge.ConsumeStored(second);
            if (Engine.NativeHyperChargeSelected)
            {
                Engine.SpendHyperShot();
                NativeCharge.Restore(NativeCharge.Snapshot with
                {
                    PaletteLevel = palette.PaletteLevel,
                    PaletteTimer = palette.PaletteTimer,
                    PaletteIndex = palette.PaletteIndex
                });
            }
        }
    }

    // Called before changing equipment, while the old charge/audio policy is still selected.
    internal void OnArmorEquipmentChanging()
    {
        CancelBusterCharge();
    }

    // Native wall-slide flag41 turns X after the initial pose. A request made
    // before that turn can still travel toward the wall; do not erase this nuance.
    internal Direction NativeArmShotDirection => X2KickArmShot?.Facing ??
        (WallSliding && NativeWallShotPhase != 0 ? WallSideOrFacing.Oposite() : Direction);
    private int NativeWallShotPhase => wallSlideFrameCounter switch { < 5 => 0, < 11 => 1, _ => 2 };
}
