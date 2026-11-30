using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;
namespace XSharp.Enemies.X1;
/// <summary>A falling, damageable scrap pile; gravity and landing use the regular engine collider.</summary>
public sealed class Scrap : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Scrap), new(EnemyMotion.Patrol, Health: 12, Damage: 3, Speed: 0));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
