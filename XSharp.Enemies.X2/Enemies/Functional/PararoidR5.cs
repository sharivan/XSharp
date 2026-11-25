using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X2;

/// <summary>Functional PararoidR5 controller. Functional defaults; native timing and weapon tables remain under review.
/// Native initial HP 5 and gravity 48/256 are pinned in docs/enemies/native/pararoid-r5-source.json.</summary>
public sealed class PararoidR5 : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(PararoidR5), new(EnemyMotion.Patrol, EnemyAttack.None, EnemyDefense.Normal, Health: 5, Damage: 2, Speed: 1.25, Gravity: 0.1875, Range: 120, Period: 90, Active: 32, JumpSpeed: 4, ShotSpeed: 3, Grab: true));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
