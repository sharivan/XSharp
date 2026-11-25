using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

/// <summary>Cannon Driver content and native art. The body stays idle while its validated controls
/// are connected; introductory pieces have their own native adapter. See cannon-driver-validation.md.</summary>
public sealed class CannonDriver : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(CannonDriver), new(EnemyMotion.Stationary, EnemyAttack.Spread, EnemyDefense.Normal, Health: 10, Damage: 2, Speed: 0, Range: 224, Period: 96, Active: 40, JumpSpeed: 4, ShotSpeed: 3, Burst: 3),nativeAnimation:true);
    public override EnemyDefinition Definition => Data;
    // $06:C29D selects the three native controllers. The introductory subtype 0
    // starts at $03:8DBC (10 HP); active subtypes 1/2 use $03:8ED6/8F71 (40 HP).
    protected override EnemyProfile SelectProfile() => Subtype is 1 or 2
        ? Data.Profile with { Health = 40 } : Data.Profile;
    [Precache] internal static void Precache()
    {
        EnemyDefinition.Precache(Data);Engine.PrecacheEntityAssets<CannonDriverFragment>();Engine.PrecacheEntityAssets<CannonDriverTrail>();
        Engine.PrecacheEntityAssets<CannonDriverHeavyProjectile>();Engine.PrecacheEntityAssets<X2EnemyExplosion>();Engine.PrecacheEntityAssets<X2ActorDispatcher>();
        Engine.PrecacheEntityAssets<CannonDriverLightProjectile>();
    }
    [NotSerializable] private bool heavyCueQueued;
    protected override void Fire(Vector target)
    {
        heavyCueQueued = false;
        base.Fire(target);
    }
    protected override void OnProjectileCreated(EnemyShot projectile)
    {
        // The current adapter emits heavy projectile 01 art/damage. Native 24 follows
        // successful allocation ($03:8EC1/8F6C); the separate light attack uses command 01.
        if (heavyCueQueued) return;
        heavyCueQueued = true;
        PlayNativeSound(0x24, "Cannon Driver heavy cannon volley");
    }
}
