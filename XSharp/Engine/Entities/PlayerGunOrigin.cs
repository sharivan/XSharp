using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
namespace XSharp.Engine.Entities;

public partial class Player
{
    /// <summary>The shared X atlas uses X2's air gun poses. Choose the visible
    /// firing pose, not a fixed offset from the gameplay collision rectangle.
    /// Custom sprite sheets retain their existing attachment policy.</summary>
    internal bool TryGetAirborneGunOrigin(Direction direction,out Vector gun)
    {
        gun=default;
        if(!Engine.PlayerProfile.UsesLegacyVisualProjection||ArmorAirDashUsesDashPose)return false;
        // $01:8BA0 uses the firing image at the end of the player update.
        if (Physics is MegaManX3PhysicsProfile && AirPresentation is { } air)
        {
            byte image = air.Image < 0x20 ? (byte)(air.Image + 9) : air.Image;
            return Players.X3BusterControl.TryGunOrigin(Origin, image, direction == Direction.RIGHT, out gun);
        }
        int frame=System.Math.Max(0,CurrentAnimation?.CurrentFrame??0);
        int pair=state switch
        {
            PlayerState.JUMP=>1+System.Math.Min(frame,1),
            PlayerState.GOING_UP=>3,
            PlayerState.FALL=>frame==0?4:6,
            PlayerState.WALL_JUMP=>26+System.Math.Min(frame,1),
            _=>-1
        };
        if(pair<0)return false;
        gun=X2BusterControl.GunOrigin(Origin,(byte)(pair*2),direction==Direction.RIGHT);
        return true;
    }
    internal Vector FiringGunOrigin
    {
        get
        {
            var direction=WallSliding?Direction.Oposite():Direction;
            if(TryGetAirborneGunOrigin(direction,out var gun))return gun;
            var offset=GetShotOrigin()+new Vector(Consts.LEMON_HITBOX.Width*.5,Consts.LEMON_HITBOX.Height*.5);
            return direction==Direction.RIGHT?Hitbox.RightTop+offset:Hitbox.LeftTop+new Vector(-offset.X,offset.Y);
        }
    }
}
