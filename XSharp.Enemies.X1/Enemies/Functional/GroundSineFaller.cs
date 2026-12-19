using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X1;

/// <summary>X1 object10, nonzero subtype: group13 ground-capable Sine Faller.
/// Shares the original airborne pursuit, but has its own terrain/settling states and art.</summary>
public sealed class GroundSineFaller : OriginalAnimatedEnemy, IX1LegacyPlacement
{
    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(GroundSineFaller),
        new(EnemyMotion.Fly, Health: 1, Damage: 2), nativeAnimation: true)
    {
        PlacementParameters = (_, origin) => new { Origin = origin }
    };

    private void RestorePlacement() =>
        IX1LegacyPlacement.Restore(this, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    void ISerializableListener.OnDeserialized(Serializer serializer) => RestorePlacement();

    public override EnemyDefinition Definition => Data;
    internal GroundSineFallerMotion Motion
    {
        get; private set;
    }
    // $86:C8D5 contains combat data; its five-byte terrain portion starts at C8DA.
    internal static X1TerrainCollider TerrainCollider => new(0, 3, 11, 7, 0);
    private byte below, side;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<SmallHealthRecover>();
        Engine.PrecacheEntityAssets<BigHealthRecover>();
        Engine.PrecacheEntityAssets<SmallAmmoRecover>();
        Engine.PrecacheEntityAssets<BigAmmoRecover>();
        Engine.PrecacheEntityAssets<LifeUp>();
    }
    protected override void OnCreate()
    {
        base.OnCreate();
        SpawnFacedToPlayer = false;
    }
    protected override void InitializeOriginalControl()
    {
        RestorePlacement();
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        below = side = 0;
        Motion = new(Origin);
        OriginalAnimation = Motion.Animation;
    }
    protected override void OnPostSpawn()
    {
        base.OnPostSpawn();
        if (Engine.Entities.Count(e => e.Alive && !e.MarkedToRemove && e is GroundSineFaller or XSharp.Engine.Entities.Enemies.SineFaller) > 2)
            Kill();
    }
    protected override void ThinkOriginalControl()
    {
        Motion.Advance(Engine.Player?.Origin ?? Origin, Engine.Camera.Top.Floor(), Resolve);
        Origin = Motion.Origin;
        Velocity = (FixedSingle.FromSubpixels(Motion.Horizontal), FixedSingle.FromSubpixels(-Motion.Upward));
    }
    private X1TerrainResult Resolve(GroundSineFallerQuery query)
    {
        var result = X1EnemyTerrain.Resolve(query.Moved, unchecked((ushort) query.Previous.X.Floor()),
            unchecked((ushort) query.Previous.Y.Floor()), query.Upward, query.Gravity, query.Airborne,
            Direction == Direction.RIGHT, TerrainCollider, p => CollisionAt((p.X, p.Y)), below, side);
        below = result.Below;
        side = result.Side;
        return result;
    }
    protected override void OnHurt(Sprite victim, FixedSingle damage)
    {
        base.OnHurt(victim, damage);
        if (victim is Player)
            Motion.HurtPlayer();
    }
    protected override void OnTakeDamagePost(Sprite attacker, FixedSingle damage)
    {
        Motion.WeaponHit();
        base.OnTakeDamagePost(attacker, damage);
    }
    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        return AmenhopperRuntime.WeaponDamage(attacker, base.GetWeaponDamage(attacker, damage));
    }

    protected override Box GetHitbox()
    {
        return new(-11, -13, 22, 22);
    }

    protected override void OnExplode()
    {
        AmenhopperRuntime.Drop(Origin, 0);
        base.OnExplode();
    }
    protected override void DropItems()
    {
    }
}
