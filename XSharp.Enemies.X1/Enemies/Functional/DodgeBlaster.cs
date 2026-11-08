using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional DodgeBlaster controller. Health initialization at $829A2A; Damage initialization at $829A2E
/// See docs/enemies/common-enemy-roster.md for native-data coverage and remaining fine parity.</summary>
public sealed class DodgeBlaster : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(DodgeBlaster), new(EnemyMotion.Stationary, EnemyAttack.Horizontal, EnemyDefense.ShieldWhenIdle, Health: 3, Damage: 2, Speed: 0, Range: 180, Period: 80, Active: 32, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
