using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

/// <summary>Functional CannonDriver controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class CannonDriver : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(CannonDriver), new(EnemyMotion.Stationary, EnemyAttack.Spread, EnemyDefense.Normal, Health: 16, Damage: 4, Speed: 0, Range: 224, Period: 96, Active: 40, JumpSpeed: 4, ShotSpeed: 3, Burst: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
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
