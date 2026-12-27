using System.Reflection;
using System.Text.Json.Nodes;
using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private static void RunNativePalettePreviewSmoke(string root)
    {
        string path = Path.Combine(root, "PaletteCrossing.xproject");
        ProjectTemplate.Create(path, "Palette crossing", 208, 96, "X3");
        var doc = MapDocument.Open(path);
        var project = doc.Project;
        var level = project.Metadata;
        level["stageId"] = 1;
        level["id"] = "X3/01";
        level["sourceSha1"] = "B226F7EC59283B05C1E276E2F433893F45027CAC";
        level["nativeControllers"] = true;
        doc.Assets["events/native.json"] = "[]"u8.ToArray();
        var cp = project.Checkpoints[0]!;
        cp["objectTile"] = 5;
        cp["palette"] = 2;
        void Marker(int x, string property, int forward, int backward) => project.Entities.Add(new()
        {
            ClassName = "trigger_change_dynamic_property", X = x, Y = 1408,
            Properties = new() { ["prop"] = property, ["forward"] = forward, ["backward"] = backward }
        });
        Marker(2880, "objectTile", 5, 4);
        Marker(2944, "palette", 2, 1);
        Marker(3000, "palette", 1, 2);

        // Distinguishable colors for the top two cells, even when the requested
        // state aliases a previous snapshot. No animation is needed for retention.
        const string mapEntry = "tilemaps/terrain.json";
        var map = ProjectStorage.ReadJsonAsset(doc.Assets[mapEntry]);
        var row = map["maps"]![1]!["cells"]![0]!;
        row[0]!["palette"] = 4;
        row[1]!["palette"] = 5;
        doc.Assets[mapEntry] = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(map);
        var index = new JsonArray();
        void Snapshot(int obj, int selector, int red)
        {
            string entry = $"resources/snapshots/{obj}-{selector}.xlevel";
            index.Add(new JsonObject { ["objectTile"] = obj, ["backgroundTile"] = 0, ["palette"] = selector, ["path"] = entry });
            var colors = new JsonArray();
            for (int i = 0; i < 256; i++) colors.Add($"#FF0000{red:X2}");
            using var bytes = new MemoryStream();
            using (var archive = new System.IO.Compression.ZipArchive(bytes, System.IO.Compression.ZipArchiveMode.Create, true))
            using (var output = archive.CreateEntry("palettes/terrain.json").Open())
                System.Text.Json.JsonSerializer.Serialize(output, new { name = "TerrainPalette", colors });
            doc.Assets[entry] = bytes.ToArray();
        }
        Snapshot(5, 2, 20);
        Snapshot(5, 1, 10);
        Snapshot(4, 1, 40);
        doc.Assets["resources/index.json"] = System.Text.Json.JsonSerializer.SerializeToUtf8Bytes(index);
        using var images = new MapImages(doc);
        using var canvas = new MapCanvas { Document = doc, Images = images, PreviewCamera = true };
        var move = typeof(MapCanvas).GetMethod("MovePreview", BindingFlags.Instance | BindingFlags.NonPublic)!;
        void Step(int x, int retained, int written)
        {
            move.Invoke(canvas, [new Point(x, 1408)]);
            foreach (bool back in new[] { false, true })
            {
                var image = images.Get("ForegroundTilemap", 1, background: back)!;
                if (image.GetPixel(0, 0).R != retained || image.GetPixel(8, 0).R != written)
                    throw new InvalidOperationException($"Wrong retained row 4 or written row 5 at X={x}, background={back}.");
            }
        }
        canvas.ResetPreview();
        Step(2944, 20, 20);
        Step(2943, 20, 10);
        Step(2879, 20, 10);
        Step(2880, 20, 10);
        Step(2944, 20, 20);
        Step(2943, 20, 10);
        canvas.ResetPreview();
        Step(2943, 20, 20);
        cp["palette"] = 1;
        canvas.ResetPreview();
        Step(2943, 10, 10);
        Step(3000, 20, 10); // Two events in a single move end on the incoming selector.
        canvas.ResetPreview();
        Step(2943, 10, 10); // The snapshot path did not change.
        level["nativeControllers"] = false;
        canvas.ResetPreview();
        Step(2943, 10, 10);
        Step(2944, 20, 20);
        Step(2943, 10, 10);
        if (doc.Dirty) throw new InvalidOperationException("Preview changed the authored project.");
    }

    private static void RunCameraPreviewSmoke(string root)
    {
        RunNativePalettePreviewSmoke(root);
        void Need(bool value, string message) { if (!value) throw new InvalidOperationException(message); }
        string path = Path.Combine(root, "Camera.xproject");
        ProjectTemplate.Create(path, "Camera preview", 64, 32);
        using var form = new LevelEditorForm(null, new RecentProjectStore(Path.Combine(root, "camera-recent.json")));
        form.catalog = EditorCatalog.Load(); form.LoadProject(path);
        RunMapAnimationSmoke(root, form.catalog);
        var doc = form.document!; var project = doc.Project; var canvas = form.canvas;
        Need(CameraPreview.TriggerBounds(new ProjectEntity { ClassName = "trigger_checkpoint", X = 500, Y = 200 }) == new CameraRegion(500, 88, 128, 224), "Imported checkpoint trigger has no runtime-sized bounds.");
        Need(canvas.TriggerBounds && canvas.ShowConnections && canvas.ShowEntities && canvas.Tool == MapTool.Select, "Default editor presentation changed.");
        var animation = new ProjectEntity { ClassName = "env_palette_animation",
            Properties = new() { ["Program"] = "animations/probe.json", ["AffectBackground"] = false } };
        project.Entities.Add(animation);
        var probeBytes = doc.Assets["animations/probe.json"] = """{"FirstColor":2,"LoopFrame":0,"Frames":[{"Duration":2,"Colors":[31]},{"Duration":1,"Colors":[31744]}]}"""u8.ToArray();
        var images = form.images!;
        var staticTile = images.Get("ForegroundTilemap", 1)!;
        canvas.PreviewCamera = true;
        canvas.ResetPreview();
        Need(images.AdvanceAnimation(canvas.Preview, canvas.Surface, 1), "Missing first palette update.");
        var red = images.Get("ForegroundTilemap", 1, background: false)!;
        Need(red.GetPixel(0, 0).R == 248, "Animated foreground has the wrong channel order.");
        Need(images.Get("ForegroundTilemap", 1, background: true)!.GetPixel(0, 0) == staticTile.GetPixel(0, 0), "Preview leaked into background.");
        Need(!images.AdvanceAnimation(canvas.Preview, canvas.Surface, 1) &&
            ReferenceEquals(red, images.Get("ForegroundTilemap", 1, background: false)), "Unchanged frame discarded its bitmap.");
        Need(images.AdvanceAnimation(canvas.Preview, canvas.Surface, 1) &&
            images.Get("ForegroundTilemap", 1, background: false)!.GetPixel(0, 0).B == 248, "Animated bitmap did not refresh.");
        canvas.PreviewCamera = false;
        Need(ReferenceEquals(staticTile, images.Get("ForegroundTilemap", 1)), "Animation replaced the static tile browser image.");
        project.Entities.Remove(animation);
        doc.Assets.Remove("animations/probe.json");
        var cameraLock = new ProjectEntity { ClassName = "trigger_camera_lock", X = 300, Y = 0, Properties = new() {
            ["boundingBox"] = LevelSettingsEditor.Box(new(300, 0, 20, 512)),
            ["extensions"] = new JsonArray(ProjectTemplate.Position(-54, 0), ProjectTemplate.Position(458, 0)) } };
        var vertical = new ProjectEntity { ClassName = "trigger_change_dynamic_property", X = 200, Y = 220, Properties = new() { ["orientation"] = "vertical", ["prop"] = "palette", ["forward"] = 1, ["backward"] = 2 } };
        var horizontal = new ProjectEntity { ClassName = "trigger_splitter", X = 400, Y = 220, Properties = new() { ["Orientation"] = "HORIZONTAL" } };
        project.Entities.AddRange([cameraLock, vertical, horizontal]);
        canvas.ResetPreview();
        Need(canvas.Preview.SelectedLock(project, cameraLock) == new CameraRegion(256, 0, 512, 512), "Selected lock conflates activation box and camera limits.");
        canvas.Preview.MoveTarget(project, 100, 200); canvas.Preview.MoveTarget(project, 600, 200);
        Need(canvas.Preview.LastTrigger == cameraLock.Id && canvas.Preview.Bounds == new CameraRegion(256, 0, 512, 512), "Fast movement skipped a thin camera trigger.");
        Need(canvas.Preview.View.X == 472, "Camera did not clamp relative to the selected checkpoint limits.");
        var cp = project.Checkpoints[0]!;
        cp["camera"] = ProjectTemplate.Position(20, 40); cp["background"] = ProjectTemplate.Position(80, 60);
        var source = canvas.Preview.BackgroundSource(project);
        Need(source.X == (canvas.Preview.View.X - 20) / 2 + 80 && source.Y == (canvas.Preview.View.Y - 40) / 2 + 60, "Background parallax differs from BackgroundLayout.Render.");
        cp["scroll"] = 18;
        Need(canvas.Preview.BackgroundSource(project) == canvas.Preview.View && canvas.Preview.RepeatsBackground(project), "Background fixed-scroll/repetition flags were ignored.");
        Need(canvas.Preview.Resources.Palette == 1, "Forward dynamic property crossing was not applied.");
        canvas.Preview.MoveTarget(project, 100, 200);
        Need(canvas.Preview.Resources.Palette == 2, "Backward dynamic property crossing was not applied.");
        canvas.Preview.MoveTarget(project, 100, 500); canvas.Preview.MoveTarget(project, 600, 500);
        Need(canvas.Preview.Resources.Palette == 2, "Dynamic property activated outside its hitbox extent.");
        string paletteEntry = doc.Assets.Keys.First(k => k.StartsWith("palettes/"));
        var palette = ProjectStorage.ReadJsonAsset(doc.Assets[paletteEntry]);
        foreach (var color in palette["colors"]!.AsArray().Select((_, i) => i).ToArray()) palette["colors"]![color] = "#FF00FF00";
        using (var bytes = new MemoryStream())
        {
            using (var archive = new System.IO.Compression.ZipArchive(bytes, System.IO.Compression.ZipArchiveMode.Create, true))
            using (var output = archive.CreateEntry(paletteEntry).Open())
            { var data = System.Text.Encoding.UTF8.GetBytes(palette.ToJsonString()); output.Write(data); }
            doc.Assets["resources/snapshots/preview.xlevel"] = bytes.ToArray();
        }
        doc.Assets["resources/index.json"] = System.Text.Encoding.UTF8.GetBytes("[{\"objectTile\":0,\"backgroundTile\":0,\"palette\":1,\"path\":\"resources/snapshots/preview.xlevel\"}]");
        using (var previewImages = new MapImages(doc))
        {
            string mapName = project.Layers[0].Tilemap;
            var beforePixels = previewImages.Preview(mapName).Pixels(1);
            previewImages.SelectResources(new(0, 0, 1));
            Need(!beforePixels.SequenceEqual(previewImages.Preview(mapName).Pixels(1)), "Dynamic palette snapshot did not change actual tile pixels.");
            previewImages.SelectResources(null);
            Need(beforePixels.SequenceEqual(previewImages.Preview(mapName).Pixels(1)), "Disabling preview did not restore authored graphics.");
            // A resource change restores authored colors, then live tracks reapply their held frames.
            animation.Properties["PresenceBounds"] = LevelSettingsEditor.Box(new(0, 0, 256, 512));
            project.Entities.Add(animation);
            doc.Assets["animations/probe.json"] = probeBytes;
            var probe = new CameraPreview();
            probe.Reset(project);
            probe.MoveTarget(project, 128, 120);
            previewImages.AdvanceAnimation(probe, canvas.Surface, 1);
            Color Pixel() => previewImages.Get(mapName, 1, background: false)!.GetPixel(0, 0);
            Need(Pixel().R == 248, "Palette probe did not start.");
            previewImages.SelectResources(new(0, 0, 1));
            Need(Pixel().R == 248, "Resource switch lost the held frame.");
            previewImages.AdvanceAnimation(probe, canvas.Surface, 2);
            Need(Pixel().B == 248, "Resource switch restarted the palette clock.");
            probe.MoveTarget(project, 400, 120);
            previewImages.AdvanceAnimation(probe, canvas.Surface, 1);
            Need(Pixel().B == 248, "Retirement cleared the last write before a resource switch.");
            previewImages.SelectResources(null);
            Need(Pixel() == staticTile.GetPixel(0, 0), "Retired animation leaked into the restored base palette.");
            project.Entities.Remove(animation);
            doc.Assets.Remove("animations/probe.json");
            previewImages.SelectResources(new(0, 0, 999));
            Need(previewImages.PreviewWarning != null, "Missing resource state has no visible warning.");
        }
        canvas.Preview.Resize(384, 224); canvas.ResetPreview();
        Need(canvas.Preview.View.Width == 384, "Wide camera viewport was ignored.");
        Need(canvas.IsSplitter(vertical) && canvas.IsSplitter(horizontal), "Splitter inheritance was not detected.");
        var vl = canvas.SplitterLine(vertical); var hl = canvas.SplitterLine(horizontal);
        Need(vl.Start.X == vl.End.X && vl.End.Y - vl.Start.Y == 224 && hl.Start.Y == hl.End.Y && hl.End.X - hl.Start.X == 256, "Splitter line orientation/length differs from runtime activation hitboxes.");
        var target = new ProjectEntity { ClassName = "logic_relay", X = 500, Y = 260, Properties = new() { ["targetname"] = "door_a" } };
        project.Entities.Add(target);
        Need(CameraPreview.ResolveTarget(project, vertical, "door_*").Single() == target && CameraPreview.ResolveTarget(project, vertical, "@" + target.Id.ToString("N")).Single() == target, "Output relationship resolution failed.");
        Need(!CameraPreview.ResolveTarget(project, vertical, "!activator").Any() && !CameraPreview.ResolveTarget(project, vertical, "missing").Any(), "Dynamic or missing targets produced invented arrows.");
        var anchor = new ProjectEntity { ClassName = "info_landmark", Properties = new() { ["targetname"] = "entrance" } };
        var exit = new ProjectEntity { ClassName = "info_teleport_destination", Properties = new() { ["targetname"] = "door_b" } };
        var teleport = new ProjectEntity { ClassName = "trigger_teleport", Properties = new() { ["target"] = "door_*", ["Landmark"] = "entrance" } };
        project.Entities.AddRange([anchor, exit, teleport]);
        var links = form.entitySprites!.ReferenceTargets(teleport, project).ToArray();
        Need(links.Length == 2 && links.Contains(target) && links.Contains(anchor), "Teleport must link its first target and landmark.");
        teleport.Properties["target"] = "!caller";
        teleport.Properties["Landmark"] = "!activator";
        Need(!form.entitySprites.ReferenceTargets(teleport, project).Any(), "Runtime teleport references must not draw static links.");
        var named = new ProjectEntity { ClassName = "filter_activator_name", Properties = new() { ["targetname"] = "named", ["FilterName"] = "door_*" } };
        var group = new ProjectEntity { ClassName = "filter_multi", Properties = new() { ["targetname"] = "group", ["Filter05"] = "named" } };
        project.Entities.AddRange([named, group]);
        teleport.Properties["filtername"] = "group";
        Need(form.entitySprites.ReferenceTargets(teleport, project).Single() == group &&
            form.entitySprites.ReferenceTargets(group, project).Single() == named &&
            !form.entitySprites.ReferenceTargets(named, project).Any(), "Filter references and match patterns were confused.");
        project.Entities.RemoveRange(project.Entities.Count - 5, 5);
        vertical.Outputs.Add(new() { Output = "OnTrigger", Target = "door_a", Input = "Trigger" });
        canvas.SelectedEntity = vertical.Id; canvas.ViewAt(80, 100);
        var foreground = canvas.Layer!; var foregroundOffset = canvas.Offset;
        var background = project.Layers.FirstOrDefault(l => l.Name == "BackgroundLayout");
        if (background == null) { background = LevelProject.Clone(foreground); background.Name = "BackgroundLayout"; project.Layers.Add(background); form.layers.Items.Add(background.Name); }
        _ = form.viewportTabs.Handle;
        form.viewportTabs.SelectedTab = form.backgroundView;
        Need(canvas.IsBackground && canvas.Parent == form.backgroundView && canvas.Layer == background, $"Background tab did not switch the editing layer/canvas: layer={canvas.Layer?.Name}, tab={form.viewportTabs.SelectedTab?.Text}, parent={canvas.Parent?.Text}, selected={form.layers.SelectedIndex}.");
        canvas.ViewAt(16, 32); var backgroundOffset = canvas.Offset;
        int original = foreground.Cells[0]; int tile = background.Cells[0] == 1 ? 2 : 1;
        doc.BeginStroke(); doc.Line(background.Name, 0, 0, 0, 0, tile); doc.EndStroke();
        Need(background.Cells[0] == tile && foreground.Cells[0] == original, "Background editing changed foreground cells.");
        doc.Undo(); Need(background.Cells[0] != tile, "Background edit was not undoable.");
        form.viewportTabs.SelectedTab = form.foregroundView;
        Need(canvas.Layer == foreground && canvas.Offset == foregroundOffset, "Foreground navigation was not preserved across tabs.");
        form.viewportTabs.SelectedTab = form.backgroundView;
        Need(canvas.Offset == backgroundOffset, "Background navigation was not preserved across tabs.");
        form.viewportTabs.SelectedTab = form.foregroundView;
        form.SelectTool(MapTool.CameraPreview); canvas.ViewAt(0, 0);
        bool dirty = doc.Dirty;
        Point Screen(double x, double y) => new((int)(canvas.Offset.X + x * canvas.Zoom), (int)(canvas.Offset.Y + y * canvas.Zoom));
        void Mouse(string method, Point p) => typeof(MapCanvas).GetMethod(method, BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(canvas, [new MouseEventArgs(MouseButtons.Left, 1, p.X, p.Y, 0)]);
        Mouse("OnMouseDown", Screen(100, 200)); Mouse("OnMouseMove", Screen(600, 200)); Mouse("OnMouseUp", Screen(600, 200));
        Need(canvas.PreviewCamera && form.cameraPreviewItem.Checked && doc.Dirty == dirty, "Camera preview gesture modified the project or missed UI state.");
        canvas.SelectedEntity = cameraLock.Id;
        using (var bitmap = new Bitmap(canvas.Width, canvas.Height)) { canvas.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size)); bitmap.Save(Path.Combine(Path.GetTempPath(), "xsharp-editor-camera-preview.png")); }
        canvas.SelectedEntity = vertical.Id;
        using (var bitmap = new Bitmap(canvas.Width, canvas.Height)) canvas.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
        form.viewportTabs.SelectedTab = form.backgroundView;
        using (var bitmap = new Bitmap(canvas.Width, canvas.Height)) canvas.DrawToBitmap(bitmap, new Rectangle(Point.Empty, bitmap.Size));
        var screens = new[] { new Rectangle(0, 0, 1920, 1040), new Rectangle(-1280, 0, 1280, 984) };
        var offscreen = WindowStateStore.VisibleBounds(new(9000, -9000, 1400, 900, true), screens);
        Need(screens.Any(s => s.Contains(offscreen)), "Disconnected-monitor bounds remain offscreen.");
        var secondary = WindowStateStore.VisibleBounds(new(-1200, 50, 1000, 700, false), screens);
        Need(secondary.X == -1200 && secondary.Y == 50, "Valid negative monitor coordinates were discarded.");
        var small = WindowStateStore.VisibleBounds(new(int.MaxValue, int.MinValue, int.MaxValue, -1, false), [new(0, 0, 800, 600)]);
        Need(small == new Rectangle(0, 0, 800, 600), "Oversized/corrupt geometry was not bounded to the monitor.");
        var store = new WindowStateStore(Path.Combine(root, "window.json"));
        store.Write(new(-1200, 50, 1000, 700, true)); Need(store.Read() is { Maximized: true, X: -1200 }, "Window state did not round trip.");
        using (var restoredForm = new LevelEditorForm(null, new RecentProjectStore(Path.Combine(root, "window-recent.json")), store))
        {
            Need(restoredForm.StartPosition == FormStartPosition.Manual && restoredForm.WindowState == FormWindowState.Maximized, "Form did not apply persisted maximization.");
            restoredForm.SaveWindowState(); Need(store.Read()!.Maximized, "Saving a hidden maximized form lost maximization.");
        }
        File.WriteAllText(Path.Combine(root, "window.json"), "broken"); Need(store.Read() == null, "Corrupt window state blocked startup.");
        // No test persistence can leak into the real user's window/config files.
        var limits = new CameraLimitsInspector(doc, cameraLock.Id, canvas.Preview);
        var activationBefore = CameraPreview.TriggerBounds(cameraLock);
        limits.GetProperties()["Width"]!.SetValue(limits, 1d);
        limits.GetProperties()["Height"]!.SetValue(limits, -100d);
        var adjusted = canvas.Preview.SelectedLock(project, project.Entities.Single(e => e.Id == cameraLock.Id));
        Need(adjusted.Width >= 384 && adjusted.Height >= 224 && CameraPreview.TriggerBounds(project.Entities.Single(e => e.Id == cameraLock.Id)) == activationBefore, "Minimum camera limits changed the activation box or allowed a smaller viewport.");
        doc.Undo(); doc.Undo();
        var raw = new LevelSettingsInspector(doc, new("trigger", Trigger: cameraLock.Id), ["extensions", "1"], canvas.Preview);
        raw.GetProperties()["x"]!.SetValue(raw, 1d);
        Need(canvas.Preview.SelectedLock(project, project.Entities.Single(e => e.Id == cameraLock.Id)).Width >= 384, "Raw extension edits bypass minimum camera width.");
        doc.Undo(); doc.Save();
    }
}
