using System.Linq;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Gameplay.X1;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    internal bool CanAllocateX1ArmPart(Player owner)
    {
        return CanEmitPlayerWeaponFamily(owner, "buster") && Entities.Count < Consts.MAX_ENTITIES &&
        (!UseOriginalObjectSlots || Entities.OfType<Weapon>().Count(weapon => weapon.Shooter == owner &&
            !weapon.MarkedToRemove && (weapon.Alive || weapon.Spawning)) < 8);
    }

    internal bool FireX1ArmShot(Player owner, byte pose)
    {
        if (!CanAllocateX1ArmPart(owner))
            return false;
        var direction = owner.NativeArmShotDirection;
        var origin = X1ArmBusterControl.GunOrigin(owner.RequestedPhysicsOrigin, pose, direction == Direction.RIGHT);
        X1ArmBusterWeapon root = Entities.Create<X1ArmBusterWeapon>(new
        {
            PlayerOwner = owner,
            PoseIndex = pose,
            Origin = origin,
            InitialDirection = direction
        });
        owner.shots++;
        owner.shootingCharged = true;
        root.Spawn();
        // $81:9D3D allocates weapon1D separately after projectile02. Failure
        // to reserve the additional slot must not roll back the wave shot.
        if (CanAllocateX1ArmPart(owner))
        {
            X1ArmMuzzleWeapon muzzle = Entities.Create<X1ArmMuzzleWeapon>(new
            {
                PlayerOwner = owner
            });
            muzzle.Spawn();
        }
        return true;
    }
}
