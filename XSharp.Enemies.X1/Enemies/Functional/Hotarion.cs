using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X1;

/// <summary>Functional Hotarion controller. Functional health and contact damage defaults; native review pending.
/// See docs/enemies/common-enemy-roster.md for native-data coverage and remaining fine parity.</summary>
public sealed class Hotarion : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Hotarion), new(EnemyMotion.Wave, EnemyAttack.Drop, EnemyDefense.Normal, Health: 2, Damage: 2, Speed: 1, Range: 160, Period: 90, Active: 32, JumpSpeed: 4, ShotSpeed: 2));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
