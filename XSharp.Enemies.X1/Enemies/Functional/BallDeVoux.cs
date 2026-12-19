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

public enum BallDeVouxEntry { FallingLeft, FallingTowardPlayer, RollingTowardPlayer }

/// <summary>X1 $82:D1DE..D518: bouncing fall, deceleration, unfolding attack and
/// animation-driven ball travel. Detailed original-stage calibration is deferred.</summary>
public sealed class BallDeVoux : OriginalAnimatedEnemy, IX1LegacyPlacement
{
    public override byte? OriginalObjectPalette => Engine is { CurrentGame: XSharp.Engine.Content.OriginalGame.X1, CurrentLevel: 0 }
        ? PaletteName == "flashingPalette" ? (byte)0 : (byte)5
        : null;

    public static EnemyDefinition Data
    {
        get;
    } = new(typeof(BallDeVoux), new(EnemyMotion.Hop,
        Health: 4, Damage: 1), nativeAnimation: true)
    {
        PlacementParameters = (source, origin) => new { Origin = origin, Entry = DecodeEntry(source) }
    };

    internal static BallDeVouxEntry DecodeEntry(ushort source) => (source & 0xFF) switch
    {
        0 => BallDeVouxEntry.FallingLeft,
        < 128 => BallDeVouxEntry.FallingTowardPlayer,
        _ => BallDeVouxEntry.RollingTowardPlayer
    };

    public BallDeVouxEntry Entry
    {
        get => GetConfigurationValue(nameof(Entry), BallDeVouxEntry.FallingLeft);
        set => SetConfigurationValue(nameof(Entry), value);
    }

    private void RestorePlacement() =>
        IX1LegacyPlacement.Restore(this, GetConfigurationValue<object?>, SetConfigurationValue<object>);

    void ISerializableListener.OnDeserialized(Serializer serializer) => RestorePlacement();

    public override EnemyDefinition Definition => Data;
    internal BallDeVouxMotion Motion { get; private set; } = null!;
    private byte terrainBelow, terrainSide;
    private bool submitted;
    public override bool OwnsWeaponCollisionPass => SpawnOnCameraColumn && Engine.UpdatePlayerPhysicsBeforeActors;
    protected override FixedSingle LegacyHealthScale => 1;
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
        terrainBelow = terrainSide = 0;
        submitted = false;
        CheckCollisionWithWorld = CheckCollisionWithSolidSprites = false;
        Motion = new(Entry, Origin, unchecked((ushort) (Engine.Player?.Origin.X.Floor() ?? Origin.X.Floor())));
        OriginalAnimation = Motion.Animation;
        Direction = Motion.Facing;
    }
    protected override void ThinkOriginalControl()
    {
        // X1 US 1.1 $82:D1E5 dispatches $82:D232 alone on the first update.
        // The newly selected fall or roll routine runs on the next dispatch.
        if (!SpawnOnCameraColumn || ControllerAge != 1)
            Motion.Advance(Resolve, CollisionAt);
        Origin = Motion.Origin;
        Direction = Motion.Facing;
        Velocity = (FixedSingle.FromSubpixels(Motion.Horizontal), FixedSingle.FromSubpixels(-Motion.Upward));
        if (Motion.RequestsAttackContact && Engine.Player is { Alive: true, NoClip: false } player)
        {
            var box = Origin + new Box(Direction == Direction.RIGHT ? 11 : -41, 2, 30, 8);
            if (box.IsOverlaping(player.Hitbox.RoundOriginToFloor()))
                Hurt(player, ContactDamage);
        }
        // $84:9B43 checks the moved shot and body with the previous $0E.
        // $82:80B4 writes the new viewport submission only after that test.
        if (OwnsWeaponCollisionPass && submitted)
            CheckOriginalWeapons();
        if (!MarkedToRemove && Motion.SelfDestruct)
            Break();
        submitted = SpawnOnCameraColumn && !MarkedToRemove && InX1Viewport();
    }
    private X1TerrainResult Resolve(BallDeVouxTerrainQuery q)
    {
        var r = X1EnemyTerrain.Resolve(q.Moved, unchecked((ushort) q.Previous.X.Floor()), unchecked((ushort) q.Previous.Y.Floor()),
            q.Upward, q.Gravity, q.Airborne, q.Mirrored, q.Collider,
            p => CollisionAt(new Vector(p.X, p.Y)), terrainBelow, terrainSide);
        terrainBelow = r.Below;
        terrainSide = r.Side;
        return r;
    }
    protected override Box GetHitbox()
    {
        return Motion?.Mode == 6 ? new(-8, -9, 16, 22) : new(-7, -9, 14, 22);
    }

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        int table = Motion?.DamageSelector == 1 ? 0x86EF7D : 0x86EFD7;
        if (attacker is INativeWeaponAttack { UsesOriginalWeaponDamage: true, WeaponGame: XSharp.Engine.Content.OriginalGame.X1, NativeWeaponIndex: < 30 } attack)
            return Data.Art.OriginalAnimation.Read(table + attack.NativeWeaponIndex, true);
        // Retain configured custom profiles. Native X1 buster uses the source columns above.
        return base.GetWeaponDamage(attacker, damage);
    }
    protected override void OnExplode()
    {
        // D1FD runs drop1 before centered explosion23; self-destruction at D201 skips the drop.
        if (Motion?.SelfDestruct != true)
            AmenhopperRuntime.Drop(Origin, 1);
        base.OnExplode();
    }
    protected override void DropItems()
    {
    }
}
