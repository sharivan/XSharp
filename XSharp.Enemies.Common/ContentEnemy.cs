using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Math.Fixed.Physics;
using XSharp.Serialization;

namespace XSharp.Enemies.Common;

/// <summary>Optional content actor sharing engine collision, damage, drops and lifecycle.
/// Extracted actors stay idle until an actor-specific controller explicitly takes over.</summary>
public abstract class ContentEnemy : Enemy
{
    public abstract EnemyDefinition Definition
    {
        get;
    }
    /// <summary>Unreviewed extracted actors stay idle until an actor-specific controller opts in.
    /// This is not a claim of complete native parity for controllers that opt in.</summary>
    public virtual bool UsesGenericController => true;
    public override XSharp.Engine.Players.GravityWellReaction GetGravityWellReaction(bool charged) =>
        Definition.ActorType == GetType() && string.Equals(Definition.Art.Game, "x3", StringComparison.OrdinalIgnoreCase)
            ? LookupX3GravityReaction(Definition.Art.EventId, charged)
            : base.GetGravityWellReaction(charged);
    public override XSharp.Engine.Content.OriginalGame SoundGame => Enum.Parse<XSharp.Engine.Content.OriginalGame>(Definition.Art.Game, true);
    public ushort Subtype
    {
        get; set;
    }
    private EnemyBrain brain = new();
    private EntityReference<Player> captured;
    private int captureAge;
    private bool capturedInputLock;
    [NotSerializable] private EnemyProfile activeProfile;
    private List<EntityReference<ContentEnemy>> children = [];
    public Vector LaunchVelocity
    {
        get; set;
    }
    protected virtual EnemyProfile SelectProfile()
    {
        return Definition.Profile;
    }

    protected void RefreshProfile()
    {
        activeProfile = SelectProfile();
    }

    protected EnemyProfile SimulationProfile => activeProfile ??= SelectProfile();
    public virtual int ControllerAge => brain.Age;

    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = Definition.Key;
        PaletteName = Definition.Key;
        SetAnimationNames("Idle", "Move", "Attack");
        InitialAnimationName = "Idle";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        activeProfile = SelectProfile();
        var p = SimulationProfile;
        Health = p.Health;
        Velocity = UsesGenericController ? Vector.NULL_VECTOR : LaunchVelocity;
        CollisionData = p.Solid ? CollisionData.SOLID : CollisionData.NONE;
        children.Clear();
        ContactDamage = p.Damage;
        HitResponse = p.Defense == EnemyDefense.Normal ? HitResponse.ACCEPT : HitResponse.REFLECT;
        CheckCollisionWithWorld = p.Motion is not (EnemyMotion.Fly or EnemyMotion.Wave or EnemyMotion.Dive or EnemyMotion.Leech or EnemyMotion.Orbit);
        CheckCollisionWithSolidSprites = CheckCollisionWithWorld;
        brain.Reset(Origin, Direction.GetHorizontalSignal());
        captured = null;
        // A conservative engine drop distribution; native weapon/drop table parity is separate.
        SmallHealthDropOdd = 5;
        SmallAmmoDropOdd = 5;
        NothingDropOdd = 90;
    }

    public override FixedSingle GetGravity()
    {
        return !UsesGenericController && EnemyBrain.UsesGravity(SimulationProfile.Motion) ? SimulationProfile.Gravity : 0;
    }

    protected override Box GetHitbox()
    {
        return Definition.Hitbox;
    }

    protected override Box GetCollisionBox()
    {
        return Definition.Hitbox;
    }

    protected override FixedSingle GetCollisionBoxLegsHeight()
    {
        return 4;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (UsesGenericController)
        {
            HoldIdle();
            return;
        }
        UpdateController();
        if (captured is not null)
        {
            Player victim = captured;
            if (victim is not { Alive: true } || ++captureAge >= 40)
                ReleasePlayer();
            else
            {
                victim.Origin = Origin + (0, 18);
                victim.Velocity = Vector.NULL_VECTOR;
            }
        }
    }

    /// <summary>Override for reviewed native controllers without bypassing enemy lifecycle or capture cleanup.</summary>
    protected virtual void UpdateController()
    {
        // Native controllers that fall back for an unreviewed subtype also idle.
        HoldIdle();
    }

    private void HoldIdle()
    {
        brain.AdvanceIdle();
        Velocity = Vector.NULL_VECTOR;
        if (CurrentAnimationName != "Idle")
            CurrentAnimationName = "Idle";
        ReleasePlayer();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (UsesGenericController)
        {
            Velocity = Vector.NULL_VECTOR;
            CurrentAnimationName = "Idle";
        }
    }

    protected override void DoPhysics()
    {
        if (UsesGenericController)
        {
            Velocity = Vector.NULL_VECTOR;
            return;
        }
        base.DoPhysics();
    }

    protected virtual void Fire(Vector target)
    {
        var p = SimulationProfile;
        Vector muzzle = Origin + (Direction.GetHorizontalSignal() * 10, -4);
        if (p.ChildType is not null)
        {
            var child = SpawnChild(p.ChildType, p.Attack == EnemyAttack.Lob ? muzzle : Origin + (0, 12));
            if (child is not null && p.Attack == EnemyAttack.Lob)
            {
                MovementUtil.GetObliqueLaunchVelocity(muzzle, target, p.ShotSpeed, p.Gravity, out Vector launch);
                child.LaunchVelocity = launch;
            }
            return;
        }
        Vector delta = target - muzzle;
        Vector aim = delta == Vector.NULL_VECTOR ? (Direction.GetHorizontalSignal(), 0) : delta.Versor();
        Vector velocity = aim * p.ShotSpeed;
        FixedSingle gravity = 0;
        switch (p.Attack)
        {
            case EnemyAttack.Horizontal:
                velocity = (Direction.GetHorizontalSignal() * p.ShotSpeed, 0);
                break;
            case EnemyAttack.Drop:
                velocity = (0, p.ShotSpeed);
                break;
            case EnemyAttack.Lob:
                gravity = p.Gravity;
                MovementUtil.GetObliqueLaunchVelocity(muzzle, target, p.ShotSpeed, gravity, out velocity);
                break;
            case EnemyAttack.Spread:
                Emit(muzzle, (velocity.X, velocity.Y - 1), 0);
                Emit(muzzle, (velocity.X, velocity.Y + 1), 0);
                break;
        }
        Emit(muzzle, velocity, gravity);
    }

    protected ContentEnemy SpawnChild(Type type, Vector origin)
    {
        children.RemoveAll(reference => reference.Target is not { Alive: true } || reference.Target.MarkedToRemove);
        if (children.Count >= 4 || Engine.Entities.Count >= XSharp.Engine.Consts.MAX_ENTITIES - 8)
            return null;
        var child = (ContentEnemy) Engine.Entities.Create(type, new
        {
            Origin = origin
        }).Target;
        child.Spawn();
        children.Add(Engine.Entities.GetReferenceTo(child));
        return child;
    }

    protected override void OnBroke()
    {
        if (!UsesGenericController && SimulationProfile.DeathChildType is { } type)
            SpawnChild(type, Origin);
        base.OnBroke();
    }

    protected virtual EnemyShot CreateShot(object settings) => Engine.Entities.Create<EnemyShot>(settings);

    protected void Emit(Vector origin, Vector velocity, FixedSingle gravity) => Emit(origin, velocity, gravity, null);

    protected void Emit(Vector origin, Vector velocity, FixedSingle gravity, SnesObjectPoolController x3ProjectilePool)
    {
        if (Engine.Entities.Count >= XSharp.Engine.Consts.MAX_ENTITIES - 8 || x3ProjectilePool is { Pool.HasFree: false })
            return;
        EnemyShot shot = CreateShot(new
        {
            LaunchVelocity = velocity,
            Source = Engine.Entities.GetReferenceTo(this),
            Acceleration = gravity,
            Returning = Definition.Profile.Attack == EnemyAttack.Returning,
            Beam = Definition.Profile.Attack == EnemyAttack.Beam
        });
        // Resolve the muzzle once. PostSpawn would reapply an integer
        // Origin from the initializer and erase the projectile slot fractions.
        shot.Origin = origin;
        x3ProjectilePool?.ReserveX3Projectile(shot);
        shot.Configure(this);
        shot.Spawn();
        OnProjectileCreated(shot);
    }

    /// <summary>Local contact box for a shared shot, independent of the visible frame bounds.</summary>
    protected internal virtual Box GetProjectileHitbox(EnemyFrame frame)
    {
        int width = System.Math.Clamp(frame.Width, 6, 40), height = System.Math.Clamp(frame.Height, 6, 24);
        return new Box(-width / 2, -height / 2, width, height);
    }

    /// <summary>Per-actor cues for successfully created generic projectiles. Body/child controllers
    /// that queue a cue before allocation retain their own explicit call sites.</summary>
    protected virtual void OnProjectileCreated(EnemyShot projectile)
    {
    }

    protected override bool OnTakeDamage(Sprite attacker, ref FixedSingle damage)
    {
        if (SimulationProfile.Defense != EnemyDefense.FrontalShield || attacker is null)
            return base.OnTakeDamage(attacker, ref damage);
        bool front = Direction == Direction.LEFT ? attacker.Origin.X <= Origin.X : attacker.Origin.X >= Origin.X;
        HitResponse previous = HitResponse;
        HitResponse = front ? HitResponse.REFLECT : HitResponse.ACCEPT;
        try
        {
            return base.OnTakeDamage(attacker, ref damage);
        }
        finally { HitResponse = previous; }
    }

    protected override void OnTouching(Entity entity)
    {
        base.OnTouching(entity);
        if (!UsesGenericController && SimulationProfile.Grab && entity is Player player && player.Alive && !player.Dying &&
            captured is null && !player.InputLocked)
        {
            captured = Engine.Entities.GetReferenceTo(player);
            capturedInputLock = player.InputLocked;
            captureAge = 0;
            player.InputLocked = true;
        }
    }

    private void ReleasePlayer()
    {
        Player victim = captured;
        if (victim is not null)
            victim.InputLocked = capturedInputLock;
        captured = null;
    }

    protected override void OnDeath()
    {
        ReleasePlayer();
        base.OnDeath();
    }
}

/// <summary>Finite-lifetime hostile shot using the firing actor's extracted projectile frames.</summary>
public class EnemyShot : Enemy, IEnemyProjectile
{
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    public OriginalGame ProjectileSoundGame
    {
        get; set;
    }
    public override OriginalGame SoundGame => ProjectileSoundGame;
    public EntityReference<ContentEnemy> Source
    {
        get; set;
    }
    public FixedSingle Acceleration
    {
        get; set;
    }
    public bool Returning
    {
        get; set;
    }
    public bool Beam
    {
        get; set;
    }
    private int age;
    public Vector LaunchVelocity
    {
        get; set;
    }
    private Box hitbox;

    public void Configure(ContentEnemy source)
    {
        ArgumentNullException.ThrowIfNull(source);
        ProjectileSoundGame = source.SoundGame;
        var art = source.Definition.Art;
        if (art.Shot.Length == 0)
            throw new InvalidOperationException($"{source.Definition.Key} has no projectile frames; use an explicit child actor instead of its body sprite.");
        SpriteSheetName = source.Definition.Key;
        PaletteName = source.Definition.Key;
        SetAnimationNames("Shot");
        InitialAnimationName = "Shot";
        hitbox = source.GetProjectileHitbox(art.Frames[art.Shot[0]]);
        ContactDamage = source.Definition.Profile.Damage;
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        DefaultDirection = Direction.LEFT;
        CheckCollisionWithWorld = false;
        CheckCollisionWithSolidSprites = false;
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = 0;
        Velocity = LaunchVelocity;
        CheckCollisionWithWorld = false;
        CheckCollisionWithSolidSprites = false;
        Invincible = true;
        HitResponse = HitResponse.IGNORE;
        CurrentAnimationName = "Shot";
        Direction = Velocity.X < 0 ? Direction.LEFT : Direction.RIGHT;
    }
    public override FixedSingle GetGravity()
    {
        return Acceleration;
    }

    protected override Box GetHitbox()
    {
        return hitbox;
    }

    protected override void OnThink()
    {
        base.OnThink();
        age++;
        if (Returning && age > 24)
        {
            ContentEnemy owner = Source;
            if (owner is not { Alive: true })
            {
                Kill();
                return;
            }
            Vector delta = owner.Origin - Origin;
            if (delta.Length <= LaunchVelocity.Length)
            {
                Kill();
                return;
            }
            Velocity = delta.Versor() * LaunchVelocity.Length;
        }
        if (age >= (Beam ? 45 : 180))
            Kill();
    }
    protected override void OnContactDamage(Player player)
    {
        base.OnContactDamage(player);
        if (!Beam)
            Kill();
    }
}
