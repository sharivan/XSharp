using System.Drawing.Imaging;
using System.Reflection;
using XSharp.Engine.Graphics;
using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private static void RunPropSpriteSmoke(string project, EntitySprites sprites)
    {
        static void Need(bool value, string message)
        {
            if (!value) throw new InvalidOperationException(message);
        }

        // A large crop crosses the transfer buffer boundary. Preserve straight-alpha pixels.
        var pixels = new uint[257 * 65];
        pixels[16383] = 0xFFA01035;
        pixels[16384] = 0x80487890;
        pixels[^1] = 0xFF092E62;
        using (var large = EntitySprites.FromFrame(new(257, 65, 0, 0, pixels)).Bitmap)
            foreach (int index in new[] { 16383, 16384, pixels.Length - 1 })
                Need(large.GetPixel(index % 257, index / 257).ToArgb() == unchecked((int)pixels[index]), "A packed ARGB transfer changed the crop.");

        // Both pivots lie outside the frame and on opposite sides. A point icon's
        // hit box, the atlas extent and the actual sprite extent must be distinguishable.
        const string path = "animations/Signal.xanim", sheet = "animations/Signal.png";
        var manifest = new SpriteAnimationManifest("Signal.png", 6, 4,
            [new(0, 0, 34, 12, 2), new(6, 0, 34, -10, 3)],
            [new("Pulse", 0, 1), new("Return", 0, 1, "reverse")]);
        static byte[] Sheet(Color first)
        {
            using var image = new Bitmap(12, 4);
            for (int y = 0; y < image.Height; y++)
                for (int x = 0; x < image.Width; x++)
                    image.SetPixel(x, y, x < 6 ? first : Color.Lime);
            using var stream = new MemoryStream();
            image.Save(stream, ImageFormat.Png);
            return stream.ToArray();
        }

        // Deliberately keep both unsaved files in memory only.
        var doc = MapDocument.Open(project);
        doc.Project.Metadata.Remove("spawn");
        doc.Project.Entities.Clear();
        var animationAsset = new ProjectAsset { Entry = path, File = path };
        var sheetAsset = new ProjectAsset { Entry = sheet, File = sheet };
        doc.Project.Assets.AddRange([animationAsset, sheetAsset]);
        var json = doc.Assets[path] = manifest.ToUtf8Bytes();
        var png = doc.Assets[sheet] = Sheet(Color.Red);
        var prop = new ProjectEntity
        {
            ClassName = "prop_sprite", X = 320, Y = 152,
            Properties = new() { ["animationasset"] = "ANIMATIONS/signal.XANIM", ["animationtag"] = "Pulse" }
        };
        var alias = new ProjectEntity { ClassName = "signal_alias", X = 100, Y = 152 };
        doc.Project.EntityClasses.Add(new()
        {
            Name = alias.ClassName, RuntimeClass = "prop_sprite",
            Defaults = new() { ["AnimationAsset"] = path, ["AnimationTag"] = "Return" }
        });
        doc.Project.Entities.AddRange([prop, alias]);
        var errors = new List<ProjectDiagnostic>();
        using var images = new MapImages(doc, errors.Add);
        using var canvas = new MapCanvas { Document = doc, Images = images, EntitySprites = sprites, Size = new(128, 96), Grid = false };
        canvas.ZoomAt(Point.Empty, 0.5f);
        canvas.CenterAt(prop.X, prop.Y);
        using var printed = new Bitmap(128, 96);
        var pick = typeof(MapCanvas).GetMethod("BeginEntityPick", BindingFlags.NonPublic | BindingFlags.Instance)!;
        ProjectEntity? Hit(int x) => pick.Invoke(canvas, [new Point(x, 47)]) as ProjectEntity;
        ProjectEntity Current() => doc.Project.Entities.Single(e => e.Id == prop.Id);
        EntitySprites.Image? Frame(ProjectEntity entity) =>
            images.SpriteProps.TryGetClip(entity, canvas.Surface, out var clip) && clip != null
                ? images.SpriteProps.Frame(clip, canvas.PreviewTick, canvas.Surface) : null;
        void Check(int left, int top, Color color)
        {
            canvas.DrawToBitmap(printed, new(Point.Empty, printed.Size));
            Need(printed.GetPixel(left, top).ToArgb() == color.ToArgb() &&
                printed.GetPixel(left + 5, top + 3).ToArgb() == color.ToArgb(),
                $"Incorrect animation crop, tag or pivot at tick {canvas.PreviewTick}.");
            Need(Hit(left)?.Id == prop.Id && Hit(left + 5)?.Id == prop.Id && Hit(left - 1) == null &&
                Hit(left + 6) == null && Hit(64) == null, "The current prop frame and selection bounds disagree.");
        }

        Check(52, 46, Color.Red);
        var first = Frame(prop);
        Need(first != null && ReferenceEquals(first, Frame(prop)), "A clean prop repaint lost the cached frame.");
        Need(Frame(alias)?.Bitmap.GetPixel(1, 1).ToArgb() == Color.Lime.ToArgb(),
            "A runtime alias did not apply the tag from its class defaults.");
        canvas.ResetPreview();
        canvas.PreviewCamera = true;
        canvas.PreviewPaused = true;
        _ = canvas.Handle;
        int invalidations = 0;
        canvas.Invalidated += (_, _) => invalidations++;
        canvas.StepPreview();
        Need(invalidations == 0, "A held sprite pose forced an unnecessary redraw.");
        Check(52, 46, Color.Red);
        invalidations = 0;
        canvas.StepPreview();
        Need(invalidations > 0, "A new sprite pose did not invalidate the camera preview.");
        Check(74, 45, Color.Lime);
        Need(canvas.PreviewTick == 2 && canvas.PreviewPaused && !canvas.PreviewTimerRunning, "Stepping an animation changed the preview clock.");
        canvas.CenterAt(460, 80);
        invalidations = 0;
        canvas.StepPreview();
        canvas.StepPreview();
        Need(canvas.PreviewTick == 4 && invalidations == 0, "An offscreen animation repainted the whole canvas.");
        canvas.CenterAt(prop.X, prop.Y);
        canvas.StepPreview();
        canvas.StepPreview();
        Check(74, 45, Color.Lime);
        doc.UpdateEntity(prop.Id, e => e.Properties["Animating"] = false);
        Check(52, 46, Color.Red);
        doc.Undo();
        Check(74, 45, Color.Lime);
        doc.UpdateEntity(prop.Id, e => e.Properties["Visible"] = false);
        Need(Hit(64)?.Id == prop.Id && Hit(77) == null, "A hidden prop kept the current image in camera preview.");
        doc.Undo();
        canvas.PreviewCamera = false;
        Check(52, 46, Color.Red);
        Need(!doc.Dirty && !doc.CanUndo && errors.Count == 0, "Preview mutated or rejected a valid animation.");

        doc.UpdateEntity(prop.Id, e => e.Properties["animationtag"] = "Return");
        Check(74, 45, Color.Lime);
        doc.Undo();
        Check(52, 46, Color.Red);
        doc.UpdateEntity(prop.Id, e =>
        {
            e.Properties["animationtag"] = "Return";
            e.Properties["UpsideDown"] = true;
        });
        Check(74, 47, Color.Lime);
        doc.Undo();
        doc.UpdateEntity(prop.Id, e => e.Properties["Direction"] = "RIGHT");
        Check(52, 46, Color.Red);
        doc.Undo();
        doc.UpdateEntity(prop.Id, e => e.Properties["Direction"] = "LEFT");
        Check(70, 46, Color.Red);
        doc.Undo();
        doc.UpdateEntity(prop.Id, e =>
        {
            e.Properties["Direction"] = "LEFT";
            e.Properties["MirrorAnimationFromDirection"] = false;
        });
        Check(52, 46, Color.Red);
        doc.Undo();
        doc.UpdateEntity(prop.Id, e => e.Properties["Rotation"] = "ANGLE_90");
        canvas.DrawToBitmap(printed, new(Point.Empty, printed.Size));
        Need(printed.GetPixel(63, 37).ToArgb() == Color.Red.ToArgb() &&
            (pick.Invoke(canvas, [new Point(63, 37)]) as ProjectEntity)?.Id == prop.Id && Hit(54) == null,
            "The rotated prop and its pickup bounds must agree around the same pivot.");
        doc.Undo();

        doc.Edit("Replace sheet", () => doc.Assets[sheet] = png, () => doc.Assets[sheet] = Sheet(Color.Blue));
        Check(52, 46, Color.Blue);
        doc.Undo();
        Check(52, 46, Color.Red);
        doc.Edit("Damage sheet", () => doc.Assets[sheet] = png, () => doc.Assets[sheet] = [1, 2, 3]);
        Need(Frame(Current()) == null && Hit(64)?.Id == prop.Id && errors.Count(e => e.EntityId == prop.Id) == 1,
            "A bad atlas kept an old image, lost its fallback or repeated its diagnostic.");
        doc.Undo();
        Check(52, 46, Color.Red);
        doc.Edit("Damage manifest", () => doc.Assets[path] = json, () => doc.Assets[path] = "{}"u8.ToArray());
        Need(Frame(Current()) == null && Hit(64)?.Id == prop.Id, "A malformed manifest retained a stale sprite.");
        doc.Undo();
        Check(52, 46, Color.Red);
        doc.UpdateEntity(prop.Id, e => e.Properties["animationasset"] = "animations/missing.xanim");
        Need(Frame(Current()) == null && Hit(64)?.Id == prop.Id, "Missing animation did not fall back to a selectable point.");
        doc.Undo();
        doc.UpdateEntity(prop.Id, e => e.Properties["animationtag"] = "pulse");
        Need(Frame(Current()) == null, "Tag lookup incorrectly folded the tag's case.");
        doc.Undo();
        int count = errors.Count;
        doc.UpdateEntity(prop.Id, e => e.Properties.Clear());
        Need(Frame(Current()) == null && Hit(64)?.Id == prop.Id && errors.Count == count,
            "An unbound legacy prop was treated as a broken animation.");
        doc.Undo();
        Check(52, 46, Color.Red);

        var other = new EntityClassDefinition { Name = "prop_sprite", RuntimeClass = "point_console" };
        doc.Edit("Change runtime class", () => doc.Project.EntityClasses.Remove(other), () => doc.Project.EntityClasses.Add(other));
        Need(!images.SpriteProps.TryGetClip(Current(), canvas.Surface, out _),
            "An editor name shadowed the actual runtime class.");
        doc.Undo();
        Check(52, 46, Color.Red);

        void Rename(string source, string target)
        {
            string oldEntry = $"animations/{source}.xanim", newEntry = $"animations/{target}.xanim";
            doc.Assets.Remove(oldEntry);
            doc.Assets.Remove($"animations/{source}.png");
            animationAsset.Entry = animationAsset.File = newEntry;
            sheetAsset.Entry = sheetAsset.File = $"animations/{target}.png";
            doc.Assets[newEntry] = newEntry == path ? json : (manifest with { Image = target + ".png" }).ToUtf8Bytes();
            doc.Assets[sheetAsset.Entry] = png;
            Current().Properties["animationasset"] = newEntry == path ? "ANIMATIONS/signal.XANIM" : newEntry;
            doc.Project.EntityClasses.Single(c => c.Name == alias.ClassName).Defaults["AnimationAsset"] = newEntry;
        }
        doc.Edit("Rename animation", () => Rename("Moved", "Signal"), () => Rename("Signal", "Moved"));
        Check(52, 46, Color.Red);
        doc.Undo();
        Check(52, 46, Color.Red);
        Need(errors.Count == count && !doc.Dirty, "A renamed animation or its undo broke preview state.");
    }
}
