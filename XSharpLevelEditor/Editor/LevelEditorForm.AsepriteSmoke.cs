using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    internal static void RunAsepritePlacementSmoke(string root, string source)
    {
        static void Need(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }

        string project = Path.Combine(root, "Placement.xproject");
        ProjectTemplate.Create(project, "Placement", 64, 32);
        using var editor = new LevelEditorForm(null, new RecentProjectStore(Path.Combine(root, "recent.json")),
            new WindowStateStore(Path.Combine(root, "window.json")));
        editor.catalog = EditorCatalog.Load();
        editor.LoadProject(project);
        var document = editor.document!;
        int count = document.Assets.Count;
        var canvas = editor.canvas;
        canvas.Dock = DockStyle.None;
        canvas.ClientSize = new Size(323, 163);
        canvas.ZoomAt(Point.Empty, 2.5f / canvas.Zoom);
        // Rounding both viewport edges to pixels before snapping would move X left by one grid step.
        canvas.CenterAt(168, 99);
        editor.ChooseSelectionTarget(SelectionTarget.Tiles, focusCanvas: false);
        editor.entitiesItem.Checked = false;
        editor.tabs.SelectedTab = editor.assetsTab;

        using var dialog = editor.CreateAsepriteDialog();
        dialog.PlaceForSmoke(source, Path.Combine(root, "Beacon.xanim"), "Return");
        editor.PresentAsepriteImport(dialog);
        var placed = document.Project.Entities.Single();
        Need(placed.Id == dialog.PlacedEntityId && placed.ClassName == "prop_sprite" && placed.X == 168 && placed.Y == 96,
            "The imported sprite missed the snapped viewport center.");
        Need(placed.Properties["AnimationAsset"]?.ToString() == "animations/Beacon.xanim" &&
            placed.Properties["AnimationTag"]?.ToString() == "Return", "The chosen tag or package entry was lost.");
        Need(editor.Selected?.Id == placed.Id && canvas.ShowEntities && canvas.SelectionTarget != SelectionTarget.Tiles &&
            editor.tabs.SelectedTab == editor.entitiesTab && editor.propertyTabs.SelectedTab == editor.propertiesTab,
            "Placement did not reveal and select the new sprite.");
        Need(document.Dirty && document.Assets.Count == count + 2, "Sprite placement missed one of the exported files.");

        document.Undo();
        editor.RefreshDocument();
        Need(!document.Dirty && editor.Selected == null && document.Project.Entities.Count == 0 &&
            document.Assets.Count == count && document.Project.Assets.Count == count &&
            File.Exists(dialog.Result!.ManifestPath) && File.Exists(dialog.Result.SheetPath),
            "One undo must remove the sprite and both references while preserving the two exports.");
        document.Redo();
        document.Save();
        var reopened = MapDocument.Open(project);
        var saved = reopened.Project.Entities.Single();
        Need(saved.Id == placed.Id && saved.Properties["AnimationTag"]?.ToString() == "Return" &&
            SpriteAnimationLibrary.Resolve(reopened, saved) is { Entry: "animations/Beacon.xanim", Tag: "Return", ImageEntry: "animations/Beacon.png" },
            "Redo, save and reopen did not preserve the sprite and animation.");

        editor.layers.SelectedItem = "BackgroundLayout";
        Need(canvas.IsBackground, "Could not test import from the background viewport.");
        canvas.CenterAt(-1024, 2048);
        using var outside = editor.CreateAsepriteDialog();
        outside.PlaceForSmoke(source, Path.Combine(root, "Outside.xanim"), null);
        editor.PresentAsepriteImport(outside);
        Need(!canvas.IsBackground && editor.Selected is { X: 0, Y: 504 } && editor.Selected.Id == outside.PlacedEntityId &&
            editor.AsepriteVisibleMap().Contains(0, 504), "A clamped sprite was hidden after returning to the foreground.");
        document.Undo();
        Need(!document.Dirty && document.Project.Entities.Single().Id == placed.Id && document.Assets.Count == count + 2,
            "Undoing a second import must preserve the original sprite and pair.");
    }
}
