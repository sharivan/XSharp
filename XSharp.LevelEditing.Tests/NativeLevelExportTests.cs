using XSharp.Engine.IO;
using XSharp.Exporter;
using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class NativeLevelExportTests : IDisposable
{
    private readonly DirectoryInfo root = Directory.CreateTempSubdirectory("xsharp-stage-filenames-");

    private string Package(string game, int stage)
    {
        string project = Path.Combine(root.FullName, "input.xproject");
        var source = ProjectTemplate.Create(project, game: game);
        source.Metadata["stageId"] = stage;
        string path = Path.ChangeExtension(project, ".xlevel");
        new MapDocument(source, project).Build(path);
        return path;
    }

    [Theory]
    [InlineData("X1", 0, "00_Highway_Stage_(Vile)")]
    [InlineData("X1", 8, "08_Snow_Mountain_Stage_(Chill_Penguin)")]
    [InlineData("X2", 3, "03_Deep-Sea_Base_Stage_(Bubble_Crab)")]
    [InlineData("X2", 12, "12_X-Hunter_Stage_4_-_Boss_Rush")]
    [InlineData("X3", 10, "10_Doppler_Stage_1_(Godkarmachine_O_Inary)")]
    [InlineData("X3", 11, "11_Doppler_Stage_2_-_Vile_destroyed_(Volt_Kurageil)")]
    [InlineData("X3", 12, "12_Doppler_Stage_3_(Dr._Doppler)")]
    [InlineData("X3", 14, "14_Doppler_Stage_2_(Vile_Mk-II)")]
    public void DirectoryOutputsUseTheCatalogStemForBothProductsAndTheirAssets(string game, int stage, string stem)
    {
        string original = Package(game, stage);
        string directory = root.CreateSubdirectory("out").FullName;
        var result = LevelExport.Convert(original, directory, LevelExportFormat.Both);
        Assert.Equal(Path.Combine(directory, stem + ".xlevel"), result.RuntimeFile);
        Assert.Equal(Path.Combine(directory, stem + ".xproject"), result.ProjectFile);
        Assert.Equal(File.ReadAllBytes(original), File.ReadAllBytes(result.RuntimeFile));
        var project = MapDocument.Open(result.ProjectFile);
        Assert.NotEmpty(project.Project.Assets);
        Assert.All(project.Project.Assets, asset => Assert.StartsWith(stem + ".assets/", asset.File));
        string rebuilt = Path.Combine(directory, "rebuilt.xlevel");
        project.Build(rebuilt);
        Assert.Equal(stage, LevelPackage.Read(rebuilt).Stage);
    }

    [Theory]
    [InlineData(LevelExportFormat.Runtime)]
    [InlineData(LevelExportFormat.Editable)]
    [InlineData(LevelExportFormat.Both)]
    public void ExplicitExportPathsRetainTheAuthorsFileName(LevelExportFormat format)
    {
        string original = Package("X1", 8);
        string path = Path.Combine(root.FullName, "My.Project.xlevel");
        var result = LevelExport.Convert(original, path, format);
        Assert.Equal(format == LevelExportFormat.Editable ? null : path, result.RuntimeFile);
        Assert.Equal(format == LevelExportFormat.Runtime ? null : Path.ChangeExtension(path, ".xproject"), result.ProjectFile);
    }

    public void Dispose() => root.Delete(recursive: true);
}
