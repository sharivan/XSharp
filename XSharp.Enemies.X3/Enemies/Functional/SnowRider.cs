using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>X3 event 23, mounted branch of $07:DE81. The rider moves at a fixed
/// height until it hits an obstacle or runs out of floor, stops, then accelerates away.</summary>
public sealed class SnowRider : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(SnowRider),
        new(EnemyMotion.Patrol, EnemyAttack.Lob, Health: 9, Damage: 3, Speed: 2.5, Period: 48,
            ShotSpeed: 2, DeathChildType: typeof(SnowRiderPilot)), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    // Keep the precache dependency. Only the explicit ejection below may create a pilot.
    private static readonly EnemyProfile MountedProfile = Data.Profile with { DeathChildType = null };
    protected override EnemyProfile SelectProfile() => MountedProfile;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;

    // The mounted slot owns the +3B latch. Keep references in the existing
    // snapshot dictionary so older in-flight pellets can still be loaded.
    public EntityReference<SnowRiderPellet>? ActiveIce
    {
        get => GetConfigurationValue<EntityReference<SnowRiderPellet>?>(nameof(ActiveIce), null);
        internal set => SetConfigurationValue(nameof(ActiveIce), value);
    }

    [NotStartupable]
    public EntityReference<SnowRiderPilot>? EjectedPilot
    {
        get => GetConfigurationValue<EntityReference<SnowRiderPilot>?>(nameof(EjectedPilot), null);
        private set => SetConfigurationValue(nameof(EjectedPilot), value);
    }

    public override bool CanSpawnFromProximity()
    {
        var pilot = EjectedPilot?.Target;
        if (pilot is { MarkedToRemove: false } && (pilot.Alive || pilot.Spawning)) return false;
        return base.CanSpawnFromProximity();
    }

    public int TrailDelay
    {
        get => GetConfigurationValue(nameof(TrailDelay), 16);
        private set => SetConfigurationValue(nameof(TrailDelay), value);
    }

    private enum Phase { Ride, Stop, Accelerate }
    private Phase phase;
    private int age, turnDelay, shotDelay;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<SnowRiderPellet>();
        Engine.CallPrecacheAction<X3MovementTrail>();
        Engine.CallPrecacheAction<SnowRiderFragment>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        AttachLegacyAnimation();
        InitializeBody();
    }

    private bool AttachLegacyAnimation() =>
        X3LegacyAnimation.Attach(this, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    private void InitializeBody()
    {
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        if (Engine.Player is { } player)
            Direction = player.Origin.X.Floor() < Origin.X.Floor() ? Direction.LEFT : Direction.RIGHT;
        age = turnDelay = 0;
        ActiveIce = null;
        EjectedPilot = null;
        shotDelay = 48;
        TrailDelay = 16;
        phase = Phase.Ride;
        Velocity = (FixedSingle.FromSubpixels(Direction.GetHorizontalSignal() * 0x280), 0);
        SetCurrentAnimationByName("Original", 0);
        Animating = false;
    }

    protected override void UpdateController()
    {
        if (age == 0 && AttachLegacyAnimation())
            InitializeBody();

        age++;
        if (OutsideActiveArea())
        {
            Kill(); // $07:DF78, the retirement branch skips both destruction and ejection.
            return;
        }

        if (phase != Phase.Stop)
            Origin += Velocity;
        if (--shotDelay == 0)
        {
            shotDelay = 48;
            Fire(Origin);
        }

        // $07:DFD4 and $07:E019 call $07:E168 after moving and firing.
        // The countdown survives stops and restarts even if allocation fails.
        if (phase != Phase.Stop && --TrailDelay == 0)
        {
            TrailDelay = 16;
            X3MovementTrail.Emit(this, -28 * Direction.GetHorizontalSignal(), 16);
        }

        switch (phase)
        {
            case Phase.Ride:
                // $07:DFE3 stops on a blocked upper cell without reading
                // the floor. $07:DFEA continues only if that floor exists.
                if (TerrainAt(10) || !TerrainAt(18))
                {
                    phase = Phase.Stop;
                    turnDelay = 128;
                }
                break;
            case Phase.Stop:
                // $07:DFFA uses a signed underflow test.
                if (--turnDelay < 0)
                {
                    Direction = Direction == Direction.LEFT ? Direction.RIGHT : Direction.LEFT;
                    Velocity = Vector.NULL_VECTOR;
                    phase = Phase.Accelerate;
                }
                break;
            case Phase.Accelerate:
                if (Velocity.X.Abs >= FixedSingle.FromSubpixels(0x280))
                    phase = Phase.Ride;
                else
                    Velocity += (FixedSingle.FromSubpixels(Direction.GetHorizontalSignal() * 0x10), 0);
                break;
        }
        // $3F:91A1, selector 0 loops two updates per pose through all mounted states.
        CurrentAnimation.CurrentFrame = (age >> 1) & 1;
    }

    private bool TerrainAt(int down)
    {
        int ahead = Direction == Direction.RIGHT ? 16 : -32;
        var map = Engine.World.ForegroundLayout.GetMapFrom(Origin + (ahead, down) + Consts.WORLD_OFFSET);
        return ((int) (map?.CollisionData ?? 0) & 3) != 0;
    }

    private bool OutsideActiveArea()
    {
        var camera = Engine.Camera;
        int x = Origin.X.Floor(), y = Origin.Y.Floor();
        if (x - camera.Left.Floor() is >= -64 and < 320 && y - camera.Top.Floor() is >= -64 and < 288)
            return false;
        return Engine.Player is not { } player || System.Math.Abs(x - player.Origin.X.Floor()) >= 336 ||
            System.Math.Abs(y - player.Origin.Y.Floor()) >= 336;
    }

    protected override void Fire(Vector target)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return;
        var pool = SnesObjectPoolController.X3EnemyProjectiles(Engine);
        if (pool is { Pool.HasFree: false }) return;
        // $07:E136 copies integer coordinates. $08:BE13/$BE2D select the rear muzzle.
        int sign = -Direction.GetHorizontalSignal();
        SnowRiderPellet pellet = Engine.Entities.Create<SnowRiderPellet>();
        pellet.Origin = (Origin.X.Floor() + sign * 32, Origin.Y.Floor() - 8);
        pool?.ReserveX3Projectile(pellet);
        pellet.LaunchVelocity = (sign * 2, -4);
        pellet.Launcher = this;
        pellet.Spawn();
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        return X3EnemyDamage.TryReceiver02(attacker, damage, out var value) ? value : base.GetWeaponDamage(attacker, damage);
    }

    protected override void OnBroke()
    {
        // $07:DFC4 restarts the same slot with the ejection flag. Give the
        // survivor precedence over optional debris even near the engine cap.
        if (Engine.Entities.TryCreate<SnowRiderPilot>(out var reference))
        {
            var pilot = reference.Target;
            pilot.Origin = Origin;
            pilot.Ejected = true;
            pilot.Spawn();
            CameraEventSpawner.TransferX3EnemySlot(this, pilot);
            EjectedPilot = reference;
        }
        SnowRiderFragment.Emit(this);
        base.OnBroke();
    }

    // $06:C1A0, mirrored by the entity's direction.
    protected override Box GetHitbox() => new(-20, -9, 50, 28);
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
}

/// <summary>Event 23's rear pellet, projectile 01 mounted branch ($08:BC6B).</summary>
public sealed class SnowRiderPellet : ContentEnemy, IEnemyProjectile
{
    public override int ControllerPriority => SnesObjectPoolController.X3ProjectilePriority(CameraEventSlotAddress);
    public byte? ShieldResponse => 2; // $08:BC90, independent of the freeze on contact.
    public override EnemyDefinition Definition => SnowRider.Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => age;
    private int age;
    public EntityReference<SnowRider>? Launcher
    {
        get => GetConfigurationValue<EntityReference<SnowRider>?>(nameof(Launcher), null);
        internal set => SetConfigurationValue(nameof(Launcher), value);
    }

    private const int Impact = -1;
    private const int Shatter = -2;
    private const int Retiring = -3;
    public int IceTimer
    {
        get => GetConfigurationValue(nameof(IceTimer), 0);
        private set => SetConfigurationValue(nameof(IceTimer), value);
    }

    public int IcePresses
    {
        get => GetConfigurationValue(nameof(IcePresses), 0);
        private set => SetConfigurationValue(nameof(IcePresses), value);
    }

    private static readonly EnemyProfile PelletProfile = new(EnemyMotion.Fly, Health: 16, Damage: 0);
    protected override EnemyProfile SelectProfile() => PelletProfile;

    [Precache]
    internal static void Precache() => Engine.CallPrecacheAction<SnowRiderFragment>();

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = IceTimer = IcePresses = 0;
        Direction = LaunchVelocity.X < 0 ? Direction.LEFT : Direction.RIGHT;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = KillOnOffscreen = false;
        Invincible = true;
        HitResponse = HitResponse.IGNORE;
        SetCurrentAnimationByName("Original", 2);
        Animating = false;
    }

    protected override void UpdateController()
    {
        age++;
        if (IceTimer == Shatter)
        {
            // $08:BD19 dispatches state 04 on the update after release.
            SnowRiderFragment.Emit(this);
            Retire();
            return;
        }
        if (IceTimer > 0 || IceTimer == Impact) AdvanceIce();
    }

    private void Retire()
    {
        if (CameraEventSlotAddress == 0) { Kill(); return; }
        // $08:BD2D and $08:BDBC finish by selecting +01 = 04.
        // The following dispatch at $08:BD09 releases the projectile slot.
        IceTimer = Retiring;
        Visible = CheckTouchingEntities = false;
    }

    internal static bool InProjectileRange(Camera camera, Vector origin) =>
        origin.X.Floor() - camera.Left.Floor() is >= -32 and < 288 &&
        origin.Y.Floor() - camera.Top.Floor() is >= -32 and < 256;

    // $08:BD1F checks the preceding movement before gravity and before player
    // overlap. Keep the flight step ahead of Entity.OnFrame's contact pass.
    protected override bool OnPreThink()
    {
        if (!base.OnPreThink()) return false;
        if (Engine.Paused || MarkedToRemove) return false;
        if (IceTimer == Retiring) { Kill(); return false; }
        if (IceTimer != 0) return true;

        if (!InProjectileRange(Engine.Camera, Origin) ||
            age > 0 && X3ProjectileTerrain.Probe(Engine.World.ForegroundLayout, LastOrigin, Origin,
                GetCollisionBox(), 0, risingOnEqualY: Velocity.Y < 0).Flags != 0)
        {
            Retire();
            return false;
        }

        Velocity += (0, FixedSingle.FromSubpixels(0x40));
        PlaceWithoutCollision(Origin + Velocity);
        return true;
    }

    protected override void DoPhysics() { }

    protected override void OnStartTouch(Entity entity)
    {
        base.OnStartTouch(entity);
        TryFreeze(entity);
    }

    protected override void OnTouching(Entity entity)
    {
        base.OnTouching(entity);
        TryFreeze(entity);
    }

    private void TryFreeze(Entity entity)
    {
        // $08:BD45 checks contact every turn. An immune player leaves the
        // pellet in flight. The projectile itself becomes the ice on success.
        if (IceTimer != 0 || entity is not Player player || player != Engine.Player ||
            player.IsDamageImmune || player.TakingDamage || player.Freezed || !player.CanBeCapturedBy(this))
            return;

        // $08:BD3B copies the firing actor's latch before contact. $08:BE04
        // sets it only on capture. Another pellet cannot steal this hold.
        var rider = Launcher?.Target;
        if (rider?.ActiveIce?.Target is { Alive: true, MarkedToRemove: false }) return;
        player.BeginIceWait(this);
        if (!player.IsEncounterHeldBy(this)) return;
        if (rider is { Alive: true, MarkedToRemove: false }) rider.ActiveIce = this;
        IceTimer = Impact;
        Velocity = Vector.NULL_VECTOR;
        CheckCollisionWithWorld = CheckTouchingEntities = false;
        CurrentAnimation.CurrentFrame = 3;
    }

    private void AdvanceIce()
    {
        var player = Engine.Player;
        if (player == null || !player.Alive || player.MarkedToRemove || player.Dying ||
            player.Health <= 0 || player.GodMode || player.NoClip)
        {
            Kill();
            return;
        }
        if (!player.IsEncounterHeldBy(this) || player.TakingDamage || player.IsCaptured)
        {
            ReleaseIce();
            return;
        }

        if (IceTimer == Impact)
        {
            IceTimer = X3IceEscape.Window;
            return;
        }

        // $08:BD95 follows integer X,Y-1. Selector 2 at $3F:91AE
        // advances through frames 3/4/5 for 2/3/4 turns and holds frame 6.
        // +04/+07 survive the integer writes on an occupied native slot.
        var fractions = CameraEventSlotAddress == 0 ? Vector.NULL_VECTOR : Origin - Origin.RoundToFloor();
        // The pellet samples the motion before the later $04:B58A floor snap.
        PlaceWithoutCollision(player.IceAttachmentOrigin(this).RoundToFloor() + (0, -1) + fractions);
        if (CurrentAnimation.CurrentFrame != 6)
        {
            int elapsed = X3IceEscape.Window - IceTimer + 1;
            CurrentAnimation.CurrentFrame = elapsed < 2 ? 3 : elapsed < 5 ? 4 : elapsed < 9 ? 5 : 6;
        }
        (IceTimer, IcePresses) = X3IceEscape.Advance(IceTimer, IcePresses, (player.Keys & ~player.LastKeys) != 0);
        if (IceTimer == 0) ReleaseIce();
    }

    private void ReleaseIce()
    {
        Engine.Player?.EndEncounterHold(this);
        if (Launcher?.Target is { } rider && rider.ActiveIce?.Target == this)
            rider.ActiveIce = null;
        IceTimer = Shatter;
    }

    protected override void OnDeath()
    {
        if (IceTimer > 0 || IceTimer == Impact) ReleaseIce();
        base.OnDeath();
    }

    protected override Box GetHitbox() => new(-6, -6, 12, 12);
    protected override Box GetCollisionBox() => new(-3, -3, 6, 6);
    protected override FixedSingle GetCollisionBoxLegsHeight() => 1;
    public override FixedSingle GetGravity() => 0;
}
