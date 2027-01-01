namespace XSharp.Engine.Entities;

public partial class Player
{
    // The Intro temporarily installs Zero's X3 controller without
    // replacing the selected pilot's profile. Its recoil and recovery
    // still run on $04:8664 and $04:868D during that interval.
    private bool UsesX3GroundPresentation =>
        Physics is MegaManX3PhysicsProfile && (PlayingX3Zero ||
            Engine.PlayerProfile.SourceGame == Content.OriginalGame.X3 && Engine.PlayerProfile.UsesLegacyVisualProjection);

    // $04:A1EF binds the ordinary walk script on the turn. The scene
    // owner replaces the input dispatcher and must drive this clock too.
    internal void AdvanceX3ApproachPose(PlayerControlFrame frame)
    {
        if (!UsesX3GroundPresentation) return;
        if (frame.Pose == PlayerState.WALK)
        {
            if (WalkingOnly && frame.AnimationStart < 0)
            {
                AdvanceOriginalGunClock();
                return;
            }
            SetState(PlayerState.WALK, 0);
            initializeWalkingAfterTransition = false;
            x1WalkGunFrame = 0;
            x1WalkGunRemaining = X1WalkingDurations[0];
        }
        else if (frame.Pose == PlayerState.STAND && WalkingOnly)
            SetState(PlayerState.STAND, 0);
        else
            return;
        x1RequestImage = null;
        x2MovementRequestTicks = null;
    }

    // Keep the saved field name. Both recoil and checkpoint arrival
    // leave +$50 at zero. The first $04:8376 -> $A617 visit can
    // therefore reload even the neutral row without consuming a tick.
    [XSharp.Serialization.NamedSnapshotOnly] private bool x3NeutralRecoilExpiry;

    private void InitializeX3IdleAfterRequest(bool neutralTimerRunning)
    {
        // $04:82D0..82F7 restores motion and binds the row before
        // accepting steering. The teleport end callback already ran
        // the atlas once behind the outgoing marker.
        if (CurrentAnimationName == "Stand")
            CurrentAnimation.Start(0);
        Velocity = XSharp.Math.Fixed.Geometry.Vector.NULL_VECTOR;
        baseHSpeed = Physics.WalkingSpeed;
        skipIdleTransitionMotion = true;
        bool wasShooting = Shooting;
        UpdateWeaponInput();
        AdvanceX3StandingPresentation(wasShooting);
        UpdateBusterChargeEffects();
        // Side stops and ordinary landings retain +$50 = $FF. Reloading
        // the neutral row would add a visit before the first blink.
        x3NeutralRecoilExpiry = !neutralTimerRunning && !Shooting;
    }

    // $04:8435 requests fall before the walk tail at $8458. Both
    // +$13 and +$50 keep their incoming values on this request.
    private bool X3WalkOffEdge => WalkingOnly && Physics.UseOriginalGroundSupportLossTiming && !Landed;

    // $04:85F6, $8441 and $8B60 request idle, then $82F4 installs
    // the new row. Neither dispatch reaches $A5E0 or $A61B.
    // A dash jump also returns through $04:A74A..A758 before a
    // countdown tick. The next visit dispatches the moving ascent.
    private bool HoldX3GroundFiringTimer => UsesX3GroundPresentation &&
        (TakingDamage && UsesX3RecoilClock || X3WalkOffEdge || Standing && (x3WalkIdlePending || x3IdleInitializing) ||
         NormalJumping && jumping && !WallJumping && JumpScriptAge == 0 && horizontalDashRequestPose.HasValue ||
         X3FiringStartup && CurrentAnimation.CurrentFrame == 4);

    // $04:A407 reloads $3F:CF4B on each accepted standing shot. An
    // attached weapon can retain +$50 without restarting the animation.
    [XSharp.Serialization.NamedSnapshotOnly] private byte? x3StandingShotAge;

    private static byte NextX3StandingAge(byte? age) =>
        age is >= 6 ? (byte)5 : (byte)(age.GetValueOrDefault() + 1);

    private static X1StandPose X3StandingShotCell(byte age) => age < 5
        ? new(49, (byte)(5 - age), "Shooting", 0, 0xCF4B)
        : new(50, (byte)(7 - age), "Shooting", 4, 0xCF4E);

    private bool X3FiringStartup => X3PreWalkFiringRow && CurrentAnimation.CurrentFrame > 0;

    private bool X3PreWalkFiringRow =>
        UsesX3GroundPresentation && PreWalking && Shooting && !initializeWalkingAfterTransition && Physics.UseOriginalWalkingStartTiming &&
        CurrentAnimationName == "PreWalking" && CurrentAnimation.CurrentFrame is >= 0 and <= 4 &&
        CurrentAnimation.SpriteSheet.GetFrameSequence("PreWalking") is { Count: 5 };

    internal X1StandPose? X3StandingShotPresentation
    {
        get
        {
            if (!Shooting || !UsesX3GroundPresentation || IsCaptured || EncounterHeld ||
                ScriptedWalking || x1RequestImage.HasValue)
                return null;
            if (Standing && x3StandingShotAge is byte age)
                return X3StandingShotCell(age);
            if (!X3FiringStartup)
                return null;
            // $04:8395 selector $24 also points to $3F:CF4B. Its four
            // moving updates count down independently of sustained +$50.
            // The final $83D8 request leaves one tick on the outgoing row.
            int elapsed = CurrentAnimation.CurrentFrame;
            if (shotFrameCounter > 0 || PressedShot && !Engine.HasPlayerFiringPoseSource(this))
                elapsed = System.Math.Clamp(shotFrameCounter, 0, elapsed);
            return X3StandingShotCell((byte)elapsed);
        }
    }

    private void AdvanceX3StandingPresentation(bool wasShooting)
    {
        bool neutralExpiry = x3NeutralRecoilExpiry;
        x3NeutralRecoilExpiry = false;
        if (!UsesX3GroundPresentation)
            return;
        if (!Standing || x3WalkIdlePending || IsCaptured || EncounterHeld || ScriptedWalking ||
            nativeArmFiring?.Active == true || x1RequestImage.HasValue)
        {
            x3StandingShotAge = null;
            return;
        }
        if (Shooting && CurrentAnimationName == "Shooting")
        {
            x3StandingShotAge = x3IdleInitializing ? (byte)0 : NextX3StandingAge(x3StandingShotAge);
            return;
        }

        x3StandingShotAge = null;
        if ((neutralExpiry || wasShooting && shotFrameCounter > Consts.SHOT_DURATION) && CurrentAnimationName == "Stand")
        {
            // $04:A61F selects $3F:CEBD on underflow and returns before
            // $B8FB. Do not carry the firing row's index into idle.
            CurrentAnimation.Start(0);
            x3IdleInitializing = true;
        }
    }

    internal byte? X3MovementRequestTicks =>
        UsesX3GroundPresentation && MovementRequestPresentation.HasValue ? x2MovementRequestTicks : null;

    internal byte? X3PreWalkTicks => UsesX3GroundPresentation && PreWalkScriptTicks is byte ticks
        ? (byte)(ticks + x2PreWalkRestartOffset) : null;

    private X1AirPose? ReadX3GroundRequest(PlayerState next)
    {
        if (!UsesX3GroundPresentation || IsCaptured || EncounterHeld || ScriptedWalking)
            return null;

        if (next == PlayerState.PRE_WALK) x2PreWalkRestartOffset = 0;

        // The $06/00 request leaves the idle cursor, image and remaining
        // ticks untouched. The first moving dispatch selects $3F:CF03.
        if (next == PlayerState.JUMP && Standing && jumping && !immediateWalkingJump &&
            JumpScriptAge == 0 && !PressedShot && !PressedUnblockedDash &&
            !horizontalDashRequestPose.HasValue)
        {
            if (!Shooting) return IdleRequestCell(false);
            if (X3StandingShotPresentation is { } firing)
                return new X1AirPose(firing.Image, firing.Ticks, firing.Sequence, firing.Index);
        }

        // $04:83D8 and $8441 return before advancing the outgoing row.
        if ((next == PlayerState.WALK || PlayingX3Zero && next == PlayerState.STAND) && X3PreWalkTicks is byte ticks)
            return new X1AirPose(81, ticks, "PreWalking", CurrentAnimation.CurrentFrame);
        if (PreWalking && next == PlayerState.WALK && X3StandingShotPresentation is { } startup)
            return new X1AirPose(startup.Image, startup.Ticks, startup.Sequence, startup.Index);
        if (WalkingOnly && next == PlayerState.STAND && Physics.UseOriginalWalkingStopTiming ||
            next == PlayerState.FALL && X3WalkOffEdge)
        {
            byte remaining = x1WalkGunRemaining;
            if (remaining == 0)
                remaining = (Shooting ? X1FiringWalkDurations : X1WalkingDurations)[x1WalkGunFrame];
            return new X1AirPose((byte)((Shooting ? 13 : 3) + x1WalkGunFrame), remaining,
                Shooting ? "ShootWalking" : "Walking", WalkAtlasFrames[x1WalkGunFrame]);
        }

        // $04:833E returns directly on fast resume. Ordinary startup
        // instead reaches $8376 and advances the outgoing idle row once.
        bool advance = next == PlayerState.PRE_WALK;
        if (!Standing || !Physics.UseOriginalWalkingStartTiming || PressedShot ||
            !(advance || next == PlayerState.WALK && Physics.UseOriginalWalkingResumeTiming &&
              WalkingResumeUpdatesRemaining > 0))
            return null;
        if (!Shooting)
            return IdleRequestCell(advance && !x3NeutralRecoilExpiry);
        if (X3StandingShotPresentation is not { } shot)
            return null;
        if (advance)
            shot = X3StandingShotCell(NextX3StandingAge(x3StandingShotAge));
        return new X1AirPose(shot.Image, shot.Ticks, shot.Sequence, shot.Index);
    }
}
