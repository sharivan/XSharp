using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;
namespace XSharp.Enemies.X3;
/// <summary>The rider remains active after losing its snow vehicle.</summary>
public sealed class SnowRiderPilot : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(SnowRiderPilot), new(EnemyMotion.Hop, EnemyAttack.Horizontal, Health: 5, Damage: 2, Speed: 1));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
