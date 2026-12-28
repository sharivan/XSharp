namespace XSharp.Engine.Entities;

public partial class Player
{
    // Animation may be stopped for one completed dispatch. Keep that resume
    // decision through named saves without changing the legacy member layout.
    [XSharp.Serialization.NamedSnapshotOnly] private bool x2StandCellHeld;

    private bool X2StandingBuster =>
        Standing && Shooting && Physics is MegaManX2PhysicsProfile &&
        Engine.PlayerProfile.UsesLegacyVisualProjection &&
        Engine.PlayerBuster is Players.MegaManX2BusterProfile &&
        !IsCaptured && !EncounterHeld && !ScriptedWalking && CurrentAnimationName == "Shooting" &&
        // Ordinary shots below the double-charge threshold still use
        // this row with the X2 arm parts. The double shot has its own script.
        !NativeArmFiringState.Active &&
        (Engine.SelectedSpecialWeapon == null ? !HasNativeArmUpgrade || UsesX2ArmInterruptions :
            // Strike Chain also returns to $2F:A540 after retraction.
            Engine.SelectedSpecialWeapon.Id == BaseEngine.StrikeChainWeaponId && !Engine.HasPlayerFiringPoseSource(this));

    private void BeginX2StandingPresentation()
    {
        bool resume = x2StandCellHeld;
        bool slideEntry = X2SlideIdleRequest;
        bool enteringIdle = X2LandingIdleRequest || X2WalkingIdleRequest || slideEntry;
        x2StandCellHeld = false;
        x2GroundRequest = null;
        if (!Standing)
            return;

        // $08:96C6 binds the row after a walk or landing request. The
        // preceding +$50 countdown continues, but the new row starts at zero.
        // After $08:A62C the neutral row starts at $2F:A4D1 with all
        // 80 ticks. The atlas already advanced during the end callback.
        bool teleportEntry = x1RequestImage == 0x3E && UsesX2LandingPresentation && CurrentAnimationName == "Stand";
        // When +$4E reaches zero at $08:9DB2 the stop exits before $B957.
        // Stand already advanced behind the outgoing stop cell. The next
        // $08:96C6 rebinds the neutral row and spends its first tick.
        bool dashStopEntry = Physics is MegaManX2PhysicsProfile { UseOriginalDashStopTiming: true } &&
            Engine.PlayerProfile.UsesLegacyVisualProjection && horizontalDashRequestPose == 46 &&
            !IsCaptured && !EncounterHeld && !ScriptedWalking && !Shooting && CurrentAnimationName == "Stand";
        // $08:9C29 also leaves the outgoing slide visible for this
        // dispatch. Start idle on the following visit at $96C6.
        if (dashStopEntry || slideEntry && CurrentAnimationName == "Stand")
            CurrentAnimation.StartFromBegin();
        else if (teleportEntry || enteringIdle && X2StandingBuster)
            HoldX2StandingCell();
        else if (resume || enteringIdle || x2LadderRequest is { Sequence: "TopLadderClimbing" })
            CurrentAnimation?.Start();
    }

    private void HoldX2StandingCell()
    {
        // The atlas advances after the controller. Preserve its first
        // cell on this update and allow normal animation on the next one.
        CurrentAnimation.Reset();
        CurrentAnimation.Stop();
        x2StandCellHeld = true;
    }

    private bool UsesX2PreWalkBuster => Physics is MegaManX2PhysicsProfile { UseOriginalWalkingStartTiming: true } &&
        UsesX2BaseCharge && Engine.PlayerProfile.UsesLegacyVisualProjection && !IsCaptured && !EncounterHeld && !ScriptedWalking;

    private bool X2FiringPreWalk => PreWalking && Shooting && !initializeWalkingAfterTransition && UsesX2PreWalkBuster &&
        CurrentAnimationName == "PreWalking" && CurrentAnimation.CurrentFrame is >= 0 and <= 4 &&
        CurrentAnimation.SpriteSheet.GetFrameSequence("PreWalking") is { Count: 5 };

    // $08:9763 binds $2F:A540 on entry with +$6F clear. A later
    // successful shot at $9772 restarts that row without resetting +$4E.
    private X1StandPose? X2PreWalkShotPresentation => X2FiringPreWalk
        ? new X1StandPose(49, (byte)(5 - System.Math.Min(CurrentAnimation.CurrentFrame, shotFrameCounter)),
            "Shooting", 0, 0xA540)
        : null;

    // BeginX2StandingPresentation holds frame zero on a fresh idle
    // bind. A request at $08:96F8 precedes the first $9747 advance,
    // so the controller still reads all five ticks of $2F:A540.
    private X1StandPose? X2IdleShotBeforeAdvance =>
        x2StandCellHeld && X2StandingBuster && UsesX2BaseCharge && !x1RequestImage.HasValue
            ? new X1StandPose(49, 5, "Shooting", 0, 0xA540)
            : X2StandingBusterPresentation;

    internal X1StandPose? X2StandingBusterPresentation
    {
        get
        {
            if (PreWalking)
                return X2PreWalkShotPresentation;
            if (!X2StandingBuster || x1RequestImage.HasValue)
                return null;
            // $2F:A540 has five ticks including the initial $B957 advance.
            // $A543 repeats the same image with a two-tick countdown.
            int frame = CurrentAnimation.CurrentFrame;
            return frame switch
            {
                >= 0 and < 4 => new X1StandPose(49, (byte)(4 - frame), "Shooting", 0, 0xA540),
                >= 4 and < 16 => new X1StandPose(50, (byte)(2 - frame % 2), "Shooting", 4, 0xA543),
                _ => null
            };
        }
    }
}
