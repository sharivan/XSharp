using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X3;

/// <summary>Functional Atareeter controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class Atareeter : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Atareeter), new(EnemyMotion.Hop, EnemyAttack.Horizontal, EnemyDefense.Normal, Health: 30, Damage: 8, Speed: 1, Range: 160, Period: 96, Active: 48, JumpSpeed: 5, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
