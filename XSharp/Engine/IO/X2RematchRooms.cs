using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.Engine.Content;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.IO;

public sealed partial class LevelPackage
{
    internal sealed record X2Room(ushort Point, LevelResourceState Resources, Box Bounds, Vector Spawn,
        Vector Camera, Vector Background, Vector Force, byte Scroll, byte Delay)
    {
        internal void Apply(BaseEngine engine) =>
            engine.AddCheckpoint(Point, Bounds, Spawn, Camera, Background, Force, Scroll, Delay);
    }

    internal IReadOnlyList<X2Room>? X2RematchRooms { get; private set; }
    /// <summary>The entrance and the hub are restart points. The other
    /// eight native selectors belong to the pads inside the stage.</summary>
    public bool HasX2RematchHub { get; private set; }

    private byte[]? x2MapRow;

    // The first exporter counted type-two checkpoints but missed every
    // type-one pad. Leave fresh exports and explicit checkpoints alone.
    private void BindX2RematchRooms()
    {
        if (Game != OriginalGame.X2 || Stage != 12 || !NativeControllersEnabled ||
            !Entries.TryGetValue("level.json", out var level) ||
            !level.TryGetProperty("id", out var id) || id.ValueKind != JsonValueKind.String || id.GetString() != "X2/12" ||
            !level.TryGetProperty("sourceSha1", out var sha) || sha.ValueKind != JsonValueKind.String ||
            !StagePaletteWriteMasks.IsSupported(Game, sha.GetString()) ||
            !Entries.TryGetValue("checkpoints/checkpoints.json", out var points) || points.GetArrayLength() is not (1 or 10) ||
            !points[0].TryGetProperty("nativeRecord", out var record) || record.ValueKind != JsonValueKind.String ||
            !Entries.TryGetValue("events/native.json", out var events) || events.ValueKind != JsonValueKind.Array ||
            !Entries.ContainsKey("palettes/ForegroundPalette.json") || !Entries.ContainsKey("palettes/BackgroundPalette.json"))
            return;

        static int Number(JsonElement item, string field) =>
            item.ValueKind == JsonValueKind.Object && item.TryGetProperty(field, out var value) &&
            value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number) ? number : -1;

        var pads = events.EnumerateArray().Where(e => Number(e, "type") == 1 && Number(e, "id") == 0x40)
            .Select(e => Number(e, "subtype")).Order();
        if (!pads.SequenceEqual(Enumerable.Range(1, 9))) return;

        if (points.GetArrayLength() == 10)
        {
            // New exports store the full native directory explicitly.
            HasX2RematchHub = points.EnumerateArray().Select(p => Number(p, "id"))
                .SequenceEqual(Enumerable.Range(0, 10)) &&
                points.EnumerateArray().All(p => p.TryGetProperty("nativeRecord", out _));
            return;
        }

        if (DefaultResources != default || resourceIndex.Count != 1 ||
            !resourceIndex.TryGetValue(default, out var path) || path != null)
            return;

        using var input = typeof(LevelPackage).Assembly.GetManifestResourceStream("Levels/X2/RematchRooms.bin");
        const int size = 31, count = 10;
        if (input == null) return;
        var data = new byte[size * count + 33];
        input.ReadExactly(data);
        if (!string.Equals(record.GetString(), Convert.ToHexString(data, 0, size), StringComparison.OrdinalIgnoreCase))
            return;

        var rooms = new X2Room[count - 1];
        for (ushort point = 1; point < count; point++)
        {
            int at = point * size;
            int Word(int index) => BinaryPrimitives.ReadUInt16LittleEndian(data.AsSpan(at + index));
            var resources = new LevelResourceState(data[at], data[at + 1], data[at + 2]);
            var bounds = new Box(Word(16), Word(20), 256 + Word(18) - Word(16), 224 + Word(22) - Word(20));
            rooms[point - 1] = new(point, resources, bounds, (Word(4), Word(6)), (Word(8), Word(10)),
                (Word(12), Word(14)), ((short)Word(24), (short)Word(26)), data[at + 28], data[at + 29]);
            resourceIndex.TryAdd(resources, null);
        }
        X2RematchRooms = rooms;
        HasX2RematchHub = true;
        x2MapRow = data[(size * count)..];
    }

    // The hub and seven arenas share the map. Morph Moth replaces only
    // one row, retaining the transparent color and all live object banks.
    private LevelPackage X2RoomPalette(LevelResourceState state)
    {
        if (loadedSnapshots.TryGetValue(state.Key, out var ready)) return ready;
        var entries = new Dictionary<string, JsonElement>(Entries, StringComparer.Ordinal);
        entries.Remove("resources/index.json");
        var row = x2MapRow!;
        foreach (string plane in new[] { "Foreground", "Background" })
        {
            string key = $"palettes/{plane}Palette.json";
            var palette = JsonNode.Parse(entries[key].GetRawText())!;
            var colors = palette["colors"]!.AsArray();
            for (int i = 0; i < 16; i++)
            {
                int value = BinaryPrimitives.ReadUInt16LittleEndian(row.AsSpan(1 + i * 2));
                uint rgb = (uint)((value & 31) << 3 | (value & 0x3E0) << 6 | (value & 0x7C00) << 9);
                colors[row[0] + i] = i == 0 ? "#00000000" : $"#FF{rgb:X6}";
            }
            entries[key] = JsonSerializer.SerializeToElement(palette);
        }
        var view = new LevelPackage(entries, [], new(ScriptSources), new(DialogueSources), new(DialogueImages))
        {
            ResourceRoot = this,
            AnimationAssets = AnimationAssets
        };
        loadedSnapshots.Add(state.Key, view);
        return view;
    }
}
