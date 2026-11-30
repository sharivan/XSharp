using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X1;

/// <summary>Functional SeaAttacker; original assembly resources, approximate control and timing.</summary>
public sealed class SeaAttacker : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(SeaAttacker), new(EnemyMotion.Swim, EnemyAttack.None, Health: 2, Damage: 2, Speed: 2, Period: 100, Active: 48));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
