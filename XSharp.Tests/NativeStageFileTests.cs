using System.Text.Json.Nodes;
using XSharp.Engine.Levels;
using Xunit;

namespace XSharp.Tests;

public sealed class NativeStageFileTests : IDisposable
{
    private readonly DirectoryInfo root = Directory.CreateTempSubdirectory("xsharp-stage-aliases-");

    [Theory]
    [InlineData("X1", 13)]
    [InlineData("X2", 13)]
    [InlineData("X3", 15)]
    public void CatalogStemsAreUniqueAndUseTheDecimalIdForEveryRawStage(string game, int count)
    {
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        for (int i = 0; i < count; i++)
        {
            string stem = Assert.IsType<string>(NativeStageFiles.Stem(game, i));
            Assert.StartsWith(FormattableString.Invariant($"{i:D2}_"), stem);
            Assert.DoesNotContain(' ', stem);
            Assert.DoesNotContain("()", stem);
            Assert.Equal(game != "X2" || i != 12, stem.EndsWith(')'));
            Assert.True(names.Add(stem));
        }
        Assert.Null(NativeStageFiles.Stem(game, count));
        Assert.Null(NativeStageFiles.Stem(game, -1));
    }

    [Fact]
    public void ATransporterOnlyConsidersTheExpectedTwoSiblingPaths()
    {
        string directory = root.CreateSubdirectory("X3").FullName;
        string old = Path.Combine(directory, "09.xlevel");
        string titled = Path.Combine(directory, "09_Vile_Stage_(Vile_Mk-II).xlevel");
        string unrelated = Path.Combine(directory, "09_Alternate.xlevel");
        File.WriteAllText(unrelated, "custom");
        Assert.Equal(old, NativeStageFiles.Sibling(directory, "X3", 9, false));
        File.WriteAllText(titled, "new");
        Assert.Equal(titled, NativeStageFiles.Sibling(directory, "X3", 9, false));
        Assert.Equal(titled, LevelDefinition.FromFile(old).FilePath);
        Assert.Equal(unrelated, LevelDefinition.FromFile(unrelated).FilePath);
        File.WriteAllText(old, "old");
        Assert.Equal(titled, NativeStageFiles.Sibling(directory, "X3", 9, true));
        Assert.Equal(old, NativeStageFiles.Sibling(directory, "X3", 9, false));
        Assert.Equal(old, LevelDefinition.FromFile(old).FilePath);
        File.Delete(titled);
        Assert.Equal(old, LevelDefinition.FromFileState("xsharp-level:" + titled).FilePath);
        File.Delete(unrelated);
        Assert.Equal(unrelated, LevelDefinition.FromFile(unrelated).FilePath);
    }

    [Fact]
    public void LegacyVileSaveCanSelectTheAlternateRouteInATitledDopplerPackage()
    {
        string directory = root.CreateSubdirectory("X3").FullName;
        string path = Path.Combine(directory, "11_Doppler_Stage_2_-_Vile_destroyed_(Volt_Kurageil).xlevel");
        var fixture = LevelPackageTests.Fixture();
        fixture["level.json"]["game"] = "X3";
        fixture["level.json"]["stageId"] = 11;
        fixture["layouts/variants.json"] = JsonNode.Parse("""
            [{"condition":"VileAlive","directory":16,"tilemap":"test","changes":[]}]
            """)!;
        fixture["events/vile-alive.json"] = JsonNode.Parse("""
            {"stageId":14,"events":[],"entities":[],"checkpoints":[],"animations":{},"resources":[]}
            """)!;
        using var package = LevelPackageTests.Archive(fixture);
        File.WriteAllBytes(path, package.ToArray());
        var saved = LevelDefinition.FromFileState("xsharp-level:" + Path.Combine(directory, "14.xlevel"));
        Assert.Equal(path, saved.FilePath);
        Assert.Equal(StageVariant.VileAlive, saved.Variant);
        Assert.Equal(saved.FileStateReference, LevelDefinition.FromFileState(saved.FileStateReference).FileStateReference);
    }

    public void Dispose() => root.Delete(recursive: true);
}
