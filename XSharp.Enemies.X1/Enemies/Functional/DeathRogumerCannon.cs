using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional DeathRogumerCannon controller. Health initialization at $87D419; Damage initialization at $87D421
/// See docs/enemies/common-enemy-roster.md for native-data coverage and remaining fine parity.</summary>
public sealed class DeathRogumerCannon : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(DeathRogumerCannon), new(EnemyMotion.Stationary, EnemyAttack.Horizontal, EnemyDefense.Normal, Health: 13, Damage: 3, Speed: 0, Range: 224, Period: 80, Active: 32, JumpSpeed: 4, ShotSpeed: 3, Burst: 2));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
