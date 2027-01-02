namespace XSharp.Engine.Entities;

/// <summary>The owner holds X's position while the player reads action input.</summary>
public interface ICaptureActionPolicy
{
    bool AllowsPlayerActions { get; }
    bool Suspended => false;
    /// <summary>Optional attacker whose pending recoil ends this hold on the next player visit.</summary>
    Entity RecoilSource => null;
}

// $83:A94F accepts the collision before the room releases X's controls.
// Only a projectile belonging to that room can share the hold.
internal interface IX1EncounterCapture
{
    Entity SealingRoom { get; }
    bool ForcesFall { get; }
    bool OnFloor { get; }
}

public partial class Player
{
    // Hidden captures (including Gulpfer) keep their existing internal shot
    // receiver. They cannot start independent world weapons through this gate.
    public bool CaptureBlocksWeaponInput => IsCaptured && (!captureAllowWeapons || captureHidden ||
        CaptureOwner is not ICaptureActionPolicy { AllowsPlayerActions: true });

    // $87:C6B1 and $83:AB38 write position after the player's own dispatch.
    // The former also samples fresh facing. Neither writes a player hurt
    // action. Keep requests visible at the held position without integrating
    // walking, jumping or dash speed a second time.
    private void UpdateCapturedActions()
    {
        if (InputLocked) return;
        bool left = Keys.HasLeft(), right = Keys.HasRight();
        if (left != right) Direction = left ? Direction.LEFT : Direction.RIGHT;
        var pose = CaptureOwner switch
        {
            ICaptureActionPolicy { Suspended: true } => PlayerState.FALL,
            IX1EncounterCapture { ForcesFall: true } glue => GluePose(glue.OnFloor, left != right),
            _ => PressingJump ? PlayerState.JUMP :
                PressingDash ? PlayerState.DASH :
                left != right ? PlayerState.WALK :
                captureState is PlayerState.JUMP or PlayerState.GOING_UP or PlayerState.FALL or PlayerState.WALL_JUMP
                    ? PlayerState.FALL : PlayerState.STAND
        };
        if (state != pose || stateDirection != Direction)
            SetState(pose, Direction, 0);
        Animating = captureAnimating;
    }

    // $83:AB38 places X before the terrain pass. A new jump request
    // survives one visit. The attachment bit switches it to fall, then
    // support selects landing or walking. Holding jump is not a new edge.
    private PlayerState GluePose(bool supported, bool moving)
    {
        if (state is PlayerState.JUMP or PlayerState.GOING_UP)
            return PlayerState.FALL;
        if (PressingJump && !WasPressingJump)
            return PlayerState.JUMP;
        if (!supported)
            return PlayerState.FALL;
        if (moving)
            return PlayerState.WALK;
        if (state == PlayerState.FALL)
        {
            landingFramesRemaining = Physics.LandingDuration;
            return PlayerState.LAND;
        }
        if (state == PlayerState.LAND && --landingFramesRemaining > 1)
            return PlayerState.LAND;
        return PressingDash ? PlayerState.DASH : PlayerState.STAND;
    }
}
