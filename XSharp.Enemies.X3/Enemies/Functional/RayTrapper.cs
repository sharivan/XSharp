using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>Historical functional actor retained for source compatibility. The guessed
/// association with X3 event 10 is invalid; the original handler redirects to a fixed
/// screen/palette controller. This actor is excluded from the original-game roster.</summary>
public sealed class RayTrapper : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(RayTrapper), new(EnemyMotion.Stationary, EnemyAttack.None, EnemyDefense.Normal, Health: 5, Damage: 1, Speed: 0, Range: 192, Period: 96, Active: 48, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
