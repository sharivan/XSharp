using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X2;

/// <summary>Functional HangedReploid controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class HangedReploid : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(HangedReploid), new(EnemyMotion.Drop, EnemyAttack.Spread, EnemyDefense.Normal, Health: 8, Damage: 2, Speed: 2, Range: 160, Period: 150, Active: 80, JumpSpeed: 4, ShotSpeed: 2));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
