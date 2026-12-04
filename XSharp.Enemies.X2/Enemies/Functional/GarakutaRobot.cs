using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Collision;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

public readonly record struct GarakutaRobotOriginalState(byte Mode, byte Step, byte Layer,
    byte Remaining, byte SpawnIndex, bool Hidden);

/// <summary>ROM-derived pursuit, layered damage, split pieces and body reconstruction.</summary>
public sealed class GarakutaRobot : ContentEnemy
{
    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(GarakutaRobot), new(EnemyMotion.Stationary, EnemyAttack.None,
        EnemyDefense.Normal, Health: 6, Damage: 1, Speed: 0.5, Range: 160, Period: 64, Active: 75, JumpSpeed: 0, ShotSpeed: 2), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public override bool ReflectCrystalHunter => true; // Native rows3/2 both use response80.
    public override bool UsesGenericController => false;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<GarakutaRobotControl>();
        Engine.PrecacheEntityAssets<GarakutaPiece>();
        Engine.PrecacheEntityAssets<X2ActorDispatcher>();
        Engine.PrecacheEntityAssets<X2EnemyExplosion>();
        Engine.PrecacheEntityAssets<X2EnemyDebris>();
    }
    [NotSerializable] private GarakutaRobotControl? control;
    private GarakutaRobotControl? Control => control ??= Engine.Entities.OfType<GarakutaRobotControl>()
        .FirstOrDefault(actor => !actor.MarkedToRemove && actor.Body.Target == this);
    private GarakutaRobotControl EnsureControl()
    {
        if (Control is { } current)
            return current;
        control = Engine.Entities.Create<GarakutaRobotControl>().Target;
        control.Initialize(this);
        control.Spawn();
        return control;
    }
    public override int ControllerAge => Control?.Motion.Age ?? 0;
    public GarakutaRobotOriginalState OriginalState => Control is { } current
        ? new(current.Motion.Mode, current.Motion.Step, current.Motion.Layer, current.Motion.Remaining,
            current.Motion.SpawnIndex, current.Motion.Hidden) : default;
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
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        X2EnemyFactories.EnsureDispatcher(Engine);
        var motion = EnsureControl().Motion;
        Direction = motion.Facing;
        SetCurrentAnimationByName("Original", motion.Animation.Frame);
        Animating = false;
    }
    protected override void UpdateController()
    {
        var current = EnsureControl();
        var motion = current.Motion;
        byte before = motion.Health;
        var dispatcher = X2EnemyFactories.EnsureDispatcher(Engine);
        motion.Advance(Engine.Player?.PixelOrigin.X.Floor() ?? Origin.X.Floor(), dispatcher.CurrentLogicCounter,
            point => Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)?.CollisionData ?? CollisionData.NONE,
            subtype => dispatcher.SpawnGarakutaPiece(this, current, subtype), current.BothArrived, current.RemovePieces);
        Origin = motion.Origin;
        Velocity = motion.Velocity;
        Direction = motion.Facing;
        if (motion.Health != before)
            Health = motion.Health;
        Invincible = motion.Hidden;
        Visible = !motion.Hidden || (dispatcher.CurrentLogicCounter & 1) == 0;
        SetCurrentAnimationByName("Original", motion.Animation.Frame);
        Animating = false;
    }
    protected override bool OnBreak()
    {
        var current = EnsureControl();
        if (current.Motion.BreakLayer())
            return base.OnBreak();
        Health = current.Motion.Health;
        OnExplode();
        X2EnemyFactories.EnsureDispatcher(Engine).QueueGarakutaFragments(Origin, Direction, current.Motion.Layer);
        SetCurrentAnimationByName("Original", current.Motion.Animation.Frame);
        Animating = false;
        return false;
    }
    protected override void OnExplode()
    {
        X2EnemyFactories.EnsureDispatcher(Engine).SpawnExplosion(Origin);
    }

    protected override void OnDeath()
    {
        Control?.RemovePieces();
        base.OnDeath();
    }
    protected override Box GetHitbox()
    {
        return Control?.Motion.Layer == 2
        ? new(1 * -Direction.GetHorizontalSignal() - 12, -19, 24, 28)
        : new(3 * -Direction.GetHorizontalSignal() - 11, -34, 22, 44);
    }

    public override FixedSingle GetGravity()
    {
        return FixedSingle.FromSubpixels(64);
    }

    protected override void DoPhysics()
    {
    }
}
