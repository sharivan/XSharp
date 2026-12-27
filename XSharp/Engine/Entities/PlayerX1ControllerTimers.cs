namespace XSharp.Engine.Entities;

public partial class Player
{
    internal readonly record struct X1ControllerTimers(int WalkingResume, int? ActionTimer, int? DashTimer, int? SlideTimer);

    // +$4F is a persistent counter. $81:834D decrements it in idle and
    // $81:9691 reuses it for the wall side. The other bytes are only
    // meaningful to an active controller. Never infer stale values.
    internal X1ControllerTimers? X1MovementClocks
    {
        get
        {
            if (Physics is not StrictMegaManXPhysicsProfile { UseOriginalWalkingResumeTiming: true } ||
                IsCaptured || EncounterHeld || ScriptedWalking || X1VictoryActive || MountedVehicle != null)
                return null;
            int? action = null, dash = null, slide = null;
            if (!Engine.AcquiringX1HeartTank)
            {
                // +$4E is independent of the image countdown at +$13.
                // $81:8D69 ticks four times before the climb animation.
                if (TopLadderClimbing && topLadderClimbPhase is not (TopLadderClimbPhase.NONE or TopLadderClimbPhase.INITIALIZE))
                    action = topLadderClimbMoveFrames;
                // $81:83A1 consumes five counts, the last one requests WALK.
                else if (PreWalking && !initializeWalkingAfterTransition && CurrentAnimationName == "PreWalking" &&
                    CurrentAnimation.CurrentFrame is >= 1 and <= 4)
                    action = 5 - CurrentAnimation.CurrentFrame;
                else if (Landing && Physics.UseOriginalLandingTiming && landingFramesRemaining is >= 1 and <= 3)
                    action = landingFramesRemaining;
                else if (PostDashing && Physics.UseOriginalDashStopTiming && dashFrameCounter is >= 1 and <= 7)
                    action = 8 - dashFrameCounter; // $81:89AA
                else if (WallJumping && Physics.UseOriginalWallJumpTiming && Physics.WallJumpDuration == 13)
                {
                    // $81:8725..874F prepares through zero. $81:8806
                    // decrements the impulse timer on the moving updates.
                    action = WallJumpAge switch
                    {
                        >= 2 and <= 5 => 5 - WallJumpAge,
                        >= 6 and <= 13 => 14 - WallJumpAge,
                        _ => null
                    };
                }

                // $81:8973 decrements +$52 after motion until underflow.
                if (Dashing && Physics.UseOriginalDashStopTiming && dashFrameCounter > 0 && dashFrameCounter < Physics.DashDuration)
                    dash = Physics.DashDuration - 1 - dashFrameCounter;
                // $81:88C6 consumes +$77 before the first sliding displacement.
                if (WallSliding && !WallJumping && Physics.UseOriginalWallSlideTiming && wallSlideFrameCounter > 0)
                    slide = System.Math.Max(0, 8 - wallSlideFrameCounter);
            }
            return new(WalkingResumeUpdatesRemaining, action, dash, slide);
        }
    }
}
