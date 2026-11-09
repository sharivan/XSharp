using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional ArmorSoldierPilot; original assembly resources, approximate control and timing.</summary>
public sealed class ArmorSoldierPilot : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(ArmorSoldierPilot), new(EnemyMotion.Hop, EnemyAttack.Horizontal, Health: 3, Damage: 2, Speed: 1.25, Period: 100, Active: 48));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
