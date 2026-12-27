using System;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Games;

namespace XSharp.Engine.Entities.Objects;

internal static class X2CapsuleOverlaySlots
{
    internal static bool TryCreate(Player player, ArmorCapsule capsule, ArmorParts part, bool outbound,
        out EntityReference<X2ArmorCapsuleOverlayEffect> child)
    {
        child = null;
        // $29:974F calls the first-free enemy allocator once at each boundary.
        // A failed request does not stop acquisition or award the part.
        var bank = capsule?.X2OverlayBank;
        if (bank != null && !bank.CanAdmitCapsuleOverlay(capsule)) return false;
        if (!BaseEngine.Engine.Entities.TryCreate(out child,
                new { PlayerOwner = player, CapsuleOwner = capsule, Part = part, Outbound = outbound }))
            return false;
        if (bank == null) return true;
        if (!bank.TryReserveCapsuleOverlayUntilDeath(child.Target, out var slot))
            throw new InvalidOperationException("Capsule overlay reservation changed during allocation.");
        child.Target.CameraEventSlotAddress = slot.Address;
        return true;
    }
}
