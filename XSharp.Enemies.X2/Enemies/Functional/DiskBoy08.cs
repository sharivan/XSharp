using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X2;

/// <summary>Functional DiskBoy08 controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class DiskBoy08 : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(DiskBoy08), new(EnemyMotion.Patrol, EnemyAttack.Returning, EnemyDefense.ShieldWhenIdle, Health: 8, Damage: 2, Speed: 0.5, Range: 192, Period: 100, Active: 48, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
