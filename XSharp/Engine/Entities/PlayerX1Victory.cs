using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

public partial class Player
{
    // Append new phases to preserve existing snapshots.
    public enum X1VictoryPhase { None, AwaitLanding, Request, Initialize, Walk, Wait, Pose, Depart, Rise, Gone, Fade, Centered }
    public X1VictoryPhase VictoryPhase => victoryPhase;
    public int VictoryTimer => victoryTimer;
    private X1VictoryPhase victoryPhase;
    private int victoryTimer;
    private int? introExitCenter;
    internal bool IsExitingX1Intro => introExitCenter.HasValue && victoryPhase == X1VictoryPhase.Fade;
    internal bool X1VictoryActive => victoryPhase != X1VictoryPhase.None;

    private Vector? defeatControllerSpeed;

    /// <summary>Speed registers held by the action controller while physical movement is suspended.</summary>
    public Vector ControllerVelocity => defeatControllerSpeed ?? captureControllerSpeed
        ?? (EncounterHeld ? encounterControllerSpeed : null) ?? Velocity;

    internal void BeginBossDefeatHold(bool nativeExit)
    {
        CancelBusterCharge();
        EndFiringPose();
        ResetExternalVelocity();
        bool supported = HasFloorContact;
        // The native wait retains the landing impulse for the exit controller.
        // Never feed that impulse back into regular motion during the freeze.
        defeatControllerSpeed = nativeExit && supported ? Velocity : null;
        StopMoving();
        if (supported) SetStandState();
    }

    // The Intro skips the normal boss victory jingle and arm raise.
    // Sample the center before the encounter releases its camera limits.
    public void BeginX1IntroExit()
    {
        defeatControllerSpeed = ControllerVelocity;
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

    internal void BeginX1Victory()
    {
        introExitCenter = null;
        InputLocked = Invincible = true;
        Shooting = false;
        victoryPhase = Landed ? X1VictoryPhase.Request : X1VictoryPhase.AwaitLanding;
    }

    private void BeginVictoryTeleport()
    {
        StartTeleporting(false);
        victoryPhase = X1VictoryPhase.Depart;
        victoryTimer = 8;
    }

    // USA Rev 1 $81:8BB1. This controller continues while $0B9C and the
    // ordinary gameplay RNG are stopped. Requests retain the incoming speeds.
    private void AdvanceX1Victory()
    {
        int center = introExitCenter ?? Engine.Camera.Center.X.Floor();
        switch (victoryPhase)
        {
            case X1VictoryPhase.AwaitLanding:
                if (Landed)
                    victoryPhase = X1VictoryPhase.Request;
                break;
            case X1VictoryPhase.Request:
                victoryPhase = X1VictoryPhase.Initialize;
                break;
            case X1VictoryPhase.Initialize:
                bool right = Origin.X.Floor() < center;
                Direction = right ? Direction.RIGHT : Direction.LEFT;
                Velocity = (right ? Physics.WalkingSpeed : -Physics.WalkingSpeed, ControllerVelocity.Y);
                defeatControllerSpeed = null;
                SetState(PlayerState.WALK, 0);
                victoryPhase = X1VictoryPhase.Walk;
                break;
            case X1VictoryPhase.Walk:
                if (System.Math.Abs(Origin.X.Floor() - center) >= 2)
                {
                    PlaceWithoutCollision(Origin + Velocity.XVector);
                    break;
                }
                SetStandState(0, false);
                // $81:8C55 loads the timer before the cue dispatch. The
                // Intro skips the jingle but still runs that dispatch once.
                victoryPhase = introExitCenter.HasValue ? X1VictoryPhase.Centered : X1VictoryPhase.Wait;
                victoryTimer = introExitCenter.HasValue ? 32 : 1 + 16 + 0x168;
                break;
            case X1VictoryPhase.Centered:
                victoryPhase = X1VictoryPhase.Wait;
                break;
            case X1VictoryPhase.Wait:
                if (victoryTimer == 377)
                    Engine.PlayVictorySound();
                if (--victoryTimer == 0)
                {
                    if (introExitCenter.HasValue)
                    {
                        BeginVictoryTeleport();
                        break;
                    }
                    StartVictoryPosing();
                    victoryPhase = X1VictoryPhase.Pose;
                    victoryTimer = 58;
                }
                break;
            case X1VictoryPhase.Pose:
                if (--victoryTimer == 0)
                    BeginVictoryTeleport();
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
