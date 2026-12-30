using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // $08:AE2B and $08:AF7D debit the stock at interruption. The wall
    // action spends +$59 on the following visit, even after a save/load.
    [field: XSharp.Serialization.NotSerializable]
    internal byte PendingX2ArmRequest { get; private set; }
    [XSharp.Serialization.NotSerializable] private bool? x2ArmGateBeforeDispatch;

    internal bool UsesX2ArmInterruptions => Physics is MegaManX2PhysicsProfile &&
        Engine.PlayerProfile.SourceGame == OriginalGame.X2 && HasX2ArmUpgrade &&
        NativeChargeGame == OriginalGame.X2 && UsesNativeCharge && Engine.SelectedSpecialWeapon == null;

    internal void RestorePendingX2ArmRequest(byte request)
    {
        PendingX2ArmRequest = request;
        x2ArmGateBeforeDispatch = null;
    }

    private void QueueX2InterruptedArm()
    {
        if (NativeArmFiring.Emitted) return;
        bool second = NativeArmFiring.Second;
        var stock = NativeBusterChargeState;
        if ((second ? stock.SecondStored : stock.FirstStored) == 0) return;
        // This conversion requests $08 even for a level-one first shot.
        PendingX2ArmRequest = second ? (byte)6 : (byte)8;
        NativeCharge.ConsumeStored(second);
    }

    private bool TryInterruptX2ArmWithKick()
    {
        // $08:AE25 and $08:AF77 test the new Jump edge before the
        // held-direction fallback. The wall probe needs no previous contact.
        if (!PressedJump || !UsesX2ArmInterruptions || !HasWallJumpHeadroom())
            return false;
        Direction side = GetWallJumpDir();
        if (side == Direction.NONE || !IsDamageImmune && SolidWallJumpSide == Direction.NONE &&
            (side == Direction.LEFT ? TouchingLethalSpikeLeft || TouchingNonLethalSpikeLeft :
                TouchingLethalSpikeRight || TouchingNonLethalSpikeRight))
            return false;

        // $08:ADF6/AF48 re-read steering before the kick request. The
        // request retains this speed without moving or applying gravity.
        Velocity = (ReadNativeArmSteering(), Velocity.Y);
        byte image = NativeArmFiring.Image;
        byte remaining = NativeArmFiring.Snapshot.Remaining;
        QueueX2InterruptedArm();
        NativeArmFiring.Cancel();
        NativeArmFallRemainder = false;
        nativeArmMotionPrepared = true;
        nativeArmMotion = Vector.NULL_VECTOR;
        wallKickFromSlide = false;
        BreakArmorBootTerrain(side);

        // Restoring the palette for an unspent second shot through
        // $08:BD51 and $01:8011 returns Y=0 before $08:BA47 inverts it.
        // A left probe then requests the same direction as a right probe.
        Direction retained = PendingX2ArmRequest == 6 ? Direction.RIGHT : side;
        WalkingResumeUpdatesRemaining = retained == Direction.RIGHT ? 0x40 : 0;
        WallJumping = jumping = true;
        jumpingFrames = wallJumpFrameCounter = 1;
        baseHSpeed = HasWallDashImpulse ? Physics.DashSpeed : Physics.WalkingSpeed;
        RequestX23WallKick(retained);
        x1RequestImage = image;
        x2MovementRequestTicks = remaining;
        return true;
    }

    private void DispatchX2InterruptedArm()
    {
        x2ArmGateBeforeDispatch = null;
        if (PendingX2ArmRequest == 0 || Engine.Paused) return;
        byte request = PendingX2ArmRequest;
        PendingX2ArmRequest = 0;
        bool kick = X2WallKickRequest;
        if ((!kick && !(WallSliding && wallSlideFrameCounter == 0)) || !UsesX2ArmInterruptions ||
            InputLocked || NoClip || TakingDamage || Dying || spawning || teleporting ||
            CrossingBossDoor || MountedVehicle != null)
            return;

        // $08:9ADA supplies pose 54 and $08:9BE3 supplies pose 48. Both
        // consume the request even when the cap or allocator rejects it.
        x2ArmGateBeforeDispatch = shootingCharged;
        Direction = stateDirection;
        if (shots >= Engine.PlayerBuster.MaximumShots ||
            !Engine.FireX2StoredArmShot(this, request == 6, 2, kick ? (byte)54 : (byte)48))
            return;
        Shooting = true;
        shotFrameCounter = 0;
        RefreshAnimation();
    }
}
