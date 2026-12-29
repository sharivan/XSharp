using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.Entities;
using XSharp.Engine.Entities.Triggers;

namespace XSharp.Engine;

public abstract partial class BaseEngine
{
    // The five-byte admission table survives the type-two initialization.
    // In particular, +$0C still points to the exact placement after $03:DDF3
    // replaces a lock marker with a rectangle pointer and live margins.
    internal static bool TryReadX3CameraMarker(JsonElement rows, ReadOnlySpan<byte> record, int top,
        out (int X, int Y, int Ordinal) marker)
    {
        marker = default;
        if (rows.ValueKind != JsonValueKind.Array || record.Length != 16 || record[0] != 1 ||
            record[1] is not (0 or 2) || record[2] is not (0 or 2) || record[3] != 0 ||
            record[10] is not (0 or 4 or >= 0x15 and <= 0x1A) ||
            (record[1] == 0 || record[10] == 0) && record[2] != 0)
            return false;

        static int Field(JsonElement row, string key) => row.ValueKind == JsonValueKind.Object &&
            row.TryGetProperty(key, out var field) && field.ValueKind == JsonValueKind.Number &&
            field.TryGetInt32(out int value) ? value : -1;
        int offset = BinaryPrimitives.ReadUInt16LittleEndian(record[12..]) - 0xFA02;
        if (offset < 0 || offset % 5 != 0 || offset / 5 >= rows.GetArrayLength()) return false;
        int index = offset / 5;
        var entry = rows[index];
        if (Field(entry, "index") != index || Field(entry, "type") != 2 ||
            Field(entry, "id") != record[10] || Field(entry, "subtype") != record[11])
            return false;

        int x = Field(entry, "x"), y = Field(entry, "y");
        if ((uint)x > ushort.MaxValue || (uint)y > ushort.MaxValue) return false;
        if (record[10] == 0 && record[1] != 0)
        {
            // $83:E1EF..F2CB is the US rectangle table. A live region
            // completed both axis tests with the saved scroll.
            if (BinaryPrimitives.ReadUInt16LittleEndian(record[4..]) is < 0xE1EF or >= 0xF2CC ||
                BinaryPrimitives.ReadUInt16LittleEndian(record[6..]) != unchecked((ushort)(top + 320)) ||
                BinaryPrimitives.ReadUInt16LittleEndian(record[8..]) != unchecked((ushort)(top - 64)))
                return false;
        }
        else if (BinaryPrimitives.ReadUInt16LittleEndian(record[5..]) != x ||
            BinaryPrimitives.ReadUInt16LittleEndian(record[8..]) != y)
            return false;

        // The level writer emits each class in placement order. Several
        // different rectangles can share the same camera entry point.
        int ordinal = 0;
        for (int i = 0; i < index; i++)
        {
            var other = rows[i];
            if (Field(other, "type") == 2 && Field(other, "id") == record[10] &&
                Field(other, "x") == x && Field(other, "y") == y)
                ordinal++;
        }
        marker = (x, y, ordinal);
        return true;
    }

    private void RestoreX3CameraTriggers(ReadOnlySpan<byte> ram, HashSet<Type> restored)
    {
        if (!UseOriginalObjectSlots || CurrentGame != OriginalGame.X3 || ram.Length != 8192 ||
            Player == null || Camera == null || ram[0x1FAE] != CurrentStage ||
            ram[0xD1] != 4 || ram[0xD2] != 4 || ram[0x9D9] != 2 || (ram[0x9FF] & 127) == 0 ||
            ram[0x1E58] != 1 || ram[0x1E59] != 2 ||
            Camera.Left.Floor() != BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1E5D..]) ||
            Camera.Top.Floor() != BinaryPrimitives.ReadUInt16LittleEndian(ram[0x1E60..]) ||
            !ram.Slice(0x1E5D, 2).SequenceEqual(ram.Slice(0x1E7A, 2)) ||
            !ram.Slice(0x1E60, 2).SequenceEqual(ram.Slice(0x1E7C, 2)) ||
            CurrentLevelPackage is not { Game: OriginalGame.X3, NativeControllersEnabled: true } package ||
            package.Stage != CurrentStage || !package.Entries.TryGetValue("level.json", out var metadata) ||
            !metadata.TryGetProperty("sourceSha1", out var revision) || revision.ValueKind != JsonValueKind.String ||
            revision.GetString() != "B226F7EC59283B05C1E276E2F433893F45027CAC" ||
            !package.Entries.TryGetValue("events/native.json", out var rows))
            return;

        var candidates = Entities.OfType<BaseTrigger>().Where(actor => actor.SpawnOnNear &&
            actor.SpawnOnCameraColumn && !actor.MarkedToRemove && !IsInterfaceEntity(actor) &&
            actor is CameraLockTrigger { CameraEntryOffset: not null } or
                ChangeDynamicPropertyTrigger or BackgroundScrollTrigger).OrderBy(actor => actor.Index).ToArray();
        var dynamicLines = candidates.OfType<ChangeDynamicPropertyTrigger>().ToArray();
        var saved = new List<(BaseTrigger Trigger, ushort Address)>();
        for (ushort address = 0x1D18; address < 0x1E18; address += 16)
        {
            var record = ram.Slice(address, 16);
            if (record[0] == 0) continue;
            if (!TryReadX3CameraMarker(rows, record, Camera.Top.Floor(), out var marker)) return;
            bool Here(BaseTrigger actor) => actor.ProximitySpawnOrigin.X == marker.X &&
                actor.ProximitySpawnOrigin.Y == marker.Y;
            BaseTrigger trigger = record[10] switch
            {
                0 => candidates.OfType<CameraLockTrigger>().Where(Here).ElementAtOrDefault(marker.Ordinal),
                4 => candidates.OfType<BackgroundScrollTrigger>().Where(Here).ElementAtOrDefault(marker.Ordinal),
                _ => MatchX2DynamicLine(dynamicLines, record)
            };
            if (trigger == null || saved.Any(pair => pair.Trigger == trigger)) return;
            saved.Add((trigger, address));
        }
        if (saved.Count == 0) return;

        // Reject an unsupported bank or a collision before retiring even one
        // live controller. The host may already have scanned the checkpoint.
        var old = candidates.Where(actor => actor.Alive || actor.Spawning).ToArray();
        var slots = SnesObjectPoolController.GetOrCreate(this, 0x1D18, 16, 16, OriginalGame.X3);
        foreach (var (_, address) in saved)
            if (!slots.Pool.IsVacant((address - 0x1D18) / 16) &&
                !old.Any(trigger => trigger.CameraEventSlotAddress == address))
                return;
        foreach (var actor in old)
        {
            actor.RetireForProximity();
            if (removedEntities.Remove(actor)) RemoveEntity(actor);
        }
        slots.Pool.RestoreVacantRecords(ram);
        foreach (var (trigger, address) in saved)
        {
            var record = ram.Slice(address, 16);
            if (!slots.TryRestoreUntilDeath(trigger, address, record))
                throw new InvalidDataException("The imported X3 camera trigger slot already has an owner.");
            trigger.Origin = trigger.ProximitySpawnOrigin;
            if (record[1] == 0)
                trigger.Spawn();
            else
            {
                SpawnImportedActor(trigger);
                if (trigger is SplitterTrigger line)
                    line.RestoreObservedSide(Player, record[2] == 0
                        ? SplitterTriggerDirection.FORWARD : SplitterTriggerDirection.BACKWARD);
            }
        }
        foreach (var actor in candidates) restored.Add(actor.GetType());
    }
}
