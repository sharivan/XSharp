using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities;

/// <summary>Optional X1 content updated in the hostile projectile pass.</summary>
public interface IX1HostileProjectile { }

public sealed partial class SnesObjectPoolController
{
    // X1's dynamic stage and projectile callers assign the integer
    // coordinates and leave +04 and +07 to the prior record.
    public bool TryAdmitX1Actor(Entity actor, Vector center)
    {
        if (!TryReserveUntilDeath(actor, out var slot))
            return false;
        actor.CameraEventSlotAddress = slot.Address;
        actor.Origin = slot.ApplyFractions(center.RoundToFloor());
        return true;
    }
}
