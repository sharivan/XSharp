using XSharp.Serialization;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // The actor posts +$A3 after the player pass. Keep the outgoing image
    // until the next player update, even on a bite or a second grip.
    private enum CaptiveAction : byte { None, Hurt = 0x0E, Held = 0x16 }
    [NamedSnapshotOnly] private CaptiveAction pendingCaptiveAction;
    [NamedSnapshotOnly] private CaptiveAction captiveAction;
    [NamedSnapshotOnly] private byte captiveAge;

    public void RequestX2CapturePose(Entity owner, bool hurt = false)
    {
        if (owner == null || owner != CaptureOwner)
            return;
        pendingCaptiveAction = hurt ? CaptiveAction.Hurt : CaptiveAction.Held;
    }

    internal X1AirPose? X2CapturePresentation => captiveAction switch
    {
        // $08:A726 loads script $6D. $2F:A528 loops just the second record.
        CaptiveAction.Held => new X1AirPose((byte)(captiveAge <= 8 ? 0x33 : 0x34),
            (byte)(8 - ((captiveAge - 1) & 7)), "TakingDamage", captiveAge <= 8 ? 0 : 4),
        CaptiveAction.Hurt => RecoilCell(captiveAge),
        _ => null
    };

    private void AdvanceX2CapturePose()
    {
        if (pendingCaptiveAction != CaptiveAction.None)
        {
            captiveAction = pendingCaptiveAction;
            pendingCaptiveAction = CaptiveAction.None;
            captiveAge = 0;
        }
        if (captiveAction == CaptiveAction.None)
            return;

        if (captiveAction == CaptiveAction.Held && captiveAge == 16)
            captiveAge = 8;
        if (captiveAction != CaptiveAction.Hurt || captiveAge < RecoilTerminalAge)
            captiveAge++;

        // Keep the actor in charge of position. Do not apply a second
        // health change, knockback integration or a free movement update.
        if (X2CapturePresentation is { } pose && GetAnimation(PlayerState.TAKING_DAMAGE, false) is { } row)
        {
            CurrentAnimation = row;
            CurrentAnimation?.Start(pose.Index);
            Animating = false;
        }
    }
}
