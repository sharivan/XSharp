using System.Text;
using System.Text.Json.Nodes;
using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class LuaScriptEditingTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "xsharp-script-edit-" + Guid.NewGuid().ToString("N"));
    private string Source => Path.Combine(root, "Map.xproject");
    private string Copy => Path.Combine(root, "Copy.xproject");
    private const string Index = "scripts/scripts.json";
    private MapDocument New() => new(ProjectTemplate.Create(Source), Source);

    [Theory]
    [InlineData(Index)]
    [InlineData("Scripts/Scripts.json")]
    public void MissingDeclaredIndexCannotBeReplacedOrDuplicatedByANewScript(string entry)
    {
        var document = New();
        document.Project.Assets.Add(new() { Entry = entry, File = "shared/scripts.json" });
        document.Save();
        var diagnostics = new List<ProjectDiagnostic>();
        var recovered = new MapDocument(ProjectStorage.Load(Source), Source, diagnostics.Add);
        Assert.Contains(diagnostics, d => d.Source == entry);
        recovered.Paint("ForegroundLayout", 1, 1, 3);
        recovered.Undo();
        var assets = recovered.Assets.Keys.ToArray();
        var references = recovered.Project.Assets.ToArray();
        var error = Assert.Throws<InvalidDataException>(() => recovered.AddLuaScript("return 2"));
        Assert.Contains(entry, error.Message);
        Assert.Equal(assets, recovered.Assets.Keys.ToArray());
        Assert.Equal(references, recovered.Project.Assets.ToArray());
        Assert.False(recovered.Dirty);
        Assert.True(recovered.CanRedo);
        recovered.Redo();
        recovered.Save();
        Assert.Equal("shared/scripts.json", ProjectStorage.Load(Source).Assets.Single(a => a.Entry == entry).File);
        Assert.False(File.Exists(Path.Combine(root, "shared", "scripts.json")));
        Assert.Throws<IOException>(() => recovered.Save(Copy));
        Assert.False(File.Exists(Copy));
    }

    [Fact]
    public void MissingIndexCanBeRestoredOnDiskAndExtendedWithoutReplacingItsLink()
    {
        var document = New();
        document.Project.Assets.Add(new() { Entry = Index, File = "shared/scripts.json" });
        document.Save();
        string shared = Path.Combine(root, "shared", "scripts.json");
        Directory.CreateDirectory(Path.GetDirectoryName(shared)!);
        File.WriteAllText(shared, "[{\"id\":\"one\",\"custom\":true}]", new UTF8Encoding(true));
        var repaired = MapDocument.Open(Source);
        var original = File.ReadAllBytes(shared);
        string id = repaired.AddLuaScript("return 2");
        string entry = "scripts/" + id + ".lua";
        var index = JsonNode.Parse(repaired.Assets[Index])!.AsArray();
        Assert.True(index[0]!["custom"]!.GetValue<bool>());
        Assert.Equal(entry, index[1]!["file"]!.GetValue<string>());
        Assert.Equal("shared/scripts.json", repaired.Project.Assets.Single(a => a.Entry == Index).File);
        repaired.Undo();
        Assert.False(repaired.Dirty);
        Assert.Equal(original, repaired.Assets[Index]);
        Assert.False(repaired.Assets.ContainsKey(entry));
        repaired.Redo();
        repaired.Save(Copy);
        Assert.Equal(original, File.ReadAllBytes(shared));
        var copy = MapDocument.Open(Copy);
        Assert.Equal("return 2", Encoding.UTF8.GetString(copy.Assets[entry]));
        Assert.Equal(repaired.Assets[Index], copy.Assets[Index]);
    }

    [Fact]
    public void FirstScriptIsOneUndoStepAndRedoAfterSaveAsUsesOnlyTheNewProject()
    {
        var document = New();
        string id = document.AddLuaScript("return 1");
        string entry = "scripts/" + id + ".lua";
        document.Undo();
        Assert.False(document.Dirty);
        Assert.False(document.CanUndo);
        Assert.False(document.Assets.ContainsKey(Index));
        Assert.False(document.Assets.ContainsKey(entry));
        document.Save(Copy);
        document.Redo();
        document.Save();
        Assert.False(Directory.Exists(Path.Combine(root, "Map.assets", "scripts")));
        var copy = MapDocument.Open(Copy);
        Assert.Equal("return 1", Encoding.UTF8.GetString(copy.Assets[entry]));
        Assert.Equal(id, JsonNode.Parse(copy.Assets[Index])![0]!["id"]!.GetValue<string>());
    }

    public void Dispose()
    {
        if (Directory.Exists(root)) Directory.Delete(root, true);
    }
}
