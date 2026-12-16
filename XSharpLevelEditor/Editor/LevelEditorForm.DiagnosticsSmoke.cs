using System.Text.Json.Nodes;
using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    internal static string RunProjectLoadSmoke(string path)
    {
        string temporary = Path.Combine(Path.GetTempPath(), "xsharp-editor-load-history-" + Guid.NewGuid().ToString("N") + ".json");
        using var form = new LevelEditorForm(null, new RecentProjectStore(temporary));
        try
        {
            form.catalog = EditorCatalog.Load(); form.LoadProject(path);
            form.canvas.PreviewCamera = true;
            form.canvas.ResetPreview();
            form.images!.AdvanceAnimation(form.canvas.Preview, form.canvas.Surface, 60);
            using var frame = new Bitmap(form.Width, form.Height); form.DrawToBitmap(frame, new Rectangle(Point.Empty, frame.Size));
            return System.Text.Json.JsonSerializer.Serialize(new { Project = form.document!.Project.Name, Layers = form.document.Project.Layers.Count,
                Entities = form.document.Project.Entities.Count, Diagnostics = form.reportedDiagnostics.ToArray() }, LevelProject.JsonOptions);
        }
        finally { File.Delete(temporary); }
    }
    private static void RunDiagnosticsSmoke(string root)
    {
        void Need(bool condition, string message) { if (!condition) throw new InvalidOperationException(message); }
        string path = Path.Combine(root, "Diagnostics.xproject"); ProjectTemplate.Create(path);
        var project = ProjectStorage.Load(path);
        var bad = new ProjectEntity { ClassName = "trigger_change_dynamic_property", X = 80, Y = 112,
            Properties = new() { ["prop"] = "unknown_property", ["orientation"] = "vertical", ["forward"] = 1, ["backward"] = 0 } };
        var second = new ProjectEntity { ClassName = "logic_timer", Properties = new() { ["Interval"] = "not an integer" } };
        var timer = new ProjectEntity { ClassName = "logic_timer" };
        project.Entities.AddRange([bad, second, timer]); ProjectStorage.Save(project, path);
        using var form = new LevelEditorForm(null, new RecentProjectStore(Path.Combine(root, "diagnostics-history.json")));
        form.catalog = EditorCatalog.Load(); form.LoadProject(path);
        Need(form.document!.Project.Entities.Count == 3 && form.reportedDiagnostics.Count(d => d.Severity == DiagnosticSeverity.Error) >= 2, "Invalid entity data blocked loading or lost independent diagnostics.");
        Need(form.outputTabs.Parent == form.editorViewSplit.Panel2 && form.viewportTabs.Parent == form.editorViewSplit.Panel1, "Output panel is not below the map.");
        int count = form.diagnosticGrid.Rows.Count; form.InspectProject(); Need(form.diagnosticGrid.Rows.Count == count, "Repeated validation floods duplicate diagnostics.");
        int row = form.diagnosticGrid.Rows.Cast<DataGridViewRow>().ToList().FindIndex(r => (r.Tag as ProjectDiagnostic)?.EntityId == bad.Id);
        Need(row >= 0, "Entity diagnostic has no authored ID."); form.DiagnosticSelected(form.diagnosticGrid, new DataGridViewCellEventArgs(0, row));
        Need(form.canvas.SelectedEntity == bad.Id, "Double-clicking a diagnostic did not select its entity.");
        var triggerView = new EntityInspector(form.document, bad.Id, form.Definition(bad)?.Schema);
        var triggerProperties = triggerView.GetProperties();
        Need(triggerProperties["prop"] != null && triggerProperties["Property"] == null, "Native prop alias appears twice in the inspector.");
        triggerProperties["prop"]!.SetValue(triggerView, XSharp.Engine.Entities.Triggers.DynamicProperty.PALETTE);
        Need(triggerProperties["prop"]!.ShouldSerializeValue(triggerView), "Semantic dynamic property override is not bold.");
        form.document.Undo();
        var inspector = new EntityInspector(form.document, timer.Id, form.Definition(timer)?.Schema); var fields = inspector.GetProperties();
        var interval = fields["Interval"]!; var enabled = fields["Enabled"]!;
        Need(interval.GetValue(inspector)?.ToString() == "0" && (bool)enabled.GetValue(inspector)! && !enabled.ShouldSerializeValue(inspector), "Real constructor defaults are hidden or falsely marked modified.");
        interval.SetValue(inspector, "17"); Need(interval.ShouldSerializeValue(inspector), "Nondefault value is not bold.");
        interval.SetValue(inspector, "0"); Need(!interval.ShouldSerializeValue(inspector), "Explicit default is incorrectly bold.");
        enabled.SetValue(inspector, false); Need(enabled.ShouldSerializeValue(inspector), "Changed Boolean is not bold.");
        enabled.ResetValue(inspector); Need((bool)enabled.GetValue(inspector)! && !enabled.ShouldSerializeValue(inspector), "Reset did not restore the visible constructor default.");
        form.document.Save(); var saved = ProjectStorage.Load(path);
        Need(saved.Entities.Single(e => e.Id == bad.Id).Properties["prop"]!.ToString() == "unknown_property", "Tolerant loading silently removed invalid authored data.");
        Need(ProjectDiagnostics.Inspect(form.document).Any(d => d.EntityId == second.Id), "Invalid integer was not identified.");
        // A missing foreground resource must not remove the working background or its cells.
        saved.Layers[0].Tilemap = "MissingTilemap"; ProjectStorage.Save(saved, path);
        form.LoadProject(path);
        Need(form.images!.Preview("ForegroundTilemap").Count > 0 && form.images.Preview("MissingTilemap").Count == 0, "Missing foreground prevented the available background atlas from loading.");
        using var bitmap = new Bitmap(form.Width, form.Height); form.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
        form.document!.Save();
    }
}
