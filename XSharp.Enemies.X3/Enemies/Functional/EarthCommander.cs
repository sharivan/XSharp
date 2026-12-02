using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Functional EarthCommander controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class EarthCommander : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(EarthCommander), new(EnemyMotion.Fly, EnemyAttack.Horizontal, EnemyDefense.Normal, Health: 5, Damage: 2, Speed: 1.25, Range: 192, Period: 96, Active: 40, JumpSpeed: 4, ShotSpeed: 3, Burst: 2));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void Fire(Vector target)
    {
        base.Fire(target);
        // $07:9BD5/9C71 queue once after the paired allocation helper returns,
        // including rejected allocations. The current functional volley is retained.
        PlayNativeSound(0x13, "Earth Commander volley launch");
    }
}
