using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional RayTrap controller. Health initialization at $87BAB2
/// See docs/enemies/common-enemy-roster.md for native-data coverage and remaining fine parity.</summary>
public sealed class RayTrap : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(RayTrap), new(EnemyMotion.Stationary, EnemyAttack.Spread, EnemyDefense.Normal, Health: 1, Damage: 3, Speed: 0, Range: 192, Period: 96, Active: 32, JumpSpeed: 4, ShotSpeed: 4));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
