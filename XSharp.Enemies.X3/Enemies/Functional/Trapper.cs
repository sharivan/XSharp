using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X3;

/// <summary>Functional Trapper controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class Trapper : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Trapper), new(EnemyMotion.Stationary, EnemyAttack.Lob, EnemyDefense.Armored, Health: 5, Damage: 1, Speed: 0, Range: 160, Period: 128, Active: 48, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
