using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X2;

/// <summary>Functional TubamailS controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class TubamailS : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(TubamailS), new(EnemyMotion.Fly, EnemyAttack.Aimed, EnemyDefense.Normal, Health: 4, Damage: 2, Speed: 1.5, Range: 192, Period: 100, Active: 40, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
