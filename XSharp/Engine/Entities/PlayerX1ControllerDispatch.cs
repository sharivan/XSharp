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

    private void RequestX1WallKick(Direction wall)
    {
        SetState(PlayerState.WALL_JUMP, wall, 0);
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

    // $81:EAE3 calls $84:9F8A after the player pass. Only the action
    // changes to $18. The saved movement at +$6A still owns its substate,
    // velocity, facing, script and clocks throughout the suspension.
    [field: XSharp.Serialization.NamedSnapshotOnly]
    internal PlayerState? X1SavedController { get; private set; }

    private PlayerState MovementState => X1SavedController ?? state;

    internal void BeginX1HeartHold()
    {
        if (state == PlayerState.HEART_HOLD)
            return;
        X1SavedController = state;
        state = PlayerState.HEART_HOLD;
    }

    internal void EndX1HeartHold()
    {
        // $84:9FB2 restores +$02 directly. Calling SetState would start
        // a new movement script on the last frozen update.
        if (state == PlayerState.HEART_HOLD && X1SavedController is { } saved)
            state = saved;
        X1SavedController = null;
    }
}
