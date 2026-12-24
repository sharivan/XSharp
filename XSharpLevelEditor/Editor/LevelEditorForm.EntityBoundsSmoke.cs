using System.ComponentModel;
using System.Reflection;
using System.Text.Json.Nodes;
using XSharp.Engine.Entities.Triggers;
using XSharp.LevelEditing;
using XSharp.Engine.IO;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private static void RunEntityBoundsSmoke(string root)
    {
        void Need(bool ok, string message) { if (!ok) throw new InvalidOperationException(message); }
        string path = Path.Combine(root, "Bounds.xproject"); ProjectTemplate.Create(path);
        using var form = new LevelEditorForm(null, new RecentProjectStore(Path.Combine(root, "bounds-recent.json")));
        form.catalog = EditorCatalog.Load(); form.LoadProject(path);
        var doc = form.document!; var canvas = form.canvas;
        var actor = new ProjectEntity { ClassName = "func_breakable", X = 128, Y = 128 };
        doc.AddEntity(actor); form.SelectEntity(actor.Id); canvas.ViewAt(0, 0);
        var schema = form.Definition(form.Selected!)!.Schema;
        var bounds = EditableEntityBounds.Read(form.Selected!, schema)!;
        Need(bounds.Key == "Bounds" && bounds.Region == new CameraRegion(119, 119, 18, 18), "Configurable local bounds were not discovered from the engine schema.");
        Point Screen(double x, double y) => new((int)(canvas.Offset.X + x * canvas.Zoom), (int)(canvas.Offset.Y + y * canvas.Zoom));
        void Mouse(string name, Point at) => typeof(MapCanvas).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(canvas, [new MouseEventArgs(MouseButtons.Left, 1, at.X, at.Y, 0)]);
        Mouse("OnMouseDown", Screen(137, 137)); Mouse("OnMouseMove", Screen(153, 145));
        Need(!doc.Project.Entities.Single(e=>e.Id==actor.Id).Properties.ContainsKey("Bounds"), "Resize preview mutated the document.");
        Mouse("OnMouseUp", Screen(153, 145));
        var resized = EditableEntityBounds.Read(form.Selected!, schema)!.Region;
        Need(resized == new CameraRegion(119,119,34,26) && form.Selected!.X == 128 && form.Selected.Y == 128, "Edge resizing moved the entity or wrote world bounds as local coordinates.");
        doc.Undo(); Need(EditableEntityBounds.Read(doc.Project.Entities.Single(e=>e.Id==actor.Id), schema)!.Region == bounds.Region, "Resize undo did not restore the default."); doc.Redo();
        Mouse("OnMouseDown", Screen(153,145)); Mouse("OnMouseMove",Screen(185,177));
        typeof(MapCanvas).GetMethod("ProcessCmdKey",BindingFlags.Instance|BindingFlags.NonPublic)!.Invoke(canvas,[new Message(),Keys.Escape]); Mouse("OnMouseUp",Screen(185,177));
        Need(EditableEntityBounds.Read(form.Selected!, schema)!.Region == resized,"Escape committed a cancelled hitbox drag.");
        var camera = new ProjectEntity { ClassName="trigger_camera_lock",X=300,Y=0,Properties=new(){["boundingBox"]=LevelSettingsEditor.Box(new(300,0,20,512)),["extensions"]=new System.Text.Json.Nodes.JsonArray(ProjectTemplate.Position(-54,0),ProjectTemplate.Position(458,0))}};
        doc.AddEntity(camera); form.SelectEntity(camera.Id);
        var view=(EntityInspector)form.inspector.SelectedObject!; var fields=view.GetProperties();
        var limits=(CameraLimitsInspector)fields["Camera limits"]!.GetValue(view)!;
        limits.GetProperties()["Width"]!.SetValue(limits,1d);
        Need(canvas.Preview.SelectedLock(doc.Project,doc.Project.Entities.Single(e=>e.Id==camera.Id)).Width>=canvas.Preview.Width,"Normal entity inspector bypassed minimum camera dimensions.");
        view=new EntityInspector(doc,camera.Id,form.Definition(form.Selected!)?.Schema,canvas.Preview);
        var extensions=(LevelSettingsInspector)view.GetProperties()["Extensions"]!.GetValue(view)!;
        Need(extensions.GetProperties().Count>=2,"Camera extensions are not expandable in the normal entity inspector.");
        form.UpdatePositionPresentation(new(600,200)); form.DuplicateEntity();
        Need(form.Selected!.X==600&&CameraPreview.TriggerBounds(form.Selected)?.X==600,"Duplicating a camera lock left its activation box at the source position.");
        form.catalogCategory.SelectedItem = "Engine/Triggers";
        form.FilterCatalog();
        ProjectEntity Place(string name)
        {
            form.catalogList.SelectedItem = form.catalog.Single(c => c.ClassName == name);
            form.PlaceEntity(new(192, 128));
            Need(form.Selected?.ClassName == name, $"Could not place {name}.");
            return form.Selected!;
        }
        var placedLock = Place("trigger_camera_lock");
        Need(CameraPreview.TriggerBounds(placedLock) == new CameraRegion(192, 128, 256, 224), "Lock started at the template origin.");
        var lockBounds = EditableEntityBounds.Read(placedLock, form.Definition(placedLock)!.Schema)!;
        lockBounds.Write(doc, placedLock.Id, new CameraRegion(176, 112, 272, 240));
        var movedLock = doc.Project.Entities.Single(e => e.Id == placedLock.Id);
        Need(movedLock.X == 176 && movedLock.Y == 112, "Resizing a lock left a stale compiler anchor.");
        foreach (string name in new[] { "trigger_splitter", "trigger_checkpoint_splitter", "trigger_change_dynamic_property", "trigger_once", "trigger_multiple", "trigger_teleport" })
        {
            var placed = Place(name);
            var editable = EditableEntityBounds.Read(placed, form.Definition(placed)!.Schema);
            Need(editable != null && editable.Region == CameraPreview.TriggerBounds(placed), $"Missing or displaced handles on {name}.");
            if (name != "trigger_splitter") continue;
            editable!.Write(doc, placed.Id, new(180, 100, 24, 64));
            var properties = (EntityInspector)form.inspector.SelectedObject!;
            properties.GetProperties()["X"]!.SetValue(properties, 240d);
            var updated = doc.Project.Entities.Single(e => e.Id == placed.Id);
            Need(CameraPreview.TriggerBounds(updated) == new CameraRegion(228, 100, 24, 64), "Inspector move detached a splitter.");
            Mouse("OnMouseDown", Screen(240, 128));
            Mouse("OnMouseMove", Screen(272, 144));
            var preview = canvas.SplitterLine(updated);
            Need(preview.Start == new PointF(272, 116) && preview.End == new PointF(272, 180) && updated.X == 240, "Splitter preview lost the drag offset or edited the document.");
            Mouse("OnMouseUp", Screen(272, 144));
            var moved = doc.Project.Entities.Single(e => e.Id == placed.Id);
            Need(canvas.SplitterLine(moved) == preview && moved.X == 272 && moved.Y == 144, "Committed splitter differs from drag preview.");
            form.UpdatePositionPresentation(new(400, 160));
            form.DuplicateEntity();
            Need(CameraPreview.TriggerBounds(form.Selected!) == new CameraRegion(388, 132, 24, 64), "Duplicate lost its asymmetric extents.");
        }

        var trigger = doc.Project.Entities.Single(e => e.ClassName == "trigger_change_dynamic_property");
        var defaults = form.catalog.Single(c => c.ClassName == trigger.ClassName).Defaults;
        form.SelectEntity(trigger.Id);
        var triggerInspector = (EntityInspector)form.inspector.SelectedObject!;
        var triggerFields = triggerInspector.GetProperties();
        JsonObject TriggerProperties() => doc.Project.Entities.Single(e => e.Id == trigger.Id).Properties;
        (string Key, object Value)[] edits = [
            ("prop", DynamicProperty.OBJECT_TILE), ("orientation", SplitterTriggerOrientation.HORIZONTAL),
            ("forward", "1"), ("backward", "2")
        ];
        foreach (var (key, value) in edits)
        {
            PropertyDescriptor field = triggerFields[key] ?? throw new InvalidOperationException($"Missing trigger field {key}.");
            field.SetValue(triggerInspector, value);
            Need(!JsonNode.DeepEquals(TriggerProperties()[key], defaults[key]) && field.CanResetValue(triggerInspector),
                $"The inspector did not allow resetting the edited trigger field {key}.");
            field.ResetValue(triggerInspector);
            var reset = TriggerProperties();
            Need(reset.Count(p => p.Key.Equals(key, StringComparison.OrdinalIgnoreCase)) == 1 &&
                reset.ContainsKey(key) && JsonNode.DeepEquals(reset[key], defaults[key]) && !field.CanResetValue(triggerInspector),
                $"Reset did not restore the catalog default under the required trigger key {key}.");
        }
        PropertyDescriptor optional = triggerFields["StartDisabled"]!;
        optional.SetValue(triggerInspector, true);
        Need(optional.GetValue(triggerInspector) is true && optional.CanResetValue(triggerInspector), "Could not override StartDisabled.");
        optional.ResetValue(triggerInspector);
        Need(!TriggerProperties().Any(p => p.Key.Equals("StartDisabled", StringComparison.OrdinalIgnoreCase)), "Reset left an optional trigger override.");

        doc.Save(); var reopened=MapDocument.Open(path);
        var package = Path.Combine(root, "Bounds.xlevel");
        reopened.Build(package);
        using var stream = File.OpenRead(package);
        var compiled = LevelPackage.Read(stream);
        compiled.ValidateForRuntime();
        var runtime = compiled.Entries["entities/entities.json"].EnumerateArray()
            .Single(e => e.GetProperty("EditorId").GetGuid() == trigger.Id).GetProperty("Properties");
        foreach (var (key, _) in edits)
            Need(runtime.GetProperty(key).GetRawText() == defaults[key]!.ToJsonString(), $"Recompiling changed the reset trigger field {key}.");
        Need(EditableEntityBounds.Read(reopened.Project.Entities.Single(e=>e.Id==actor.Id),schema)!.Region==resized,"Resized hitbox did not survive saving.");
    }
}
