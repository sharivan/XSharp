using XSharp.Enemies.Common;
using XSharp.Enemies.Common.Native;
using XSharp.Engine;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X1;

/// <summary>X1 $82:AAD0: native fall, water run, jump preparation and projectile allocation.
/// Global original-game scheduling and scrolling-water context remain host responsibilities.</summary>
public sealed class Amenhopper : OriginalAnimatedEnemy
{
    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(Amenhopper), new(EnemyMotion.Hop,
        Health: 2, Damage: 2), nativeAnimation: true);
    public override EnemyDefinition Definition => Data;
    internal AmenhopperMotion Motion { get; private set; } = null!;
    /// <summary>Original room water displacement. Zero for a static water surface.</summary>
    public byte WaterOffset
    {
        get; set;
    }
    private byte terrainBelow, terrainSide;
    private long initializedFrame;
    protected override bool UseX1StandardBusterDamage => true;
    protected override FixedSingle LegacyHealthScale => 1;

    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
        Engine.PrecacheEntityAssets<AmenhopperProjectile>();
        Engine.PrecacheEntityAssets<AmenhopperSplash>();
        Engine.PrecacheEntityAssets<SnesObjectPoolController>();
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
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        KillOnOffscreen = false;
        terrainBelow = terrainSide = 0;
        Direction = Direction.LEFT;
        Motion = new(Origin, Direction);
        OriginalAnimation = Motion.Animation;
        initializedFrame = Engine.FrameCounter;
        Advance();
    }
    protected override void ThinkOriginalControl()
    {
        if (initializedFrame != Engine.FrameCounter)
            Advance();
    }
    private void Advance()
    {
        Motion.Advance(unchecked((ushort) Engine.Player.Origin.X.Floor()), WaterOffset,
            Resolve, CollisionAt, () => Engine.RNG.NextValue(),
            p => AmenhopperSplash.Emit(p, WaterOffset), AmenhopperProjectile.Emit);
        Origin = Motion.Origin;
        Direction = Motion.Facing;
        Velocity = (FixedSingle.FromSubpixels(Motion.Horizontal), FixedSingle.FromSubpixels(-Motion.Upward));
        if (unchecked((ushort) (Origin.X.Floor() - Engine.Camera.Left.Floor() + 64)) >= 384 ||
           unchecked((ushort) (Origin.Y.Floor() - Engine.Camera.Top.Floor() + 64)) >= 352)
            Kill();
    }
    private AmenhopperTerrainResult Resolve(AmenhopperTerrainQuery q)
    {
        var result = AmenhopperRuntime.Resolve(q, Motion.Facing == Direction.RIGHT,
            new(-1, -4, 17, 10, 12), terrainBelow, terrainSide);
        terrainBelow = result.Below;
        terrainSide = result.Side;
        return new(result.Origin, result.Contact, result.Below, result.Airborne != 0);
    }
    protected override Box GetHitbox()
    {
        return new(-11, -10, 26, 16);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        return AmenhopperRuntime.WeaponDamage(attacker, base.GetWeaponDamage(attacker, damage));
    }

    protected override void DropItems()
    {
        AmenhopperRuntime.Drop(Origin, 1);
    }
}

/// <summary>Services shared by the two source controllers, without a generic AI.</summary>
internal static class AmenhopperRuntime
{
    internal static ReadOnlySpan<byte> DamageTable => [1, 2, 4, 4, 32, 4, 2, 3, 2, 4, 1, 1, 2, 2, 2, 4, 3, 0, 4, 1, 4, 6, 6, 8, 4, 5, 10, 127, 16, 1];
    internal static FixedSingle WeaponDamage(Sprite attacker, FixedSingle fallback)
    {
        return attacker is INativeWeaponAttack { UsesOriginalWeaponDamage: true, WeaponGame: XSharp.Engine.Content.OriginalGame.X1, NativeWeaponIndex: < 30 } attack
            ? DamageTable[attack.NativeWeaponIndex] : fallback;
    }

    internal static X1TerrainResult Resolve(AmenhopperTerrainQuery q, bool mirrored, X1TerrainCollider box, byte below, byte side)
    {
        return X1EnemyTerrain.Resolve(q.Moved, unchecked((ushort) q.Previous.X.Floor()), unchecked((ushort) q.Previous.Y.Floor()),
                q.Upward, q.Gravity, q.Airborne ? (byte) 255 : (byte) 0, mirrored, box,
                p => (byte) (BaseEngine.Engine.World.ForegroundLayout.GetMapFrom(new Vector(p.X, p.Y) + Consts.WORLD_OFFSET)?.CollisionData ?? 0), below, side);
    }

    internal static void Drop(Vector origin, byte row)
    {
        var engine = BaseEngine.Engine;
        // A failed item allocation must still consume the source RNG call.
        var kind = AmenhopperDrops.Select(row, unchecked((byte) engine.RNG.NextValue()));
        if (engine.Entities.Count >= Consts.MAX_ENTITIES - 1)
            return;
        switch (kind)
        {
            case AmenhopperDropKind.SmallHealth:
                engine.DropSmallHealthRecover(origin, Consts.ITEM_DURATION_FRAMES);
                break;
            case AmenhopperDropKind.BigHealth:
                engine.DropBigHealthRecover(origin, Consts.ITEM_DURATION_FRAMES);
                break;
            case AmenhopperDropKind.SmallAmmo:
                engine.DropSmallAmmoRecover(origin, Consts.ITEM_DURATION_FRAMES);
                break;
            case AmenhopperDropKind.BigAmmo:
                engine.DropBigAmmoRecover(origin, Consts.ITEM_DURATION_FRAMES);
                break;
            case AmenhopperDropKind.Life:
                engine.DropLifeUp(origin, Consts.ITEM_DURATION_FRAMES);
                break;
        }
    }
}
