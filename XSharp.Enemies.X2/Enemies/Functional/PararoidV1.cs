using XSharp.Enemies.Common;
using XSharp.Engine.Entities;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

/// <summary>ROM-derived vertical arcs, periodic tracking and horizontal charge.
/// Native damage/drop tables and complete runtime parity remain under review.</summary>
public sealed class PararoidV1 : ContentEnemy, IX2LegacyPlacement
{
    void ISerializableListener.OnDeserialized(Serializer serializer) =>
        IX2LegacyPlacement.Restore(this, serializer, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(PararoidV1), new(EnemyMotion.Fly, EnemyAttack.None,
        EnemyDefense.Normal, Health: 4, Damage: 2, Speed: 0.5, Range: 56, Period: 21, Active: 25, JumpSpeed: 0, ShotSpeed: 3), nativeAnimation: true)
    {
        // $01:BC05 combines the placement with the sprite flags, then $01:BC2E tests bit 6.
        PlacementParameters = (source, origin) => new { Origin = origin, StartFacingRight = (source & 0x40) != 0 }
    };

    public bool StartFacingRight
    {
        get => GetConfigurationValue(nameof(StartFacingRight), false);
        set => SetConfigurationValue(nameof(StartFacingRight), value);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage) =>
        X2CommonDamage.Resolve(X2CommonDamage.ClassOne, attacker, damage) ?? base.GetWeaponDamage(attacker, damage);

    public override EnemyDefinition Definition => Data;
    public override bool CanBeCrystallized => true; // $01:BBFD selects row1, response01.
    public override bool UsesGenericController => false;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<PararoidV1Control>();
    }
    [NotSerializable] private PararoidV1Control? control;
    private PararoidV1Control? Control => control ??= Engine.Entities.OfType<PararoidV1Control>()
        .FirstOrDefault(actor => !actor.MarkedToRemove && actor.Body.Target == this);
    private PararoidV1Control EnsureControl()
    {
        if (Control is { } current)
            return current;
        control = Engine.Entities.Create<PararoidV1Control>().Target;
        control.Initialize(this);
        control.Spawn();
        return control;
    }
    public override int ControllerAge => Control?.Motion.Age ?? 0;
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
        var motion = EnsureControl().Motion;
        Origin = motion.Origin;
        Velocity = motion.Velocity;
        Direction = motion.Facing;
        SetCurrentAnimationByName("Original", motion.Animation.Frame);
        Animating = false;
    }
    protected override void UpdateController()
    {
        var motion = EnsureControl().Motion;
        motion.Advance(Engine.Player?.PixelOrigin ?? motion.Origin + (256, 256));
        Origin = motion.Origin;
        Velocity = motion.Velocity;
        Direction = motion.Facing;
        SetCurrentAnimationByName("Original", motion.Animation.Frame);
        Animating = false;
    }
    protected override Box GetHitbox()
    {
        return new(-11, -13, 22, 26); // $06:C2CE.
    }

    public override FixedSingle GetGravity()
    {
        return 0;
    }

    protected override void DoPhysics()
    {
    }
}
