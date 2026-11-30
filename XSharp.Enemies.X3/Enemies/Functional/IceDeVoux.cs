using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>IceDeVoux, with its original alternate palette and functional variant attack.</summary>
public sealed class IceDeVoux : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(IceDeVoux), new(EnemyMotion.Charge, EnemyAttack.None, Health: 10, Damage: 2, Speed: 2, Period: 100, Active: 48));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
