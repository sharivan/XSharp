using XSharp.Gameplay.X2;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
namespace XSharp.Engine.Entities;

public partial class Player
{
    internal void BeginSpeedBurnerAction() => Shooting = false;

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
            jumping=true;baseHSpeed=FixedSingle.FromSubpixels(X2SpeedBurnerDashControl.Speed);
            Velocity=(incoming.X,-GetInitialJumpSpeed());SetState(PlayerState.JUMP,0);
            Engine.TryPlayPlayerJumpSound(false);
            return new(Velocity,Vector.NULL_VECTOR,PlayerState.JUMP);
        }
        bool grounded=reason==SpeedBurnerExit.GroundRecovery;
        Velocity=grounded?Vector.NULL_VECTOR:reason==SpeedBurnerExit.SupportLost?incoming:incoming.YVector;
        SetState(grounded?PlayerState.POST_DASH:PlayerState.FALL,0);
        return new(Velocity,Vector.NULL_VECTOR,grounded?PlayerState.POST_DASH:PlayerState.FALL);
    }
}
