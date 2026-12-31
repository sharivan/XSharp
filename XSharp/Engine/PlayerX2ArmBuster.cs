using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Weapons;
using XSharp.Gameplay.X2;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // CX4 emits in ascending selector order, then weapon slots, then
    // small slots. A lower OAM index wins. DrawWorldActors paints back
    // to front, so a later submission must be earlier in this layer.
    internal void OrderX2ArmImage(Sprite image)
    {
        if (image.Priority < 0)
            return;

        // A native shot changes lists relative to X and to other actors,
        // including when a delayed image outlives its producer's selector.
        if (image.ReleasedQueue.HasValue)
        {
            RefreshObjectOrder(image);
            return;
        }

        // Unbounded and mixed loadouts have no shared slot addresses.
        static (X2PurpleBuster Root, int Rank) Submission(Sprite sprite)
        {
            if (sprite is X2PurpleBuster body)
            {
                int entry = body.Variant == 0 ? 0 : 3 - body.Variant;
                return (body.Core ?? body, 9 * body.OriginalState.RenderClass + entry);
            }
            if (sprite is X2ArmTrailEffect { Producer: { } parent } trail)
            {
                int entry = 3 + (2 - parent.Variant) * 3 + (2 - trail.Ordinal);
                return (parent.Core ?? parent, 9 * trail.Selector + entry);
            }
            return default;
        }

        var (root, rank) = Submission(image);
        int target = image.Priority;
        foreach (var other in sprites[image.Layer])
        {
            if (other == image || !other.Visible || other.MarkedToRemove ||
                other is not (X2PurpleBuster or X2ArmTrailEffect))
                continue;
            var (otherRoot, otherRank) = Submission(other);
            if (otherRoot != root)
                continue;
            if (otherRank < rank && other.Priority < target || otherRank > rank && other.Priority > target)
                target = other.Priority;
        }
        if (target != image.Priority)
            image.Priority = target;
    }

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
