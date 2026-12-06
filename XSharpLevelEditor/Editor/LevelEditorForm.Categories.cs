using System.Text.Json;
using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private readonly List<int> visibleTiles = [];
    private readonly Dictionary<string, HashSet<int>> tileGroups = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<int, string> tileNames = [];
    private object? categoryPreview;
    private (string Key, byte[] Value)[] categoryAssets = [];
    internal int TileCategoryBuilds { get; private set; }
    private static bool InCategory(string name, string category)
    {
        return name.Equals(category, StringComparison.OrdinalIgnoreCase) || name.StartsWith(category + "/", StringComparison.OrdinalIgnoreCase);
    }

    private static IEnumerable<string> CategoryPaths(IEnumerable<string> names)
    {
        return names.SelectMany(n =>
        {
            string[] parts = n.Split('/');
            return Enumerable.Range(1, parts.Length).Select(count => string.Join('/', parts.Take(count)));
        }).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(n => n);
    }

    private void RefreshTileCategories()
    {
        if (document == null || images == null || canvas.Layer == null)
            return;
        string? previous = tileCategory.SelectedItem?.ToString();
        var preview = images.Preview(canvas.Layer.Tilemap);
        var definitionsAssets = document.Assets.Where(a => a.Key.EndsWith(TileDefinitions.Extension, StringComparison.OrdinalIgnoreCase))
            .OrderBy(a => a.Key).Select(a => (a.Key, a.Value)).ToArray();
        if (ReferenceEquals(categoryPreview, preview) && categoryAssets.SequenceEqual(definitionsAssets)) return;
        categoryPreview = preview; categoryAssets = definitionsAssets; TileCategoryBuilds++;
        tileGroups.Clear();
        tileNames.Clear();
        for (int id = 0; id < preview.Count; id++)
        {
            string category = TileDefinitions.Category(preview.Collision(id));
            if (!tileGroups.TryGetValue(category, out var set))
                tileGroups[category] = set = [];
            set.Add(id);
        }
        foreach (var asset in definitionsAssets)
        {
            try
            {
            var definitions = TileDefinitions.Read(asset.Value);
            if (definitions.Tilemap != canvas.Layer.Tilemap)
                continue;
            definitions.Validate(preview.Count);
            foreach (var group in definitions.Categories)
            {
                if (!tileGroups.TryGetValue(group.Name, out var set))
                    tileGroups[group.Name] = set = [];
                set.UnionWith(group.Tiles);
            }
            foreach (var name in definitions.Names)
                tileNames[name.Key] = name.Value;
            }
            catch (Exception error) when (ProjectDiagnostics.Recoverable(error)) { ReportDiagnostic(new(DiagnosticSeverity.Error, asset.Key, error.Message)); }
        }
        bool before = updating;
        updating = true;
        tileCategory.Items.Clear();
        tileCategory.Items.Add("All tiles");
        tileCategory.Items.AddRange(CategoryPaths(tileGroups.Keys).Cast<object>().ToArray());
        tileCategory.SelectedItem = previous != null && tileCategory.Items.Contains(previous) ? previous : "All tiles";
        updating = before;
        FilterTiles();
    }
    private void FilterTiles()
    {
        if (updating || canvas.Layer == null || images == null)
            return;
        string category = tileCategory.SelectedItem?.ToString() ?? "All tiles", search = tileSearch.Text.Trim();
        var ids = category == "All tiles" ? Enumerable.Range(0, images.Preview(canvas.Layer.Tilemap).Count) : tileGroups.Where(g => InCategory(g.Key, category)).SelectMany(g => g.Value).Distinct().OrderBy(i => i);
        visibleTiles.Clear();
        visibleTiles.AddRange(ids.Where(id => search.Length == 0 || id.ToString().Contains(search, StringComparison.OrdinalIgnoreCase) || tileNames.GetValueOrDefault(id, "").Contains(search, StringComparison.OrdinalIgnoreCase)));
        palette.AutoScrollMinSize = new Size(0, ((visibleTiles.Count + 5) / 6) * 36);
        palette.Invalidate();
    }
    private void TilemapChanged(object? sender, EventArgs e)
    {
        if (updating || document == null || canvas.Layer == null || tilemaps.SelectedItem is not string next || canvas.Layer.Tilemap == next)
            return;
        var layer = canvas.Layer;
        string before = layer.Tilemap;
        var cells = layer.Cells;
        var terrainsBefore = layer.TerrainCells;
        if (cells.Any(c => c >= 0) && MessageBox.Show(this, "Switch tileset and clear this layer? The change is undoable.", "Layer tileset", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
        {
            updating = true;
            tilemaps.SelectedItem = before;
            updating = false;
            return;
        }
        document.Edit("Change layer tileset", () => { layer.Tilemap = before; layer.Cells = cells; layer.TerrainCells = terrainsBefore; LayerChanged(this, EventArgs.Empty); },
            () => { layer.Tilemap = next; layer.Cells = Enumerable.Repeat(-1, cells.Length).ToArray(); layer.TerrainCells = []; LayerChanged(this, EventArgs.Empty); });
    }
    private IEnumerable<(string Entry, TileDefinitions Definitions)> DefinitionsForLayer()
    {
        return document!.Assets.Where(a => a.Key.EndsWith(TileDefinitions.Extension, StringComparison.OrdinalIgnoreCase)).Select(a => (a.Key, TileDefinitions.Read(a.Value))).Where(a => a.Item2.Tilemap == canvas.Layer!.Tilemap);
    }

    private void ExportTileDefinitions()
    {
        if (document == null || canvas.Layer == null)
            return;
        using var save = new SaveFileDialog { Filter = "XSharp tile definitions|*.xtileset.json", FileName = canvas.Layer.Tilemap + TileDefinitions.Extension };
        if (save.ShowDialog(this) != DialogResult.OK)
            return;
        var definitions = DefinitionsForLayer().Select(d => d.Definitions).FirstOrDefault() ?? TileDefinitions.FromTilemap(document.Assets, canvas.Layer.Tilemap);
        definitions.Export(save.FileName, document.Assets);
        state.Text = "Exported tile definitions and three referenced native graphics resources.";
    }
    private void ImportTileDefinitions()
    {
        if (document == null)
            return;
        using var open = new OpenFileDialog { Filter = "XSharp tile definitions|*.xtileset.json" };
        if (open.ShowDialog(this) != DialogResult.OK)
            return;
        ImportTileDefinitions(open.FileName);
    }
    private void LoadDevTiles()
    {
        if (document == null)
        {
            state.Text = "Create or open a level project first.";
            return;
        }
        string file = Path.Combine(AppContext.BaseDirectory, "Assets/Tiles/Dev/DevTiles.xtileset.json");
        if (!images!.Names.Contains("DevTilesMaps"))
            ImportTileDefinitions(file);
        tilemaps.SelectedItem = "DevTilesMaps";
    }
    private void ImportTileDefinitions(string path)
    {
        if (document == null)
            return;
        var definition = TileDefinitions.Load(path);
        var resources = definition.ReadResources(path);
        var next = new Dictionary<string, byte[]>();
        foreach (var resource in resources)
        {
            if (document.Assets.TryGetValue(resource.Key, out var existing))
            {
                if (!existing.AsSpan().SequenceEqual(resource.Value))
                    throw new InvalidDataException($"Resource '{resource.Key}' conflicts with this project. Give library resources distinct entry/resource names.");
            }
            else
                next[resource.Key] = resource.Value;
        }
        var proposed = new Dictionary<string, byte[]>(document.Assets);
        foreach (var item in next)
            proposed[item.Key] = item.Value;
        definition.Validate(new TilemapPreview(proposed, definition.Tilemap).Count);
        // The project owns resource file references; imported authoring metadata does not duplicate stale library paths.
        definition.Resources.Clear();
        string entry = "authoring/tiles/" + Guid.NewGuid().ToString("N") + TileDefinitions.Extension;
        next[entry] = definition.Bytes();
        proposed[entry] = next[entry];
        // The selected library is checked above; unrelated runtime diagnostics must not block repairing it.
        var files = next.Keys.Select(key => new ProjectAsset { Entry = key, File = Path.GetFileNameWithoutExtension(document.FilePath) + ".assets/" + key }).ToArray();
        document.Edit("Import tile definitions", () => { foreach (var file in files) { document.Project.Assets.Remove(file); document.Assets.Remove(file.Entry); } RebuildImages(); },
            () => { foreach (var file in files) { document.Project.Assets.Add(file); document.Assets[file.Entry] = next[file.Entry]; } RebuildImages(); });
        state.Text = $"Imported {definition.Name}; select its tile set/category in the left panel.";
    }
    private void EditTileDefinitions()
    {
        if (document == null || canvas.Layer == null || images == null)
            return;
        var current = DefinitionsForLayer().FirstOrDefault();
        var definition = current.Definitions ?? TileDefinitions.FromTilemap(document.Assets, canvas.Layer.Tilemap);
        using var form = new TextAssetForm("Tile categories and names", JsonSerializer.Serialize(definition, LevelProject.JsonOptions), text =>
        {
            var candidate = JsonSerializer.Deserialize<TileDefinitions>(text, LevelProject.JsonOptions)!;
            candidate.Validate(images.Preview(canvas.Layer.Tilemap).Count);
            if (candidate.Tilemap != canvas.Layer.Tilemap || candidate.Resources.Count != 0)
                throw new InvalidDataException("Keep this tilemap and use Import tile definitions to add referenced graphics resources.");
        });
        if (form.ShowDialog(this) != DialogResult.OK)
            return;
        var edited = JsonSerializer.Deserialize<TileDefinitions>(form.SourceText, LevelProject.JsonOptions)!;
        string entry = current.Entry ?? "authoring/tiles/" + Guid.NewGuid().ToString("N") + TileDefinitions.Extension;
        byte[] next = edited.Bytes();
        if (document.Assets.TryGetValue(entry, out var before))
            document.Edit("Edit tile definitions", () => document.Assets[entry] = before, () => document.Assets[entry] = next);
        else
        {
            var asset = new ProjectAsset { Entry = entry, File = Path.GetFileNameWithoutExtension(document.FilePath) + ".assets/" + entry };
            document.Edit("Add tile definitions", () => { document.Project.Assets.Remove(asset); document.Assets.Remove(entry); }, () => { document.Project.Assets.Add(asset); document.Assets[entry] = next; });
        }
    }
}
