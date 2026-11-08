using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional SlideCannon; original assembly resources, approximate control and timing.</summary>
public sealed class SlideCannon : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(SlideCannon), new(EnemyMotion.Lift, EnemyAttack.Aimed, Health: 6, Damage: 2, Speed: 0.5, Period: 100, Active: 48));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
