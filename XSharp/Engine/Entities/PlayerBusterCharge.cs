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
    internal bool HasX2ArmUpgrade => Engine.PlayerArmorEquipment.Arms?.Game == OriginalGame.X2;
    internal bool HasX3ArmUpgrade => Engine.PlayerArmorEquipment.Arms?.Game == OriginalGame.X3;
    internal bool HasNativeArmUpgrade => HasX2ArmUpgrade || HasX3ArmUpgrade;
    internal OriginalGame NativeChargeGame => Engine.SelectedSpecialWeapon?.ChargeGame ?? (HasX2ArmUpgrade ? OriginalGame.X2 : OriginalGame.X3);
    internal bool UsesNativeCharge => !UsesX1Charge && (Engine.SelectedSpecialWeapon?.ChargeGame != null || Engine.PlayerBuster is MegaManX3BusterProfile || HasNativeArmUpgrade);
    /// <summary>Raw X2/X3 charge clock for actors that sample the counter independently of input and charge phase.</summary>
    public byte? NativeWeaponChargeCounter => UsesNativeCharge ? NativeBusterChargeState.Counter : null;

    internal SnesBusterChargeControl.State NativeBusterChargeState => nativeChargeControl?.Snapshot ?? default;
    internal void RestoreNativeBusterCharge(SnesBusterChargeControl.State state)
    {
        NativeCharge.Restore(state);
        if (UsesNativeCharge)
        {
            charging = NativeCharge.Charging;
            chargingFrameCounter = state.Counter;
        }
    }

    private void UpdateNativeBusterInput()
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
        bool canFire = !TakingDamage && !InputLocked && !spawning && shots < Engine.PlayerBuster.MaximumShots &&
            Engine.CanEmitPlayerWeaponFamily(this, "buster") &&
            !PreLadderClimbing && !TopLadderClimbing && !TopLadderDescending;
        var result = NativeCharge.Step(PressingShot || PressedShot, PressedShot,
            shootingCharged || Engine.SaberWeaponsActive || TakingDamage || InputLocked, canFire, HasNativeArmUpgrade, NativeArmFiring.Active,
            unchecked((byte) Engine.FrameCounter),Engine.PlayerHasZSaber && Engine.SaberPrepared && Engine.SelectedSpecialWeapon==null);
        charging = NativeCharge.Charging;
        chargingFrameCounter = NativeCharge.Snapshot.Counter;
        if (result.StartSound)
            Engine.StartNativeChargeSound(NativeChargeGame);
        if (result.StopSound)
            Engine.StopNativeChargeSound(NativeChargeGame);
        if (result.StoredSound)
            Engine.PlayNativeSound(NativeChargeGame, 7, "Stored arm charge", "Player", channelIndex: 2);
        if(result.SaberRequest){BeginSaber();return;}
        if (result.ArmRequest != 0)
        {
            if (OnLadderOnly)
                EmitNativeArmShot(result.ArmRequest == 2, 84);
            else if (WallSliding)
            {
                // X2 $08:BD9A and X3 $04:ADEB classify wall states separately
                // from ground/air charge poses. Keep wall support and use the
                // wall firing request rather than entering the airborne script.
                Shooting = true;
                shotFrameCounter = 0;
                RefreshAnimation();
                EmitNativeArmShot(result.ArmRequest == 2, NativeArmGunImage.Value);
            }
            else
            {
                bool air = !(Landed || Standing || Walking || Dashing || PostDashing ||
                    AirDashing || RecoveringAirDash || nativeArmDashReleaseContext);
                NativeArmFiring.Begin(result.ArmRequest == 2, air,upwardDash:NativeFiringFromUpwardDash);
                armorAirDashControl?.Cancel();
                armorAirDashMotionPrepared = false;
            }
        }
        if (NativeArmFiring.Active)
            AdvanceNativeArmFiring();
        if (result.Shot is { } shot && CanAllocateBasicBuster)
        {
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
        if (Shooting && ++shotFrameCounter > Consts.SHOT_DURATION)
        {
            Shooting = false;
            RefreshAnimation();
        }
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
        {
            PaletteName = Engine.NormalPlayerPalette;
            ChargingEffect?.KillOnNextFrame();
            chargingEffect = null;
            return;
        }
        PaletteName = !NativeCharge.HighlightPalette ? Engine.NormalPlayerPalette :
            NativeCharge.PlayerPaletteLevel switch
            {
                3=>BaseEngine.SaberReadyPalette,
                4 => "chargeLevel4Palette",
                2 => "chargeLevel2Palette",
                _ => "chargeLevel1Palette"
            };
        if (state.Phase < 4 || state.Phase == 12)
        {
            ChargingEffect?.KillOnNextFrame();
            chargingEffect = null;
            return;
        }
        if (ChargingEffect == null)
            chargingEffect = Engine.StartChargingEffect(this);
        ChargingEffect?.UpdateNativePresentation();
    }
}
