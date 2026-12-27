using System.Text;
using System.Text.Json.Nodes;

namespace XSharp.LevelEditing;

public sealed partial class MapDocument
{
    /// <summary>Resize only the foreground grid, keeping the upper-left corner fixed.</summary>
    public void ResizeForeground(int width, int height)
    {
        if (width is < 1 or > 4096) throw new ArgumentOutOfRangeException(nameof(width));
        if (height is < 1 or > 4096 || (long)width * height > 1048576) throw new ArgumentOutOfRangeException(nameof(height));
        var foreground = Layer("ForegroundLayout");
        var previous = Size(foreground);
        if (previous == (width, height)) return;
        if (foreground.Locked) throw new InvalidOperationException("The foreground layer is locked.");

        int oldWidth = Project.Width, oldHeight = Project.Height;
        // Zero on either axis means the layer inherits that dimension from the project.
        // Freeze just the affected axes so other grids keep their row stride and extent.
        var inherited = Project.Layers.Where(l => l != foreground &&
            (l.Width == 0 && width != oldWidth || l.Height == 0 && height != oldHeight))
            .Select(l => (Layer: l, l.Width, l.Height)).ToArray();
        var old = (foreground.Width, foreground.Height, foreground.Cells, foreground.TerrainCells);
        var cells = Enumerable.Repeat(-1, width * height).ToArray();
        for (int y = 0; y < System.Math.Min(previous.Height, height); y++)
            Array.Copy(old.Cells, y * previous.Width, cells, y * width, System.Math.Min(previous.Width, width));
        var terrain = new Dictionary<int, Guid>();
        foreach (var (index, id) in old.TerrainCells)
        {
            int x = index % previous.Width, y = index / previous.Width;
            if (x < width && y < height) terrain.Add(y * width + x, id);
        }

        void Apply(bool resize)
        {
            Project.Width = resize ? width : oldWidth;
            Project.Height = resize ? height : oldHeight;
            foreach (var (layer, w, h) in inherited)
            {
                layer.Width = resize && w == 0 && width != oldWidth ? oldWidth : w;
                layer.Height = resize && h == 0 && height != oldHeight ? oldHeight : h;
            }
            foreground.Width = resize ? width : old.Width;
            foreground.Height = resize ? height : old.Height;
            foreground.Cells = resize ? cells : old.Cells;
            foreground.TerrainCells = resize ? terrain : old.TerrainCells;
        }
        EndStroke();
        Apply(true);
        Push("Resize foreground", () => Apply(false), () => Apply(true), System.Math.Max(old.Cells.Length, cells.Length));
    }

    /// <summary>Add one source and update its index as a single undoable edit.</summary>
    public string AddLuaScript(string text)
    {
        const string index = "scripts/scripts.json";
        var declared = Project.Assets.FirstOrDefault(a => a.Entry.Equals(index, StringComparison.OrdinalIgnoreCase));
        byte[]? beforeIndex = Assets.GetValueOrDefault(index);
        if (declared != null && declared.Entry != index)
            throw new InvalidDataException($"The project already declares '{declared.Entry}'. Use '{index}' for the Lua script index.");
        if (declared != null && beforeIndex == null)
            throw new InvalidDataException($"Restore '{index}' at '{declared.File}' and reopen the project before adding scripts.");
        var definitions = beforeIndex == null ? new JsonArray()
            : JsonNode.Parse(Encoding.UTF8.GetString(beforeIndex).TrimStart('\uFEFF')) as JsonArray
                ?? throw new InvalidDataException($"'{index}' must contain an array of scripts.");

        string id = "script_" + Guid.NewGuid().ToString("N"), entry = "scripts/" + id + ".lua";
        definitions.Add(new JsonObject { ["id"] = id, ["language"] = "lua", ["file"] = entry });
        byte[] nextIndex = ProjectCompiler.Bytes(definitions), source = Encoding.UTF8.GetBytes(text);
        ProjectAsset Local(string key) => new() { Entry = key, File = ProjectStorage.LocalAssetFile(FilePath, key) };
        var additions = new List<ProjectAsset> { Local(entry) };
        if (declared == null) additions.Add(Local(index));
        Project.WithAssets([.. Project.Assets, .. additions]).Validate();

        void Add()
        {
            Project.Assets.AddRange(additions);
            Assets[entry] = source;
            Assets[index] = nextIndex;
        }
        void Remove()
        {
            foreach (var asset in additions) Project.Assets.Remove(asset);
            Assets.Remove(entry);
            if (beforeIndex == null) Assets.Remove(index);
            else Assets[index] = beforeIndex;
        }
        Edit("Add Lua script", Remove, Add);
        return id;
    }
}
