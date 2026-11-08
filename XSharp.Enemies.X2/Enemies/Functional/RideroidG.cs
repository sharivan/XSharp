using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X2;

/// <summary>Functional RideroidG controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class RideroidG : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(RideroidG), new(EnemyMotion.Patrol, EnemyAttack.Horizontal, EnemyDefense.Normal, Health: 24, Damage: 4, Speed: 0.75, Range: 160, Period: 120, Active: 48, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
