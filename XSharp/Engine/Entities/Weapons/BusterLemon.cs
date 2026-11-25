using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Consts;

namespace XSharp.Engine.Entities.Weapons;

public enum LemonState
{
    SHOOTING = 0,
    EXPLODING = 1
}

public class BusterLemon : BusterWeapon, IFSMEntity<LemonState>
{
    private bool reflected;

    protected override XSharp.Engine.Content.PlayerWeaponKind Kind => XSharp.Engine.Content.PlayerWeaponKind.Lemon;

    new public Player Shooter
    {
        get => (Player) base.Shooter;
        internal set => base.Shooter = value;
    }

    public LemonState State
    {
        get => GetState<LemonState>();
        set => SetState(value);
    }

    public bool DashLemon
    {
        get;
        internal set;
    }

    public BusterLemon()
    {
    }

    protected override void OnCreate()
    {
        base.OnCreate();

        SpriteSheetName = "X Weapons";

        SetupStateArray<LemonState>();
        RegisterState(LemonState.SHOOTING, OnStartShot, OnShooting, null, Sequence("LemonShot"));
        RegisterState(LemonState.EXPLODING, null, OnExploding, OnExploded, Sequence("LemonShotExplode"));
    }

    public override FixedSingle GetGravity()
    {
        return reflected && DashLemon && GetState<LemonState>() != LemonState.EXPLODING ? GRAVITY : FixedSingle.ZERO;
    }

    protected override Box GetHitbox()
    {
        return LEMON_HITBOX;
    }

    protected override Box GetCollisionBox()
    {
        return LEMON_HITBOX;
    }

    protected override FixedSingle GetBaseDamage()
    {
        return Profile.GetDamage(XSharp.Engine.Content.PlayerWeaponKind.Lemon, DashLemon);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();

        Direction = Shooter.WallSliding ? Shooter.Direction.Oposite() : Shooter.Direction;
        CheckCollisionWithWorld = false;
        Velocity = new Vector(Direction == Direction.LEFT ? (DashLemon ? -Profile.LemonMaximumSpeed : -Profile.LemonInitialSpeed) : (DashLemon ? Profile.LemonMaximumSpeed : Profile.LemonInitialSpeed), 0);

        SetState(LemonState.SHOOTING);
    }

    private void OnStartShot(EntityState state, EntityState lastState)
    {
        if (!Shooter.shootingCharged)
            PlayShotSound();
    }

    private void OnShooting(EntityState state, long frameCounter)
    {
        Velocity += new Vector(Velocity.X > 0 ? Profile.LemonAcceleration : -Profile.LemonAcceleration, 0);
        if (Velocity.X.Abs > Profile.LemonMaximumSpeed)
            Velocity = new Vector(Velocity.X > 0 ? Profile.LemonMaximumSpeed : -Profile.LemonMaximumSpeed, Velocity.Y);
    }

    private void OnExploding(EntityState state, long frameCounter)
    {
        Velocity = Vector.NULL_VECTOR;
    }

    private void OnExploded(EntityState state)
    {
        KillOnNextFrame();
    }

    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage);

        Explode(enemy);
    }

    public void Explode(Entity entity)
    {
        if (GetState<LemonState>() != LemonState.EXPLODING)
        {
            Damage = 0;

            if (entity != null)
            {
                Box otherHitbox = entity.Hitbox;
                Vector center = Hitbox.Center;
                FixedSingle x = Direction == Direction.RIGHT ? otherHitbox.Left : otherHitbox.Right;
                FixedSingle y = center.Y < otherHitbox.Top ? otherHitbox.Top : center.Y > otherHitbox.Bottom ? otherHitbox.Bottom : Origin.Y;
                Origin = (x, y);
            }

            Velocity = Vector.NULL_VECTOR;
            SetState(LemonState.EXPLODING);
        }
    }

    public override void Reflect()
    {
        if (!reflected && GetState<LemonState>() != LemonState.EXPLODING)
        {
            Damage = 0;
            reflected = true;
            Velocity = new Vector(-Velocity.X, LEMON_REFLECTION_VSPEED);
            PlayReflectionSound();
        }
    }

    protected override void OnDeath()
    {
        Shooter.shots--;
        base.OnDeath();
    }

    protected override void OnAnimationEnd(Animation animation)
    {
        base.OnAnimationEnd(animation);

        if (animation.Name != CurrentState.AnimationName)
            return;

        if (GetState<LemonState>() == LemonState.EXPLODING)
            KillOnNextFrame();
    }
}
