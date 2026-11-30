using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>Functional Hangerter controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class Hangerter : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Hangerter), new(EnemyMotion.Fly, EnemyAttack.None, EnemyDefense.Normal, Health: 5, Damage: 1, Speed: 1, Range: 192, Period: 120, Active: 48, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
