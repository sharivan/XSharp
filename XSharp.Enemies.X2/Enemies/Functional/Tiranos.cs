using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>Event 3F, $03:C796. Patrol, turn, watch and horizontal fire.</summary>
public sealed class Tiranos : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Tiranos),
        new(EnemyMotion.Patrol, EnemyAttack.Horizontal, Health: 10, Damage: 2,
            Speed: 1.5, Gravity: 0.125, Range: 64, ShotSpeed: 3, Burst: 3), nativeAnimation: true)
    {
        PlacementParameters = (placement, origin) => new
        {
            Origin = origin,
            StartFacingRight = (placement & 0x40) != 0
        }
    };

    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public bool StartFacingRight { get; set; }
    private TiranosMotion motion = null!;
    private readonly List<EntityReference<TiranosProjectile>> shots = [];
    public override int ControllerAge => motion?.Age ?? 0;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<TiranosProjectile>();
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
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        shots.Clear();
        motion = new(Origin, StartFacingRight ? Direction.RIGHT : Direction.LEFT);
        Sync();
    }

    protected override void UpdateController()
    {
        Vector? target = Engine.Player?.PixelOrigin;
        bool launch = motion.Advance(target, Solid, ActiveShots());
        Sync();
        if (launch)
            Fire(target ?? Origin);
    }

    private bool Solid(int x, int y) =>
        (Engine.World.ForegroundLayout.GetMapFrom(new Vector(x, y) + Consts.WORLD_OFFSET)?.CollisionData
            ?? CollisionData.NONE).IsSolidBlock();

    private void Sync()
    {
        Origin = motion.Origin;
        Velocity = motion.Velocity;
        Direction = motion.Facing;
        SetCurrentAnimationByName("Original", motion.Frame);
        Animating = false;
    }

    private int ActiveShots()
    {
        shots.RemoveAll(reference => reference.Target is not { MarkedToRemove: false } shot ||
            !(shot.Alive || shot.Spawning));
        return shots.Count;
    }

    protected override void Fire(Vector target)
    {
        if (ActiveShots() >= 3 || Engine.Entities.Count >= Consts.MAX_ENTITIES - 8)
            return;
        var shot = Engine.Entities.Create<TiranosProjectile>().Target;
        shot.Initialize(this);
        shot.Spawn();
        shots.Add(Engine.Entities.GetReferenceTo(shot));
        PlayNativeSound(0x13, "Tiranos projectile launch");
    }

    public override FixedSingle GetGravity() => 0;
    protected override void DoPhysics()
    {
        // The controller resolves native movement and support probes.
    }
}
