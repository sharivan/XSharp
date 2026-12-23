using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace XSharp.Engine.IO;

/// <summary>Source scenes share the foreground tilemap. No alternate world is instantiated.</summary>
internal sealed class ForegroundVariant
{
    internal readonly record struct Cell(int Col, int Row, int From, int To);
    private readonly int width;
    private readonly ushort[][] original, alternate;
    private readonly List<Cell> patches;

    public ForegroundVariant(JsonElement data, int columns, int rows, int mapCount)
    {
        bool hasSource = data.TryGetProperty("original", out var source);
        bool hasGrid = data.TryGetProperty("alternate", out var grid);
        bool hasCopies = data.TryGetProperty("copies", out var copies);
        bool hasPatches = data.TryGetProperty("changes", out var changes);
        if (hasSource == hasPatches || hasSource != (hasGrid || hasCopies) || hasGrid && hasCopies)
            throw new InvalidDataException("Ambiguous or missing foreground variant source.");

        if (hasPatches)
        {
            // Native cell patches and packages predating scene directories.
            patches = [];
            var cells = new HashSet<(int, int)>();
            foreach (var change in changes.EnumerateArray())
            {
                int col = change.GetProperty("col").GetInt32(), row = change.GetProperty("row").GetInt32();
                int from = change.GetProperty("from").GetInt32(), to = change.GetProperty("to").GetInt32();
                if (col < 0 || col >= columns || row < 0 || row >= rows || !cells.Add((col, row)) ||
                    from < 0 || from >= mapCount || to < 0 || to >= mapCount)
                    throw new InvalidDataException("Invalid foreground variant cell or map ID.");
                patches.Add(new(col, row, from, to));
            }
            return;
        }

        width = columns / 16;
        int height = rows / 16;
        original = ReadDirectory(source, width, height);
        if (hasGrid)
        {
            alternate = ReadDirectory(grid, width, height);
            ValidateChanges(mapCount);
            return;
        }

        // X1 copies scene references in order in an expanded 32-column buffer.
        alternate = (ushort[][])original.Clone();
        int Index(int address)
        {
            if (address < 0 || (address >> 5) >= height || (address & 31) >= width)
                throw new InvalidDataException("Foreground scene copy outside layout.");
            return (address >> 5) * width + (address & 31);
        }
        foreach (var copy in copies.EnumerateArray())
        {
            int from = copy.GetProperty("source").GetInt32(), to = copy.GetProperty("target").GetInt32();
            int count = copy.GetProperty("count").GetInt32();
            if (count < 1 || count > alternate.Length)
                throw new InvalidDataException("Invalid foreground scene copy length.");
            for (int i = 0; i < count; i++)
                alternate[Index(to + i)] = alternate[Index(from + i)];
        }
        ValidateChanges(mapCount);
    }

    private void ValidateChanges(int mapCount)
    {
        // Native layouts may contain unused IDs skipped by the base loader.
        // Require a resolvable pair wherever a substitution would occur.
        if (Changes().Any(cell => cell.From >= mapCount || cell.To >= mapCount))
            throw new InvalidDataException("Invalid foreground replacement map ID.");
    }

    private static ushort[][] ReadDirectory(JsonElement source, int width, int height)
    {
        var grid = source.GetProperty("grid");
        if (source.GetProperty("width").GetInt32() != width || source.GetProperty("height").GetInt32() != height ||
            grid.GetArrayLength() != checked(width * height))
            throw new InvalidDataException("Foreground directory dimensions differ.");

        var scenes = new Dictionary<byte, ushort[]>();
        foreach (var item in source.GetProperty("scenes").EnumerateObject())
        {
            if (!byte.TryParse(item.Name, out byte id) || item.Value.GetArrayLength() != 256 || scenes.ContainsKey(id))
                throw new InvalidDataException("Invalid foreground source scene.");
            var maps = new ushort[256];
            int i = 0;
            foreach (var cell in item.Value.EnumerateArray())
            {
                if (!cell.TryGetUInt16(out var map))
                    throw new InvalidDataException("Invalid foreground source map ID.");
                maps[i++] = map;
            }
            scenes.Add(id, maps);
        }
        return grid.EnumerateArray().Select(index =>
            index.TryGetByte(out byte id) && scenes.TryGetValue(id, out var scene) ? scene :
                throw new InvalidDataException("Missing foreground source scene.")).ToArray();
    }

    // Only walk cells when the condition is satisfied. Authored edits and
    // temporary geometry are resolved against the base IDs by the loader.
    public IEnumerable<Cell> Changes()
    {
        if (patches != null)
        {
            foreach (var patch in patches) yield return patch;
            yield break;
        }
        for (int i = 0; i < original.Length; i++)
        {
            var before = original[i];
            var after = alternate[i];
            if (before.AsSpan().SequenceEqual(after)) continue;
            for (int j = 0; j < 256; j++)
                if (before[j] != after[j])
                    yield return new(i % width * 16 + j % 16, i / width * 16 + j / 16, before[j], after[j]);
        }
    }
}
