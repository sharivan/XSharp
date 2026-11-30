using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X1;

/// <summary>Functional ScrapRobo; original assembly resources, approximate control and timing.</summary>
public sealed class ScrapRobo : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(ScrapRobo), new(EnemyMotion.Patrol, EnemyAttack.Beam, Health: 8, Damage: 3, Speed: 0.5, Period: 100, Active: 48));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
