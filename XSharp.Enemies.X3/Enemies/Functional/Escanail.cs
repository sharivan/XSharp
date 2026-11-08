using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X3;

/// <summary>Functional Escanail controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class Escanail : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Escanail), new(EnemyMotion.Patrol, EnemyAttack.Horizontal, EnemyDefense.Armored, Health: 63, Damage: 1, Speed: 0.5, Range: 128, Period: 144, Active: 48, JumpSpeed: 4, ShotSpeed: 2, Burst: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
