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

    private bool RestoreX2DynamicLines(ReadOnlySpan<byte> ram)
    {
        if (!HasStationaryX2MovieCamera(ram) || Player == null)
            return false;
        var lines = Entities.OfType<ChangeDynamicPropertyTrigger>().Where(line => line.SpawnOnNear &&
            line.SpawnOnCameraColumn && !line.MarkedToRemove && !IsInterfaceEntity(line)).ToArray();
        if (lines.Length == 0) return false;

        // Validate the entire set before replacing any checkpoint reservation.
        // An ambiguous placement or a different controller keeps the normal scan.
        var saved = new List<(ChangeDynamicPropertyTrigger Line, ushort Address)>();
        for (ushort address = 0x1D18; address < 0x1E18; address += 16)
        {
            var record = ram.Slice(address, 16);
            if (record[0] == 0 || record[10] is < 0x15 or > 0x1A)
                continue;
            if (record[0] != 1 || record[1] is not (0 or 2) || record[2] is not (0 or 2) ||
                (record[1] == 0 && record[2] != 0))
                return false;
            var line = MatchX2DynamicLine(lines, record);
            if (line == null || saved.Any(pair => pair.Line == line))
                return false;
            saved.Add((line, address));
        }
        if (saved.Count == 0) return false;
        var slots = SnesObjectPoolController.GetOrCreate(this, 0x1D18, 16, 16, OriginalGame.X2);
        foreach (var (_, address) in saved)
            if (!slots.Pool.IsVacant((address - 0x1D18) / 16) &&
                !lines.Any(line => (line.Alive || line.Spawning) && line.CameraEventSlotAddress == address))
                return false;

        foreach (var line in lines)
            if (line.Alive || line.Spawning)
            {
                line.RetireForProximity();
                if (removedEntities.Remove(line)) RemoveEntity(line);
            }
        foreach (var (line, address) in saved)
        {
            var record = ram.Slice(address, 16);
            if (!slots.TryRestoreUntilDeath(line, address, record))
                throw new InvalidDataException("The imported X2 dynamic line slot already has an owner.");
            if (record[1] == 0)
                line.Spawn();
            else
            {
                SpawnImportedActor(line);
                line.RestoreObservedSide(Player, record[2] == 0
                    ? SplitterTriggerDirection.FORWARD : SplitterTriggerDirection.BACKWARD);
            }
        }
        return true;
    }
}
