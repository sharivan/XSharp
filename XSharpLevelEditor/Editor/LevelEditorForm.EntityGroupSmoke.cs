using System.Reflection;
using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private static void RunEntityGroupSmoke(LevelEditorForm form, Guid front, Guid middle, Guid back, Guid trigger)
    {
        static void Need(bool ok, string message) { if (!ok) throw new InvalidOperationException(message); }
        var canvas = form.canvas;
        var document = form.document!;
        var placements = document.Project.Entities;
        Guid[] originalIds = placements.Select(e => e.Id).ToArray();
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        void Mouse(string method, Point at) => typeof(MapCanvas).GetMethod(method, flags)!
            .Invoke(canvas, [new MouseEventArgs(MouseButtons.Left, 1, at.X, at.Y, 0)]);
        Point Screen(int x, int y) => new((int)(canvas.Offset.X + x * canvas.Zoom), (int)(canvas.Offset.Y + y * canvas.Zoom));
        void Key(Keys key) => Need(form.DispatchCanvasShortcut(key, true), $"Unrecognized shortcut {key}.");
        bool Escape() => (bool)typeof(MapCanvas).GetMethod("ProcessCmdKey", flags)!.Invoke(canvas, [new Message(), Keys.Escape])!;
        bool Group(params Guid[] ids) => canvas.SelectedEntityIds.ToHashSet().SetEquals(ids);
        bool Shift(Point at) => canvas.TryExtendEntitySelection(at, Keys.Shift);

        form.SelectEntity(front);
        form.ChooseSelectionTarget(SelectionTarget.Automatic);
        canvas.ZoomAt(Point.Empty, 1.25f / canvas.Zoom);
        canvas.ViewAt(0, 0);
        var stack = Screen(128, 128);
        var box = Screen(400, 128);
        Need(!canvas.TryExtendEntitySelection(stack, Keys.Control) && Group(front), "Ctrl stopped being a precision modifier.");
        Need(Shift(stack) && Group(front, middle) && form.Selected?.Id == middle &&
            Shift(stack) && Group(front, middle, back) && form.Selected?.Id == back,
            "Shift did not accumulate the overlapping markers from front to back.");
        Need(Shift(stack) && Group(front, middle) && Shift(stack) && Shift(box) && Group(front, middle, back, trigger) &&
            form.Selected?.Id == trigger && form.state.Text.Contains("4 entities", StringComparison.Ordinal) &&
            !document.Dirty && canvas.Selection.IsEmpty, "Shift toggle changed the document or lost the active member.");
        canvas.ShowEntities = false;
        Key(Keys.Control | Keys.D);
        Key(Keys.Delete);
        Need(!Shift(box) && !document.Dirty && Group(front, middle, back, trigger), "A hidden group was edited.");
        canvas.ShowEntities = true;

        var destination = Screen(152, 144);
        Mouse("OnMouseDown", stack);
        Mouse("OnMouseMove", destination);
        Need(!document.Dirty && Group(front, middle, back, trigger), "Dragging another member lost the group or committed a preview.");
        Need(Escape(), "Escape did not cancel a group drag.");
        Mouse("OnMouseUp", destination);
        Need(!document.Dirty && Group(front, middle, back, trigger), "Escape discarded the group or applied its drag.");
        Mouse("OnMouseDown", stack);
        Mouse("OnMouseUp", destination);
        Need(form.Selected?.Id == front && Group(front, middle, back, trigger) &&
            placements.Single(e => e.Id == back).X == 128.1 + 24 &&
            CameraPreview.TriggerBounds(placements.Single(e => e.Id == trigger)) == new CameraRegion(408.25, 128, 32, 32),
            "A group drag lost a marker's fractional position or a trigger volume.");
        Key(Keys.Control | Keys.Z);
        Need(!document.Dirty && placements.Single(e => e.Id == back).X == 128.1 &&
            Group(front, middle, back, trigger), "Undo did not restore the entire drag.");

        canvas.ZoomAt(Point.Empty, 2 / canvas.Zoom);
        canvas.ViewAt(44.25, 15);
        var pixel = new Point(480, 220);
        var world = canvas.World(pixel);
        Mouse("OnMouseMove", pixel);
        Key(Keys.Control | Keys.D);
        var copies = placements.Skip(originalIds.Length).ToArray();
        Guid[] copyIds = copies.Select(e => e.Id).ToArray();
        Need(copies.Length == 4 && Group(copyIds) && form.Selected?.Id == copies[2].Id &&
            copies[2].X == world.X && copies[2].Y == world.Y && copies[3].X == world.X + 256.25 &&
            CameraPreview.TriggerBounds(copies[3]) == new CameraRegion(world.X + 256.25, world.Y - 16, 32, 32),
            "Ctrl+D failed to anchor the active member under the pointer or preserve group geometry.");
        Key(Keys.Delete);
        Need(placements.Select(e => e.Id).SequenceEqual(originalIds) && Group(), "Delete removed unrelated entities or left stale IDs.");
        Key(Keys.Control | Keys.Z);
        Need(placements.Skip(originalIds.Length).Select(e => e.Id).SequenceEqual(copyIds), "Undo lost duplicate identities or order.");
        Key(Keys.Control | Keys.Z);
        Need(!document.Dirty && placements.Select(e => e.Id).SequenceEqual(originalIds), "Group duplication needed multiple undos.");
        Key(Keys.Control | Keys.Y);
        Need(placements.Skip(originalIds.Length).Select(e => e.Id).SequenceEqual(copyIds), "Redo changed duplicate identities.");
        Key(Keys.Control | Keys.Z);

        form.SelectEntity(front);
        canvas.ViewAt(0, 0);
        stack = Screen(128, 128);
        Need(Shift(stack) && Escape() && Group(), "Escape did not clear the idle group.");
        form.ChooseSelectionTarget(SelectionTarget.Entities);
        Need(Shift(stack) && Shift(stack) && Group(front, middle), "Entities only did not accept Shift selection.");
        Key(Keys.Control | Keys.D);
        Key(Keys.Control | Keys.Z);
        Need(Group() && !document.Dirty, "Undo kept a selected group of absent duplicates.");
        form.SelectEntity(front);
        Key(Keys.Control | Keys.D);
        Key(Keys.Control | Keys.Z);
        Need(Group() && Shift(stack) && Group(front) && Shift(stack) && Group(front, middle) && !document.Dirty,
            "A single duplicate left a stale ID in the next Shift selection.");
        // The editor supplies the runtime schema for selector-valued string fields.
        document.UpdateEntity(trigger, e =>
        {
            e.ClassName = "trigger_teleport";
            e.Properties["Target"] = "@" + front.ToString("N");
            e.Properties["Landmark"] = middle.ToString();
        });
        canvas.SelectEntities([trigger, front]);
        Key(Keys.Control | Keys.D);
        var teleport = placements[^1];
        Need(teleport.ClassName == "trigger_teleport" && teleport.Properties["Target"]!.ToString() == "@" + placements[^2].Id.ToString("N") &&
            teleport.Properties["Landmark"]!.ToString() == middle.ToString(),
            "Duplicating a teleport retained its original destination or changed an external landmark.");
        Key(Keys.Control | Keys.Z);
        Key(Keys.Control | Keys.Z);
        form.ChooseSelectionTarget(SelectionTarget.Tiles);
        Need(!Shift(stack) && Group() && !document.Dirty, "Tiles only retained or repicked entities.");
    }
}
