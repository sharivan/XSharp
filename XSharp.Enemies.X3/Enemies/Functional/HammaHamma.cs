using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>Functional HammaHamma controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class HammaHamma : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(HammaHamma), new(EnemyMotion.Patrol, EnemyAttack.Returning, EnemyDefense.FrontalShield, Health: 31, Damage: 3, Speed: 0.5, Range: 192, Period: 112, Active: 48, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
