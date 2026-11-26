using System.IO.Compression;
using System.Text.Json.Nodes;
using XSharp.Engine.IO;
using XSharp.Exporter;
using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class ProjectTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "xsharp-level-editing-" + Guid.NewGuid().ToString("N"));
    private string PathFor(string name) => Path.Combine(root, name);
    private MapDocument New(int width = 32, int height = 16) { string path = PathFor(Guid.NewGuid().ToString("N") + ".xproject"); return new(ProjectTemplate.Create(path, "Test", width, height), path); }

    [Fact]
    public void NewProjectHasExternalAssetsAndBuildsADeterministicPlayableRuntimePackage()
    {
        var document = New(); string one = PathFor("one.xlevel"), two = PathFor("two.xlevel"); document.Build(one); document.Build(two);
        Assert.Equal(File.ReadAllBytes(one), File.ReadAllBytes(two));
        var json = File.ReadAllText(document.FilePath); Assert.Contains("xsharp.level-project", json); Assert.DoesNotContain("\"pixels\"", json);
        Assert.All(document.Project.Assets, a => Assert.True(File.Exists(ProjectStorage.AssetPath(document.FilePath, a))));
        using var input = File.OpenRead(one); var package = LevelPackage.Read(input); package.ValidateForRuntime();
        Assert.Equal(0x3B, package.Resources("tilemaps").Single().GetProperty("maps")[1].GetProperty("collision").GetInt32());
        Assert.Equal(1, package.Entries["checkpoints/checkpoints.json"].GetArrayLength());
    }
    [Fact]
    public void ImportBuildPreservesAtlasPixelsAndCellGeometryAndRetainsSeparateScriptSources()
    {
        var original = New(35, 19); original.Paint("ForegroundLayout", 2, 2, 4);
        original.Project.Assets.Add(new() { Entry = "scripts/helper.lua", File = Path.GetFileNameWithoutExtension(original.FilePath) + ".assets/scripts/helper.lua" });
        original.Assets.Add("scripts/helper.lua", System.Text.Encoding.UTF8.GetBytes("function Value() return 7 end")); original.Save(); original.Build(PathFor("source.xlevel"));
        string importedPath = PathFor("imported.xproject"); var imported = ProjectStorage.Import(PathFor("source.xlevel"), importedPath);
        var document = new MapDocument(imported, importedPath); document.Build(PathFor("rebuilt.xlevel"));
        Assert.Equal(4, imported.Layers[0].Cells[2 * imported.Width + 2]);
        Assert.Contains(imported.Assets, a => a.Entry == "scripts/helper.lua" && File.ReadAllText(ProjectStorage.AssetPath(importedPath, a)).Contains("return 7"));
        using var before = File.OpenRead(PathFor("source.xlevel")); using var after = File.OpenRead(PathFor("rebuilt.xlevel"));
        Assert.Equal(new LevelAtlas(LevelPackage.Read(before), ["ForegroundTilemap"]).Pixels, new LevelAtlas(LevelPackage.Read(after), ["ForegroundTilemap"]).Pixels);
    }
    [Fact]
    public void SparseStrokeUndoRedoKeepsSavedDirtyStateAndBranchesHistory()
    {
        var d = New(); Assert.False(d.Dirty); var layer = d.Project.Layers[0];
        d.BeginStroke(); d.Line(layer.Name, 1, 1, 8, 1, 2); d.Paint(layer.Name, 8, 1, 3); d.EndStroke();
        Assert.True(d.Dirty); Assert.Equal(3, layer.Cells[40]); d.Undo(); Assert.False(d.Dirty); Assert.Equal(-1, layer.Cells[40]);
        d.Redo(); d.Save(); Assert.False(d.Dirty); d.Undo(); Assert.True(d.Dirty);
        d.Paint(layer.Name, 0, 0, 1); Assert.False(d.CanRedo);
    }
    [Fact]
    public void TerrainBrushReflowsNeighborsAndUndoRestoresBothMapsAndTerrainMembership()
    {
        var d = New(); var terrain = new TerrainSet { Tiles = Enumerable.Range(0, 16).ToDictionary(i => i, i => i) }; d.Project.Terrains.Add(terrain);
        d.BeginStroke(); d.PaintTerrain("ForegroundLayout", 4, 4, terrain.Id); d.PaintTerrain("ForegroundLayout", 5, 4, terrain.Id); d.EndStroke();
        var l = d.Project.Layers[0]; Assert.Equal(2, l.Cells[4 * 32 + 4]); Assert.Equal(8, l.Cells[4 * 32 + 5]);
        d.Paint(l.Name, 5, 4, -1); Assert.Equal(0, l.Cells[4 * 32 + 4]); d.Undo(); Assert.Equal(2, l.Cells[4 * 32 + 4]);
        d.Undo(); Assert.Empty(l.TerrainCells); Assert.Equal(-1, l.Cells[4 * 32 + 4]);
    }
    [Fact]
    public void RectangleFloodFillAndStampRespectBoundsAndUndoAsSingleEdits()
    {
        var d = New(); var layer = d.Project.Layers[0]; d.Rectangle(layer.Name, 2, 2, 6, 6, 2); d.Fill(layer.Name, 3, 3, 4);
        Assert.Equal(25, layer.Cells.Count(i => i == 4)); d.Undo(); Assert.Equal(25, layer.Cells.Count(i => i == 2));
        var stamp = d.Copy(layer.Name, 2, 2, 5, 5); d.Paste(layer.Name, 31, 0, stamp); Assert.Equal(2, layer.Cells[31]); d.Undo(); Assert.Equal(-1, layer.Cells[31]);
        layer.Locked = true; Assert.Throws<InvalidOperationException>(() => d.Paint(layer.Name, 0, 0, 2));
    }
    [Fact]
    public void EntityPropertiesAndOutputsPersistAndParticipateInUndoRedo()
    {
        var d = New(); var e = new ProjectEntity { Properties = new() { ["targetname"] = "log", ["message"] = "hello" } }; d.AddEntity(e);
        d.UpdateEntity(e.Id, item => { item.X = 80; item.Outputs.Add(new() { Output = "OnLogged", Target = "log", Input = "Log", Parameter = "done", Delay = 0.5, Once = true }); });
        d.Undo(); Assert.Empty(d.Project.Entities.Single().Outputs); d.Redo(); d.Save(); var loaded = MapDocument.Open(d.FilePath);
        Assert.Equal(80, loaded.Project.Entities.Single().X); Assert.True(loaded.Project.Entities.Single().Outputs.Single().Once);
        d.RemoveEntity(e.Id); Assert.Empty(d.Project.Entities); d.Undo(); Assert.Single(d.Project.Entities);
    }
    [Fact]
    public void SourceAssetEditsUndoAndSaveAsCopiesAssetsWithoutChangingOriginalFiles()
    {
        var d = New(); string source = d.Project.Assets.First(a => a.Entry.StartsWith("tilemaps/")).Entry;
        d.UpdateJsonAsset(source, node => node["maps"]![1]!["collision"] = 0x53); d.Undo(); d.Redo();
        string original = d.FilePath; d.Save(PathFor("copy.xproject"));
        Assert.NotEqual(original, d.FilePath); Assert.False(d.Dirty); Assert.Equal(0x53, JsonNode.Parse(d.Assets[source])!["maps"]![1]!["collision"]!.GetValue<int>());
        var old = MapDocument.Open(original); Assert.Equal(0x3B, JsonNode.Parse(old.Assets[source])!["maps"]![1]!["collision"]!.GetValue<int>());
    }
    [Fact]
    public void BrokenBuildNeverReplacesThePreviousRuntimePackageOrSourceProject()
    {
        var d = New(); string target = PathFor("game.xlevel"); d.Build(target); byte[] old = File.ReadAllBytes(target);
        d.Paint("ForegroundLayout", 0, 0, 10000);
        Assert.ThrowsAny<Exception>(() => d.Build(target)); Assert.Equal(old, File.ReadAllBytes(target));
        Assert.Throws<IOException>(() => d.Build(d.FilePath));
    }
    [Fact]
    public void ImportAndEditingRetainIndependentBackgroundDimensionsAndNativeStageIdentity()
    {
        var d = New(); var background = d.Project.Layers[1]; background.Width = 16; background.Height = 16; background.Cells = Enumerable.Repeat(-1, 256).ToArray();
        d.Paint(background.Name, 15, 15, 1); d.Paint(background.Name, 16, 15, 1); d.Build(PathFor("sizes.xlevel"));
        using (var input = File.OpenRead(PathFor("sizes.xlevel"))) { var package = LevelPackage.Read(input); Assert.Equal(8, package.Stage); Assert.False(package.NativeControllersEnabled); }
        var imported = ProjectStorage.Import(PathFor("sizes.xlevel"), PathFor("sizes.xproject"));
        Assert.Equal(16, imported.Layers[1].Width); Assert.Equal(256, imported.Layers[1].Cells.Length); Assert.Equal(1, imported.Layers[1].Cells[^1]);
    }
    [Theory]
    [InlineData(LevelExportFormat.Runtime)][InlineData(LevelExportFormat.Editable)][InlineData(LevelExportFormat.Both)]
    public void ExportToolSupportsRuntimeEditableAndBothFormatsWithoutChangingTheInput(LevelExportFormat format)
    {
        var d = New(); string original = PathFor("original.xlevel"); d.Build(original); byte[] bytes = File.ReadAllBytes(original);
        using var input = File.OpenRead(original); var result = LevelExport.Convert(input, PathFor("converted.xlevel"), format);
        Assert.True(input.CanRead); Assert.Equal(bytes, File.ReadAllBytes(original));
        Assert.Equal(format != LevelExportFormat.Editable, result.RuntimeFile != null);
        Assert.Equal(format != LevelExportFormat.Runtime, result.ProjectFile != null);
        if (result.RuntimeFile != null) Assert.Equal(bytes, File.ReadAllBytes(result.RuntimeFile));
        if (result.ProjectFile != null) { var project = MapDocument.Open(result.ProjectFile); project.Build(PathFor("recompiled.xlevel")); Assert.NotEmpty(project.Project.Assets); }
    }
    [Fact]
    public void BomPrefixedNativeAssetsRemainEditableAndExamplesShareAssets()
    {
        var d = New(); string tilemap = d.Project.Assets.First(a => a.Entry.StartsWith("tilemaps/")).Entry;
        d.Assets[tilemap] = new byte[] { 0xEF, 0xBB, 0xBF }.Concat(d.Assets[tilemap]).ToArray();
        d.UpdateJsonAsset(tilemap, node => node["maps"]![1]!["collision"] = 0x53); d.Undo(); d.Save(); d.Build(PathFor("template.xlevel"));
        var examples = ProjectExamples.CreatePenguin(PathFor("template.xlevel"), PathFor("examples"));
        var full = MapDocument.Open(examples.Full); var practice = MapDocument.Open(examples.Practice);
        Assert.Equal(64, practice.Project.Width); Assert.Empty(practice.Project.Entities);
        foreach (var asset in practice.Project.Assets) Assert.Equal(ProjectStorage.AssetPath(examples.Full, full.Project.Assets.Single(a => a.Entry == asset.Entry)), ProjectStorage.AssetPath(examples.Practice, asset));
        practice.Build(PathFor("practice.xlevel"));
    }
    [Fact]
    public void ImportedCameraTriggersUseTheirBoundsOriginAndMovingThemPreservesTheirShape()
    {
        var d = New(); d.AddEntity(new() { ClassName = "trigger_camera_lock", X = 32, Y = 48, Properties = new()
        {
            ["boudingBox"] = new JsonObject { ["origin"] = ProjectTemplate.Position(32, 48), ["mins"] = ProjectTemplate.Position(0, 0), ["maxs"] = ProjectTemplate.Position(31, 64) },
            ["extensions"] = new JsonArray(ProjectTemplate.Position(0, 128))
        } });
        d.Build(PathFor("camera.xlevel")); var imported = ProjectStorage.Import(PathFor("camera.xlevel"), PathFor("camera.xproject"));
        Assert.Equal(32, imported.Entities.Single().X); Assert.Equal(48, imported.Entities.Single().Y);
        imported.Entities.Single().X = 80; new MapDocument(imported, PathFor("camera.xproject")).Build(PathFor("moved.xlevel"));
        using var stream = File.OpenRead(PathFor("moved.xlevel")); var props = LevelPackage.Read(stream).Entries["entities/entities.json"][0].GetProperty("Properties");
        Assert.False(props.TryGetProperty("origin", out _)); Assert.Equal(80, props.GetProperty("boudingBox").GetProperty("origin").GetProperty("x").GetDouble());
    }
    [Theory]
    [InlineData(0, 16)][InlineData(4097, 16)][InlineData(4096, 4096)]
    public void RejectsInvalidDimensionsBeforeSaving(int width, int height)
    { var p = new LevelProject { Width = width, Height = height }; Assert.Throws<InvalidDataException>(p.Validate); }
    public void Dispose() { if (Directory.Exists(root)) Directory.Delete(root, true); }
}
