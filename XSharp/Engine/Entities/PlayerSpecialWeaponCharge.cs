using XSharp.Engine.Content;

namespace XSharp.Engine.Entities;

public partial class Player
{
    internal XSharp.Math.Fixed.Geometry.Vector SpecialWeaponGunOrigin=>FiringGunOrigin;
    private void UpdateChargedSpecialWeaponInput()
    {
        bool available = !Dying && !NoClip && !teleporting && MountedVehicle == null;
        bool canFire = available && !TakingDamage && !InputLocked && !spawning &&
            !PreLadderClimbing && !TopLadderClimbing && !TopLadderDescending;
        var result = NativeCharge.StepSpecial(PressingShot || PressedShot, PressedShot,
            !available || TakingDamage || InputLocked, canFire, Engine.PlayerArmorEquipment.Arms != null, unchecked((byte)Engine.FrameCounter));
        charging = NativeCharge.Charging; chargingFrameCounter = NativeCharge.Snapshot.Counter;
        if (result.StartSound) Engine.StartNativeChargeSound(NativeChargeGame);
        if (result.StopSound) Engine.StopNativeChargeSound(NativeChargeGame);
        if (result.Shot is { } kind && Engine.TryFireSelectedWeapon(this, kind == PlayerWeaponKind.Charged))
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
