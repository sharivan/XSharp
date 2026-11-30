using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X2;

/// <summary>Functional ChopRegister controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class ChopRegister : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(ChopRegister), new(EnemyMotion.Orbit, EnemyAttack.None, EnemyDefense.Armored, Health: 32, Damage: 4, Speed: 1.5, Range: 192, Period: 160, Active: 60, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
