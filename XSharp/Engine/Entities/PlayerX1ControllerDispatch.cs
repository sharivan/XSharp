namespace XSharp.Engine.Entities;

public partial class Player
{
    // X1 USA Rev 1 $81:9691 writes $10/00 and +$4F. $81:8725 binds
    // the kick row on the next visit. $81:874F loads $10/04 and its
    // eight-count impulse on underflow. $81:8806 exits before age clears.
    private bool UsesX1WallKickDispatch =>
        Physics is StrictMegaManXPhysicsProfile { UseOriginalWallJumpTiming: true };

    private bool X1WallKickRequest =>
        UsesX1WallKickDispatch && MovementState == PlayerState.WALL_JUMP && WallJumpAge == 1;

    private void RequestX1WallKick(Direction wall, bool enteringFall)
    {
        bool freshFall = enteringFall && Falling;
        SetState(PlayerState.WALL_JUMP, wall, 0);
        // USA $81:8542 loads the fall row before $81:856D tests Jump.
        // $81:9687 returns before $81:85F1 can spend its first tick.
        if (freshFall && X1WallKickRequest)
        {
            x1RequestImage = Shooting ? (byte)0x22 : (byte)0x19;
            x1MovementRequestTicks = 4;
        }
        // $81:8887..8892 (USA) commits the outgoing slide flip to +$69
        // and +$11 before testing Jump. Rev 1 $81:8725 restores +$4F
        // on the next visit. A direct fall kick keeps the old facing.
        if (X1WallKickRequest && wallKickFromSlide && Physics.UseOriginalWalkingResumeTiming)
            Direction = wallSlideFrameCounter < 5 ? wall : wall.Oposite();
    }

    internal byte? X1WallKickSubstate =>
        UsesX1WallKickDispatch && state == PlayerState.WALL_JUMP && Physics.WallJumpDuration == 13
            ? WallJumpAge switch
            {
                1 => 0,
                >= 2 and <= 5 => 2,
                >= 6 and <= 13 => 4,
                _ => null
            }
            : null;

    // Rev 1 $81:EAE3, $81:E725 and $84:A6C6 all call $84:9F8A.
    // Only the action changes to $18. Retain the movement and its script
    // separately from the caller that currently owns the suspension.
    [field: XSharp.Serialization.NamedSnapshotOnly]
    internal PlayerState? X1SavedController { get; private set; }

    private PlayerState MovementState => X1SavedController ?? (IsX1CapsuleAction(state) ? sceneControlPose : state);

    private static bool IsX1CapsuleAction(PlayerState action) => action is
        PlayerState.CAPSULE_WAIT_REQUEST or PlayerState.CAPSULE_AIR_WAIT or PlayerState.CAPSULE_WAIT or
        PlayerState.CAPSULE_CELEBRATION_REQUEST or PlayerState.CAPSULE_CELEBRATION;

    private static bool IsX1OwnedAction(PlayerState action) =>
        IsX1ActionHold(action) || IsX1CapsuleAction(action) || action == PlayerState.RIDE_ARMOR;

    // $84:9FE6 and $84:A01D replace +$02/03 after the player pass.
    // Keep the outgoing pose and its clock until the next dispatch.
    internal void SelectX1CapsuleAction(PlayerState action)
    {
        if (!UsesX1ActionHolds || !IsX1CapsuleAction(action) || IsX1ActionHold(state) ||
            MountedVehicle != null || Dying)
            return;
        if (!IsX1CapsuleAction(state))
            sceneControlPose = state;
        state = action;
    }

    internal void EndX1CapsuleAction()
    {
        if (IsX1CapsuleAction(state))
            state = sceneControlPose;
    }

    private static bool IsX1ActionHold(PlayerState action) =>
        action is PlayerState.HEART_HOLD or PlayerState.DOOR_HOLD or PlayerState.BOSS_HOLD;

    private void BeginX1ActionHold(PlayerState owner)
    {
        if (IsX1ActionHold(state))
            return;
        X1SavedController = state;
        state = owner;
    }

    private void RestoreX1Action()
    {
        // $84:9FB2 restores +$02 directly. SetState would restart the
        // movement script on the last frozen update.
        if (IsX1ActionHold(state) && X1SavedController is { } saved)
            state = saved;
        X1SavedController = null;
    }

    private void EndX1ActionHold(PlayerState owner)
    {
        if (state == owner)
            RestoreX1Action();
    }

    internal void BeginX1HeartHold() => BeginX1ActionHold(PlayerState.HEART_HOLD);
    internal void EndX1HeartHold() => EndX1ActionHold(PlayerState.HEART_HOLD);
    internal void EndX1DoorHold() => EndX1ActionHold(PlayerState.DOOR_HOLD);

    private bool UsesX1ActionHolds => Physics is StrictMegaManXPhysicsProfile &&
        Engine.CurrentGame == Content.OriginalGame.X1;

    [XSharp.Serialization.NamedSnapshotOnly] private bool x1DefeatWaitRequested;

    private bool X1DefeatLanding => UsesX1ActionHolds && Health > 0 && defeatControllerSpeed.HasValue &&
        state == PlayerState.LAND && Physics.UseOriginalLandingTiming && landingFramesRemaining > 0;

    internal void BeginX1BossHold()
    {
        if (!UsesX1ActionHolds || Health <= 0)
            return;
        // Rev 1 $84:A6C6 saves the action after the player pass. A
        // grounded landing runs $81:8609 once before $18 suspends it.
        // Its final visit requests idle before the $81:9540 firing tail.
        if (X1DefeatLanding)
        {
            if (--landingFramesRemaining == 0)
            {
                WalkingResumeUpdatesRemaining = 0;
                SetStandState(0, false);
            }
            else if (Shooting && ++shotFrameCounter > Consts.SHOT_DURATION)
                EndFiringPose();
        }
        BeginX1ActionHold(PlayerState.BOSS_HOLD);
    }

    internal void EndX1BossHold()
    {
        // $84:A762 restores the action, then $84:A76D requests $1E
        // after the player pass. The host releases before that pass.
        x1DefeatWaitRequested = state == PlayerState.BOSS_HOLD && defeatControllerSpeed.HasValue;
        EndX1ActionHold(PlayerState.BOSS_HOLD);
    }
}
