using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X2;

/// <summary>Functional BarWaying controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class BarWaying : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(BarWaying), new(EnemyMotion.Extend, EnemyAttack.None, EnemyDefense.Normal, Health: 8, Damage: 2, Speed: 2, Range: 160, Period: 128, Active: 64, JumpSpeed: 4, ShotSpeed: 3, Solid: true));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
