using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>Functional GansekiCarrier controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class GansekiCarrier : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(GansekiCarrier), new(EnemyMotion.Fly, EnemyAttack.Spawn, EnemyDefense.Normal, Health: 12, Damage: 4, Speed: 1, Range: 192, Period: 112, Active: 48, JumpSpeed: 4, ShotSpeed: 2, ChildType: typeof(GansekiMine)));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
