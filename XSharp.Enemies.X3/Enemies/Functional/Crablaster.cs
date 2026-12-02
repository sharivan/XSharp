using XSharp.Enemies.Common;
using XSharp.Engine.Graphics;

namespace XSharp.Enemies.X3;

/// <summary>Functional Crablaster controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class Crablaster : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Crablaster), new(EnemyMotion.Patrol, EnemyAttack.Aimed, EnemyDefense.ShieldWhenIdle, Health: 12, Damage: 2, Speed: 0.5, Range: 160, Period: 96, Active: 48, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    protected override void OnProjectileCreated(EnemyShot projectile)
    {
        PlayNativeSound(0x38, "Crablaster spark shot"); // X3 USA $07:B982, successful allocation only.
    }
}
