using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X2;

/// <summary>Functional CrashRoader controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class CrashRoader : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(CrashRoader), new(EnemyMotion.Charge, EnemyAttack.None, EnemyDefense.Normal, Health: 8, Damage: 2, Speed: 3, Range: 240, Period: 120, Active: 80, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
