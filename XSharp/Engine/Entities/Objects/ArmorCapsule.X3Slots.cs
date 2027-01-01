using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Objects;

public sealed partial class ArmorCapsule
{
    [XSharp.Serialization.NamedSnapshotOnly] private Vector? x3CameraMarker;
    private bool OwnsX3Slot => Game == OriginalGame.X3 && CameraEventSlotAddress is >= 0x0D18 and < 0x10D8;
    private bool UsesX3Marker => x3CameraMarker.HasValue && Game == OriginalGame.X3 &&
        Engine.UseOriginalObjectSlots && Engine.CurrentGame == OriginalGame.X3;

    internal Vector CameraActivationMarker => UsesX3Marker ? x3CameraMarker.Value : X2CameraMarker;

    internal void BindX3CameraMarker(int stage, Vector marker)
    {
        // A moved or custom capsule keeps the authored proximity point.
        if (Game == OriginalGame.X3 && stage == (int)Sequence && Origin == new Vector(Binding.X, Binding.Y))
            x3CameraMarker = marker;
    }

    internal bool TryReserveX3CameraSlot()
    {
        if (!UsesX3Marker) return true;
        if (!CameraEventSpawner.X3EnemySlots.TryReserveUntilDeath(this, out var slot)) return false;
        // $00:DF53 writes the event coordinates. The actor has yet to run.
        CameraEventSlotAddress = slot.Address;
        Origin = slot.ApplyFractions(x3CameraMarker.Value);
        return true;
    }

    private void ApplyX3BodyPosition()
    {
        if (!OwnsX3Slot) return;
        // $13:C0A1 and $C0A6 replace only the integer words.
        Origin = ProximitySpawnOrigin + (Origin - Origin.RoundToFloor());
        Layer = 1;
    }

    protected override byte? OriginalObjectQueue => OwnsX3Slot ? (byte)2 : base.OriginalObjectQueue;
    protected override int? ObjectSubmissionIndex => OwnsX3Slot
        ? X3SubmissionOrder(CameraEventSlotAddress) : base.ObjectSubmissionIndex;
}
