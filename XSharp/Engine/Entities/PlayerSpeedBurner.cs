using XSharp.Engine.Players;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
namespace XSharp.Engine.Entities;

public partial class Player
{
    internal void BeginSpeedBurnerAction()
    {
        // $5C/$5E enter the sustained dash directly. A preceding ground
        // dash can leave a startup cell latched for the whole scripted move.
        Shooting = false;
        dashFrameCounter = 0;
        horizontalDashRequestPose = null;
    }

    internal void ReadExternalActionInput()
    {
        ReadWeaponSwitchInput();
        if(PressedStart)Engine.PauseGame();
    }
    internal PlayerControlFrame FinishSpeedBurnerAction(SpeedBurnerExit reason,Vector incoming)
    {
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
        // $08:BA72/BA79 request the next action through $C664. The cell
        // already selected by $5C/$5E survives the last horizontal step.
        if (grounded || reason == SpeedBurnerExit.AirRecovery)
            horizontalDashRequestPose = 44;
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
        return new(Velocity,Vector.NULL_VECTOR,grounded?PlayerState.POST_DASH:PlayerState.FALL);
    }
}
