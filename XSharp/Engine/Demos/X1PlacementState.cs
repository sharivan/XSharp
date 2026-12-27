using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Text.Json;
using XSharp.Engine.Content;
using XSharp.Engine.IO;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Demos;

/// <summary>Match a saved X1 event table to the placements in the current level.</summary>
internal static class X1PlacementState
{
    // 257 column boundaries at $7E:F800 followed by five-byte placement
    // records at $7E:FA02. The scanner sets byte zero when it admits a row.
    private const int FirstRecord = 0xFA02;
    private const int DirectoryLength = FirstRecord - 0xF800;
    private const int RecordSize = 5;

    private static int Word(ReadOnlySpan<byte> data, int index) =>
        BinaryPrimitives.ReadUInt16LittleEndian(data[index..]);

    private static int Number(JsonElement row, string name) =>
        row.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out int n) ? n : -1;

    internal const string GunVoltClass = "enemy_gunvolt";

    private static bool IsOneShotColumn(JsonElement properties, bool factoryDefaults) =>
        (properties.TryGetProperty("SpawnOnNear", out var near) ? near.ValueKind == JsonValueKind.True : factoryDefaults) &&
        (properties.TryGetProperty("SpawnOnCameraColumn", out var column) ? column.ValueKind == JsonValueKind.True : factoryDefaults) &&
        (properties.TryGetProperty("Respawnable", out var respawn) ? respawn.ValueKind == JsonValueKind.False : factoryDefaults);

    // The built-in factory sets the one-shot column policy. The exporter
    // records the two semantic settings that distinguish its source variant.
    private static bool MatchesGunVolt(JsonElement properties, int id, int variant)
    {
        if (id != 0x29 || variant is < 0 or > byte.MaxValue) return false;
        bool persistent = (variant & 0x80) != 0;
        return properties.TryGetProperty("KillOnOffscreen", out var kill) &&
            kill.ValueKind == (persistent ? JsonValueKind.False : JsonValueKind.True) &&
            properties.TryGetProperty("SpawnOnlyOnDirection", out var sides) && sides.ValueKind == JsonValueKind.String &&
            Enum.TryParse(sides.GetString(), true, out Direction direction) &&
            direction == (persistent ? Direction.BOTH : Direction.RIGHT | Direction.BOTH_VERTICAL);
    }

    internal readonly record struct Placement(ushort EventId, string MapClass);

    internal static Dictionary<Vector, Placement> ConsumedEnemies(LevelPackage package, ReadOnlySpan<byte> ram, ReadOnlySpan<byte> table)
    {
        if (package.Game != OriginalGame.X1 || !package.NativeControllersEnabled || table.Length != 2048 || ram.Length < 8192 ||
            !package.Entries.TryGetValue("events/native.json", out var events) ||
            events.ValueKind != JsonValueKind.Array || events.GetArrayLength() > (table.Length - DirectoryLength) / RecordSize ||
            !package.Entries.TryGetValue("entities/entities.json", out var entities))
            return [];

        // A live owner also has status 1. Vacant records retain their old
        // pointers, so only occupied enemy slots can claim a placement.
        HashSet<int> live = [];
        for (int slot = 0xE68; slot < 0x1228; slot += 64)
            if (ram[slot] != 0)
                live.Add(Word(ram, slot + 12));

        var pending = new Dictionary<Vector, (int Id, int Variant)>();
        var positions = new HashSet<Vector>();
        int index = 0;
        for (int column = 0; column <= 256; column++)
        {
            if (Word(table, column * 2) != FirstRecord + RecordSize * index) return [];
            if (column == 256) break;
            while (index < events.GetArrayLength())
            {
                var row = events[index];
                if (row.ValueKind != JsonValueKind.Object) return [];
                int x = Number(row, "x");
                if ((x >> 5) != column) break;
                int y = Number(row, "y");
                int offset = DirectoryLength + index * RecordSize;
                if (Number(row, "index") != index || Word(table, offset + 1) != y || table[offset] > 1) return [];
                index++;
                if (Number(row, "type") != 3) continue;

                Vector position = (x, y);
                if (!positions.Add(position))
                    pending.Remove(position);
                else if (table[offset] == 1 && !live.Contains(0xF800 + offset))
                    pending.Add(position, (Number(row, "id"), Number(row, "subtype")));
            }
        }
        if (index != events.GetArrayLength() || pending.Count == 0) return [];

        // Only the built-in Gun Volt can omit the three one-shot flags.
        // Check the actor type and map class again in the running level.
        Dictionary<Vector, Placement> result = [];
        foreach (var entry in entities.EnumerateArray())
        {
            string name = entry.GetProperty("ClassName").GetString();
            bool legacy = name == "original_object";
            if (!entry.TryGetProperty("Properties", out var props) || props.ValueKind != JsonValueKind.Object ||
                !props.TryGetProperty("origin", out var origin)) continue;
            if (!legacy && (string.IsNullOrWhiteSpace(name) || !IsOneShotColumn(props, name == GunVoltClass))) continue;

            var position = JsonLevelLoader.Position(origin);
            if (!pending.TryGetValue(position, out var expected)) continue;
            if (props.TryGetProperty("game", out var game) && game.GetString() != "X1" ||
                expected.Id is < 0 or > byte.MaxValue ||
                name == GunVoltClass && !MatchesGunVolt(props, expected.Id, expected.Variant) ||
                legacy && expected != (Number(props, "id"), Number(props, "subid")) ||
                !result.TryAdd(position, new((ushort)expected.Id, legacy ? null : name)))
            {
                result.Remove(position);
                pending.Remove(position);
            }
        }
        return result;
    }
}
