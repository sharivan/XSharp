using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X2;

/// <summary>Functional GarakutaRobot controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class GarakutaRobot : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(GarakutaRobot), new(EnemyMotion.Swim, EnemyAttack.Aimed, EnemyDefense.Normal, Health: 12, Damage: 2, Speed: 1, Range: 160, Period: 100, Active: 48, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
