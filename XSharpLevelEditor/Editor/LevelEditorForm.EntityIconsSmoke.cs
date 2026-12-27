using System.Reflection;
using XSharp.LevelEditing;
using D2D = SharpDX.Direct2D1;
using WIC = SharpDX.WIC;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private static void RunEntityIconsSmoke(string project, EntitySprites sprites)
    {
        static void Need(bool value, string message)
        {
            if (!value) throw new InvalidOperationException(message);
        }

        // Compare opaque foreground pixels, allowing different alpha rounding on the tile edge.
        static bool Matches(Bitmap glyph, Func<int, int, int> pixel, int left, int top)
        {
            int samples = 0, same = 0;
            for (int y = 2; y < glyph.Height - 2; y++)
                for (int x = 2; x < glyph.Width - 2; x++)
                {
                    var ink = glyph.GetPixel(x, y);
                    if (ink.A != 255 || ink.R + ink.G + ink.B < 360) continue;
                    samples++;
                    if (pixel(left + x, top + y) == ink.ToArgb()) same++;
                }
            return samples >= 6 && same * 10 >= samples * 9;
        }

        var clock = EntityIcons.Get("logic_timer");
        Need(ReferenceEquals(clock, EntityIcons.Get(EditorGlyph.Timer)) && !ReferenceEquals(clock, EntityIcons.Get("logic_relay")),
            "A timer must reuse the clock texture and remain distinct from a relay.");
        Need(ReferenceEquals(EntityIcons.Get("custom_unknown"), EntityIcons.Get(EditorGlyph.Entity)),
            "An unknown point class did not fall back to the generic entity icon.");
        var shapes = new HashSet<string>();
        foreach (var kind in Enum.GetValues<EditorGlyph>())
        {
            var icon = EntityIcons.Get(kind);
            Need(icon.Width == 16 && icon.Height == 16 && icon.GetPixel(0, 0).A == 0, $"Clipped editor icon: {kind}.");
            // Compare silhouettes independently of their family accent colors.
            string mask = new(Enumerable.Range(0, 144).Select(i =>
            {
                var ink = icon.GetPixel(2 + i % 12, 2 + i / 12);
                return ink.R + ink.G + ink.B >= 360 ? '#' : '.';
            }).ToArray());
            Need(mask.Count(c => c == '#') >= 6 && shapes.Add(mask), $"Empty or duplicate editor icon: {kind}.");
        }

        var doc = MapDocument.Open(project);
        doc.Project.Metadata.Remove("spawn");
        var timer = new ProjectEntity { ClassName = "logic_timer", X = 256, Y = 128 };
        doc.Project.Entities.Clear();
        doc.Project.Entities.Add(timer);
        Need(sprites.Get(timer, doc.Project) == null, "An editor icon leaked into game sprite metadata.");
        using var images = new MapImages(doc);
        using var canvas = new MapCanvas { Document = doc, Images = images, EntitySprites = sprites, Size = new(96, 96), Grid = false };
        using var print = new Bitmap(96, 96);
        int Pixel(int x, int y) => print.GetPixel(x, y).ToArgb();
        void Print() => canvas.DrawToBitmap(print, new(Point.Empty, print.Size));
        foreach (var (zoom, size) in new[] { (0.125f, 16), (2f, 32), (16f, 40), (1f, 16) })
        {
            canvas.ZoomAt(Point.Empty, zoom / canvas.Zoom);
            canvas.CenterAt(timer.X, timer.Y);
            canvas.SelectedEntity = null;
            Print();
            var icon = EntityIcons.Get("logic_timer", size);
            int start = 48 - size / 2;
            Need(Matches(icon, Pixel, start, start), $"The GDI+ timer icon moved or scaled incorrectly at {zoom}x.");
            if (zoom == 0.125f)
            {
                foreach (string name in new[] { "OnMouseDown", "OnMouseUp" })
                    typeof(MapCanvas).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic)!
                        .Invoke(canvas, [new MouseEventArgs(MouseButtons.Left, 1, 54, 48, 0)]);
                Need(canvas.SelectedEntity == timer.Id, "The visible edge of a zoomed-out icon was not selectable.");
            }
            canvas.SelectedEntity = timer.Id;
            Print();
            Need(Matches(icon, Pixel, start, start) && Enumerable.Range(start - 4, 5).Any(x => Pixel(x, 48) == Color.Yellow.ToArgb()),
                $"Selection obscured the timer icon or lost its outline at {zoom}x.");
        }

        // Exercise the actual map drawing path through Direct2D, even without a hardware HWND.
        using (var imaging = new WIC.ImagingFactory())
        using (var wic = new WIC.Bitmap(imaging, 96, 96, WIC.PixelFormat.Format32bppPBGRA, WIC.BitmapCreateCacheOption.CacheOnLoad))
        using (var surface = new ViewportSurface { Factory = new D2D.Factory() })
        {
            surface.Target = new D2D.WicRenderTarget(surface.Factory, wic,
                new D2D.RenderTargetProperties(new D2D.PixelFormat(SharpDX.DXGI.Format.B8G8R8A8_UNorm, D2D.AlphaMode.Premultiplied)));
            surface.Target.BeginDraw();
            var draw = new ViewportGraphics(surface);
            draw.Clear(canvas.BackColor);
            typeof(MapCanvas).GetMethod("DrawViewport", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(canvas, [draw]);
            draw.Finish();
            surface.Target.EndDraw();
            var pixels = new int[96 * 96];
            wic.CopyPixels(pixels);
            Need(Matches(clock, (x, y) => pixels[y * 96 + x], 40, 40), "Direct2D lost the selected point icon.");
            int uploads = surface.Uploads;
            surface.Image(EntityIcons.Get("logic_timer"));
            Need(uploads > 0 && surface.Uploads == uploads, "A clean repaint would re-upload the same icon.");
        }

        var other = new ProjectEntity { ClassName = "logic_relay", X = timer.X, Y = timer.Y };
        doc.Project.Entities.Add(other);
        Print();
        Need(Matches(clock, Pixel, 40, 40), "A later point obscured the active icon at a shared location.");
        canvas.ShowEntities = false;
        Print();
        Need(Pixel(48, 48) == canvas.BackColor.ToArgb(), "A hidden point entity still draws an icon.");
        canvas.ShowEntities = true;
        other.X += 32;
        timer.Outputs.Add(new() { Target = "@" + other.Id.ToString("N") });
        Print();
        Need(Enumerable.Range(63, 8).Any(x => Enumerable.Range(43, 11).Count(y => Pixel(x, y) == Color.LimeGreen.ToArgb()) >= 3),
            "The destination point covered the relationship arrowhead.");
        canvas.SelectedEntity = null;
        doc.Project.Entities.Remove(timer);
        other.X = timer.X;
        other.ClassName = "trigger_hurt";
        other.Properties["boundingBox"] = LevelSettingsEditor.Box(new(224, 96, 64, 64));
        Print();
        Need(Matches(EntityIcons.Get(EditorGlyph.Hurt), Pixel, 22, 22) &&
            Enumerable.Range(47, 3).Any(x => Pixel(x, 48) == Color.Cyan.ToArgb()),
            "A trigger badge displaced its activation geometry or pivot.");
        other.Properties.Clear();
        other.ClassName = "trigger_splitter";
        Print();
        Need(Pixel(48, 48) == Color.MediumPurple.ToArgb(), "An icon covered a directional splitter.");
        canvas.ShowEntities = false;
        Print();
        Need(Pixel(48, 48) == canvas.BackColor.ToArgb(), "A hidden splitter still draws its directional line.");
        canvas.ShowEntities = true;
        canvas.TriggerBounds = false;
        Print();
        Need(Matches(EntityIcons.Get("trigger_splitter"), Pixel, 40, 40), "A hidden splitter region lost its point icon.");
        other.ClassName = "enemy_scriver";
        var sprite = sprites.Get(other, doc.Project)!;
        Print();
        for (int y = 0; y < sprite.Bitmap.Height; y++)
            for (int x = 0; x < sprite.Bitmap.Width; x++)
                if (sprite.Bitmap.GetPixel(x, y) is { A: 255 } ink)
                    Need(Pixel(48 + x - (int)sprite.PivotX, 48 + y - (int)sprite.PivotY) == ink.ToArgb(),
                        "A fallback icon replaced or displaced a game sprite.");
        Need(!doc.Dirty, "Rendering or selecting an editor icon changed the document.");

        // Startup references bind the first match (including parentname), while
        // branch groups and ordinary output events can legitimately fan out.
        var first = new ProjectEntity { ClassName = "logic_branch", Properties = new() { ["targetname"] = "branch_a" } };
        var second = new ProjectEntity { ClassName = "logic_branch", Properties = new() { ["targetname"] = "branch_b" } };
        var child = new ProjectEntity { ClassName = "logic_timer", Properties = new() { ["parentname"] = "branch_*" } };
        var listener = new ProjectEntity { ClassName = "logic_branch_listener", Properties = new() { ["Branch01"] = "logic_branch" } };
        doc.Project.Entities = [first, second, child, listener];
        Need(canvas.RelationshipsFor(child.Id).SequenceEqual(new[] { (child, first) }) &&
            canvas.RelationshipsFor(second.Id).SequenceEqual(new[] { (listener, second) }),
            "The connection overlay disagreed with the outline or discarded a branch group.");
        doc.UpdateEntity(child.Id, e => { e.Properties.Clear(); e.Properties["Parent"] = "!caller"; });
        Need(!canvas.RelationshipsFor(child.Id).Any(), "A startup reference invented an event caller.");
        doc.Undo();
        Need(canvas.RelationshipsFor(first.Id).Count() == 2 && !doc.Dirty, "Undo did not restore incoming references.");

        // Dense fan-out should yield only edges touching the selection, once in
        // authored order, even when every source shares a repeated wildcard.
        doc.Project.Entities = Enumerable.Range(0, 1788).Select(i => new ProjectEntity
        {
            ClassName = "logic_timer", Properties = new() { ["targetname"] = "node" + i },
            Outputs = [new() { Target = "node*" }, new() { Target = "node*" }]
        }).ToList();
        var nodes = doc.Project.Entities;
        var chosen = nodes[nodes.Count / 2];
        var edges = canvas.RelationshipsFor(chosen.Id).ToArray();
        Need(edges.Length == 2 * nodes.Count - 1 &&
            edges.Where(edge => edge.Source == chosen).Select(edge => edge.Target).SequenceEqual(nodes) &&
            edges.Where(edge => edge.Target == chosen).Select(edge => edge.Source).SequenceEqual(nodes),
            "Dense wildcard relationships lost, duplicated or reordered incoming/outgoing links.");
    }
}
