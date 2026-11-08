using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X1;

/// <summary>Functional Flamer; original assembly resources, approximate control and timing.</summary>
public sealed class Flamer : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Flamer), new(EnemyMotion.Stationary, EnemyAttack.Beam, Health: 4, Damage: 2, Speed: 0, Period: 100, Active: 48));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
