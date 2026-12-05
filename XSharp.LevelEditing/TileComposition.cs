namespace XSharp.LevelEditing;

/// <summary>Editable 32x32 blocks or 256x256 scenes, in 16x16 map IDs.
/// A reusable composition is a brush template; placing it copies cells rather than linking instances.</summary>
public sealed class TileComposition
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = "Block";
    public string Tilemap { get; set; } = "ForegroundTilemap";
    public int Size { get; set; } = 2;
    public int[] Cells { get; set; } = [-1, -1, -1, -1];
    public TileStamp Stamp() => new(Size, Size, (int[])Cells.Clone());
}

public static class CompositionLibrary
{
    /// <summary>Derives reusable templates from old flat projects without altering their source.</summary>
    public static List<TileComposition> FromLayers(LevelProject project)
    {
        var result = new List<TileComposition>(); var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var layer in project.Layers)
        {
            int width = layer.Width == 0 ? project.Width : layer.Width, height = layer.Height == 0 ? project.Height : layer.Height;
            foreach (int size in new[] { 2, 16 })
                for (int top = 0; top < height; top += size) for (int left = 0; left < width; left += size)
                {
                    int[] cells = Enumerable.Repeat(-1, size * size).ToArray();
                    for (int y = 0; y < size && top + y < height; y++) for (int x = 0; x < size && left + x < width; x++) cells[y * size + x] = layer.Cells[(top + y) * width + left + x];
                    if (cells.All(v => v < 0) || !seen.Add(layer.Tilemap + ":" + size + ":" + string.Join(',', cells))) continue;
                    result.Add(new() { Name = (size == 2 ? "Block " : "Scene ") + result.Count, Tilemap = layer.Tilemap, Size = size, Cells = cells });
                }
        }
        return result;
    }
}
