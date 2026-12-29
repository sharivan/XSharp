using XSharp.Engine;
using XSharp.Engine.Entities;

namespace XSharp.Enemies.X2;

public sealed partial class X2ActorDispatcher
{
    // Unnumbered actors and older saves have no linked slot. Their chassis
    // still runs immediately after the parasite, in ordinary creation order.
    internal static X2ActorDispatcher? PararoidSlots(BaseEngine engine, Entity actor) =>
        engine.UseOriginalObjectSlots
            ? engine.Entities.OfType<X2ActorDispatcher>().FirstOrDefault(owner =>
                owner.enemySlots is { UsesNativeSlots: true } && owner.enemySlots.TryGetOwnedSlot(actor.Index, out _))
            : null;

    // The chassis, center and feet retry allocation synchronously in the
    // original. Defer admission when the pool cannot reach the seventh child.
    internal int PararoidCapacity => enemySlots.FreeCount;

    internal bool ReservePararoidChassis(PararoidS38 body, PararoidS38Junk chassis)
    {
        if (!enemySlots.TryGetOwnedSlot(body.Index, out var parent) ||
            !enemySlots.TryAllocate(chassis.Index, out var slot))
            return false;
        chassis.DeathEvent += ReleaseCameraEnemy;
        return slot.Address < parent.Address;
    }

    // $04:83CE..84E3 asks for seven linked sprites, then the two optional
    // covers. This order also determines which of two opaque objects wins.
    internal void ReservePararoidParts(PararoidS38Junk chassis, PararoidS38Components components)
    {
        foreach (var actor in Engine.Entities.OfType<Sprite>()
            .Where(sprite => !sprite.MarkedToRemove && Order(sprite).HasValue)
            .OrderBy(Order))
        {
            if (!enemySlots.TryAllocate(actor.Index, out _))
                break;
            actor.DeathEvent += ReleaseCameraEnemy;
        }

        int? Order(Sprite sprite) => sprite switch
        {
            PararoidS38Part side when side.Components?.Target == components =>
                PararoidS38Components.SubmissionIndex(side.Motion.Subtype),
            PararoidS38Limb limb when limb.Components?.Target == components =>
                PararoidS38Components.SubmissionIndex(limb.Motion.Subtype),
            PararoidS38CenterVisual center when center.Components?.Target == components =>
                PararoidS38Components.SubmissionIndex(0x84),
            PararoidS38Panel panel when panel.Chassis?.Target == chassis => panel.Latch ? 8 : 7,
            _ => null
        };
    }
}
