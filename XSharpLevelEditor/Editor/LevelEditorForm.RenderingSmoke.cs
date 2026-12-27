using System.Reflection;
using System.Text;
using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    internal static string RunRenderingSmoke(bool requireHardware)
    {
        string root = Path.Combine(Path.GetTempPath(), "xsharp-render-smoke-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            void Need(bool ok, string message) { if (!ok) throw new InvalidOperationException(message); }
            // Read back the Direct2D drawing path through WIC. HWND tests below separately require a hardware target.
            using (var imaging = new SharpDX.WIC.ImagingFactory())
            using (var wic = new SharpDX.WIC.Bitmap(imaging, 32, 32, SharpDX.WIC.PixelFormat.Format32bppPBGRA, SharpDX.WIC.BitmapCreateCacheOption.CacheOnLoad))
            using (var surface = new ViewportSurface { Factory = new SharpDX.Direct2D1.Factory() })
            using (var sprite = new Bitmap(2, 1))
            {
                sprite.SetPixel(0, 0, Color.Red); sprite.SetPixel(1, 0, Color.FromArgb(128, 0, 255, 0));
                surface.Target = new SharpDX.Direct2D1.WicRenderTarget(surface.Factory, wic,
                    new SharpDX.Direct2D1.RenderTargetProperties(new SharpDX.Direct2D1.PixelFormat(SharpDX.DXGI.Format.B8G8R8A8_UNorm, SharpDX.Direct2D1.AlphaMode.Premultiplied)));
                surface.Target.AntialiasMode = SharpDX.Direct2D1.AntialiasMode.Aliased;
                surface.Target.BeginDraw(); var draw = new ViewportGraphics(surface); draw.Clear(Color.Blue);
                draw.TranslateTransform(4, 4); draw.ScaleTransform(4, 4); draw.DrawImage(sprite, 0, 0, 2, 1);
                var state = draw.Save(); draw.SetClip(new RectangleF(0, 2, 1, 1), System.Drawing.Drawing2D.CombineMode.Intersect);
                draw.FillRectangle(Brushes.Yellow, 0, 2, 3, 1); draw.Restore(state);
                state = draw.Save(); draw.TranslateTransform(4, 4); draw.ScaleTransform(-1, 1); draw.DrawImage(sprite, 0, 0, 2, 1); draw.Restore(state);
                draw.Finish(); surface.Target.EndDraw();
                var values = new int[32 * 32]; wic.CopyPixels(values);
                Need(values[5 * 32 + 5] == Color.Red.ToArgb(), "Direct2D moved or filtered a nearest-neighbor source texel.");
                var alpha = Color.FromArgb(values[5 * 32 + 9]);
                Need(alpha.A == 255 && alpha.R == 0 && System.Math.Abs(alpha.G - 128) <= 1 && System.Math.Abs(alpha.B - 127) <= 1,
                    $"Direct2D premultiplied alpha is incorrect: {alpha}.");
                Need(values[13 * 32 + 5] == Color.Yellow.ToArgb() && values[13 * 32 + 9] == Color.Blue.ToArgb(), "Transformed clip/save/restore is incorrect.");
                Need(values[21 * 32 + 19] == Color.Red.ToArgb(), "Mirrored sprite texels are incorrect.");
            }
            string project = Path.Combine(root, "Render.xproject"); ProjectTemplate.Create(project, "Rendering", 32, 16);
            using var form = new LevelEditorForm(null, new RecentProjectStore(Path.Combine(root, "recent.json")), new WindowStateStore(Path.Combine(root, "window.json")));
            form.catalog = EditorCatalog.Load(); form.LoadProject(project); form.RefreshDocument();
            RunEntityIconsSmoke(project, form.entitySprites!);
            form.canvas.Size = new(640, 400); form.palette.Size = new(220, 360);
            var layer = form.canvas.Layer!;
            form.document!.BeginStroke(); form.document.Rectangle(layer.Name, 0, 0, 20, 12, 2); form.document.EndStroke();
            int categories = form.TileCategoryBuilds;
            var preview = form.images!.Preview(layer.Tilemap); var tile = form.images.Get(layer.Tilemap, 2);
            var ids = form.visibleTiles.ToArray(); form.tileSearch.Text = "2"; var filtered = form.visibleTiles.ToArray();
            for (int i = 0; i < 8; i++) form.RefreshDocument();
            Need(categories == form.TileCategoryBuilds && form.visibleTiles.SequenceEqual(filtered), "Ordinary edits rebuilt the tile categories or changed the active filter.");
            Need(ReferenceEquals(preview, form.images.Preview(layer.Tilemap)) && ReferenceEquals(tile, form.images.Get(layer.Tilemap, 2)), "An ordinary refresh discarded the CPU image cache.");
            form.tileSearch.Clear(); Need(form.visibleTiles.SequenceEqual(ids), "Clearing tile search lost map IDs.");
            using var pixels = new Bitmap(640, 400);
            using var graphics = System.Drawing.Graphics.FromImage(pixels);
            void Paint(Control control) => control.GetType().GetMethod("OnPaint", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(control, [new PaintEventArgs(graphics, control.ClientRectangle)]);
            Paint(form.canvas); Paint(form.palette);
            if (requireHardware)
                Need(form.canvas.Surface.HardwareFrames > 0 && form.palette.Surface.HardwareFrames > 0,
                    "Hardware rendering unavailable: " + form.canvas.Surface.FallbackReason + " / " + form.palette.Surface.FallbackReason);
            int uploads = form.canvas.Surface.Uploads;
            Paint(form.canvas); Need(form.canvas.Surface.Uploads == uploads, "A clean repaint uploaded the same map textures again.");
            form.canvas.ZoomAt(new(200, 140), 2); Paint(form.canvas);
            form.canvas.Size = new(700, 420); Paint(form.canvas);
            form.canvas.Surface.DisposeDevice(); Paint(form.canvas);
            Need(!requireHardware || form.canvas.Surface.HardwareFrames >= 5, "Resize/device recreation did not present hardware frames.");
            // WM_PRINTCLIENT must draw into the supplied bitmap, not the live HWND.
            int frames = form.canvas.Surface.HardwareFrames;
            using var printed = new Bitmap(form.canvas.Width, form.canvas.Height);
            form.canvas.DrawToBitmap(printed, new(Point.Empty, printed.Size));
            Need(form.canvas.Surface.HardwareFrames == frames, "Printing incorrectly presented to the live GPU window.");
            Need(printed.GetPixel(0, 0).A == 255, "Printing did not paint into the supplied bitmap.");
            form.document.Project.Entities.Add(new ProjectEntity
            {
                ClassName = "env_palette_animation", Properties = new() { ["Program"] = "animations/paint.json" }
            });
            form.document.Assets["animations/paint.json"] = """{"FirstColor":3,"LoopFrame":0,"Frames":[{"Duration":2,"Colors":[31]},{"Duration":1,"Colors":[992]}]}"""u8.ToArray();
            form.canvas.PreviewCamera = true;
            form.canvas.ResetPreview();
            var viewport = form.canvas.Surface;
            form.images.AdvanceAnimation(form.canvas.Preview, viewport, 1);
            Paint(form.canvas);
            int beforeTick = viewport.Uploads, browserUploads = form.palette.Surface.Uploads;
            form.images.AdvanceAnimation(form.canvas.Preview, viewport, 1);
            Paint(form.canvas);
            Need(viewport.Uploads == beforeTick, "A held palette frame repeated GPU uploads.");
            form.images.AdvanceAnimation(form.canvas.Preview, viewport, 1);
            Paint(form.canvas); Paint(form.palette);
            Need(!requireHardware || viewport.Uploads > beforeTick, "The palette change did not refresh GPU tiles.");
            Need(form.palette.Surface.Uploads == browserUploads, "Map animation invalidated the tile browser.");
            form.canvas.PreviewCamera = false;
            using var resource = new ResourceCanvas { Pixels = () => Enumerable.Repeat(0xFFFF8040u, 256).ToArray(), Size = new(256, 256) };
            Paint(resource); int resourceUploads = resource.Surface.Uploads; Paint(resource);
            Need(resource.Surface.Uploads == resourceUploads && (!requireHardware || resource.Surface.HardwareFrames == 2), "The resource viewport failed to reuse its GPU image.");
            return $"Rendering smoke passed. Map: {form.canvas.Surface.Backend}; palette: {form.palette.Surface.Backend}; resource: {resource.Surface.Backend}. "
                + $"Map hardware frames={form.canvas.Surface.HardwareFrames}, uploads={form.canvas.Surface.Uploads}; tile category builds={form.TileCategoryBuilds}. Entity icons, resize, target recreation, cached re-paint, search, ordinary edits and bitmap printing passed.";
        }
        finally { Directory.Delete(root, true); }
    }
}
