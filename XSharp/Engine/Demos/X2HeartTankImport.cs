using System;
using System.Buffers.Binary;
using XSharp.Engine.Demos;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Items;
using XSharp.Math.Fixed;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // $00:CFA1 shares these sixteen slots with ordinary recovery items.
    // A host may have advanced a placement while preparing the checkpoint.
    // Rewind only a unique, pending $0B at the exact original coordinates.
    private void RestoreX2OpeningHeart(ReadOnlySpan<byte> ram)
    {
        if (!UseOriginalObjectSlots || X2StageOpening.ReadRemaining(ram) == 0)
            return;

        ushort address = 0;
        for (ushort offset = 0x1518; offset < 0x1818; offset += 48)
        {
            var entry = ram.Slice(offset, 48);
            if (entry[0] == 0 || entry[10] != 0x0B)
                continue;
            if (address != 0 || entry[0] != 1 || entry[1] != 0 || (entry[11] & ram[0x1FD3]) != 0)
                return;
            address = offset;
        }
        if (address == 0) return;

        var record = ram.Slice(address, 48);
        int x = BinaryPrimitives.ReadUInt16LittleEndian(record[5..]);
        int y = BinaryPrimitives.ReadUInt16LittleEndian(record[8..]);
        HeartTank match = null;
        foreach (var actor in Entities)
        {
            if (actor is not HeartTank { CanRestoreX2Opening: true } heart || IsInterfaceEntity(actor) ||
                heart.ProximitySpawnOrigin.X.Floor() != x || heart.ProximitySpawnOrigin.Y.Floor() != y)
                continue;
            if (match != null) return;
            match = heart;
        }
        if (match == null) return;

        var objects = SnesObjectPoolController.GetOrCreate(this, 0x1518, 48, 16);
        if (objects.Pool.TryGetOwnedSlot(match.Index, out var slot))
        {
            if (slot.Address != address || match.CameraEventSlotAddress != address)
                return;
        }
        else if (match.CameraEventSlotAddress != 0 || !objects.TryRestoreUntilDeath(match, address, record))
            return;

        var origin = new Vector(FixedSingle.FromSubpixels(x * 256 + record[4]),
            FixedSingle.FromSubpixels(y * 256 + record[7]));
        var velocity = new Vector(FixedSingle.FromSubpixels(BinaryPrimitives.ReadInt16LittleEndian(record[26..])),
            FixedSingle.FromSubpixels(-BinaryPrimitives.ReadInt16LittleEndian(record[28..])));
        match.RestoreX2Opening(origin, velocity, record[0x2B]);
    }

    private void AdvanceX2OpeningHearts()
    {
        foreach (var actor in Entities)
            if (actor is HeartTank heart && !IsInterfaceEntity(heart))
                heart.AdvanceX2Opening();
    }
}
