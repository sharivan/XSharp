using XSharp.Engine.Content;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;
namespace XSharp.Engine.Entities;

public partial class Player
{
    // $01:8BA0 and $01:BF62 sample the same player image after movement.
    // A reservation can precede the switch from the plain to the firing row.
    private byte? X3WalkOrDashGunImage => HorizontalDashPresentation is { Game: OriginalGame.X3 } dash
        ? (byte)(dash.Image < 57 ? dash.Image + 3 : dash.Image)
        : Physics is MegaManX3PhysicsProfile && WalkingPresentationTicks.HasValue
            ? (byte)(13 + x1WalkGunFrame) : null;

    // $04:9F51, $04:8958 and $04:8837 select the ladder, slide and kick
    // firing rows. $01:8BA0 samples the image and facing after player motion.
    internal (byte Image, Direction Facing)? X3ContactShot
    {
        get
        {
            if (Physics is not MegaManX3PhysicsProfile || !Engine.PlayerProfile.UsesLegacyVisualProjection ||
                nativeArmFiring?.Active == true)
                return null;
            if (OnLadderOnly)
                return (74, PressingLeft ? Direction.LEFT : PressingRight ? Direction.RIGHT : Direction);
            if (WallJumping && WallJumpAge >= 2)
                return WallJumpAge > Physics.WallJumpDuration ? null : ((byte)(WallJumpAge < 5 ? 47 : 48), Direction);
            if (!WallSliding && !(wallKickFromSlide && WallJumpAge == 1))
                return null;
            // The request advances the outgoing slide cell once more.
            // $04:89B2 has already flipped the facing on that path, before
            // $01:8BA0 reads it. Only a continuing slide uses the stored wall.
            int age = wallSlideFrameCounter + WallJumpAge;
            byte image = (byte)(age < 6 ? 44 : age < 12 ? 45 : 46);
            if (!WallSliding)
                return (image, Direction);
            var wall = WallSlideDirection;
            return (image, age < 6 ? wall : wall.Oposite());
        }
    }

    internal bool TryGetMotionGunOrigin(Direction direction, out Vector gun)
    {
        gun = default;
        if (!Engine.PlayerProfile.UsesLegacyVisualProjection) return false;
        // The X3 arm routine can own the gun while the movement controller
        // still reports FALL. $01:8BA0 samples the arm image on every tick.
        if (nativeArmFiring is { Active: true, Game: OriginalGame.X3 } arm)
            return Players.X3BusterControl.TryGunOrigin(ArmAttachmentOrigin, arm.Image, direction == Direction.RIGHT, out gun, PlayingX3Zero);
        if ((X3ContactShot?.Image ?? X3WalkOrDashGunImage) is byte pose)
            return Players.X3BusterControl.TryGunOrigin(ArmAttachmentOrigin, pose, direction == Direction.RIGHT, out gun, PlayingX3Zero);
        if (ArmorAirDashUsesDashPose) return false;
        // $01:8BA0 uses the firing image at the end of the player update.
        if (Physics is MegaManX3PhysicsProfile && AirPresentation is { } air)
        {
            byte image = air.Image < 0x20 ? (byte)(air.Image + 9) : air.Image;
            return Players.X3BusterControl.TryGunOrigin(Origin, image, direction == Direction.RIGHT, out gun, PlayingX3Zero);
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
    internal (Vector Origin, Direction Facing) X3WeaponLaunch(Vector reserved, Direction direction, byte? storedArmImage = null)
    {
        if (!armMotionIntegrated || !Engine.UpdatePlayerPhysicsBeforeActors ||
            storedArmImage == null && Engine.PlayerProfile.SourceGame != OriginalGame.X3)
            return (reserved, direction);

        // An equipped arm keeps the accepted image and direction even when
        // the player enters a wall slide between reservation and dispatch.
        var contact = storedArmImage == null ? X3ContactShot : null;
        direction = contact?.Facing ?? direction;
        byte image = storedArmImage ?? contact?.Image ?? X3WalkOrDashGunImage ?? (Shooting && Physics is MegaManX3PhysicsProfile && AirPresentation is { } air
            ? air.Image : X3ArmGunPose);
        return Players.X3BusterControl.TryGunOrigin(ArmAttachmentOrigin, image, direction == Direction.RIGHT, out var gun, PlayingX3Zero)
            ? (gun + (reserved - reserved.RoundToFloor()), direction)
            : (reserved, direction);
    }

    [XSharp.Serialization.NotSerializable]
    private byte? x2ControllerGunPose;

    [XSharp.Serialization.NotSerializable]
    private byte? x2ControllerDashPose;

    // $08:9CBA/9D59 read the script before testing Jump, support or release.
    // $2F:A614 and $2F:A62A both hold flags 0, 1, 2 for 2, 1, 1 updates.
    // Stop uses fixed selector $17 from its first controller tick.
    public byte? X2DashGunPose => Physics is MegaManX2PhysicsProfile ? x2ControllerDashPose ?? ReadHorizontalDashPose() : null;

    private byte? ReadHorizontalDashPose()
    {
        if (Physics is not (StrictMegaManXPhysicsProfile or MegaManX2PhysicsProfile or MegaManX3PhysicsProfile) ||
            !Engine.PlayerProfile.UsesLegacyVisualProjection)
            return null;
        if (Physics is not StrictMegaManXPhysicsProfile && armorAirDashControl is { Active: true, Upward: false })
            return RecoveringAirDash ? (byte)46 : X2DashPose(16 - ArmorAirDashState.Timer);
        if (PostDashing)
            return 46;
        if (!Dashing)
            return null;
        // Direct entry into the sustained state has no startup counter.
        return DashingOnly && dashFrameCounter == 0 ? (byte)44 : X2DashPose(dashFrameCounter);
    }

    private static byte X2DashPose(int elapsed) => elapsed switch
    {
        <= 1 => 38,
        2 => 40,
        3 => 42,
        _ => 44
    };

    // $08:97D8 samples the walk flag before testing jump, support or direction.
    // The weapon pass uses this phase even if the displayed pose has advanced.
    private byte? ReadX2GroundGunPose()
    {
        if (Physics is not MegaManX2PhysicsProfile || !Engine.PlayerProfile.UsesLegacyVisualProjection ||
            ArmorAirDashUsesDashPose || WallJumping)
            return null;
        return state switch
        {
            // $08:BFAD tests the inclusive threshold for the +73 selector.
            PlayerState.STAND => Health <= Engine.HealthCapacity.Floor() / 4 ? (byte)60 : (byte)0,
            PlayerState.PRE_WALK => 58,
            PlayerState.WALK => (byte)(18 + 2 * x1WalkGunFrame),
            PlayerState.LAND => landingFramesRemaining == 1 ? (byte)16 : (byte)14,
            _ => null
        };
    }

    [XSharp.Serialization.NotSerializable]
    private byte? x2ControllerGroundPose;

    public byte? X2GroundGunPose => x2ControllerGunPose.HasValue ? null : x2ControllerGroundPose ?? ReadX2GroundGunPose();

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

    // The slide tests the firing request before advancing its animation, but
    // $08:9BED publishes the new facing afterwards. On the sixth update these
    // deliberately refer to different entries of the same animation.
    [XSharp.Serialization.NotSerializable]
    private (byte Pose, Direction Facing)? x2ControllerContact;

    public (byte Pose, Direction Facing)? X2ContactShot => x2ControllerContact ?? ReadX2ContactShot();

    private (byte Pose, Direction Facing)? ReadX2ContactShot()
    {
        if (Physics is not MegaManX2PhysicsProfile || !Engine.PlayerProfile.UsesLegacyVisualProjection)
            return null;
        // $08:9ADC uses the fixed $1B selector during preparation. Once
        // launched, $08:9B23 adds the terminal flag of the kick script.
        if (WallJumping || state == PlayerState.WALL_JUMP)
            return WallJumpAge > Physics.WallJumpDuration ? null : ((byte)(WallJumpAge < 5 ? 54 : 56), Direction);
        if (WallSliding)
        {
            byte pose = wallSlideFrameCounter switch { < 6 => 48, < 12 => 50, _ => 52 };
            return (pose, NextX23WallFacing(WallSlideDirection));
        }
        // $08:B31C chooses the direction from input before allocating $22.
        if (OnLadderOnly)
            return (68, PressingLeft ? Direction.LEFT : PressingRight ? Direction.RIGHT : Direction);
        return null;
    }

    internal Direction X2ShotDirection => X2ContactShot?.Facing ?? (WallSliding ? Direction.Oposite() : Direction);

    internal byte? CaptureX2GunPose()
    {
        if (Physics is not MegaManX2PhysicsProfile || !Engine.PlayerProfile.UsesLegacyVisualProjection)
            return null;
        if (X2ContactShot is { } contact) return contact.Pose;
        return X2DashGunPose ?? x2ControllerGunPose ?? X2GroundGunPose ?? X2AirGunPose();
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
            // $08:B781 publishes the controller flag before changing animation.
            // Reserve the same socket used on dispatch and by $01:9A7E on the chain.
            if (CaptureX2GunPose() is byte pose)
                return X2BusterControl.GunOrigin(Origin, pose, X2ShotDirection == Direction.RIGHT);
            var direction = X3ContactShot?.Facing ?? (WallSliding ? Direction.Oposite() : Direction);
            if (TryGetMotionGunOrigin(direction, out var gun)) return gun;
            var offset=GetShotOrigin()+new Vector(Consts.LEMON_HITBOX.Width*.5,Consts.LEMON_HITBOX.Height*.5);
            return direction==Direction.RIGHT?Hitbox.RightTop+offset:Hitbox.LeftTop+new Vector(-offset.X,offset.Y);
        }
    }
}
