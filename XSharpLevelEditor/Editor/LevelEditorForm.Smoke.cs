using System.Text.Json;
using XSharp.Engine.IO;
using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    /// <summary>Runs production UI bindings and persistence on the STA thread, without game devices.</summary>
    internal static string RunSmoke()
    {
        string root = Path.Combine(Path.GetTempPath(), "xsharp-editor-smoke-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            void Need(bool value, string message)
            {
                if (!value)
                    throw new InvalidOperationException(message);
            }
            using (var textDesigner = new TextAssetForm())
            using (var resourceDesigner = new ResourceEditorForm())
            using (var terrainDesigner = new TerrainEditorForm())
            {
                Need(resourceDesigner.Controls.Count != 0 && terrainDesigner.Controls.Count != 0 && textDesigner.Controls.Count != 0, "Parameterless designer construction failed.");
            }
            string path = Path.Combine(root, "Source.xproject");
            ProjectTemplate.Create(path, "Editor smoke", 32, 16);
            using var form = new LevelEditorForm(null, new RecentProjectStore(Path.Combine(root, "recent-projects.json")));
            form.catalog = EditorCatalog.Load();
            var checkpointSchema = form.catalog.Single(c => c.ClassName == "trigger_checkpoint").Schema!;
            Need(checkpointSchema.Outputs.Any(o => o.Name == "OnTrigger") && checkpointSchema.Inputs.Any(i => i.Name == "Enable")
                && checkpointSchema.Properties.Any(p => p.Name == "StartDisabled")
                && !checkpointSchema.Properties.Any(p => p.Name == "Checkpoint"), "Checkpoint trigger I/O or destination schema is incorrect.");
            form.FilterCatalog();
            form.LoadProject(path);
            Need(form.canvas.Tool == MapTool.Select, "Select is not the initial tool.");
            RunToolboxSmoke(form.catalog, path);
            AsepriteImportForm.RunSmoke(root);
            RunPanSmoke(form);
            RunEntityPickSmoke(root, form.catalog);
            RunPropSpriteSmoke(path, form.entitySprites!);
            RunEntityBoundsSmoke(root);
            RunOutlineSmoke(root, form.catalog);
            RunEntityRenameSmoke(root, form.catalog);
            RunSpriteAnimationInspectorSmoke(root, form.catalog);
            RunSandboxResolverSmoke(root);
            RunTiledImportSmoke(root, form.catalog);
            var document = form.document!;
            foreach (var data in XSharp.Enemies.X1.X1EnemyRoster.Definitions.Concat(XSharp.Enemies.X2.X2EnemyRoster.Definitions).Concat(XSharp.Enemies.X3.X3EnemyRoster.Definitions))
                Need(form.catalog.Any(c => c.Schema?.Type == data.ActorType), "Catalog misses " + data.ActorType.Name);
            Need(EntitySchema.BuiltinClassNames.Where(n => n != "original_object").All(n => form.catalog.Any(c => c.ClassName == n)), "A built-in class is missing.");
            Need(form.catalog.Any(c => c.ClassName == "vehicle_ride_armor" && c.Definition?.Defaults["subid"]?.ToString() == "1"), "Neutral Ride Armor placement is missing.");
            form.catalogCategory.SelectedItem = "Engine/Logic";
            Need(form.catalogList.Items.Cast<CatalogItem>().All(c => c.Group == "Engine/Logic"), "Entity category filtering failed.");
            form.tileCategory.SelectedItem = "Interaction/Ladders";
            Need(form.visibleTiles.SequenceEqual(new[] { 2, 3 }), "Tile category filtering lost native map IDs.");
            form.tileCategory.SelectedItem = "All tiles";
            document.BeginStroke();
            document.Line("ForegroundLayout", 1, 2, 6, 2, 2);
            document.EndStroke();
            Need(document.Project.Layers[0].Cells[2 * 32 + 5] == 2, "Paint did not modify the source.");
            document.Undo();
            Need(!document.Dirty, "Undo did not recover the saved revision.");
            document.Redo();
            form.catalogList.SelectedItem = form.catalog.Single(c => c.Name == "logic_timer");
            form.PlaceEntity(new(128, 64));
            form.RefreshDocument();
            var timer = form.Selected!;
            Need(timer.ClassName == "logic_timer", "Catalog placement failed.");
            var inspector = new EntityInspector(document, timer.Id, form.Definition(timer)?.Schema);
            inspector.GetProperties()["Interval"]!.SetValue(inspector, "41");
            inspector.GetProperties()["targetname"]!.SetValue(inspector, "smoke_timer");
            inspector.GetProperties()["X"]!.SetValue(inspector, 160d);
            Need(document.Project.Entities.Single(e => e.Id == timer.Id).Properties["Interval"]!.GetValue<int>() == 41, "Property binding did not persist a typed integer.");
            form.SelectEntity(timer.Id);
            form.AddOutput();
            form.RefreshDocument();
            Need(form.outputs.Rows.Count == 1, "Output row did not synchronize.");
            form.outputs.Rows[0].Cells[0].Value = "OnTimer";
            form.outputs.Rows[0].Cells[1].Value = "!self";
            form.outputs.Rows[0].Cells[2].Value = "Disable";
            form.outputs.Rows[0].Cells[4].Value = "0.25";
            form.outputs.Rows[0].Cells[5].Value = true;
            form.OutputEdited(form.outputs, new DataGridViewCellEventArgs(2, 0));
            form.outputs.CurrentCell = form.outputs.Rows[0].Cells[2];
            Need(form.outputs.BeginEdit(false), "Input cell did not enter edit mode.");
            var choices = form.outputs.EditingControl as InputChoiceControl;
            Need(choices != null && choices.DropDownStyle == ComboBoxStyle.DropDown && choices.Items.Contains("Increment"), "Inputs are not an editable target-aware dropdown.");
            Need(choices!.Items.Contains("SetParent") && choices.Items.Contains("ClearParent") && choices.Items.Contains("KillHierarchy"),
                "Hierarchy inputs are missing from the timer input list.");
            choices.Text = "MyCustomInput";
            Need(form.outputs.EndEdit(), "Custom input could not be committed.");
            Need(document.Project.Entities.Single().Outputs.Single().Input == "MyCustomInput", "An input outside the suggestion list was rejected.");
            document.UpdateEntity(timer.Id, e => e.Outputs[0].Input = "SetParent");
            form.SelectEntity(timer.Id);
            form.outputs.CurrentCell = form.outputs.Rows[0].Cells[3];
            Need(form.outputs.BeginEdit(false), "Parent parameter cell did not enter edit mode.");
            var parents = form.outputs.EditingControl as InputChoiceControl;
            Need(parents != null && parents.Items.Contains("!activator") && parents.Items.Contains("!caller"),
                "SetParent must suggest procedural entity parameters.");
            form.outputs.EndEdit();
            document.UpdateEntity(timer.Id, e => e.Outputs[0].Input = "Disable");
            document.Save();
            string copy = Path.Combine(root, "SavedAs.xproject");
            document.Save(copy);
            var reopened = MapDocument.Open(copy);
            Need(!reopened.Dirty, "Reopened source is dirty.");
            var saved = reopened.Project.Entities.Single();
            Need(saved.X == 160 && saved.Outputs.Single().Delay == .25 && saved.Outputs.Single().Once, "Entity/output persistence failed.");
            string runtime = Path.Combine(root, "Compiled.xlevel");
            reopened.Build(runtime);
            using var input = File.OpenRead(runtime);
            LevelPackage.Read(input).ValidateForRuntime();
            using (var resources = new ResourceEditorForm(reopened.Assets, reopened.Project.Layers[0].Tilemap, 1))
            {
                foreach (var pair in resources.Result)
                    reopened.Assets[pair.Key] = pair.Value;
                ProjectCompiler.Compile(reopened.Project, reopened.Assets);
            }
            string library = Path.Combine(AppContext.BaseDirectory, "Assets/Tiles/Dev/DevTiles.xtileset.json");
            var dev = TileDefinitions.Load(library);
            var devResources = dev.ReadResources(library);
            var devPreview = new TilemapPreview(devResources, dev.Tilemap);
            Need(devPreview.Count == 16 && dev.Notices.Count == 2, "The bundled dev library is incomplete.");
            using (var sourceImage = new Bitmap(Path.Combine(AppContext.BaseDirectory, "Assets/Tiles/Dev/Source/demo_tileset.png")))
                for (int map = 0; map < 16; map++)
                {
                    var actual = devPreview.Pixels(map);
                    for (int y = 0; y < 16; y++)
                        for (int x = 0; x < 16; x++)
                        {
                            uint expected = unchecked((uint) sourceImage.GetPixel(map % 4 * 16 + x, map / 4 * 16 + y).ToArgb());
                            Need(actual[y * 16 + x] == ((expected >> 24) == 0 ? 0 : expected), "Dev tile colors/alpha changed during indexed conversion.");
                        }
                }
            form.ImportTileDefinitions(library);
            Need(document.Assets.ContainsKey(dev.Notices[0]) && form.tilemaps.Items.Contains(dev.Tilemap), "Bundled library import dropped notices or tile-set selection.");
            document.Undo();
            Need(!document.Assets.ContainsKey(dev.Notices[0]), "Library import was not undoable.");
            document.Redo();
            document.Build(Path.Combine(root, "WithDevTiles.xlevel"));
            RunSettingsSmoke(form);
            RunEntityAudioSmoke(form);
            RunEntitySpriteSmoke(form);
            RunWorkflowSmoke(form, root);
            RunCameraPreviewSmoke(root);
            RunDiagnosticsSmoke(root);
            RunAllOutputsSmoke(root);
            RunMoveSmoke(root);
            RunResourceLayersSmoke(root);
            using var bitmap = new Bitmap(form.Width, form.Height);
            form.DrawToBitmap(bitmap, new Rectangle(0, 0, bitmap.Width, bitmap.Height));
            form.SelectEntity(null);
            form.document!.Save(); // Disposal must not show an unsaved-work prompt.
            return $"Passed: {form.catalog.Count} catalog entries, entity/tile category filters, neutral subtype, pencil/history, entity placement, typed PropertyGrid edits, editable input dropdown/custom names, output-grid edits, Save/Save As/reopen/runtime preflight, resource dialogs/full-form painting, sixteen dev tiles pixel/alpha equivalence, bundled library import/undo/redo/build with notices; visual metadata/music/point properties, checkpoint add/duplicate/remove, camera resize/undo/cancel gestures, checkpoint point placement and settings persistence; ambient and attributed entity audio property pickers, atomic selection, cache identity and undo/save/build; public entity classes, typed native behavior/undo, opaque import flags, legacy Penguin native placements, visible idle pixels and route-specific previews; Pan toolbar order, held Space/repeat/release, hand cursor, viewport drag without document changes, permanent Pan, focus/deactivation cleanup and text input isolation. persistent recent-project menu/order/limit/dedup/missing-file handling, typed unset enum/Boolean choices and JSON round trips, checked flags/composites/unknown bits, source output suggestions and dropdown width limits. Camera bounds/trigger crossings, isolated layer tabs and background editing, purple directional splitters, connection targets, viewport painting, safe persisted window geometry and initial Select. Tolerant loading/independent entity diagnostics, output navigation/deduplication, missing atlas isolation, visible constructor defaults, nondefault bold flags and reset persistence. Focus-scoped edit shortcuts, output-only Delete, automatic pasted selection/Move tool, nonmutating drag preview, atomic move undo/redo, Escape and held-V isolation. Layer tree/native priority planes, additional layer selection/order/visibility/removal and undo; all five visual resource categories, detached composition editing/rename/brush creation, palette duplication, and legacy grid template derivation. No engine/audio/render devices were initialized.";
        }
        finally
        {
            string target = Path.GetFullPath(root), temp = Path.GetFullPath(Path.GetTempPath());
            if (!target.StartsWith(temp, StringComparison.OrdinalIgnoreCase) || !Path.GetFileName(target).StartsWith("xsharp-editor-smoke-"))
                throw new IOException("Unexpected smoke cleanup directory.");
            Directory.Delete(target, true);
        }
    }
    private static void RunEntitySpriteSmoke(LevelEditorForm form)
    {
        var project = form.document!.Project;
        var report = new List<object>();
        int drawn = 0;
        foreach (var item in form.catalog)
        {
            var image = form.entitySprites!.Get(new ProjectEntity { ClassName = item.ClassName }, project);
            bool invisibleReceiver = item.Schema?.Type.GetProperty("Data")?.GetValue(null)
                is XSharp.Enemies.Common.EnemyDefinition { HasSpriteBody: false };
            if (invisibleReceiver && image != null)
                throw new InvalidOperationException("Invisible map receiver has a fictitious sprite: " + item.ClassName);
            if (image != null)
            {
                bool visible = false;
                for (int y = 0; y < image.Bitmap.Height && !visible; y++)
                    for (int x = 0; x < image.Bitmap.Width && !visible; x++)
                        visible = image.Bitmap.GetPixel(x, y).A != 0;
                if (!visible)
                    throw new InvalidOperationException("Idle preview contains no visible pixels: " + item.ClassName);
                drawn++;
            }
            if (item.Art != null && image == null && !invisibleReceiver)
                throw new InvalidOperationException("Native idle preview is missing: " + item.ClassName);
            report.Add(new
            {
                item.ClassName,
                Type = item.Schema?.Type.FullName,
                HasSpriteBody = !invisibleReceiver,
                Drawn = image != null
            });
        }
        File.WriteAllText(Path.Combine(Path.GetTempPath(), "xsharp-editor-sprite-coverage.json"), JsonSerializer.Serialize(new
        {
            Drawn = drawn,
            Classes = report,
            form.entitySprites!.Diagnostics
        }, LevelProject.JsonOptions));
        if (form.entitySprites!.Diagnostics.Count != 0)
            throw new InvalidOperationException(string.Join("\n", form.entitySprites.Diagnostics));
        if (drawn < 100)
            throw new InvalidOperationException("Incomplete entity sprite presentation coverage: " + drawn);
        RunRabbitPlacementSmoke(form);
        var scriver = form.catalog.Single(c => c.ClassName == "enemy_scriver");
        var enemy = new ProjectEntity { ClassName = scriver.ClassName, X = 240, Y = 80 };
        form.document.AddEntity(enemy, scriver.Definition);
        if (form.document.Project.EntityClasses.All(c => c.Name != "enemy_scriver"))
            throw new InvalidOperationException("Named class placement omitted its adapter.");
        var inspector = new EntityInspector(form.document, enemy.Id, scriver.Schema);
        var properties = inspector.GetProperties();
        if (new[] { "Subtype", "Subid", "NativeEventPlacement", "id", "subid", "game" }.Any(p => properties[p] != null))
            throw new InvalidOperationException("Native adapter internals leaked into the inspector.");
        if (properties["FacesRight"]!.GetValue(inspector) is not false)
            throw new InvalidOperationException("Initial facing decoding failed.");
        properties["FacesRight"]!.SetValue(inspector, true);
        properties["WaitForProximity"]!.SetValue(inspector, true);
        var updated = form.document.Project.Entities.Single(e => e.Id == enemy.Id);
        var runtime = EntityClassKeyValues.RuntimeProperties(updated, scriver.Definition);
        if (runtime.ContainsKey("subid") || !runtime["FacesRight"]!.GetValue<bool>() || !runtime["WaitForProximity"]!.GetValue<bool>())
            throw new InvalidOperationException("Scriver placement omitted its semantic settings.");
        form.document.Undo();
        if (properties["WaitForProximity"]!.GetValue(inspector) is not false)
            throw new InvalidOperationException("Behavior editing did not undo.");
        form.document.Redo();
        // Legacy imports without an explicit game use the project context to translate the original flags.
        var imported = new LevelProject { Metadata = new() { ["game"] = "X2" }, Entities = [new() { ClassName = "original_object", Properties = new() { ["id"] = 9, ["subid"] = 0xC1 } }] };
        EditorCatalog.ResolveImportedClasses(imported, form.catalog);
        if (imported.Entities[0].ClassName != "enemy_scriver" || imported.Entities[0].Properties.ContainsKey("subid") ||
            imported.Entities[0].RuntimeProperties["subid"]?.GetValue<int>() != 0xC1 ||
            !imported.Entities[0].Properties["FacesRight"]!.GetValue<bool>() || !imported.Entities[0].Properties["WaitForProximity"]!.GetValue<bool>())
            throw new InvalidOperationException("Contextual native import did not preserve the original flags.");
        var penguin = new LevelProject { Metadata = new() { ["game"] = "X1" }, Entities = new[] { 0x0B, 0x19, 0x51, 0x53 }.Select(id => new ProjectEntity { ClassName = "original_object", Properties = new() { ["id"] = id, ["subid"] = 0 } }).ToList() };
        EditorCatalog.ResolveImportedClasses(penguin, form.catalog);
        if (!penguin.Entities.Select(e => e.ClassName).SequenceEqual(new[] { "enemy_axe_max", "enemy_bomb_been", "enemy_raybit", "enemy_snow_shooter" }) || penguin.Entities.Any(e => form.entitySprites.Get(e, penguin) == null))
            throw new InvalidOperationException("Legacy Chill Penguin actors were not resolved to named sprite previews.");
        var cannon = new LevelProject
        {
            Metadata = new() { ["game"] = "X3" },
            Entities = [new() { ClassName = "original_object", Properties = new() { ["id"] = 8, ["subid"] = 0x81 } }]
        };
        EditorCatalog.ResolveImportedClasses(cannon, form.catalog);
        var banger = cannon.Entities.Single();
        var adapter = cannon.EntityClasses.Single(d => d.Name == "enemy_notor_banger");
        const string preserve = "wait_offscreen_in_same_object_set";
        if (EntityClassKeyValues.Value(banger, adapter, adapter.KeyValues.Single(k => k.Name == preserve)) is not true)
            throw new InvalidOperationException("Notor Banger lost its offscreen wait flag on import.");
        banger.Properties[preserve] = false;
        if (EntityClassKeyValues.RuntimeProperties(banger, adapter)["subid"]!.GetValue<int>() != 1)
            throw new InvalidOperationException("Changing Notor Banger retention affected its jump flag.");
        var soldier = new ProjectEntity { ClassName = "enemy_armor_soldier" };
        var armoredSoldier = new ProjectEntity { ClassName = soldier.ClassName, Properties = new() { ["starts_armored"] = true } };
        if (form.entitySprites.Get(soldier, project)?.Bitmap.Height >= form.entitySprites.Get(armoredSoldier, project)?.Bitmap.Height)
            throw new InvalidOperationException("Armor Soldier pilot preview did not follow the armored property.");
        foreach (string name in new[] { "small_health_recover", "big_health_recover", "small_ammo_recover", "big_ammo_recover", "life_up", "heart_tank", "sub_tank", "boss_door", "vehicle_ride_armor" })
            if (form.entitySprites.Get(new ProjectEntity { ClassName = name }, project) == null)
                throw new InvalidOperationException("Object preview is missing: " + name);
        if (form.entitySprites.Get(new ProjectEntity { ClassName = "func_lift_platform", Properties = new() { ["route"] = "Left, right" } }, project) == null)
            throw new InvalidOperationException("Route-specific platform preview is missing.");
        var liftMap = new LevelProject
        {
            Metadata = new() { ["game"] = "X3", ["stageId"] = 5 },
            Entities = [new ProjectEntity { ClassName = "original_object", Properties = new() { ["id"] = 38, ["subid"] = 132 } }]
        };
        EditorCatalog.ResolveImportedClasses(liftMap, form.catalog);
        var lift = liftMap.Entities.Single();
        if (lift.ClassName != "func_vertical_lift" || lift.Properties.ContainsKey("subid") ||
            lift.Properties["Travel"]!.GetValue<int>() != 280 || !lift.Properties["RequiresProgress"]!.GetValue<bool>() ||
            form.entitySprites.Get(lift, liftMap)?.Bitmap.Width != 64)
            throw new InvalidOperationException("Catfish lift properties or sprite missing.");
        lift.Properties["Narrow"] = true;
        if (form.entitySprites.Get(lift, liftMap)?.Bitmap.Width != 36)
            throw new InvalidOperationException("Narrow lift preview did not follow the property.");
        // Keep a representative source map for an isolated desktop inspection.
        form.document.AddEntity(new ProjectEntity { ClassName = "vehicle_ride_armor", X = 120, Y = 128 }, form.catalog.Single(c => c.ClassName == "vehicle_ride_armor").Definition);
        string visual = Path.Combine(Path.GetTempPath(), "xsharp-editor-classes-visual/Entities.xproject");
        form.document.Save(visual);
        form.document.Save();
        form.document.Build(Path.Combine(Path.GetTempPath(), "xsharp-editor-named-classes-smoke.xlevel"));
    }

    private static void RunRabbitPlacementSmoke(LevelEditorForm form)
    {
        const string rabbit = "vehicle_rabbit_ride_armor", pilot = "enemy_rideroid_g";
        var map = new LevelProject
        {
            Metadata = new() { ["game"] = "X2" },
            Entities =
            [
                new() { ClassName = "original_object", Properties = new() { ["id"] = 47, ["subid"] = 0 } },
                new() { ClassName = "original_object", Properties = new() { ["id"] = 47, ["subid"] = 1 } },
                new() { ClassName = "original_object", Properties = new() { ["id"] = 47, ["subid"] = 128 } },
                new() { ClassName = pilot, RuntimeProperties = new() { ["subid"] = 1 }, X = 800, Y = 1696 },
                new() { ClassName = "original_object", Properties = new() { ["id"] = 47, ["subid"] = 2 } }
            ],
            EntityClasses =
            [
                new() { Name = pilot, RuntimeClass = "original_object", Defaults = new() { ["game"] = "X2", ["id"] = 47, ["subid"] = 0 } }
            ]
        };
        var vehicle = form.catalog.Single(c => c.ClassName == rabbit);
        if (vehicle.Group != "X2/Objects" || vehicle.Definition?.RuntimeClass != rabbit ||
            vehicle.Definition.Defaults["OffsetFromApproach"]?.GetValue<bool>() != false)
            throw new InvalidOperationException("A newly authored Rabbit must use its exact position.");
        EditorCatalog.ResolveImportedClasses(map, form.catalog);
        EditorCatalog.ResolveImportedClasses(map, form.catalog);
        if (!map.Entities.Select(e => e.ClassName).SequenceEqual(new[] { pilot, rabbit, pilot, rabbit, "original_object" }) ||
            map.Entities[3].X != 800 || map.Entities[3].Y != 1696 || map.Entities[4].Properties["subid"]?.GetValue<int>() != 2)
            throw new InvalidOperationException("X2 pilot and vehicle imports lost their roles or markers.");
        foreach (var entity in map.Entities.Take(4))
        {
            var definition = map.EntityClasses.Single(c => c.Name == entity.ClassName);
            var values = EntityClassKeyValues.RuntimeProperties(entity, definition);
            if (definition.RuntimeClass != entity.ClassName || new[] { "game", "id", "subid" }.Any(values.ContainsKey) ||
                (entity.ClassName == rabbit ? values["OffsetFromApproach"]?.GetValue<bool>() != true :
                 values["StartsMounted"]?.GetValue<bool>() != (entity == map.Entities[2])))
                throw new InvalidOperationException("An X2 placement lost its semantic properties.");
        }
        var image = form.entitySprites!.Get(map.Entities[1], map);
        var idle = XSharp.Objects.X2.RabbitRideArmorVisuals.Idle;
        if (image == null || image.Bitmap.Width != idle.Width || image.Bitmap.Height != idle.Height ||
            image.PivotX != idle.PivotX || image.PivotY != idle.PivotY || image.Bitmap.GetPixel(0, 0).A != 0)
            throw new InvalidOperationException("Rabbit preview lost the idle frame, pivot or transparency.");
        var onFoot = form.entitySprites.Get(map.Entities[0], map);
        var mounted = form.entitySprites.Get(map.Entities[2], map);
        if (onFoot == null || mounted == null || onFoot.Bitmap.Height >= mounted.Bitmap.Height)
            throw new InvalidOperationException("Rideroid G preview does not reflect StartsMounted.");
    }

    private sealed class AudioPropertyProbe : XSharp.Engine.Entities.Logical.LogicalEntity
    {
        [XSharp.Engine.Entities.AudioAsset, XSharp.Engine.Entities.Property("audio_path")] public string Clip { get; set; } = "";
    }
    private static void RunEntityAudioSmoke(LevelEditorForm form)
    {
        void Need(bool value, string message)
        {
            if (!value)
                throw new InvalidOperationException(message);
        }
        var document = form.document!;
        string? levelMusic = document.Project.Metadata["music"]?.ToJsonString();
        form.catalogCategory.SelectedItem = "Engine/Audio";
        form.FilterCatalog();
        form.catalogList.SelectedItem = form.catalog.Single(c => c.ClassName == "ambient_generic");
        form.PlaceEntity(new(100, 100));
        var entity = form.Selected!;
        var fields = (EntityInspector) form.inspector.SelectedObject!;
        var file = fields.GetProperties()["file"]!;
        Need(file.GetEditor(typeof(System.Drawing.Design.UITypeEditor)) is EntityAudioAssetEditor, "Ambient file has no audio picker.");
        Need(fields.GetProperties()["SoundName"] == null, "Runtime cache name should not be offered as an unset file selector.");
        file.SetValue(fields, "Native/X1/Sfx/Common/test.flac");
        var changed = document.Project.Entities.Single(e => e.Id == entity.Id);
        Need(changed.Properties["name"]!.ToString().Contains(entity.Id.ToString("N")), "Entity cache identity was not assigned.");
        Need(document.Project.Metadata["music"]?.ToJsonString() == levelMusic, "Selecting an entity sound changed level music.");
        document.Undo();
        Need(document.Project.Entities.Single(e => e.Id == entity.Id).Properties["file"]!.GetValue<string>() == "", "Entity audio selection was not a single undo.");
        document.Redo();
        var custom = new ProjectEntity { ClassName = "point_console", Properties = new() { ["message"] = "Probe" } };
        document.AddEntity(custom);
        var inspector = new EntityInspector(document, custom.Id, EntitySchema.Describe("point_console", typeof(AudioPropertyProbe)));
        Need(inspector.GetProperties()["audio_path"]!.GetEditor(typeof(System.Drawing.Design.UITypeEditor)) is EntityAudioAssetEditor, "Attributed/aliased audio paths did not get the same picker.");
        inspector.GetProperties()["audio_path"]!.SetValue(inspector, "Custom/clip.wav");
        Need(document.Project.Entities.Single(e => e.Id == custom.Id).Properties["audio_path"]!.GetValue<string>() == "Custom/clip.wav", "Audio property alias was not persisted.");
        Need(inspector.GetProperties()["targetname"]!.GetEditor(typeof(System.Drawing.Design.UITypeEditor)) == null, "Unrelated strings received an audio picker.");
        document.RemoveEntity(custom.Id);
        document.Save();
        var reopened = MapDocument.Open(document.FilePath);
        ProjectCompiler.Compile(reopened.Project, reopened.Assets);
        Need(reopened.Project.Entities.Single(e => e.Id == entity.Id).Properties["file"]!.GetValue<string>() == "Native/X1/Sfx/Common/test.flac", "Entity audio selection was not persisted.");
        form.SelectEntity(null);
    }

    private static void RunSettingsSmoke(LevelEditorForm form)
    {
        void Need(bool value, string message)
        {
            if (!value)
                throw new InvalidOperationException(message);
        }
        var document = form.document!;
        form.OpenSettings(false);
        var metadata = (LevelSettingsInspector) form.inspector.SelectedObject!;
        void CheckLayer(LevelSettingsInspector view, string key)
        {
            var layer = view.GetProperties()[key]!;
            Need(layer.PropertyType == typeof(SpriteLayerMode) && layer.Converter.GetStandardValuesExclusive(),
                "Missing sprite layer dropdown for " + key);
            layer.SetValue(view, SpriteLayerMode.AboveHighTiles);
            Need(layer.GetValue(view) is SpriteLayerMode.AboveHighTiles, "The layer was not saved for " + key);
            layer.SetValue(view, SpriteLayerMode.Automatic);
            Need(layer.GetValue(view) is SpriteLayerMode.Automatic, "The layer was not reset for " + key);
        }
        CheckLayer(metadata, "playerLayer");
        CheckLayer(metadata, "actorLayer");
        metadata.GetProperties()["Project name"]!.SetValue(metadata, "Visual settings smoke");
        var music = (LevelSettingsInspector) metadata.GetProperties()["music"]!.GetValue(metadata)!;
        Need(music.GetProperties()["file"]!.GetEditor(typeof(System.Drawing.Design.UITypeEditor)) is MusicAssetEditor, "Music file property is missing its visual asset picker.");
        music.GetProperties()["file"]!.SetValue(music, "OST/test.flac");
        music.GetProperties()["loopTime"]!.SetValue(music, 3d);
        music.GetProperties()["stopTime"]!.SetValue(music, 20d);
        Need(document.Project.Name == "Visual settings smoke" && document.Project.Metadata["music"]!["loopTime"]!.GetValue<double>() == 3, "Visual metadata/music edits were not applied.");
        form.OpenSettings(true);
        form.AddCheckpoint(true);
        Need(document.Project.Checkpoints.Count == 2 && form.canvas.SelectedCheckpoint == 1, "Checkpoint duplicate/tree selection failed.");
        form.RemoveCheckpoint();
        Need(document.Project.Checkpoints.Count == 1, "Checkpoint remove failed.");
        document.Undo();
        form.RefreshDocument();
        Need(document.Project.Checkpoints.Count == 2, "Checkpoint remove was not undoable.");
        foreach (string className in new[] { "trigger_checkpoint", "trigger_checkpoint_once", "trigger_checkpoint_splitter" })
        {
            bool imported = className == "trigger_checkpoint";
            var marker = new ProjectEntity { ClassName = className };
            if (imported) marker.Properties["id"] = 0;
            document.AddEntity(marker);
            var inspector = new EntityInspector(document, marker.Id, form.catalog.Single(item => item.ClassName == className).Schema);
            string key = imported ? "id" : "Checkpoint";
            var field = inspector.GetProperties()[key]!;
            Need(field.Converter.GetStandardValues()!.Cast<string>().SequenceEqual(new[] { "0", "1" }) &&
                field.Converter.GetStandardValuesExclusive() == imported, "Checkpoint choices do not match the level.");
            field.SetValue(inspector, "1");
            var point = document.Project.Entities.Single(e => e.Id == marker.Id).Properties[key]!;
            Need(point.ToString() == "1" && (!imported || point.GetValue<int>() == 1 && !field.CanResetValue(inspector)),
                "Checkpoint selection did not persist in the expected format.");
            document.Undo();
            document.Undo();
        }
        form.settingsSelection = new("checkpoint", 1);
        form.RefreshDocument();
        var checkpoint = (LevelSettingsInspector) form.inspector.SelectedObject!;
        CheckLayer(checkpoint, "playerLayer");
        var spawn = (LevelSettingsInspector) checkpoint.GetProperties()["spawn"]!.GetValue(checkpoint)!;
        spawn.GetProperties()["x"]!.SetValue(spawn, 96d);
        Need(LevelSettingsEditor.Number(document.Project.Checkpoints[1]!["spawn"]!["x"]) == 96, "Nested point editing failed.");
        LevelSettingsEditor.SetBounds(document, 1, null, new(16, 16, 256, 224));
        var canvas = form.canvas;
        canvas.ViewAt(0, 0);
        canvas.Tool = MapTool.CameraBounds;
        canvas.CreateControl();
        Point Screen(double x, double y) => new((int)System.Math.Round(canvas.Offset.X + x * canvas.Zoom), (int)System.Math.Round(canvas.Offset.Y + y * canvas.Zoom));
        void Mouse(string method, Point point) => typeof(MapCanvas).GetMethod(method, System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!
            .Invoke(canvas, [new MouseEventArgs(MouseButtons.Left, 1, point.X, point.Y, 0)]);
        var before = LevelSettingsEditor.Bounds(document.Project.Checkpoints[1]!["boundingBox"]);
        Mouse("OnMouseDown", Screen(272, 128));
        Mouse("OnMouseMove", Screen(288, 128));
        Mouse("OnMouseMove", Screen(304, 128));
        Need(LevelSettingsEditor.Bounds(document.Project.Checkpoints[1]!["boundingBox"]) == before, "Camera preview mutated persisted state before release.");
        Mouse("OnMouseUp", Screen(304, 128));
        Need(LevelSettingsEditor.Bounds(document.Project.Checkpoints[1]!["boundingBox"]).Width == 288, "Camera resize gesture failed.");
        document.Undo();
        Need(LevelSettingsEditor.Bounds(document.Project.Checkpoints[1]!["boundingBox"]) == before, "Camera gesture was not a single undo step.");
        Mouse("OnMouseDown", Screen(272, 128));
        Mouse("OnMouseMove", Screen(320, 128));
        typeof(MapCanvas).GetMethod("ProcessCmdKey", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!.Invoke(canvas, [new Message(), Keys.Escape]);
        Mouse("OnMouseUp", Screen(320, 128));
        Need(LevelSettingsEditor.Bounds(document.Project.Checkpoints[1]!["boundingBox"]) == before, "Escape did not cancel the camera preview.");
        Mouse("OnMouseDown", Screen(80, 80));
        Mouse("OnMouseMove", Screen(104, 96));
        Mouse("OnMouseUp", Screen(104, 96));
        Need(LevelSettingsEditor.Bounds(document.Project.Checkpoints[1]!["boundingBox"]) == before with
        {
            X = 40,
            Y = 32
        }, "Camera move gesture changed the region's size.");
        document.Undo();
        Mouse("OnMouseDown", Screen(400, 304));
        Mouse("OnMouseMove", Screen(600, 480));
        Mouse("OnMouseUp", Screen(600, 480));
        Need(LevelSettingsEditor.Bounds(document.Project.Checkpoints[1]!["boundingBox"]) == new CameraRegion(400, 304, 256, 224), "Drawing replacement camera limits failed.");
        document.Undo();
        canvas.FitCameraRegion();
        Need(canvas.Offset.X + before.X * canvas.Zoom >= 23 && canvas.Offset.Y + before.Y * canvas.Zoom >= 23, $"Fit limits did not frame the region: size={canvas.Size}, zoom={canvas.Zoom}, offset={canvas.Offset}, parent={canvas.Parent?.Size}.");
        canvas.Tool = MapTool.CheckpointSpawn;
        Mouse("OnMouseDown", Screen(80, 64));
        Need(LevelSettingsEditor.Number(document.Project.Checkpoints[1]!["spawn"]!["x"]) == 80, "Checkpoint spawn placement failed.");
        canvas.Tool = MapTool.CheckpointCamera;
        Mouse("OnMouseDown", Screen(32, 24));
        Need(LevelSettingsEditor.Number(document.Project.Checkpoints[1]!["camera"]!["y"]) == 24, $"Checkpoint camera placement failed: {document.Project.Checkpoints[1]!["camera"]}; checkpoint={canvas.SelectedCheckpoint}; layer={canvas.Layer?.Name}; world={canvas.World(Screen(32,24))}; zoom={canvas.Zoom}; offset={canvas.Offset}.");
        form.AddCameraLock();
        form.AddCameraExtension(false);
        Need(document.Project.Entities.Single(e => e.Id == form.settingsSelection.Trigger).Properties["extensions"]!.AsArray().Count == 1, "Camera extension editing failed.");
        document.Save();
        var reopened = MapDocument.Open(document.FilePath);
        Need(reopened.Project.Name == document.Project.Name && System.Text.Json.Nodes.JsonNode.DeepEquals(reopened.Project.Checkpoints, document.Project.Checkpoints), "Visual settings did not survive save/reopen.");
        ProjectCompiler.Compile(reopened.Project, reopened.Assets);
        // Imported packages encode fixed coordinates as strings; opening/painting must accept them too.
        document.Project.Metadata["camera"] = new System.Text.Json.Nodes.JsonObject { ["x"] = "0", ["y"] = "0" };
        document.Project.Metadata["spawn"] = new System.Text.Json.Nodes.JsonObject { ["x"] = "64", ["y"] = "112" };
        document.Save();
        form.LoadProject(document.FilePath);
        using var frame = new Bitmap(form.Width, form.Height);
        form.DrawToBitmap(frame, new Rectangle(0, 0, frame.Width, frame.Height));
    }
}
