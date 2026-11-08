using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional RollingGabyoall controller. Health initialization at $87D17F; Damage initialization at $87D185
/// See docs/enemies/common-enemy-roster.md for native-data coverage and remaining fine parity.</summary>
public sealed class RollingGabyoall : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(RollingGabyoall), new(EnemyMotion.Patrol, EnemyAttack.None, EnemyDefense.Armored, Health: 1, Damage: 3, Speed: 1, Range: 128, Period: 90, Active: 32, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
