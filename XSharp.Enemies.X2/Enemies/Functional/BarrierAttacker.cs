using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X2;

/// <summary>Functional BarrierAttacker controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class BarrierAttacker : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(BarrierAttacker), new(EnemyMotion.Wave, EnemyAttack.Aimed, EnemyDefense.ShieldWhenIdle, Health: 6, Damage: 2, Speed: 0.5, Range: 192, Period: 100, Active: 48, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
