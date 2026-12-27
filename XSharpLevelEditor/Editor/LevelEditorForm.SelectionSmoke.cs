using System.Reflection;
using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private static void RunTileSelectionSmoke(LevelEditorForm form)
    {
        static void Need(bool ok, string message) { if (!ok) throw new InvalidOperationException(message); }
        var canvas = form.canvas;
        var document = form.document!;
        var layer = canvas.Layer!;
        int width = document.Size(layer).Width;
        void Mouse(string method, int x, int y)
        {
            int px = (int)(canvas.Offset.X + x * canvas.Zoom), py = (int)(canvas.Offset.Y + y * canvas.Zoom);
            typeof(MapCanvas).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic)!
                .Invoke(canvas, [new MouseEventArgs(MouseButtons.Left, 1, px, py, 0)]);
        }
        void Click(int x, int y) { Mouse("OnMouseDown", x, y); Mouse("OnMouseUp", x, y); }
        void Drag(int x, int y, int toX, int toY)
        {
            Mouse("OnMouseDown", x, y); Mouse("OnMouseMove", toX, toY); Mouse("OnMouseUp", toX, toY);
        }
        void Escape() => typeof(MapCanvas).GetMethod("ProcessCmdKey", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(canvas, [new Message(), Keys.Escape]);
        var targets = form.tools.Items["selectionTargetButton"] as ToolStripDropDownButton
            ?? throw new InvalidOperationException("No selection target on the toolbar.");
        ToolStripMenuItem Target(string text) => targets.DropDownItems.OfType<ToolStripMenuItem>().Single(item => item.Text == text);
        void Choose(string text)
        {
            Target(text).PerformClick();
            Need(canvas.Tool == MapTool.Select && form.toolSelect.Checked && targets.Text == text && Target(text).Checked &&
                targets.DropDownItems.OfType<ToolStripMenuItem>().Count(item => item.Checked) == 1, "Selection target and toolbar disagree.");
        }
        Need(Target("Automatic").Checked, "Automatic selection must remain the default.");
        canvas.ViewAt(0, 0);
        var actor = new ProjectEntity { ClassName = "func_breakable", X = 64, Y = 64 };
        document.AddEntity(actor);
        var trigger = new ProjectEntity
        {
            ClassName = "trigger_camera_lock", X = 192, Y = 16,
            Properties = new() { ["boundingBox"] = LevelSettingsEditor.Box(new(192, 16, 64, 64)) }
        };
        document.AddEntity(trigger);
        document.Paint(layer.Name, 4, 4, 2); document.Paint(layer.Name, 5, 4, 3);
        document.Paint(layer.Name, 8, 4, 1);
        var before = layer.Cells.ToArray();
        form.SelectEntity(actor.Id);
        Choose("Tiles only");
        Mouse("OnMouseDown", 64, 64);
        Need(canvas.SelectedEntity == null && canvas.Selection == new Rectangle(4, 4, 1, 1), "First click over an entity missed the underlying cell.");
        Mouse("OnMouseUp", 64, 64);
        form.SelectEntity(actor.Id); // A list selection can expose an entity resize handle.
        Drag(55, 55, 24, 24);
        Need(canvas.Selection == new Rectangle(1, 1, 3, 3) && form.Selected == null, "Reverse tile selection hit an entity handle.");
        Mouse("OnMouseDown", 200, 24); Mouse("OnMouseUp", 239, 55);
        Need(canvas.Selection == new Rectangle(12, 1, 3, 3) && form.Selected == null,
            "A trigger intercepted the region or the mouse-up endpoint was lost.");
        Drag(64, 64, 95, 79);
        var source = new Rectangle(4, 4, 2, 1);
        Need(canvas.Selection == source && before.SequenceEqual(layer.Cells), "Selecting through an entity modified the layer.");
        form.DispatchCanvasShortcut(Keys.Control | Keys.C, true);
        var copied = canvas.ClipboardStamp;
        Need(copied is { Width: 2, Height: 1 } && copied.Cells.SequenceEqual(new[] { 2, 3 }), "Tile-only copy lost the first or last cell.");
        var errors = new List<Exception>();
        canvas.EditError -= form.ShowError;
        canvas.EditError += errors.Add;
        layer.Locked = true;
        form.cutItem.PerformClick();
        Need(errors.Count == 1 && ReferenceEquals(copied, canvas.ClipboardStamp) && before.SequenceEqual(layer.Cells),
            "Locked cut overwrote the clipboard or layer.");
        form.pasteItem.PerformClick();
        Need(errors.Count == 2 && canvas.Selection == source && before.SequenceEqual(layer.Cells),
            "Locked paste changed the region or layer.");
        layer.Locked = false;
        form.DispatchCanvasShortcut(Keys.Control | Keys.X, true);
        Need(layer.Cells[4 * width + 4] == -1 && layer.Cells[4 * width + 5] == -1, "Tile-only cut did not clear the whole region.");
        document.Undo();
        Need(before.SequenceEqual(layer.Cells), "Tile-only cut was not one undo step.");
        document.Paint(layer.Name, 8, 4, 2);
        Mouse("OnMouseDown", 64, 64); Mouse("OnMouseMove", 96, 64);
        form.DispatchCanvasShortcut(Keys.Control | Keys.Z, true);
        Mouse("OnMouseUp", 96, 64);
        Need(before.SequenceEqual(layer.Cells) && canvas.Selection == source, "A drag committed stale cells after undo.");
        Drag(64, 64, 80, 64);
        Need(canvas.Selection == new Rectangle(5, 4, 2, 1) && layer.Cells[4 * width + 4] == -1 && layer.Cells[4 * width + 6] == 3,
            "Dragging from an entity moved the wrong cells.");
        document.Undo();
        Mouse("OnMouseMove", 128, 64);
        form.DispatchCanvasShortcut(Keys.Control | Keys.V, true);
        Drag(128, 64, 64, 64);
        Need(canvas.Selection == source && layer.Cells[4 * width + 8] == 1, "Moving pasted tiles lost their underlay.");
        document.Undo();
        Need(canvas.Selection == new Rectangle(8, 4, 2, 1), "Undo left the clipboard selection over unrelated tiles.");
        document.Undo();
        Need(canvas.Selection.IsEmpty && before.SequenceEqual(layer.Cells), "Undoing paste retained a destructive stale selection.");
        form.toolSelect.PerformClick();
        Click(64, 64);
        Mouse("OnMouseDown", 144, 96); Mouse("OnMouseMove", 176, 128); Escape(); Mouse("OnMouseUp", 176, 128);
        Need(canvas.Selection == new Rectangle(4, 4, 1, 1), "Cancelling a new rectangle lost the previous selection.");
        Drag(-8, 8, 24, 24);
        Need(canvas.Selection == new Rectangle(0, 0, 2, 2), "Selection was not clipped to the layer.");
        Escape();
        Need(canvas.Selection.IsEmpty && before.SequenceEqual(layer.Cells), "Idle Escape did not clear just the selection.");
        Click(-1, 8);
        Need(canvas.Selection.IsEmpty, "A zero-width rectangle touching the layer edge was actionable.");
        form.OpenSettings(true);
        int checkpointCount = document.Project.Checkpoints.Count;
        Click(64, 64);
        form.DispatchCanvasShortcut(Keys.Delete, true);
        Need(document.Project.Checkpoints.Count == checkpointCount && layer.Cells[4 * width + 4] == -1,
            "Tile selection Delete affected the active settings instead.");
        document.Undo();
        Choose("Entities only");
        Drag(160, 144, 192, 160);
        Need(canvas.Selection.IsEmpty && form.Selected == null, "Empty entity-only drag selected tiles.");
        Click(64, 64);
        Need(form.Selected?.Id == actor.Id && canvas.Selection.IsEmpty, "Entity-only selection missed a visible entity.");
        Choose("Automatic");
        Click(64, 64);
        Need(form.Selected?.Id == actor.Id, "Automatic selection lost entity precedence.");
        canvas.ShowEntities = false;
        Click(64, 64);
        Need(canvas.Selection == new Rectangle(4, 4, 1, 1) && form.Selected == null, "A hidden entity blocked automatic tile selection.");
        canvas.ShowEntities = true;
        Click(160, 144);
        var savedActor = document.Project.Entities.Single(e => e.Id == actor.Id);
        Need(canvas.Selection == new Rectangle(10, 9, 1, 1) && form.Selected == null && savedActor.X == 64 && savedActor.Y == 64 &&
            !savedActor.Properties.ContainsKey("Bounds") && before.SequenceEqual(layer.Cells) && errors.Count == 2,
            "Selection changed an entity or failed to restore automatic tile fallback.");
    }
}
