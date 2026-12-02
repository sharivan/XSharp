using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>Functional SnowRider controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class SnowRider : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(SnowRider), new(EnemyMotion.Charge, EnemyAttack.Horizontal, EnemyDefense.Normal, Health: 9, Damage: 3, Speed: 2.5, Range: 240, Period: 128, Active: 96, JumpSpeed: 4, ShotSpeed: 3, DeathChildType: typeof(SnowRiderPilot)));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
