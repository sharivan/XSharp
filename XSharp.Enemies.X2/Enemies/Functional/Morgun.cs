using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X2;

/// <summary>Functional Morgun controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class Morgun : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Morgun), new(EnemyMotion.Crawl, EnemyAttack.Lob, EnemyDefense.Normal, Health: 1, Damage: 1, Speed: 1, Range: 192, Period: 96, Active: 40, JumpSpeed: 4, ShotSpeed: 4));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
