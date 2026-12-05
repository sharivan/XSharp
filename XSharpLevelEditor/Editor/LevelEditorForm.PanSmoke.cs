using System.Reflection;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private static void RunPanSmoke(LevelEditorForm form)
    {
        void Need(bool ok, string message) { if (!ok) throw new InvalidOperationException(message); }
        void CanvasEvent(string name, EventArgs args) => typeof(MapCanvas)
            .GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(form.canvas, [args]);
        void Space(bool down)
        {
            var args = new KeyEventArgs(Keys.Space);
            CanvasEvent(down ? "OnKeyDown" : "OnKeyUp", args);
            Need(args.Handled && args.SuppressKeyPress, "Canvas Space was not consumed by temporary pan.");
        }
        var buttons = form.tools.Items.OfType<ToolStripButton>().Where(b => b.Tag is MapTool).ToArray();
        Need(buttons[0].Tag is MapTool.Select && buttons[1].Tag is MapTool.Pan, "Pan is not immediately after Select.");
        var pan = buttons[1];
        Need((bool)typeof(MapCanvas).GetMethod("IsInputKey", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(form.canvas, [Keys.Space])!, "WinForms does not route Space to the canvas.");
        form.SelectTool(MapTool.Pencil);
        var cells = form.document!.Project.Layers.Select(l => l.Cells.ToArray()).ToArray();
        bool dirty = form.document.Dirty;
        Space(true); Space(true); Space(true); // OS key repeat must not toggle it off.
        Need(form.canvas.ActiveTool == MapTool.Pan && form.canvas.Tool == MapTool.Pencil && pan.Checked, "Temporary pan lost the selected tool or toolbar state.");
        Need(form.canvas.Cursor == Cursors.Hand, "Temporary Pan does not use a hand cursor.");
        var offset = form.canvas.Offset;
        CanvasEvent("OnMouseDown", new MouseEventArgs(MouseButtons.Left, 1, 50, 50, 0));
        CanvasEvent("OnMouseMove", new MouseEventArgs(MouseButtons.Left, 0, 80, 75, 0));
        Need(form.canvas.Offset == new PointF(offset.X + 30, offset.Y + 25), "Pan drag did not move the viewport.");
        Space(false);
        Need(form.canvas.Tool == MapTool.Pencil && form.canvas.ActiveTool == MapTool.Pencil && !pan.Checked && !form.canvas.Capture, "Space release did not restore the prior tool and release capture.");
        Need(form.canvas.Cursor == Cursors.Default, "Pan cursor remained after release.");
        Need(form.position.Text.EndsWith("Tool: Pencil", StringComparison.Ordinal), "Position status retained the temporary Pan tool after release.");
        CanvasEvent("OnMouseMove", new MouseEventArgs(MouseButtons.Left, 0, 100, 100, 0));
        CanvasEvent("OnMouseUp", new MouseEventArgs(MouseButtons.Left, 1, 100, 100, 0));
        Need(form.document.Dirty == dirty && form.document.Project.Layers.Select((l, i) => l.Cells.SequenceEqual(cells[i])).All(x => x), "Pan/release painted or dirtied the document.");

        pan.PerformClick();
        Need(form.canvas.Tool == MapTool.Pan && form.canvas.Cursor == Cursors.Hand && pan.Checked, "Pan button did not activate the hand cursor.");
        Space(true); Space(false);
        Need(form.canvas.ActiveTool == MapTool.Pan && pan.Checked, "Space release cleared an explicitly selected Pan tool.");
        form.SelectTool(MapTool.Select); Space(true);
        CanvasEvent("OnLostFocus", EventArgs.Empty);
        Need(form.canvas.ActiveTool == MapTool.Select && !pan.Checked, "Losing canvas focus left temporary Pan stuck.");
        Space(true);
        form.OnDeactivate(EventArgs.Empty);
        Need(form.canvas.ActiveTool == MapTool.Select && form.canvas.Cursor == Cursors.Default, "Deactivation left temporary Pan stuck.");
        // No form-wide Space hook: editable text controls keep their key event.
        var textSpace = new KeyEventArgs(Keys.Space);
        typeof(Control).GetMethod("OnKeyDown", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(form.catalogSearch, [textSpace]);
        Need(!textSpace.Handled && form.canvas.ActiveTool == MapTool.Select, "Text input was intercepted by temporary Pan.");
        form.SelectTool(MapTool.Pencil);
    }
}
