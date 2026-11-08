using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X3;

/// <summary>Functional WindTurbine controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class WindTurbine : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(WindTurbine), new(EnemyMotion.Stationary, EnemyAttack.Horizontal, EnemyDefense.Armored, Health: 32, Damage: 1, Speed: 0, Range: 224, Period: 80, Active: 48, JumpSpeed: 4, ShotSpeed: 3, Burst: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
