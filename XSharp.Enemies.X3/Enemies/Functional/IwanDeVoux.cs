using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>Functional IwanDeVoux controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class IwanDeVoux : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(IwanDeVoux), new(EnemyMotion.Charge, EnemyAttack.None, EnemyDefense.Normal, Health: 10, Damage: 2, Speed: 2, Range: 192, Period: 120, Active: 80, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
