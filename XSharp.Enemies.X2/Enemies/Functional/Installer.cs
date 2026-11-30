using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X2;

/// <summary>Functional Installer controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class Installer : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Installer), new(EnemyMotion.Patrol, EnemyAttack.None, EnemyDefense.Normal, Health: 20, Damage: 8, Speed: 1.5, Range: 160, Period: 180, Active: 60, JumpSpeed: 4, ShotSpeed: 3, Solid: true));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
