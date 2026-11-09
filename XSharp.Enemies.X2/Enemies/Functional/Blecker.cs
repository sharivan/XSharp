using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X2;

/// <summary>Functional Blecker controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class Blecker : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Blecker), new(EnemyMotion.Drop, EnemyAttack.Aimed, EnemyDefense.ShieldWhenIdle, Health: 4, Damage: 2, Speed: 2, Range: 192, Period: 150, Active: 64, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
