using XSharp.Engine.Graphics;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class SpriteAnimationLibraryTests : IDisposable
{
    private const string Entry = "animations/Signal.xanim", Sheet = "animations/Signal.png";
    private readonly string root = Directory.CreateTempSubdirectory("xsharp-sprite-props-").FullName;
    private readonly MapDocument document;
    private readonly string manifest;
    private readonly SpriteAnimationManifest animation = new("Signal.png", 2, 1,
        [new(0, 0, 100, 1, 0), new(1, 1, 50, -2, 3)],
        [new("Return", 0, 1, "reverse", 1), new("Flash", 0, 1), new("Still", 1, 1)]);

    public SpriteAnimationLibraryTests()
    {
        string path = Path.Combine(root, "Stage.xproject");
        document = new(ProjectTemplate.Create(path, "Stage", 32, 16), path);
        manifest = Path.Combine(root, "Signal.xanim");
        File.WriteAllBytes(manifest, animation.ToUtf8Bytes());
        File.WriteAllBytes(Path.ChangeExtension(manifest, ".png"),
            ProjectPng.Encode(3, 2, [0xff000001, 0xff000002, 0, 0, 0x80aa9988, 0xff112233]));
    }

    public void Dispose() => Directory.Delete(root, true);

    private static ProjectEntity Prop(string entry = Entry) => new()
    {
        ClassName = "prop_sprite", X = 112, Y = 80, Properties = new() { ["AnimationAsset"] = entry }
    };

    [Fact]
    public void ListsOnlyAttachedEntriesAndResolvesTheActualSiblingAndOrderedTags()
    {
        const string nested = "Animations/Set/Bell.XANIM", image = "Animations/Set/Signal.PNG";
        document.Assets[Entry] = File.ReadAllBytes(manifest);
        Assert.Empty(SpriteAnimationLibrary.Entries(document));
        Assert.Throws<InvalidDataException>(() => SpriteAnimationLibrary.Resolve(document, Prop()));
        foreach (string path in new[] { nested, image, "other/bad.xanim", "animations/missing.xanim" })
            document.Project.Assets.Add(new() { Entry = path, File = path });
        document.Assets["other/bad.xanim"] = document.Assets[nested] = document.Assets[Entry];
        Assert.Throws<InvalidDataException>(() => SpriteAnimationLibrary.Tags(document, nested));
        document.Assets[image] = File.ReadAllBytes(Path.ChangeExtension(manifest, ".png"));
        Assert.Equal(nested, Assert.Single(SpriteAnimationLibrary.Entries(document)));
        Assert.Equal(new[] { "Return", "Flash", "Still" }, SpriteAnimationLibrary.Tags(document, nested.ToLowerInvariant()));
        var source = SpriteAnimationLibrary.Resolve(document, Prop(nested.ToLowerInvariant()))!;
        Assert.Equal(nested, source.Entry);
        Assert.Equal(image, source.ImageEntry);
        Assert.Same(document.Assets[nested], source.Manifest);
        Assert.Same(document.Assets[image], source.Image);
        Assert.Equal("Return", source.Tag);
        Assert.False(document.Dirty);
    }

    [Fact]
    public void PreviewUsesRuntimeTicksDirectionFiniteHoldAndStraightAlphaWithSignedPivots()
    {
        SpriteAnimationAssets.Attach(document, manifest);
        var source = SpriteAnimationLibrary.Resolve(document, Prop())!;
        var reverse = SpriteAnimationLibrary.Load(source);
        Assert.Equal("Return", reverse.Tag);
        Assert.True(reverse.Animated);
        Assert.Equal(new CameraRegion(2, -3, 2, 1), reverse.BoundsAtTick(0));
        Assert.Equal(new CameraRegion(-1, 0, 2, 1), reverse.BoundsAtTick(3));
        var first = reverse.FrameAt(0);
        Assert.Equal((2, 1, -2d, 3d), (first.Width, first.Height, first.PivotX, first.PivotY));
        Assert.Equal(new uint[] { 0x80aa9988, 0xff112233 }, first.Pixels);
        Assert.Same(first, reverse.FrameAt(49));
        Assert.Equal(1, reverse.FrameIndexAtTick(2));
        Assert.Equal(0, reverse.FrameIndexAtTick(3));
        var last = reverse.FrameAt(50);
        Assert.Equal(new uint[] { 0xff000001, 0xff000002 }, last.Pixels);
        Assert.Same(last, reverse.FrameAtTick(long.MaxValue));
        Assert.Same(last, reverse.FrameAt(long.MaxValue));
        Assert.Throws<ArgumentOutOfRangeException>(() => reverse.FrameAtTick(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => reverse.FrameAt(-1));
        var loop = SpriteAnimationLibrary.Load(source with { Tag = "Flash" });
        Assert.Same(last, loop.FrameAtTick(0));
        Assert.Same(first, loop.FrameAtTick(6));
        Assert.Same(last, loop.FrameAtTick(9));
        var pose = SpriteAnimationLibrary.Load(source with { Tag = "Still" });
        Assert.False(pose.Animated);
        Assert.Same(first, pose.FrameAtTick(1000));
        Assert.Throws<InvalidDataException>(() => SpriteAnimationLibrary.Load(source with { Tag = "still" }));
        GC.KeepAlive(reverse);
    }

    [Theory]
    [InlineData("RIGHT", "RIGHT", true, 2)]
    [InlineData("RIGHT", "LEFT", true, -4)]
    [InlineData("LEFT", "RIGHT", true, -4)]
    [InlineData("LEFT", "RIGHT", false, 2)]
    [InlineData("LEFT", null, true, 2)]
    public void PreviewComparesPlacementDirectionWithItsOwnDefault(string baseline, string? direction, bool mirror, int x)
    {
        SpriteAnimationAssets.Attach(document, manifest);
        var prop = Prop();
        prop.Properties["DefaultDirection"] = baseline;
        prop.Properties["MirrorAnimationFromDirection"] = mirror;
        if (direction != null) prop.Properties["direction"] = direction;
        var clip = SpriteAnimationLibrary.Load(SpriteAnimationLibrary.Resolve(document, prop)!);
        Assert.Equal(new CameraRegion(x, -3, 2, 1), clip.BoundsAtTick(0));
    }

    [Theory]
    [InlineData("ANGLE_0", -4, 2, 2, 1)]
    [InlineData("ANGLE_90", -3, -4, 1, 2)]
    [InlineData("ANGLE_180", 2, -3, 2, 1)]
    [InlineData("ANGLE_270", 2, 2, 1, 2)]
    public void AdapterPoseUsesRuntimeKeysWithoutChangingOtherInstances(string angle, int x, int y, int w, int h)
    {
        var definition = new EntityClassDefinition
        {
            Name = "beacon", RuntimeClass = "prop_sprite",
            Defaults = new() { ["animationAsset"] = Entry, ["DefaultDirection"] = "LEFT", ["upsideDown"] = true }
        };
        var prop = new ProjectEntity
        {
            ClassName = definition.Name,
            RuntimeProperties = new() { ["Direction"] = 4, ["Animating"] = "0" },
            Properties = new() { ["Rotation"] = angle, ["Visible"] = false }
        };
        SpriteAnimationAssets.Attach(document, manifest, prop, definition);
        var frozen = SpriteAnimationLibrary.Load(SpriteAnimationLibrary.Resolve(document, prop)!);
        Assert.False(frozen.Animated);
        Assert.True(frozen.Placement.Hidden);
        Assert.Equal(1, frozen.FrameIndexAtTick(99));
        Assert.Equal(new CameraRegion(x, y, w, h), frozen.BoundsAtTick(99));
        var live = SpriteAnimationLibrary.Load(SpriteAnimationLibrary.Resolve(document, Prop())!);
        Assert.False(live.Placement.Hidden);
        Assert.Same(live.FrameAtTick(0), frozen.FrameAtTick(99));
        Assert.Equal(0, live.FrameIndexAtTick(99));
        Assert.Equal(new CameraRegion(2, -3, 2, 1), live.BoundsAtTick(0));
        GC.KeepAlive(frozen);
    }

    [Fact]
    public void IndexedLinkedCelsKeepTheirFramePaletteAfterAttachmentAndPackaging()
    {
        static byte[] Color(byte r, byte g, byte b) =>
            AsepriteTestFile.Chunk(0x0004, w => w.Write(new byte[] { 1, 0, 1, 1, r, g, b }));
        string path = Path.Combine(root, "colors.ase");
        File.WriteAllBytes(path, AsepriteTestFile.Sprite(2, 1, 8,
            AsepriteTestFile.Frame(20, AsepriteTestFile.Layer(), Color(11, 22, 33), AsepriteTestFile.Cel(0, 2, 1, [0, 1])),
            AsepriteTestFile.Frame(20, Color(44, 55, 66), AsepriteTestFile.Linked(0, 0, x: -1))));
        var result = AsepriteImporter.Import(path, Path.ChangeExtension(path, ".xanim"), new(Columns: 1));
        const string entry = "animations/colors.xanim";
        var prop = Prop(entry);
        SpriteAnimationAssets.Attach(document, result.ManifestPath, prop);
        var clip = SpriteAnimationLibrary.Load(SpriteAnimationLibrary.Resolve(document, prop)!);
        Assert.Equal(new uint[] { 0, 0xff0b1621 }, clip.FrameAtTick(0).Pixels);
        Assert.Equal(new uint[] { 0xff2c3742, 0 }, clip.FrameAtTick(1).Pixels);

        using var zip = new MemoryStream();
        ProjectCompiler.WriteArchive(ProjectCompiler.Compile(document.Project, document.Assets), zip);
        zip.Position = 0;
        var package = LevelPackage.Read(zip);
        package.ValidateForRuntime();
        using var image = package.OpenSpriteAnimationImage(entry);
        using var buffer = new MemoryStream();
        image.CopyTo(buffer);
        Assert.Equal(new uint[] { 0, 0xff0b1621, 0xff2c3742, 0 }, ProjectPng.Decode(buffer.ToArray()).Pixels);
    }

    [Fact]
    public void PingPongUsesCumulativeTickRoundingAndDoesNotRepeatTheEndpoint()
    {
        var bounce = animation with
        {
            Frames = [new(0, 0, 25, 1, 0), new(1, 1, 25, -2, 3)],
            Tags = [new("Bounce", 0, 1, "pingpong", 2)]
        };
        File.WriteAllBytes(manifest, bounce.ToUtf8Bytes());
        SpriteAnimationAssets.Attach(document, manifest, Prop());
        var clip = SpriteAnimationLibrary.Load(SpriteAnimationLibrary.Resolve(document, Assert.Single(document.Project.Entities))!);
        Assert.Equal(new[] { 0, 0, 1, 0, 0, 0 }, Enumerable.Range(0, 6).Select(tick => clip.FrameIndexAtTick(tick)));
    }

    [Fact]
    public void ReplacedSourceBytesInvalidateCachedTagsFramesAndFailures()
    {
        SpriteAnimationAssets.Attach(document, manifest);
        var prop = Prop();
        var old = SpriteAnimationLibrary.Load(SpriteAnimationLibrary.Resolve(document, prop)!);
        document.Assets[Entry] = [0];
        Assert.Throws<InvalidDataException>(() => SpriteAnimationLibrary.Tags(document, Entry));
        document.Assets[Entry] = (animation with { Tags = [] }).ToUtf8Bytes();
        Assert.Equal("Default", Assert.Single(SpriteAnimationLibrary.Tags(document, Entry)));
        document.Assets[Sheet] = ProjectPng.Encode(3, 2, [1, 2, 3, 4, 5, 6]);
        var current = SpriteAnimationLibrary.Load(SpriteAnimationLibrary.Resolve(document, prop)!);
        Assert.Equal("Default", current.Tag);
        Assert.Equal(1u, current.FrameAtTick(0).Pixels[0]);
        Assert.Equal(0x80aa9988u, old.FrameAtTick(0).Pixels[0]);
        document.Assets[Sheet] = ProjectPng.Encode(3, 2, [7, 8, 9, 10, 11, 12]);
        Assert.Equal(7u, SpriteAnimationLibrary.Load(SpriteAnimationLibrary.Resolve(document, prop)!).FrameAtTick(0).Pixels[0]);
    }

    [Fact]
    public void ImportAndPlacementAreOneUndoStepThroughSaveAsBuildAndReimport()
    {
        var definition = new EntityClassDefinition
        {
            Name = "stage_signal", RuntimeClass = "prop_sprite", Defaults = new() { ["animationAsset"] = Entry }
        };
        var entity = new ProjectEntity { ClassName = definition.Name, X = 96, Y = 72, RuntimeProperties = new() { ["ANIMATIONTAG"] = "Flash" } };
        SpriteAnimationAssets.Attach(document, manifest, entity, definition);
        Assert.Equal("Flash", SpriteAnimationLibrary.Resolve(document, Assert.Single(document.Project.Entities))!.Tag);
        definition.Defaults.Clear();
        entity.RuntimeProperties.Clear();
        document.Undo();
        Assert.False(document.Dirty);
        Assert.False(document.CanUndo);
        Assert.Empty(document.Project.EntityClasses);
        Assert.Empty(document.Project.Entities);
        Assert.Empty(SpriteAnimationLibrary.Entries(document));
        Assert.False(document.Assets.ContainsKey(Sheet));
        document.Save(Path.Combine(root, "copy", "Copied.xproject"));
        document.Redo();
        Assert.Equal(entity.Id, Assert.Single(document.Project.Entities).Id);
        document.Save();
        var reopened = MapDocument.Open(document.FilePath);
        Assert.DoesNotContain(ProjectDiagnostics.Inspect(reopened), d => d.Severity == DiagnosticSeverity.Error);
        var entries = ProjectCompiler.Compile(reopened.Project, reopened.Assets);
        using var archive = new MemoryStream();
        ProjectCompiler.WriteArchive(entries, archive);
        archive.Position = 0;
        LevelPackage.Read(archive).ValidateForRuntime();
        archive.Position = 0;
        string importedPath = Path.Combine(root, "Imported.xproject");
        ProjectStorage.Import(archive, importedPath);
        var imported = MapDocument.Open(importedPath);
        var copy = Assert.Single(imported.Project.Entities);
        Assert.Equal((entity.Id, "stage_signal", 96d, 72d), (copy.Id, copy.ClassName, copy.X, copy.Y));
        Assert.Equal("Flash", SpriteAnimationLibrary.Resolve(imported, copy)!.Tag);
    }

    [Fact]
    public void ExistingAdapterSurvivesUndoAndOmittedTagSelectsTheFirstTag()
    {
        var definition = new EntityClassDefinition { Name = "prop_sprite", RuntimeClass = "prop_sprite" };
        document.Project.EntityClasses.Add(definition);
        SpriteAnimationAssets.Attach(document, manifest, Prop(), definition);
        var entity = Assert.Single(document.Project.Entities);
        Assert.False(entity.Properties.ContainsKey("AnimationTag"));
        Assert.Equal("Return", SpriteAnimationLibrary.Resolve(document, entity)!.Tag);
        document.Undo();
        Assert.Same(definition, Assert.Single(document.Project.EntityClasses));
    }

    [Theory]
    [InlineData("animations/Missing.xanim", "")]
    [InlineData("animations/../Signal.xanim", "")]
    [InlineData(@"animations\Signal.xanim", "")]
    [InlineData("", "Flash")]
    [InlineData(Entry, "flash")]
    [InlineData(Entry, " Flash ")]
    public void BadReferencesIdentifyTheEntityWithoutChangingAuthoredValues(string entry, string tag)
    {
        SpriteAnimationAssets.Attach(document, manifest);
        var prop = Prop(entry);
        prop.Properties["AnimationTag"] = tag;
        document.AddEntity(prop);
        Assert.Throws<InvalidDataException>(() => SpriteAnimationLibrary.Resolve(document, prop));
        Assert.Throws<InvalidDataException>(() => ProjectCompiler.Compile(document.Project, document.Assets));
        var issues = ProjectDiagnostics.Inspect(document);
        Assert.Contains(issues, d => d.EntityId == prop.Id && d.Severity == DiagnosticSeverity.Error);
        document.Save();
        var reopened = Assert.Single(MapDocument.Open(document.FilePath).Project.Entities);
        Assert.Equal(entry, reopened.Properties["AnimationAsset"]!.GetValue<string>());
        Assert.Equal(tag, reopened.Properties["AnimationTag"]!.GetValue<string>());
    }

    [Fact]
    public void MalformedManifestMissingOrDamagedImageRemainRepairableAndTargetTheProp()
    {
        SpriteAnimationAssets.Attach(document, manifest, Prop());
        var prop = Assert.Single(document.Project.Entities);
        var json = document.Assets[Entry];
        var png = document.Assets[Sheet];
        void Invalid()
        {
            Assert.Contains(ProjectDiagnostics.Inspect(document), d => d.EntityId == prop.Id && d.Severity == DiagnosticSeverity.Error);
            Assert.Throws<InvalidDataException>(() => ProjectCompiler.Compile(document.Project, document.Assets));
        }
        document.Assets[Entry] = [0];
        Invalid();
        document.Assets[Entry] = json;
        document.Assets.Remove(Sheet);
        Invalid();
        document.Assets[Sheet] = png[..33];
        var broken = SpriteAnimationLibrary.Resolve(document, prop)!;
        var error = Assert.Throws<InvalidDataException>(() => SpriteAnimationLibrary.Load(broken));
        Assert.Contains("Signal.png", error.Message);
        Invalid();
        document.Assets[Sheet] = png;
        document.Project.Assets.RemoveAll(a => a.Entry == Sheet);
        Invalid();
    }

    [Fact]
    public void InvalidPlacementLeavesTheDocumentAndHistoryUnchanged()
    {
        int count = document.Assets.Count;
        var prop = Prop();
        prop.Properties["AnimationTag"] = "unknown";
        Assert.Throws<InvalidDataException>(() => SpriteAnimationAssets.Attach(document, manifest, prop));
        Assert.Throws<InvalidDataException>(() => SpriteAnimationAssets.Attach(document, manifest, Prop("")));
        Assert.Throws<InvalidDataException>(() => SpriteAnimationAssets.Attach(document, manifest, new ProjectEntity()));
        Assert.Throws<InvalidDataException>(() => SpriteAnimationAssets.Attach(document, manifest, Prop(), new() { Name = "other", RuntimeClass = "prop_sprite" }));
        Assert.Throws<InvalidDataException>(() => SpriteAnimationAssets.Attach(document, manifest, Prop(), new() { Name = "prop_sprite", RuntimeClass = "point_console" }));
        document.Project.Entities.Add(prop);
        Assert.Throws<InvalidDataException>(() => SpriteAnimationAssets.Attach(document, manifest, new ProjectEntity { Id = prop.Id, ClassName = "prop_sprite" }));
        Assert.Same(prop, Assert.Single(document.Project.Entities));
        Assert.Empty(document.Project.EntityClasses);
        Assert.Equal(count, document.Assets.Count);
        Assert.Equal(count, document.Project.Assets.Count);
        Assert.False(document.CanUndo);
        Assert.False(document.Dirty);
    }

    [Fact]
    public void PlacementCannotSilentlyBindAnAlreadyAttachedAsset()
    {
        SpriteAnimationAssets.Attach(document, manifest);
        string other = Path.Combine(root, "Other.xanim");
        File.WriteAllBytes(other, (animation with { Image = "Other.png" }).ToUtf8Bytes());
        File.Copy(Path.ChangeExtension(manifest, ".png"), Path.ChangeExtension(other, ".png"));
        Assert.Throws<InvalidDataException>(() => SpriteAnimationAssets.Attach(document, other, Prop()));
        Assert.Empty(document.Project.Entities);
        Assert.Equal(Entry, Assert.Single(SpriteAnimationLibrary.Entries(document)));
        document.Undo();
        Assert.False(document.Dirty);
    }

    [Fact]
    public void PlacementPreflightChecksTheEntityLimitBeforeExportButAllowsAttachmentAlone()
    {
        document.Project.Entities = Enumerable.Range(0, 1788).Select(_ => new ProjectEntity()).ToList();
        Assert.Throws<InvalidDataException>(() => SpriteAnimationAssets.CheckTarget(document, manifest, attach: true, place: true));
        Assert.Throws<InvalidDataException>(() => SpriteAnimationAssets.Attach(document, manifest, Prop()));
        SpriteAnimationAssets.Attach(document, manifest);
        Assert.Equal(Entry, Assert.Single(SpriteAnimationLibrary.Entries(document)));
    }

    [Fact]
    public void MalformedAndDuplicateKeysCannotPreviewAValidLookingBinding()
    {
        SpriteAnimationAssets.Attach(document, manifest);
        var prop = Prop();
        prop.Properties["animationasset"] = Entry;
        Assert.Throws<InvalidDataException>(() => SpriteAnimationLibrary.Resolve(document, prop));
        prop.Properties.Remove("animationasset");
        prop.Properties["AnimationTag"] = 1;
        Assert.Throws<InvalidDataException>(() => SpriteAnimationLibrary.Resolve(document, prop));
        prop.Properties["AnimationTag"] = "Flash";
        prop.RuntimeProperties["ANIMATIONTAG"] = "Return";
        Assert.Throws<InvalidDataException>(() => SpriteAnimationLibrary.Resolve(document, prop));
    }

    [Fact]
    public void TruncatedPayloadWithValidHeaderDoesNotLeaveAnUndoableAttachment()
    {
        string path = Path.ChangeExtension(manifest, ".png");
        File.WriteAllBytes(path, File.ReadAllBytes(path)[..33]);
        Assert.Throws<InvalidDataException>(() => SpriteAnimationAssets.Attach(document, manifest, Prop()));
        Assert.Empty(SpriteAnimationLibrary.Entries(document));
        Assert.Empty(document.Project.Entities);
        Assert.False(document.CanUndo);
        Assert.False(document.Dirty);
    }

    [Fact]
    public void LegacyBlankValuesAndOtherEntityClassesNeedNoAnimation()
    {
        var legacy = Prop("  ");
        legacy.Properties["AnimationTag"] = null;
        Assert.Null(SpriteAnimationLibrary.Resolve(document, legacy));
        var unrelated = Prop();
        unrelated.ClassName = "point_console";
        Assert.Null(SpriteAnimationLibrary.Resolve(document, unrelated));
        document.AddEntity(legacy);
        Assert.DoesNotContain(ProjectDiagnostics.Inspect(document), d => d.EntityId == legacy.Id);
    }
}
