using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Gameplay.X1;
using XSharp.Gameplay.X2;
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

    // Old snapshots have only the generic pellet state. A newly captured
    // X2 muzzle enables the same controller used by the optional adapter.
    [XSharp.Serialization.NamedSnapshotOnly]
    private X2BusterControl? x2Control;

    public X2BusterState? X2OriginalState => x2Control?.OriginalState;
    protected override bool UsesClosedContact => x2Control != null;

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
    internal Vector? PendingX1Impact => pendingImpact;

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
        x2Control = null;

        Direction = InitialDirection ?? (Shooter.WallSliding ? Shooter.Direction.Oposite() : Shooter.Direction);
        nativeInitializationFrame = InitialX1GunPose.HasValue && Profile is XSharp.Engine.Players.MegaManXBusterProfile
            ? Engine.FrameCounter : null;
        if (nativeInitializationFrame.HasValue)
            Origin = X1ArmBusterControl.GunOrigin(Shooter.RequestedPhysicsOrigin, InitialX1GunPose.Value, Direction == Direction.RIGHT);
        CheckCollisionWithWorld = false;
        Velocity = new Vector(Direction == Direction.LEFT ? (DashLemon ? -Profile.LemonMaximumSpeed : -Profile.LemonInitialSpeed) : (DashLemon ? Profile.LemonMaximumSpeed : Profile.LemonInitialSpeed), 0);

        SetState(LemonState.SHOOTING);
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (MarkedToRemove || X2LaunchPose is not byte pose)
            return;

        // $01:88D1/$01:892B install the muzzle with the reserved fractions.
        // $01:8919 accelerates and moves only on later weapon visits.
        nativeInitializationFrame = Engine.FrameCounter;
        x2Control = new X2BusterControl();
        x2Control.Initialize(NativeWeaponIndex, pose, Direction == Direction.RIGHT, Origin);
        Velocity = x2Control.Velocity;
        ReflectionSoundGame = Content.OriginalGame.X2;
        KillOnOffscreen = false;
        Animating = false;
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
        if (x2Control != null || nativeInitializationFrame == Engine.FrameCounter)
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
        if (x2Control != null)
            return;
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
        if (x2Control == null)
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
        ? Damage > 0 && TryGetX1ReceiverBox(enemy, out _)
        : base.CanHit(enemy);

    private bool TryGetX1ReceiverBox(Enemy enemy, out Box region)
    {
        var shot = Hitbox;
        if (enemy is IX1BusterTarget || enemy.HitboxPartCount <= 1)
        {
            region = TargetBox(enemy);
            return X2BusterControl.Intersects(shot, region);
        }

        // The active receiver's individual box feeds both the overlap test
        // and the midpoint calculation. Its union only bounds the search.
        for (int i = 0; i < enemy.HitboxPartCount; i++)
        {
            region = enemy.GetHitboxPart(i);
            if (X2BusterControl.Intersects(shot, region))
                return true;
        }
        region = enemy.Hitbox;
        return false;
    }

    private Vector X1ContactPoint(Enemy enemy)
    {
        TryGetX1ReceiverBox(enemy, out var region);
        return X2BusterControl.ContactPoint(region, Hitbox, Origin);
    }

    protected override void OnFrame()
    {
        if (x2Control != null && Alive && !MarkedToRemove && nativeInitializationFrame != Engine.FrameCounter)
        {
            // $06/$08 keep their flight position for one submission. Only
            // the following dispatcher visit transfers contact to small $09.
            bool impact = x2Control.OriginalState.Routine is 6 or 8;
            x2Control.Step(Shooter.RequestedPhysicsOrigin, Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor());
            PlaceWithoutCollision(x2Control.Origin);
            Velocity = x2Control.Velocity;
            if (!x2Control.Alive)
            {
                if (impact)
                    X2LemonImpact.Emit(x2Control.ImpactPoint, X2ShotAddress);
                Kill();
                return;
            }
        }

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
            AdvanceX1ShotExclusion(); // $81:A2BA / $81:A53B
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
        if (x2Control is { CanDamage: false })
            return;
        base.OnHit(enemy, damage);
        if (x2Control != null)
        {
            BeginX2Impact(enemy, enemy.Health <= damage);
            return;
        }

        if (UsesX1Impact)
        {
            // $84:9ECE..9EE0 writes the point to +33/+35 on each accepted
            // hit. $84:A524 reads those words next update. The projectile's
            // drawing and later receivers still use its unmoved +05/+08.
            pendingImpact = X1ContactPoint(enemy);
            if (UsesX1ShotSlot)
                RetainX1ShotContact(enemy, damage, pendingImpact);
        }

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

        // A survivor after a lethal hit also excludes the pellet from any
        // further scans, even though its impact routine is already pending.
        if (UsesNativeDashImpact && State == LemonState.EXPLODING)
            Damage = 0;
        Explode(enemy);
    }

    private void BeginX2Impact(Entity entity, bool lethal)
    {
        if (!x2Control.CanDamage)
            return;
        var contact = entity == null ? Origin : X2BusterControl.ContactPoint(entity.Hitbox, Hitbox, Origin);
        x2Control.Hit(lethal, contact);
        Damage = 0;
        BeginImpact();
    }

    public void Explode(Entity entity)
    {
        if (x2Control != null)
        {
            BeginX2Impact(entity, false);
            return;
        }
        if (GetState<LemonState>() != LemonState.EXPLODING)
        {
            Damage = 0;

            if (UsesX1Impact && entity is Enemy enemy)
                pendingImpact ??= X1ContactPoint(enemy);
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
        // Both native dispatchers keep the pellet until the independent
        // $09 impact takes its place on the next update.
        if (UsesX1Impact || x2Control != null)
            SetCurrentAnimationByName(Sequence("LemonShot"));
    }

    public override void Reflect()
    {
        if (x2Control != null)
        {
            if (x2Control.Reflect())
            {
                Damage = 0;
                PlayReflectionSound();
            }
            return;
        }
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
