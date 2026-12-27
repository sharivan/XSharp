using System.Text.Json;
using System.Text.Json.Nodes;
using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class MapAnimationPreviewTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "xsharp-map-preview-" + Guid.NewGuid().ToString("N"));
    private readonly MapDocument document;
    private readonly TileLayer foreground;
    private readonly TilemapPreview atlas;
    private readonly List<ProjectDiagnostic> diagnostics = [];

    public MapAnimationPreviewTests()
    {
        string path = Path.Combine(root, "preview.xproject");
        ProjectTemplate.Create(path, "Preview", 32, 16);
        document = MapDocument.Open(path);
        foreground = document.Project.Layers[0];
        // A native grid can differ from the project size. Its own stride must be used.
        foreground.Width = 8;
        foreground.Height = 4;
        foreground.Cells = Enumerable.Repeat(1, 32).ToArray();
        atlas = new(document.Assets, foreground.Tilemap);
        atlas.Maps[3]!["collision"] = atlas.Collision(1);
    }

    private ProjectEntity Add()
    {
        var entity = new ProjectEntity
        {
            ClassName = "env_map_animation", X = 16, Y = 16,
            Properties = new()
            {
                ["ReplacementTilemap"] = foreground.Tilemap,
                ["Frames"] = new JsonArray(1, 50, 3, 100),
                ["Cells"] = new JsonArray(0, 0, 64, 16)
            }
        };
        document.Project.Entities.Add(entity);
        return entity;
    }

    private MapAnimationPreview Preview() => new(document, _ => atlas, diagnostics.Add);

    [Fact]
    public void SubstitutesOnlyTheDeclaredForegroundCellsWithoutChangingSourcesOrHistory()
    {
        Add();
        var extra = new TileLayer { Name = "Detail", Cells = (int[])foreground.Cells.Clone() };
        document.Project.Layers.Add(extra);
        var backdrop = document.Project.Layers[1];
        backdrop.Cells[9] = 1;
        var saved = JsonSerializer.Serialize(document.Project);
        var bytes = document.Assets.ToDictionary(p => p.Key, p => p.Value.ToArray());
        var preview = Preview();
        Assert.True(preview.HasTracks);
        Assert.Empty(diagnostics);
        Assert.Equal(1, preview.Resolve(foreground, 9));
        Assert.False(preview.Advance(2));
        Assert.True(preview.Advance(1));
        Assert.Equal(3, preview.Resolve(foreground, 9));
        Assert.Equal(3, preview.Resolve(foreground, 21));
        Assert.Equal(1, preview.Resolve(foreground, 10));
        Assert.Equal(1, preview.Resolve(extra, 9));
        Assert.Equal(1, preview.Resolve(backdrop, 9));
        Assert.False(preview.Advance(0));
        Assert.False(preview.Advance(5));
        Assert.True(preview.Advance(1));
        Assert.Equal(1, preview.Resolve(foreground, 9));
        Assert.Equal(saved, JsonSerializer.Serialize(document.Project));
        foreach (var (key, data) in bytes) Assert.Equal(data, document.Assets[key]);
        Assert.False(document.Dirty);
        Assert.False(document.CanUndo);
    }

    [Fact]
    public void OffscreenTracksKeepTheirPhaseWithoutRequestingRepaints()
    {
        Add();
        var preview = Preview();
        // The two cells straddle this viewport, but neither cell actually intersects it.
        Assert.False(preview.Advance(3, new CameraRegion(32, 16, 48, 16)));
        Assert.Equal(3, preview.Resolve(foreground, 9));
        Assert.True(preview.Advance(6, new CameraRegion(31, 16, 1, 16)));
        Assert.False(preview.Advance(3, default(CameraRegion)));
        Assert.True(preview.Advance(6, new CameraRegion(80, 32, 1, 1)));
        foreground.Visible = false;
        Assert.False(preview.Advance(3));
        foreground.Visible = true;
        Assert.Equal(3, preview.Resolve(foreground, 21));
        foreground.Cells[9] = 2;
        Assert.Equal(2, preview.Resolve(foreground, 9));
        Assert.Equal(3, preview.Resolve(foreground, 21));
    }

    [Fact]
    public void UsesTheRuntimeSchemaAndCarriesFractionalTicksAcrossLoopsAndBatchedUpdates()
    {
        var controller = Add();
        controller.ClassName = "AnimatedWater";
        controller.Properties.Remove("ReplacementTilemap");
        controller.Properties.Remove("Frames");
        controller.RuntimeProperties["frames"] = new JsonArray("1", "17", "3", "34");
        document.Project.EntityClasses.Add(new()
        {
            Name = controller.ClassName, RuntimeClass = "env_map_animation",
            Defaults = new() { ["replacementTilemap"] = foreground.Tilemap }
        });

        var preview = Preview();
        Assert.Empty(diagnostics);
        long tick = 0;
        int last = 1;
        foreach (int steps in new[] { 1, 1, 1, 1, 5, 17, 60, 113, 3000, int.MaxValue, int.MaxValue })
        {
            tick += steps;
            int expected = tick * 1000 % (51 * 60) < 17 * 60 ? 1 : 3;
            Assert.Equal(expected != last, preview.Advance(steps));
            Assert.Equal(expected, preview.Resolve(foreground, 9));
            last = expected;
        }
    }

    [Fact]
    public void ReopenedTiledImportPlaysThePlacedTimelineAndKeepsTheAuthoredCells()
    {
        string source = Path.Combine(root, "surface.tmj");
        string path = Path.Combine(root, "surface.xproject");
        TiledTestPng.Write(Path.Combine(root, "surface.png"), 32, 16,
            (x, _) => x < 16 ? 0xFF992233u : 0xFF3355EEu);
        File.WriteAllText(source, """
            {
              "type":"map","orientation":"orthogonal","width":3,"height":1,"tilewidth":16,"tileheight":16,
              "layers":[{"type":"tilelayer","name":"Foreground","width":3,"height":1,"data":[1,0,1]}],
              "tilesets":[{"firstgid":1,"name":"Surface","tilewidth":16,"tileheight":16,"tilecount":2,
                "columns":2,"image":"surface.png","tiles":[{"id":0,"animation":[
                  {"tileid":0,"duration":50},{"tileid":1,"duration":100}]}]}]
            }
            """);
        TiledMapImporter.Import(source, path);
        var reopened = MapDocument.Open(path);
        var layer = reopened.Project.Layers.Single(l => l.Name == "ForegroundLayout");
        var tiles = new TilemapPreview(reopened.Assets, layer.Tilemap);
        var before = layer.Cells.ToArray();
        var preview = new MapAnimationPreview(reopened, _ => tiles, diagnostics.Add);
        Assert.Empty(diagnostics);
        Assert.True(preview.HasTracks);
        Assert.False(preview.Advance(2));
        Assert.Equal(0xFF992233u, tiles.Pixels(preview.Resolve(layer, 0))[0]);
        Assert.True(preview.Advance(1));
        Assert.Equal(0xFF3355EEu, tiles.Pixels(preview.Resolve(layer, 0))[0]);
        Assert.Equal(-1, preview.Resolve(layer, 1));
        Assert.Equal(preview.Resolve(layer, 0), preview.Resolve(layer, 2));
        Assert.True(preview.Advance(6));
        Assert.Equal(before[0], preview.Resolve(layer, 0));
        Assert.Equal(before, layer.Cells);
        Assert.False(reopened.Dirty);
    }

    [Fact]
    public void ADisabledOrAbsentControllerDoesNotBuildAnOverlay()
    {
        Assert.False(Preview().HasTracks);
        Add().Properties["enabled"] = false;
        var disabled = Preview();
        Assert.False(disabled.HasTracks);
        Assert.False(disabled.Advance(3));
        Assert.Equal(1, disabled.Resolve(foreground, 9));
        Assert.Empty(diagnostics);
    }

    [Theory]
    [InlineData("duration")]
    [InlineData("foreign atlas")]
    [InlineData("unknown frame")]
    [InlineData("collision")]
    [InlineData("origin")]
    [InlineData("misaligned")]
    [InlineData("out of bounds")]
    [InlineData("missing cells")]
    [InlineData("wrong first map")]
    [InlineData("duplicate")]
    [InlineData("overlap")]
    public void RejectsInvalidTracksAtomicallyAndKeepsOtherAnimationsRunning(string failure)
    {
        Add();
        var bad = Add();
        bad.X = 48;
        bad.Properties["Cells"] = new JsonArray(0, 0, 16, 0);
        switch (failure)
        {
            case "duration": bad.Properties["Frames"]![1] = 0; break;
            case "foreign atlas": bad.Properties["ReplacementTilemap"] = "Other"; break;
            case "unknown frame": bad.Properties["Frames"]![2] = 15; break;
            case "collision": bad.Properties["Frames"]![2] = 2; break;
            case "origin": bad.Y = 16.5; break;
            case "misaligned": bad.Properties["Cells"]![2] = 1; break;
            case "out of bounds": bad.Properties["Cells"]![2] = 80; break;
            case "missing cells": bad.Properties.Remove("Cells"); break;
            case "wrong first map": foreground.Cells[12] = 3; break;
            case "duplicate": bad.Properties["Cells"]![2] = 0; break;
            case "overlap": bad.Properties["Cells"] = new JsonArray(0, 0, 32, 16); break;
        }

        var preview = Preview();
        Assert.Equal(bad.Id, Assert.Single(diagnostics).EntityId);
        Assert.True(preview.Advance(3));
        Assert.Equal(3, preview.Resolve(foreground, 9));
        Assert.Equal(1, preview.Resolve(foreground, 11));
        Assert.False(document.Dirty);
    }

    public void Dispose()
    {
        if (Directory.Exists(root)) Directory.Delete(root, true);
    }
}
