using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X2;

/// <summary>Functional MechaArm controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class MechaArm : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(MechaArm), new(EnemyMotion.Extend, EnemyAttack.None, EnemyDefense.Armored, Health: 32, Damage: 0, Speed: 2, Range: 160, Period: 160, Active: 64, JumpSpeed: 4, ShotSpeed: 3, Grab: true));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
