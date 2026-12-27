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
