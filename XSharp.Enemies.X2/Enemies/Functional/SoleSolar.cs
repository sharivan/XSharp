using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X2;

/// <summary>Functional SoleSolar controller. Functional defaults; native timing and weapon tables remain under review.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class SoleSolar : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(SoleSolar), new(EnemyMotion.Wave, EnemyAttack.Aimed, EnemyDefense.Normal, Health: 6, Damage: 2, Speed: 0.75, Range: 192, Period: 100, Active: 40, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void OnProjectileCreated(EnemyShot projectile)
    {
        PlayNativeSound(0x5E, "Sole Solar primary beam"); // $07:B0B6, successful projectile 07 allocation.
    }
}
