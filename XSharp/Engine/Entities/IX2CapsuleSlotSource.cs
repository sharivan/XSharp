using System;
using XSharp.Engine.Entities.Effects;
using XSharp.Engine.Entities.Objects;
using XSharp.Engine.Parity;

namespace XSharp.Engine.Entities;

/// <summary>Optional X2 enemy bank shared by the placed capsule and its two reward overlays.</summary>
public interface IX2CapsuleSlotSource
{
    bool TryRestoreCapsuleUntilDeath(ArmorCapsule body, ushort address, ReadOnlySpan<byte> record);
    bool CanAdmitCapsuleOverlay(ArmorCapsule body);
    bool TryReserveCapsuleOverlayUntilDeath(X2ArmorCapsuleOverlayEffect child, out SnesObjectSlot slot);
}
