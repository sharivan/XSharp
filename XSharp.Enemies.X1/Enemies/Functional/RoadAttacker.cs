using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional RoadAttacker controller. Functional health and contact damage defaults; native review pending.
/// See docs/enemies/common-enemy-roster.md for native-data coverage and remaining fine parity.</summary>
public sealed class RoadAttacker : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(RoadAttacker), new(EnemyMotion.Charge, EnemyAttack.Horizontal, EnemyDefense.Normal, Health: 8, Damage: 3, Speed: 3, Range: 240, Period: 100, Active: 72, JumpSpeed: 4, ShotSpeed: 4));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
