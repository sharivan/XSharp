using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

/// <summary>X2 Crash Roader. The wall kick and landing recovery are independent of player position.</summary>
public sealed class CrashRoader : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(CrashRoader),
        new(EnemyMotion.Charge, EnemyAttack.None, EnemyDefense.Normal, Health: 4, Damage: 2,
            Speed: 2.5, Gravity: 0.25, JumpSpeed: 4), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override bool CanBeCrystallized => true; // $2A:DD47 selects row 1, $06:F411 = 01.
    public override int ControllerAge => Control?.Motion.Age ?? 0;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<CrashRoaderControl>();
        Engine.PrecacheEntityAssets<CrashRoaderFragment>();
    }

    [NotSerializable] private CrashRoaderControl? control;
    private CrashRoaderControl? Control => control ??= Engine.Entities.OfType<CrashRoaderControl>()
        .FirstOrDefault(c => !c.MarkedToRemove && c.Body?.Target == this);

    private CrashRoaderMotion EnsureMotion()
    {
        if (Control is { } current)
            return current.Motion;
        control = Engine.Entities.Create<CrashRoaderControl>().Target;
        control.Initialize(this);
        control.Spawn();
        return control.Motion;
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
        control = null;
        base.OnSpawn();
        KillOnOffscreen = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Sync(EnsureMotion());
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        Sync(EnsureMotion());
    }

    protected override void UpdateController()
    {
        var motion = EnsureMotion();
        if (motion.Age != 0 && X2ActorCulling.IsOutsideCamera(PixelOrigin.X.Floor(), PixelOrigin.Y.Floor(),
            Engine.Camera.Left.Floor(), Engine.Camera.Top.Floor()))
        {
            Kill();
            return;
        }
        motion.Advance(point => Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE);
        if (motion.Phase == CrashRoaderPhase.Destroyed)
        {
            Break();
            return;
        }
        Sync(motion);
    }

    private void Sync(CrashRoaderMotion motion)
    {
        Origin = motion.Origin;
        Velocity = motion.Velocity;
        Direction = motion.Facing;
        SetCurrentAnimationByName("Original", motion.Animation.Frame);
        Animating = false;
    }

    protected override void OnExplode()
    {
        base.OnExplode();
        CrashRoaderFragment.Emit(frame => CrashRoaderFragment.TrySpawn(Origin, Direction, frame));
    }

    protected override Box GetHitbox() => new(-Direction.GetHorizontalSignal() * 2 - 11, -12, 22, 28);
    protected override Box GetCollisionBox() => new(-14, -15, 28, 30);
    public override FixedSingle GetGravity() => FixedSingle.FromSubpixels(64);

    protected override void DoPhysics()
    {
        // Motion and all three terrain probes are owned by the source controller.
    }
}

/// <summary>Keep the existing placed body's serialized field layout intact.</summary>
internal sealed class CrashRoaderControl : Entity, IEntityUpdateOwner
{
    public Entity UpdateOwner => Body?.Target;
    internal EntityReference<CrashRoader> Body { get; private set; } = null!;
    internal CrashRoaderMotion Motion { get; private set; } = null!;

    internal void Initialize(CrashRoader body)
    {
        Body = Engine.Entities.GetReferenceTo(body);
        Motion = new(body.Origin, body.Direction == Direction.RIGHT ? Direction.RIGHT : Direction.LEFT);
    }

    protected override void OnSpawn()
    {
        base.OnSpawn();
        CheckTouchingEntities = false;
        KillOnOffscreen = false;
    }

    protected override void OnThink()
    {
        base.OnThink();
        if (Body?.Target is not { Alive: true, MarkedToRemove: false })
            Kill();
    }

    protected override Box GetHitbox() => Box.EMPTY_BOX;
}
