using System.Linq;
using XSharp.Engine.Content;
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
        // Both stocks use $00:DB02, including any imported occupants and
        // in-flight basic shots. Keep the mixed-loadout fallback separate.
        if (CurrentGame == OriginalGame.X2 && UseOriginalObjectSlots)
            return HasX2ShotCapacity;
        return Entities.Count < Consts.MAX_ENTITIES &&
        (!UseOriginalObjectSlots || Entities.OfType<Weapon>().Count(weapon => weapon.Shooter == owner &&
            !weapon.MarkedToRemove && (weapon.Alive || weapon.Spawning)) < 8);
    }

    private T TrySpawnX2ArmPart<T>(object initParams) where T : BusterWeapon, new()
    {
        // Keep the arm's captured pose. SpawnBasicShot would sample the
        // ordinary muzzle again and replace the post-motion arm placement.
        T part;
        if (CurrentGame == OriginalGame.X2 && X2WeaponPool() is { } slots)
            part = slots.TryCreateX2ArmPart<T>(initParams);
        else
            part = Entities.TryCreate<T>(out var created, initParams) ? created.Target : null;
        part?.Spawn();
        return part;
    }

    internal bool FireX2StoredArmShot(Player owner, bool second, byte level, byte pose)
    {
        if (level == 0 || !CanAllocateX2ArmPart(owner))
            return false;
        var direction = owner.NativeArmShotDirection;
        var origin = X2ArmBusterControl.GunOrigin(owner.RequestedPhysicsOrigin, pose, direction == Direction.RIGHT);
        if (!second)
        {
            X2StoredBuster shot = TrySpawnX2ArmPart<X2StoredBuster>(new
            {
                PlayerOwner = owner,
                Origin = origin,
                WeaponId = level == 1 ? (byte) 1 : (byte) 3,
                PoseIndex = pose,
                InitialDirection = direction
            });
            if (shot == null) return false;
        }
        else
        {
            X2PurpleBuster root = TrySpawnX2ArmPart<X2PurpleBuster>(new
            {
                PlayerOwner = owner,
                Origin = origin,
                PoseIndex = pose,
                InitialDirection = direction
            });
            if (root == null) return false;
            // Queue the bounded spawn graph before initialization. This preserves
            // the source's core/variant2/variant1 order even in the host's late-spawn phase.
            for (byte child = 2; child > 0; child--)
            {
                if (!CanAllocateX2ArmPart(owner))
                    break;
                X2PurpleBuster part = TrySpawnX2ArmPart<X2PurpleBuster>(new
                {
                    PlayerOwner = owner,
                    Core = root,
                    Variant = child,
                    Origin = origin.RoundToFloor(),
                    InitialDirection = direction
                });
                if (part == null) break;
            }
        }
        owner.shots++;
        owner.shootingCharged = true;
        return true;
    }
}
