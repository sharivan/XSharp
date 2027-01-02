using XSharp.Engine.Content;
using XSharp.Engine.Players;

namespace XSharp.Engine.Entities;

public partial class Player
{
    internal bool BusterChargeSoundActive => charging || Engine.NativeHyperChargeSelected && HyperChargeActive;
    /// <summary>Maximum tier available to the equipped arms, not an intermediate
    /// charged shot. Presentation policies must not change native charge state.</summary>
    internal bool BusterChargeAtMaximum => X1SpecialSelected ? charging && X1BusterChargeState.PaletteLevel == 1 :
        Engine.SelectedSpecialWeapon?.ChargeGame != null ? charging && NativeBusterChargeState.Phase>=8 :
        Engine.NativeHyperChargeSelected ? HyperChargeActive :
        UsesX1Charge ? charging && X1BusterChargeState.PaletteLevel == (HasX1ArmUpgrade ? 1 : 2) :
        UsesNativeCharge ? charging && NativeBusterChargeState.Phase >= (HasNativeArmUpgrade ? 10 : 6) :
        charging && chargingFrameCounter >= Engine.PlayerBuster.FullChargeFrames;
    [XSharp.Serialization.NotSerializable]
    private SnesBusterChargeControl nativeChargeControl;
    private SnesBusterChargeControl NativeCharge => nativeChargeControl?.Game == NativeChargeGame ? nativeChargeControl :
        nativeChargeControl = NativeChargeGame == OriginalGame.X2 ? new X2BusterChargeControl() : new X3BusterChargeControl();
    internal bool HasX2ArmUpgrade => !PlayingX3Zero && Engine.PlayerArmorEquipment.Arms?.Game == OriginalGame.X2;
    internal bool HasX3ArmUpgrade => Engine.PlayerArmorEquipment.Arms?.Game == OriginalGame.X3;
    internal bool HasNativeArmUpgrade => PlayingX3Zero || HasX2ArmUpgrade || HasX3ArmUpgrade;
    // $08:9602 dispatches $08:BBD1 before shot admission, including
    // without the arms. Explicit timing overrides keep the elapsed clock.
    private bool UsesX2BaseCharge => Engine.SelectedSpecialWeapon == null &&
        Engine.PlayerArmorEquipment.Arms == null && Engine.PlayerBuster is MegaManX2BusterProfile
        { SourceGame: OriginalGame.X2, MinimumChargeFrames: 20, FullChargeFrames: 80 };

    internal OriginalGame NativeChargeGame => PlayingX3Zero ? OriginalGame.X3 : Engine.SelectedSpecialWeapon?.ChargeGame ??
        (HasX2ArmUpgrade || UsesX2BaseCharge ? OriginalGame.X2 : OriginalGame.X3);
    internal bool UsesNativeCharge => !UsesX1Charge && (Engine.SelectedSpecialWeapon?.ChargeGame != null ||
        Engine.PlayerBuster is MegaManX3BusterProfile || HasNativeArmUpgrade || UsesX2BaseCharge);
    /// <summary>Raw X2/X3 charge clock for actors that sample the counter independently of input and charge phase.</summary>
    public byte? NativeWeaponChargeCounter => UsesNativeCharge ? NativeBusterChargeState.Counter : null;

    /// <summary>Display level at player +$5B, sampled separately from the charge clock.</summary>
    public byte NativeBusterChargePaletteLevel => UsesNativeCharge ? NativeBusterChargeState.PaletteLevel : (byte)0;

    internal SnesBusterChargeControl.State NativeBusterChargeState => nativeChargeControl?.Snapshot ?? default;
    internal byte AppliedChargePalette => UsesX1Charge ? X1Charge.AppliedPaletteIndex : NativeCharge.AppliedPaletteIndex;
    internal void RestoreNativeBusterCharge(SnesBusterChargeControl.State state, byte? appliedPalette = null)
    {
        NativeCharge.Restore(state, appliedPalette);
        if (UsesNativeCharge)
        {
            charging = NativeCharge.Charging;
            chargingFrameCounter = state.Counter;
        }
    }

    // Both stored shots and Hyper Charge enter the same arm controller.
    // X2 $08:BD9A and X3 $04:ADEB classify the wall and the outgoing
    // dash before the movement update can finish its recovery.
    private void BeginNativeArmShot(bool second)
    {
        if (OnLadderOnly)
        {
            EmitNativeArmShot(second, 84);
            return;
        }
        // $08:BD9A classifies both $10 (kick) and $12 (slide) as wall
        // requests. Replacing the kick with the air shot would stop its
        // preparation clock while leaving the jump latch set.
        if (WallSliding || X2KickArmShot.HasValue)
        {
            Shooting = true;
            shotFrameCounter = 0;
            RefreshAnimation();
            EmitNativeArmShot(second, NativeArmGunImage.GetValueOrDefault());
            return;
        }

        bool air = !(Landed || Standing || Walking || Dashing || PostDashing ||
            AirDashing || RecoveringAirDash || nativeArmDashReleaseContext);
        NativeArmFiring.Begin(second, air, upwardDash: NativeFiringFromUpwardDash);
        armorAirDashControl?.Cancel();
        armorAirDashMotionPrepared = false;
    }

    private bool UsesNativeX3SpecialCharge => HasX3ArmUpgrade &&
        Engine.SelectedSpecialWeapon is { SourceGame: OriginalGame.X3, ChargeGame: OriginalGame.X3 };

    // $04:ABAA holds the charge while +$A3 requests $0E. Once the
    // request has been consumed, recoil no longer blocks the clock.
    private bool AdvancesX3RecoilCharge => TakingDamage && TakingDamageFrameCounter > 1 &&
        UsesX3RecoilClock && UsesNativeCharge && NativeChargeGame == OriginalGame.X3 &&
        (Engine.SelectedSpecialWeapon == null || UsesNativeX3SpecialCharge);

    // X2 dispatches $08:BC1F..BCA8 before consuming the hurt or held
    // action. The raw charge keeps ticking, including on the first $0E
    // visit. The capture still owns the pose, its +$50 timer and motion.
    private bool AdvancesX2RecoilCharge => TakingDamage && UsesX23RecoilClock && UsesX2CampaignBuster;

    private bool AdvancesX2CaptureCharge => IsCaptured && captiveAction != CaptiveAction.None && UsesX2CampaignBuster;

    private bool UsesX2CampaignBuster => UsesX2BaseCharge || UsesX2ArmInterruptions;

    // X3 $04:8207 advances charge before $04:8213 consumes the request
    // to leave $66. $04:82F4 restarts idle without admitting a pellet.
    internal void PrimeX3ApproachCharge()
    {
        if (PressingShot && !PlayingX3Zero && Engine.CurrentGame == OriginalGame.X3 &&
            Engine.PlayerProfile.SourceGame == OriginalGame.X3 && Physics is MegaManX3PhysicsProfile &&
            Engine.PlayerArmorEquipment.Arms == null && Engine.SelectedSpecialWeapon == null &&
            Engine.PlayerBuster is MegaManX3BusterProfile
                { SourceGame: OriginalGame.X3, MinimumChargeFrames: 20, FullChargeFrames: 80 } &&
            NativeBusterChargeState is { Phase: 0, FirstStored: 0, SecondStored: 0, SaberStored: 0 } &&
            !NativeArmFiring.Active)
            UpdateNativeBusterInput(allowShot: false);
    }

    // $08:9602 reaches $08:BBD1 on the stationary $22/02 visit.
    // READY queues X after that sample. Preserve its fire bit before
    // reading the first moving sample. Movie starts advance it directly.
    private bool HeldX2ArrivalCharge =>
        Engine.CurrentGame == OriginalGame.X2 && Engine.ReadyHUD is { Alive: true } &&
        Engine.CurrentLevelPackage?.NativeControllersEnabled == true && !Engine.Demo.ImportingReady &&
        Engine.PlayerProfile.SourceGame == OriginalGame.X2 && Engine.SelectedSpecialWeapon == null &&
        UsesNativeCharge && NativeChargeGame == OriginalGame.X2 && PressingShot;

    private void UpdateNativeBusterInput(bool allowShot = true)
    {
        // X3 US $04:AB4A returns for the entire $22 teleport, including
        // its landing animation. Holding fire starts charging after control resumes.
        if (spawning && NativeChargeGame == OriginalGame.X3)
            return;
        if (Engine.NativeHyperChargeSelected)
        {
            UpdateHyperChargeInput();
            return;
        }
        // $04:8207 dispatches charge before $04:8213 consumes the saved
        // action. $18 cannot start a shot. A released arm still consumes
        // its first stock ($04:ACF3/$04:AD60), preserving the second.
        bool restoring = Engine.ResumingX3Pickup && NativeChargeGame == OriginalGame.X3 ||
            x2ScannerHeldLastVisit && !x2ScannerHeldAtEntry && NativeChargeGame == OriginalGame.X2;
        bool recoil = AdvancesX3RecoilCharge || AdvancesX2RecoilCharge;
        bool held = AdvancesX2CaptureCharge;
        bool stored = NativeBusterChargeState.Phase is 8 or 10;
        bool canFire = allowShot && !held && !restoring && !TakingDamage && !InputLocked && !spawning &&
            shots < Engine.PlayerBuster.MaximumShots &&
            Engine.CanEmitPlayerWeaponFamily(this, "buster") &&
            !PreLadderClimbing && !TopLadderClimbing && !TopLadderDescending;
        byte previousPhase = NativeCharge.Snapshot.Phase;
        var previousArmGate = x2ArmGateBeforeDispatch ?? x3ArmGateBeforeDispatch;
        bool blocked = (previousArmGate ?? shootingCharged) || Engine.SaberWeaponsActive ||
            (TakingDamage && !recoil) || InputLocked;
        bool firing = NativeArmFiring.Active || previousArmGate.HasValue;
        byte clock = unchecked((byte) Engine.FrameCounter);
        var result = PlayingX3Zero
            ? NativeCharge.StepZero(PressingShot || PressedShot, PressedShot, blocked, canFire, firing, clock)
            : NativeCharge.Step(PressingShot || PressedShot, PressedShot, blocked, canFire, HasNativeArmUpgrade,
                firing, clock, Engine.PlayerHasZSaber && Engine.SaberPrepared && Engine.SelectedSpecialWeapon == null);
        AdmitNativeChargeParticle(previousPhase);
        // X2 $08:BCD8..BDC6 drops the first stock on a held release.
        // The second marker at +$8F survives even with no projectile.
        if ((restoring || recoil || held) && stored && result.StopSound)
            NativeCharge.ConsumeStored(second: false);
        charging = NativeCharge.Charging;
        chargingFrameCounter = NativeCharge.Snapshot.Counter;
        if (result.StartSound)
            Engine.StartNativeChargeSound(NativeChargeGame);
        if (result.StopSound)
            Engine.StopNativeChargeSound(NativeChargeGame);
        if (result.StoredSound)
            Engine.PlayNativeSound(NativeChargeGame, 7, "Stored arm charge", "Player", channelIndex: 2);
        if (held) return;
        if(result.SaberRequest){BeginSaber();return;}
        if (result.ArmRequest != 0)
            BeginNativeArmShot(result.ArmRequest == 2);
        if (NativeArmFiring.Active)
            AdvanceNativeArmFiring();
        if (result.Shot is { } shot && CanAllocateBasicBuster)
        {
            // A new gun request replaces the short recovery fall row. Drop
            // the finished dash context but keep both chip budget flags.
            if (UsesX3DashRecoveryFallRow)
                armorAirDashControl.Cancel();
            if (UsesX2BaseCharge)
                x2ArmorFollowers?.RequestFrame();
            Shooting = true;
            shotFrameCounter = 0;
            if (OnLadderOnly)
            {
                Velocity = XSharp.Math.Fixed.Geometry.Vector.NULL_VECTOR;
                if (PressingLeft)
                    Direction = Direction.LEFT;
                else if (PressingRight)
                    Direction = Direction.RIGHT;
                RefreshAnimation();
            }
            else if (Standing || PreWalking)
                RefreshStandingShotAnimation();
            else
                RefreshAnimation();
            if (shot == PlayerWeaponKind.Lemon)
                ShootLemon();
            else
            {
                shootingCharged = true;
                if (shot == PlayerWeaponKind.SemiCharged)
                    ShootSemiCharged();
                else
                    ShootCharged();
            }
        }
        // The X2 body controller still owns the firing row and its +$50
        // holds across landing, walking and jump requests.
        if (UsesX2CampaignBuster && !NativeArmFiringState.Active)
            AdvanceWeaponFiringPoseClock();
        else if (Shooting && !HoldX3FiringTimer() && ++shotFrameCounter > Consts.SHOT_DURATION)
        {
            Shooting = false;
            RefreshAnimation();
        }
    }

    private bool HoldX3FiringTimer()
    {
        if (Physics is not MegaManX3PhysicsProfile || NativeChargeGame != OriginalGame.X3 ||
            !PlayingX3Zero && Engine.PlayerProfile.SourceGame != OriginalGame.X3)
            return false;

        // These action requests bypass the +$50 decrements at $04:A61B
        // and $A5E0. Charge and palette still run on each visit.
        if (HoldX3GroundFiringTimer)
            return true;

        // Kick request ($A77D), impulse ($8896) and exit ($8926).
        if (WallJumping)
            return wallJumpFrameCounter is 1 or 6 || wallJumpFrameCounter == Physics.WallJumpDuration + 1;

        // Horizontal air dash ($8B18) and exit to fall ($8BB3). The
        // ordinary, moving recovery visits through $8BC7 still decrement.
        if (armorAirDashMotionPrepared)
            return ArmorAirDashState is { Game: OriginalGame.X3, Upward: false, Initialized: false };

        // Ground dash stop ($8A9E) and recovery to walk or idle ($8B60/$8B72).
        return PostDashing && dashFrameCounter == 0 || skipDashTransitionMotion;
    }

    // $04:84F5 consumes +$87 bit 2 and selects row $57 directly,
    // bypassing the ordinary choice of shooting row from +$6F.
    // A selected weapon still consumes this row. Image 27 has no
    // attachment point, even while the firing timer is active.
    private bool UsesX3DashRecoveryFallRow =>
        Falling && !armorAirDashMotionPrepared && Physics is MegaManX3PhysicsProfile &&
        armorAirDashControl is { Active: false, Upward: false, Game: OriginalGame.X3 } &&
        Engine.PlayerProfile.SourceGame == OriginalGame.X3 && NativeChargeGame == OriginalGame.X3;

    private void ApplyNativeChargePalette()
    {
        PaletteName = !NativeCharge.HighlightPalette ? Engine.NormalPlayerPalette :
            NativeCharge.PlayerPaletteLevel switch
            {
                3 => BaseEngine.SaberReadyPalette,
                4 => "chargeLevel4Palette",
                2 => "chargeLevel2Palette",
                _ => "chargeLevel1Palette"
            };
    }

    private void UpdateNativeChargeEffects()
    {
        if (Engine.NativeHyperChargeSelected)
        {
            UpdateHyperChargeEffects();
            return;
        }
        var state = NativeBusterChargeState;
        if (state.PaletteLevel == 0)
            PaletteName = Engine.NormalPlayerPalette;
        else
            ApplyNativeChargePalette();
        // X2 $08:BF56 can reset the blink on every weapon selection.
        // The particle at $2A:C185 still follows the held phase, not +$5B.
        if (state.Phase < 4 || state.Phase == 12 ||
            (state.PaletteLevel == 0 && NativeChargeGame != OriginalGame.X2 && !UsesX3ChargeSlots))
        {
            ChargingEffect?.KillOnNextFrame();
            chargingEffect = null;
            return;
        }
        // X2 and X3 make a single request for the bounded effect on entry to
        // phase four. Palette and presentation updates cannot retry it.
        if (ChargingEffect == null && !UsesX2ChargeSlots && !UsesX3ChargeSlots)
            chargingEffect = Engine.StartChargingEffect(this);
        ChargingEffect?.UpdateNativePresentation();
    }
}
