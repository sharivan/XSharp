using System.Reflection;
using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private static void RunEntityPickSmoke(string root, IReadOnlyList<CatalogItem> catalog)
    {
        static void Need(bool ok, string message)
        {
            if (!ok) throw new InvalidOperationException(message);
        }

        string path = Path.Combine(root, "EntityPick.xproject");
        var project = ProjectTemplate.Create(path);
        var back = new ProjectEntity { ClassName = "logic_timer", X = 128.1, Y = 128 };
        var middle = new ProjectEntity { ClassName = "logic_timer", X = 128, Y = 128 };
        var front = new ProjectEntity { ClassName = "logic_timer", X = 128, Y = 128 };
        var underBox = new ProjectEntity { ClassName = "logic_timer", X = 256, Y = 128 };
        var box = new ProjectEntity { ClassName = "func_breakable", X = 256, Y = 128 };
        var marker = new ProjectEntity { ClassName = "logic_timer", X = 384, Y = 128 };
        var trigger = new ProjectEntity { ClassName = "trigger_once", X = 384.25, Y = 112 };
        trigger.Properties["boundingBox"] = LevelSettingsEditor.Box(new(384.25, 112, 32, 32));
        project.Entities.AddRange([back, middle, front, underBox, box, marker, trigger]);
        ProjectStorage.Save(project, path);
        using var form = new LevelEditorForm(null, new RecentProjectStore(Path.Combine(root, "pick-recent.json")));
        form.catalog = catalog;
        form.LoadProject(path);
        var document = form.document!;
        var canvas = form.canvas;
        canvas.ViewAt(0, 0);
        var selected = new List<Guid?>();
        canvas.EntitySelected += selected.Add;
        Point Screen(int x, int y) => new((int)(canvas.Offset.X + x * canvas.Zoom), (int)(canvas.Offset.Y + y * canvas.Zoom));
        void Mouse(string name, Point at, int clicks = 1) => typeof(MapCanvas)
            .GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(canvas, [new MouseEventArgs(MouseButtons.Left, clicks, at.X, at.Y, 0)]);
        void Click(Point at, int clicks = 1)
        {
            Mouse("OnMouseDown", at, clicks);
            Mouse("OnMouseUp", at, clicks);
        }

        var center = Screen(128, 128);
        Click(center);
        Need(form.Selected?.Id == front.Id, "The first click missed the front entity.");
        Click(new Point(center.X + 1, center.Y), 2);
        Need(form.Selected?.Id == middle.Id, "A repeated click did not select the next overlapping entity.");
        Click(center);
        Click(center);
        Need(selected.SequenceEqual(new Guid?[] { front.Id, middle.Id, back.Id, front.Id }) &&
            form.inspector.SelectedObject is EntityInspector, "Overlap selection did not wrap or published duplicate selections.");
        Need(!document.Dirty && !document.CanUndo, "Picking rounded a fractional entity position or added history.");

        Click(center);
        Mouse("OnMouseDown", center);
        Need(form.Selected?.Id == middle.Id, "Pressing to drag cycled away from the selected entity.");
        Mouse("OnMouseMove", Screen(152, 144));
        Need(form.Selected?.X == 128, "Entity drag preview changed the document.");
        Mouse("OnMouseUp", Screen(152, 144));
        Need(form.Selected?.Id == middle.Id && form.Selected.X == 152 && form.Selected.Y == 144 &&
            document.Project.Entities.Single(e => e.Id == front.Id).X == 128, "Drag moved the wrong overlapping entity.");
        document.Undo();
        Need(!document.Dirty && form.Selected?.X == 128, "One undo did not restore the overlapped drag.");

        Click(center);
        Need(form.Selected?.Id == front.Id, "A drag left a pending overlap cycle.");
        canvas.ZoomAt(center, 2);
        Click(center);
        Need(form.Selected?.Id == front.Id, "Zooming under the pointer retained a stale overlap cycle.");
        Click(center);
        Need(form.Selected?.Id == middle.Id, "Overlap cycling failed at a different zoom.");
        var nearby = Screen(130, 128);
        Click(nearby);
        Need(form.Selected?.Id == front.Id, "Click tolerance followed map units instead of screen pixels.");
        form.SelectTool(MapTool.Pan);
        form.SelectTool(MapTool.Select);
        Click(nearby);
        Need(form.Selected?.Id == front.Id, "Switching tools retained an overlap cycle.");
        Mouse("OnMouseDown", nearby);
        Mouse("OnMouseMove", Screen(133, 128));
        Mouse("OnMouseMove", nearby);
        Mouse("OnMouseUp", nearby);
        Need(form.Selected?.Id == front.Id && !document.Dirty, "An out-and-back drag counted as a click.");
        Click(nearby);
        Mouse("OnMouseDown", nearby);
        canvas.Capture = false;
        Mouse("OnMouseUp", nearby);
        Need(form.Selected?.Id == front.Id, "Losing capture published a pending click.");
        Click(nearby);
        document.RemoveEntity(back.Id);
        Click(nearby);
        Need(form.Selected?.Id == front.Id, "Picking used stale hit order after an entity was removed.");
        document.Undo();

        canvas.ShowEntities = false;
        Click(center);
        Need(form.Selected == null, "A hidden entity was picked.");
        canvas.ShowEntities = true;
        // A list selection or zoom can leave an existing handle under the first click.
        form.SelectEntity(box.Id);
        var point = Screen(256, 128);
        canvas.ZoomAt(point, 0.125f);
        Click(point);
        Need(form.Selected?.Id == box.Id, "The resizable entity was not picked.");
        Click(point);
        Need(form.Selected?.Id == underBox.Id, "Overlapping resize handles blocked a stationary click at low zoom.");
        Click(point);
        canvas.ZoomAt(point, 4);
        Mouse("OnMouseDown", Screen(265, 137));
        Mouse("OnMouseMove", Screen(281, 153));
        Mouse("OnMouseUp", Screen(281, 153));
        Need(form.Selected?.Id == box.Id && form.Selected.Properties.ContainsKey("Bounds") &&
            form.Selected.X == 256, "Picking interfered with an entity resize handle.");
        document.Undo();
        canvas.ZoomAt(point, 8);
        canvas.ViewAt(380, 124);
        var edge = Screen(384, 128);
        Click(new Point(edge.X + 2, edge.Y));
        Need(form.Selected?.Id == marker.Id, "An entity outside the pointer was included at high zoom.");
        var inside = new Point(edge.X + 6, edge.Y);
        Click(inside);
        Need(form.Selected?.Id == trigger.Id, "Rounding to whole map pixels lost a fractional trigger edge.");
        Click(inside);
        Need(form.Selected?.Id == marker.Id, "A fractional trigger edge could not be cycled at high zoom.");
        Need(!document.Dirty, "Overlap selection created additional edits.");

        // Entity drags are previews. A shortcut must not commit the old preview on release.
        canvas.ZoomAt(Point.Empty, 2 / canvas.Zoom);
        canvas.ViewAt(0, 0);
        center = Screen(128, 128);
        var destination = Screen(152, 144);
        void StartDrag()
        {
            canvas.ViewAt(0, 0);
            Mouse("OnMouseDown", center);
            Mouse("OnMouseMove", destination);
            Need(form.Selected?.Id == front.Id && form.Selected.X == 128, "The drag did not start on the front marker.");
        }
        StartDrag();
        typeof(MapCanvas).GetMethod("ProcessCmdKey", BindingFlags.Instance | BindingFlags.NonPublic)!
            .Invoke(canvas, [new Message(), Keys.Escape]);
        Mouse("OnMouseUp", destination);
        Need(!document.Dirty && form.Selected?.X == 128, "Escape committed an entity drag.");
        StartDrag();
        typeof(MapCanvas).GetMethod("OnLostFocus", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(canvas, [EventArgs.Empty]);
        Mouse("OnMouseUp", destination);
        Need(!document.Dirty, "Losing focus committed an entity drag.");

        document.UpdateEntity(front.Id, e => e.Properties["targetname"] = "before-drag");
        StartDrag();
        form.DispatchCanvasShortcut(Keys.Control | Keys.Z, true);
        Mouse("OnMouseUp", destination);
        Need(!document.Dirty && document.CanRedo && form.Selected?.X == 128,
            "An entity drag made a new edit after undo.");
        StartDrag();
        form.UpdatePositionPresentation(new Point(220, 80));
        form.DispatchCanvasShortcut(Keys.Control | Keys.D, true);
        Mouse("OnMouseUp", destination);
        Need(form.Selected is { X: 220, Y: 80 } && form.Selected.Id != front.Id,
            "A pending entity drag moved the newly duplicated entity.");
        document.Undo();
        Need(!document.Dirty, "Duplicating during a drag took more than one undo.");

        // Only an integral offset is applied. Keep both authored coordinates as doubles.
        canvas.ViewAt(0, 0);
        Click(center);
        Click(center);
        Click(center);
        Mouse("OnMouseDown", center);
        Mouse("OnMouseMove", destination);
        Mouse("OnMouseUp", destination);
        Need(form.Selected?.Id == back.Id && form.Selected.X == back.X + 24 && form.Selected.Y == back.Y + 16,
            "A drag rounded a fractional entity position to the preview's float precision.");
        document.Undo();
        Need(!document.Dirty, "Undo did not restore the fractional entity.");

        // An outline/output reveal centers the map and clears the previous click cycle.
        // The selected point is drawn on top and must remain the subject of a drag.
        form.SelectEntity(back.Id);
        form.RevealSelectedEntity();
        var revealed = Screen(128, 128);
        var moved = Screen(152, 144);
        Mouse("OnMouseDown", revealed);
        Need(form.Selected?.Id == back.Id, "A revealed marker was replaced by a different entity on mouse-down.");
        Mouse("OnMouseMove", moved);
        Mouse("OnMouseUp", moved);
        Need(form.Selected?.Id == back.Id && form.Selected.X == back.X + 24 &&
            document.Project.Entities.Single(e => e.Id == front.Id).X == front.X,
            "Dragging a revealed point moved the entity behind it.");
        document.Undo();
        Click(revealed);
        Need(!document.Dirty && form.Selected?.Id == front.Id, "A drag preference changed ordinary overlap click order.");

        // The handle's screen location can be more than half a world pixel from either integer.
        document.UpdateEntity(box.Id, e => e.MoveTo(256.5, 128.5));
        form.SelectEntity(box.Id);
        canvas.ZoomAt(Point.Empty, 16 / canvas.Zoom);
        canvas.CenterAt(265.5, 137.5);
        point = new Point(canvas.Width / 2, canvas.Height / 2);
        var corner = new Point(point.X + 8 * 16, point.Y + 8 * 16);
        Mouse("OnMouseDown", point);
        Mouse("OnMouseMove", corner);
        Mouse("OnMouseUp", corner);
        Need(form.Selected?.Id == box.Id && form.Selected.Properties.ContainsKey("Bounds") && form.Selected.X == 256.5,
            "A visible resize handle could not be grabbed at a fractional position.");
        document.Undo();
        Mouse("OnMouseDown", point);
        Mouse("OnMouseMove", corner);
        form.DispatchCanvasShortcut(Keys.Control | Keys.Z, true);
        Mouse("OnMouseUp", corner);
        Need(!document.Dirty && document.CanRedo && form.Selected?.X == 256 && !form.Selected.Properties.ContainsKey("Bounds"),
            "Undo failed to cancel an entity resize preview.");
        RunSelectionEdgeSmoke(form, front.Id, middle.Id, back.Id, trigger.Id);
        RunPointerSmoke(form, front.Id);
        RunEntityGroupSmoke(form, front.Id, middle.Id, back.Id, trigger.Id);
    }
}
