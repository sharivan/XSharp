using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    [XSharp.Serialization.NotSerializable] private X3ArmFiringControl nativeX3ArmFiring;
    [XSharp.Serialization.NotSerializable] private bool nativeArmMotionPrepared;
    [XSharp.Serialization.NotSerializable] private Vector nativeArmMotion;
    private X3ArmFiringControl NativeX3ArmFiring => nativeX3ArmFiring ??= new();
    internal X3ArmFiringControl.State NativeX3ArmFiringState => nativeX3ArmFiring?.Snapshot ?? default;
    internal byte? NativeX3ArmGunImage => nativeX3ArmFiring?.Active == true ? nativeX3ArmFiring.Image : null;
    internal void RestoreNativeX3ArmFiring(X3ArmFiringControl.State state)
    { NativeX3ArmFiring.Restore(state); nativeArmMotionPrepared = false; }

    private bool UpdateNativeX3ArmFiringControl()
    {
        if (nativeX3ArmFiring?.Active != true) return false;
        if (!HasX3ArmUpgrade || NoClip || TakingDamage || Dying || spawning || teleporting || CrossingBossDoor || MountedVehicle != null)
        { nativeX3ArmFiring.Cancel(); return false; }
        if (Engine.Paused) return false;
        UpdateNativeX3BusterInput(); UpdateNativeX3ChargeEffects();
        if (PressedStart) Engine.PauseGame();
        return true;
    }

    private void AdvanceNativeX3ArmFiring()
    {
        var action = NativeX3ArmFiring.Step(!InputLocked && PressedShot, !InputLocked && PressedJump, Landed, Engine.CanAllocateX3ArmPart(this));
        if (action.Emit != 0) EmitNativeX3ArmShot(action.Emit == 2, NativeX3ArmFiring.Image);
        if (action.JumpImpulse)
        {
            Velocity = (Velocity.X, FixedSingle.FromSubpixels(-0x553)); jumping = false; WallJumping = false;
            baseHSpeed = FixedSingle.FromSubpixels(0x178);
            Engine.TryPlayPlayerJumpSound(false);
        }
        else if (action.ClearVertical)
        { Velocity = Velocity.XVector; baseHSpeed = FixedSingle.FromSubpixels(0x178); }
        nativeArmMotionPrepared = true;
        if (action.DeferredMotion)
        {
            nativeArmMotion = Vector.NULL_VECTOR;
            SetState(NativeX3ArmFiring.Air ? PlayerState.FALL : PlayerState.STAND, Direction, -1);
            return;
        }
        if (action.Finished)
        {
            nativeArmMotion = Vector.NULL_VECTOR;
            SetState(Landed ? PlayerState.STAND : PlayerState.FALL, Direction, 0);
            return;
        }
        Shooting = true;
        if (!NativeX3ArmFiring.Air)
        { Velocity = nativeArmMotion = Vector.NULL_VECTOR; SetState(PlayerState.STAND, Direction, -1); }
        else
        {
            if (!PressingJump && Velocity.Y < 0) Velocity = Velocity.XVector;
            // $04:AFA6 reads horizontal input and reapplies the retained +5C speed
            // after $04:98EE clears VX. The jump/support-loss helper $04:986B
            // separately resets +5C to $0178 through $04:B905.
            FixedSingle horizontal = 0;
            if (!InputLocked)
            {
                if (PressingLeft) { horizontal = -baseHSpeed; Direction = Direction.LEFT; }
                else if (PressingRight) { horizontal = baseHSpeed; Direction = Direction.RIGHT; }
            }
            var step = XSharp.Physics.VerticalPhysics.Step(Velocity.Y, Underwater ? Physics.WaterGravity : Physics.Gravity,
                Underwater ? Physics.WaterMaximumFallSpeed : Physics.MaximumFallSpeed, false, BlockedUp);
            Velocity = (horizontal, step.Velocity); nativeArmMotion = Velocity;
            SetState(PlayerState.FALL, Direction, -1);
        }
    }

    private void EmitNativeX3ArmShot(bool second, byte image)
    {
        byte level = second ? NativeX3BusterChargeState.SecondStored : NativeX3BusterChargeState.FirstStored;
        if (level == 0) return;
        if (Engine.FireX3StoredArmShot(this, second, level, image)) NativeX3Charge.ConsumeStored(second);
    }

    // Called before changing equipment, while the old charge/audio policy is still selected.
    internal void OnArmorEquipmentChanging() => CancelBusterCharge();
}
