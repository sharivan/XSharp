using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional GroundSineFaller; original assembly resources, approximate control and timing.</summary>
public sealed class GroundSineFaller : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(GroundSineFaller), new(EnemyMotion.Hop, EnemyAttack.None, Health: 1, Damage: 2, Speed: 1.5, Period: 100, Active: 48));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
