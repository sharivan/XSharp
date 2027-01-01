using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
namespace XSharp.Engine.Entities;

public partial class Player
{
    // $02:B10C copies the horizontal dash before the terrain pass.
    // A scene-controlled step does not integrate the ordinary gun socket.
    internal Vector SpeedBurnerOrigin =>
        sceneControlPrepared && sceneControlPose == PlayerState.DASH && Engine.UpdatePlayerPhysicsBeforeActors &&
        !Engine.IsPlayerUpdateHeld(this) ? RequestedPhysicsOrigin : Origin;

    internal void AdvanceSpeedBurnerAction(bool first)
    {
        // $5C/$5E replace motion but still advance the horizontal dash
        // script. The first call binds a fresh row after any prior dash.
        if (first)
        {
            // The X2 dash installs +$5C before the terrain pass. The
            // carrier drives displacement but the magnitude belongs to X,
            // including while a pickup suspends the firing action.
            if (Physics is MegaManX2PhysicsProfile)
                baseHSpeed = FixedSingle.FromSubpixels(X2SpeedBurnerDashControl.Speed);
            Shooting = false;
            dashFrameCounter = 0;
            horizontalDashRequestPose = null;
        }
        if (Physics is MegaManX2PhysicsProfile) dashFrameCounter++;
    }

    internal void ReadExternalActionInput()
    {
        ReadWeaponSwitchInput();
        if(PressedStart)Engine.PauseGame();
    }
    internal PlayerControlFrame FinishSpeedBurnerAction(SpeedBurnerExit reason,Vector incoming)
    {
        // The exit tests return before a further script tick. Keep the
        // exact outgoing cell even when the dash ended during startup.
        if (reason is SpeedBurnerExit.GroundRecovery or SpeedBurnerExit.AirRecovery)
        {
            horizontalDashRequestPose = DashingOnly && dashFrameCounter > 0
                ? X2DashPose(dashFrameCounter) : (byte)44;
            x2HeldDashTicks = ActiveDashTicks;
        }
        Shooting=false;armorAirDashControl?.Cancel();armorAirDashMotionPrepared=false;
        jumping=WallJumping=false;dashFrameCounter=0;baseHSpeed=Physics.WalkingSpeed;
        if(reason==SpeedBurnerExit.Jump)
        {
            jumping = true;
            if (Physics is MegaManX2PhysicsProfile)
            {
                // $08:ACAB branches to $08:B9C8 just like a jump from $20.
                // $08:BA14 prepares $06/00 with VX zero. The next update
                // applies direction, gravity and the jump sound at $08:9832.
                jumpingFrames = 1;
                immediateWalkingJump = false;
                baseHSpeed = Physics.DashSpeed;
                Velocity = (0, -Physics.JumpSpeed);
            }
            else
            {
                baseHSpeed = FixedSingle.FromSubpixels(X2SpeedBurnerDashControl.Speed);
                Velocity = (incoming.X, -GetInitialJumpSpeed());
                Engine.TryPlayPlayerJumpSound(false);
            }
            SetState(PlayerState.JUMP, 0);
            return new(Velocity,Vector.NULL_VECTOR,PlayerState.JUMP);
        }
        bool grounded=reason==SpeedBurnerExit.GroundRecovery;
        // X2 AD8F installs +5C=0475. BA25/BA79 preserve that air-control
        // magnitude. Native56's transient recovery stop is a separate clock.
        // $08:BA72 requests $20/00 without clearing the motion registers.
        // The following post-dash dispatcher initializes the walking speed.
        bool retainMotion = reason is SpeedBurnerExit.SupportLost or SpeedBurnerExit.AirRecovery ||
            grounded && Physics is MegaManX2PhysicsProfile;
        if (retainMotion) baseHSpeed = FixedSingle.FromSubpixels(X2SpeedBurnerDashControl.Speed);
        Velocity = retainMotion ? incoming : grounded ? Vector.NULL_VECTOR : incoming.YVector;
        // $08:BA79 requests the same $56 recovery as a horizontal air dash.
        // Preserve +5C while the next update clears VX/VY and checks direction.
        if (reason == SpeedBurnerExit.AirRecovery)
            RestoreArmorAirDash(new(ArmorAirDashPhase.Recovery, incoming.X > 0, false,
                0, 0, incoming, Vector.NULL_VECTOR));
        SetState(grounded?PlayerState.POST_DASH:PlayerState.FALL,0);
        // $08/00 keeps the incoming VY on loss of support. $08:98B5
        // initializes it before gravity on the following visit.
        if (reason == SpeedBurnerExit.SupportLost && Physics is MegaManX2PhysicsProfile)
            initializeFallAfterTransition = true;
        return new(Velocity,Vector.NULL_VECTOR,grounded?PlayerState.POST_DASH:PlayerState.FALL);
    }
}
