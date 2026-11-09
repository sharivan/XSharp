using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X2;

/// <summary>Functional CannonDriver controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class CannonDriver : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(CannonDriver), new(EnemyMotion.Stationary, EnemyAttack.Spread, EnemyDefense.Normal, Health: 16, Damage: 4, Speed: 0, Range: 224, Period: 96, Active: 40, JumpSpeed: 4, ShotSpeed: 3, Burst: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
