using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private static void RunMapAnimationSmoke(string root, IReadOnlyList<CatalogItem> catalog)
    {
        static void Need(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }

        string path = Path.Combine(root, "AnimatedMaps.xproject");
        ProjectTemplate.Create(path, "Animated maps", 32, 16);
        var setup = MapDocument.Open(path);
        var grid = setup.Project.Layers.Single(l => l.Name == "ForegroundLayout");
        grid.Cells[0] = grid.Cells[1] = grid.Cells[2] = 1;
        const string entry = "tilemaps/terrain.json";
        var resource = ProjectStorage.ReadJsonAsset(setup.Assets[entry]);
        resource["maps"]![3]!["collision"] = 0x3B;
        resource["maps"]![3]!["cells"]![0]![0]!["upLayer"] = true;
        setup.Assets[entry] = JsonSerializer.SerializeToUtf8Bytes(resource);
        setup.Project.Entities.Add(new()
        {
            ClassName = "env_map_animation",
            Properties = new()
            {
                ["ReplacementTilemap"] = grid.Tilemap, ["Cells"] = new JsonArray(0, 0, 32, 0),
                ["Frames"] = new JsonArray(1, 50, 3, 100)
            }
        });
        setup.Save();
        var before = File.ReadAllBytes(path);

        using var form = new LevelEditorForm(null, new RecentProjectStore(Path.Combine(root, "animated-recent.json")),
            new WindowStateStore(Path.Combine(root, "animated-window.json")));
        form.catalog = catalog;
        form.LoadProject(path);
        var canvas = form.canvas;
        var images = form.images!;
        var document = form.document!;
        var source = document.Project.Layers.Single(l => l.Name == "ForegroundLayout");
        var original = JsonSerializer.Serialize(document.Project);
        var cached = images.Get(source.Tilemap, 1)!;
        int generation = images.Generation;
        int idle = cached.GetPixel(1, 1).ToArgb();
        int active = images.Get(source.Tilemap, 3)!.GetPixel(1, 1).ToArgb();
        Need(idle != active, "Map animation fixture has no visible frame change.");

        var draw = typeof(MapCanvas).GetMethod("DrawLayoutGrids", BindingFlags.Instance | BindingFlags.NonPublic)!;
        void CheckFrame(int expected)
        {
            using var frame = new Bitmap(48, 16);
            using var graphics = System.Drawing.Graphics.FromImage(frame);
            draw.Invoke(canvas, [new ViewportGraphics(graphics), "ForegroundLayout", Point.Empty, new Point(47, 15)]);
            Need(frame.GetPixel(1, 1).ToArgb() == expected && frame.GetPixel(33, 1).ToArgb() == expected,
                "The foreground viewport missed a frame or priority plane.");
            Need(frame.GetPixel(17, 1).ToArgb() == idle, "A repeated map outside the animation changed.");
        }

        CheckFrame(idle);
        Need(!form.DispatchCanvasShortcut(Keys.P, true) && !form.DispatchCanvasShortcut(Keys.OemPeriod, true),
            "Preview keys were active while preview was off.");
        form.cameraPreviewItem.Checked = true;
        Need(!form.DispatchCanvasShortcut(Keys.P, false) && !form.DispatchCanvasShortcut(Keys.OemPeriod, false),
            "Preview controls intercepted text input.");
        Need(form.DispatchCanvasShortcut(Keys.P, true) && form.pausePreviewItem.Checked && canvas.PreviewPaused &&
            !canvas.PreviewTimerRunning, "Pause did not stop the preview timer.");
        form.stepPreviewItem.PerformClick();
        form.DispatchCanvasShortcut(Keys.OemPeriod, true);
        Need(canvas.PreviewTick == 2, "Step did not advance exactly one tick per input.");
        CheckFrame(idle);
        var clock = images.MapAnimation;
        Need(clock != null, "No foreground animation in camera preview.");
        form.DispatchCanvasShortcut(Keys.OemPeriod, true);
        CheckFrame(active);
        Need(ReferenceEquals(clock, images.MapAnimation) && images.Generation == generation &&
            ReferenceEquals(cached, images.Get(source.Tilemap, 1)), "Playback rebuilt the tile browser or animation.");
        Need(!canvas.PreviewTimerRunning && canvas.PreviewPaused, "Stepping restarted the preview timer.");
        form.DispatchCanvasShortcut(Keys.P, true);
        Need(!canvas.PreviewPaused && canvas.PreviewTick == 3, "Resume discarded the paused frame.");
        form.stepPreviewItem.PerformClick();
        Need(canvas.PreviewPaused && canvas.PreviewTick == 4, "Step during playback did not pause the clock.");
        canvas.ResetPreview();
        Need(canvas.PreviewTick == 0 && canvas.PreviewPaused && images.MapAnimation == null,
            "Reset failed to return a paused preview to its first frame.");
        CheckFrame(idle);
        for (int i = 0; i < 3; i++) form.stepPreviewItem.PerformClick();
        CheckFrame(active);
        form.cameraPreviewItem.Checked = false;
        Need(!canvas.PreviewTimerRunning && !canvas.PreviewPaused && !form.pausePreviewItem.Checked &&
            !form.stepPreviewItem.Enabled && images.MapAnimation == null, "Preview shutdown retained active playback.");
        CheckFrame(idle);
        Need(!document.Dirty && !document.CanUndo && original == JsonSerializer.Serialize(document.Project) &&
            before.AsSpan().SequenceEqual(File.ReadAllBytes(path)), "Playback edited or saved the authored level.");

        // Lazy preview validation runs after the initial project-load diagnostic batch.
        form.cameraPreviewItem.Checked = true;
        form.stepPreviewItem.PerformClick();
        var controller = document.Project.Entities.Single(e => e.ClassName == "env_map_animation");
        document.UpdateEntity(controller.Id, e => e.Properties["Frames"]![1] = 0);
        Need(canvas.PreviewTick == 0 && canvas.PreviewPaused, "A source edit retained a stale preview timeline.");
        form.stepPreviewItem.PerformClick();
        Need(images.MapAnimation == null && form.reportedDiagnostics.Any(d => d.EntityId == controller.Id),
            "A malformed edited timeline appeared playable or failed to reach Output.");
        document.Undo();
        form.stepPreviewItem.PerformClick();
        Need(images.MapAnimation != null && !document.Dirty, "Undo did not refresh the repaired timeline.");

        // Map 3 uses color index 4. A held palette frame must affect the newly selected map ID.
        document.Project.Entities.Add(new()
        {
            ClassName = "env_palette_animation",
            Properties = new() { ["Program"] = "animations/map-color.json", ["AffectBackground"] = false }
        });
        document.Assets["animations/map-color.json"] =
            """{"FirstColor":4,"LoopFrame":0,"Frames":[{"Duration":60,"Colors":[31]}]}"""u8.ToArray();
        canvas.ResetPreview();
        for (int i = 0; i < 3; i++) form.stepPreviewItem.PerformClick();
        CheckFrame(unchecked((int)0xFFF80000));
        Need(images.Get(source.Tilemap, 3)!.GetPixel(1, 1).ToArgb() == active && !document.Dirty,
            "A palette override changed the static map browser.");
        form.cameraPreviewItem.Checked = false;

        // Exercise a real control handle without showing a form or pumping timer messages.
        using var timer = new MapCanvas { Document = document, Images = images, Layer = source };
        _ = timer.Handle;
        timer.PreviewCamera = true;
        Need(timer.PreviewTimerRunning, "An active camera preview has no timer.");
        timer.PreviewPaused = true;
        Need(!timer.PreviewTimerRunning, "Pausing a running preview left its timer active.");
        timer.PreviewPaused = false;
        Need(timer.PreviewTimerRunning, "Resuming left the timer stopped.");
        timer.Visible = false;
        Need(!timer.PreviewTimerRunning, "Hiding a canvas left its timer running.");
        timer.PreviewCamera = false;
    }
}
