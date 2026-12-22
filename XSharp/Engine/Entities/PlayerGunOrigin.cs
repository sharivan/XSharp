using XSharp.Engine.Content;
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
    // X3 $01:8BA0 reads the player image and coordinates in the weapon pass.
    // Only the integer bytes are written. The slot keeps both subpixels.
    internal Vector X3WeaponLaunchOrigin(Vector reserved, Direction direction)
    {
        if (!armMotionIntegrated || !Engine.UpdatePlayerPhysicsBeforeActors ||
            Engine.PlayerProfile.SourceGame != OriginalGame.X3)
            return reserved;

        byte image = Shooting && Physics is MegaManX3PhysicsProfile && AirPresentation is { } air
            ? air.Image : X3ArmGunPose;
        return Players.X3BusterControl.TryGunOrigin(ArmAttachmentOrigin, image, direction == Direction.RIGHT, out var gun)
            ? gun + (reserved - reserved.RoundToFloor())
            : reserved;
    }

    [XSharp.Serialization.NotSerializable]
    private byte? x2ControllerGunPose;

    // $08:B781 stores twice the sum of the controller base and the animation
    // flag in +3C. The player may change actions before the weapon is dispatched.
    private byte? X2AirGunPose()
    {
        if (Physics is not MegaManX2PhysicsProfile || ArmorAirDashUsesDashPose) return null;
        // $2F:A517/A5C8 and $2F:A52A/A5D3 hold flags 0,1,2 for four updates
        // each. Fall flag 1 has its own muzzle despite the two-cell atlas.
        if (Falling) return (byte)(8 + 2 * (x1FallGunAge / 4));
        if (jumping && !WallJumping && (NormalJumping || GoingUp))
            return (byte)(2 + 2 * System.Math.Clamp(JumpScriptAge / 4, 0, 2));
        return state switch
        {
            PlayerState.JUMP => 2,
            PlayerState.GOING_UP => 6,
            _ => null
        };
    }

    internal byte? CaptureX2GunPose()
    {
        if (Physics is not MegaManX2PhysicsProfile || !Engine.PlayerProfile.UsesLegacyVisualProjection)
            return null;
        if (ArmorAirDashUsesDashPose) return 44;
        if (state == PlayerState.PRE_DASH) return 40;
        if (state == PlayerState.DASH) return 44;
        return x2ControllerGunPose ?? X2AirGunPose();
    }

    internal Vector X2WeaponLaunchOrigin(Vector reserved, Direction direction, byte? pose)
    {
        if (!armMotionIntegrated || !Engine.UpdatePlayerPhysicsBeforeActors || pose == null)
            return reserved;

        // $01:892B reads the integrated X/Y but writes only the integer words.
        var origin = X2BusterControl.GunOrigin(ArmAttachmentOrigin, pose.Value, direction == Direction.RIGHT);
        return Engine.UseOriginalObjectSlots ? origin + (reserved - reserved.RoundToFloor()) : origin;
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
