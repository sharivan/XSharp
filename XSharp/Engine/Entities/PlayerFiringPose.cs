namespace XSharp.Engine.Entities;
public partial class Player
{
    private void AdvanceWeaponFiringPoseClock()
    {
        if(Engine.HasPlayerFiringPoseSource(this))
        {
            // X2 C43E synthesizes Shot while Strike Chain's1F35 ownership is
            // active. Retain the pose without synthesizing another projectile.
            shotFrameCounter=0;
            if(!Shooting){Shooting=true;RefreshAnimation();}
        }
        else if (Shooting)
        {
            // X2 $08:9CCC -> $B9C8 prepares the jump before $B930 can
            // decrement +$50. Walking jumps that already moved still tick.
            // The wall-kick release at $9B8B also returns before $B930.
            if (Physics is MegaManX2PhysicsProfile && Engine.PlayerBuster is Players.MegaManX2BusterProfile &&
                Engine.SelectedSpecialWeapon == null &&
                (NormalJumping && jumping && !WallJumping && JumpScriptAge == 0 || X2WallKickFallRequest))
                return;

            if (++shotFrameCounter > Consts.SHOT_DURATION)
            {
                Shooting = false;
                RefreshAnimation();
            }
        }
    }
}
