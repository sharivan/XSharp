using System.Reflection;
using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private static void RunPointerSmoke(LevelEditorForm form, Guid source)
    {
        static void Need(bool ok, string message) { if (!ok) throw new InvalidOperationException(message); }
        var canvas = form.canvas;
        var document = form.document!;
        var foreground = canvas.Layer!;
        var background = document.Project.Layers.Single(l => l.Name == "BackgroundLayout");
        int count = document.Project.Entities.Count;
        void Mouse(string method, MouseButtons button, Point at, int delta = 0) => typeof(MapCanvas)
            .GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(canvas, [new MouseEventArgs(button, 1, at.X, at.Y, delta)]);
        void Key(Keys keys) => Need(form.DispatchCanvasShortcut(keys, true), $"Map shortcut {keys} was not handled.");
        void DuplicateAt(Point expected)
        {
            form.SelectEntity(source);
            Key(Keys.Control | Keys.D);
            Need(form.Selected is { } copy && copy.Id != source && copy.X == expected.X && copy.Y == expected.Y &&
                document.Project.Entities.Count == count + 1, "Duplicate used a stale pointer or changed the source.");
            Key(Keys.Control | Keys.Z);
            Need(!document.Dirty && document.Project.Entities.Count == count, "Duplicating required more than one undo.");
        }
        void ProtectedSelection(string context)
        {
            form.SelectEntity(source); // The list can select a foreground entity while the canvas cannot pick it.
            Key(Keys.Control | Keys.D);
            Need(!document.Dirty && form.Selected?.Id == source, $"Duplicate reached an unavailable entity in {context}.");
            Key(Keys.Delete);
            Need(!document.Dirty && document.Project.Entities.Count == count && form.Selected?.Id == source,
                $"Delete reached an unavailable entity in {context}.");
        }

        form.ChooseSelectionTarget(SelectionTarget.Automatic);
        canvas.ZoomAt(Point.Empty, 1.25f / canvas.Zoom);
        canvas.ViewAt(0, 0);
        var marker = new Point(184, 184);
        var drag = new Point(214, 204);
        Mouse("OnMouseDown", MouseButtons.Left, marker);
        Mouse("OnMouseMove", MouseButtons.Left, drag);
        Key(Keys.Control | Keys.Z);
        Mouse("OnMouseUp", MouseButtons.Left, drag);
        Need(!document.Dirty && form.Selected?.Id == source, "Undo with an empty history committed an outstanding drag.");
        Mouse("OnMouseDown", MouseButtons.Left, marker);
        Mouse("OnMouseMove", MouseButtons.Left, drag);
        canvas.ViewAt(32.25, 48.5);
        Mouse("OnMouseUp", MouseButtons.Left, drag);
        Need(!document.Dirty, "Changing view committed a preview started under a different transform.");
        var start = new Point(104, 104);
        var end = new Point(194, 154);
        var offset = canvas.Offset;
        var anchor = canvas.World(start);
        Mouse("OnMouseDown", MouseButtons.Middle, start);
        Mouse("OnMouseMove", MouseButtons.Middle, new(158, 126));
        Need(form.canvasPosition == anchor, "Pan reported world coordinates from before the offset change.");
        Mouse("OnMouseUp", MouseButtons.Left, new(158, 126));
        Need(canvas.ActiveTool == MapTool.Pan, "An unrelated button release ended the middle-button pan.");
        Mouse("OnMouseUp", MouseButtons.Middle, end);
        Need(canvas.Offset == new PointF(offset.X + 90, offset.Y + 50) && canvas.World(end) == anchor &&
            form.canvasPosition == anchor && canvas.ActiveTool == MapTool.Select, "Pan missed a coalesced release endpoint.");
        DuplicateAt(anchor);

        // Zoom buttons use a fixed pivot that can differ from the last mouse location.
        canvas.ZoomAt(Point.Empty, 1.6f);
        DuplicateAt(canvas.World(end));
        canvas.CenterAt(256, 144);
        Need(form.canvasPosition == canvas.World(end), "Centering the view retained the old pointer coordinates.");
        var wheel = new Point(112, 136);
        Mouse("OnMouseWheel", MouseButtons.None, wheel, -120);
        Need(form.canvasPosition == canvas.World(wheel), "Wheel zoom used the previous pointer location.");
        canvas.ViewAt(96, 48);
        var world = canvas.World(wheel);
        void PasteUnderPointer(TileLayer layer)
        {
            var target = canvas.World(wheel);
            var region = new Rectangle(target.X / 16, target.Y / 16, 1, 1);
            var original = layer.Cells.ToArray();
            int index = region.Y * document.Size(layer).Width + region.X;
            int tile = original[index] == 3 ? 2 : 3;
            canvas.ClipboardStamp = new TileStamp(1, 1, [tile]);
            Key(Keys.Control | Keys.V);
            Need(canvas.Selection == region && layer.Cells[index] == tile && form.Selected == null,
                "Paste used the last drawing cell instead of the pointer in the current view.");
            Key(Keys.Control | Keys.Z);
            Need(!document.Dirty && canvas.Selection.IsEmpty && original.SequenceEqual(layer.Cells),
                "Undoing a reprojected paste retained a selection or changed its underlay.");
        }
        PasteUnderPointer(foreground);
        ProtectedSelection("Move");
        form.ChooseSelectionTarget(SelectionTarget.Tiles);
        ProtectedSelection("Tiles only");
        void Space(string method) => typeof(MapCanvas).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(canvas, [new KeyEventArgs(Keys.Space)]);
        Space("OnKeyDown");
        ProtectedSelection("temporary Pan over Tiles only");
        Space("OnKeyUp");
        form.ChooseSelectionTarget(SelectionTarget.Automatic);
        canvas.ShowEntities = false;
        ProtectedSelection("a hidden entity overlay");
        canvas.ShowEntities = true;
        canvas.SwitchLayer(background);
        Need(form.canvasPosition == canvas.World(wheel) && form.canvasPosition != world, "Layer switch retained a stale pointer.");
        ProtectedSelection("a background view");
        var savedForeground = foreground.Cells.ToArray();
        PasteUnderPointer(background);
        Need(foreground.Cells.SequenceEqual(savedForeground), "A background paste changed the foreground.");
        form.ChooseSelectionTarget(SelectionTarget.Automatic);
        canvas.SwitchLayer(foreground);
        Need(form.canvasPosition == world, "The foreground pointer was not restored with its layer view.");
        canvas.SwitchLayer(LevelProject.Clone(foreground));
        ProtectedSelection("a detached foreground layer");
        var pixel = new Point((int)(128 * canvas.Zoom + canvas.Offset.X), (int)(128 * canvas.Zoom + canvas.Offset.Y));
        Mouse("OnMouseDown", MouseButtons.Left, pixel);
        Mouse("OnMouseUp", MouseButtons.Left, new(pixel.X + 24, pixel.Y));
        Need(form.Selected == null && !document.Dirty, "A stale foreground layer accepted an entity drag.");
        Mouse("OnMouseMove", MouseButtons.None, wheel);
        canvas.SwitchLayer(foreground);
        DuplicateAt(world);

        form.ChooseSelectionTarget(SelectionTarget.Tiles);
        form.OpenSettings(true);
        int checkpoints = document.Project.Checkpoints.Count;
        Key(Keys.Control | Keys.D);
        Need(!document.Dirty && document.Project.Checkpoints.Count == checkpoints,
            "Tiles only redirected Ctrl+D to a checkpoint.");
    }
}
