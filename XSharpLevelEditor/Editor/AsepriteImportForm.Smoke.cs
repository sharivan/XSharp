using System.Drawing.Imaging;
using XSharp.Engine.Graphics;
using XSharp.LevelEditing;

namespace XSharp.Editor;

internal partial class AsepriteImportForm
{
    internal static string RunSmoke()
    {
        var root = Directory.CreateTempSubdirectory("xsharp-editor-aseprite-");
        try
        {
            RunSmoke(root.FullName);
            return "Aseprite CLI, PNG override, preview playback, sprite placement, selection and undo passed.";
        }
        finally { root.Delete(recursive: true); }
    }

    /// <summary>Runs on the editor's STA self-test thread with no dialog or external source files.</summary>
    internal static void RunSmoke(string root)
    {
        static void Need(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }

        root = Directory.CreateDirectory(Path.Combine(root, "Aseprite")).FullName;
        string source = Path.Combine(root, "Blink.json");
        string alternate = Path.Combine(root, "Alternate.png");
        string image = Path.ChangeExtension(source, ".png");
        using (var pixels = new Bitmap(2, 1))
        {
            pixels.SetPixel(0, 0, Color.Blue);
            pixels.SetPixel(1, 0, Color.Red);
            pixels.Save(image, ImageFormat.Png);
            pixels.SetPixel(0, 0, Color.Lime);
            pixels.Save(alternate, ImageFormat.Png);
        }
        File.WriteAllText(source, """
            {
              "frames": [
                {"filename":"a","frame":{"x":0,"y":0,"w":1,"h":1},"duration":100},
                {"filename":"b","frame":{"x":1,"y":0,"w":1,"h":1},"duration":200}
              ],
              "meta":{"image":"Blink.png","size":{"w":2,"h":1},
                      "frameTags":[{"name":"Spark","from":0,"to":1,"direction":"forward"},
                                   {"name":"Return","from":0,"to":1,"direction":"reverse"}]}
            }
            """);
        byte[] original = File.ReadAllBytes(image);
        string manifest = Path.Combine(root, "Standalone.xanim");
        using var output = new StringWriter();
        using var error = new StringWriter();
        string[] args = ["--import-aseprite", source, manifest, "--pivot", "-1", "3", "--columns", "1", "--image", alternate];
        Need(AsepriteImportCommand.Run(args, output, error) == 0, "Animation CLI failed. " + error);
        var animation = SpriteAnimationManifest.Parse(File.ReadAllText(manifest));
        Need(animation.Frames.Count == 2 && animation.Frames[1].Y == 1 && animation.Frames[0].PivotX == -1 &&
            animation.Frames[0].PivotY == 3 && animation.Tags.Select(t => t.Name).SequenceEqual(["Spark", "Return"]), "Animation CLI lost import options.");
        using (var packed = new Bitmap(Path.ChangeExtension(manifest, ".png")))
            Need(packed.GetPixel(0, 0).ToArgb() == Color.Lime.ToArgb(), "The PNG override was ignored.");
        Need(output.ToString().Contains("Standalone.xanim"), "Animation CLI did not report the export.");
        Need(AsepriteImportCommand.Run(args, output, error) == 1, "Animation CLI silently overwrote a pair.");
        Need(AsepriteImportCommand.Run([.. args, "--overwrite"], output, error) == 0, "Explicit overwrite failed.");
        Need(AsepriteImportCommand.Run([.. args, "--unknown"], output, error) == 2, "Unknown CLI option accepted.");
        Need(AsepriteImportCommand.Run(["--import-aseprite", source, manifest, "--pivot", "0"], output, error) == 2,
            "Missing CLI pivot coordinate accepted.");
        Need(AsepriteImportCommand.Run(["--import-aseprite", source, Path.ChangeExtension(source, ".xanim"), "--overwrite"],
            output, error) == 1 && original.SequenceEqual(File.ReadAllBytes(image)), "Source PNG was not protected.");

        using var standalone = new AsepriteImportForm();
        standalone.sourcePath.Text = source;
        Need(!standalone.attach.Enabled && !standalone.placeSprite.Enabled && !standalone.placeSprite.Checked && standalone.imagePath.Enabled &&
            Path.ChangeExtension(standalone.outputPath.Text, ".png") != image, "Unsafe standalone animation defaults.");
        string projectPath = Path.Combine(root, "Attach.xproject");
        var document = new MapDocument(ProjectTemplate.Create(projectPath, "Attach", 32, 16), projectPath);
        using var dialog = new AsepriteImportForm(document);
        dialog.sourcePath.Text = source;
        Need(!dialog.placeSprite.Enabled && !dialog.placeSprite.Checked, "Sprite placement must start off until attachment is enabled.");
        dialog.attach.Checked = true;
        Need(dialog.placeSprite.Enabled && !dialog.placeSprite.Checked, "Attaching a file must not opt into placement.");
        dialog.placeSprite.Checked = true;
        dialog.attach.Checked = false;
        Need(!dialog.placeSprite.Enabled && !dialog.placeSprite.Checked, "Turning off attachment kept a stale placement request.");
        dialog.attach.Checked = true;
        var options = dialog.ReadOptions();
        dialog.DisplayPreview(AsepriteImporter.Convert(source, "preview.png", options));
        Need(dialog.tagList.SelectedItem is "Spark" && dialog.play.Enabled && dialog.previewSheet?.Width > 0,
            "The imported animation was not available for preview.");
        dialog.StepFrame(1);
        Need(dialog.frameIndex == 1 && !dialog.timer.Enabled, "Next did not skip the repeated ticks of frame one.");
        dialog.StepFrame(-1);
        Need(dialog.frameIndex == 0 && !dialog.timer.Enabled, "Previous did not return to frame one.");
        dialog.columns.Value = 1;
        Need(dialog.previewSheet == null && !dialog.play.Enabled, "Stale animation preview survived an option change.");
        string destination = dialog.CheckDestination();
        var result = AsepriteImporter.Import(source, destination, dialog.ReadOptions());
        dialog.FinishImport(result);
        Need(document.Assets.ContainsKey("animations/Blink.xanim") && document.Assets.ContainsKey("animations/Blink.png")
            && document.Dirty && document.Project.Entities.Count == 0 && dialog.PlacedEntityId == null,
            "Attachment alone must add both assets without creating a sprite.");
        document.Undo();
        Need(!document.Dirty && !document.Assets.ContainsKey("animations/Blink.png") && File.Exists(result.SheetPath),
            "Undo must remove project references only.");

        // The saved exports remain occupied after undo, even when no project entry refers to them.
        using (var duplicate = new AsepriteImportForm(document))
        {
            duplicate.sourcePath.Text = source;
            duplicate.attach.Checked = true;
            duplicate.placeSprite.Checked = true;
            try { duplicate.CheckDestination(); throw new InvalidOperationException("Placement allowed overwriting an existing export."); }
            catch (IOException) { }
            Need(!document.Dirty && document.Project.Entities.Count == 0, "Rejected placement mutated the project.");
        }

        using (var cropped = new AsepriteImportForm(document, new RectangleF(-48, 48, 208, 144)))
        {
            cropped.PlaceForSmoke(source, Path.Combine(root, "Cropped.xanim"), null);
            var placed = document.Project.Entities.Single();
            Need(placed.X == 80 && placed.Y == 120 && !placed.Properties.ContainsKey("AnimationTag") &&
                SpriteAnimationLibrary.Resolve(document, placed)?.Tag == "Spark",
                "A partial view must use its visible map center and leave an unpreviewed tag unset.");
            document.Undo();
        }
        using (var stale = new AsepriteImportForm(document, new RectangleF(-2048, 954, 48, 32)))
        {
            string changedSource = Path.Combine(root, "Changed.json");
            File.Copy(source, changedSource);
            stale.sourcePath.Text = changedSource;
            stale.attach.Checked = true;
            stale.placeSprite.Checked = true;
            stale.outputPath.Text = Path.Combine(root, "Updated.xanim");
            stale.DisplayPreview(AsepriteImporter.Convert(changedSource, "preview.png", stale.ReadOptions()));
            stale.tagList.SelectedItem = "Return";
            Need(stale.tagList.SelectedItem is "Return", "Could not select the second preview tag.");
            File.WriteAllText(changedSource, File.ReadAllText(changedSource).Replace("Return", "Revised"));
            stale.FinishImport(AsepriteImporter.Import(changedSource, stale.CheckDestination(), stale.ReadOptions()));
            var placed = document.Project.Entities.Single();
            Need(placed.X == 0 && placed.Y == 248 && !placed.Properties.ContainsKey("AnimationTag") &&
                SpriteAnimationLibrary.Resolve(document, placed)?.Tag == "Spark",
                "Off-map placement or a preview tag removed before import did not use its fallback.");
            Need(stale.Result!.Warnings.Any(w => w.Contains("Return", StringComparison.Ordinal)),
                "The user was not warned when the preview tag disappeared.");
            document.Undo();
        }
        var remapped = new EntityClassDefinition { Name = "prop_sprite", RuntimeClass = "point_console" };
        document.Project.EntityClasses.Add(remapped);
        using (var conflict = new AsepriteImportForm(document))
        {
            string target = Path.Combine(root, "Conflict.xanim");
            try
            {
                conflict.PlaceForSmoke(source, target, null);
                throw new InvalidOperationException("Placement accepted a class mapped away from prop_sprite.");
            }
            catch (InvalidDataException) { }
            Need(!File.Exists(target) && !File.Exists(Path.ChangeExtension(target, ".png")) && !document.Dirty,
                "The invalid placement wrote files before checking the runtime class.");
        }
        document.Project.EntityClasses.Remove(remapped);

        document.Project.EntityClasses.Add(new()
        {
            Name = "prop_sprite", RuntimeClass = "prop_sprite",
            Defaults = new() { ["animationAsset"] = "animations/Other.xanim", ["ANIMATIONTAG"] = "Return" }
        });
        using (var inherited = new AsepriteImportForm(document))
        {
            inherited.PlaceForSmoke(source, Path.Combine(root, "Inherited.xanim"), null);
            var placed = document.Project.Entities.Single();
            Need(SpriteAnimationLibrary.Resolve(document, placed) is { Entry: "animations/Inherited.xanim", Tag: "Spark" },
                "An inherited binding overrode the newly imported asset or selected its second tag.");
            document.Undo();
        }

        LevelEditorForm.RunAsepritePlacementSmoke(root, source);
    }

    internal void PlaceForSmoke(string source, string output, string? tag)
    {
        sourcePath.Text = source;
        attach.Checked = true;
        placeSprite.Checked = true;
        outputPath.Text = output;
        if (tag != null)
        {
            DisplayPreview(AsepriteImporter.Convert(source, "preview.png", ReadOptions()));
            tagList.SelectedItem = tag;
        }
        string destination = CheckDestination();
        var options = ReadOptions();
        // ProcessAsync locks the controls during conversion. A disabled combo still has a valid selection.
        layout.Enabled = false;
        try { FinishImport(AsepriteImporter.Import(source, destination, options)); }
        finally { layout.Enabled = true; }
    }
}
