using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Engine.Entities;
using XSharp.Engine.Collision;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 Intro driver, moving platform and stopped chassis.</summary>
public sealed class RoadAttacker : OriginalAnimatedEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(RoadAttacker), new(EnemyMotion.Charge, EnemyAttack.Horizontal, EnemyDefense.Normal, Health: 5, Damage: 2, Speed: 2, Range: 240, Period: 100, Active: 72, JumpSpeed: 4, ShotSpeed: 4), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.CallPrecacheAction<RoadAttackerShot>();
        Engine.PrecacheEntityAssets<RoadAttackerBody>();
    }
    private RoadAttackerMotion motion;
    private EntityReference<RoadAttackerBody> body;
    private bool coasting;

    protected override void InitializeOriginalControl()
    {
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        coasting = false;
        Direction = Direction.LEFT;
        motion = new(Origin);
        OriginalAnimation = motion.Wheels;
        body = null;
        if (Engine.Entities.Count < Consts.MAX_ENTITIES - 1)
        {
            body = Engine.Entities.Create<RoadAttackerBody>();
            body.Target.Owner = Engine.Entities.GetReferenceTo(this);
            body.Target.Origin = Origin;
            body.Target.Spawn();
        }
    }

    protected override bool AutomaticallyRetireOffscreen => false;

    protected override void ThinkOriginalControl()
    {
        var player = Engine.Player;
        if (player == null)
            return;
        if (KillOnOffscreen && ((Origin.X - player.Origin.X).Abs >= 384 || (Origin.Y - player.Origin.Y).Abs >= 768))
        {
            RetireForProximity();
            return;
        }
        var support = Hitbox.RoundOriginToFloor();
        var feet = player.Hitbox.RoundOriginToFloor();
        bool riding = coasting && !player.NoClip && player.Velocity.Y >= 0 &&
            feet.Right > support.Left && feet.Left < support.Right && (feet.Bottom - support.Top).Abs <= 1;
        var before = Origin;
        motion.Advance(player.Origin.X.Floor(), riding, CollisionAt, Shoot);
        Direction = motion.Right ? Direction.RIGHT : Direction.LEFT;
        Origin = motion.Origin;
        Velocity = (FixedSingle.FromSubpixels(motion.Horizontal), FixedSingle.FromSubpixels(-motion.Upward));
        if (riding)
            CarryRider(player, support, Origin - before);
        if (motion.Phase == 4)
            coasting = true;
        if (coasting)
        {
            ContactDamage = 0;
            CollisionData = motion.Phase == 8 ? CollisionData.NONE : CollisionData.SOLID;
        }
        if (motion.Destruction == 15)
        {
            Break();
            return;
        }
        if (motion.Destruction is 5 or 10)
            OnExplode();
        if (Health != motion.HP)
            Health = motion.HP;
    }

    private int Shoot()
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return -1;
        Origin = motion.Origin;
        Direction = motion.Right ? Direction.RIGHT : Direction.LEFT;
        Fire(Engine.Player.Origin);
        return Engine.RNG.NextValue() & 15;
    }

    internal int BodyOffset => motion.BodyOffset;
    internal int BodyFrame => motion.Body.Frame;
    protected override Box GetHitbox() => coasting ? new(-28, -6, 56, 16) : new(-24, -14, 48, 24);
    protected override bool OnBreak() => motion?.Destruction >= 15;
    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        motion.Hit(System.Math.Max(0, Health.Ceil()));
        base.OnTakeDamagePost(attacker, damage);
    }
    protected override void OnDeath()
    {
        body?.Target?.Kill();
        body = null;
        base.OnDeath();
    }
    protected override void Fire(Vector target)
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return;
        RoadAttackerShot shot = Engine.Entities.Create<RoadAttackerShot>();
        shot.Origin = Origin + (Direction.GetHorizontalSignal() * 24, -12);
        shot.Facing = Direction;
        shot.Spawn();
    }
}

internal sealed class RoadAttackerBody : Sprite
{
    internal EntityReference<RoadAttacker> Owner;
    public override int ControllerPriority => 200;
    [Precache]
    internal static void Precache() { }
    protected override void OnCreate()
    {
        base.OnCreate();
        DefaultDirection = Direction.LEFT;
        SpriteSheetName = PaletteName = RoadAttacker.Data.Key;
        SetAnimationNames("Original");
        InitialAnimationName = "Original";
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        Sync();
    }
    protected override void OnThink()
    {
        base.OnThink();
        Sync();
    }
    private void Sync()
    {
        if (Owner?.Target is not { Alive: true, MarkedToRemove: false } owner)
        {
            Kill();
            return;
        }
        Origin = owner.Origin + (0, owner.BodyOffset);
        Direction = owner.Direction;
        SetCurrentAnimationByName("Original", owner.BodyFrame);
        Animating = false;
    }
    protected override void DoPhysics() { }
}

/// <summary>X1 enemy-projectile 0A, $82:8BF3..8C4B. Assembly 21 uses the shared
/// stage graphics, not a pose from the Road Attacker assembly.</summary>
internal sealed class RoadAttackerShot : OriginalAnimatedEnemy
{
    public RoadAttackerShot()
    {
    }
    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(RoadAttackerShot),
        new(EnemyMotion.Fly, Health: 1, Damage: 1, Speed: 4), nativeAnimation: true);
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
        SetOriginalAnimation(0);
    }
    protected override void ThinkOriginalControl()
    {
        MoveOriginal((short) (Direction.GetHorizontalSignal() * 0x400), 0);
    }

    protected override void OnContactDamage(XSharp.Engine.Entities.Player player)
    {
        base.OnContactDamage(player);
        Kill();
    }
}
