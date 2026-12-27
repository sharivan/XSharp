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
            // Wall-kick release at $9B8B and landing completion at $99B0
            // also return before $B930.
            if (Physics is MegaManX2PhysicsProfile && Engine.PlayerBuster is Players.MegaManX2BusterProfile &&
                Engine.SelectedSpecialWeapon == null)
            {
                if (shotFrameCounter == 0)
                    CaptureX2WalkResumeShot();
                if (NormalJumping && jumping && !WallJumping && JumpScriptAge == 0 ||
                    X2WallKickFallRequest || X2LandingIdleRequest || X2GroundRequestPresentation.HasValue)
                    return;
            }

            if (++shotFrameCounter > Consts.SHOT_DURATION)
            {
                bool restartIdle = X2StandingBuster && !x1RequestImage.HasValue;
                Shooting = false;
                RefreshAnimation();
                // $08:B95F selects the idle row and returns before an
                // animation advance. Never carry the shot's atlas index.
                if (restartIdle && CurrentAnimationName == "Stand")
                    HoldX2StandingCell();
            }
            else if (shotFrameCounter == 1 && X2StandingBuster && !x1RequestImage.HasValue)
            {
                // $08:B79A also restarts the firing row on a second shot.
                HoldX2StandingCell();
            }
        }
    }
}
