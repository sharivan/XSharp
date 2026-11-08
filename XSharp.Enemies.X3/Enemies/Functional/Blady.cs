using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X3;

/// <summary>Functional Blady controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class Blady : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Blady), new(EnemyMotion.Orbit, EnemyAttack.Returning, EnemyDefense.Normal, Health: 9, Damage: 2, Speed: 1.5, Range: 160, Period: 112, Active: 40, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
