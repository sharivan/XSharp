using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X2;

/// <summary>Functional RoadRider controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class RoadRider : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(RoadRider), new(EnemyMotion.Fly, EnemyAttack.Horizontal, EnemyDefense.Normal, Health: 6, Damage: 2, Speed: 2.5, Range: 224, Period: 90, Active: 48, JumpSpeed: 4, ShotSpeed: 4));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
