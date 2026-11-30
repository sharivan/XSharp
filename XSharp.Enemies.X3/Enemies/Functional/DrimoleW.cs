using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>Functional DrimoleW controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class DrimoleW : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(DrimoleW), new(EnemyMotion.Charge, EnemyAttack.Horizontal, EnemyDefense.Normal, Health: 18, Damage: 4, Speed: 1.5, Range: 192, Period: 120, Active: 72, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void OnProjectileCreated(EnemyShot projectile)
    {
        PlayNativeSound(0x13, "Drimole-W primary projectile launch"); // $07:A839: projectile 07, subtype 0, successful allocation.
    }
}
