using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional CragMan controller. Damage initialization at $83D8D4
/// See docs/enemies/common-enemy-roster.md for native-data coverage and remaining fine parity.</summary>
public sealed class CragMan : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(CragMan), new(EnemyMotion.Stationary, EnemyAttack.Lob, EnemyDefense.ClosedUntilNear, Health: 8, Damage: 2, Speed: 0, Range: 176, Period: 104, Active: 32, JumpSpeed: 4, ShotSpeed: 4));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
