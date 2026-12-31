using XSharp.Math.Fixed;
using XSharp.Serialization;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // The actor posts +$A3 after the player pass. Keep the outgoing image
    // until the next player update, even on a bite or a second grip.
    private enum CaptiveAction : byte { None, Fall = 0x08, Hurt = 0x0E, Held = 0x16 }
    [NamedSnapshotOnly] private CaptiveAction pendingCaptiveAction;
    [NamedSnapshotOnly] private CaptiveAction captiveAction;
    [NamedSnapshotOnly] private byte captiveAge;

    public void RequestX2CapturePose(Entity owner, bool hurt = false)
    {
        if (owner == null || owner != CaptureOwner)
            return;
        pendingCaptiveAction = hurt ? CaptiveAction.Hurt : CaptiveAction.Held;
    }

    // $08:9A70 advances recoil under gravity even when $08:D0DE has
    // just corrected integer Y at the ceiling. The rise action is the
    // one that consumes the head bit and requests a fall.
    private bool X2CeilingRecoil => TakingDamage && Physics is MegaManX2PhysicsProfile && UsesX23RecoilClock;

    // The last $8E posted by a captor starts ordinary recoil on the
    // next player visit. HP has already been debited by the impact.
    public bool ReleaseX2CaptureIntoRecoil(Entity owner)
    {
        if (owner == null || owner != CaptureOwner || Dying || Health <= 0)
            return false;
        ReleaseCaptureCore(false);
        pendingX3ProjectileRecoil = Direction;
        return true;
    }

    // X3 $04:D034 posts $96. On the next player visit $04:9353
    // selects $7B at $3F:CF1C, the same two held cells as X2.
    public void RequestX3CapturePose(Entity owner) => RequestX3CapturePose(owner, hurt: false);

    // $04:CD74 can replace $96 with $8E after contact or a squeeze.
    public void RequestX3CapturePose(Entity owner, bool hurt)
    {
        if (owner != null && owner == CaptureOwner)
            pendingCaptiveAction = hurt ? CaptiveAction.Hurt : CaptiveAction.Held;
    }

    // $32:F577 requests $08 as the hidden carrier takes over. The
    // carrier still owns integer position until it releases X at the wall.
    public void RequestX3CapturedFall(Entity owner)
    {
        if (owner != null && owner == CaptureOwner)
            pendingCaptiveAction = CaptiveAction.Fall;
    }

    internal X1AirPose? X2CapturePresentation => captiveAction switch
    {
        // $08:A726 loads script $6D. $2F:A528 loops just the second record.
        CaptiveAction.Held => new X1AirPose((byte)(captiveAge <= 8 ? 0x33 : 0x34),
            (byte)(8 - ((captiveAge - 1) & 7)), "TakingDamage", captiveAge <= 8 ? 0 : 4),
        CaptiveAction.Hurt => RecoilCell(captiveAge),
        CaptiveAction.Fall when captiveAge <= 4 => new X1AirPose(0x19, (byte)(5 - captiveAge), "GoingUp", 0),
        CaptiveAction.Fall when captiveAge <= 8 => new X1AirPose(0x1A, (byte)(9 - captiveAge), "Falling", 0),
        CaptiveAction.Fall => new X1AirPose(0x1B, (byte)(13 - captiveAge), "Falling", 4),
        _ => null
    };

    private void AdvanceX2CapturePose()
    {
        if (pendingCaptiveAction != CaptiveAction.None)
        {
            captiveAction = pendingCaptiveAction;
            pendingCaptiveAction = CaptiveAction.None;
            captiveAge = 0;
            if (captiveAction == CaptiveAction.Fall)
            {
                // An explicit $08 starts from rest and runs gravity and
                // the first pose tick immediately. Recoil expiry starts later.
                captureControllerSpeed = (0, 0);
                captiveAge = 1;
            }
        }
        if (captiveAction == CaptiveAction.None)
            return;

        if (captiveAction == CaptiveAction.Held && captiveAge == 16)
            captiveAge = 8;
        if (captiveAction == CaptiveAction.Hurt && captiveAge == RecoilTerminalAge)
        {
            // The short body-armor row finishes before the next $16.
            captiveAction = CaptiveAction.Fall;
            captiveAge = 0;
        }
        if (captiveAction == CaptiveAction.Fall && Engine.CurrentGame == Content.OriginalGame.X3)
        {
            // The carrier can pin the integer position past both lead-in
            // frames. The player keeps running the four-tick $1B loop.
            if (captiveAge == 12) captiveAge = 8;
            captiveAge++;
        }
        else if (captiveAction != CaptiveAction.Fall || captiveAge < 8)
            captiveAge++;

        if (captiveAction is CaptiveAction.Hurt or CaptiveAction.Fall)
            AdvanceCaptiveRecoil();

        var state = captiveAction != CaptiveAction.Fall ? PlayerState.TAKING_DAMAGE
            : captiveAge <= 4 ? PlayerState.GOING_UP : PlayerState.FALL;
        if (X2CapturePresentation is { } pose && GetAnimation(state, false) is { } row)
        {
            CurrentAnimation = row;
            CurrentAnimation?.Start(pose.Index);
            Animating = false;
        }
    }

    private void AdvanceCaptiveRecoil()
    {
        // $08:9A70 still runs inside the jaws. The owner's later $03:C0A9
        // writes only integer X/Y. Keep both fractional bytes and the
        // controller speed through subsequent flips and the $16 request.
        if (captiveAge == 1)
        {
            if (captiveAction == CaptiveAction.Hurt)
                captureControllerSpeed = (Direction == Direction.RIGHT ? Physics.RecoilSpeedX : -Physics.RecoilSpeedX,
                    UsesBodyRecoil ? Physics.RecoilSpeedY / 2 : Physics.RecoilSpeedY);
            return;
        }

        var speed = captureControllerSpeed ?? captureVelocity;
        var horizontal = speed.X;
        if (captiveAction == CaptiveAction.Fall)
        {
            horizontal = PressingLeft ? -Physics.WalkingSpeed : PressingRight ? Physics.WalkingSpeed : 0;
            if (horizontal != 0)
                Direction = horizontal > 0 ? Direction.RIGHT : Direction.LEFT;
        }
        captureControllerSpeed = (horizontal, FixedSingle.Min(speed.Y + Physics.Gravity, Physics.MaximumFallSpeed));
        Origin += captureControllerSpeed.Value;
    }
}
