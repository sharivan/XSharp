using System.Text.Json.Nodes;

namespace XSharp.LevelEditing;

public sealed record TileStamp(int Width, int Height, int[] Cells);

/// <summary>Editor commands and sparse stroke history, independent of any UI or render device.</summary>
public sealed partial class MapDocument
{
    private sealed record Change(string Name, Guid Before, Guid After, Action Undo, Action Redo, int Weight, int Location);
    private readonly Stack<Change> undo = [], redo = [];
    private Guid revision = Guid.NewGuid(), saved;
    private Dictionary<string, byte[]> sourceVersions;
    private int location;
    private readonly Dictionary<(string Layer, int Index), (int Tile, Guid? Terrain)> stroke = [];
    private string? strokeName;
    public LevelProject Project
    {
        get;
    }
    public Dictionary<string, byte[]> Assets
    {
        get;
    }
    public string FilePath
    {
        get; private set;
    }
    public event Action? Changed;
    public bool Dirty => revision != saved || stroke.Count != 0;
    public bool CanUndo => undo.Count != 0;
    public bool CanRedo => redo.Count != 0;
    public string UndoName => undo.TryPeek(out var c) ? c.Name : "";
    public string RedoName => redo.TryPeek(out var c) ? c.Name : "";
    public MapDocument(LevelProject project, string path, Action<ProjectDiagnostic>? report = null)
    {
        project.Validate();
        Project = project;
        FilePath = Path.GetFullPath(path);
        Assets = ProjectStorage.ReadAssets(project, path, report);
        sourceVersions = ProjectStorage.SourceVersions(project, FilePath, Assets);
        saved = revision;
    }
    public static MapDocument Open(string path)
    {
        return new(ProjectStorage.Load(path), path);
    }

    public void Save(string? path = null)
    {
        EndStroke();
        path = Path.GetFullPath(path ?? FilePath);
        if (path.Equals(FilePath, StringComparison.OrdinalIgnoreCase)) path = FilePath;
        sourceVersions = ProjectStorage.SaveDocument(Project, FilePath, path, Assets, sourceVersions);
        if (path != FilePath)
        {
            FilePath = path;
            location++;
        }
        saved = revision;
        Changed?.Invoke();
    }
    public void Edit(string name, Action undoAction, Action redoAction)
    {
        EndStroke();
        // Custom commands can mutate names, parents or outputs in place. Mark
        // every application, including undo and redo, before notifying views.
        void Apply(Action action)
        {
            action();
            Project.EntityIndexRevision++;
        }
        Apply(redoAction);
        Push(name, () => Apply(undoAction), () => Apply(redoAction));
    }
    private void Push(string name, Action undoAction, Action redoAction, int weight = 1, Guid? nextRevision = null)
    {
        Guid next = nextRevision ?? Guid.NewGuid();
        undo.Push(new(name, revision, next, undoAction, redoAction, weight, location));
        revision = next;
        redo.Clear();
        var newest = undo.ToArray();
        int keep = 0, total = 0;
        while (keep < newest.Length && keep < 200 && (keep == 0 || (long) total + newest[keep].Weight <= 262144))
            total += newest[keep++].Weight;
        if (keep != newest.Length)
        {
            undo.Clear();
            foreach (var edit in newest.Take(keep).Reverse())
                undo.Push(edit);
        }
        Changed?.Invoke();
    }
    public void Undo() => Restore(undo, redo, true);
    public void Redo() => Restore(redo, undo, false);

    private void Restore(Stack<Change> source, Stack<Change> destination, bool backwards)
    {
        EndStroke();
        if (!source.TryPeek(out var change)) return;
        if (backwards) change.Undo();
        else change.Redo();
        // A script/library addition may have been undone when Save As copied the
        // current resources. Restoring that command must not revive its old path.
        if (change.Location != location)
            foreach (var asset in Project.Assets)
                asset.File = ProjectStorage.LocalAssetFile(FilePath, asset.Entry);
        source.Pop();
        revision = backwards ? change.Before : change.After;
        destination.Push(change);
        Changed?.Invoke();
    }

    private bool StartStroke(TileLayer layer, string name)
    {
        if (layer.Locked) throw new InvalidOperationException("The selected layer is locked.");
        if (strokeName != null) return false;
        BeginStroke(name);
        return true;
    }

    public void BeginStroke(string name = "Paint tiles")
    {
        if (strokeName != null)
            return;
        strokeName = name;
        stroke.Clear();
    }
    public void EndStroke()
    {
        if (strokeName == null)
            return;
        string name = strokeName;
        strokeName = null;
        var old = new Dictionary<(string, int), (int, Guid?)>(stroke);
        var next = old.Keys.ToDictionary(k => k, k => State(Layer(k.Item1), k.Item2));
        stroke.Clear();
        foreach (var key in old.Keys.Where(k => old[k] == next[k]).ToArray())
        {
            old.Remove(key);
            next.Remove(key);
        }
        if (old.Count != 0)
            Push(name, () => Apply(old), () => Apply(next), old.Count);
    }
    private TileLayer Layer(string name)
    {
        return Project.Layers.Single(l => l.Name == name);
    }

    public (int Width, int Height) Size(TileLayer layer)
    {
        return (layer.Width == 0 ? Project.Width : layer.Width, layer.Height == 0 ? Project.Height : layer.Height);
    }

    private static (int Tile, Guid? Terrain) State(TileLayer layer, int index)
    {
        return (layer.Cells[index], layer.TerrainCells.TryGetValue(index, out var terrain) ? terrain : null);
    }

    private void Apply(Dictionary<(string, int), (int, Guid?)> changes)
    {
        foreach (var (key, value) in changes)
            Assign(Layer(key.Item1), key.Item2, value.Item1, value.Item2);
    }
    private static void Assign(TileLayer layer, int index, int tile, Guid? terrain)
    {
        layer.Cells[index] = tile;
        if (terrain.HasValue)
            layer.TerrainCells[index] = terrain.Value;
        else
            layer.TerrainCells.Remove(index);
    }
    private void Set(TileLayer layer, int x, int y, int tile, Guid? terrain)
    {
        var (width, height) = Size(layer);
        if (x < 0 || y < 0 || x >= width || y >= height)
            return;
        if (layer.Locked)
            throw new InvalidOperationException("The selected layer is locked.");
        int index = y * width + x;
        stroke.TryAdd((layer.Name, index), State(layer, index));
        Assign(layer, index, tile, terrain);
    }
    public void Paint(string layerName, int x, int y, int tile)
    {
        var layer = Layer(layerName);
        bool own = StartStroke(layer, "Paint tiles");
        var (width, height) = Size(layer);
        Guid? old = x >= 0 && y >= 0 && x < width && y < height ? State(layer, y * width + x).Terrain : null;
        Set(layer, x, y, tile, null);
        if (old.HasValue)
            Reflow(layer, x, y, old.Value);
        if (own)
            EndStroke();
    }
    public void PaintTerrain(string layerName, int x, int y, Guid terrainId)
    {
        var layer = Layer(layerName);
        var terrain = Project.Terrains.Single(t => t.Id == terrainId);
        if (terrain.Tilemap != layer.Tilemap)
            throw new InvalidOperationException("Terrain belongs to another layer tilemap.");
        bool own = StartStroke(layer, "Paint terrain");
        var (width, height) = Size(layer);
        Guid? previous = x >= 0 && y >= 0 && x < width && y < height ? State(layer, y * width + x).Terrain : null;
        Set(layer, x, y, terrain.Tiles.GetValueOrDefault(15), terrainId);
        Reflow(layer, x, y, terrainId);
        if (previous.HasValue && previous.Value != terrainId)
            Reflow(layer, x, y, previous.Value);
        if (own)
            EndStroke();
    }
    private void Reflow(TileLayer layer, int x, int y, Guid id)
    {
        var terrain = Project.Terrains.SingleOrDefault(t => t.Id == id);
        if (terrain == null)
            return;
        var (width, height) = Size(layer);
        bool Has(int cx, int cy) => cx >= 0 && cy >= 0 && cx < width && cy < height && layer.TerrainCells.GetValueOrDefault(cy * width + cx) == id;
        foreach (var (cx, cy) in new[] { (x, y), (x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1) })
        {
            if (!Has(cx, cy))
                continue;
            int mask = (Has(cx, cy - 1) ? 1 : 0) | (Has(cx + 1, cy) ? 2 : 0) | (Has(cx, cy + 1) ? 4 : 0) | (Has(cx - 1, cy) ? 8 : 0);
            Set(layer, cx, cy, terrain.Tiles.GetValueOrDefault(mask, terrain.Tiles.GetValueOrDefault(15)), id);
        }
    }
    public void Line(string layer, int x0, int y0, int x1, int y1, int tile)
    {
        bool own = StartStroke(Layer(layer), "Paint line");
        int dx = System.Math.Abs(x1 - x0), sx = x0 < x1 ? 1 : -1, dy = -System.Math.Abs(y1 - y0), sy = y0 < y1 ? 1 : -1, error = dx + dy;
        while (true)
        {
            Paint(layer, x0, y0, tile);
            if (x0 == x1 && y0 == y1)
                break;
            int e = 2 * error;
            if (e >= dy)
            {
                error += dy;
                x0 += sx;
            }
            if (e <= dx)
            {
                error += dx;
                y0 += sy;
            }
        }
        if (own)
            EndStroke();
    }
    public void Rectangle(string layer, int x0, int y0, int x1, int y1, int tile)
    {
        var target = Layer(layer);
        bool own = StartStroke(target, "Fill rectangle");
        var (width, height) = Size(target);
        for (int y = System.Math.Max(0, System.Math.Min(y0, y1)); y <= System.Math.Min(height - 1, System.Math.Max(y0, y1)); y++)
            for (int x = System.Math.Max(0, System.Math.Min(x0, x1)); x <= System.Math.Min(width - 1, System.Math.Max(x0, x1)); x++)
                Paint(layer, x, y, tile);
        if (own)
            EndStroke();
    }
    public void Fill(string layerName, int x, int y, int tile)
    {
        var layer = Layer(layerName);
        var (width, height) = Size(layer);
        if (x < 0 || y < 0 || x >= width || y >= height)
            return;
        int target = layer.Cells[y * width + x];
        if (target == tile)
            return;
        bool own = StartStroke(layer, "Flood fill");
        var queue = new Queue<(int X, int Y)>();
        var seen = new HashSet<int>();
        queue.Enqueue((x, y));
        while (queue.TryDequeue(out var p))
        {
            if (p.X < 0 || p.Y < 0 || p.X >= width || p.Y >= height)
                continue;
            int index = p.Y * width + p.X;
            if (!seen.Add(index) || layer.Cells[index] != target)
                continue;
            Paint(layerName, p.X, p.Y, tile);
            queue.Enqueue((p.X - 1, p.Y));
            queue.Enqueue((p.X + 1, p.Y));
            queue.Enqueue((p.X, p.Y - 1));
            queue.Enqueue((p.X, p.Y + 1));
        }
        if (own)
            EndStroke();
    }
    public TileStamp Copy(string layerName, int x, int y, int width, int height)
    {
        if (width <= 0 || height <= 0 || (long) width * height > 1048576)
            throw new ArgumentOutOfRangeException(nameof(width));
        var layer = Layer(layerName);
        var (lw, lh) = Size(layer);
        var cells = new int[width * height];
        for (int cy = 0; cy < height; cy++)
            for (int cx = 0; cx < width; cx++)
                cells[cy * width + cx] = x + cx >= 0 && y + cy >= 0 && x + cx < lw && y + cy < lh ? layer.Cells[(y + cy) * lw + x + cx] : -1;
        return new(width, height, cells);
    }
    public void Paste(string layer, int x, int y, TileStamp stamp)
    {
        if (stamp.Width <= 0 || stamp.Height <= 0 || (long)stamp.Width * stamp.Height != stamp.Cells.Length)
            throw new ArgumentException("Invalid tile stamp.", nameof(stamp));
        bool own = StartStroke(Layer(layer), "Paste tiles");
        for (int cy = 0; cy < stamp.Height; cy++)
            for (int cx = 0; cx < stamp.Width; cx++)
                Paint(layer, x + cx, y + cy, stamp.Cells[cy * stamp.Width + cx]);
        if (own) EndStroke();
    }
    /// <summary>Moves a rectangular cell snapshot and terrain bindings atomically, including overlapping destinations.</summary>
    public void MoveTiles(string layerName, int x, int y, int width, int height, int destinationX, int destinationY)
    {
        var layer = Layer(layerName); var size = Size(layer);
        if (layer.Locked) throw new InvalidOperationException("The selected layer is locked.");
        if (width <= 0 || height <= 0 || x < 0 || y < 0 || destinationX < 0 || destinationY < 0 ||
            (long)x + width > size.Width || (long)y + height > size.Height || (long)destinationX + width > size.Width || (long)destinationY + height > size.Height)
            throw new ArgumentOutOfRangeException(nameof(destinationX), "The complete selection must fit inside the layer.");
        if (x == destinationX && y == destinationY) return;
        var snapshot = new (int Tile, Guid? Terrain)[width * height];
        for (int row = 0; row < height; row++) for (int col = 0; col < width; col++) snapshot[row * width + col] = State(layer, (y + row) * size.Width + x + col);
        BeginStroke("Move tiles");
        for (int row = 0; row < height; row++) for (int col = 0; col < width; col++) Set(layer, x + col, y + row, -1, null);
        for (int row = 0; row < height; row++) for (int col = 0; col < width; col++) { var cell = snapshot[row * width + col]; Set(layer, destinationX + col, destinationY + row, cell.Tile, cell.Terrain); }
        EndStroke();
    }
    public void AddEntity(ProjectEntity entity, EntityClassDefinition? definition = null)
    {
        bool addDefinition = definition != null && Project.EntityClasses.All(c => c.Name != definition.Name);
        LevelProject.ValidateEntities([.. Project.Entities, entity],
            addDefinition ? [.. Project.EntityClasses, definition!] : Project.EntityClasses);
        var addition = LevelProject.Clone(entity);
        var adapter = addDefinition ? LevelProject.Clone(definition!) : null;
        int index = Project.Entities.Count;
        void Add()
        {
            var placed = LevelProject.Clone(addition);
            if (adapter != null) Project.EntityClasses.Add(LevelProject.Clone(adapter));
            Project.Entities.Insert(index, placed);
        }
        void Remove()
        {
            Project.Entities.RemoveAll(e => e.Id == addition.Id);
            if (adapter != null) Project.EntityClasses.RemoveAll(c => c.Name == adapter.Name);
        }
        Edit("Add entity", Remove, Add);
    }
    public void RemoveEntity(Guid id)
    {
        int index = Project.Entities.FindIndex(e => e.Id == id);
        if (index < 0)
            return;
        var old = LevelProject.Clone(Project.Entities[index]);
        Edit("Delete entity", () => Project.Entities.Insert(index, LevelProject.Clone(old)), () => Project.Entities.RemoveAll(e => e.Id == id));
    }
    public void UpdateEntity(Guid id, Action<ProjectEntity> change, string name = "Edit entity")
    {
        var old = LevelProject.Clone(Project.Entities.Single(e => e.Id == id));
        var candidate = LevelProject.Clone(old);
        change(candidate);
        if (candidate.Id != id)
            throw new InvalidDataException("Editing an entity cannot change its ID.");
        if (System.Text.Json.JsonSerializer.Serialize(old, LevelProject.JsonOptions) == System.Text.Json.JsonSerializer.Serialize(candidate, LevelProject.JsonOptions))
            return;
        var entities = Project.Entities.ToArray();
        entities[Project.Entities.FindIndex(e => e.Id == id)] = candidate;
        LevelProject.ValidateEntities(entities, Project.EntityClasses);
        // A caller can retain the change callback's argument beyond this command.
        var next = LevelProject.Clone(candidate);
        void Apply(ProjectEntity value)
        {
            int i = Project.Entities.FindIndex(e => e.Id == id);
            Project.Entities[i] = LevelProject.Clone(value);
        }
        Edit(name, () => Apply(old), () => Apply(next));
    }
    public void UpdateJsonAsset(string entry, Action<JsonObject> edit)
    {
        byte[] old = Assets[entry];
        var node = ProjectStorage.ReadJsonAsset(old);
        edit(node);
        byte[] next = ProjectCompiler.Bytes(node);
        Edit("Edit asset", () => Assets[entry] = old, () => Assets[entry] = next);
    }
    public void UpdateTerrain(TerrainSet definition)
    {
        int index = Project.Terrains.FindIndex(t => t.Id == definition.Id);
        if (index < 0)
            throw new ArgumentException("Unknown terrain.");
        var before = LevelProject.Clone(Project.Terrains[index]);
        var next = LevelProject.Clone(definition);
        if (next.Tilemap != before.Tilemap)
            throw new ArgumentException("A terrain's tilemap cannot change.");
        var oldCells = new Dictionary<(string, int), int>();
        var nextCells = new Dictionary<(string, int), int>();
        foreach (var layer in Project.Layers.Where(l => l.Tilemap == next.Tilemap))
        {
            var (width, height) = Size(layer);
            bool Has(int x, int y) => x >= 0 && y >= 0 && x < width && y < height && layer.TerrainCells.GetValueOrDefault(y * width + x) == next.Id;
            foreach (int i in layer.TerrainCells.Where(p => p.Value == next.Id).Select(p => p.Key))
            {
                int x = i % width, y = i / width, mask = (Has(x, y - 1) ? 1 : 0) | (Has(x + 1, y) ? 2 : 0) | (Has(x, y + 1) ? 4 : 0) | (Has(x - 1, y) ? 8 : 0);
                oldCells[(layer.Name, i)] = layer.Cells[i];
                nextCells[(layer.Name, i)] = next.Tiles.GetValueOrDefault(mask, next.Tiles.GetValueOrDefault(15));
            }
        }
        void Apply(TerrainSet terrain, Dictionary<(string, int), int> cells)
        {
            Project.Terrains[index] = LevelProject.Clone(terrain);
            foreach (var cell in cells)
                Layer(cell.Key.Item1).Cells[cell.Key.Item2] = cell.Value;
        }
        Edit("Edit terrain patterns", () => Apply(before, oldCells), () => Apply(next, nextCells));
    }
    public void Build(string output)
    {
        EndStroke();
        if (Path.GetFullPath(output).Equals(FilePath, StringComparison.OrdinalIgnoreCase) || Project.Assets.Any(a => ProjectStorage.AssetPath(FilePath, a).Equals(Path.GetFullPath(output), StringComparison.OrdinalIgnoreCase)))
            throw new IOException("A runtime build cannot overwrite project sources.");
        var entries = ProjectCompiler.Compile(Project, Assets);
        ProjectStorage.AtomicWrite(output, s => ProjectCompiler.WriteArchive(entries, s));
    }
}
