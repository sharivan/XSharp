using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X2;

/// <summary>Functional GasPipe controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class GasPipe : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(GasPipe), new(EnemyMotion.Stationary, EnemyAttack.Horizontal, EnemyDefense.Armored, Health: 32, Damage: 3, Speed: 0, Range: 192, Period: 112, Active: 48, JumpSpeed: 4, ShotSpeed: 2, Burst: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
