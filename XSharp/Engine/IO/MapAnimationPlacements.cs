using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using XSharp.Engine.Entities.Logical;
using XSharp.Engine.Levels;
using XSharp.Math.Fixed.Geometry;
using static XSharp.Engine.Consts;

namespace XSharp.Engine.IO;

/// <summary>Preflights all animation tracks against the authored foreground before creating any entities.</summary>
internal sealed class MapAnimationPlacements(LevelPackage package)
{
    private readonly JsonElement layout = package.Entries["layouts/layouts.json"].EnumerateArray()
        .Single(entry => entry.GetProperty("name").GetString() == "ForegroundLayout");
    private readonly JsonElement[] scenes = package.Entries["scenes/scenes.json"].EnumerateArray().ToArray();
    private readonly JsonElement[] blocks = package.Entries["blocks/blocks.json"].EnumerateArray().ToArray();
    private readonly Dictionary<string, JsonElement[]> tilemaps = package.Resources("tilemaps").ToDictionary(
        entry => entry.GetProperty("name").GetString(), entry => entry.GetProperty("maps").EnumerateArray().ToArray(),
        StringComparer.Ordinal);
    private readonly HashSet<(int X, int Y)> claimed = [];

    public void Validate(IReadOnlyDictionary<string, object> values)
    {
        string tilemap = values.GetValueOrDefault(nameof(MapAnimation.ReplacementTilemap)) as string;
        if (string.IsNullOrWhiteSpace(tilemap) || !tilemaps.TryGetValue(tilemap, out var maps))
            throw new InvalidDataException("Map animation requires an existing ReplacementTilemap.");

        var sequence = new MapAnimationSequence(values.GetValueOrDefault(nameof(MapAnimation.Frames)) as ushort[]);
        int first = sequence.MapAtFrame(0);
        for (int i = 0; i < sequence.Count; i++)
        {
            int id = sequence.MapAtFrame(i);
            if (id >= maps.Length)
                throw new InvalidDataException($"Map animation references missing map {id} in '{tilemap}'.");
            if (maps[id].GetProperty("collision").GetByte() != maps[first].GetProperty("collision").GetByte())
                throw new InvalidDataException("All map animation frames must have the same collision code.");
        }

        var origin = (Vector)values.GetValueOrDefault(nameof(MapAnimation.Origin), Vector.NULL_VECTOR);
        var cells = values.GetValueOrDefault(nameof(MapAnimation.Cells)) as ushort[];
        var positions = MapAnimation.ResolvePositions(origin, cells,
            layout.GetProperty("width").GetInt32() * SCENE_SIZE, layout.GetProperty("height").GetInt32() * SCENE_SIZE);
        foreach (var position in positions)
        {
            int x = position.X.Floor(), y = position.Y.Floor();
            if (!claimed.Add((x, y)))
                throw new InvalidDataException($"Multiple map animations target foreground cell ({x}, {y}).");
            if (!MatchesInitialMap(x, y, tilemap, first))
                throw new InvalidDataException($"Foreground cell ({x}, {y}) must contain map {first} from '{tilemap}' at animation start.");
        }
    }

    private bool MatchesInitialMap(int x, int y, string tilemap, int first)
    {
        int scene = layout.GetProperty("scenes")[y / SCENE_SIZE][x / SCENE_SIZE].GetInt32();
        if (scene < 0) return false;
        int block = scenes[scene].GetProperty("blocks")[y % SCENE_SIZE / BLOCK_SIZE][x % SCENE_SIZE / BLOCK_SIZE].GetInt32();
        if (block < 0) return false;
        var source = blocks[block];
        return source.GetProperty("tilemap").GetString() == tilemap &&
            source.GetProperty("maps")[y % BLOCK_SIZE / MAP_SIZE][x % BLOCK_SIZE / MAP_SIZE].GetInt32() == first;
    }
}
