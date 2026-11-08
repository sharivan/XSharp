using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional MadPecker controller. Health initialization at $82A814; Damage initialization at $82A818
/// See docs/enemies/common-enemy-roster.md for native-data coverage and remaining fine parity.</summary>
public sealed class MadPecker : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(MadPecker), new(EnemyMotion.Stationary, EnemyAttack.Spawn, EnemyDefense.Normal, Health: 6, Damage: 2, Speed: 0, Range: 200, Period: 100, Active: 32, JumpSpeed: 4, ShotSpeed: 2, ChildType: typeof(MadPeckerHatchling)));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
