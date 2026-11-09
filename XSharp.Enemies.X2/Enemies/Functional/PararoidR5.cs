using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X2;

/// <summary>Functional PararoidR5 controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class PararoidR5 : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(PararoidR5), new(EnemyMotion.Patrol, EnemyAttack.None, EnemyDefense.Normal, Health: 4, Damage: 2, Speed: 1.25, Range: 120, Period: 90, Active: 32, JumpSpeed: 4, ShotSpeed: 3, Grab: true));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
