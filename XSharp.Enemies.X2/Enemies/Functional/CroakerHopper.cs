using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X2;

/// <summary>Functional CroakerHopper controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class CroakerHopper : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(CroakerHopper), new(EnemyMotion.Hop, EnemyAttack.None, EnemyDefense.Normal, Health: 6, Damage: 2, Speed: 2, Range: 192, Period: 64, Active: 40, JumpSpeed: 4.75, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }
}
