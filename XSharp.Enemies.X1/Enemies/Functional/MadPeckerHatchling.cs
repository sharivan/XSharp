using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X1;

/// <summary>Legacy demo type alias for the early Creeper port. New spawns use Creeper.</summary>
public sealed class MadPeckerHatchling : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(MadPeckerHatchling), new(EnemyMotion.Patrol, EnemyAttack.None, Health: 1, Damage: 1, Speed: 2, Period: 100, Active: 48));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
