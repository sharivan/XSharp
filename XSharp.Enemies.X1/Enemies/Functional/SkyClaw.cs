using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X1;

/// <summary>Functional SkyClaw controller. Health initialization at $87C3AC; Damage initialization at $87C3A8
/// See docs/enemies/common-enemy-roster.md for native-data coverage and remaining fine parity.</summary>
public sealed class SkyClaw : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(SkyClaw), new(EnemyMotion.Dive, EnemyAttack.None, EnemyDefense.Normal, Health: 2, Damage: 2, Speed: 2, Range: 160, Period: 128, Active: 64, JumpSpeed: 4, ShotSpeed: 3, Grab: true));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
