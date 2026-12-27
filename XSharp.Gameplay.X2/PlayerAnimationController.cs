using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Gameplay.X2;

/// <summary>Optional animation simulation; the visual adapter and native workload scheduler remain separate.</summary>
public sealed class PlayerAnimationController : Entity, IPlayerUpdateObserver, IOriginalPlayerPoseSource
{
    private X2PlayerAnimationControl control = new();
    private PlayerState before;
    private Vector beforeOrigin;
    private FixedSingle beforeVelocityY;
    private bool previousFacingBlocked;
    public X2PlayerAnimationState OriginalState => control.State;
    public byte CachedFrame => control.CachedFrame;
    public bool TryGetPlayerPose(XSharp.Engine.Content.OriginalGame game, Player player, out byte pose)
    {
        pose = (byte) (control.State.FrameFlags & 127);
        return game == XSharp.Engine.Content.OriginalGame.X2;
    }
    public X2PlayerAnimationInput LastInput
    {
        get; private set;
    }
    public byte[] LastShotPoses { get; private set; } = [];
    public IReadOnlyList<X2SpriteTileTransfer> LastTransfers => control.LastTransfers;
    protected override Box GetHitbox()
    {
        return Box.EMPTY_BOX;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        CheckTouchingEntities = false;
    }
    public void BeforePlayerUpdate(Player player)
    {
        LastShotPoses = [];
        before = player.State;
        beforeOrigin = player.Origin;
        beforeVelocityY = player.Velocity.Y;
        previousFacingBlocked = FacingBlocked(player);
    }
    public void AfterPlayerMotion(Player player)
    {
        LastInput = MotionInput(player, before, beforeOrigin, beforeVelocityY, previousFacingBlocked);
        control.Step(LastInput);
    }
    internal static bool FacingBlocked(Player player) =>
        player.Direction == Direction.LEFT ? player.BlockedLeft : player.BlockedRight;

    internal static X2PlayerAnimationInput MotionInput(Player player, PlayerState before, Vector beforeOrigin,
        FixedSingle beforeVelocityY, bool previousFacingBlocked) =>
        new(before, player.State, beforeVelocityY, player.Velocity.Y, player.RequestedPhysicsOrigin != beforeOrigin,
            player.Landed, player.WallJumping, player.WallJumpAge, player.LadderMoving, player.PressingJump,
            !player.InputLocked && (player.Keys.HasFlag(Keys.LEFT) || player.Keys.HasFlag(Keys.RIGHT)), previousFacingBlocked, player.WalkingResumeUpdatesRemaining)
        {
            DashPressed = player.PressedDash
        };

    internal void QueueShot(byte poseIndex)
    {
        LastShotPoses = [.. LastShotPoses, poseIndex];
        control.QueueShot(poseIndex);
    }
    public void ImportInitialState(ReadOnlySpan<byte> memory)
    {
        control.ImportInitialState(memory);
    }
}
