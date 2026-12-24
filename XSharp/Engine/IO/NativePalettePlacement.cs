using System.Collections.Generic;
using System.Text.Json;

namespace XSharp.Engine.IO;

/// <summary>Matches a generated palette program to its placement, including co-located effects.</summary>
public readonly record struct NativePalettePlacement(double X, double Y, string Program)
{
    public static HashSet<NativePalettePlacement> Read(JsonElement events)
    {
        var placements = new HashSet<NativePalettePlacement>();
        foreach (var record in events.EnumerateArray())
        {
            if (record.GetProperty("type").GetInt32() != 1 ||
                !record.TryGetProperty("id", out var id) || id.GetInt32() != 0x33)
                continue;
            int selector = record.GetProperty("subtype").GetByte();
            placements.Add(new(record.GetProperty("x").GetInt32(), record.GetProperty("y").GetInt32(),
                $"animations/palette-{selector:X2}.json"));
        }
        return placements;
    }
}
