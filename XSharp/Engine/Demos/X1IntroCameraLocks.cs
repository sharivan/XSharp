using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    private static ChangeDynamicPropertyTrigger MatchX1DynamicLine(IEnumerable<ChangeDynamicPropertyTrigger> lines, ReadOnlySpan<byte> record)
    {
        int kind = record[10] - 0x15;
        if (kind is < 0 or > 5) return null;
        var orientation = kind < 3 ? SplitterTriggerOrientation.VERTICAL : SplitterTriggerOrientation.HORIZONTAL;
        int x = BinaryPrimitives.ReadUInt16LittleEndian(record[5..]);
        int y = BinaryPrimitives.ReadUInt16LittleEndian(record[8..]);
        int values = record[11];
        return lines.FirstOrDefault(e => e.PixelOrigin.X == x && e.PixelOrigin.Y == y &&
            e.Orientation == orientation && e.Property == (DynamicProperty)(kind % 3) &&
            e.Forward == (values & 15) && e.Backward == (values >> 4));
    }

    private static CheckpointTriggerOnce MatchX1Checkpoint(IEnumerable<CheckpointTriggerOnce> markers, ReadOnlySpan<byte> record)
    {
        int x = BinaryPrimitives.ReadUInt16LittleEndian(record[5..]);
        int y = BinaryPrimitives.ReadUInt16LittleEndian(record[8..]);
        int point = record[11] & 0x3F;
        var activation = (record[11] & 0xC0) switch
        {
            0x40 => CheckpointActivation.PastY,
            0x80 => CheckpointActivation.AtOrBeforeX,
            0xC0 => CheckpointActivation.AtOrBeforeY,
            _ => CheckpointActivation.PastX
        };
        return markers.FirstOrDefault(e => e.PixelOrigin.X == x && e.PixelOrigin.Y == y &&
            e.Checkpoint?.Point == point && e.Activation == activation);
    }

    private static bool MatchesX1Placement(CameraLockTrigger region, ReadOnlySpan<byte> record)
    {
        var marker = region.ProximitySpawnOrigin;
        return marker.X.Floor() == BinaryPrimitives.ReadUInt16LittleEndian(record[5..]) &&
            marker.Y.Floor() == BinaryPrimitives.ReadUInt16LittleEndian(record[8..]);
    }

    private static CameraLockTrigger MatchX1CameraRegion(List<CameraLockTrigger> regions, ReadOnlySpan<byte> slots)
    {
        // $81:F6B8 rewrites the placement with a pointer and temporary bounds.
        // Keep slot order, but reserve exact placements for still pending records
        // that share a selector with an earlier, already initialized slot.
        foreach (var region in regions)
        {
            if (region.X1RegionIndex != slots[11])
                continue;
            if (slots[1] == 0)
            {
                if (MatchesX1Placement(region, slots))
                    return region;
                continue;
            }

            bool reserved = false;
            for (int next = 16; next < slots.Length; next += 16)
            {
                var pending = slots.Slice(next, 16);
                if (pending[0] != 0 && pending[1] == 0 && pending[10] == 0 &&
                    pending[11] == slots[11] && MatchesX1Placement(region, pending))
                {
                    reserved = true;
                    break;
                }
            }
            if (!reserved)
                return region;
        }
        return null;
    }

    internal void RestoreX1CameraLocks(ReadOnlySpan<byte> ram)
    {
        if (!UseOriginalObjectSlots || CurrentGame != OriginalGame.X1)
            return;
        var regions = Entities.OfType<CameraLockTrigger>().Where(e =>
            e.X1RegionIndex.HasValue && !e.Alive && !e.Spawning && !e.MarkedToRemove).ToList();
        var lines = Entities.OfType<ChangeDynamicPropertyTrigger>().Where(e =>
            e.SpawnOnNear && e.SpawnOnCameraColumn && !e.Alive && !e.Spawning && !e.MarkedToRemove).ToList();
        var markers = Entities.OfType<CheckpointTriggerOnce>().Where(e =>
            e.SpawnOnNear && e.SpawnOnCameraColumn && e.Activation != CheckpointActivation.Touch &&
            !e.Alive && !e.Spawning && !e.MarkedToRemove).ToList();
        for (ushort address = 0x1D08; address < 0x1E08 && (regions.Count > 0 || lines.Count > 0 || markers.Count > 0); address += 16)
        {
            var record = ram.Slice(address, 16);
            // $81:FF22 advances a checkpoint from pending to phase 1.
            int activePhase = record[10] == 0x0B ? 1 : 2;
            if (record[0] == 0 || record[1] != 0 && record[1] != activePhase)
                continue;

            Entity actor = record[10] switch
            {
                0 => MatchX1CameraRegion(regions, ram[address..0x1E08]),
                0x0B => MatchX1Checkpoint(markers, record),
                _ => MatchX1DynamicLine(lines, record)
            };
            if (actor == null || !CameraEventSpawner.X1EventSlots(this).TryRestoreUntilDeath(actor, address, record))
                continue;
            if (actor is CameraLockTrigger region)
                regions.Remove(region);
            else if (actor is CheckpointTriggerOnce marker)
                markers.Remove(marker);
            else
                lines.Remove((ChangeDynamicPropertyTrigger)actor);
            if (record[1] == 0)
                actor.Spawn();
            else
                SpawnImportedActor(actor);
        }
    }
}
