namespace XSharp.Engine.Entities;

public partial class Player
{
    [XSharp.Serialization.NamedSnapshotOnly] private X1AirPose? x2GroundRequest;
    [XSharp.Serialization.NamedSnapshotOnly] private byte x2PreWalkRestartOffset;

    // X1 $AF:A490 and X2 $2F:A5E9 use the same durations. The
    // five-update controller ($08:975A on X2) has a separate
    // eight-tick cell, advanced only on the four moving updates. The
    // five-frame atlas supplies the age used to read the script clock.
    internal byte? X1PreWalkTicks => Physics is StrictMegaManXPhysicsProfile && PreWalkScriptTicks is byte ticks
        ? (byte)(ticks + x1PreWalkRestartOffset) : null;
    internal byte? X2PreWalkTicks => Physics is MegaManX2PhysicsProfile && PreWalkScriptTicks is byte ticks
        ? (byte)(ticks + x2PreWalkRestartOffset) : null;

    private byte? PreWalkScriptTicks =>
        Physics.UseOriginalWalkingStartTiming &&
        Engine.PlayerProfile.UsesLegacyVisualProjection && PreWalking && !Shooting &&
        !initializeWalkingAfterTransition && !IsCaptured && !EncounterHeld && !ScriptedWalking &&
        CurrentAnimationName == "PreWalking" &&
        // X1 selects the cell at $81:83B1. An immediate release at
        // $81:83EC keeps all eight ticks before the first movement.
        (CurrentAnimation.CurrentFrame is >= 1 and <= 4 ||
         Physics is StrictMegaManXPhysicsProfile && CurrentAnimation.CurrentFrame == 0) &&
        CurrentAnimation.SpriteSheet.GetFrameSequence("PreWalking") is { Count: 5 }
            ? (byte)(8 - CurrentAnimation.CurrentFrame) : null;

    private bool X2WalkingIdleRequest => Standing && x2GroundRequest is { Sequence: "Walking" or "ShootWalking" or "PreWalking" };

    internal X1AirPose? X2GroundRequestPresentation =>
        x2GroundRequest.HasValue && !IsCaptured && !EncounterHeld && !ScriptedWalking &&
        (X2WalkingIdleRequest || Walking && initializeWalkingAfterTransition ||
         Falling && initializeFallAfterTransition && x2GroundRequest is { Sequence: "PreWalking" or "Walking" or "ShootWalking" } ||
         NormalJumping && jumping && !immediateWalkingJump && JumpScriptAge == 0 ||
         TopLadderDescending && topLadderDescentPhase == TopLadderDescentPhase.INITIALIZE)
            ? x2GroundRequest : null;

    private X1AirPose X2InitialWalkCell() => Shooting
        ? new X1AirPose(13, X1FiringWalkDurations[0], "ShootWalking", 0)
        : new X1AirPose(3, X1WalkingDurations[0], "Walking", 0);

    private void CaptureX2WalkResumeShot()
    {
        // An accepted shot in the outgoing landing action precedes
        // $97C9. Movement already selected idle on a blocked walk.
        if (x2ControllerGroundPose is 14 or 16 && X2WalkingIdleRequest &&
            x2GroundRequest is { Sequence: "Walking" } && UsesX2BaseCharge)
        {
            PublishX2WalkRequest(X2InitialWalkCell());
            return;
        }

        // $08:96E9 calls $B79A on the outgoing idle action. A successful
        // launch installs $2F:A540 with all five ticks before $9717 returns.
        // UpdateWeaponInput runs after managed movement selected WALK.
        if (x2ControllerGroundPose != 0 || !WalkingOnly || !initializeWalkingAfterTransition ||
            !Physics.UseOriginalWalkingStartTiming || !Physics.UseOriginalWalkingResumeTiming ||
            WalkingResumeUpdatesRemaining == 0 || HasNativeArmUpgrade || IsCaptured || EncounterHeld || ScriptedWalking)
            return;

        PublishX2WalkRequest(new X1AirPose(49, 5, "Shooting", 0));
    }

    private void PublishX2WalkRequest(X1AirPose held)
    {
        x2GroundRequest = held;
        x1RequestImage = held.Image;
        x2MovementRequestTicks = held.Ticks;
    }

    private void CaptureX2GroundRequest(PlayerState next)
    {
        x2GroundRequest = null;
        // An admitted dash already replaced the idle or pre-walk row at
        // $08:9C88 before that controller requested the jump.
        if (Physics is not MegaManX2PhysicsProfile || next == PlayerState.JUMP && PressedUnblockedDash)
            return;

        if (next == PlayerState.PRE_WALK)
        {
            x2PreWalkRestartOffset = 0;
            // $08:96C6 binds the neutral row after the arrival marker.
            // An immediate movement request retains the held idle cell.
            if (x2StandCellHeld && Standing && !Shooting && CurrentAnimationName == "Stand")
            {
                x2GroundRequest = IdleRequestCell(false);
                return;
            }
            // $08:970E falls through to $9747. Advance the outgoing
            // shot once. $A543 loops its two-tick cell on expiration.
            if (UsesX2PreWalkBuster && ReadX2GroundGunPose() == 0 && X2IdleShotBeforeAdvance is { } idleShot)
            {
                x2GroundRequest = idleShot.Ticks == 1
                    ? new X1AirPose(50, 2, "Shooting", 4)
                    : new X1AirPose(idleShot.Image, (byte)(idleShot.Ticks - 1), idleShot.Sequence, idleShot.Index);
                return;
            }
        }
        if (next == PlayerState.WALK && X2PreWalkShotPresentation is { } startup)
        {
            x2GroundRequest = new X1AirPose(startup.Image, startup.Ticks, startup.Sequence, startup.Index);
            return;
        }

        // $08:9781, $978C, $9795, $979D and $97A6 all leave pre-walk
        // before $97AE can advance the script. Capture the actual atlas age
        // while the old row is still bound, including the end callback.
        if (next is (PlayerState.WALK or PlayerState.STAND or PlayerState.JUMP or PlayerState.FALL) &&
            !PressedShot && X2PreWalkTicks is byte ticks)
        {
            x2GroundRequest = new X1AirPose(81, ticks, "PreWalking", CurrentAnimation.CurrentFrame);
            return;
        }

        // $08:99C5 dispatches WALK on the same landing visit. Its row
        // binds at $97C9, then $97F7 requests idle before the first tick.
        // TryMoveLeft/Right go directly from LAND to STAND on that path.
        if (next == PlayerState.STAND && Landing && landingFramesRemaining > 0 &&
            UsesX2LandingPresentation && Physics.UseOriginalWalkingStopTiming && UsesX2BaseCharge &&
            !IsCaptured && !EncounterHeld && !ScriptedWalking && !PressedJump &&
            (PressingLeft && (PreviousHorizontalContact & Direction.LEFT) != 0 ||
             PressingRight && (PreviousHorizontalContact & Direction.RIGHT) != 0))
        {
            x2GroundRequest = X2InitialWalkCell();
            return;
        }

        // $08:97F7 and $980C request idle. $9800 requests fall after
        // losing support. All three exit before the walking script ticks.
        if (WalkingOnly && (next == PlayerState.STAND && Physics.UseOriginalWalkingStopTiming ||
            next == PlayerState.FALL && Physics.UseOriginalGroundSupportLossTiming) &&
            WalkingPresentationIndex is int index)
        {
            x2GroundRequest = new X1AirPose((byte)((Shooting ? 13 : 3) + x1WalkGunFrame),
                x1WalkGunRemaining, Shooting ? "ShootWalking" : "Walking", index);
            return;
        }

        // $08:96FB decrements +$4F. A remaining tick takes the fast
        // resume at $9717, returning before idle's animation advance.
        bool resumeWalk = next == PlayerState.WALK && Physics.UseOriginalWalkingResumeTiming &&
            WalkingResumeUpdatesRemaining > 0;
        // A continuing Strike Chain charge advances +$57, but has no
        // shot edge or release to replace the outgoing idle cell.
        bool heldChain = resumeWalk && PressingShot && Engine.SelectedSpecialWeapon?.Id == BaseEngine.StrikeChainWeaponId;
        bool walkRequest = Physics.UseOriginalWalkingStartTiming && !PressedJump && !PressedDash &&
            ((next == PlayerState.PRE_WALK || resumeWalk) && !Shooting && !PressedShot && (!charging || heldChain) ||
             resumeWalk && X2StandingBuster);
        if (!Standing || !(walkRequest || next == PlayerState.JUMP && jumping && !immediateWalkingJump && JumpScriptAge == 0 ||
            next == PlayerState.TOP_LADDER_DESCEND && Physics.UseOriginalLadderTiming))
            return;

        // $08:96F8 -> $B9C8 and $972D -> $BAD2 both leave the outgoing
        // idle row untouched. Read its exact frame before SetState swaps it.
        if (X2IdleShotBeforeAdvance is { } shot)
        {
            x2GroundRequest = new X1AirPose(shot.Image, shot.Ticks, shot.Sequence, CurrentAnimation.CurrentFrame);
            return;
        }
        x2GroundRequest = IdleRequestCell(next == PlayerState.PRE_WALK);
    }

    // $2F:A548 and $3F:CF53 use the same seventeen cells as $AF:A3EF.
    // The legacy atlas supplies 120 ticks but interpolates different
    // images. Preserve the active script even when the HP bias clears.
    internal X1StandPose? TiredStandPresentation => ReadTiredStand(false);

    private X1StandPose? ReadTiredStand(bool advance)
    {
        if (!Standing || IsCaptured || EncounterHeld || ScriptedWalking || Shooting || x1RequestImage.HasValue ||
            !Engine.PlayerProfile.UsesLegacyVisualProjection || Physics is not (MegaManX2PhysicsProfile or MegaManX3PhysicsProfile) ||
            CurrentAnimationName != "Tired" || CurrentAnimation.SpriteSheet.GetFrameSequence("Tired") is not { Count: 120 })
            return null;
        int age = CurrentAnimation.CurrentFrame;
        if ((uint)age >= 120) return null;
        if (advance) age = (age + 1) % 120;
        int cursor = Physics is MegaManX2PhysicsProfile ? 0xA548 : 0xCF53;
        var cells = StandCells(StandScript.Tired);
        for (int i = 0; i < cells.Length; i += 2, cursor += 3)
        {
            if (age < cells[i])
                return StandPose(cells[i + 1], (byte)(cells[i] - age), (ushort)cursor);
            age -= cells[i];
        }
        return null;
    }

    private X1AirPose? IdleRequestCell(bool advance)
    {
        if (ReadTiredStand(advance) is { } tired)
            return new(tired.Image, tired.Ticks, tired.Sequence, tired.Index);
        if (CurrentAnimationName != "Stand" ||
            CurrentAnimation.SpriteSheet.GetFrameSequence("Stand") is not { Count: 172 } row)
            return null;
        int frame = CurrentAnimation.CurrentFrame;
        if ((uint)frame >= row.Count)
            return null;
        // A pre-walk request falls through X2 $08:970E to $9747 and
        // X3 $04:833A to $8376. The idle clock advances once, even
        // when that selects a different blink cell.
        if (advance)
            frame = (frame + 1) % row.Count;
        int end = frame + 1;
        while (end < row.Count && ReferenceEquals(row[frame], row[end]))
            end++;
        return new X1AirPose(StandingAtlasImage(frame), (byte)(end - frame), "Stand", frame);
    }
}
