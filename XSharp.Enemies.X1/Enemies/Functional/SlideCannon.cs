using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional SlideCannon; original assembly resources, approximate control and timing.</summary>
public sealed class SlideCannon : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(SlideCannon), new(EnemyMotion.Slide, EnemyAttack.Aimed, Health: 6, Damage: 2, Speed: 1.5, Period: 160, Active: 72, DeathChildType: typeof(SlideCannonBase), Solid: true));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
