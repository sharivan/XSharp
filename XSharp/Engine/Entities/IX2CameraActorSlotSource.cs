using XSharp.Engine.Parity;

namespace XSharp.Engine.Entities;

/// <summary>Optional owner of X2's shared type 3 bank. A camera object can
/// occupy an enemy record even when its engine controller is a plain sprite.</summary>
public interface IX2CameraActorSlotSource
{
    bool TryReserveCameraActorUntilDeath(Sprite actor, out SnesObjectSlot slot);

    /// <summary>Activity at an address may outlive its previous owner.
    /// A provider with no hardware slot identity can return null.</summary>
    bool? IsCameraActorSlotActive(int index) => null;
}
