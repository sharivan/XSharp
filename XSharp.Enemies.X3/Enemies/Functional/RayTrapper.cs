using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X3;

/// <summary>Functional RayTrapper controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class RayTrapper : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(RayTrapper), new(EnemyMotion.Stationary, EnemyAttack.Aimed, EnemyDefense.Normal, Health: 5, Damage: 1, Speed: 0, Range: 192, Period: 96, Active: 48, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
