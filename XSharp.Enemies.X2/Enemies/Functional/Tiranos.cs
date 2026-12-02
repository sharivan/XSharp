using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;
using XSharp.Serialization;

namespace XSharp.Enemies.X2;

/// <summary>Functional Tiranos controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class Tiranos : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Tiranos), new(EnemyMotion.Patrol, EnemyAttack.Spread, EnemyDefense.Normal, Health: 12, Damage: 3, Speed: 0.5, Range: 192, Period: 120, Active: 48, JumpSpeed: 4, ShotSpeed: 3, Burst: 2));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    [NotSerializable] private bool shotCueQueued;
    protected override void Fire(Vector target)
    {
        shotCueQueued = false;
        base.Fire(target);
    }
    protected override void OnProjectileCreated(EnemyShot projectile)
    {
        // $03:CA14..CA43 queues 13 after allocating the primary 1C projectile,
        // before the additional allocation. The functional spread is one attack, not three cues.
        if (shotCueQueued)
            return;
        shotCueQueued = true;
        PlayNativeSound(0x13, "Tiranos projectile launch");
    }
}
