using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X2;

/// <summary>Functional BariteLaser controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class BariteLaser : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(BariteLaser), new(EnemyMotion.Stationary, EnemyAttack.Beam, EnemyDefense.Normal, Health: 4, Damage: 2, Speed: 0, Range: 224, Period: 100, Active: 40, JumpSpeed: 4, ShotSpeed: 4));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
