using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Consts;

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
    }

    private void OnStartFiring(EntityState state, EntityState lastState)
    {
        PlayShotSound();
    }

    private void OnStartShooting(EntityState state, EntityState lastState)
    {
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

        if (Firing)
            SetState(SemiChargedState.SHOOTING);
        else if (Hitting || Exploding)
            KillOnNextFrame();
    }
}
