using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // $00:DD69 writes only the integer marker and selector. After dispatch,
    // $01:FD39..FD85 retain the last side separately from the player's position.
    private static ChangeDynamicPropertyTrigger MatchX2DynamicLine(
        ChangeDynamicPropertyTrigger[] lines, ReadOnlySpan<byte> record)
    {
        int kind = record[10] - 0x15;
        var orientation = kind < 3 ? SplitterTriggerOrientation.VERTICAL : SplitterTriggerOrientation.HORIZONTAL;
        int x = BinaryPrimitives.ReadUInt16LittleEndian(record[5..]);
        int y = BinaryPrimitives.ReadUInt16LittleEndian(record[8..]);
        ChangeDynamicPropertyTrigger match = null;
        foreach (var line in lines)
        {
            var marker = line.ProximitySpawnOrigin;
            if (marker.X != x || marker.Y != y || line.Orientation != orientation ||
                line.Property != (DynamicProperty)(kind % 3) || line.Forward != (record[11] & 15) ||
                line.Backward != (record[11] >> 4))
                continue;
            if (match != null) return null;
            match = line;
        }
        return match;
    }

    private void RestoreX2CameraTriggers(ReadOnlySpan<byte> ram, HashSet<Type> restored)
    {
        if (!HasStationaryX2MovieCamera(ram) || Player == null)
            return;

        bool Streamed(BaseTrigger trigger) => trigger.SpawnOnNear && trigger.SpawnOnCameraColumn &&
            !trigger.MarkedToRemove && !IsInterfaceEntity(trigger);
        var lines = Entities.OfType<ChangeDynamicPropertyTrigger>().Where(Streamed).ToArray();
        var regions = Entities.OfType<CameraLockTrigger>().Where(region =>
            region.CameraEntryOffset.HasValue && Streamed(region)).ToArray();

        // A line and a lock can exchange slots between the checkpoint scan
        // and the imported view. Validate all affected owners before release.
        var saved = new List<(BaseTrigger Trigger, ushort Address)>();
        var types = new HashSet<Type>();
        for (ushort address = 0x1D18; address < 0x1E18; address += 16)
        {
            var record = ram.Slice(address, 16);
            if (record[0] == 0)
                continue;
            BaseTrigger trigger;
            if (record[10] == 0 && regions.Length != 0)
                trigger = MatchX2CameraLock(regions, record);
            else if (record[10] is >= 0x15 and <= 0x1A && lines.Length != 0)
            {
                if (record[2] is not (0 or 2) || (record[1] == 0 && record[2] != 0))
                    return;
                trigger = MatchX2DynamicLine(lines, record);
            }
            else
                continue;

            if (record[0] != 1 || record[1] is not (0 or 2) || trigger == null ||
                saved.Any(pair => pair.Trigger == trigger))
                return;
            saved.Add((trigger, address));
            types.Add(trigger.GetType());
        }
        if (saved.Count == 0) return;

        var old = lines.Cast<BaseTrigger>().Concat(regions).Where(trigger =>
            types.Contains(trigger.GetType()) && (trigger.Alive || trigger.Spawning)).ToArray();
        var slots = SnesObjectPoolController.GetOrCreate(this, 0x1D18, 16, 16, OriginalGame.X2);
        foreach (var (_, address) in saved)
            if (!slots.Pool.IsVacant((address - 0x1D18) / 16) &&
                !old.Any(trigger => trigger.CameraEventSlotAddress == address))
                return;

        foreach (var trigger in old)
        {
            trigger.RetireForProximity();
            if (removedEntities.Remove(trigger)) RemoveEntity(trigger);
        }
        foreach (var (trigger, address) in saved)
        {
            var record = ram.Slice(address, 16);
            if (!slots.TryRestoreUntilDeath(trigger, address, record))
                throw new InvalidDataException("The imported X2 camera trigger slot already has an owner.");
            if (record[1] == 0)
                trigger.Spawn();
            else
            {
                SpawnImportedActor(trigger);
                if (trigger is ChangeDynamicPropertyTrigger line)
                    line.RestoreObservedSide(Player, record[2] == 0
                        ? SplitterTriggerDirection.FORWARD : SplitterTriggerDirection.BACKWARD);
            }
        }
        restored.UnionWith(types);
    }
}
