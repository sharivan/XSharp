using System.Linq;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Engine.Players;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal bool HasX3ShotCapacity
    {
        get
        {
            // The first query may itself create the controller in the last entity slot.
            if (Entities.Count >= Consts.MAX_ENTITIES) return false;
            return X3WeaponPool() is not { Pool.HasFree: false } && Entities.Count < Consts.MAX_ENTITIES;
        }
    }

    internal bool CanAllocateX3ArmPart(Player owner)
    {
        return CanEmitPlayerWeaponFamily(owner, "buster") && HasX3ShotCapacity &&
        (!UseOriginalObjectSlots || Entities.OfType<Weapon>().Count(weapon =>
            weapon.Shooter == owner && !weapon.MarkedToRemove && (weapon.Alive || weapon.Spawning)) < 9);
    }

    internal void RefreshChargedBusterOwnership(Player owner, Weapon ending)
    {
        if (owner == null)
            return;
        owner.shootingCharged = Entities.OfType<BusterWeapon>().Any(weapon => weapon != ending && weapon.Shooter == owner &&
            !weapon.MarkedToRemove && (weapon.Alive || weapon.Spawning) && weapon.BusterKind != XSharp.Engine.Content.PlayerWeaponKind.Lemon);
    }
    internal bool FireX3StoredArmShot(Player owner, bool second, byte level, byte image, Direction? facing = null)
    {
        if (level == 0 || !CanAllocateX3ArmPart(owner))
            return false;
        var direction = facing ?? owner.NativeArmShotDirection;
        bool right = direction == Direction.RIGHT;
        bool zero = owner.PlayingX3Zero;
        if (!X3BusterControl.TryGunOrigin(owner.RequestedPhysicsOrigin, image, right, out Vector origin, zero))
            return false;
        owner.shots++;
        owner.shootingCharged = true;
        if (!second && !zero)
        {
            X3ArmOrbWeapon core = Entities.Create<X3ArmOrbWeapon>(new
            {
                PlayerOwner = owner,
                Origin = origin,
                InitialDirection = direction
            });
            core.SpawnFromArm(image);
        }
        else
        {
            NativeX3Buster shot = Entities.Create<NativeX3Buster>(new
            {
                PlayerOwner = owner,
                Origin = origin,
                // $04:9C90 and $04:9CBC index distinct tables using the
                // active pilot. Zero's second shot is full at both levels.
                WeaponId = level == 1 && !(zero && second) ? (byte)1 : (byte)3,
                ZeroFollowup = zero && second && owner.NativeArmFiringState.Active,
                IsStoredArmShot = true,
                InitialDirection = direction,
                OverrideProfile = BusterProfile.X3
            });
            shot.SpawnFromArm(image);
        }
        return true;
    }
}
