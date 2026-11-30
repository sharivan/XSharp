using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>HeadGunnerCustomer, with its original alternate palette and functional variant attack.</summary>
public sealed class HeadGunnerCustomer : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(HeadGunnerCustomer), new(EnemyMotion.Patrol, EnemyAttack.Aimed, Health: 12, Damage: 4, Speed: 0.75, Period: 100, Active: 48));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void OnProjectileCreated(EnemyShot projectile)
    {
        PlayNativeSound(0x42, "Head Gunner Custom ballistic shot"); // X3 USA $07:C710; differs from standard variant's 13.
    }
}
