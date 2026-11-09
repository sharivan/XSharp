using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X2;

/// <summary>Functional JellySeeker controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class JellySeeker : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(JellySeeker), new(EnemyMotion.Swim, EnemyAttack.None, EnemyDefense.Normal, Health: 4, Damage: 2, Speed: 0.75, Range: 160, Period: 100, Active: 40, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
