using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X3;

/// <summary>Functional EarthCommander controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class EarthCommander : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(EarthCommander), new(EnemyMotion.Fly, EnemyAttack.Horizontal, EnemyDefense.Normal, Health: 5, Damage: 2, Speed: 1.25, Range: 192, Period: 96, Active: 40, JumpSpeed: 4, ShotSpeed: 3, Burst: 2));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
