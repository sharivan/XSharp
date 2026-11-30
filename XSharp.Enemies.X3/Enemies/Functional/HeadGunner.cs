using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>Functional HeadGunner controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class HeadGunner : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(HeadGunner), new(EnemyMotion.Patrol, EnemyAttack.Horizontal, EnemyDefense.Normal, Health: 12, Damage: 4, Speed: 0.75, Range: 192, Period: 100, Active: 48, JumpSpeed: 4, ShotSpeed: 3, Burst: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void OnProjectileCreated(EnemyShot projectile)
    {
        PlayNativeSound(0x13, "Head Gunner shot"); // X3 USA $07:C69E.
    }
}
