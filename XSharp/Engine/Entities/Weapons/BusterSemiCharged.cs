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

        Direction = InitialDirection ?? (Shooter.WallSliding ? Shooter.Direction.Oposite() : Shooter.Direction);
        CheckCollisionWithWorld = false;
        Velocity = Vector.NULL_VECTOR;

        pendingX1Impact = null;
        x1Pierced = InitialX1GunPose.HasValue ? false : null;
        x1ContactAge = 0;
        x1ImpactTicks = 0;
        x1Reflected = false;
        SetState(SemiChargedState.FIRING);
        if (InitialX1GunPose is byte pose)
        {
            DefaultDirection = Direction.RIGHT;
            // $81:A304 initializes the speed before the muzzle begins to move.
            if (UsesX1ShotSlot)
                Velocity = Direction == Direction.LEFT ? (-6, 0) : (6, 0);
            Origin = X1ArmBusterControl.GunOrigin(X1GunAnchor, pose, Direction == Direction.RIGHT);
        }
    }

    // X1 $81:A34A follows only the muzzle X until the launch flag.
    // $81:A377 starts moving on the following update.
    private byte x1ContactAge;
    private Vector? pendingX1Impact;
    private byte x1ImpactTicks;
    private const byte ReflectionTicks = 14;
    [XSharp.Serialization.NamedSnapshotOnly]
    private bool x1Reflected;
    // $84:9E9D selects phase six for one weapon visit. Older snapshots
    // carry no such result, and must not imply an ordinary flight phase.
    [XSharp.Serialization.NamedSnapshotOnly]
    private bool? x1Pierced;
    internal bool? X1Pierced => x1Pierced;
    internal Vector? PendingX1Impact => pendingX1Impact;
    internal byte X1ImpactTicks => x1ImpactTicks;
    internal byte X1ContactAge => x1ContactAge;

    protected override void OnFrame()
    {
        // $81:A368 selects the collision record once per weapon update.
        // Actor-owned passes run after Entity increments FrameCounter.
        if (InitialX1GunPose.HasValue)
        {
            x1Pierced = false; // $81:A320 resumes the same action.
            if (!pendingX1Impact.HasValue && (Firing || State == SemiChargedState.SHOOTING))
                x1ContactAge = (byte)System.Math.Min(FrameCounter, 10);
        }
        // Let Entity consume a scheduled removal before another bounds check
        // can postpone it by one frame.
        if (frameToKill > 0 && LifecycleFrame >= frameToKill)
        {
            base.OnFrame();
            return;
        }
        // X1 $81:A3D9 consumes the saved contact on the following update,
        // writing only the pixel words. The fractional bytes survive slot reuse.
        if (pendingX1Impact is Vector point)
        {
            pendingX1Impact = null;
            AdvanceX1ShotExclusion(); // $81:A3A9 or $81:A3DB
            Origin = WithX1ShotFractions(point);
            if (x1Reflected)
            {
                var speed = Velocity;
                SetState(SemiChargedState.EXPLODING);
                Velocity = speed;
                x1ImpactTicks = ReflectionTicks;
            }
            else
            {
                SetState(SemiChargedState.HITTING);
                x1ImpactTicks = 10;
            }
        }
        else if ((Hitting || x1Reflected) && x1ImpactTicks > 0)
        {
            // Rev 1 $80:D439 samples +5/+8 on every weapon dispatch.
            // The first response writes Origin above. The stationary
            // visits still replace the previous position at +$22/+$24.
            if (UsesX1ShotSlot)
                LastOrigin = Origin;
            if (--x1ImpactTicks == 0)
            {
                Kill();
                return;
            }
        }
        else if (InitialX1GunPose is byte pose && (Firing || State == SemiChargedState.SHOOTING))
        {
            if (FrameCounter < 10)
            {
                var muzzle = X1ArmBusterControl.GunOrigin(X1GunAnchor, pose, Direction == Direction.RIGHT, Origin);
                Origin = FrameCounter == 0 ? muzzle : new Vector(muzzle.X, Origin.Y);
            }
            else
            {
                if (Firing)
                    SetState(SemiChargedState.SHOOTING);
                Origin += Velocity;
                if (HasLeftX1Viewport())
                {
                    // $81:A331..A339 excludes the shot on this visit, before
                    // the next weapon dispatch actually releases the slot.
                    SetX1ShotExclusion(4);
                    Damage = 0;
                    Visible = false;
                    KillOnNextFrame();
                }
            }
        }
        base.OnFrame();
    }

    protected override void RenderAnimation(IRenderTarget target, Animation animation)
    {
        if (Engine.Editing || !InitialX1GunPose.HasValue || FrameCounter < 1)
        {
            base.RenderAnimation(target, animation);
            return;
        }

        // $81:A304 selects the muzzle image before the first movement.
        // $81:A377 advances the flight script on the launch update itself,
        // while $81:A3D9 leaves the first impact duration untouched.
        if (Firing)
            animation.RenderFrame(target, (int)(FrameCounter - 1));
        else if (State == SemiChargedState.SHOOTING)
            animation.RenderFrame(target, (int)((FrameCounter - 10) % 6));
        else if (Hitting && x1ImpactTicks > 0)
            animation.RenderFrame(target, 10 - x1ImpactTicks);
        else if (x1Reflected && Exploding && x1ImpactTicks > 0)
            animation.RenderFrame(target, System.Math.Min(5, (ReflectionTicks - x1ImpactTicks) / 2));
        else
            base.RenderAnimation(target, animation);
    }

    protected override void DoPhysics()
    {
        if (!InitialX1GunPose.HasValue)
            base.DoPhysics();
    }

    protected override bool UsesClosedX1Contact => InitialX1GunPose.HasValue;

    // $86:BE21..BE34, signed X offsets mirrored for a right-facing shot.
    protected override Box GetHitbox() => !InitialX1GunPose.HasValue ? base.GetHitbox() : x1ContactAge switch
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
        if (!InitialX1GunPose.HasValue && HitEntity != null)
        {
            Box otherHitbox = HitEntity.Hitbox;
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

    public override void ReflectFrom(Enemy target)
    {
        if (!InitialX1GunPose.HasValue)
        {
            Reflect();
            return;
        }

        // $84:9EEE blocks further receivers immediately. $81:A39B
        // replaces the position only on the next dispatch.
        Damage = 0;
        x1Reflected = true;
        var point = X1ContactPoint(target);
        pendingX1Impact = point;
        RetainX1ShotPoint(point, exclude: true);
        PlayReflectionSound();
    }

    public override void Reflect()
    {
        PlayReflectionSound();
        SetState(SemiChargedState.EXPLODING);
    }

    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        // $84:9ECE passes the intersected part to $84:A54E, including
        // on a lethal contact that leaves the shot in flight.
        Vector? point = InitialX1GunPose.HasValue ? X1ContactPoint(enemy) : null;
        if (point is { } hit && damage > 0 && !enemy.Broke && !enemy.Invincible)
        {
            bool lethal = enemy.Health <= damage;
            x1Pierced = lethal;
            if (UsesX1ShotSlot)
                RetainX1ShotPoint(hit, !lethal);
        }
        if (!enemy.Broke && enemy.Health > damage)
        {
            Damage = 0;
            hitEntity = enemy;
            if (point.HasValue)
                pendingX1Impact = point;
            else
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
        if (x1Reflected) return;
        base.OnAnimationEnd(animation);

        if (animation.Name != CurrentState.AnimationName)
            return;

        if (Firing && !InitialX1GunPose.HasValue)
            SetState(SemiChargedState.SHOOTING);
        else if (Hitting && !InitialX1GunPose.HasValue || Exploding)
            KillOnNextFrame();
    }
}
