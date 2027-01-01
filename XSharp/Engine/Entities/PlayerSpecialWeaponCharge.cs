using XSharp.Engine.Content;
using XSharp.Engine.Players;

namespace XSharp.Engine.Entities;

public partial class Player
{
    internal XSharp.Math.Fixed.Geometry.Vector SpecialWeaponGunOrigin=>FiringGunOrigin;
    // Weapons use the integrated position before terrain pushout. In the late
    // physics dispatcher the player has not yet moved during weapon Think.
    [XSharp.Serialization.NotSerializable]
    private bool armMotionIntegrated;
    // NoClip has no terrain pushout. A reposition between updates already
    // supplies the final socket position even if the last target is stale.
    internal XSharp.Math.Fixed.Geometry.Vector ArmAttachmentOrigin =>
        armMotionIntegrated && !NoClip ? RequestedPhysicsOrigin : Origin;

    internal byte X3ArmGunPose => X3ContactShot?.Image ?? X3WalkOrDashGunImage ?? (WallSliding
        ? wallSlideFrameCounter switch { <= 5 => (byte)44, <= 11 => (byte)40, _ => (byte)41 }
        : Players.X3WeaponAnimation.GunPose(State, CurrentAnimation?.CurrentFrame ?? 0));
    internal Direction X3ArmFacing => X3ContactShot?.Facing ??
        (WallSliding && wallSlideFrameCounter > 5 ? Direction.Oposite() : Direction);

    internal byte X3BladeGunPose => X3HeldGunPose(drill: false);
    internal byte X3DrillGunPose
    {
        get
        {
            // $01:BED4 reads the last requested image, even on the update
            // that changes movement state. Only the drill remaps 45 and 46.
            if (UsesX3GroundPresentation && Shooting &&
                (MovementRequestPresentation?.Image ?? X3StandingShotPresentation?.Image ??
                 WallSlidePresentation?.Image) is byte pose)
                return pose is 45 or 46 ? (byte)(pose - 5) : pose;
            return X3HeldGunPose(drill: true);
        }
    }

    internal void RefreshX3DrillFiringTimer()
    {
        // The first successful sustain at $01:BEF5 follows the player's
        // normal timer decrement, before the next player update sees us.
        if (UsesX3GroundPresentation && Shooting && Engine.SelectedSpecialWeapon?.Id == BaseEngine.TornadoFangWeaponId)
            shotFrameCounter = 0;
    }

    private byte X3HeldGunPose(bool drill)
    {
        // Only the attached drill remaps the last two slide images ($01:BEC8).
        if (X3ContactShot is { } contact)
            return drill && contact.Image is 45 or 46 ? (byte)(contact.Image - 5) : contact.Image;

        // $3F:CE50/CE58/CE63 lack a socket in both weapon tables.
        // The ladder firing row itself uses image 74.
        if (PreLadderClimbing) return 67;
        if (TopLadderClimbing) return 72;
        if (TopLadderDescending) return 73;
        if (Physics is MegaManX3PhysicsProfile && Shooting && AirPresentation is { } air)
            return air.Image;
        return X3ArmGunPose;
    }

    internal byte FrostShieldGunPose(ref bool previousAirDash)
    {
        // X3 uses the recovery pose even on the tick which returns to $08.
        // Only the next airborne tick loses the arm ($08/02, image 27).
        bool horizontal = armorAirDashMotionPrepared && !armorAirDashEntryUpward;
        // Steering can leave X at zero vertical speed in GOING_UP for one tick.
        bool lostArm = previousAirDash && !horizontal && (Falling || GoingUp && Velocity.Y >= 0);
        previousAirDash = horizontal;
        if (TakingDamage) return 51;
        // $01:8C24 reads the vertical dash image, even though the generic
        // movement state projects the dash as FALL. Only image 22 has a gun.
        if (armorAirDashMotionPrepared && armorAirDashEntryUpward)
            return ArmorAirDash.UpwardGunImage;
        if (lostArm) return 27;
        // $01:BD43 uses the submitted image. A ground request retains
        // its outgoing socket even after the movement state has changed.
        if (!horizontal && UsesX3GroundPresentation && Shooting && X3ContactShot == null &&
            (X3LandingPresentation?.Image ?? MovementRequestPresentation?.Image ??
             X3StandingShotPresentation?.Image) is byte pose)
            return pose;
        if (!horizontal || Physics is MegaManX3PhysicsProfile && Engine.PlayerProfile.UsesLegacyVisualProjection)
            return X3HeldGunPose(drill: false);
        // Other profiles can equip X3 boots without using the X3 animation clock.
        var dash = ArmorAirDashState;
        if (dash.Phase == Players.ArmorAirDashPhase.Inactive || RecoveringAirDash && dash.Initialized)
            return 57;
        return dash.Timer switch { 15 => 57, 14 or 13 => 58, _ => 59 };
    }

    [XSharp.Serialization.NamedSnapshotOnly]
    private int bubbleRepeat;

    [XSharp.Serialization.NamedSnapshotOnly]
    private byte fireWaveRepeat = 4;

    private void UpdateChargedSpecialWeaponInput()
    {
        bool available = !Dying && !NoClip && !teleporting && MountedVehicle == null;
        bool canFire = available && !TakingDamage && !InputLocked && !spawning &&
            !PreLadderClimbing && !TopLadderClimbing && !TopLadderDescending;
        // $04:B753 acquires targets on held input. Releasing never emits another bomb.
        bool bomb = Engine.SelectedSpecialWeapon?.Id == BaseEngine.ParasiticBombWeaponId;
        if (bomb && canFire && PressingShot && NativeCharge.Snapshot is { Phase: not 0, PaletteLevel: 1 } &&
            Engine.PlayerArmorEquipment.Arms != null)
            Engine.BeginBombBatch(this);
        // $04:B7C5 tests the blink level before $04:AB61 samples held fire.
        // A release on this visit prevents rearming, but the drill still deploys.
        var selected = Engine.SelectedSpecialWeapon;
        // $08:C475 sees the mapped press before $BBD1 checks the held
        // word. A group may start on release. Even a partial allocation
        // sets +89/+7D before the charge clock can emit another weapon.
        bool silk = selected?.Id == BaseEngine.SilkShotWeaponId;
        bool hasGroup = silk && Engine.HasSilkShotGroup(this);
        bool formed = silk && !hasGroup && canFire && !PressedShot &&
            NativeCharge.Snapshot is { Phase: not 0, PaletteLevel: 1 } &&
            Engine.PlayerArmorEquipment.Arms != null && Engine.TryFormSilkShot(this);
        bool drill = selected?.Id == BaseEngine.TornadoFangWeaponId;
        bool nativeDrill = drill && UsesNativeX3SpecialCharge;
        if (drill && (nativeDrill ? Engine.HasChargedTornadoFang(this) : Engine.ActiveTornadoFangPose(this).HasValue))
        {
            // The player reads +$7D before $01:BF52 retires the drill.
            // The last cleanup visit has already dropped the firing pose.
            if (nativeDrill)
                AdvanceSpecialChargeClock(repeat: false, frozen: true, canFire: false);
            AdvanceWeaponFiringPoseClock();
            return;
        }
        if (drill && canFire && (nativeDrill || PressingShot) &&
            NativeCharge.Snapshot is { Phase: not 0, PaletteLevel: 1 } &&
            Engine.PlayerArmorEquipment.Arms != null && Engine.CanStartChargedTornadoFang(this))
        {
            // $04:B807 discards the vertical dash displacement even when
            // the following allocation at $04:B80C fails.
            if (armorAirDashMotionPrepared && armorAirDashEntryUpward)
            {
                ArmorAirDash.Cancel();
                armorAirDashMotionPrepared = false;
                commandDashActive = false;
                Velocity = new(PressingLeft ? -baseHSpeed : PressingRight ? baseHSpeed : 0, 0);
                AdvanceOriginalGunClock();
            }
            var charge = NativeCharge.Snapshot;
            bool gateBeforeCast = shootingCharged;
            bool deployed = Engine.TryFireSelectedWeapon(this, true);
            // Both allocation outcomes join $04:B821. Clear the stock and
            // blink, retaining +$57 and +$82 until the normal $04:AB61 pass.
            CancelBusterCharge();
            if (nativeDrill)
            {
                NativeCharge.Restore(new(charge.Counter, 0, 0, 0, charge.PaletteIndex));
                AdvanceSpecialChargeClock(repeat: false, frozen: gateBeforeCast, canFire: false);
            }
            if (deployed)
            {
                Shooting = true;
                shotFrameCounter = 0;
            }
            if (Standing || PreWalking) RefreshStandingShotAnimation(); else RefreshAnimation();
            AdvanceWeaponFiringPoseClock();
            return;
        }
        if (X1SpecialSelected)
        {
            bool rapid = selected?.Id == BaseEngine.FireWaveWeaponId && X1FireWaveControl.Repeat(
                ref fireWaveRepeat, PressingShot, Engine.FireWaveGroupActive(this), X1Charge.Snapshot.PaletteLevel);
            var x1 = X1Charge.StepSpecial(PressingShot || PressedShot, PressedShot || rapid, X1ChargeArms, canFire,
                !available || TakingDamage || InputLocked || spawning || CrossingBossDoor, X1ChargeVisible);
            RestoreX1BusterCharge(X1Charge.Snapshot);
            if (x1.StartSound) Engine.StartNativeChargeSound(OriginalGame.X1);
            if (x1.StopSound) Engine.StopNativeChargeSound(OriginalGame.X1);
            if (x1.WeaponRequest != 0)
            {
                // $81:9895..98A2 demotes a charged release before choosing
                // the weapon cost. The last palette tick still owns the slot.
                bool cloakedSting = selected?.Id == BaseEngine.ChameleonStingWeaponId &&
                    StingCloak is { Alive: true, MarkedToRemove: false };
                FireSpecialWithPose(x1.WeaponRequest == 4 && !cloakedSting);
            }
            AdvanceWeaponFiringPoseClock();
            return;
        }
        bool bubble = Engine.SelectedSpecialWeapon?.Id == BaseEngine.BubbleSplashWeaponId;
        bool shield = bubble && Engine.BubbleShieldActive(this);
        bool repeat = bubble && PressingShot && !shield && NativeCharge.Snapshot.PaletteLevel != 1 &&
            X2BubbleProgram.AdvanceRepeat(ref bubbleRepeat);
        // $08:BBD7 reads +7D before the outgoing aura's disposal pass.
        bool burnerHeld = Engine.SelectedSpecialWeapon?.Id == BaseEngine.SpeedBurnerWeaponId &&
            Engine.HasChargedSpeedBurner(this);
        // $04:AB6A samples +$7D before the weapon pass, including the
        // final cleanup of a charged Frost Shield or its detached ice.
        bool frost = selected?.Id == BaseEngine.FrostShieldWeaponId && UsesNativeX3SpecialCharge &&
            Engine.HasChargedFrostShield(this);
        bool blocked = burnerHeld || shield || frost || formed || (hasGroup && PressingShot);
        bool frozen = !available || (TakingDamage && !AdvancesX3RecoilCharge) || InputLocked || blocked;
        var result = AdvanceSpecialChargeClock(repeat, frozen, canFire && !blocked && !hasGroup);
        // Item Tracer and Giga Crush only act on the initial press. A
        // transferred charge must never fire a second tool on release.
        if (result.Shot is { } kind && !(drill && kind == PlayerWeaponKind.Charged) && (!bomb || PressedShot) &&
            (PressedShot || !Engine.CarriesX2ArmCharge(Engine.SelectedSpecialWeapon)))
        {
            // The charged Burner allocates its aura before $5C/$5E
            // takes control. +$50 and the outgoing row survive release.
            if (kind == PlayerWeaponKind.Charged && (bubble ||
                Physics is MegaManX2PhysicsProfile && selected?.Id == BaseEngine.SpeedBurnerWeaponId))
                Engine.TryFireSelectedWeapon(this, true);
            else
                FireSpecialWithPose(kind == PlayerWeaponKind.Charged);
        }
        AdvanceWeaponFiringPoseClock();
    }

    private SnesBusterChargeControl.Result AdvanceSpecialChargeClock(bool repeat, bool frozen, bool canFire)
    {
        byte previousPhase = NativeCharge.Snapshot.Phase;
        var result = NativeCharge.StepSpecial(PressingShot || PressedShot, PressedShot || repeat, frozen, canFire,
            Engine.PlayerArmorEquipment.Arms != null, unchecked((byte)Engine.FrameCounter));
        AdmitNativeChargeParticle(previousPhase);
        charging = NativeCharge.Charging;
        chargingFrameCounter = NativeCharge.Snapshot.Counter;
        if (result.StartSound) Engine.StartNativeChargeSound(NativeChargeGame);
        if (result.StopSound) Engine.StopNativeChargeSound(NativeChargeGame);
        return result;
    }

    // $08:98BA consumes +$87 bit 2 and selects $4F directly. A
    // previous shot can still own the timer while this row is active.
    private bool UsesX2DashRecoveryFallRow => Falling && !armorAirDashMotionPrepared &&
        Physics is MegaManX2PhysicsProfile && Engine.PlayerProfile.SourceGame == OriginalGame.X2 &&
        armorAirDashControl is { Active: false, Upward: false, Game: OriginalGame.X2 } &&
        Engine.SelectedSpecialWeapon?.SourceGame == OriginalGame.X2;

    private void FireSpecialWithPose(bool charged)
    {
        if (Engine.TryFireSelectedWeapon(this, charged))
        {
            if (UsesX2DashRecoveryFallRow && Engine.SelectedSpecialWeapon.UsesFiringPose)
                armorAirDashControl.Cancel();
            Shooting = Engine.SelectedSpecialWeapon.UsesFiringPose; shotFrameCounter = 0;
            if (OnLadderOnly)
            {
                Velocity = XSharp.Math.Fixed.Geometry.Vector.NULL_VECTOR;
                if (PressingLeft) Direction = Direction.LEFT;
                else if (PressingRight) Direction = Direction.RIGHT;
            }
            if (Standing || PreWalking) RefreshStandingShotAnimation(); else RefreshAnimation();
        }
    }
}
