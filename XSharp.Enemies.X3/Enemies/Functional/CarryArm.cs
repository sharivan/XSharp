using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>Functional CarryArm controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class CarryArm : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(CarryArm), new(EnemyMotion.Fly, EnemyAttack.None, EnemyDefense.Armored, Health: 5, Damage: 0, Speed: 1.25, Range: 192, Period: 144, Active: 48, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
