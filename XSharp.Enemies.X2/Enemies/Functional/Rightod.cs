using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X2;

/// <summary>Functional Rightod controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class Rightod : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Rightod), new(EnemyMotion.Leech, EnemyAttack.Beam, EnemyDefense.Normal, Health: 4, Damage: 1, Speed: 1.25, Range: 176, Period: 120, Active: 40, JumpSpeed: 4, ShotSpeed: 3, Grab: true));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
