using System;
using XSharp.Engine.Entities.Enemies;
using XSharp.Engine.Parity;
using XSharp.Engine.Players;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Weapons;

/// <summary>Player projectiles using the X2 weapon dispatcher at $00:D0F0.</summary>
public abstract class X2SpecialWeapon : Weapon
{
    private SnesObjectSlot weaponSlot;
    protected SnesObjectSlot WeaponSlot => weaponSlot;
    public Player PlayerOwner { get => (Player)Shooter; set => Shooter = value; }

    private byte? launchPose;
    protected byte? LaunchPose => launchPose;

    // Enemy notifies before the HP debit ($08:DB02..DB34). Only the lethal path
    // leaves the shot available to the next body in this receiver pass.
    private protected X2WeaponResponse RegisterHit(Enemy enemy, FixedSingle damage)
    {
        if (!enemy.Invincible && damage > 0 && damage >= enemy.Health)
            return X2WeaponResponse.Lethal;

        Damage = 0;
        return X2WeaponResponse.Nonlethal;
    }

    // $02:AD44 writes the peer's hit routine without issuing a reflection
    // sound. Other weapon families can coexist under the sandbox policy.
    internal virtual void OnMineChain() { }

    internal void SpawnInSlot(SnesObjectPoolController slots)
    {
        // $00:DB02 reserves before dispatch. $00:DB67 does not clear +04/+07.
        if (slots != null)
        {
            if (!slots.TryReserveUntilDeath(this, out weaponSlot))
                throw new InvalidOperationException("X2 weapon slot changed during allocation.");
            Origin = weaponSlot.ApplyFractions(Origin);
        }
        launchPose = PlayerOwner.CaptureX2GunPose();
        Spawn();
    }

    // $01:892B writes integer muzzle coordinates in the weapon pass.
    // Children and attached effects have their own placement routines.
    protected Vector LaunchOrigin(Direction facing) =>
        PlayerOwner.X2WeaponLaunchOrigin(Origin, facing, launchPose);
}
