using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>Functional MudPourer controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class MudPourer : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(MudPourer), new(EnemyMotion.Stationary, EnemyAttack.Drop, EnemyDefense.Armored, Health: 5, Damage: 1, Speed: 0, Range: 160, Period: 96, Active: 48, JumpSpeed: 4, ShotSpeed: 2, Burst: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
