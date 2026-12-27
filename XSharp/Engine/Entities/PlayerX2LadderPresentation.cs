namespace XSharp.Engine.Entities;

public partial class Player
{
    // The accepted request survives a named snapshot at the controller boundary.
    // The air sample is local to a tick because the falling probe runs after motion.
    [XSharp.Serialization.NamedSnapshotOnly] private X1AirPose? x2LadderRequest;
    [XSharp.Serialization.NotSerializable] private X1AirPose? x2AirBeforeLadder;

    private bool UsesX2LadderPresentation =>
        Physics is MegaManX2PhysicsProfile { UseOriginalLadderTiming: true } &&
        Engine.PlayerProfile.UsesLegacyVisualProjection;

    internal X1AirPose? X2LadderRequestPresentation
    {
        get
        {
            if (x2LadderRequest is not { } pose || !UsesX2LadderPresentation ||
                IsCaptured || EncounterHeld || ScriptedWalking)
                return null;
            return pose.Sequence switch
            {
                "TopLadderClimbing" when Standing => pose,
                "LadderMoving" when Falling && initializeFallAfterTransition ||
                    TopLadderClimbing && topLadderClimbPhase == TopLadderClimbPhase.INITIALIZE => pose,
                _ when PreLadderClimbing && ladderMountPhase == LadderMountPhase.INITIALIZE => pose,
                _ => null
            };
        }
    }

    private void BeginX2LadderPresentation()
    {
        x2LadderRequest = null;
        x2AirBeforeLadder = (Falling || GoingUp || NormalJumping) && !WallJumping &&
            Keys.HasFlag(Keys.UP) && UsesX2LadderPresentation ? AirPresentation : null;
    }

    private void HoldX2LadderMountPose()
    {
        // $08:987E (rise) or $9962 (fall) -> $BAC0 requests $24/00
        // before the air script ticks. A jump released on this update
        // has already installed the first fall cell at $98C5.
        if (!UsesX2LadderPresentation)
            return;
        x2LadderRequest = releasedAscentThisStep && Falling
            ? new X1AirPose((byte)(Shooting ? 34 : 25), 4, Shooting ? "ShootGoingUp" : "GoingUp", 0)
            : x2AirBeforeLadder;
    }

    private void HoldX2MovingLadderPose()
    {
        // $08:B375 -> $BACB and $B37E -> $BA25 both return before
        // $B393 advances the ladder. Preserve the exact atlas index,
        // including the repeated cells on the way back through $2F:A482.
        if (!UsesX2LadderPresentation || CurrentAnimationName != "LadderMoving")
            return;
        int frame = CurrentAnimation.CurrentFrame;
        System.ReadOnlySpan<byte> ends = [8, 11, 14, 22, 25, 28];
        System.ReadOnlySpan<byte> images = [71, 70, 69, 68, 69, 70];
        for (int i = 0; i < ends.Length; i++)
        {
            if ((uint)frame >= ends[i])
                continue;
            x2LadderRequest = new X1AirPose(images[i], (byte)(ends[i] - frame), "LadderMoving", frame);
            return;
        }
    }

    private void HoldX2TopLadderPose()
    {
        if (!Standing || !UsesX2LadderPresentation)
            return;
        // $08:B2AE tests the marker at $2F:A472 and jumps to $B9B4.
        // The stand script begins on the next dispatch.
        x2LadderRequest = new X1AirPose(73, 255, "TopLadderClimbing", 7);
        CurrentAnimation?.Stop();
    }

    // Most ladder cells advance with the atlas. X2 $08:B274 counts
    // the mount independently, then observes the script's $FF end
    // marker on the next update. Both top rows have the same marker.
    internal int? X2LadderClockOverride
    {
        get
        {
            if (!OnLadder || !UsesX2LadderPresentation)
                return null;
            return CurrentAnimationName switch
            {
                "PreLadderClimbing" when ladderMountPhase == LadderMountPhase.ANIMATING => ladderMountFrames,
                "PreLadderClimbing" when ladderMountPhase is LadderMountPhase.FINISH or LadderMountPhase.INITIALIZE_LADDER => 255,
                "TopLadderClimbing" when topLadderClimbPhase == TopLadderClimbPhase.FINISH => 255,
                "TopLadderDescending" when topLadderDescentPhase == TopLadderDescentPhase.FINISH => 255,
                _ => null
            };
        }
    }
}
