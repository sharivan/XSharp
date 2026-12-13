using XSharp.Engine.Content;

namespace XSharp.Engine.Entities;

public partial class Player
{
    internal XSharp.Math.Fixed.Geometry.Vector SpecialWeaponGunOrigin=>FiringGunOrigin;
    // X3 $01:BF62 indexes the actual wall transition image before the sustained slide.
    internal byte TornadoFangGunPose => WallSliding
        ? wallSlideFrameCounter switch { <= 5 => (byte)44, <= 11 => (byte)40, _ => (byte)41 }
        : Players.X3WeaponAnimation.GunPose(State);
    internal Direction TornadoFangFacing => WallSliding && wallSlideFrameCounter > 5 ? Direction.Oposite() : Direction;

    private void UpdateChargedSpecialWeaponInput()
    {
        bool available = !Dying && !NoClip && !teleporting && MountedVehicle == null;
        bool canFire = available && !TakingDamage && !InputLocked && !spawning &&
            !PreLadderClimbing && !TopLadderClimbing && !TopLadderDescending;
        // $04:B7C5 runs before the normal charge tick, on the first held
        // input after phase 8. A deployed drill owns Shot until released.
        bool drill = Engine.SelectedSpecialWeapon?.Id == BaseEngine.TornadoFangWeaponId;
        if (drill && Engine.ActiveTornadoFang(this) != null)
        {
            AdvanceWeaponFiringPoseClock();
            return;
        }
        if (drill && canFire && PressingShot && NativeCharge.Snapshot.Phase >= 8 &&
            Engine.PlayerArmorEquipment.Arms != null && Engine.TryFireSelectedWeapon(this, true))
        {
            CancelBusterCharge();
            Shooting = true;
            shotFrameCounter = 0;
            if (Standing || PreWalking) RefreshStandingShotAnimation(); else RefreshAnimation();
            AdvanceWeaponFiringPoseClock();
            return;
        }
        var result = NativeCharge.StepSpecial(PressingShot || PressedShot, PressedShot,
            !available || TakingDamage || InputLocked, canFire, Engine.PlayerArmorEquipment.Arms != null, unchecked((byte)Engine.FrameCounter));
        charging = NativeCharge.Charging; chargingFrameCounter = NativeCharge.Snapshot.Counter;
        if (result.StartSound) Engine.StartNativeChargeSound(NativeChargeGame);
        if (result.StopSound) Engine.StopNativeChargeSound(NativeChargeGame);
        if (result.Shot is { } kind && !(drill && kind == PlayerWeaponKind.Charged) && Engine.TryFireSelectedWeapon(this, kind == PlayerWeaponKind.Charged))
        {
            Shooting = Engine.SelectedSpecialWeapon.UsesFiringPose; shotFrameCounter = 0;
            if (OnLadderOnly)
            {
                Velocity = XSharp.Math.Fixed.Geometry.Vector.NULL_VECTOR;
                if (PressingLeft) Direction = Direction.LEFT;
                else if (PressingRight) Direction = Direction.RIGHT;
            }
            if (Standing || PreWalking) RefreshStandingShotAnimation(); else RefreshAnimation();
        }
        AdvanceWeaponFiringPoseClock();
    }
}
