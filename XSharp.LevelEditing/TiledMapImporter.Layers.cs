using System.Text.Json;
using System.Text.Json.Nodes;

namespace XSharp.LevelEditing;

public sealed partial class TiledMapImporter
{
    private sealed record LayerState(double X = 0, double Y = 0, bool Visible = true, bool Locked = false,
        double Opacity = 1, string? Parent = null, bool AboveActors = false);
    private sealed record Grid(string Name, LayerState State, int X, int Y, int Width, int Height, uint[] Gids);

    private static string? LayoutName(string name) => name.Trim().ToLowerInvariant() switch
    {
        "foreground" or "foregroundlayout" => Foreground,
        "background" or "backgroundlayout" => Background,
        _ => null
    };

    private void ReadLayers(JsonElement layers, LayerState parent)
    {
        foreach (var layer in layers.EnumerateArray())
        {
            if (++layerCount > 256) throw new InvalidDataException("A Tiled import supports at most 256 layers including groups.");
            string type = Text(layer, "type");
            string name = Text(layer, "name");
            var properties = Properties(layer);
            string? owner = parent.Parent;
            if (properties.Remove("parentLayout", out var layout))
                owner = LayoutName(layout.GetString() ?? "") ?? throw new InvalidDataException($"Invalid parentLayout for '{name}'.");
            bool above = properties.Remove("aboveActors", out var value) ? value.GetBoolean() : parent.AboveActors;
            WarnProperties($"Layer '{name}'", properties);
            if (type != "objectgroup" && Text(layer, "class").Length != 0)
                Warn($"Layer '{name}' has a Tiled class with no editor mapping.");
            double opacity = Number(layer, "opacity", 1);
            if (opacity is < 0 or > 1) throw new InvalidDataException($"Invalid opacity for layer '{name}'.");
            var state = new LayerState(
                parent.X + Integer(layer, "x", 0) * (double)tileWidth + Number(layer, "offsetx"),
                parent.Y + Integer(layer, "y", 0) * (double)tileHeight + Number(layer, "offsety"),
                parent.Visible && Flag(layer, "visible", true), parent.Locked || Flag(layer, "locked"),
                parent.Opacity * opacity, owner, above);
            if (!double.IsFinite(state.X) || !double.IsFinite(state.Y))
                throw new InvalidDataException($"Offset outside supported bounds for '{name}'.");
            if (layer.TryGetProperty("tintcolor", out _) || Text(layer, "mode", "normal") != "normal"
                || Number(layer, "parallaxx", 1) != 1 || Number(layer, "parallaxy", 1) != 1)
                Warn($"Layer '{name}' uses tint, blending or parallax that the editor cannot reproduce.");
            switch (type)
            {
                case "group":
                    Warn("Layer groups were flattened with inherited offsets, visibility, locking and opacity.");
                    ReadLayers(layer.GetProperty("layers"), state);
                    break;
                case "tilelayer":
                    grids.Add(ReadGrid(layer, state, name));
                    break;
                case "objectgroup":
                    if (state.Locked || state.Opacity != 1)
                        Warn($"Object layer '{name}' opacity and locking are not applied to runtime entities.");
                    objects.Add((layer, state));
                    break;
                case "imagelayer":
                    Warn($"Image layer '{name}' was skipped. Convert it to a tile layer to import its artwork.");
                    break;
                default:
                    throw new InvalidDataException($"Unsupported Tiled layer type '{type}' on '{name}'.");
            }
        }
    }

    private void AlignInfiniteOrigin(IReadOnlyList<TiledAtlas> atlases, ref long left, ref long top)
    {
        var collisionGids = new HashSet<uint>();
        foreach (var atlas in atlases)
            if (atlas.Collisions is { } codes)
                foreach (int id in codes.Keys)
                    collisionGids.Add(atlas.FirstGid + (uint)id);
        if (collisionGids.Count == 0 && animations.Count == 0) return;

        // The first occupied collision pixel in row order must be a native cell's
        // top-left corner. A chunk edge or an offset decoration need not be one.
        foreach (var grid in grids)
        {
            if (collisionGids.Count == 0) break;
            int index = Array.FindIndex(grid.Gids, raw => collisionGids.Contains(raw & TiledGraphics.GidMask));
            if (index < 0) continue;
            long x = grid.X + (long)(index % grid.Width) * tileWidth;
            long y = grid.Y + (long)(index / grid.Width) * tileHeight;
            left -= (left - x) & 15L;
            top -= (top - y) & 15L;
            return; // Convert still rejects partial or conflicting collision coverage.
        }

        // In the absence of collision, align animated cells ahead of decoration.
        if (animations.Count > 0 && tileWidth % 16 == 0 && tileHeight % 16 == 0
            && ForegroundGrid() is { } front && front.Gids.Any(IsAnimated))
        {
            left -= (left - front.X) & 15L;
            top -= (top - front.Y) & 15L;
        }
    }

    private (int X, int Y, int Width, int Height) Bounds(IReadOnlyList<TiledAtlas> atlases)
    {
        bool infinite = Flag(map, "infinite");
        int width = Integer(map, "width", 0), height = Integer(map, "height", 0);
        if (width < 0 || height < 0 || !infinite && (width == 0 || height == 0))
            throw new InvalidDataException("Invalid Tiled map dimensions.");
        long left = 0, top = 0, right = (long)width * tileWidth, bottom = (long)height * tileHeight;
        bool hasBounds = !infinite;
        foreach (var grid in grids.Where(g => g.Width > 0))
        {
            long endX = grid.X + (long)grid.Width * tileWidth, endY = grid.Y + (long)grid.Height * tileHeight;
            left = hasBounds ? System.Math.Min(left, grid.X) : grid.X;
            top = hasBounds ? System.Math.Min(top, grid.Y) : grid.Y;
            right = hasBounds ? System.Math.Max(right, endX) : endX;
            bottom = hasBounds ? System.Math.Max(bottom, endY) : endY;
            hasBounds = true;
        }
        // An offset decoration extending one pixel to the left must not
        // split a solid foreground cell across the new 16-pixel boundary.
        if (infinite)
            AlignInfiniteOrigin(atlases, ref left, ref top);
        else
        {
            left &= ~15L;
            top &= ~15L;
        }
        long columns = (right - left + 15) / 16, rows = (bottom - top + 15) / 16;
        if (columns is < 1 or > 4096 || rows is < 1 or > 4096 || columns * rows > 1048576
            || columns * rows * grids.Count > MaxSourceCells)
            throw new InvalidDataException("The Tiled map has empty or oversized bounds. Limit it to 4096 cells per axis, 1,048,576 cells per layer and 4,194,304 cells total after conversion.");
        if (infinite)
            Warn($"The infinite map became a finite {columns} × {rows} grid with source origin ({left}, {top}) pixels.");
        else if (left != 0 || top != 0 || right != (long)width * tileWidth || bottom != (long)height * tileHeight)
            Warn($"The map was expanded to keep all offset layers. Source origin is ({left}, {top}) pixels.");
        if (tileWidth != 16 || tileHeight != 16 || (right - left) % 16 != 0 || (bottom - top) % 16 != 0)
            Warn("The source pixels were composed into 16 × 16 cells. Empty edge pixels are transparent.");
        return (checked((int)left), checked((int)top), (int)columns, (int)rows);
    }

    private Grid? ForegroundGrid() => grids.FirstOrDefault(g => LayoutName(g.Name) == Foreground)
        ?? grids.FirstOrDefault(g => LayoutName(g.Name) != Background && g.State.Parent != Background && !g.State.AboveActors);

    private void WriteLayers(LevelProject project, TiledGraphics graphics, int originX, int originY)
    {
        // The engine owns collision on the foreground and draws the background
        // before it. Earlier unnamed grids can therefore back an explicit foreground.
        Grid? front = ForegroundGrid();
        int frontIndex = front == null ? 0 : grids.IndexOf(front);
        Grid? back = grids.FirstOrDefault(g => LayoutName(g.Name) == Background)
            ?? grids.FirstOrDefault(g => !ReferenceEquals(g, front) && !g.State.AboveActors && g.State.Parent == Background)
            ?? grids.Take(frontIndex).FirstOrDefault(g => !g.State.AboveActors && g.State.Parent == null);
        bool addBackground = back == null && grids.Where(g => !ReferenceEquals(g, front)).Any(g =>
            g.State.Parent == Background || g.State.Parent == null && grids.IndexOf(g) < frontIndex);
        int outputLayers = grids.Count + (front == null ? 1 : 0) + (addBackground ? 1 : 0);
        if ((long)outputLayers * project.Width * project.Height > MaxSourceCells)
            throw new InvalidDataException("The generated layouts exceed 4,194,304 project cells.");
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { Foreground, Background };
        var descriptions = new JsonArray();
        source["layers"] = descriptions;
        int[] Empty() => Enumerable.Repeat(-1, project.Width * project.Height).ToArray();
        if (front == null)
        {
            if (grids.Count == 0 && objects.Count == 0)
                throw new InvalidDataException("The Tiled map has no tile or object layers to import.");
            project.Layers.Add(new() { Name = Foreground, Cells = Empty() });
            Warn("An empty foreground layout was created for collision editing.");
        }
        for (int i = 0; i < grids.Count; i++)
        {
            Grid grid = grids[i];
            string? layout = ReferenceEquals(grid, front) ? Foreground : ReferenceEquals(grid, back) ? Background : null;
            string parent = layout ?? grid.State.Parent ?? (i < frontIndex ? Background : Foreground);
            string original = string.IsNullOrWhiteSpace(grid.Name) ? "Layer" : grid.Name;
            string name = layout ?? original;
            if (layout == null)
            {
                for (int copy = 2; !names.Add(name); copy++) name = $"{original} ({copy})";
                if (name != original) Warn($"Layer '{original}' was renamed to '{name}' to avoid a duplicate.");
            }
            else if (grid.State.AboveActors || grid.State.Parent is { } requested && requested != layout)
                Warn($"Base layer '{original}' uses the native {layout} priority planes.");
            descriptions.Add(new JsonObject { ["sourceName"] = grid.Name, ["name"] = name });
            int offsetX = grid.X - originX, offsetY = grid.Y - originY;
            project.Layers.Add(new()
            {
                Name = name, ParentLayout = parent, Visible = grid.State.Visible, Locked = grid.State.Locked,
                Opacity = (float)grid.State.Opacity, AboveActors = layout == null && grid.State.AboveActors,
                Cells = grid.Width == 0 ? Empty() : graphics.Convert(grid.Gids, grid.Width, grid.Height,
                    offsetX, offsetY, project.Width, project.Height, AnimationForLayer(graphics, grid, name, offsetX, offsetY))
            });
        }
        if (addBackground)
            project.Layers.Add(new() { Name = Background, Cells = Empty() });
        static int Pass(TileLayer layer) => (layer.ParentLayout == Background ? 0 : 3)
            + (layer.Name == layer.ParentLayout ? 0 : layer.AboveActors ? 2 : 1);
        if (!project.Layers.SequenceEqual(project.Layers.OrderBy(Pass)))
            Warn("Drawing order follows background, foreground and actor priority passes. Check layer order in Preview.");
    }
}
