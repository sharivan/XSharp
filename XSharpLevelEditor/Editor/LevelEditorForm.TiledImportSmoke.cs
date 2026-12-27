using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private static void RunTiledImportSmoke(string root, IReadOnlyList<CatalogItem> catalog)
    {
        static void Need(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }

        // Pump the same STA continuation as the modal Import button without opening a window.
        static bool Submit(TiledMapImportForm dialog)
        {
            var task = dialog.TryImportAsync();
            if (!task.IsCompleted)
                Need(dialog.AcceptButton is Button { Enabled: false } && dialog.CancelButton is Button { Enabled: false },
                    "Import or Cancel remained active while the converter was writing.");
            var timeout = System.Diagnostics.Stopwatch.StartNew();
            while (!task.IsCompleted && timeout.Elapsed.TotalSeconds < 30)
            {
                Application.DoEvents();
                Thread.Sleep(5);
            }
            if (!task.IsCompleted) throw new TimeoutException("The Tiled import did not finish.");
            return task.GetAwaiter().GetResult();
        }

        using (var designer = new TiledMapImportForm())
            Need(designer.Controls.Count != 0 && designer.Game == "X1", "Tiled dialog startup or default target game failed.");

        string folder = Path.Combine(root, "Tiled import");
        Directory.CreateDirectory(folder);
        string previous = Path.Combine(folder, "Open.xproject");
        string map = Path.Combine(folder, "Test map.tmj");
        string destination = Path.ChangeExtension(map, LevelProject.Extension);
        string assets = Path.ChangeExtension(destination, ".assets");
        ProjectTemplate.Create(previous);
        byte[] original = File.ReadAllBytes(previous);
        var recent = new RecentProjectStore(Path.Combine(folder, "recent.json"));
        using var form = new LevelEditorForm(null, recent, new WindowStateStore(Path.Combine(folder, "window.json")));
        form.catalog = catalog;
        form.LoadProject(previous);
        Need(form.fileMenu.DropDownItems.Contains(form.importTiledMapItem), "File does not offer Tiled import.");
        var dirty = form.document!;
        dirty.AddEntity(new ProjectEntity { ClassName = "logic_timer" });

        const string source = """
            {
              "type":"map", "orientation":"orthogonal", "width":2, "height":1,
              "tilewidth":16, "tileheight":16, "backgroundcolor":"#112233",
              "layers":[
                {"name":"Background","type":"tilelayer","width":2,"height":1,"visible":false,"data":[0,0]},
                {"name":"Clouds","type":"tilelayer","width":2,"height":1,"data":[0,0]},
                {"name":"Foreground","type":"tilelayer","width":2,"height":1,"data":[0,0]}
              ],
              "tilesets":[]
            }
            """;
        File.WriteAllText(map, source);
        int prompts = 0;
        bool proceed = false;
        using var dialog = new TiledMapImportForm("X3", _ => { prompts++; return proceed; }, form.ImportTiledMapAsync);
        dialog.MapPath = map;
        Need(dialog.ProjectPath == destination && dialog.Game == "X3", "Tiled project name or target game defaults were lost.");
        dialog.ProjectPath = Path.GetFileNameWithoutExtension(map);
        Need(!Submit(dialog) && prompts == 1 && dialog.ProjectPath == destination && !Path.Exists(destination) && !Path.Exists(assets),
            "A relative destination was resolved outside the map folder or canceling created a project.");

        proceed = true;
        dialog.ProjectPath = previous;
        Need(!Submit(dialog) && prompts == 1 && File.ReadAllBytes(previous).SequenceEqual(original),
            "Import attempted to overwrite an existing project.");
        dialog.ProjectPath = Path.Combine(folder, "Taken.xproject");
        string reserved = Path.Combine(folder, "Taken.assets");
        Directory.CreateDirectory(reserved);
        Need(!Submit(dialog) && prompts == 1 && !Path.Exists(dialog.ProjectPath) && !Directory.EnumerateFileSystemEntries(reserved).Any(),
            "Import reused an existing asset directory.");

        dialog.ProjectPath = destination;
        File.WriteAllText(map, "{");
        Need(!Submit(dialog) && prompts == 2 && !Path.Exists(destination) && !Path.Exists(assets),
            "Malformed Tiled input left a partial project.");
        Need(form.document == dirty && dirty.Dirty && dirty.CanUndo && recent.Read().SequenceEqual(new[] { previous }),
            "Failed Tiled import replaced the open project, its undo history or recent projects.");
        Need(form.reportedDiagnostics.Any(d => d.Source == map && d.Severity == DiagnosticSeverity.Error),
            "Tiled conversion failure was missing from Output.");

        File.WriteAllText(map, source);
        Need(Submit(dialog) && prompts == 3 && dialog.DialogResult == DialogResult.OK,
            "Corrected Tiled input could not be retried. " + string.Join(" ", form.reportedDiagnostics.Where(d => d.Source == map).Select(d => d.Message)));
        var imported = form.document!;
        Need(imported != dirty && imported.FilePath == destination && !imported.Dirty && !imported.CanUndo
            && form.canvas.Document == imported && imported.Project.Metadata["game"]?.ToString() == "X3",
            "Imported Tiled project did not replace the editor and canvas with clean history.");
        Need(imported.Project.Width == 2 && imported.Project.Height == 1
            && imported.Project.Layers.Single(layer => layer.Name == "ForegroundLayout").Cells.SequenceEqual(new[] { -1, -1 }),
            "The Tiled test map did not preserve its dimensions or empty cells.");
        Need(imported.Project.Layers[0].Name == "BackgroundLayout" && form.canvas.Layer?.Name == "ForegroundLayout"
            && form.viewportTabs.SelectedTab == form.foregroundView && !form.canvas.IsBackground,
            "Tiled layer order changed or the editor opened on the hidden background instead of the gameplay layer.");
        Need(form.canvas.BackgroundForPreview() == imported.Project.Layers[0],
            "A hidden background base suppressed a visible Tiled background grid in Preview.");
        Need(MapDocument.Open(destination).Project.Metadata["game"]?.ToString() == "X3"
            && File.ReadAllText(map) == source && File.ReadAllBytes(previous).SequenceEqual(original),
            "Tiled import failed to persist the game or modified an input file.");
        Need(recent.Read().SequenceEqual(new[] { destination, previous }) && (string?)form.recentProjectsMenu.DropDownItems[0].Tag == destination,
            "Tiled import did not register the new source project in the recent list.");
        Need(form.reportedDiagnostics.Any(d => d.Source == map && d.Severity == DiagnosticSeverity.Warning)
            && !form.reportedDiagnostics.Any(d => d.Source == map && d.Severity == DiagnosticSeverity.Error),
            "Tiled map warnings were lost or a failed attempt leaked into the new project's Output.");
        var clouds = imported.Project.Layers.Single(layer => layer.Name == "Clouds");
        imported.Edit("Hide clouds", () => clouds.Visible = true, () => clouds.Visible = false);
        Need(form.canvas.BackgroundForPreview() == null, "Preview kept an entirely hidden Tiled background.");
        imported.Undo();
        form.LoadProject(destination);
        Need(form.canvas.Layer?.Name == "ForegroundLayout" && form.canvas.BackgroundForPreview() != null,
            "Reopening a Tiled project lost its gameplay tab or its visible background grid.");
    }
}
