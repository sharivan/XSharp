using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X2;

/// <summary>Functional Sabottein controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class Sabottein : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Sabottein), new(EnemyMotion.Stationary, EnemyAttack.None, EnemyDefense.Normal, Health: 7, Damage: 2, Speed: 0, Range: 144, Period: 120, Active: 40, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
