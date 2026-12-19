using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X2;

/// <summary>X2 event $19. Swim strokes and turns share one foreground sweep per moving update.</summary>
public sealed class Fishern : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Fishern),
        new(EnemyMotion.Swim, Health: 1, Damage: 1, Speed: 2, Period: 20), nativeAnimation: true)
    {
        PlacementParameters = (source, origin) => new
        {
            Origin = origin,
            ShiftOnApproach = (source & 0xFF) != 0
        }
    };

    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    public override int ControllerAge => motion?.Age ?? 0;
    public bool ShiftOnApproach { get; set; }
    private FishernMotion motion;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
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
        CheckCollisionWithWorld = true;
        CheckCollisionWithSolidSprites = false;
        motion = new(Origin, Engine.Player?.Origin ?? Origin, ShiftOnApproach);
        ApplyMotion();
    }

    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        ApplyMotion();
    }

    protected override void UpdateController()
    {
        motion.Advance(Engine.Player?.Origin ?? Origin, Engine.RNG.NextValue, CollisionAt, Sweep);
        ApplyMotion();
    }

    private void ApplyMotion()
    {
        Origin = motion.Origin;
        Velocity = motion.Velocity;
        Direction = motion.Facing;
        SetCurrentAnimationByName("Original", motion.Frame);
        Animating = false;
    }

    private byte CollisionAt(Vector point)
    {
        return (byte) (Engine.World.ForegroundLayout.GetMapFrom(point + Consts.WORLD_OFFSET)?.CollisionData ?? 0);
    }

    private (Vector Origin, bool Corner) Sweep(Vector velocity)
    {
        Velocity = velocity;
        base.DoPhysics();
        return (Origin, (BlockedLeft || BlockedRight) && (Landed || BlockedUp));
    }

    // Swim consumes the previous velocity, while the turn ramps before movement.
    protected override void DoPhysics() { }
    protected override Vector IntegratePhysicsVelocity(bool landed, bool blockedUp) => Velocity;
    protected override bool ClearHorizontalVelocityOnBlockedMotion => false;
    public override FixedSingle GetGravity() => 0;
    protected override Box GetHitbox() => new(-13, -9, 26, 18); // $06:C4FB
    protected override Box GetCollisionBox() => GetHitbox();
}
