using XSharp.Engine.Graphics;
using XSharp.Enemies.Common;

namespace XSharp.Enemies.X3;

/// <summary>HeadGunnerCustomer, with its original alternate palette and functional variant attack.</summary>
public sealed class HeadGunnerCustomer : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(HeadGunnerCustomer), new(EnemyMotion.Patrol, EnemyAttack.Aimed, Health: 12, Damage: 4, Speed: 0.75, Period: 100, Active: 48));
    public override EnemyDefinition Definition => Data;
    [Precache] internal static void Precache() => EnemyDefinition.Precache(Data);
}
