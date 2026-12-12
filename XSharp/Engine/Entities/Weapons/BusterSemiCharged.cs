using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Gameplay.X1;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

public enum SemiChargedState
{
    FIRING = 0,
    SHOOTING = 1,
    HITTING = 2,
    EXPLODING = 3
}

public class BusterSemiCharged : BusterWeapon, IFSMEntity<SemiChargedState>
{
    private EntityReference<Entity> hitEntity;
    public byte? InitialX1GunPose { get; set; }

    protected override XSharp.Engine.Content.PlayerWeaponKind Kind => XSharp.Engine.Content.PlayerWeaponKind.SemiCharged;

    new public Player Shooter
    {
        get => (Player) base.Shooter;
        internal set => base.Shooter = value;
    }

    public Entity HitEntity => hitEntity;

    public SemiChargedState State
    {
        get => GetState<SemiChargedState>();
        set => SetState(value);
    }

    public bool Firing => GetState<SemiChargedState>() == SemiChargedState.FIRING;

    public bool Exploding => GetState<SemiChargedState>() == SemiChargedState.EXPLODING;

    public bool Hitting => GetState<SemiChargedState>() == SemiChargedState.HITTING;

    public BusterSemiCharged()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        SpriteSheetName = "X Weapons";

        SetupStateArray<SemiChargedState>();
        RegisterState(SemiChargedState.FIRING, OnStartFiring, Sequence("SemiChargedShotFiring"));
        RegisterState(SemiChargedState.SHOOTING, OnStartShooting, OnShooting, null, Sequence("SemiChargedShot"));
        RegisterState(SemiChargedState.HITTING, OnStartHitting, Sequence("SemiChargedShotHit"));
        RegisterState(SemiChargedState.EXPLODING, OnStartExploding, Sequence("SemiChargedShotExplode"));
    }

    public override FixedSingle GetGravity()
    {
        return FixedSingle.ZERO;
    }

    protected override FixedSingle GetBaseDamage()
    {
        return Profile.SemiChargedDamage;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        Direction = Shooter.WallSliding ? Shooter.Direction.Oposite() : Shooter.Direction;
        CheckCollisionWithWorld = false;
        Velocity = Vector.NULL_VECTOR;

        SetState(SemiChargedState.FIRING);
        if (InitialX1GunPose is byte pose)
        {
            DefaultDirection = Direction.RIGHT;
            Origin = X1ArmBusterControl.GunOrigin(Shooter.Origin, pose, Direction == Direction.RIGHT);
        }
    }

    // X1 $81:A34A follows only the muzzle X until the launch flag.
    // $81:A377 starts moving on the following update.
    protected override void OnFrame()
    {
        // Let Entity consume a scheduled removal before another bounds check
        // can postpone it by one frame.
        if (frameToKill > 0 && LifecycleFrame >= frameToKill)
        {
            base.OnFrame();
            return;
        }
        if (InitialX1GunPose is byte pose && (Firing || State == SemiChargedState.SHOOTING))
        {
            if (FrameCounter < 10)
            {
                var muzzle = X1ArmBusterControl.GunOrigin(Shooter.Origin, pose, Direction == Direction.RIGHT, Origin);
                Origin = FrameCounter == 0 ? muzzle : new Vector(muzzle.X, Origin.Y);
            }
            else
            {
                if (Firing)
                    SetState(SemiChargedState.SHOOTING);
                Origin += Velocity;
                if (HasLeftX1Viewport())
                {
                    Damage = 0;
                    Visible = false;
                    KillOnNextFrame();
                }
            }
        }
        base.OnFrame();
    }

    protected override void DoPhysics()
    {
        if (!InitialX1GunPose.HasValue)
            base.DoPhysics();
    }

    // At X1 fight contact the projectile and the target share a single
    // integer X coordinate. Keep the drawn hitbox and widen only the query.
    protected override Box GetTouchingBox()
    {
        Box box = base.GetTouchingBox();
        return InitialX1GunPose.HasValue
            ? new Box(box.Origin, box.Mins - new Vector(1, 1), box.Maxs + new Vector(1, 1))
            : box;
    }

    protected override bool CheckTouching(Entity entity)
    {
        if (InitialX1GunPose.HasValue && entity is Enemy { OwnsWeaponCollisionPass: false } enemy)
        {
            const BoxSide closed = BoxSide.BORDERS | BoxSide.INNER;
            var shot = Hitbox.RoundOriginToFloor();
            for (int i = 0; i < enemy.HitboxPartCount; i++)
                if (shot.IsOverlaping(enemy.GetHitboxPart(i).RoundOriginToFloor(), closed, closed))
                    return true;
            return false;
        }
        return base.CheckTouching(entity);
    }

    // $86:BE21..BE34, signed X offsets mirrored for a right-facing shot.
    protected override Box GetHitbox() => !InitialX1GunPose.HasValue ? base.GetHitbox() : FrameCounter switch
    {
        < 2 => new((0, 5), (-9, -9), (9, 9)),
        < 4 => new((0, 0), (-13, -13), (13, 13)),
        < 6 => new((1, 0), (-16, -9), (16, 9)),
        < 10 => new((6, 0), (-19, -9), (19, 9)),
        _ => new((5, 0), (-22, -12), (22, 12))
    };

    private void OnStartFiring(EntityState state, EntityState lastState)
    {
        PlayShotSound();
    }

    private void OnStartShooting(EntityState state, EntityState lastState)
    {
        if (InitialX1GunPose.HasValue)
        {
            Velocity = 6 * (Direction == Direction.LEFT ? Vector.LEFT_VECTOR : Vector.RIGHT_VECTOR);
            return;
        }
        if (Direction == Direction.LEFT)
        {
            Origin += 14 * Vector.LEFT_VECTOR;
            Velocity = Profile.ChargedInitialSpeed * Vector.LEFT_VECTOR;
        }
        else
        {
            Origin += 14 * Vector.RIGHT_VECTOR;
            Velocity = Profile.ChargedInitialSpeed * Vector.RIGHT_VECTOR;
        }
    }

    private void OnShooting(EntityState state, long frameCounter)
    {
        if (InitialX1GunPose.HasValue)
            return;
        Velocity += new Vector(Velocity.X > 0 ? Profile.LemonAcceleration : -Profile.LemonAcceleration, 0);
        if (Velocity.X.Abs > Profile.LemonMaximumSpeed)
            Velocity = new Vector(Velocity.X > 0 ? Profile.LemonMaximumSpeed : -Profile.LemonMaximumSpeed, Velocity.Y);
    }

    private void OnStartHitting(EntityState state, EntityState lastState)
    {
        if (HitEntity != null)
        {
            Box otherHitbox = HitEntity.Hitbox;
            Vector center = Hitbox.Center;
            FixedSingle x = Direction == Direction.RIGHT ? otherHitbox.Left : otherHitbox.Right;
            FixedSingle y = center.Y < otherHitbox.Top ? otherHitbox.Top : center.Y > otherHitbox.Bottom ? otherHitbox.Bottom : Origin.Y;
            Origin = (x, y);
        }

        Velocity = Vector.NULL_VECTOR;
    }

    private void OnStartExploding(EntityState state, EntityState lastState)
    {
        Velocity = Vector.NULL_VECTOR;
    }

    public override void Reflect()
    {
        PlayReflectionSound();
        SetState(SemiChargedState.EXPLODING);
    }

    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        if (!enemy.Broke && enemy.Health > damage)
        {
            Damage = 0;
            hitEntity = enemy;
            SetState(SemiChargedState.HITTING);

            base.OnHit(enemy, damage);
        }
    }

    protected override void OnDeath()
    {
        Shooter.shots--;
        Shooter.shootingCharged = false;

        base.OnDeath();
    }

    protected override void OnAnimationEnd(Animation animation)
    {
        base.OnAnimationEnd(animation);

        if (animation.Name != CurrentState.AnimationName)
            return;

        if (Firing && !InitialX1GunPose.HasValue)
            SetState(SemiChargedState.SHOOTING);
        else if (Hitting || Exploding)
            KillOnNextFrame();
    }
}
