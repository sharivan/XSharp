using System.IO.Compression;
using System.Text.Json.Nodes;
using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class ProjectStorageTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "xsharp-project-storage-" + Guid.NewGuid().ToString("N"));
    private string PathFor(string name) => Path.Combine(root, name);
    private string Source => PathFor("Source.xproject");
    private string Copy => PathFor("Copy.xproject");
    private const string Palette = "palettes/terrain.json";
    private MapDocument New() => new(ProjectTemplate.Create(Source), Source);
    private static string PalettePath(MapDocument document) =>
        ProjectStorage.AssetPath(document.FilePath, document.Project.Assets.Single(a => a.Entry == Palette));

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void FailedValidationPreservesOriginalSourceLinksAndPendingEdits(bool saveAs)
    {
        var document = New();
        var links = document.Project.Assets.Select(a => a.File).ToArray();
        var original = File.ReadAllBytes(PalettePath(document));
        document.UpdateJsonAsset(Palette, node => node["edited"] = true);
        document.Project.Name = "";
        Assert.Throws<InvalidDataException>(() => document.Save(saveAs ? Copy : null));
        Assert.Equal(Source, document.FilePath);
        Assert.Equal(links, document.Project.Assets.Select(a => a.File));
        Assert.True(document.Dirty);
        Assert.True(document.CanUndo);
        Assert.Equal(original, MapDocument.Open(Source).Assets[Palette]);
        Assert.False(File.Exists(Copy));
        Assert.False(Directory.Exists(PathFor("Copy.assets")));
        document.Project.Name = "Repaired";
        document.Save();
        Assert.Equal(document.Assets[Palette], MapDocument.Open(Source).Assets[Palette]);
        Assert.False(document.Dirty);
    }

    [Fact]
    public void FailedManifestPublicationKeepsOriginalLocationAndCanRetry()
    {
        var document = New();
        document.UpdateJsonAsset(Palette, node => node["edited"] = true);
        Directory.CreateDirectory(Copy);
        Assert.ThrowsAny<IOException>(() => document.Save(Copy));
        Assert.Equal(Source, document.FilePath);
        Assert.True(document.Dirty);
        Assert.False(Directory.Exists(PathFor("Copy.assets")));
        Directory.Delete(Copy);
        document.Save(Copy);
        Assert.Equal(Copy, document.FilePath);
        Assert.Equal(document.Assets[Palette], MapDocument.Open(Copy).Assets[Palette]);
    }

    [Fact]
    public void LatePublicationConflictRollsBackReplacedAndNewFilesAndAllowsRetry()
    {
        var document = New();
        byte[] manifest = File.ReadAllBytes(Source);
        byte[] palette = File.ReadAllBytes(PalettePath(document));
        document.UpdateJsonAsset(Palette, node => node["edited"] = true);

        void AddSource(string name, string path)
        {
            string entry = "scripts/" + name + ".lua";
            document.Project.Assets.Add(new() { Entry = entry, File = path });
            document.Assets[entry] = "return 1"u8.ToArray();
        }
        AddSource("first", "first.lua");
        // Preparing the last source creates a directory at the preceding file's
        // destination. Publication must roll back even when all staging succeeded.
        AddSource("second", "conflict");
        AddSource("third", "conflict/third.lua");
        Assert.ThrowsAny<IOException>(() => document.Save());
        Assert.True(document.Dirty);
        Assert.Equal(manifest, File.ReadAllBytes(Source));
        Assert.Equal(palette, File.ReadAllBytes(PalettePath(document)));
        Assert.False(File.Exists(PathFor("first.lua")));
        Assert.False(Directory.Exists(PathFor("conflict")));
        Assert.Empty(Directory.EnumerateFiles(root, "*.tmp", SearchOption.AllDirectories));
        Assert.Empty(Directory.EnumerateFiles(root, "*.bak", SearchOption.AllDirectories));
        document.Project.Assets[^2].File = "second.lua";
        document.Save();
        Assert.Equal(document.Assets[Palette], MapDocument.Open(Source).Assets[Palette]);
    }

    [Fact]
    public void SaveAsGuardsSourceAndUnrelatedFilesButCanReplaceAPreviousCopy()
    {
        var document = New();
        string palette = PalettePath(document);
        var original = File.ReadAllBytes(palette);
        document.UpdateJsonAsset(Palette, node => node["edited"] = true);
        Assert.Throws<IOException>(() => document.Save(palette));
        Assert.Throws<IOException>(() => document.Save(PathFor("Source.other")));
        string other = PathFor("Copy.assets/palettes/terrain.json");
        Directory.CreateDirectory(Path.GetDirectoryName(other)!);
        File.WriteAllText(other, "another project");
        Assert.Throws<IOException>(() => document.Save(Copy));
        Assert.Equal("another project", File.ReadAllText(other));
        Assert.False(File.Exists(Copy));
        Assert.Equal(original, File.ReadAllBytes(palette));
        File.Delete(other);
        document.Save(Copy);
        string note = PathFor("Copy.assets/notes.txt");
        File.WriteAllText(note, "keep");
        var next = MapDocument.Open(Source);
        next.Save(Copy);
        Assert.Equal(original, File.ReadAllBytes(other));
        Assert.Equal("keep", File.ReadAllText(note));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RestoringAnAssetAfterSaveAsNeverWritesBackToItsOriginalLocation(bool undoDeletion)
    {
        var document = New();
        const string entry = "scripts/extra.lua";
        var asset = new ProjectAsset { Entry = entry, File = "Source.assets/" + entry };
        void Add() { document.Project.Assets.Add(asset); document.Assets.Add(entry, "return 1"u8.ToArray()); }
        void Remove() { document.Project.Assets.Remove(asset); document.Assets.Remove(entry); }
        document.Edit("Add script", Remove, Add);
        document.Save();
        if (undoDeletion) document.Edit("Delete script", Add, Remove);
        else document.Undo();
        document.Save(Copy);
        if (undoDeletion) document.Undo();
        else document.Redo();
        Assert.True(document.Dirty);
        Assert.Equal("Copy.assets/" + entry, asset.File);
        document.Assets[entry] = "return 2"u8.ToArray();
        document.Save();
        Assert.Equal("return 1"u8.ToArray(), MapDocument.Open(Source).Assets[entry]);
        Assert.Equal("return 2"u8.ToArray(), MapDocument.Open(Copy).Assets[entry]);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void ExternalChangesArePreservedAndTheOpenDocumentCanBeRecoveredWithSaveAs(bool editManifest)
    {
        var document = New();
        document.UpdateJsonAsset(Palette, node => node["editor"] = true);
        if (editManifest)
        {
            var other = MapDocument.Open(Source);
            other.Paint("ForegroundLayout", 0, 0, 2);
            other.Save();
        }
        else
        {
            var node = ProjectStorage.ReadJsonAsset(document.Assets[Palette]);
            node["other"] = true;
            File.WriteAllText(PalettePath(document), node.ToJsonString());
        }
        var manifest = File.ReadAllBytes(Source);
        var palette = File.ReadAllBytes(PalettePath(document));
        Assert.Throws<IOException>(() => document.Save());
        Assert.True(document.Dirty);
        document.Save(Copy);
        Assert.Equal(manifest, File.ReadAllBytes(Source));
        Assert.Equal(palette, File.ReadAllBytes(PathFor("Source.assets/" + Palette)));
        Assert.Equal(document.Assets[Palette], MapDocument.Open(Copy).Assets[Palette]);
    }

    [Fact]
    public void OpeningAssetsCannotAdoptANewerManifestAsTheVersionOfAnOlderSnapshot()
    {
        var other = New();
        var loaded = ProjectStorage.Load(Source);
        // The editor resolves classes and reads external assets between parsing
        // the manifest and recording the versions for the open document.
        other.Paint("ForegroundLayout", 0, 0, 2);
        other.Save();
        byte[] newer = File.ReadAllBytes(Source);
        var mine = new MapDocument(loaded, Source);
        mine.UpdateJsonAsset(Palette, node => node["editor"] = true);

        Assert.Throws<IOException>(() => mine.Save());
        Assert.Equal(newer, File.ReadAllBytes(Source));
        Assert.Equal(other.Assets[Palette], File.ReadAllBytes(PalettePath(mine)));
        Assert.True(mine.Dirty);
        Assert.True(mine.CanUndo);
        mine.Save(Copy);
        Assert.False(mine.Dirty);
        Assert.Equal(mine.Assets[Palette], MapDocument.Open(Copy).Assets[Palette]);
        Assert.Equal(newer, File.ReadAllBytes(Source));
    }

    [Fact]
    public void AReplacementEditedAfterStagingSurvivesAndEarlierPublicationsRollBack()
    {
        var document = New();
        string palette = PalettePath(document), added = PathFor("added.lua");
        byte[] originalPalette = File.ReadAllBytes(palette), manifest = File.ReadAllBytes(Source);
        var timestamp = File.GetLastWriteTimeUtc(Source);
        byte[] concurrent;
        using (var batch = new ProjectWriteBatch())
        {
            batch.Stage(palette, true, stream => stream.Write("staged"u8));
            batch.Stage(added, false, stream => stream.Write("return 1"u8));
            batch.Stage(Source, true, stream => stream.Write(manifest));
            var other = ProjectStorage.Load(Source);
            other.Name = "New label";
            ProjectStorage.Save(other, Source);
            File.SetLastWriteTimeUtc(Source, timestamp);
            concurrent = File.ReadAllBytes(Source);
            Assert.Equal(manifest.Length, concurrent.Length);
            Assert.False(manifest.SequenceEqual(concurrent));
            Assert.Throws<IOException>(batch.Commit);
        }
        Assert.Equal(concurrent, File.ReadAllBytes(Source));
        Assert.Equal(originalPalette, File.ReadAllBytes(palette));
        Assert.False(File.Exists(added));
        Assert.Empty(Directory.EnumerateFiles(root, "*.tmp", SearchOption.AllDirectories));
        Assert.Empty(Directory.EnumerateFiles(root, "*.bak", SearchOption.AllDirectories));
    }

    private sealed class DuringAssetRead(Dictionary<string, byte[]> source, Action change)
        : Dictionary<string, byte[]>(source, StringComparer.Ordinal), IReadOnlyDictionary<string, byte[]>
    {
        private bool changed;
        bool IReadOnlyDictionary<string, byte[]>.TryGetValue(string key,
            [System.Diagnostics.CodeAnalysis.MaybeNullWhen(false)] out byte[] value)
        {
            if (!changed)
            {
                changed = true;
                change();
            }
            return TryGetValue(key, out value);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AConcurrentSaveDuringAssetPreparationCannotReplaceTheValidatedManifest(bool saveAs)
    {
        var document = New();
        if (saveAs) MapDocument.Open(Source).Save(Copy);
        string target = saveAs ? Copy : Source;
        var other = MapDocument.Open(target);
        other.Paint("ForegroundLayout", 0, 0, 2);
        var versions = ProjectStorage.SourceVersions(document.Project, Source, document.Assets);
        document.UpdateJsonAsset(Palette, node => node["editor"] = true);
        var assets = new DuringAssetRead(document.Assets, () => other.Save());

        Assert.Throws<IOException>(() => ProjectStorage.SaveDocument(document.Project, Source, target, assets, versions));
        Assert.False(other.Dirty);
        Assert.True(document.Dirty);
        Assert.Equal(Source, document.FilePath);
        var reopened = MapDocument.Open(target);
        Assert.Equal(2, reopened.Project.Layers[0].Cells[0]);
        Assert.Equal(other.Assets[Palette], reopened.Assets[Palette]);
    }

    [Fact]
    public void ATruncatedStagedManifestCannotReplaceTheProjectOrLeaveAPublishedAsset()
    {
        var document = New();
        string palette = PalettePath(document);
        byte[] originalPalette = File.ReadAllBytes(palette), manifest = File.ReadAllBytes(Source);
        using (var batch = new ProjectWriteBatch())
        {
            batch.Stage(palette, true, stream => stream.Write("staged"u8));
            batch.Stage(Source, true, stream => stream.Write(manifest));
            string pending = Assert.Single(Directory.EnumerateFiles(root, "*.tmp", SearchOption.TopDirectoryOnly));
            using (var file = File.OpenWrite(pending)) file.SetLength(12);
            Assert.Throws<IOException>(batch.Commit);
        }
        Assert.Equal(manifest, File.ReadAllBytes(Source));
        Assert.Equal(originalPalette, File.ReadAllBytes(palette));
        Assert.Empty(Directory.EnumerateFiles(root, "*.tmp", SearchOption.AllDirectories));
        Assert.Empty(Directory.EnumerateFiles(root, "*.bak", SearchOption.AllDirectories));
    }

    [Fact]
    public void MissingReferencedSourceCannotSilentlyDisappearFromTheLastGoodBuild()
    {
        var document = New();
        string package = PathFor("Stage.xlevel");
        document.Build(package);
        byte[] previous = File.ReadAllBytes(package);
        document.Project.Assets.Add(new() { Entry = "scripts/extra.lua", File = "missing.lua" });
        document.Save();
        var failure = Assert.Throws<InvalidDataException>(() => document.Build(package));
        Assert.Contains("scripts/extra.lua", failure.Message);
        Assert.Equal(previous, File.ReadAllBytes(package));
    }

    [Fact]
    public void LateImportFailureDoesNotLeaveAnUnusableProjectOrBlockRetry()
    {
        var document = New();
        var entries = ProjectCompiler.Compile(document.Project, document.Assets);
        entries["authoring/compositions.json"] = "[{\"name\":\"\"}]"u8.ToArray();
        using var package = new MemoryStream();
        ProjectCompiler.WriteArchive(entries, package);
        package.Position = 0;
        Assert.Throws<InvalidDataException>(() => ProjectStorage.Import(package, Copy));
        Assert.False(Directory.Exists(PathFor("Copy.assets")));
        Assert.False(File.Exists(Copy));
        document.Build(PathFor("Stage.xlevel"));
        ProjectStorage.Import(PathFor("Stage.xlevel"), Copy);
        Assert.Equal(document.Assets[Palette], MapDocument.Open(Copy).Assets[Palette]);
    }

    [Theory]
    [InlineData("images/A.png", "images/a.png")]
    [InlineData("images/normal.png", "images/.. /unsafe.png")]
    [InlineData("images/normal.png", "images/NUL.png")]
    [InlineData("images/normal.png", "images/normal.png/more.png")]
    public void NonPortableArchiveEntriesAreRejectedBeforeWritingAnyFiles(string first, string second)
    {
        var document = New();
        using var package = new MemoryStream();
        ProjectCompiler.WriteArchive(ProjectCompiler.Compile(document.Project, document.Assets), package);
        using (var zip = new ZipArchive(package, ZipArchiveMode.Update, true))
            foreach (string entry in new[] { first, second })
            {
                using var stream = zip.CreateEntry(entry).Open();
                stream.WriteByte(1);
            }
        package.Position = 0;
        Assert.Throws<InvalidDataException>(() => ProjectStorage.Import(package, Copy));
        Assert.False(File.Exists(Copy));
        Assert.False(Directory.Exists(PathFor("Copy.assets")));
    }

    [Fact]
    public void ARejectedImplicitStrokeDoesNotSwallowTheNextUndoablePaint()
    {
        var document = New();
        var layer = document.Project.Layers[0];
        layer.Locked = true;
        Assert.Throws<InvalidOperationException>(() => document.Paint(layer.Name, 0, 0, 3));
        layer.Locked = false;
        document.Paint(layer.Name, 0, 0, 3);
        Assert.True(document.CanUndo);
        document.Undo();
        Assert.False(document.Dirty);
        Assert.Equal(-1, layer.Cells[0]);
    }

    [Fact]
    public void ARejectedUndoOrRedoCanBeRetriedWithoutLosingTheHistoryEntry()
    {
        var document = New();
        bool reject = false;
        void Apply(string name)
        {
            if (reject) throw new InvalidOperationException();
            document.Project.Name = name;
        }
        document.Edit("Rename", () => Apply("New level"), () => Apply("Renamed"));
        reject = true;
        Assert.Throws<InvalidOperationException>(document.Undo);
        Assert.Equal("Rename", document.UndoName);
        reject = false;
        document.Undo();
        Assert.False(document.Dirty);
        reject = true;
        Assert.Throws<InvalidOperationException>(document.Redo);
        Assert.Equal("Rename", document.RedoName);
        reject = false;
        document.Redo();
        Assert.Equal("Renamed", document.Project.Name);
        Assert.True(document.Dirty);
    }

    public void Dispose()
    {
        if (Directory.Exists(root)) Directory.Delete(root, true);
    }
}
