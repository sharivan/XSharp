using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class SpriteAnimationAssetTests : IDisposable
{
    private readonly string root = Directory.CreateTempSubdirectory("xsharp-animation-assets-").FullName;
    private readonly MapDocument document;
    private readonly string manifest;
    private readonly string sheet;

    public SpriteAnimationAssetTests()
    {
        string project = Path.Combine(root, "Stage.xproject");
        document = new MapDocument(ProjectTemplate.Create(project, "Stage", 32, 16), project);
        manifest = Path.Combine(root, "Blink.xanim");
        sheet = Path.ChangeExtension(manifest, ".png");
        var animation = new SpriteAnimationManifest("Blink.png", 1, 1,
            [new SpriteAnimationFrame(0, 0, 80, 0, 0)], [new SpriteAnimationTag("Idle", 0, 0)]);
        File.WriteAllBytes(manifest, animation.ToUtf8Bytes());
        File.WriteAllBytes(sheet, ProjectPng.Encode(1, 1, [0xff44aaccu]));
    }

    public void Dispose() => Directory.Delete(root, true);

    [Fact]
    public void AttachingIsASingleUndoableEditAndThePairSurvivesSaveAsAndBuild()
    {
        const string entry = "animations/Blink.xanim";
        byte[] original = File.ReadAllBytes(document.FilePath);
        int count = document.Assets.Count;
        SpriteAnimationAssets.Attach(document, manifest);
        Assert.True(document.Dirty);
        Assert.Equal(count + 2, document.Assets.Count);
        Assert.Equal(File.ReadAllBytes(manifest), document.Assets[entry]);
        Assert.Equal(File.ReadAllBytes(sheet), document.Assets["animations/Blink.png"]);
        Assert.Equal(original, File.ReadAllBytes(document.FilePath));
        document.Undo();
        Assert.False(document.Dirty);
        Assert.Equal(count, document.Assets.Count);
        Assert.Equal(count, document.Project.Assets.Count);
        Assert.True(File.Exists(manifest) && File.Exists(sheet));
        document.Redo();
        document.Save(Path.Combine(root, "copy", "Saved.xproject"));
        var reopened = MapDocument.Open(document.FilePath);
        Assert.Equal(File.ReadAllBytes(manifest), reopened.Assets[entry]);
        Assert.Equal(File.ReadAllBytes(sheet), reopened.Assets["animations/Blink.png"]);
        string package = Path.Combine(root, "Stage.xlevel");
        reopened.Build(package);
        var animation = LevelPackage.Read(package).SpriteAnimations[entry];
        Assert.Equal("Blink.png", animation.Image);
        Assert.Equal("Idle", Assert.Single(animation.Tags).Name);
    }

    [Fact]
    public void RedoAfterSaveAsRehomesBothFilesWithoutRestoringExternalLinks()
    {
        SpriteAnimationAssets.Attach(document, manifest);
        document.Undo();
        document.Save(Path.Combine(root, "copy", "Saved.xproject"));
        document.Redo();
        byte[] json = File.ReadAllBytes(manifest);
        byte[] png = File.ReadAllBytes(sheet);
        foreach (string name in new[] { "Blink.xanim", "Blink.png" })
        {
            var asset = document.Project.Assets.Single(a => a.Entry == "animations/" + name);
            Assert.Equal(Path.Combine(root, "copy", "Saved.assets", "animations", name),
                ProjectStorage.AssetPath(document.FilePath, asset));
        }

        // Undo detached these files before Save As. The copy must remain
        // self-contained even if another tool edits the original exports.
        File.WriteAllText(manifest, "external change");
        File.Delete(sheet);
        document.Save();
        var reopened = MapDocument.Open(document.FilePath);
        Assert.Equal(json, reopened.Assets["animations/Blink.xanim"]);
        Assert.Equal(png, reopened.Assets["animations/Blink.png"]);
        Assert.Equal("external change", File.ReadAllText(manifest));
        Assert.False(File.Exists(sheet));
        document.Undo();
        document.Redo();
        Assert.False(document.Dirty);
        Assert.Equal(json, document.Assets["animations/Blink.xanim"]);
    }

    [Theory]
    [InlineData("SIGNAL.png")]
    [InlineData("Signal.png")]
    public void CopiedPairKeepsDeclaredImageNumericLabelsAndDurationsThroughRelocation(string copiedImage)
    {
        string source = Path.Combine(root, "timeline.json");
        File.WriteAllBytes(Path.ChangeExtension(source, ".png"), ProjectPng.Encode(3, 1, [0xff000001, 0xff000002, 0xff000003]));
        File.WriteAllText(source, """
            {
              "frames":{
                "10":{"frame":{"x":2,"y":0,"w":1,"h":1},"duration":17},
                "2":{"frame":{"x":0,"y":0,"w":1,"h":1},"duration":50},
                "1":{"frame":{"x":1,"y":0,"w":1,"h":1},"duration":33}
              },
              "meta":{"frameTags":[
                {"name":"2","from":0,"to":2,"direction":"reverse"},
                {"name":"10","from":0,"to":2,"repeat":"1"}
              ]}
            }
            """);
        var converted = AsepriteImporter.Import(source, Path.Combine(root, "Signal.xanim"), new(Columns: 3));
        string folder = Directory.CreateDirectory(Path.Combine(root, "external")).FullName;
        string copied = Path.Combine(folder, "SIGNAL.xanim");
        File.Copy(converted.ManifestPath, copied);
        File.Copy(converted.SheetPath, Path.Combine(folder, copiedImage));
        const string entry = "animations/SIGNAL.xanim";
        SpriteAnimationAssets.Attach(document, copied, new ProjectEntity
        {
            ClassName = "prop_sprite", X = 48, Y = 32,
            Properties = new() { ["AnimationAsset"] = entry, ["AnimationTag"] = "10" }
        });

        string project = Path.Combine(root, "standalone", "Copy.xproject");
        document.Save(project);
        Directory.Move(folder, Path.Combine(root, "old-exports"));
        string relocated = Path.Combine(root, "relocated");
        Directory.Move(Path.GetDirectoryName(project)!, relocated);
        var reopened = MapDocument.Open(Path.Combine(relocated, "Copy.xproject"));
        var binding = SpriteAnimationLibrary.Resolve(reopened, Assert.Single(reopened.Project.Entities))!;
        Assert.Equal(("10", "animations/Signal.png"), (binding.Tag, binding.ImageEntry));
        var clip = SpriteAnimationLibrary.Load(binding);
        Assert.Equal(new uint[] { 0xff000003, 0xff000001, 0xff000002 },
            new[] { 0, 1, 4 }.Select(tick => Assert.Single(clip.FrameAtTick(tick).Pixels)));
        string output = Path.Combine(root, "Copy.xlevel");
        reopened.Build(output);
        var package = LevelPackage.Read(output);
        var animation = package.GetSpriteAnimation(entry);
        Assert.Equal(new[] { 17, 50, 33 }, animation.Frames.Select(frame => frame.DurationMs));
        var sequence = animation.BuildSequences().Single(s => s.Name == "10");
        Assert.Equal(new[] { 0, 1, 1, 1, 2, 2 }, sequence.FrameIndices);
        Assert.Equal(-1, sequence.LoopFromFrame);
        using var image = package.OpenSpriteAnimationImage(entry);
        using var buffer = new MemoryStream();
        image.CopyTo(buffer);
        Assert.Equal(binding.Image, buffer.ToArray());
    }

    [Theory]
    [InlineData(33)] // Complete header, missing image data.
    [InlineData(12)] // Package validation also reports a generic header error.
    public void DamagedUnplacedAnimationAfterSaveAsCannotReplaceTheLastWorkingBuild(int length)
    {
        const string entry = "animations/Blink.xanim";
        SpriteAnimationAssets.Attach(document, manifest);
        document.Save(Path.Combine(root, "copy", "Saved.xproject"));
        string output = Path.Combine(root, "Saved.xlevel");
        document.Build(output);
        byte[] working = File.ReadAllBytes(output);

        var asset = document.Project.Assets.Single(a => a.Entry == "animations/Blink.png");
        string relocated = ProjectStorage.AssetPath(document.FilePath, asset);
        byte[] original = File.ReadAllBytes(relocated);
        File.WriteAllBytes(relocated, original[..length]);
        var reopened = MapDocument.Open(document.FilePath);
        Assert.Empty(reopened.Project.Entities);
        var error = Assert.Throws<InvalidDataException>(() => reopened.Build(output));
        Assert.Contains("Blink.png", error.Message);
        Assert.Equal(working, File.ReadAllBytes(output));
        Assert.Contains(ProjectDiagnostics.Inspect(reopened), issue => issue.Source == entry &&
            issue.Severity == DiagnosticSeverity.Error && issue.Message.Contains("Blink.png"));
        Assert.False(reopened.Dirty);

        File.WriteAllBytes(relocated, original);
        var repaired = MapDocument.Open(document.FilePath);
        repaired.Build(output);
        Assert.Equal("Blink.png", LevelPackage.Read(output).GetSpriteAnimation(entry).Image);
    }

    [Theory]
    [InlineData("animations/blink.xanim", "other.xanim")]
    [InlineData("Animations/BLINK.png", "other.png")]
    [InlineData("images/shared.png", "BLINK.png")]
    [InlineData("elsewhere/source.xanim", "Blink.xanim")]
    public void ExistingAndUnresolvedProjectReferencesCannotBeReplaced(string entry, string file)
    {
        document.Project.Assets.Add(new ProjectAsset { Entry = entry, File = file });
        int count = document.Assets.Count;
        Assert.Throws<IOException>(() => SpriteAnimationAssets.CheckTarget(document, manifest, attach: true));
        Assert.Throws<IOException>(() => SpriteAnimationAssets.Attach(document, manifest));
        Assert.Equal(count, document.Assets.Count);
        Assert.Equal(count + 1, document.Project.Assets.Count);
        Assert.False(document.Dirty);
        Assert.False(document.CanUndo);
    }

    [Fact]
    public void DifferentFilesOrAnInvalidSheetCannotPartiallyAttach()
    {
        string different = Path.Combine(root, "Other.xanim");
        File.Copy(manifest, different);
        File.Copy(sheet, Path.ChangeExtension(different, ".png"));
        int count = document.Assets.Count;
        Assert.Throws<InvalidDataException>(() => SpriteAnimationAssets.Attach(document, different));
        File.WriteAllBytes(sheet, [0, 1, 2]);
        Assert.Throws<InvalidDataException>(() => SpriteAnimationAssets.Attach(document, manifest));
        Assert.Equal(count, document.Assets.Count);
        Assert.Equal(count, document.Project.Assets.Count);
        Assert.False(document.Dirty);
        Assert.False(document.CanUndo);
    }
}
