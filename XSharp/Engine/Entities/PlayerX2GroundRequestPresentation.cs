namespace XSharp.Engine.Entities;

public partial class Player
{
    [XSharp.Serialization.NamedSnapshotOnly] private X1AirPose? x2GroundRequest;

    private bool X2WalkingIdleRequest => Standing && x2GroundRequest is { Sequence: "Walking" or "ShootWalking" };

    internal X1AirPose? X2GroundRequestPresentation =>
        x2GroundRequest.HasValue && !IsCaptured && !EncounterHeld && !ScriptedWalking &&
        (X2WalkingIdleRequest || NormalJumping && jumping && !immediateWalkingJump && JumpScriptAge == 0 ||
         TopLadderDescending && topLadderDescentPhase == TopLadderDescentPhase.INITIALIZE)
            ? x2GroundRequest : null;

    private void CaptureX2GroundRequest(PlayerState next)
    {
        x2GroundRequest = null;
        if (Physics is not MegaManX2PhysicsProfile)
            return;

        // $08:97F7 and $980C jump to $B9B4 before the walking script ticks.
        if (WalkingOnly && next == PlayerState.STAND && Physics.UseOriginalWalkingStopTiming &&
            WalkingPresentationIndex is int index)
        {
            x2GroundRequest = new X1AirPose((byte)((Shooting ? 13 : 3) + x1WalkGunFrame),
                x1WalkGunRemaining, Shooting ? "ShootWalking" : "Walking", index);
            return;
        }

        if (!Standing || !(next == PlayerState.JUMP && jumping && !immediateWalkingJump && JumpScriptAge == 0 ||
            next == PlayerState.TOP_LADDER_DESCEND && Physics.UseOriginalLadderTiming))
            return;

        // $08:96F8 -> $B9C8 and $972D -> $BAD2 both leave the outgoing
        // idle row untouched. Read its exact frame before SetState swaps it.
        if (X2StandingBusterPresentation is { } shot)
        {
            x2GroundRequest = new X1AirPose(shot.Image, shot.Ticks, shot.Sequence, CurrentAnimation.CurrentFrame);
            return;
        }
        if (CurrentAnimationName != "Stand" ||
            CurrentAnimation.SpriteSheet.GetFrameSequence("Stand") is not { Count: 172 } row)
            return;
        int frame = CurrentAnimation.CurrentFrame;
        if ((uint)frame >= row.Count)
            return;
        int end = frame + 1;
        while (end < row.Count && ReferenceEquals(row[frame], row[end]))
            end++;
        x2GroundRequest = new X1AirPose(StandingAtlasImage(frame), (byte)(end - frame), "Stand", frame);
    }
}
