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
    }
}
