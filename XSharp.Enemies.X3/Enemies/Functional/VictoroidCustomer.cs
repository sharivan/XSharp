using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>VictoroidCustomer, with its original alternate palette and functional variant attack.</summary>
public sealed class VictoroidCustomer : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(VictoroidCustomer), new(EnemyMotion.Patrol, EnemyAttack.Spread, Health: 30, Damage: 8, Speed: 0.5, Period: 100, Active: 48));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
