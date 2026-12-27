namespace XSharp.Engine.Entities;

public partial class Player
{
    [XSharp.Serialization.NamedSnapshotOnly] private X1AirPose? x2GroundRequest;

    // $08:975A starts a five-update controller. $2F:A5E9 is a separate
    // eight-tick cell, advanced only on the four moving updates. The
    // five-frame atlas supplies the age used to read the script clock.
    internal byte? X2PreWalkTicks =>
        Physics is MegaManX2PhysicsProfile { UseOriginalWalkingStartTiming: true } &&
        Engine.PlayerProfile.UsesLegacyVisualProjection && PreWalking && !Shooting &&
        !initializeWalkingAfterTransition && !IsCaptured && !EncounterHeld && !ScriptedWalking &&
        CurrentAnimationName == "PreWalking" && CurrentAnimation.CurrentFrame is >= 1 and <= 4 &&
        CurrentAnimation.SpriteSheet.GetFrameSequence("PreWalking") is { Count: 5 }
            ? (byte)(8 - CurrentAnimation.CurrentFrame) : null;

    private bool X2WalkingIdleRequest => Standing && x2GroundRequest is { Sequence: "Walking" or "ShootWalking" or "PreWalking" };

    internal X1AirPose? X2GroundRequestPresentation =>
        x2GroundRequest.HasValue && !IsCaptured && !EncounterHeld && !ScriptedWalking &&
        (X2WalkingIdleRequest || Walking && initializeWalkingAfterTransition ||
         Falling && initializeFallAfterTransition && x2GroundRequest is { Sequence: "PreWalking" } ||
         NormalJumping && jumping && !immediateWalkingJump && JumpScriptAge == 0 ||
         TopLadderDescending && topLadderDescentPhase == TopLadderDescentPhase.INITIALIZE)
            ? x2GroundRequest : null;

    private void CaptureX2GroundRequest(PlayerState next)
    {
        x2GroundRequest = null;
        if (Physics is not MegaManX2PhysicsProfile)
            return;

        // $08:9781, $978C, $9795, $979D and $97A6 all leave pre-walk
        // before $97AE can advance the script. Capture the actual atlas age
        // while the old row is still bound, including the end callback.
        if (next is (PlayerState.WALK or PlayerState.STAND or PlayerState.JUMP or PlayerState.FALL) &&
            !PressedShot && X2PreWalkTicks is byte ticks)
        {
            x2GroundRequest = new X1AirPose(81, ticks, "PreWalking", CurrentAnimation.CurrentFrame);
            return;
        }

        // $08:97F7 and $980C jump to $B9B4 before the walking script ticks.
        if (WalkingOnly && next == PlayerState.STAND && Physics.UseOriginalWalkingStopTiming &&
            WalkingPresentationIndex is int index)
        {
            x2GroundRequest = new X1AirPose((byte)((Shooting ? 13 : 3) + x1WalkGunFrame),
                x1WalkGunRemaining, Shooting ? "ShootWalking" : "Walking", index);
            return;
        }

        bool startPreWalk = next == PlayerState.PRE_WALK && Physics.UseOriginalWalkingStartTiming &&
            !Shooting && !PressedShot && !charging && !PressedJump && !PressedDash;
        if (!Standing || !(startPreWalk || next == PlayerState.JUMP && jumping && !immediateWalkingJump && JumpScriptAge == 0 ||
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
        // A pre-walk request falls through $08:970E to $9747. The idle
        // clock advances once, even if that selects a different blink cell.
        if (startPreWalk)
            frame = (frame + 1) % row.Count;
        int end = frame + 1;
        while (end < row.Count && ReferenceEquals(row[frame], row[end]))
            end++;
        x2GroundRequest = new X1AirPose(StandingAtlasImage(frame), (byte)(end - frame), "Stand", frame);
    }
}
