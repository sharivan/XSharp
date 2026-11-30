using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>Functional Hotareeca controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class Hotareeca : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Hotareeca), new(EnemyMotion.Swim, EnemyAttack.Aimed, EnemyDefense.Normal, Health: 32, Damage: 2, Speed: 0.5, Range: 176, Period: 120, Active: 48, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
