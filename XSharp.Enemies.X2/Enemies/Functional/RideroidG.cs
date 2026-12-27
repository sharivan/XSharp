using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Objects.X2;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>X2 $03:9790. The pilot boards the nearby armor unless it was already claimed.
/// Only the stranded pilot uses projectile $21. Mounted attacks use the fist hitboxes.</summary>
[RideroidGFragments]
public sealed partial class RideroidG : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(RideroidG),
        new(EnemyMotion.Patrol, EnemyAttack.None, Health: 3, Damage: 2, Speed: 1.46875), nativeAnimation: true)
    {
        PlacementParameters = (source, origin) => new
        {
            Origin = origin,
            StartsMounted = (source & 0x80) != 0,
            ArmorOnly = source is > 0 and < 0x80
        }
    };
    public override EnemyDefinition Definition => Data;
    public bool StartsMounted { get; set; }
    public bool ArmorOnly { get; set; }
    public bool ArmorOccupied { get; set; }
    public override bool UsesGenericController => ArmorOnly;
    [XSharp.Serialization.NamedSnapshotOnly] internal RideroidAdmission CameraAdmission;
    private RideroidGMotion? motion;
    [XSharp.Serialization.NamedSnapshotOnly] private EntityReference<RabbitRideArmor>? vehicle;
    [XSharp.Serialization.NamedSnapshotOnly] private int cameraPriority;
    private int destruction;
    // $00:CE92 visits the singleton before $00:D1C1 tests the pilot's claim.
    public override int ControllerPriority => cameraPriority != 0 ? cameraPriority : vehicle is null ? 0 : 100;
    protected override bool AutomaticallyRetireOffscreen => cameraPriority == 0;
    public override int ControllerAge => motion?.Age ?? base.ControllerAge;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<RideroidBullet>();
        Engine.PrecacheEntityAssets<X2EnemyDebris>();
        Engine.PrecacheEntityAssets<X2EnemyExplosion>();
        Engine.CallPrecacheAction<RabbitRideArmor>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        motion = null;
        vehicle = null;
        destruction = 0;
        resistanceThrough = -1;
        bool reserved = CameraAdmission != RideroidAdmission.Unreserved;
        var dispatcher = reserved ? X2EnemyFactories.EnsureDispatcher(Engine) : null;
        cameraPriority = dispatcher?.LinkedEnemyPriority(this) ?? 0;
        bool duplicate = dispatcher?.HasRideroidConflict(this) == true;
        CameraAdmission = default;
        if (duplicate)
        {
            // $03:97A8 retires before running the shared enemy initializer.
            RetireForProximity();
            return;
        }
        base.OnSpawn();
        if (ArmorOnly)
        {
            ContactDamage = 0;
            return;
        }
        var player = Engine.Player;
        // $03:97DA..9838. A waiting pilot allocates the same standalone body
        // as a neutral placement. A busy slot selects the pre-mounted branch.
        bool mounted = StartsMounted;
        if (!mounted && !ArmorOccupied)
        {
            // $03:9803 and $03:980C copy integer coordinates to $0CC8.
            // The camera enemy's recycled fractions stay with the pilot.
            var position = reserved ? Origin.RoundToFloor() : Origin;
            if (RabbitRideArmor.SlotOccupied(Engine) ||
                !Engine.Entities.TryCreate<RabbitRideArmor>(out var armor, new { Origin = position, OffsetFromApproach = true }))
                mounted = true;
            else
            {
                vehicle = armor;
                armor.Target.Spawn();
            }
        }
        motion = new(mounted, player != null && player.PixelOrigin.X.Floor() >= Origin.X.Floor());
        if (mounted)
        {
            Origin += (0, -16);
            Health = 48;
        }
        Sync();
    }

    protected override void OnPostSpawn()
    {
        Vector origin = Origin;
        base.OnPostSpawn();
        if (motion != null)
        {
            Origin = origin;
            Sync();
        }
    }

    protected override void OnFrame()
    {
        // $03:9839 culls a live type-three slot before the action, including
        // its first timer visit. $03:9C9B runs the death timer separately.
        if (cameraPriority != 0 && destruction == 0 && KillOnOffscreen &&
            X2ActorCulling.IsOutsideCamera(Origin.X.Floor(), Origin.Y.Floor(),
                Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()))
        {
            RetireForProximity();
            return;
        }
        base.OnFrame();
    }

    private void Sync()
    {
        Direction = motion!.Facing;
        Velocity = motion.Velocity;
        ContactDamage = motion.ContactDamage;
        SetCurrentAnimationByName("Original", motion.Animation.Frame);
        Animating = false;
    }

    protected override void UpdateController()
    {
        if (destruction > 0)
        {
            if (--destruction == 0)
            {
                destruction = -1;
                Break();
            }
            return;
        }
        var m = motion!;
        var player = Engine.Player;
        var target = player?.PixelOrigin ?? Origin + (256, 0);
        bool incomingShot = m.Action == RideroidAction.Walk && player != null
            && player.Direction != (target.X.Floor() >= Origin.X.Floor() ? Direction.RIGHT : Direction.LEFT)
            && Engine.Entities.OfType<Weapon>().Any(w => w.Shooter == player && !w.MarkedToRemove
                && (w.Spawning || w.Alive && w.SpawnFrame == Engine.FrameCounter));
        bool wasMounted = m.Mounted;
        // $03:9944 reads the singleton's current X. $03:9CE8 tests its
        // rider bit independently of +0. Retirement alone is never a claim.
        var armor = vehicle?.Target;
        int? armorX = armor?.Origin.X.Floor();
        if (m.Action is RideroidAction.Wait or RideroidAction.Board &&
            (armor == null || armor.MarkedToRemove || !armor.Alive && !armor.Spawning))
        {
            armor = RabbitRideArmor.ActiveBody(Engine);
            if (armor != null)
            {
                vehicle = Engine.Entities.GetReferenceTo(armor);
                armorX = armor.Origin.X.Floor();
            }
        }
        bool claimed = ArmorOccupied || armor?.Control.Mounted == true;
        m.Advance(Origin, target, Health.Floor(), claimed,
            Landed, BlockedUp, BlockedLeft || BlockedRight, incomingShot, Engine.RNG.NextValue,
            armorX, m.Action == RideroidAction.Board && armor != null ? armor.ConsumeForEnemy : null);
        if (!wasMounted && m.Mounted)
        {
            Health = 48;
            vehicle = null;
        }
        Sync();
        if (m.Fire)
            Fire(target);
        if (m.Cue != 0)
            PlayNativeSound(m.Cue, "Rideroid G armor movement");

        // $03:9D5C checks a second hitbox without enlarging the weapon receiver.
        if (m.FistOffset != 0 && player is { Alive: true })
        {
            Sprite victim = player.MountedVehicle is RabbitRideArmor rabbit ? rabbit : player;
            if (FistTouches(Origin, Direction.GetHorizontalSignal() * m.FistOffset, victim.Hitbox))
            {
                var health = victim.Health;
                Hurt(victim, 4);
                if (victim.Health < health)
                    PlayNativeSound(0x34, "Rideroid G punch impact");
            }
        }
    }

    protected override bool OnBreak()
    {
        if (motion == null || Health > 0 || destruction < 0)
            return base.OnBreak();
        if (destruction == 0)
        {
            // $03:9C9B spends one update entering death before decrementing the timer.
            destruction = 1 + (motion.Mounted ? 30 : 1);
            ContactDamage = 0;
            Velocity = Vector.NULL_VECTOR;
        }
        return false;
    }

    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp) =>
        destruction == 0 && motion != null ? motion.Delta : Vector.NULL_VECTOR;
    protected override bool ClearHorizontalVelocityOnBlockedMotion => false;
    public override FixedSingle GetGravity() => 0;
    protected override Box GetHitbox() => motion?.Mounted == true ? new(-15, -38, 30, 66) : new(-7, -20, 14, 40);
    protected override Box GetCollisionBox() => motion?.Mounted == true ? GetHitbox() : new(-7, -23, 14, 40);

    protected override void Fire(Vector target)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return;
        // $03:9BF6 requests one of the eight $1318 records. A failed
        // request still consumes the animation's single firing marker.
        IX2ProjectileSlotSource? slots = Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X2
            ? X2EnemyFactories.EnsureDispatcher(Engine) : null;
        if (slots?.HasFreeProjectileSlot == false)
            return;
        RideroidBullet shot = Engine.Entities.Create<RideroidBullet>();
        shot.Origin = Origin + (Direction.GetHorizontalSignal() * 19, -6);
        if (slots != null)
        {
            if (!slots.ReserveProjectile(shot, out var slot))
                throw new InvalidOperationException("Projectile allocation changed during Rideroid G's attack.");
            // $03:9C10 and $03:9C20 write the two integer words only.
            shot.Origin = slot.ApplyFractions(shot.Origin);
        }
        shot.Facing = Direction;
        shot.Spawn();
    }
}

/// <summary>X2 enemy-projectile 21, $03:9E33..9E80. Shared assembly 08/script 4
/// uses the global graphics page and OBJ palette 2, independently of the ride armor.</summary>
internal sealed class RideroidBullet : OriginalAnimatedEnemy
{
    public RideroidBullet()
    {
    }
    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(RideroidBullet),
        new(EnemyMotion.Fly, Health: 1, Damage: 1, Speed: 3), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public Direction Facing
    {
        get; set;
    }
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void InitializeOriginalControl()
    {
        Direction = Facing;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Invincible = true;
        HitResponse = XSharp.Engine.Entities.Enemies.HitResponse.IGNORE;
        SetOriginalAnimation(4);
    }
    protected override void ThinkOriginalControl()
    {
        MoveOriginal((short) (Direction.GetHorizontalSignal() * 0x300), 0);
        AdvanceOriginalAnimation();
    }
    protected override void OnContactDamage(XSharp.Engine.Entities.Player player)
    {
        base.OnContactDamage(player);
        Kill();
    }
}
