using System;
using System.Globalization;
using System.Linq;
using XSharp.Math.Fixed.Geometry;

namespace XSharp.Engine.Entities.Logical;

/// <summary>Apply an authored foreground edit through the level I/O queue.</summary>
[Entity("env_map_patch")]
public sealed class MapPatch : LogicalEntity
{
    [Property] public string MapReplacements { get; set; } = "";
    [Property] public string ReplacementTilemap { get; set; } = "ForegroundTilemap";

    protected override void OnSpawn()
    {
        base.OnSpawn();
        KillOnOffscreen = false;
        _ = Parse(MapReplacements);
    }

    /// <summary>Optional name selected by a source that can request different terrain edits.</summary>
    [Property] public string Variant { get; set; } = "";

    [Input]
    public void ApplyVariant(string variant)
    {
        if (string.Equals(Variant, variant, StringComparison.OrdinalIgnoreCase))
            Apply();
    }

    [Input]
    public void Apply() => ApplyWithXOffset(0);

    [Input]
    public void ApplyWithXOffset(int pixels)
    {
        if (!Enabled)
            return;
        var position = Origin + Consts.WORLD_OFFSET + (pixels, 0);
        Write(position, ReplacementTilemap, Parse(MapReplacements));
        X1ForegroundEdit.RememberWrite(position, ReplacementTilemap, MapReplacements);
    }

    internal static (int X, int Y, int Map)[] Parse(string replacements)
    {
        return (replacements ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(row =>
            {
                var cells = row.Split(',', StringSplitOptions.TrimEntries);
                if (cells.Length != 3 || !int.TryParse(cells[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int x)
                    || !int.TryParse(cells[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int y)
                    || !int.TryParse(cells[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int map)
                    || map < 0 || System.Math.Abs((long)x) > 65535 || System.Math.Abs((long)y) > 65535)
                    throw new InvalidOperationException("Invalid MapReplacements row: " + row);
                return (x, y, map);
            }).ToArray();
    }
    internal static void Write(Vector position, string tilemap, (int X, int Y, int Map)[] writes)
    {
        var layout = Engine.World.ForegroundLayout;
        // Resolve every map before mutating the layout, so an invalid authored
        // map reference cannot leave only half of the replacement applied.
        var resolved = writes.Select(write => (write.X, write.Y, Map: string.IsNullOrEmpty(tilemap)
            ? layout.GetMapByID(write.Map) ?? throw new InvalidOperationException("Unknown replacement map: " + write.Map)
            : Engine.ResolveLevelMap(tilemap, write.Map))).ToArray();
        foreach (var write in resolved)
        {
            var point = position + (write.X, write.Y);
            if (point.X >= 0 && point.Y >= 0 && point.X < layout.Width && point.Y < layout.Height)
                layout.SetMapLocal(point, write.Map);
        }
    }
}
