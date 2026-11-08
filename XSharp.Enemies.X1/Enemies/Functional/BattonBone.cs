using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional BattonBone; original assembly resources, approximate control and timing.</summary>
public sealed class BattonBone : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(BattonBone), new(EnemyMotion.Dive, EnemyAttack.None, Health: 2, Damage: 1, Speed: 1, Period: 100, Active: 48));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
