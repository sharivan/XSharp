using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional MetalWing controller. Health initialization at $83DBC1; Damage initialization at $83DBC9
/// See docs/enemies/common-enemy-roster.md for native-data coverage and remaining fine parity.</summary>
public sealed class MetalWing : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(MetalWing), new(EnemyMotion.Fly, EnemyAttack.Horizontal, EnemyDefense.Normal, Health: 2, Damage: 3, Speed: 2, Range: 192, Period: 90, Active: 32, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
