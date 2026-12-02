using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>Functional MetaCapsule controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class MetaCapsule : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(MetaCapsule), new(EnemyMotion.Stationary, EnemyAttack.Spread, EnemyDefense.ShieldWhenIdle, Health: 5, Damage: 2, Speed: 0, Range: 160, Period: 120, Active: 48, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
