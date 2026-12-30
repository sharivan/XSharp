using XSharp.Engine.Content;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // Append new phases to preserve existing snapshots.
    public enum X1VictoryPhase { None, AwaitLanding, Request, Initialize, Walk, Wait, Pose, Depart, Rise, Gone, Fade, Centered, FallSetup }
    private const int X1BossWait = 0x168;
    private const int X1CueHold = 16;

    // $1A/$0A and the capsule celebration both run $AF:A2C5. Derive
    // the old-flag event from the same script while keeping the existing
    // save cursor (58 pose visits, 49 remaining on the glint visit).
    private static readonly (int Duration, int CrystalRemaining) X1VictoryPose = MeasureX1VictoryPose();

    private static (int, int) MeasureX1VictoryPose()
    {
        var script = new X1CapsulePlayerAnimation();
        int duration = 0, marker = -1;
        while (script.Advance() is { Finished: false } step)
        {
            if (step.CrystalAndSound)
                marker = duration;
            duration++;
        }
        return (duration, duration - marker);
    }

    private bool UsesX1VictoryCrystal => Physics is StrictMegaManXPhysicsProfile &&
        Engine.CurrentGame == OriginalGame.X1 && Engine.CurrentLevel is >= 1 and <= 8;

    public X1VictoryPhase VictoryPhase => victoryPhase;
    // Preserve the packed remaining time in saves. During the cue hold the
    // native word at +$8B stays at $0168. X2 uses the same field separately.
    public int VictoryTimer => victoryPhase == X1VictoryPhase.Wait
        ? System.Math.Min(victoryTimer, X1BossWait) : victoryTimer;
    private X1VictoryPhase victoryPhase;
    private int victoryTimer;
    private int? introExitCenter;
    [XSharp.Serialization.NamedSnapshotOnly]
    private byte? x1IntroExitClock;

    // $80:9BC3 finishes its hold before $80:8995 decrements the
    // intensity once every two visits. $80:89B6 then forces blank.
    internal static int X1ExitFadeBrightness(long remaining) =>
        (int)System.Math.Clamp((remaining - 1) / 2, 0, 15);

    internal bool IsExitingX1Intro => introExitCenter.HasValue && victoryPhase == X1VictoryPhase.Fade;
    internal bool UsesX1ExitFade => victoryPhase == X1VictoryPhase.Fade &&
        (introExitCenter.HasValue || UsesX1VictoryCrystal);
    internal bool X1VictoryActive => victoryPhase != X1VictoryPhase.None;
    // $81:8CA5 blocks inside the current task. The legacy pre-cue save
    // (one more tick) still has to dispatch the call that starts the hold.
    internal bool WaitingForX1VictoryCue => !introExitCenter.HasValue && victoryPhase == X1VictoryPhase.Wait &&
        victoryTimer is > X1BossWait and <= X1BossWait + X1CueHold;

    private Vector? defeatControllerSpeed;

    /// <summary>Speed registers held by the action controller while physical movement is suspended.</summary>
    public Vector ControllerVelocity => defeatControllerSpeed ?? captureControllerSpeed
        ?? (EncounterHeld ? encounterControllerSpeed : null) ?? Velocity;

    internal void BeginBossDefeatHold(bool nativeExit, bool x2Defeat = false)
    {
        // $08:DCF5 locks the X2 controller through +$6E without
        // clearing the charge registers at +$57/58.
        CancelBusterCharge(preserveIdleX1: UsesStrictX1BusterControl, preserveX2Clock: x2Defeat && UsesX2CampaignBuster);
        ResetExternalVelocity();
        if (ContinueShoryukenOnDefeat())
        {
            defeatControllerSpeed = null;
            return;
        }
        bool supported = HasFloorContact;
        // The native wait retains the landing impulse for the exit controller.
        // Never feed that impulse back into regular motion during the freeze.
        defeatControllerSpeed = nativeExit && supported ? Velocity : null;
        if (!X1DefeatLanding)
            EndFiringPose();
        // The physical stop is immediate. The first restricted boss
        // visit must still see the action that completed this update.
        if (nativeExit && UsesX1ActionHolds && Health > 0)
        {
            WallJumping = false;
            jumping = false;
            Velocity = Vector.NULL_VECTOR;
            return;
        }
        StopMoving();
        if (supported) SetStandState();
    }

    // The Intro skips the normal boss victory jingle and arm raise.
    // Sample the center before the encounter releases its camera limits.
    public void BeginX1IntroExit()
    {
        defeatControllerSpeed = ControllerVelocity;
        // $88:A6F5 requests the exit on the last $80:9A6A gameplay
        // dispatch. The walk and rise continue without advancing $0B9C.
        x1IntroExitClock = X1LogicCounter;
        introExitCenter = Engine.Camera.Center.X.Floor();
        InputLocked = Invincible = true;
        Shooting = false;
        victoryPhase = X1VictoryPhase.Initialize;
    }

    // $88:A6F5 requests the exit before the last NPC displacement.
    // The next update enters $1A without an ordinary stage RNG draw.
    public void RequestX1IntroExit()
    {
        BeginX1IntroExit();
        victoryPhase = X1VictoryPhase.Request;
    }

    // $88:A4B7 posts the request during the NPC pass. As at $81:8258,
    // leave a rejected request out of the player action dispatcher.
    public bool RequestX1FortressExit(Entity owner)
    {
        if (Engine.CurrentGame != OriginalGame.X1 || Engine.CurrentStage != 9 ||
            !Alive || Dying || Health <= 0 || X1VictoryActive || !IsEncounterHeldBy(owner))
            return false;
        EndEncounterHold(owner);
        BeginX1Victory();
        return true;
    }

    internal void BeginX1Victory()
    {
        // USA v1.0 $84:AA18 checks remaining HP after the stage clear.
        // $81:8258 also skips the request when action $1A is already active.
        if (Health <= 0 || X1VictoryActive) return;
        introExitCenter = null;
        // The last active dispatch has already advanced $0B9C. Stage
        // phase $08 ($80:9B86) visits actors and OBJ without ticking it.
        x1IntroExitClock = X1LogicCounter;
        InputLocked = Invincible = true;
        Shooting = false;
        victoryPhase = X1VictoryPhase.Request;
    }

    private void BeginVictoryTeleport()
    {
        StartTeleporting(false);
        victoryPhase = X1VictoryPhase.Depart;
        victoryTimer = X1DepartureVisits;
    }

    // USA Rev 1 $81:8BB1. This controller continues while $0B9C and the
    // ordinary gameplay RNG are stopped. Requests retain the incoming speeds.
    private void AdvanceX1Victory()
    {
        int center = introExitCenter ?? Engine.Camera.Center.X.Floor();
        switch (victoryPhase)
        {
            case X1VictoryPhase.FallSetup:
            case X1VictoryPhase.AwaitLanding:
                // USA v1.0 $81:8C25 consumes retained floor contact. The
                // landing restarts $00 without another request or gravity.
                victoryPhase = HasFloorContact ? X1VictoryPhase.Initialize : X1VictoryPhase.AwaitLanding;
                break;
            case X1VictoryPhase.Request:
                victoryPhase = X1VictoryPhase.Initialize;
                break;
            case X1VictoryPhase.Initialize:
                if (!introExitCenter.HasValue && !HasFloorContact)
                {
                    // $81:8BE5 loads zero speeds from $86:B9FF. Only the
                    // following $02 visit may admit a falling physics step.
                    defeatControllerSpeed = null;
                    ResetExternalVelocity();
                    StopMoving();
                    victoryPhase = X1VictoryPhase.FallSetup;
                    break;
                }
                bool right = Origin.X.Floor() < center;
                Direction = right ? Direction.RIGHT : Direction.LEFT;
                Velocity = (right ? Physics.WalkingSpeed : -Physics.WalkingSpeed, ControllerVelocity.Y);
                defeatControllerSpeed = null;
                SetState(PlayerState.WALK, 0);
                if (UsesX1ExitScript)
                {
                    // $81:8C12 selects $2B without consuming a tick.
                    initializeWalkingAfterTransition = false;
                    x1WalkGunFrame = 0;
                    x1WalkGunRemaining = X1WalkingDurations[0];
                }
                victoryPhase = X1VictoryPhase.Walk;
                break;
            case X1VictoryPhase.Walk:
                if (System.Math.Abs(Origin.X.Floor() - center) >= 2)
                {
                    PlaceWithoutCollision(Origin + Velocity.XVector);
                    if (UsesX1ExitScript)
                        AdvanceOriginalGunClock(); // $81:8C82 moves before ticking the row.
                    break;
                }
                SetStandState(0, false);
                // USA v1.0 $81:8C50 selects $06 and loads the delay.
                victoryPhase = X1VictoryPhase.Centered;
                victoryTimer = introExitCenter.HasValue ? 32 : X1BossWait;
                break;
            case X1VictoryPhase.Wait when victoryTimer == 1 + X1CueHold + X1BossWait: // legacy pre-cue save
            case X1VictoryPhase.Centered:
                victoryPhase = X1VictoryPhase.Wait;
                if (!introExitCenter.HasValue)
                {
                    // $81:8C8B enters $08 without decrementing. Keep the
                    // 16 extra updates observed in the Rev 1 Penguin movie.
                    victoryTimer = X1BossWait + X1CueHold;
                    Engine.PlayVictorySound();
                }
                break;
            case X1VictoryPhase.Wait:
                if (--victoryTimer == 0)
                {
                    if (introExitCenter.HasValue)
                    {
                        BeginVictoryTeleport();
                        break;
                    }
                    if (UsesX1VictoryCrystal)
                        EnterVictoryPose();
                    else
                        StartVictoryPosing();
                    victoryPhase = X1VictoryPhase.Pose;
                    victoryTimer = X1VictoryPose.Duration;
                }
                break;
            case X1VictoryPhase.Pose:
                if (--victoryTimer == 0)
                    BeginVictoryTeleport();
                else if (victoryTimer == X1VictoryPose.CrystalRemaining && UsesX1VictoryCrystal)
                {
                    // The $2D request precedes the $10/$2D allocation.
                    // A full pool or missing optional sheet only omits the glint.
                    if (!Engine.PlayNativeSound(OriginalGame.X1, 0x2D, "Boss victory pose", GetType().FullName))
                        PlaySound("X Upgrade Complete");
                    if (Engine.GetSpriteSheetByName(X1CapsulePresentation.CrystalKey) != null)
                        X1CapsuleEffectSlots.TrySpawnCrystal(this, out _);
                }
                break;
            case X1VictoryPhase.Depart:
                if (--victoryTimer == 0)
                {
                    CheckCollisionWithSolidSprites = CheckCollisionWithWorld = false;
                    Velocity = (0, -FixedSingle.FromSubpixels(0xAA6));
                    SetState(PlayerState.TELEPORTING, 0);
                    victoryPhase = X1VictoryPhase.Rise;
                }
                break;
            case X1VictoryPhase.Rise:
                PlaceWithoutCollision(Origin + Velocity);
                // $82:806E tests the top of the screen minus 64 pixels.
                if (Origin.Y.Floor() < Engine.Camera.Top.Floor() - 64)
                {
                    Visible = false;
                    victoryPhase = X1VictoryPhase.Gone;
                    // The 60-frame fade completes on the update following
                    // its final step. Return control 92 updates after leaving.
                    victoryTimer = 31;
                }
                break;
            case X1VictoryPhase.Gone:
                if (--victoryTimer == 0)
                {
                    victoryPhase = X1VictoryPhase.Fade;
                    Engine.OnPlayerTeleported();
                }
                break;
        }
    }
}
