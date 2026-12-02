using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>Functional GansekiMine controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class GansekiMine : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(GansekiMine), new(EnemyMotion.Hop, EnemyAttack.None, EnemyDefense.Normal, Health: 5, Damage: 2, Speed: 0.5, Range: 144, Period: 90, Active: 48, JumpSpeed: 2.5, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
