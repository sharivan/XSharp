using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X2;

/// <summary>Functional PararoidS38 controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class PararoidS38 : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(PararoidS38), new(EnemyMotion.Leech, EnemyAttack.None, EnemyDefense.Normal, Health: 1, Damage: 1, Speed: 1.25, Range: 160, Period: 90, Active: 32, JumpSpeed: 4, ShotSpeed: 3, Grab: true));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
