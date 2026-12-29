namespace XSharp.Engine.Entities;

/// <summary>The owner holds X's position while the player reads action input.</summary>
public interface ICaptureActionPolicy
{
    bool AllowsPlayerActions { get; }
}

// $83:A94F accepts the collision before the room releases X's controls.
// Only a projectile belonging to that room can share the hold.
internal interface IX1EncounterCapture
{
    Entity SealingRoom { get; }
    bool ForcesFall { get; }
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
        // Attachment runs after X. A fresh jump reaches the normal
        // request pose. The preceding attachment bit forces the next
        // dispatch to fall while leaving steering and firing available.
        bool falling = CaptureOwner is IX1EncounterCapture { ForcesFall: true } &&
            state is PlayerState.JUMP or PlayerState.GOING_UP or PlayerState.FALL;
        var pose = falling ? PlayerState.FALL :
            PressingJump ? PlayerState.JUMP :
            PressingDash ? PlayerState.DASH :
            left != right ? PlayerState.WALK :
            captureState is PlayerState.JUMP or PlayerState.GOING_UP or PlayerState.FALL or PlayerState.WALL_JUMP
                ? PlayerState.FALL : PlayerState.STAND;
        if (state != pose || stateDirection != Direction)
            SetState(pose, Direction, 0);
        Animating = captureAnimating;
    }
}
