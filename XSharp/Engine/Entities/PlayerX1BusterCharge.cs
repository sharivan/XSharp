using XSharp.Engine.Content;
using XSharp.Engine.Players;
using XSharp.Gameplay;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    [XSharp.Serialization.NotSerializable] private X1BusterChargeControl nativeX1Charge;
    private X1BusterChargeControl X1Charge => nativeX1Charge ??= new();
    internal bool HasX1ArmUpgrade => Engine.PlayerArmorEquipment.Arms?.Game == OriginalGame.X1;
    internal bool X1SpecialSelected => Engine.SelectedSpecialWeapon?.ChargeGame == OriginalGame.X1;
    internal bool X1ChargeArms => X1SpecialSelected ? Engine.PlayerArmorEquipment.Arms != null : HasX1ArmUpgrade;
    internal bool UsesX1Charge => !PlayingX3Zero && (X1SpecialSelected || Engine.SelectedSpecialWeapon?.ChargeGame == null &&
        (HasX1ArmUpgrade || Engine.PlayerArmorEquipment.Arms == null && Engine.PlayerBuster is MegaManXBusterProfile));
    // Explicit relaxed X1 selection overrides the original clock of X1 arms.
    // X1 arms mixed with another base family retain their reviewed native rules.
    internal bool OriginalX1ChargeRules => X1SpecialSelected || Engine.PlayerBuster is not MegaManXBusterProfile { UseOriginalChargeRules: false };
    internal OriginalGame? NativeChargeSoundGame => UsesX1Charge ? OriginalGame.X1 : UsesNativeCharge ? NativeChargeGame : null;
    internal X1BusterChargeControl.State X1BusterChargeState => nativeX1Charge?.Snapshot ?? default;
    internal void RestoreX1BusterCharge(X1BusterChargeControl.State state, byte? appliedPalette = null)
    {
        X1Charge.Restore(state, appliedPalette);
        if (UsesX1Charge)
        {
            charging = X1Charge.Charging;
            chargingFrameCounter = 180 - state.Countdown;
        }
    }

    // USA Rev 1 $81:8295 dispatches charge before the teleport control
    // at $81:89FA. A held shot can charge throughout the beam, but the
    // teleport control never consumes a fire request.
    private bool UsesStrictX1BusterControl => Physics is StrictMegaManXPhysicsProfile &&
        Engine.PlayerBuster is MegaManXBusterProfile { UseOriginalChargeRules: true } &&
        UsesX1Charge && Engine.SelectedSpecialWeapon == null;

    internal void AdvanceImportedX1SpawnCharge(Keys keys)
    {
        if (!spawning || !UsesStrictX1BusterControl)
            return;
        PushKeys(keys);
        UpdateX1BusterInput();
    }

    private void UpdateX1BusterInput(bool advanceFiringPose = true)
    {
        bool canFire = !TakingDamage && !InputLocked && !spawning && shots < Engine.PlayerBuster.MaximumShots &&
            Engine.CanEmitPlayerWeaponFamily(this, "buster") &&
            !PreLadderClimbing && !TopLadderClimbing && !TopLadderDescending;
        // USA81:97C8 reads charged ownership(+7D), not total shots(+35).
        // Normal pellets may coexist; strict X1 freezes for semi/full/wave shots.
        bool originalRules = OriginalX1ChargeRules;
        var result = X1Charge.Step(PressingShot || PressedShot, HasX1ArmUpgrade, canFire && Engine.CanAllocateX1ArmPart(this),
            // Recoil blocks firing, but the X1 charge clock still runs.
            frozen: originalRules && shootingCharged || TakingDamage && Physics is not StrictMegaManXPhysicsProfile || Dying,
            cancelled: spawning && !UsesStrictX1BusterControl || teleporting || CrossingBossDoor,
            controlLocked: InputLocked, visible: X1ChargeVisible,
            originalTiming: originalRules);
        charging = X1Charge.Charging;
        chargingFrameCounter = 180 - X1BusterChargeState.Countdown;
        if (result.StartSound)
            Engine.StartNativeChargeSound(OriginalGame.X1);
        if (result.StopSound)
            Engine.StopNativeChargeSound(OriginalGame.X1);
        if (result.WeaponRequest != 0 || PressedShot && canFire)
        {
            Shooting = true;
            shotFrameCounter = 0;
            // Rev 1 $81:940C..942E selects the firing walk row before
            // $81:846A requests idle. Keep the outgoing entry and +$13,
            // even when the shot was pressed on the release itself.
            if (UsesStrictX1BusterControl && Standing && skipIdleTransitionMotion &&
                x1RequestImage is >= 3 and <= 0x0C)
                x1RequestImage = (byte)(x1RequestImage.Value + 10);
            if (OnLadderOnly)
            {
                Velocity = Vector.NULL_VECTOR;
                if (PressingLeft)
                    Direction = Direction.LEFT;
                else if (PressingRight)
                    Direction = Direction.RIGHT;
                RefreshAnimation();
            }
            // A shot on the last pre-walk update must let the walking
            // transition consume the update and retain its incoming speed.
            else if (PreWalking && Physics is StrictMegaManXPhysicsProfile &&
                     CurrentAnimation is { Animating: true } animation &&
                     animation.CurrentFrame + 1 == animation.SpriteSheet.GetFrameSequence(animation.FrameSequenceName).Count)
                RefreshAnimation();
            else if (Standing || PreWalking)
                RefreshStandingShotAnimation();
            else
                RefreshAnimation();
            switch (result.WeaponRequest)
            {
                case 4:
                    Engine.FireX1ArmShot(this, X1ArmGunPose);
                    break;
                case 8:
                    shootingCharged = true;
                    ShootCharged();
                    break;
                case 2:
                    shootingCharged = true;
                    ShootSemiCharged();
                    break;
                default:
                    ShootLemon();
                    break;
            }
        }
        // The recoil setup clears +$50 while retaining the selector at
        // +$6F. The first ordinary controller tail spends the zero tick.
        // Charge input above remains active throughout recoil.
        if (TakingDamage && Shooting && UsesStrictX1BusterControl)
        {
            shotFrameCounter = Consts.SHOT_DURATION;
            return;
        }

        // $81:8368 (idle resume) and $81:83F4 (end of pre-walk)
        // request walking before the $81:956A pose timer.
        // $81:95D6 (idle), $81:95EC (prepared jump) and $81:9662
        // (lost support) also return without decrementing +$50.
        // $81:8806 also returns on the last kick update, before
        // $882B can dispatch the timer. Charge and fire still run.
        if (Shooting && UsesStrictX1BusterControl &&
            (!advanceFiringPose || UsesX1WallKickDispatch && WallJumpAge == Physics.WallJumpDuration + 1 ||
             Standing && skipIdleTransitionMotion && x1RequestImage.HasValue ||
             WalkingOnly && initializeWalkingAfterTransition && x1RequestImage.HasValue ||
             NormalJumping && jumping && jumpingFrames == 1 && !immediateWalkingJump ||
             PreWalking && CurrentAnimation is { Animating: true } step && step.CurrentFrame == step.SequenceLength - 1))
            return;
        if (Shooting && ++shotFrameCounter > Consts.SHOT_DURATION)
        {
            // $81:8421 selects the firing script before $81:954F switches
            // rows and preserves +$13, even on the first tick after landing.
            if (UsesStrictX1BusterControl && WalkingOnly && !initializeWalkingAfterTransition && x1WalkGunRemaining == 0)
                x1WalkGunRemaining = X1FiringWalkDurations[x1WalkGunFrame];
            // $81:9572 starts $AF:A490 without advancing its first cell.
            // The atlas still advances one movement update on this tick.
            if (UsesStrictX1BusterControl && PreWalking && !initializeWalkingAfterTransition &&
                CurrentAnimationName == "PreWalking" && CurrentAnimation.CurrentFrame is >= 0 and < 4)
                x1PreWalkRestartOffset = (byte)(CurrentAnimation.CurrentFrame + 1);
            Shooting = false;
            RefreshAnimation();
            // $81:9572 restarts the idle script. The shared animation
            // instead resumes at its original sequence offset.
            if (UsesStrictX1BusterControl && Standing && Tired)
                x1TiredStart = CurrentAnimation?.CurrentFrame ?? 0;
        }

        // $81:9496 can restart firing during the request, and $81:9572
        // can replace a firing row captured earlier in this same update.
        if (UsesStrictX1BusterControl && PreWalking && initializeWalkingAfterTransition &&
            x1RequestImage.HasValue && (Shooting && shotFrameCounter == 1 ||
            !Shooting && x1RequestImage is 0x31 or 0x32))
            StartX1StandingRequest(PlayerState.PRE_WALK);
    }

    // USA Rev 1 $81:8295 calls $81:97C8 before door and wait actions.
    // +$6E blocks input at $81:983B, after +$5A and +$82 advance.
    // Do not consume Shot, the stored countdown or the firing pose.
    private void AdvanceX1LockedCharge()
    {
        if (Engine.Paused || !InputLocked || Engine.CurrentGame != OriginalGame.X1 ||
            !UsesStrictX1BusterControl || nativeX1Charge is not { Charging: true } charge)
            return;
        charge.Step(held: false, arms: HasX1ArmUpgrade, canEmit: false,
            frozen: shootingCharged || Health <= 0, controlLocked: true, visible: X1ChargeVisible);
        // The normal tail still applies the palette while crossing.
        if (doorLanding || HoldDoorLanding || X1ForcedWait)
            UpdateX1ChargeEffects();
    }

    private void UpdateX1ChargeEffects()
    {
        var state = X1BusterChargeState;
        if (state.PaletteLevel == 0)
        {
            PaletteName = Engine.NormalPlayerPalette;
            if (ChargingEffect is { } effect)
            {
                // $81:A1D9 jumps to $82:8398 on the same update as release.
                if (UsesStrictX1BusterControl)
                    effect.Kill();
                else
                    effect.KillOnNextFrame();
            }
            chargingEffect = null;
            return;
        }
        byte program = X1Charge.AppliedPaletteIndex;
        PaletteName = !SnesChargePalette.Highlight(program) ? Engine.NormalPlayerPalette :
            program == 4 ? "chargeLevel2Palette" : "chargeLevel1Palette";
        if (ChargingEffect == null)
            chargingEffect = Engine.StartChargingEffect(this);
        ChargingEffect?.UpdateNativePresentation();
    }

    // USA Rev 1 $81:8295 runs charge before actions $24 and $26.
    // Both skip the weapon tail. Use the outgoing pose even on the visit
    // that requests the regular ladder or idle controller.
    private void AdvanceX1LadderTransitionCharge()
    {
        if (!UsesStrictX1BusterControl)
            return;
        UpdateX1BusterInput(advanceFiringPose: false);
        UpdateX1ChargeEffects();
    }
}
