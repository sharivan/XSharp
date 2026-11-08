using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X3;

/// <summary>Functional WallCancer controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class WallCancer : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(WallCancer), new(EnemyMotion.Crawl, EnemyAttack.Lob, EnemyDefense.Normal, Health: 12, Damage: 2, Speed: 0.5, Range: 192, Period: 120, Active: 48, JumpSpeed: 4, ShotSpeed: 4));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
