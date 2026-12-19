using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>X2 event 1B. A sentry or surface patrol deploys a single linked tip.</summary>
public sealed class BarWaying : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(BarWaying),
        new(EnemyMotion.Extend, Health: 21, Damage: 2, Speed: 1, Range: 112, Period: 16), nativeAnimation: true)
    {
        PlacementParameters = (source, origin) => new
        {
            Origin = origin,
            Sentry = (source & 15) == 2,
            UnsupportedPlacement = (source & 15) is not (0 or 2),
            CeilingMounted = (source & 128) != 0,
            StartsRight = (source & 64) != 0
        }
    };

    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => UnsupportedPlacement;
    public override int ControllerAge => motion?.Age ?? base.ControllerAge;
    public bool UnsupportedPlacement { get; set; }
    public bool Sentry { get; set; }
    public bool CeilingMounted { get; set; }
    public bool StartsRight { get; set; }

    private BarWayingMotion motion;
    private EntityReference<BarWayingExtension>? tip;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<BarWayingExtension>();
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        tip = null;
        motion = null!;
        if (UnsupportedPlacement)
            return;
        motion = new(Origin, Sentry, CeilingMounted);
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Sync();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (!UnsupportedPlacement)
            Sync();
    }

    protected override void UpdateController()
    {
        motion.Advance(Engine.Player?.Origin.X.Floor() ?? Origin.X.Floor() + 256,
            Engine.RNG.NextValue, SolidAt, Extend);
        if (tip?.Target?.Motion is { Linked: true } && motion.Link())
        {
            // $04:96EB transfers contact to the tip and adds six HP once.
            ContactDamage = 0;
            Health += 6;
        }
        Sync();
    }

    private void Sync()
    {
        Origin = motion.Origin;
        Velocity = motion.Velocity;
        Direction = StartsRight ? Direction.RIGHT : Direction.LEFT;
        UpsideDown = CeilingMounted;
        SetCurrentAnimationByName("Original", motion.Frame);
        Animating = false;
    }

    private bool Extend()
    {
        if (Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return false;
        var child = Engine.Entities.Create<BarWayingExtension>().Target;
        child.Initialize(this);
        tip = Engine.Entities.GetReferenceTo(child);
        child.Spawn();
        return true;
    }

    internal static bool SolidAt(Vector point)
    {
        var tile = Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET);
        return tile != null && tile.CollisionData.IsSolidBlock();
    }

    protected override Box GetHitbox()
    {
        if (tip?.Target?.Motion is not { } extension)
            return new(-9, -16, 18, 32);
        // $06:C541. Sprite flips the local rectangle for ceiling placement.
        int height = extension.Extension switch { < 28 => 32, < 60 => 64, _ => 96 };
        return new(-12, 16 - height, 24, height);
    }

    protected override void OnDeath()
    {
        if (tip?.Target is { MarkedToRemove: false } child)
            child.Kill();
        tip = null;
        base.OnDeath();
    }

    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
}

/// <summary>Internal deployment only. A placed event cannot initialize an unattached tip.</summary>
internal sealed class BarWayingExtension : ContentEnemy
{
    public override EnemyDefinition Definition => BarWaying.Data;
    public override bool UsesGenericController => false;
    private EntityReference<BarWaying> body;
    internal BarWayingTipMotion Motion { get; private set; }

    [Precache]
    internal static void Precache() { } // Shares the body sheet.

    internal void Initialize(BarWaying parent)
    {
        body = Engine.Entities.GetReferenceTo(parent);
        Motion = new(parent.Origin, parent.CeilingMounted);
        Origin = Motion.Origin;
    }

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
        KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Invincible = true;
        HitResponse = HitResponse.IGNORE;
        ContactDamage = 0;
        Sync();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync();
    }

    protected override void UpdateController()
    {
        if (body.Target is not { Alive: true, MarkedToRemove: false })
        {
            Kill();
            return;
        }
        Motion.Advance(BarWaying.SolidAt);
        if (Motion.Linked)
        {
            ContactDamage = 2;
            CollisionData = CollisionData.SOLID;
        }
        Sync();
    }

    private void Sync()
    {
        Origin = Motion.Origin;
        Velocity = Motion.Velocity;
        if (body.Target is { } owner)
        {
            Direction = owner.Direction;
            UpsideDown = owner.CeilingMounted;
        }
        SetCurrentAnimationByName("Original", Motion.Frame);
        Animating = false;
    }

    protected override Box GetHitbox() => UpsideDown ? new(-12, -64, 24, 112) : new(-12, -63, 24, 110);
    protected override Box GetCollisionBox() => GetHitbox();
    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics() { }
}
