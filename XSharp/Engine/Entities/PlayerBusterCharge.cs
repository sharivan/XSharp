using XSharp.Engine.Content;
using XSharp.Engine.Players;

namespace XSharp.Engine.Entities;

public partial class Player
{
    [XSharp.Serialization.NotSerializable]
    private X3BusterChargeControl nativeX3BusterChargeControl;
    private X3BusterChargeControl NativeX3Charge => nativeX3BusterChargeControl ??= new();
    internal bool HasX3ArmUpgrade => Engine.PlayerArmorEquipment.Arms?.Game == OriginalGame.X3;
    internal bool UsesNativeX3Charge => Engine.PlayerBuster is MegaManX3BusterProfile || HasX3ArmUpgrade;
    internal X3BusterChargeControl.State NativeX3BusterChargeState => nativeX3BusterChargeControl?.Snapshot ?? default;
    internal void RestoreNativeX3BusterCharge(X3BusterChargeControl.State state)
    {
        NativeX3Charge.Restore(state);
        if (UsesNativeX3Charge)
        {
            charging = NativeX3Charge.Charging;
            chargingFrameCounter = state.Counter;
        }
    }

    private void UpdateNativeX3BusterInput()
    {
        bool canFire = !TakingDamage && !InputLocked && !spawning && shots < Engine.PlayerBuster.MaximumShots &&
            !PreLadderClimbing && !TopLadderClimbing && !TopLadderDescending;
        var result = NativeX3Charge.Step(PressingShot || PressedShot, PressedShot,
            shootingCharged || TakingDamage || InputLocked, canFire, HasX3ArmUpgrade, NativeX3ArmFiring.Active);
        charging = NativeX3Charge.Charging;
        chargingFrameCounter = NativeX3Charge.Snapshot.Counter;
        if (result.StartSound) Engine.StartNativeX3ChargeSound();
        if (result.StopSound) Engine.StopNativeX3ChargeSound();
        if (result.ArmRequest != 0)
        {
            if (OnLadderOnly) EmitNativeX3ArmShot(result.ArmRequest == 2, 84);
            else
            {
                bool air = !(Landed || Standing || Walking || Dashing || AirDashing || RecoveringAirDash);
                NativeX3ArmFiring.Begin(result.ArmRequest == 2, air);
                armorAirDashControl?.Cancel(); armorAirDashMotionPrepared = false;
            }
        }
        if (NativeX3ArmFiring.Active) AdvanceNativeX3ArmFiring();
        if (result.Shot is { } shot)
        {
            Shooting = true; shotFrameCounter = 0;
            if (OnLadderOnly)
            {
                Velocity = XSharp.Math.Fixed.Geometry.Vector.NULL_VECTOR;
                if (PressingLeft) Direction = Direction.LEFT;
                else if (PressingRight) Direction = Direction.RIGHT;
                RefreshAnimation();
            }
            else if (Standing || PreWalking) RefreshStandingShotAnimation();
            else RefreshAnimation();
            if (shot == PlayerWeaponKind.Lemon) ShootLemon();
            else
            {
                shootingCharged = true;
                if (shot == PlayerWeaponKind.SemiCharged) ShootSemiCharged();
                else ShootCharged();
            }
        }
        if (Shooting && ++shotFrameCounter > Consts.SHOT_DURATION)
        {
            Shooting = false; RefreshAnimation();
        }
    }

    private void UpdateNativeX3ChargeEffects()
    {
        var state = NativeX3BusterChargeState;
        if (state.PaletteLevel == 0)
        {
            PaletteName = Engine.NormalPlayerPalette;
            ChargingEffect?.KillOnNextFrame(); chargingEffect = null;
            return;
        }
        PaletteName = state.PaletteIndex == 0 ? Engine.NormalPlayerPalette :
            NativeX3Charge.EffectLevel == 2 ? "chargeLevel2Palette" : "chargeLevel1Palette";
        if (ChargingEffect == null) chargingEffect = Engine.StartChargingEffect(this);
        if (ChargingEffect != null) ChargingEffect.Level = NativeX3Charge.EffectLevel;
    }
}
