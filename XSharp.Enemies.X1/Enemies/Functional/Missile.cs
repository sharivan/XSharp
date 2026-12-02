using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X1;

/// <summary>Functional Missile controller. Health initialization at $87BC93
/// See docs/enemies/common-enemy-roster.md for native-data coverage and remaining fine parity.</summary>
public sealed class Missile : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Missile), new(EnemyMotion.Fly, EnemyAttack.None, EnemyDefense.Normal, Health: 32, Damage: 3, Speed: 3, Range: 256, Period: 90, Active: 32, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
