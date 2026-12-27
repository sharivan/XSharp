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
            return "Aseprite CLI, PNG override, preview playback, attachment and undo passed.";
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
                      "frameTags":[{"name":"Spark","from":0,"to":1,"direction":"forward"}]}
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
            animation.Frames[0].PivotY == 3 && animation.Tags.Single().Name == "Spark", "Animation CLI lost import options.");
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
        Need(!standalone.attach.Enabled && standalone.imagePath.Enabled &&
            Path.ChangeExtension(standalone.outputPath.Text, ".png") != image, "Unsafe standalone animation defaults.");
        string projectPath = Path.Combine(root, "Attach.xproject");
        var document = new MapDocument(ProjectTemplate.Create(projectPath, "Attach", 32, 16), projectPath);
        using var dialog = new AsepriteImportForm(document);
        dialog.sourcePath.Text = source;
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
            && document.Dirty, "Animation attachment missed an asset.");
        document.Undo();
        Need(!document.Dirty && !document.Assets.ContainsKey("animations/Blink.png") && File.Exists(result.SheetPath),
            "Undo must remove project references only.");
    }
}
