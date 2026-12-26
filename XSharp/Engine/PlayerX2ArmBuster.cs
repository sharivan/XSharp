using System.Linq;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Weapons;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private EntityReference<Weapon> ShootX2BasicCharge(Player owner, Vector origin, byte id)
    {
        if (!HasX2ShotCapacity)
            return null;
        X2StoredBuster shot = Entities.Create<X2StoredBuster>(new
        {
            PlayerOwner = owner,
            Origin = origin,
            WeaponId = id
        });
        shot.SpawnBasicCharge();
        return Entities.GetReferenceTo<Weapon>(shot);
    }

    internal bool CanAllocateX2ArmPart(Player owner)
    {
        return Entities.Count < Consts.MAX_ENTITIES &&
        (!UseOriginalObjectSlots || Entities.OfType<Weapon>().Count(weapon => weapon.Shooter == owner &&
            !weapon.MarkedToRemove && (weapon.Alive || weapon.Spawning)) < 8);
    }

    internal bool FireX2StoredArmShot(Player owner, bool second, byte level, byte pose)
    {
        if (level == 0 || !CanAllocateX2ArmPart(owner))
            return false;
        var direction = owner.NativeArmShotDirection;
        var origin = X2ArmBusterControl.GunOrigin(owner.RequestedPhysicsOrigin, pose, direction == Direction.RIGHT);
        owner.shots++;
        owner.shootingCharged = true;
        if (!second)
        {
            X2StoredBuster shot = Entities.Create<X2StoredBuster>(new
            {
                PlayerOwner = owner,
                Origin = origin,
                WeaponId = level == 1 ? (byte) 1 : (byte) 3,
                PoseIndex = pose,
                InitialDirection = direction
            });
            shot.Spawn();
        }
        else
        {
            X2PurpleBuster root = Entities.Create<X2PurpleBuster>(new
            {
                PlayerOwner = owner,
                Origin = origin,
                PoseIndex = pose,
                InitialDirection = direction
            });
            root.Spawn();
            // Queue the bounded spawn graph before initialization. This preserves
            // the source's core/variant2/variant1 order even in the host's late-spawn phase.
            for (byte child = 2; child > 0; child--)
            {
                if (!CanAllocateX2ArmPart(owner))
                    break;
                X2PurpleBuster part = Entities.Create<X2PurpleBuster>(new
                {
                    PlayerOwner = owner,
                    Core = root,
                    Variant = child,
                    Origin = origin.RoundToFloor(),
                    InitialDirection = direction
                });
                part.Spawn();
            }
        }
        return true;
    }
}
