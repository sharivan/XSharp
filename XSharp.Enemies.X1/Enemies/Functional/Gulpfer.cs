using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X1;

/// <summary>Functional Gulpfer controller. Health initialization at $82A3CF; Damage initialization at $82A3D3
/// See docs/enemies/common-enemy-roster.md for native-data coverage and remaining fine parity.</summary>
public sealed class Gulpfer : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Gulpfer), new(EnemyMotion.Swim, EnemyAttack.None, EnemyDefense.ClosedUntilNear, Health: 10, Damage: 2, Speed: 1, Range: 112, Period: 120, Active: 35, JumpSpeed: 4, ShotSpeed: 3, Grab: true));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
