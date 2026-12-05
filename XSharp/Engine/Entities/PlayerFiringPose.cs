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
        else if(Shooting&&++shotFrameCounter>Consts.SHOT_DURATION)
        {Shooting=false;RefreshAnimation();}
    }
}
