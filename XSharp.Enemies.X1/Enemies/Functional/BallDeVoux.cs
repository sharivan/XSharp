using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional BallDeVoux controller. Health initialization at $82D241; Damage initialization at $82D23D
/// See docs/enemies/common-enemy-roster.md for native-data coverage and remaining fine parity.</summary>
public sealed class BallDeVoux : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(BallDeVoux), new(EnemyMotion.Hop, EnemyAttack.None, EnemyDefense.Normal, Health: 4, Damage: 1, Speed: 1.5, Range: 160, Period: 44, Active: 32, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
