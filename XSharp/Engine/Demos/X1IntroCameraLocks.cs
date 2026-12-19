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

    internal void RestoreX1CameraLocks(ReadOnlySpan<byte> ram)
    {
        if (!UseOriginalObjectSlots || CurrentGame != OriginalGame.X1 || CurrentLevel != 0)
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

            // $81:F6B8 rewrites the placement with a pointer and temporary
            // bounds. The stage region index at +$0B remains authoritative.
            int index = record[11];
            Entity actor = record[10] switch
            {
                0 => regions.FirstOrDefault(e => e.X1RegionIndex == index),
                0x0B => MatchX1Checkpoint(markers, record),
                _ => MatchX1DynamicLine(lines, record)
            };
            if (actor == null || !CameraEventSpawner.IntroEventSlots(this).TryRestoreUntilDeath(actor, address, record))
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
