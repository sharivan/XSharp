using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X2;

/// <summary>Functional Fishern controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class Fishern : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Fishern), new(EnemyMotion.Swim, EnemyAttack.None, EnemyDefense.Normal, Health: 4, Damage: 2, Speed: 1.5, Range: 176, Period: 100, Active: 40, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
