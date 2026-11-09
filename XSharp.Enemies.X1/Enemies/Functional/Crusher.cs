using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional Crusher controller. Damage initialization at $8296A4
/// See docs/enemies/common-enemy-roster.md for native-data coverage and remaining fine parity.</summary>
public sealed class Crusher : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Crusher), new(EnemyMotion.Wave, EnemyAttack.Drop, EnemyDefense.Normal, Health: 4, Damage: 4, Speed: 1, Range: 128, Period: 100, Active: 32, JumpSpeed: 4, ShotSpeed: 2));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
