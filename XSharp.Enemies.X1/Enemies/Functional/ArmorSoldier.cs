using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional ArmorSoldier controller. Health initialization at $83C5D9; Damage initialization at $83C5D5
/// See docs/enemies/common-enemy-roster.md for native-data coverage and remaining fine parity.</summary>
public sealed class ArmorSoldier : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(ArmorSoldier), new(EnemyMotion.Patrol, EnemyAttack.None, EnemyDefense.Normal, Health: 16, Damage: 3, Speed: 0.75, Range: 160, Period: 100, Active: 40, JumpSpeed: 4, ShotSpeed: 3, DeathChildType: typeof(ArmorSoldierPilot)));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
