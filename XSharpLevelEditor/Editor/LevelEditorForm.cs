using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.Json.Nodes;
using XSharp.Engine.Entities;
using XSharp.Engine.IO;
using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm : Form
{
    private MapDocument? document;
    private MapImages? images;
    private EntitySprites? entitySprites;
    private IReadOnlyList<CatalogItem> catalog = [];
    private bool updating;
    private Point canvasPosition;
    private readonly string? initialPath;
    private record TerrainChoice(Guid Id, string Name)
    {
        public override string ToString()
        {
            return Name;
        }
    }
    private record EntityChoice(Guid Id, string Name)
    {
        public override string ToString()
        {
            return Name;
        }
    }
    public LevelEditorForm() : this(null) { }
    public LevelEditorForm(string? path) : this(path, new RecentProjectStore(), new WindowStateStore()) { }
    internal LevelEditorForm(string? path, RecentProjectStore recentProjects, WindowStateStore? windowState = null)
    {
        this.recentProjects = recentProjects;
        InitializeComponent();
        initialPath = path;
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
            return;
        InitializeEditorCommands();
        InitializeWindowState(windowState);
        RefreshRecentProjects();
        canvas.EntitySelected += SelectEntity;
        canvas.PlaceEntity += PlaceEntity;
        canvas.SetSpawn += SetSpawn;
        canvas.EditError += ShowError;
        canvas.ActiveToolChanged += UpdateToolPresentation;
        Deactivate += (_, _) => { canvas.ReleaseTemporaryPan(); canvas.ReleaseTemporaryMove(); };
        canvas.PositionChanged += UpdatePositionPresentation;
        canvas.PreviewChanged += () => { palette.Invalidate(); state.Text = images?.PreviewWarning ?? $"Preview: objectTile={canvas.Preview.Resources.ObjectTile}, backgroundTile={canvas.Preview.Resources.BackgroundTile}, palette={canvas.Preview.Resources.Palette}"; };
        Shown += (_, _) => Safe(() => { catalog = EditorCatalog.Load(); FilterCatalog(); if (initialPath != null) LoadProject(initialPath); else state.Text = "New (Ctrl+N), open (Ctrl+O), or import a runtime level."; });
    }
    private ToolStripMenuItem MenuAction(string text, Keys shortcut, EventHandler action)
    {
        var item = new ToolStripMenuItem(text) { ShortcutKeys = shortcut };
        item.Click += (sender, e) => Safe(() => action(sender, e));
        return item;
    }
    private void Safe(Action action)
    {
        try
        {
            action();
        }
        catch (Exception error) { ShowError(error); }
    }
    private void ShowError(Exception error)
    {
        state.Text = error.Message;
        ReportDiagnostic(new(DiagnosticSeverity.Error, "Editor", error.Message));
    }
    private bool ConfirmClose()
    {
        if (document?.Dirty != true)
            return true;
        var answer = MessageBox.Show(this, "Save changes to the current project?", "Unsaved project", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
        return answer == DialogResult.No || answer == DialogResult.Yes && SaveProject(false);
    }
    private void EditorClosing(object? sender, FormClosingEventArgs e)
    {
        if (!ConfirmClose())
            e.Cancel = true;
        else SaveWindowState();
    }
    private void NewProject()
    {
        if (!ConfirmClose())
            return;
        using var save = new SaveFileDialog { Filter = "XSharp source project|*.xproject", DefaultExt = "xproject", FileName = "NewLevel.xproject" };
        if (save.ShowDialog(this) == DialogResult.OK)
            Safe(() => { ProjectTemplate.Create(save.FileName); LoadProject(save.FileName); });
    }
    private void OpenProject()
    {
        if (!ConfirmClose())
            return;
        using var open = new OpenFileDialog { Filter = "XSharp source project|*.xproject" };
        if (open.ShowDialog(this) == DialogResult.OK)
            Safe(() => LoadProject(open.FileName));
    }
    private void ImportProject()
    {
        if (!ConfirmClose())
            return;
        using var open = new OpenFileDialog { Filter = "Runtime level|*.xlevel" };
        if (open.ShowDialog(this) != DialogResult.OK)
            return;
        using var save = new SaveFileDialog { Filter = "XSharp source project|*.xproject", FileName = Path.GetFileNameWithoutExtension(open.FileName) + ".xproject" };
        if (save.ShowDialog(this) == DialogResult.OK)
            Safe(() => { ProjectStorage.Import(open.FileName, save.FileName); LoadProject(save.FileName); });
    }
    internal void LoadProject(string path)
    {
        var project = ProjectStorage.Load(path);
        EditorCatalog.ResolveImportedClasses(project, catalog);
        var loadDiagnostics = new List<ProjectDiagnostic>();
        var next = new MapDocument(project, path, loadDiagnostics.Add);
        var nextImages = new MapImages(next, loadDiagnostics.Add);
        reportedDiagnostics.Clear(); diagnosticGrid.Rows.Clear(); diagnosticTab.Text = "Output";
        ReportDiagnostic(new(DiagnosticSeverity.Info, path, "Opening project."));
        foreach (var diagnostic in loadDiagnostics) ReportDiagnostic(diagnostic);
        images?.Dispose();
        if (document != null)
            document.Changed -= DocumentChanged;
        document = next;
        images = nextImages;
        document.Changed += DocumentChanged;
        canvas.Document = document;
        canvas.NewProjectView();
        cameraPreviewItem.Checked = false;
        canvas.Images = images;
        canvas.SelectedEntity = null;
        updating = true;
        entitySprites ??= new EntitySprites(catalog);
        canvas.EntitySprites = entitySprites;
        layers.Items.Clear();
        foreach (var layer in document.Project.Layers)
            layers.Items.Add(layer.Name);
        layers.SelectedIndex = 0;
        updating = false;
        LayerChanged(this, EventArgs.Empty);
        RefreshDocument();
        var camera = document.Project.Metadata["camera"];
        canvas.ViewAt(LevelSettingsEditor.Number(camera?["x"]), LevelSettingsEditor.Number(camera?["y"]));
        RecordRecentProject();
        InspectProject();
        ReportDiagnostic(new(DiagnosticSeverity.Info, path, $"Loaded {project.Layers.Count} layers and {project.Entities.Count} entities. Double-click an entity diagnostic to select it."));
    }
    private bool SaveProject(bool saveAs)
    {
        if (document == null)
            return false;
        string? path = null;
        if (saveAs)
        {
            using var save = new SaveFileDialog { Filter = "XSharp source project|*.xproject", FileName = Path.GetFileName(document.FilePath) };
            if (save.ShowDialog(this) != DialogResult.OK)
                return false;
            path = save.FileName;
        }
        try
        {
            document.Save(path);
            RecordRecentProject();
            state.Text = "Source project and external assets saved.";
            return true;
        }
        catch (Exception error) { ShowError(error); return false; }
    }
    private void BuildProject()
    {
        if (document == null)
            return;
        using var save = new SaveFileDialog { Filter = "Runtime level|*.xlevel", FileName = Path.GetFileNameWithoutExtension(document.FilePath) + ".xlevel" };
        if (save.ShowDialog(this) == DialogResult.OK)
            Safe(() => { document.Build(save.FileName); state.Text = "Built " + save.FileName; });
    }
    private void ValidateProject()
    {
        Safe(() => {
            if (document == null) return;
            InspectProject();
            ProjectCompiler.Compile(document.Project, document.Assets);
            state.Text = "Production runtime preflight passed.";
            ReportDiagnostic(new(DiagnosticSeverity.Info, "Build", state.Text));
        });
    }

    private void RunProject()
    {
        Safe(() =>
        {
            if (document == null)
                return;
            string? root = FindRepository();
            if (root == null)
                throw new IOException("Cannot locate XSharp.LevelSandbox. Open the editor from the XSharp checkout.");
            string output = Path.Combine(Path.GetTempPath(), "XSharpEditor", Path.GetFileNameWithoutExtension(document.FilePath) + "-" + Guid.NewGuid().ToString("N") + ".xlevel");
            Directory.CreateDirectory(Path.GetDirectoryName(output)!);
            document.Build(output);
            string sandbox = Path.Combine(root, "XSharp.LevelSandbox/bin/Debug/net9.0-windows7.0/XSharp.LevelSandbox.exe");
            if (!File.Exists(sandbox))
                throw new IOException("Build XSharp.LevelSandbox first: dotnet build XSharp.LevelSandbox");
            var start = new ProcessStartInfo(sandbox) { WorkingDirectory = Path.Combine(root, "XSharp"), UseShellExecute = false };
            start.ArgumentList.Add("--level=" + output);
            start.ArgumentList.Add("--mute");
            start.ArgumentList.Add("--content-root=" + Path.Combine(root, "XSharp"));
            var process = Process.Start(start) ?? throw new IOException("Sandbox did not start.");
            process.Exited += (_, _) =>
            {
                int exit = process.ExitCode;
                try
                {
                    File.Delete(output);
                }
                catch (IOException) { }
                process.Dispose();
                if (exit != 0 && IsHandleCreated && !IsDisposed)
                    try
                    {
                        BeginInvoke((Action) (() => state.Text = $"Sandbox exited with code {exit}. Rebuild XSharp.LevelSandbox with package restore and check its runtime diagnostics."));
                    }
                    catch (InvalidOperationException) { }
            };
            process.EnableRaisingEvents = true;
            state.Text = "Opened compiled level in muted Sandbox.";
        });
    }

    private static string? FindRepository()
    {
        foreach (string start in new[] { AppContext.BaseDirectory, Environment.CurrentDirectory })
            for (var p = new DirectoryInfo(start); p != null; p = p.Parent)
                if (File.Exists(Path.Combine(p.FullName, "XSharp.sln")))
                    return p.FullName;
        return null;
    }
    private void DocumentChanged()
    {
        // Defer rebuilding controls until an active PropertyGrid/DataGridView edit has returned.
        if (IsHandleCreated && !IsDisposed)
            BeginInvoke((Action) (() => { if (!IsDisposed) RefreshDocument(); }));
    }
    private void RefreshDocument()
    {
        if (document == null)
            return;
        updating = true;
        Text = $"{(document.Dirty ? "* " : "")}{document.Project.Name} - XSharp Level Editor";
        undoItem.Enabled = document.CanUndo;
        redoItem.Enabled = document.CanRedo;
        undoItem.Text = "Undo " + document.UndoName;
        redoItem.Text = "Redo " + document.RedoName;
        Guid? selected = canvas.SelectedEntity;
        if (canvas.Layer is { } active)
        {
            visible.Checked = active.Visible;
            locked.Checked = active.Locked;
            opacity.Value = (decimal) (active.Opacity * 100);
        }
        entityList.BeginUpdate();
        entityList.Items.Clear();
        foreach (var entity in document.Project.Entities)
            entityList.Items.Add(new EntityChoice(entity.Id, $"{entity.ClassName}  {entity.TargetName}  ({entity.X}, {entity.Y})"));
        entityList.SelectedItem = entityList.Items.Cast<EntityChoice>().FirstOrDefault(e => e.Id == selected);
        entityList.EndUpdate();
        assetList.Items.Clear();
        foreach (string key in document.Assets.Keys.OrderBy(k => k))
            assetList.Items.Add(key);
        updating = false;
        RefreshTileCategories();
        RefreshSettingsTree();
        RefreshSelection();
        canvas.Invalidate();
        palette.Invalidate();
    }
    private void FilterCatalog()
    {
        if (catalogCategory.Items.Count == 0 && catalog.Count != 0)
        {
            catalogCategory.Items.Add("All entities");
            catalogCategory.Items.AddRange(CategoryPaths(catalog.Select(c => c.Group)).Cast<object>().ToArray());
            catalogCategory.SelectedIndex = 0;
        }
        string category = catalogCategory.SelectedItem?.ToString() ?? "All entities";
        var selected = catalogList.SelectedItem;
        catalogList.BeginUpdate();
        catalogList.Items.Clear();
        foreach (var item in catalog.Where(c => (category == "All entities" || InCategory(c.Group, category)) && (c.Name.Contains(catalogSearch.Text, StringComparison.OrdinalIgnoreCase) || c.Group.Contains(catalogSearch.Text, StringComparison.OrdinalIgnoreCase))))
            catalogList.Items.Add(item);
        if (selected != null && catalogList.Items.Contains(selected))
            catalogList.SelectedItem = selected;
        else if (catalogList.Items.Count != 0)
            catalogList.SelectedIndex = 0;
        catalogList.EndUpdate();
    }
    private void ToolClick(object? sender, EventArgs e)
    {
        if (sender is ToolStripButton { Tag: MapTool tool })
            SelectTool(tool);
    }
    private void SelectTool(MapTool tool)
    {
        canvas.Tool = tool;
        if (tool == MapTool.CameraPreview) cameraPreviewItem.Checked = true;
        UpdateToolPresentation();
        canvas.Focus();
    }
    private void UpdatePositionPresentation(Point point)
    {
        canvasPosition = point;
        position.Text = $"X: {point.X}  Y: {point.Y}  Tile: {System.Math.Floor(point.X / 16.0)}, {System.Math.Floor(point.Y / 16.0)}  Zoom: {canvas.Zoom:P0}  Tool: {canvas.ActiveTool}";
    }
    private void UpdateToolPresentation()
    {
        var tool = canvas.ActiveTool;
        UpdatePositionPresentation(canvasPosition);
        foreach (var button in tools.Items.OfType<ToolStripButton>().Where(b => b.Tag is MapTool))
            button.Checked = (MapTool) button.Tag! == tool;
        state.Text = tool switch
        {
            MapTool.Entity => "Choose a catalog entry, then click the map to place it.",
            MapTool.CameraBounds => "Drag handles to resize, inside to move, outside to draw. Ctrl: 1 pixel. Esc: cancel.",
            MapTool.Move => "Drag a tile selection to move it. Hold V temporarily. Esc cancels; release the mouse to commit one undo step.",
            MapTool.CameraPreview => "Drag a virtual target in Foreground to preview camera locks and dynamic property crossings. Reset to restart from the selected checkpoint.",
            MapTool.CheckpointSpawn => "Click to place the selected checkpoint's spawn.",
            MapTool.CheckpointCamera => "Click to place the selected checkpoint's initial camera.",
            _ => tool.ToString()
        };
    }
    private void LayerChanged(object? sender, EventArgs e)
    {
        if (updating || document == null || layers.SelectedItem is not string name)
            return;
        canvas.SwitchLayer(document.Project.Layers.Single(l => l.Name == name));
        SyncViewport();
        updating = true;
        visible.Checked = canvas.Layer.Visible;
        locked.Checked = canvas.Layer.Locked;
        opacity.Value = (decimal) (canvas.Layer.Opacity * 100);
        terrains.Items.Clear();
        foreach (var terrain in document.Project.Terrains.Where(t => t.Tilemap == canvas.Layer.Tilemap))
            terrains.Items.Add(new TerrainChoice(terrain.Id, terrain.Name));
        if (terrains.Items.Count != 0)
            terrains.SelectedIndex = 0;
        tilemaps.Items.Clear();
        if (images != null)
            tilemaps.Items.AddRange(images.Names.Cast<object>().ToArray());
        tilemaps.SelectedItem = canvas.Layer.Tilemap;
        updating = false;
        RefreshTileCategories();
        palette.Invalidate();
        canvas.Invalidate();
    }
    private void LayerOptionsChanged(object? sender, EventArgs e)
    {
        if (updating || document == null || canvas.Layer == null)
            return;
        var layer = canvas.Layer;
        bool ov = layer.Visible, ol = layer.Locked, nv = visible.Checked, nl = locked.Checked;
        float oo = layer.Opacity, no = (float) opacity.Value / 100;
        document.Edit("Layer presentation", () => { layer.Visible = ov; layer.Locked = ol; layer.Opacity = oo; }, () => { layer.Visible = nv; layer.Locked = nl; layer.Opacity = no; });
    }
    private void PalettePaint(object? sender, PaintEventArgs e)
    {
        if (images == null || canvas.Layer == null)
            return;
        e.Graphics.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.NearestNeighbor;
        e.Graphics.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.Half;
        int count = visibleTiles.Count, scroll = palette.AutoScrollPosition.Y;
        int first = System.Math.Max(0, -scroll / 36), last = System.Math.Min((count + 5) / 6, (-scroll + palette.Height) / 36 + 1);
        for (int row = first; row < last; row++)
            for (int col = 0; col < 6; col++)
            {
                int slot = row * 6 + col;
                if (slot >= count)
                    break;
                int id = visibleTiles[slot];
                var image = images.Get(canvas.Layer.Tilemap, id);
                if (image != null)
                    e.Graphics.DrawImage(image, col * 36, row * 36 + scroll, 32, 32);
                if (canvas.Tile == id)
                    e.Graphics.DrawRectangle(Pens.Yellow, col * 36, row * 36 + scroll, 33, 33);
            }
    }
    private void PaletteMouseDown(object? sender, MouseEventArgs e)
    {
        int slot = (e.Y - palette.AutoScrollPosition.Y) / 36 * 6 + e.X / 36;
        if (slot >= 0 && slot < visibleTiles.Count && e.X / 36 < 6)
        {
            canvas.Tile = visibleTiles[slot];
            palette.Invalidate();
            state.Text = $"Selected map {canvas.Tile}: {tileNames.GetValueOrDefault(canvas.Tile, "unnamed")}";
            if (e.Clicks > 1)
                EditSelectedMap();
        }
    }
    private CatalogItem? Definition(ProjectEntity entity)
    {
        return document == null ? null : EditorCatalog.Resolve(entity, document.Project, catalog);
    }
    private ProjectEntity? Selected => document?.Project.Entities.FirstOrDefault(e => e.Id == canvas.SelectedEntity);
    private void SelectEntity(Guid? id)
    {
        canvas.SelectedEntity = id;
        if (id.HasValue && SettingsMode)
            tabs.SelectedIndex = 1;
        updating = true;
        entityList.SelectedItem = entityList.Items.Cast<EntityChoice>().FirstOrDefault(e => e.Id == id);
        updating = false;
        RefreshSelection();
        canvas.Invalidate();
    }
    private void EntityListChanged(object? sender, EventArgs e)
    {
        if (!updating)
            SelectEntity((entityList.SelectedItem as EntityChoice)?.Id);
    }
    private void RefreshSelection()
    {
        updating = true;
        var selected = Selected;
        inspector.SelectedObject = SettingsMode && document != null ? new LevelSettingsInspector(document, settingsSelection, cameraPreview: canvas.Preview)
            : selected == null || document == null ? null : new EntityInspector(document, selected.Id, Definition(selected)?.Schema);
        outputs.Rows.Clear();
        if (selected != null && !SettingsMode)
            foreach (var o in selected.Outputs)
            {
                int i = outputs.Rows.Add(o.Output, o.Target, o.Input, o.Parameter, o.Delay.ToString(CultureInfo.InvariantCulture), o.Once,
                    o.MaxFireCount?.ToString(CultureInfo.InvariantCulture) ?? "", o.OverrideParameter);
                outputs.Rows[i].Tag = o.Id;
            }
        updating = false;
    }
    private void PlaceEntity(Point p)
    {
        Safe(() =>
    {
        if (document == null || catalogList.SelectedItem is not CatalogItem item)
            return;
        var entity = new ProjectEntity { ClassName = item.ClassName, X = p.X / 8 * 8, Y = p.Y / 8 * 8, Properties = (JsonObject) item.Defaults.DeepClone() };
        if (item.ClassName == "logic_script")
        {
            if (!document.Assets.TryGetValue("scripts/scripts.json", out var definitions))
                throw new InvalidOperationException("Add a Lua script from the Level menu first.");
            var scripts = JsonNode.Parse(Encoding.UTF8.GetString(definitions).TrimStart('\uFEFF'))!.AsArray();
            if (scripts.Count == 0)
                throw new InvalidOperationException("Add a Lua script first.");
            entity.Properties["script"] = scripts[0]!["id"]!.ToString();
        }
        document.AddEntity(entity, item.Definition);
        SelectEntity(entity.Id);
        SelectTool(MapTool.Select);
    });
    }

    private void SetSpawn(Point p)
    {
        Safe(() =>
        {
            if (document == null)
                return;
            var before = document.Project.Metadata.DeepClone();
            var checkpoints = document.Project.Checkpoints.DeepClone();
            void Apply()
            {
                document.Project.Metadata["spawn"] = ProjectTemplate.Position(p.X, p.Y);
                if (document.Project.Checkpoints.Count != 0)
                    document.Project.Checkpoints[0]!["spawn"] = ProjectTemplate.Position(p.X, p.Y);
            }
            document.Edit("Set player spawn", () => { document.Project.Metadata = (JsonObject) before.DeepClone(); document.Project.Checkpoints = (JsonArray) checkpoints.DeepClone(); }, Apply);
        });
    }

    private void CenterOnSpawn()
    {
        if (document?.Project.Metadata["spawn"] is { } p)
            canvas.CenterAt(LevelSettingsEditor.Number(p["x"]), LevelSettingsEditor.Number(p["y"]));
    }
    private void CenterOnSelection()
    {
        if (Selected is { } e)
            canvas.CenterAt(e.X, e.Y);
    }
    private void DuplicateEntity()
    {
        if (SettingsMode && settingsSelection.Kind == "checkpoint")
        {
            AddCheckpoint(true);
            return;
        }
        if (SettingsMode && settingsSelection.Kind == "metadata")
            return;
        if (Selected is not { } source || document == null)
            return;
        var clone = LevelProject.Clone(source);
        clone.Id = Guid.NewGuid();
        clone.X += 16;
        clone.Y += 16;
        foreach (var o in clone.Outputs)
            o.Id = Guid.NewGuid();
        document.AddEntity(clone);
        SelectEntity(clone.Id);
    }
    private void DeleteSelection()
    {
        if (SettingsMode && settingsSelection.Kind == "checkpoint")
        {
            RemoveCheckpoint();
            return;
        }
        if (SettingsMode && settingsSelection.Kind == "metadata")
            return;
        if (Selected is { } entity && document != null)
        {
            document.RemoveEntity(entity.Id);
            SelectEntity(null);
        }
        else
            canvas.EraseSelection();
    }
    private void AddOutput()
    {
        if (Selected is not { } entity || document == null)
            return;
        string output = Definition(entity)?.Schema?.Outputs.FirstOrDefault().Name ?? "OnSpawn";
        document.UpdateEntity(entity.Id, e => e.Outputs.Add(new() { Output = output, Target = "!self", Input = "Kill" }), "Add output");
    }
    private void RemoveOutput()
    {
        if (Selected is { } entity && document != null && outputs.CurrentRow?.Tag is Guid id)
            document.UpdateEntity(entity.Id, e => e.Outputs.RemoveAll(o => o.Id == id), "Remove output");
    }
    private void OutputEdited(object? sender, DataGridViewCellEventArgs e)
    {
        if (updating || Selected is not { } entity || document == null || e.RowIndex < 0)
            return;
        Safe(() =>
        {
            var row = outputs.Rows[e.RowIndex];
            if (row.Tag is not Guid id)
                return;
            string TextAt(int i) => Convert.ToString(row.Cells[i].Value, CultureInfo.InvariantCulture) ?? "";
            double delay = double.Parse(TextAt(4), CultureInfo.InvariantCulture);
            if (!double.IsFinite(delay) || delay is < 0 or > 86400)
                throw new InvalidDataException("Delay must be between 0 and 86400 seconds.");
            int? max = string.IsNullOrWhiteSpace(TextAt(6)) ? null : int.Parse(TextAt(6), CultureInfo.InvariantCulture);
            if (max is 0 or < -1)
                throw new InvalidDataException("Max fires must be blank, -1, or a positive integer.");
            document.UpdateEntity(entity.Id, t =>
            {
                var o = t.Outputs.Single(o => o.Id == id);
                o.Output = TextAt(0);
                o.Target = TextAt(1);
                o.Input = TextAt(2);
                if (o.Parameter != null || e.ColumnIndex == 3 || TextAt(3).Length != 0)
                    o.Parameter = TextAt(3);
                o.Delay = delay;
                o.Once = row.Cells[5].Value is true;
                o.MaxFireCount = max;
                o.OverrideParameter = row.Cells[7].Value is true;
            }, "Edit output");
        });
    }
    private IEnumerable<EntityClassSchema> OutputTargetSchemas(ProjectEntity entity, string target)
    {
        if (document == null)
            return [];
        var player = EntitySchema.Describe("player", typeof(Player));
        if (target.Equals("!self", StringComparison.OrdinalIgnoreCase) || target.Equals("!caller", StringComparison.OrdinalIgnoreCase))
            return Definition(entity)?.Schema is { } self ? [self] : [];
        if (target.Equals("!player", StringComparison.OrdinalIgnoreCase) || target.Equals("!pvsplayer", StringComparison.OrdinalIgnoreCase))
            return [player];
        if (target.Equals("!activator", StringComparison.OrdinalIgnoreCase) || target.Equals("!picker", StringComparison.OrdinalIgnoreCase))
            return catalog.Where(c => c.Schema != null).Select(c => c.Schema!).Append(player).Append(EntitySchema.Describe("entity", typeof(Entity))).DistinctBy(s => s.Type);
        if (EntitySelector.IsProcedural(target))
            return [];
        var match = EntitySelector.CreateMatcher(target);
        var named = document.Project.Entities.Where(t => match(t.TargetName) || t.Id.ToString().Equals(target, StringComparison.OrdinalIgnoreCase) || ("@" + t.Id.ToString("N")).Equals(target, StringComparison.OrdinalIgnoreCase))
            .Select(t => Definition(t)?.Schema).OfType<EntityClassSchema>().ToArray();
        if (named.Length != 0)
            return named;
        return catalog.Where(c => match(c.ClassName) || (c.Schema != null && match(c.Schema.Type.Name))).Select(c => c.Schema).OfType<EntityClassSchema>();
    }
    private void OutputEditingControl(object? sender, DataGridViewEditingControlShowingEventArgs e)
    {
        if (Selected is not { } entity || document == null)
            return;
        int col = outputs.CurrentCell.ColumnIndex;
        IEnumerable<string> choices = [];
        if (col == 0)
            choices = Definition(entity)?.Schema?.Outputs.Select(o => o.Name) ?? [];
        if (col == 1)
            choices = document.Project.Entities.SelectMany(t => string.IsNullOrWhiteSpace(t.TargetName) ? new[] { t.Id.ToString() } : new[] { t.TargetName, t.Id.ToString() })
            .Concat(EntitySelector.ProceduralNames).Concat(catalog.Select(c => c.ClassName));
        if (col == 2 || col == 3)
        {
            string target = Convert.ToString(outputs.CurrentRow.Cells[1].Value) ?? "";
            var schemas = OutputTargetSchemas(entity, target).ToArray();
            if (col == 2)
                choices = schemas.SelectMany(s => s.Inputs.Select(i => i.Name));
            else
            {
                string input = Convert.ToString(outputs.CurrentRow.Cells[2].Value) ?? "";
                if (schemas.SelectMany(s => s.Inputs).Any(i => i.Name.Equals(input, StringComparison.OrdinalIgnoreCase) &&
                    i.Method.GetParameters().Any(p => typeof(Entity).IsAssignableFrom(p.ParameterType))))
                    choices = EntitySelector.ProceduralNames.Concat(document.Project.Entities.SelectMany(t => string.IsNullOrWhiteSpace(t.TargetName) ? new[] { t.Id.ToString() } : new[] { t.TargetName, t.Id.ToString() }));
            }
        }
        if (e.Control is InputChoiceControl combo)
        {
            combo.SetChoices(choices);
            return;
        }
        if (e.Control is not TextBox text)
            return;
        text.AutoCompleteCustomSource.Clear();
        text.AutoCompleteCustomSource.AddRange(choices.Distinct(StringComparer.OrdinalIgnoreCase).ToArray());
        text.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
        text.AutoCompleteSource = AutoCompleteSource.CustomSource;
    }
    private void EditMetadata()
    {
        OpenSettings(false);
    }

    private void EditCheckpoints()
    {
        OpenSettings(true);
    }

    private void ResizeMap()
    {
        if (document == null)
            return;
        string json = new JsonObject { ["width"] = document.Project.Width, ["height"] = document.Project.Height }.ToJsonString();
        using var form = new TextAssetForm("Foreground dimensions in 16px cells", json, text => { var n = JsonNode.Parse(text)!; int w = n["width"]!.GetValue<int>(), h = n["height"]!.GetValue<int>(); if (w is < 1 or > 4096 || h is < 1 or > 4096 || (long) w * h > 1048576) throw new InvalidDataException("Invalid dimensions."); });
        if (form.ShowDialog(this) != DialogResult.OK)
            return;
        var size = JsonNode.Parse(form.SourceText)!;
        int nw = size["width"]!.GetValue<int>(), nh = size["height"]!.GetValue<int>(), ow = document.Project.Width, oh = document.Project.Height;
        var layer = document.Project.Layers.Single(l => l.Name == "ForegroundLayout");
        var old = LevelProject.Clone(layer);
        var (lw, lh) = document.Size(layer);
        var cells = Enumerable.Repeat(-1, nw * nh).ToArray();
        var terrain = new Dictionary<int, Guid>();
        for (int y = 0; y < System.Math.Min(nh, lh); y++)
            for (int x = 0; x < System.Math.Min(nw, lw); x++)
            {
                cells[y * nw + x] = old.Cells[y * lw + x];
                if (old.TerrainCells.TryGetValue(y * lw + x, out var t))
                    terrain[y * nw + x] = t;
            }
        document.Edit("Resize foreground", () => { document.Project.Width = ow; document.Project.Height = oh; layer.Width = old.Width; layer.Height = old.Height; layer.Cells = old.Cells; layer.TerrainCells = old.TerrainCells; },
            () => { document.Project.Width = nw; document.Project.Height = nh; layer.Width = nw; layer.Height = nh; layer.Cells = cells; layer.TerrainCells = terrain; });
    }
    private void NewTerrain()
    {
        if (document == null || canvas.Layer == null)
            return;
        var terrain = new TerrainSet { Name = "Terrain " + (document.Project.Terrains.Count + 1), Tilemap = canvas.Layer.Tilemap };
        for (int i = 0; i < 16; i++)
            terrain.Tiles[i] = System.Math.Max(0, canvas.Tile);
        document.Edit("Add terrain", () => document.Project.Terrains.RemoveAll(t => t.Id == terrain.Id), () => document.Project.Terrains.Add(LevelProject.Clone(terrain)));
        LayerChanged(this, EventArgs.Empty);
    }
    private void EditTerrain()
    {
        if (document == null || images == null || terrains.SelectedItem is not TerrainChoice choice)
            return;
        var current = document.Project.Terrains.Single(t => t.Id == choice.Id);
        var before = LevelProject.Clone(current);
        using var form = new TerrainEditorForm(current, images, canvas.Tile);
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            document.UpdateTerrain(form.Result);
            LayerChanged(this, EventArgs.Empty);
        }
    }
    private void EditSelectedMap()
    {
        if (document == null || canvas.Layer == null || images == null || canvas.Tile < 0)
            return;
        using var form = new ResourceEditorForm(document.Assets, canvas.Layer.Tilemap, canvas.Tile);
        if (form.ShowDialog(this) != DialogResult.OK)
            return;
        Safe(() =>
        {
            var next = form.Result;
            var proposed = new Dictionary<string, byte[]>(document.Assets);
            foreach (var item in next)
                proposed[item.Key] = item.Value;
            // Editing is incremental; unrelated runtime errors are reported in Output, not used to veto this asset repair.
            var before = next.Keys.ToDictionary(k => k, k => document.Assets[k]);
            void Apply(Dictionary<string, byte[]> assets)
            {
                foreach (var item in assets)
                    document.Assets[item.Key] = item.Value;
                RebuildImages();
            }
            document.Edit("Edit tile resources", () => Apply(before), () => Apply(next));
        });
    }
    private void ImportTilesheet()
    {
        if (document == null || canvas.Layer == null)
            return;
        using var open = new OpenFileDialog { Filter = "PNG tilesheet|*.png" };
        if (open.ShowDialog(this) != DialogResult.OK)
            return;
        Safe(() =>
        {
            using var bitmap = new Bitmap(open.FileName);
            if (bitmap.Width % 16 != 0 || bitmap.Height % 16 != 0 || (long) bitmap.Width * bitmap.Height > 262144)
                throw new InvalidDataException("Use dimensions divisible by 16, at most 1024 maps.");
            var pixels = new uint[bitmap.Width * bitmap.Height];
            for (int y = 0; y < bitmap.Height; y++)
                for (int x = 0; x < bitmap.Width; x++)
                    pixels[y * bitmap.Width + x] = unchecked((uint) bitmap.GetPixel(x, y).ToArgb());
            string name = "Art_" + Guid.NewGuid().ToString("N");
            var imported = IndexedTilesheet.Import(pixels, bitmap.Width, bitmap.Height, name);
            if (MessageBox.Show(this, "Replace the selected layer's tileset and clear its painted cells? This operation is undoable. Other layers keep their resources.", "Import tilesheet", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) != DialogResult.OK)
                return;
            var layer = canvas.Layer;
            var before = LevelProject.Clone(layer);
            string oldName = layer.Tilemap;
            var size = document.Size(layer);
            var newAssets = imported.Assets.ToDictionary(p => p.Key, p => p.Value);
            newAssets["images/" + name + ".png"] = File.ReadAllBytes(open.FileName);
            var entries = newAssets.Keys.Select(entry => new ProjectAsset { Entry = entry, File = Path.GetFileNameWithoutExtension(document.FilePath) + ".assets/" + entry }).ToArray();
            void Apply()
            {
                foreach (var asset in entries)
                {
                    document.Project.Assets.Add(asset);
                    document.Assets[asset.Entry] = newAssets[asset.Entry];
                }
                layer.Tilemap = imported.Tilemap;
                layer.Cells = Enumerable.Repeat(-1, size.Width * size.Height).ToArray();
                layer.TerrainCells = [];
                RebuildImages();
                canvas.ClipboardStamp = imported.Stamp;
            }
            void Undo()
            {
                foreach (var asset in entries)
                {
                    document.Project.Assets.Remove(asset);
                    document.Assets.Remove(asset.Entry);
                }
                layer.Tilemap = oldName;
                layer.Cells = before.Cells;
                layer.TerrainCells = before.TerrainCells;
                RebuildImages();
            }
            document.Edit("Import PNG tilesheet", Undo, Apply);
            canvas.Tile = 0;
            state.Text = "Imported indexed art. Paint tiles or paste the sheet (Ctrl+V); set collision in the resource editor.";
        });
    }
    private void AddScript()
    {
        if (document == null)
            return;
        using var form = new TextAssetForm("New Lua script", "function Think()\n    -- Runs once per simulation frame while this logic_script is enabled.\nend\n");
        if (form.ShowDialog(this) != DialogResult.OK)
            return;
        Safe(() =>
        {
            string id = "script_" + Guid.NewGuid().ToString("N"), entry = "scripts/" + id + ".lua", index = "scripts/scripts.json";
            byte[]? beforeIndex = document.Assets.GetValueOrDefault(index);
            var definitions = beforeIndex == null ? new JsonArray() : JsonNode.Parse(Encoding.UTF8.GetString(beforeIndex).TrimStart('\uFEFF'))!.AsArray();
            definitions.Add(new JsonObject { ["id"] = id, ["language"] = "lua", ["file"] = entry });
            byte[] nextIndex = Encoding.UTF8.GetBytes(definitions.ToJsonString(LevelProject.JsonOptions)), source = Encoding.UTF8.GetBytes(form.SourceText);
            var sourceAsset = new ProjectAsset { Entry = entry, File = Path.GetFileNameWithoutExtension(document.FilePath) + ".assets/" + entry };
            var indexAsset = new ProjectAsset { Entry = index, File = Path.GetFileNameWithoutExtension(document.FilePath) + ".assets/" + index };
            document.Edit("Add Lua script", () => { document.Project.Assets.Remove(sourceAsset); document.Assets.Remove(entry); if (beforeIndex == null) { document.Project.Assets.Remove(indexAsset); document.Assets.Remove(index); } else document.Assets[index] = beforeIndex; },
                () => { document.Project.Assets.Add(sourceAsset); document.Assets[entry] = source; if (beforeIndex == null) document.Project.Assets.Add(indexAsset); document.Assets[index] = nextIndex; });
            state.Text = "Added " + id + ". Place a logic_script entity to run it.";
        });
    }
    private void EditAsset()
    {
        if (document == null || assetList.SelectedItem is not string entry)
            return;
        byte[] before = document.Assets[entry];
        if (!entry.EndsWith(".json", StringComparison.OrdinalIgnoreCase) && !entry.EndsWith(".lua", StringComparison.OrdinalIgnoreCase))
        {
            state.Text = "Binary asset: " + entry;
            return;
        }
        string raw = Encoding.UTF8.GetString(before).TrimStart('\uFEFF');
        string text = raw;
        if (entry.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            try { text = JsonNode.Parse(raw)!.ToJsonString(LevelProject.JsonOptions); }
            catch (System.Text.Json.JsonException) { /* Show malformed JSON as text so it can be repaired. */ }
        using var form = new TextAssetForm(entry, text, value => { if (entry.EndsWith(".json", StringComparison.OrdinalIgnoreCase)) JsonNode.Parse(value); });
        if (form.ShowDialog(this) == DialogResult.OK)
            Safe(() =>
        {
            byte[] next = Encoding.UTF8.GetBytes(form.SourceText);
            var proposed = new Dictionary<string, byte[]>(document.Assets) { [entry] = next };
            // Editing is incremental; unrelated runtime errors are reported in Output, not used to veto this asset repair.
            document.Edit("Edit " + entry, () => { document.Assets[entry] = before; RebuildImages(); }, () => { document.Assets[entry] = next; RebuildImages(); });
        });
    }
    private void RebuildImages()
    {
        if (document == null)
            return;
        var next = new MapImages(document, ReportDiagnostic);
        images?.Dispose();
        images = next;
        canvas.Images = images;
        LayerChanged(this, EventArgs.Empty);
    }
}
