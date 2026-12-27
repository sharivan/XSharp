namespace XSharp.Engine.Entities;

public partial class Player
{
    private bool UsesX3GroundPresentation =>
        Physics is MegaManX3PhysicsProfile && Engine.PlayerProfile.SourceGame == Content.OriginalGame.X3 &&
        Engine.PlayerProfile.UsesLegacyVisualProjection;

    // $04:85F6, $8441 and $8B60 request idle, then $82F4 installs
    // the new row. Neither dispatch reaches $A5E0 or $A61B.
    // A dash jump also returns through $04:A74A..A758 before a
    // countdown tick. The next visit dispatches the moving ascent.
    private bool HoldX3GroundFiringTimer => UsesX3GroundPresentation &&
        (Standing && (x3WalkIdlePending || x3IdleInitializing) ||
         NormalJumping && jumping && !WallJumping && JumpScriptAge == 0 && horizontalDashRequestPose.HasValue);

    // $04:A407 reloads $3F:CF4B on each accepted standing shot. An
    // attached weapon can retain +$50 without restarting the animation.
    [XSharp.Serialization.NamedSnapshotOnly] private byte? x3StandingShotAge;

    private static byte NextX3StandingAge(byte? age) =>
        age is >= 6 ? (byte)5 : (byte)(age.GetValueOrDefault() + 1);

    private static X1StandPose X3StandingShotCell(byte age) => age < 5
        ? new(49, (byte)(5 - age), "Shooting", 0, 0xCF4B)
        : new(50, (byte)(7 - age), "Shooting", 4, 0xCF4E);

    internal X1StandPose? X3StandingShotPresentation =>
        Standing && Shooting && x3StandingShotAge is byte age && UsesX3GroundPresentation &&
        !IsCaptured && !EncounterHeld && !ScriptedWalking && !x1RequestImage.HasValue
            ? X3StandingShotCell(age) : null;

    private void AdvanceX3StandingPresentation(bool wasShooting)
    {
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
        if (wasShooting && shotFrameCounter > Consts.SHOT_DURATION && CurrentAnimationName == "Stand")
        {
            // $04:A61F selects $3F:CEBD on underflow and returns before
            // $B8FB. Do not carry the firing row's index into idle.
            CurrentAnimation.Start(0);
            x3IdleInitializing = true;
        }
    }

    internal byte? X3MovementRequestTicks =>
        UsesX3GroundPresentation && MovementRequestPresentation.HasValue ? x2MovementRequestTicks : null;

    internal byte? X3PreWalkTicks => UsesX3GroundPresentation ? PreWalkScriptTicks : null;

    private X1AirPose? ReadX3GroundRequest(PlayerState next)
    {
        if (!UsesX3GroundPresentation || IsCaptured || EncounterHeld || ScriptedWalking)
            return null;

        // $04:83D8 and $8441 return before advancing the outgoing row.
        if (next == PlayerState.WALK && X3PreWalkTicks is byte ticks)
            return new X1AirPose(81, ticks, "PreWalking", CurrentAnimation.CurrentFrame);
        if (WalkingOnly && next == PlayerState.STAND && Physics.UseOriginalWalkingStopTiming)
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
            return IdleRequestCell(advance);
        if (X3StandingShotPresentation is not { } shot)
            return null;
        if (advance)
            shot = X3StandingShotCell(NextX3StandingAge(x3StandingShotAge));
        return new X1AirPose(shot.Image, shot.Ticks, shot.Sequence, shot.Index);
    }
}
