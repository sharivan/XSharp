using XSharp.Enemies.Common;
using XSharp.Engine;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>ROM-derived Metal Wing flight ($83:DBA3..DCD2), without the former invented shooting pattern.
/// The native player-flag activation gate and falling death/debris stage remain integration work.</summary>
public sealed class MetalWing : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(MetalWing), new(EnemyMotion.Fly, Health: 2, Damage: 3, Speed: 4.5), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    public override bool UsesGenericController => false;
    private MetalWingControl control = new();
    private int age;
    public override int ControllerAge => age;
    public MetalWingNativeState NativeState => new(control.Mode, control.Substate, control.Timer,
        control.VelocityX, control.Animation.Remaining, control.Animation.Flags, control.Animation.Frame);
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void OnCreate()
    {
        base.OnCreate();
        SetAnimationNames("Idle", "Move", "Attack", "Original");
    }
    protected override void OnSpawn()
    {
        base.OnSpawn();
        age = 0;
        control = new();
        control.Reset();
        Direction = Direction.RIGHT;
        Velocity = (4.5, 0);
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        SyncAnimation();
    }
    protected override void UpdateController()
    {
        age++;
        short motion = control.Step((Subtype & 128) != 0, Origin.X, Engine.Camera.Left.Floor(), Engine.RNG.NextValue);
        Origin += new Vector(FixedSingle.FromSubpixels(motion), 0);
        Velocity = (FixedSingle.FromSubpixels(control.VelocityX), 0);
        Direction = Direction.RIGHT;
        SyncAnimation();
    }
    private void SyncAnimation()
    {
        SetCurrentAnimationByName("Original", control.Animation.Frame);
        Animating = false;
    }
    protected override void DoPhysics()
    {
    }
}

public readonly record struct MetalWingNativeState(byte FlightMode, byte Substate, byte Timer,
    short VelocityX, byte AnimationRemaining, byte AnimationFlags, byte Frame);
