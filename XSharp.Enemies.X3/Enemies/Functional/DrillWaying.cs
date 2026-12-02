using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>Functional extending Drill Waying device. The native projectile-pool
/// actor 14 is its attached drill mechanism, not a horizontal dust weapon.
/// Full composite control/slot reservation and terrain interaction remain pending.</summary>
public sealed class DrillWaying : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(DrillWaying), new(EnemyMotion.Extend, EnemyAttack.None, EnemyDefense.Normal, Health: 15, Damage: 3, Speed: 2, Range: 160, Period: 128, Active: 64, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
