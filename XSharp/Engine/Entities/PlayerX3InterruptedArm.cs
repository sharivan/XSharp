using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // X3 USA +$59. The request crosses one action boundary, including
    // the boundary between the two halves of a saved frame.
    [field: XSharp.Serialization.NotSerializable]
    internal byte PendingX3ArmRequest { get; private set; }
    // The charge clock sees the previous update's projectile gate. A request
    // accepted by this update's wall action consumes the shot input edge.
    [XSharp.Serialization.NotSerializable] private bool? x3ArmGateBeforeDispatch;

    internal bool UsesX3ArmInterruptions => Engine.PlayerProfile.SourceGame == OriginalGame.X3 &&
        Physics is MegaManX3PhysicsProfile && (PlayingX3Zero || HasX3ArmUpgrade) &&
        NativeChargeGame == OriginalGame.X3 && UsesNativeCharge && Engine.SelectedSpecialWeapon == null;

    internal void RestorePendingX3ArmRequest(byte request)
    {
        PendingX3ArmRequest = request;
        x3ArmGateBeforeDispatch = null;
    }

    // $04:9C31 / $04:9C51. Unlike an animation marker, an interrupted
    // shot is debited before a weapon slot is requested. For X, the first
    // tier always maps to $06. The second maps through $06:B332.
    // Zero uses that table for the first request and $08 for the second.
    private void QueueX3InterruptedArm()
    {
        if (NativeArmFiring.Emitted)
            return;
        bool second = NativeArmFiring.Second;
        var stock = NativeBusterChargeState;
        byte tier = second ? stock.SecondStored : stock.FirstStored;
        if (tier == 0)
            return;
        PendingX3ArmRequest = (PlayingX3Zero, second) switch
        {
            (false, false) => 6,
            (true, true) => 8,
            _ => tier == 1 ? (byte)2 : (byte)8
        };
        NativeCharge.ConsumeStored(second);
    }

    // $04:991D checks an edge before the held side fallback. The probe
    // can find a wall even when the preceding physics pass did not hit it.
    private bool TryInterruptX3ArmWithKick()
    {
        if (!PressedJump || !UsesX3ArmInterruptions || !HasWallJumpHeadroom())
            return false;
        Direction side = GetWallJumpDir();
        if (side == Direction.NONE || !IsDamageImmune && SolidWallJumpSide == Direction.NONE &&
            (side == Direction.LEFT ? TouchingLethalSpikeLeft || TouchingNonLethalSpikeLeft :
                TouchingLethalSpikeRight || TouchingNonLethalSpikeRight))
            return false;

        byte outgoing = NativeArmFiring.Image;
        byte outgoingTicks = NativeArmFiring.Snapshot.Remaining;
        QueueX3InterruptedArm();
        NativeArmFiring.Cancel();
        NativeArmFallRemainder = false;
        nativeArmMotionPrepared = true;
        nativeArmMotion = Vector.NULL_VECTOR;
        wallKickFromSlide = false;
        WallJumping = true;
        BreakArmorBootTerrain(side);
        // $04:A77D stores Y XOR $40 in +$4F. A second-shot debit
        // without a saved saber calls $AD88 -> $B6D6. The palette loader
        // returns Y=0 ($01:807D..80B7), even for a wall on the left.
        // The outgoing image still turns only on the next visit.
        bool resetsPalette = PendingX3ArmRequest is 2 or 8 && NativeBusterChargeState.SaberStored == 0;
        var retainedWall = resetsPalette ? Direction.RIGHT : side;
        WalkingResumeUpdatesRemaining = retainedWall == Direction.RIGHT ? 0x40 : 0;
        if (PendingX3ArmRequest == 0)
            Direction = side;
        baseHSpeed = HasWallDashImpulse ? Physics.DashSpeed : Physics.WalkingSpeed;
        jumping = true;
        jumpingFrames = wallJumpFrameCounter = 1;
        // $04:A77D requests $10/00 even when the pending shot has
        // already been debited. Preserve the interrupted arm cell
        // across the state change until $04:8876 selects the kick row.
        // The next preparation restores +$4F, which can differ from the
        // physical wall after $AD88. Keep that side for the impulse as well.
        SetState(PlayerState.WALL_JUMP, retainedWall, 0);
        x1RequestImage = outgoing;
        x2MovementRequestTicks = outgoingTicks;
        return true;
    }

    // $04:8992 / $04:8882 test the request before any new shot edge.
    // On slide entry the launcher runs even if control then requests fall.
    private void DispatchX3InterruptedArm()
    {
        x3ArmGateBeforeDispatch = null;
        if (PendingX3ArmRequest == 0 || Engine.Paused)
            return;
        byte request = PendingX3ArmRequest;
        PendingX3ArmRequest = 0;
        bool kick = WallJumpAge == 1;
        if ((!kick && !(WallSliding && wallSlideFrameCounter == 0)) || !UsesX3ArmInterruptions ||
            InputLocked || NoClip || TakingDamage || Dying || spawning || teleporting || CrossingBossDoor || MountedVehicle != null)
            return;
        x3ArmGateBeforeDispatch = shootingCharged;
        if (kick)
            Direction = WalkingResumeUpdatesRemaining == 0 ? Direction.LEFT : Direction.RIGHT;
        Direction facing = kick ? Direction : WallSlideDirection;
        byte image = kick ? (byte)0x2F : (byte)0x2C;
        // $04:A402 drops the request even when the allocator fails.
        // A pending Zero request already encodes its resolved size.
        // Both interrupted slots use the ordinary list at $04:A54A.
        if (!Engine.FireX3StoredArmShot(this, !PlayingX3Zero && request != 6, request == 2 ? (byte)1 : (byte)2, image, facing))
            return;
        Shooting = true;
        shotFrameCounter = 0;
        RefreshAnimation();
    }
}
