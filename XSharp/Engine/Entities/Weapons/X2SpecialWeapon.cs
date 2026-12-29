using System;
using XSharp.Engine.Parity;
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
