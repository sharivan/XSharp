using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional MoleBorer controller. Functional health and contact damage defaults; native review pending.
/// See docs/enemies/common-enemy-roster.md for native-data coverage and remaining fine parity.</summary>
public sealed class MoleBorer : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(MoleBorer), new(EnemyMotion.Patrol, EnemyAttack.None, EnemyDefense.FrontalShield, Health: 16, Damage: 4, Speed: 0.75, Range: 256, Period: 90, Active: 32, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
