using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional MadPeckerHatchling; original assembly resources, approximate control and timing.</summary>
public sealed class MadPeckerHatchling : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(MadPeckerHatchling), new(EnemyMotion.Fly, EnemyAttack.None, Health: 1, Damage: 1, Speed: 2, Period: 100, Active: 48));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
