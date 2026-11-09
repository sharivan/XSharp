using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X2;

/// <summary>Functional SeaCanthller controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class SeaCanthller : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(SeaCanthller), new(EnemyMotion.Swim, EnemyAttack.Aimed, EnemyDefense.Normal, Health: 12, Damage: 3, Speed: 0.75, Range: 192, Period: 120, Active: 40, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
