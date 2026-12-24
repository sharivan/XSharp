using System.Text.Json.Nodes;
using XSharp.Engine.IO;
using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class ProjectDiagnosticsTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "xsharp-project-diagnostics-" + Guid.NewGuid().ToString("N"));
    private string ProjectFile => Path.Combine(root, "Test.xproject");
    private MapDocument New() { Directory.CreateDirectory(root); ProjectTemplate.Create(ProjectFile); return MapDocument.Open(ProjectFile); }
    private static ProjectEntity Trigger(string property) => new() { ClassName = "trigger_change_dynamic_property", X = 100, Y = 100,
        Properties = new() { ["prop"] = property, ["orientation"] = "vertical", ["forward"] = 1, ["backward"] = 0 } };
    [Theory]
    [InlineData("objectTile  ")]
    [InlineData(" BACKGROUND_TILE ")]
    [InlineData(" Palette ")]
    public void SupportedDynamicPropertySpellingsRemainLosslessAndBuild(string property)
    {
        var document = New(); var trigger = Trigger(property); document.AddEntity(trigger);
        Assert.DoesNotContain("resources/index.json", document.Assets.Keys);
        Assert.DoesNotContain(ProjectDiagnostics.Inspect(document), d => d.Severity == DiagnosticSeverity.Error);
        document.Build(Path.Combine(root, "Test.xlevel")); document.Save();
        Assert.Equal(property, ProjectStorage.Load(ProjectFile).Entities.Single().Properties["prop"]!.ToString());
    }
    [Fact]
    public void IndependentEntityErrorsDoNotRemoveEntitiesOrPreventSourceSave()
    {
        var document = New(); var a = Trigger("unknown"); var b = Trigger("also_unknown"); document.AddEntity(a); document.AddEntity(b);
        var diagnostics = ProjectDiagnostics.Inspect(document);
        Assert.Contains(diagnostics, d => d.EntityId == a.Id && d.Severity == DiagnosticSeverity.Error);
        Assert.Contains(diagnostics, d => d.EntityId == b.Id && d.Severity == DiagnosticSeverity.Error);
        document.Save(); Assert.Equal(2, MapDocument.Open(ProjectFile).Project.Entities.Count);
        Assert.Throws<InvalidDataException>(() => document.Build(Path.Combine(root, "invalid.xlevel")));
        LevelSettingsEditor.SetPoint(document, 0, "spawn", 80, 100); // An unrelated invalid entity must not veto this repair.
        Assert.Equal(80, LevelSettingsEditor.Number(document.Project.Checkpoints[0]!["spawn"]!["x"]));
    }
    [Fact]
    public void MissingAssetsAreReportedButTheirReferencesSurviveSaving()
    {
        var document = New(); var missing = new ProjectAsset { Entry = "scripts/missing.lua", File = "missing.lua" };
        document.Project.Assets.Add(missing); document.Save(); // The normal save preserves unresolved authoring references.
        Assert.Throws<FileNotFoundException>(() => MapDocument.Open(ProjectFile));
        var diagnostics = new List<ProjectDiagnostic>(); var recovered = new MapDocument(ProjectStorage.Load(ProjectFile), ProjectFile, diagnostics.Add);
        Assert.Contains(diagnostics, d => d.Source == missing.Entry);
        recovered.Save(); Assert.Contains(ProjectStorage.Load(ProjectFile).Assets, a => a.Entry == missing.Entry);
        Assert.Throws<IOException>(() => recovered.Save(Path.Combine(root, "Copy.xproject")));
        Assert.False(File.Exists(Path.Combine(root, "Copy.xproject")));
    }
    public void Dispose()
    {
        string target = Path.GetFullPath(root), temp = Path.GetFullPath(Path.GetTempPath());
        if (!target.StartsWith(temp, StringComparison.OrdinalIgnoreCase) || !Path.GetFileName(target).StartsWith("xsharp-project-diagnostics-")) throw new IOException("Unexpected test cleanup path.");
        if (Directory.Exists(target)) Directory.Delete(target, true);
    }
}
