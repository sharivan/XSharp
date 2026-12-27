using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class TileLibraryStorageTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "xsharp-tile-library-" + Guid.NewGuid().ToString("N"));
    private string Library => Path.Combine(root, "Library.xtileset.json");
    private string Resources => Path.Combine(root, "Library.xtileset.assets");

    private MapDocument New()
    {
        string path = Path.Combine(root, "Source.xproject");
        return new(ProjectTemplate.Create(path), path);
    }

    [Theory]
    [InlineData("licenses/notice.txt")]
    [InlineData("images/source.png")]
    public void MissingLibraryResourcePreservesThePreviousManifestAndAllowsRetry(string entry)
    {
        var document = New();
        var library = TileDefinitions.FromTilemap(document.Assets, document.Project.Layers[0].Tilemap);
        if (entry.StartsWith("licenses/")) library.Notices.Add(entry);
        else library.SourceImage = entry;
        File.WriteAllText(Library, "previous manifest");
        var error = Assert.Throws<InvalidDataException>(() => library.Export(Library, document.Assets));
        Assert.Contains(entry, error.Message);
        Assert.Equal("previous manifest", File.ReadAllText(Library));
        Assert.False(Directory.Exists(Resources));
        document.Assets[entry] = [1, 2, 3];
        library.Export(Library, document.Assets);
        Assert.Equal(document.Assets[entry], TileDefinitions.Load(Library).ReadResources(Library)[entry]);
        Assert.Empty(library.Resources);
    }

    [Fact]
    public void PreviewEntryNamesAreValidatedBeforeAnySourceIsWritten()
    {
        var document = New();
        var library = TileDefinitions.FromTilemap(document.Assets, document.Project.Layers[0].Tilemap);
        var palette = document.Assets["palettes/terrain.json"];
        document.Assets.Remove("palettes/terrain.json");
        document.Assets["palettes/../../keep.json"] = palette;
        string keep = Path.Combine(root, "keep.json");
        File.WriteAllText(keep, "unrelated");
        Assert.Throws<InvalidDataException>(() => library.Export(Library, document.Assets));
        Assert.Equal("unrelated", File.ReadAllText(keep));
        Assert.False(Directory.Exists(Resources));
        Assert.False(File.Exists(Library));
    }

    public void Dispose()
    {
        if (Directory.Exists(root)) Directory.Delete(root, true);
    }
}
