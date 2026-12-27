using System.Reflection;
using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private static void RunSelectionEdgeSmoke(LevelEditorForm form, Guid front, Guid middle, Guid back, Guid trigger)
    {
        static void Need(bool ok, string message) { if (!ok) throw new InvalidOperationException(message); }
        var canvas = form.canvas;
        var document = form.document!;
        var layer = canvas.Layer!;
        const BindingFlags flags = BindingFlags.NonPublic | BindingFlags.Instance;
        Point Screen(double x, double y) => new((int)System.Math.Round(canvas.Offset.X + x * canvas.Zoom),
            (int)System.Math.Round(canvas.Offset.Y + y * canvas.Zoom));
        void Mouse(string method, Point at) => typeof(MapCanvas).GetMethod(method, flags)!
            .Invoke(canvas, [new MouseEventArgs(MouseButtons.Left, 1, at.X, at.Y, 0)]);
        void Click(Point at) { Mouse("OnMouseDown", at); Mouse("OnMouseUp", at); }
        void Drag(Point from, Point to)
        {
            Mouse("OnMouseDown", from); Mouse("OnMouseMove", to); Mouse("OnMouseUp", to);
        }
        bool Key(Keys key) => (bool)typeof(MapCanvas).GetMethod("ProcessCmdKey", flags)!
            .Invoke(canvas, [new Message(), key])!;
        bool Cue(string text) => form.state.Text.Contains(text, StringComparison.OrdinalIgnoreCase);

        // Use a non-integral scale and a fractional scroll offset for the same three markers.
        form.ChooseSelectionTarget(SelectionTarget.Automatic);
        canvas.ZoomAt(Point.Empty, 1.25f / canvas.Zoom);
        canvas.ViewAt(89.75, 95.5);
        var center = Screen(128, 128);
        Click(center);
        Need(form.Selected?.Id == front && Cue("Automatic") && Cue("1/3") && Cue("PgDn"), "Missing overlap position or key hint.");
        Need(Key(Keys.PageDown) && form.Selected?.Id == middle && Cue("2/3"), "PgDn did not advance the overlap selection.");
        Need(Key(Keys.PageUp) && Key(Keys.PageUp) && form.Selected?.Id == back && Cue("3/3"), "PgUp did not wrap the overlap selection.");
        Click(center);
        Need(form.Selected?.Id == front && !document.Dirty, "Click and keyboard cycles diverged or edited the level.");
        canvas.ShowEntities = false;
        canvas.ShowEntities = true;
        Key(Keys.PageDown);
        Need(form.Selected?.Id == front && !Cue("1/3"), "Toggling visibility kept an obsolete overlap stack.");
        Mouse("OnMouseDown", center);
        Mouse("OnMouseMove", new Point(center.X + 24, center.Y));
        canvas.ShowEntities = false;
        Mouse("OnMouseUp", new Point(center.X + 24, center.Y));
        canvas.ShowEntities = true;
        Need(!document.Dirty, "Hiding an entity committed its active drag.");
        form.ChooseSelectionTarget(SelectionTarget.Entities);
        Click(center);
        Need(Cue("Entities only") && Key(Keys.PageDown) && form.Selected?.Id == middle, "Entity-only keyboard cycling failed.");
        document.RemoveEntity(back);
        Key(Keys.PageDown);
        Need(form.Selected?.Id == middle && !Cue("2/3"), "A removed overlap was selected from stale history.");
        document.Undo();

        // Two pixels of pointer jitter already exceed a half grid step at this zoom.
        canvas.ZoomAt(Point.Empty, 0.375f / canvas.Zoom);
        canvas.ViewAt(32, 32);
        center = Screen(128, 128);
        Click(center);
        Drag(center, new Point(center.X + 2, center.Y));
        Need(form.Selected?.Id == middle && !document.Dirty, "A click inside the overlap tolerance moved a snapped marker.");
        Drag(center, new Point(center.X + 5, center.Y - 4));
        Need(form.Selected is { X: 144, Y: 120 } && form.Selected.Id == middle, "A zoomed drag snapped the wrong entity or delta.");
        document.Undo();
        Need(!document.Dirty, "A zoomed drag was not one undoable change.");
        Click(center);
        Mouse("OnMouseDown", center);
        Mouse("OnMouseUp", new Point(center.X + 5, center.Y - 4));
        Need(form.Selected is { X: 144, Y: 120 } && form.Selected.Id == front,
            "The release endpoint was lost when no intermediate mouse movement arrived.");
        document.Undo();

        form.ChooseSelectionTarget(SelectionTarget.Automatic);
        canvas.ZoomAt(Point.Empty, 1.25f / canvas.Zoom);
        canvas.ViewAt(360.25, 100);
        form.SelectEntity(trigger);
        canvas.TriggerBounds = false;
        Drag(Screen(417, 145), Screen(441, 169));
        Need(form.Selected == null && canvas.Selection == new Rectangle(26, 9, 2, 2) && !document.Dirty,
            "A hidden trigger handle captured the tile gesture.");
        Click(Screen(384.25, 112));
        Need(form.Selected?.Id == trigger, "A trigger with hidden bounds lost its visible point icon.");
        canvas.TriggerBounds = true;

        canvas.ViewAt(89.75, 95.5);
        form.ChooseSelectionTarget(SelectionTarget.Tiles);
        var errors = new List<Exception>();
        canvas.EditError -= form.ShowError;
        canvas.EditError += errors.Add;
        Drag(Screen(130, 130), Screen(101, 101));
        Need(Cue("Tiles only") && canvas.Selection == new Rectangle(6, 6, 3, 3) && form.Selected == null,
            "Scrolled reverse tile selection picked a marker or lost an endpoint.");
        layer.Locked = true;
        Drag(Screen(130, 130), Screen(148, 148));
        canvas.Copy();
        Need(canvas.ClipboardStamp is { Width: 2, Height: 2 } && Cue("locked") && !document.Dirty && errors.Count == 0,
            "A locked layer could not be reselected and copied without moving tiles.");
        layer.Locked = false;
        var clipboard = new TileStamp(1, 1, [3]);
        canvas.ClipboardStamp = clipboard;
        void Unavailable()
        {
            Click(Screen(128, 128));
            canvas.Copy(); canvas.Cut(); canvas.Paste(); canvas.EraseSelection();
            Need(canvas.Selection.IsEmpty && ReferenceEquals(canvas.ClipboardStamp, clipboard) && form.Selected == null &&
                !document.Dirty && canvas.Tool == MapTool.Select, "An unavailable tile layer accepted a selection or clipboard edit.");
        }
        layer.Visible = false;
        Unavailable();
        layer.Visible = true;
        layer.Opacity = 0;
        Unavailable();
        layer.Opacity = 1;
        layer.UpLayerVisible = layer.DownLayerVisible = false;
        Unavailable();
        layer.DownLayerVisible = true;
        Click(Screen(130, 130));
        Need(canvas.Selection == new Rectangle(8, 8, 1, 1), "One visible priority plane was not selectable.");
        layer.UpLayerVisible = true;
        // Template map 1 contains opaque lower-plane tiles only. The drag preview
        // must respect the same visibility and opacity as the stationary grid.
        canvas.ViewAt(0, 0);
        int originalTile = layer.Cells[0];
        layer.Cells[0] = 1;
        layer.DownLayerVisible = false;
        Click(Screen(8, 8));
        Mouse("OnMouseDown", Screen(8, 8));
        Mouse("OnMouseMove", Screen(24, 8));
        byte PreviewAlpha()
        {
            using var pixels = new Bitmap(32, 16);
            using (var g = System.Drawing.Graphics.FromImage(pixels))
                typeof(MapCanvas).GetMethod("DrawTileMove", flags)!.Invoke(canvas,
                    [new ViewportGraphics(g), Point.Empty, new Point(31, 15)]);
            return pixels.GetPixel(24, 8).A;
        }
        Need(PreviewAlpha() == 0, "Dragging revealed the hidden lower plane.");
        layer.DownLayerVisible = true;
        layer.Opacity = 0.5f;
        Need(PreviewAlpha() is 127 or 128, "Dragging ignored layer opacity.");
        Key(Keys.Escape);
        Mouse("OnMouseUp", Screen(24, 8));
        layer.Opacity = 1;
        layer.Cells[0] = originalTile;
        canvas.SwitchLayer(LevelProject.Clone(layer));
        Unavailable(); // A detached layer can have the same name as the actual target.
        canvas.SwitchLayer(document.Project.Layers.Single(l => l.Name == "BackgroundLayout"));
        form.ChooseSelectionTarget(SelectionTarget.Entities);
        Click(Screen(128, 128));
        Key(Keys.PageDown);
        Need(form.Selected == null && canvas.Selection.IsEmpty && !document.Dirty, "Foreground overlaps leaked into the background view.");
        canvas.SwitchLayer(layer);
        canvas.EditError -= errors.Add;
        canvas.EditError += form.ShowError;
    }
}
