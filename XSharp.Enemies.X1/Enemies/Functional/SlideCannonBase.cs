using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;
namespace XSharp.Enemies.X1;
/// <summary>The cannon's solid stepping-stone base remains after destroying the gun.</summary>
public sealed class SlideCannonBase : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(SlideCannonBase), new(EnemyMotion.Stationary, Defense: EnemyDefense.Armored, Health: 32, Damage: 0, Speed: 0, Solid: true));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
