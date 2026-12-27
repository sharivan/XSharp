using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

public enum ChargedState
{
    FIRING = 0,
    SHOOTING = 1,
    HITTING = 2,
    EXPLODING = 3
}

public class BusterCharged : BusterWeapon, IFSMEntity<ChargedState>
{
    private Entity hitEntity;

    protected override XSharp.Engine.Content.PlayerWeaponKind Kind => XSharp.Engine.Content.PlayerWeaponKind.Charged;

    new public Player Shooter
    {
        get => (Player) base.Shooter;
        internal set => base.Shooter = value;
    }

    public ChargedState State
    {
        get => GetState<ChargedState>();
        set => SetState(value);
    }

    public bool Firing => State == ChargedState.FIRING;

    public bool Exploding => State == ChargedState.EXPLODING;

    public bool Hitting => State == ChargedState.HITTING;

    public BusterCharged()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        SpriteSheetName = "X Weapons";

        SetupStateArray<ChargedState>();
        RegisterState(ChargedState.FIRING, BeginFiring, Sequence("ChargedShotFiring"));
        RegisterState(ChargedState.SHOOTING, OnStartShooting, OnShooting, null, Sequence("ChargedShot"));
        RegisterState(ChargedState.HITTING, OnStartHitting, Sequence("ChargedShotHit"));
        RegisterState(ChargedState.EXPLODING, OnStartExploding, Sequence("ChargedShotExplode"));
    }

    public override FixedSingle GetGravity()
    {
        return FixedSingle.ZERO;
    }

    protected override FixedSingle GetBaseDamage()
    {
        return Profile.ChargedDamage;
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        Direction = InitialDirection ?? (Shooter.WallSliding ? Shooter.Direction.Oposite() : Shooter.Direction);
        CheckCollisionWithWorld = false;
        Velocity = Vector.NULL_VECTOR;

        SetState(ChargedState.FIRING);
    }

    private void BeginFiring(EntityState state, EntityState lastState)
    {
        PlayShotSound();
    }

    protected virtual void OnStartShooting(EntityState state, EntityState lastState)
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
        // $83:8CD4 writes the X1 slot speed once at launch. The later
        // $82:823E calls leave the preceding occupant's +$1C intact.
        if (UsesX1ShotSlot)
            return;
        Velocity = Direction == Direction.LEFT ? Profile.ChargedSpeed * Vector.LEFT_VECTOR : Profile.ChargedSpeed * Vector.RIGHT_VECTOR;
    }

    private void OnStartHitting(EntityState state, EntityState lastState)
    {
        if (hitEntity != null)
        {
            Box otherHitbox = hitEntity.Hitbox;
            Vector center = Hitbox.Center;
            FixedSingle x = Direction == Direction.RIGHT ? otherHitbox.Left : otherHitbox.Right;
            FixedSingle y = center.Y < otherHitbox.Top ? otherHitbox.Top : center.Y > otherHitbox.Bottom ? otherHitbox.Bottom : Origin.Y;
            Origin = (x, y);
        }

        if (!UsesX1ShotSlot)
            Velocity = Vector.NULL_VECTOR;
    }

    private void OnStartExploding(EntityState state, EntityState lastState)
    {
        Velocity = Vector.NULL_VECTOR;
    }

    public override void Reflect()
    {
        PlayReflectionSound();
        SetState(ChargedState.EXPLODING);
    }

    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        if (!enemy.Broke && enemy.Health > damage)
        {
            Damage = 0;
            BeginImpact(enemy);

            base.OnHit(enemy, damage);
        }
    }

    protected virtual void BeginImpact(Enemy enemy)
    {
        hitEntity = enemy;
        SetState(ChargedState.HITTING);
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
            SetState(ChargedState.SHOOTING);
        else if (Hitting || Exploding)
            KillOnNextFrame();
    }

    // Compatibility for the old, incorrectly registered firing end callback.
    // Restoring an in-flight shot must not replay its launch sound when it leaves FIRING.
    private void OnStartFiring(EntityState state)
    {
    }
}
