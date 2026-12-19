using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Gameplay.X1;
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
    private bool pendingDashReflection;
    private long reflectionSetupFrame = -1;

    /// <summary>Native gun attachment captured at the firing request. Its presence
    /// also selects X1 shot-slot motion and impact handling after a restore.
    /// Direct callers may retain an explicitly supplied world origin.</summary>
    [field: XSharp.Serialization.NamedSnapshotOnly]
    public byte? InitialX1GunPose { get; set; }

    [XSharp.Serialization.NamedSnapshotOnly]
    private long? nativeInitializationFrame;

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

    private Vector? pendingImpact;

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
        pendingImpact = null;

        Direction = InitialDirection ?? (Shooter.WallSliding ? Shooter.Direction.Oposite() : Shooter.Direction);
        nativeInitializationFrame = InitialX1GunPose.HasValue && Profile is XSharp.Engine.Players.MegaManXBusterProfile
            ? Engine.FrameCounter : null;
        if (nativeInitializationFrame.HasValue)
            Origin = X1ArmBusterControl.GunOrigin(Shooter.RequestedPhysicsOrigin, InitialX1GunPose.Value, Direction == Direction.RIGHT);
        CheckCollisionWithWorld = false;
        Velocity = new Vector(Direction == Direction.LEFT ? (DashLemon ? -Profile.LemonMaximumSpeed : -Profile.LemonInitialSpeed) : (DashLemon ? Profile.LemonMaximumSpeed : Profile.LemonInitialSpeed), 0);

        SetState(LemonState.SHOOTING);
    }

    protected internal override int GetSpawnPriority(System.Collections.Generic.IReadOnlyList<Sprite> sprites)
    {
        // X1 submits the earlier charged shot in front of later pellets.
        if (UsesX1Impact)
            for (int i = 0; i < sprites.Count; i++)
                if (sprites[i] is X1FullCharge or X1LemonImpact)
                    return i;

        return base.GetSpawnPriority(sprites);
    }

    private void OnStartShot(EntityState state, EntityState lastState)
    {
        if (!Shooter.shootingCharged)
            PlayShotSound();
    }

    private void OnShooting(EntityState state, long frameCounter)
    {
        if (nativeInitializationFrame == Engine.FrameCounter)
            return;
        Velocity += new Vector(Velocity.X > 0 ? Profile.LemonAcceleration : -Profile.LemonAcceleration, 0);
        if (!Profile.ClampLemonSpeedAfterMovement || reflected || DashLemon)
            ClampSpeed();
    }

    private void ClampSpeed()
    {
        if (Velocity.X.Abs > Profile.LemonMaximumSpeed)
            Velocity = new Vector(Velocity.X > 0 ? Profile.LemonMaximumSpeed : -Profile.LemonMaximumSpeed, Velocity.Y);
    }

    protected override void DoPhysics()
    {
        // $81:A2C4 transfers an impact to the effects pool without another
        // movement step. The speed remains in the vacated player shot slot.
        if (State == LemonState.EXPLODING && UsesX1Impact && UsesX1ShotSlot)
            return;
        if (nativeInitializationFrame == Engine.FrameCounter || pendingDashReflection ||
            reflectionSetupFrame == Engine.FrameCounter)
            return;
        // X1 $81:A25F..A285 calls the signed accelerator/mover before capping
        // +1A. Keep the displacement's overshoot, then expose the capped speed
        // to later actor passes. Other profiles and reflected shots retain
        // their existing integration policy.
        base.DoPhysics();
        if (Profile.ClampLemonSpeedAfterMovement && !reflected && !DashLemon && State == LemonState.SHOOTING)
            ClampSpeed();
        // $81:A287 releases the slot in this same update, before enemy AI.
        if ((UsesX1Impact || reflected && UsesNativeDashMotion) && State == LemonState.SHOOTING && HasLeftX1Viewport())
            Kill();
    }

    protected override void OnPostThink()
    {
        base.OnPostThink();
        if (nativeInitializationFrame == Engine.FrameCounter && InitialX1GunPose is { } pose)
            Origin = WithX1ShotFractions(X1ArmBusterControl.GunOrigin(X1GunAnchor, pose, Direction == Direction.RIGHT));
    }

    private void OnExploding(EntityState state, long frameCounter)
    {
        Velocity = Vector.NULL_VECTOR;
    }

    private bool UsesNativeDashMotion => DashLemon && InitialX1GunPose.HasValue &&
        Profile is XSharp.Engine.Players.MegaManXBusterProfile && Engine.UpdatePlayerPhysicsBeforeActors;

    private bool UsesNativeDashImpact => UsesNativeDashMotion && !reflected;

    private bool UsesX1Impact => Profile is XSharp.Engine.Players.MegaManXBusterProfile && (!DashLemon || UsesNativeDashImpact) && !reflected;

    protected override bool CheckTouching(Entity entity) =>
        UsesX1Impact && entity is Enemy { OwnsWeaponCollisionPass: false } enemy && enemy is IX1BusterTarget
            ? CanHit(enemy) : base.CheckTouching(entity);

    public override bool CanHit(Enemy enemy) => UsesX1Impact
        ? Damage > 0 && XSharp.Gameplay.X2.X2BusterControl.Intersects(Hitbox, TargetBox(enemy))
        : base.CanHit(enemy);

    protected override void OnFrame()
    {
        // X1 dash shot $06 enters routine $04 on contact. The following
        // update reverses velocity without integrating motion or gravity.
        if (pendingDashReflection)
        {
            pendingDashReflection = false;
            reflectionSetupFrame = Engine.FrameCounter;
            Velocity = new Vector(-Velocity.X, LEMON_REFLECTION_VSPEED);
            return;
        }

        // Routines 06/08 return the player shot slot on the next update.
        // The remaining animation lives in the small effect pool (09).
        if (Alive && !MarkedToRemove && State == LemonState.EXPLODING && UsesX1Impact)
        {
            Damage = 0;
            ushort address = X1ShotAddress;
            Kill();
            X1LemonImpact.Emit(pendingImpact ?? Origin, address);
            return;
        }
        base.OnFrame();
    }

    private void OnExploded(EntityState state)
    {
        KillOnNextFrame();
    }

    protected override void OnHit(Enemy enemy, FixedSingle damage)
    {
        base.OnHit(enemy, damage);

        // X1 dash shots enter routine 06 on a lethal hit. Other receivers
        // overlapping that same shot can still resolve it until the next update.
        if (UsesNativeDashImpact && !enemy.Invincible && damage >= enemy.Health)
        {
            if (!UsesX1ShotSlot)
                Velocity = Vector.NULL_VECTOR;
            if (State != LemonState.EXPLODING)
                BeginImpact();
            return;
        }

        Explode(enemy);
    }

    public void Explode(Entity entity)
    {
        if (GetState<LemonState>() != LemonState.EXPLODING)
        {
            Damage = 0;

            if (UsesX1Impact && entity is Enemy enemy)
            {
                var point = XSharp.Gameplay.X2.X2BusterControl.ContactPoint(TargetBox(enemy), Hitbox, Origin);
                if (!DashLemon)
                    pendingImpact = point;
                else if (enemy.Health > BaseDamage)
                    Origin = WithX1ShotFractions(point);
            }
            else if (entity != null)
            {
                Box otherHitbox = entity.Hitbox;
                Vector center = Hitbox.Center;
                FixedSingle x = Direction == Direction.RIGHT ? otherHitbox.Left : otherHitbox.Right;
                FixedSingle y = center.Y < otherHitbox.Top ? otherHitbox.Top : center.Y > otherHitbox.Bottom ? otherHitbox.Bottom : Origin.Y;
                Origin = (x, y);
            }

            if (!UsesX1Impact || !UsesX1ShotSlot)
                Velocity = Vector.NULL_VECTOR;
            BeginImpact();
        }
    }

    private void BeginImpact()
    {
        SetState(LemonState.EXPLODING);
        // The current X1 submission still contains the pellet. $81:A2C4
        // replaces it with an independent $09 effect on the next update.
        if (UsesX1Impact)
            SetCurrentAnimationByName(Sequence("LemonShot"));
    }

    public override void Reflect()
    {
        if (!reflected && GetState<LemonState>() != LemonState.EXPLODING)
        {
            Damage = 0;
            pendingDashReflection = UsesNativeDashMotion;
            reflected = true;
            if (!pendingDashReflection)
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
