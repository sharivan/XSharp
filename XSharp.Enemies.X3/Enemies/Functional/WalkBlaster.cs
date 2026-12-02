using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>Functional WalkBlaster controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class WalkBlaster : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(WalkBlaster), new(EnemyMotion.Patrol, EnemyAttack.Horizontal, EnemyDefense.Normal, Health: 15, Damage: 3, Speed: 0.75, Range: 192, Period: 96, Active: 48, JumpSpeed: 4, ShotSpeed: 3, Burst: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void OnProjectileCreated(EnemyShot projectile)
    {
        PlayNativeSound(0x29, "Walk Blaster projectile launch"); // $07:E989, after successful $02:D8DE allocation.
    }
}
