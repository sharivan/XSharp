namespace XSharp.Engine.Entities;

/// <summary>The owner holds X's position while the player reads action input.</summary>
public interface ICaptureActionPolicy
{
    bool AllowsPlayerActions { get; }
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
        var pose = PressingJump ? PlayerState.JUMP :
            PressingDash ? PlayerState.DASH :
            left != right ? PlayerState.WALK :
            captureState is PlayerState.JUMP or PlayerState.GOING_UP or PlayerState.FALL or PlayerState.WALL_JUMP
                ? PlayerState.FALL : PlayerState.STAND;
        if (state != pose || stateDirection != Direction)
            SetState(pose, Direction, 0);
        Animating = captureAnimating;
    }
}
