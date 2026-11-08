using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X2;

/// <summary>Functional Beetron controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class Beetron : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Beetron), new(EnemyMotion.Fly, EnemyAttack.Horizontal, EnemyDefense.Normal, Health: 12, Damage: 3, Speed: 1.25, Range: 192, Period: 90, Active: 40, JumpSpeed: 4, ShotSpeed: 3, Burst: 2));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
