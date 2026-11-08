using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X2;

/// <summary>Functional PararoidV1 controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class PararoidV1 : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(PararoidV1), new(EnemyMotion.Leech, EnemyAttack.None, EnemyDefense.Normal, Health: 4, Damage: 2, Speed: 1, Range: 176, Period: 120, Active: 40, JumpSpeed: 4, ShotSpeed: 3, Grab: true));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
