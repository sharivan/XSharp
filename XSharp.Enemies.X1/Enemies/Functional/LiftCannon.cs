using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X1;

/// <summary>Functional LiftCannon controller. Health initialization at $87E819
/// See docs/enemies/common-enemy-roster.md for native-data coverage and remaining fine parity.</summary>
public sealed class LiftCannon : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(LiftCannon), new(EnemyMotion.Lift, EnemyAttack.Aimed, EnemyDefense.Normal, Health: 1, Damage: 3, Speed: 0.75, Range: 192, Period: 160, Active: 32, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
