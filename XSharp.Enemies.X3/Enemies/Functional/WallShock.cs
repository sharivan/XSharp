using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X3;

/// <summary>Functional WallShock controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class WallShock : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(WallShock), new(EnemyMotion.Crawl, EnemyAttack.None, EnemyDefense.Armored, Health: 5, Damage: 2, Speed: 1.5, Range: 192, Period: 90, Active: 48, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
