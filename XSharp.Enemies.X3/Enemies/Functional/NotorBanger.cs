using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X3;

/// <summary>Functional NotorBanger controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class NotorBanger : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(NotorBanger), new(EnemyMotion.Hop, EnemyAttack.Lob, EnemyDefense.Normal, Health: 9, Damage: 2, Speed: 1, Range: 192, Period: 110, Active: 40, JumpSpeed: 4, ShotSpeed: 4));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
