using XSharp.Enemies.Common;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Graphics;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Enemies.X3;

/// <summary>Functional Crablaster controller. Health and contact damage from the native five-byte sprite record.
/// See docs/enemies/common-enemy-roster.md for the functional approximation boundary.</summary>
public sealed class Crablaster : ContentEnemy
{
    public static EnemyDefinition Data { get; } = new(typeof(Crablaster), new(EnemyMotion.Patrol, EnemyAttack.Aimed, EnemyDefense.Normal, Health: 12, Damage: 2, Speed: 0.5, Range: 160, Period: 96, Active: 48, JumpSpeed: 4, ShotSpeed: 3));
    public override EnemyDefinition Definition => Data;
    [Precache]
    internal static void Precache()
    {
        EnemyDefinition.Precache(Data);
    }

    // X3 USA $07:B6A1 selects $06:BDC3, including while the shell is intact.
    protected override Box GetHitbox() => new(-23, -12, 46, 28);

    protected override FixedSingle GetWeaponDamage(Sprite attacker, FixedSingle damage)
    {
        // $04:CEDE, resistance row 2 at $06:E55D, columns $0E and $17.
        if (damage > 0 && attacker is X3TornadoFangWeapon drill)
            return drill.Charged ? 6 : 2;

        return base.GetWeaponDamage(attacker, damage);
    }

    protected override void OnProjectileCreated(EnemyShot projectile)
    {
        PlayNativeSound(0x38, "Crablaster spark shot"); // X3 USA $07:B982, successful allocation only.
    }
}
