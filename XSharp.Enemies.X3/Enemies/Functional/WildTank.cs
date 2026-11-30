using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>Functional WildTank controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class WildTank : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(WildTank), new(EnemyMotion.Patrol, EnemyAttack.Beam, EnemyDefense.Normal, Health: 18, Damage: 4, Speed: 0.5, Range: 192, Period: 120, Active: 48, JumpSpeed: 4, ShotSpeed: 4));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
