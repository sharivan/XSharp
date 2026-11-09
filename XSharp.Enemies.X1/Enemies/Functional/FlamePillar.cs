using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional FlamePillar controller. Health initialization at $87BDBB; Damage initialization at $87BDBF
/// See docs/enemies/common-enemy-roster.md for native-data coverage and remaining fine parity.</summary>
public sealed class FlamePillar : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(FlamePillar), new(EnemyMotion.Stationary, EnemyAttack.None, EnemyDefense.Armored, Health: 12, Damage: 2, Speed: 0, Range: 160, Period: 120, Active: 64, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
