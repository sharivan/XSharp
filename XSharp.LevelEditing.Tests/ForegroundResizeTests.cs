using System.Text.Json;
using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class ForegroundResizeTests : IDisposable
{
    private readonly string root = Path.Combine(Path.GetTempPath(), "xsharp-resize-" + Guid.NewGuid().ToString("N"));
    private string Source => Path.Combine(root, "Map.xproject");
    private MapDocument New() => new(ProjectTemplate.Create(Source), Source);

    [Theory]
    [InlineData(48, 32)]
    [InlineData(64, 48)]
    [InlineData(80, 48)]
    [InlineData(32, 16)]
    public void ResizingANewProjectKeepsTheOriginalBackgroundSavable(int width, int height)
    {
        var document = New();
        document.Paint("BackgroundLayout", 62, 30, 3);
        document.ResizeForeground(width, height);
        document.Save();
        var reopened = MapDocument.Open(Source);
        Assert.Equal((width, height), reopened.Size(reopened.Project.Layers[0]));
        var background = reopened.Project.Layers[1];
        Assert.Equal((64, 32), reopened.Size(background));
        Assert.Equal(3, background.Cells[30 * 64 + 62]);
        Assert.Equal(1, reopened.Project.Layers[0].Cells[12 * width + 2]);
        if (width > 64) Assert.Equal(-1, reopened.Project.Layers[0].Cells[12 * width + 64]);
        if (height > 32) Assert.Equal(-1, reopened.Project.Layers[0].Cells[32 * width]);
        reopened.Build(Path.Combine(root, "Map.xlevel"));
    }

    [Fact]
    public void EqualAreaResizeDoesNotReinterpretBackgroundRows()
    {
        var document = New();
        document.Paint("BackgroundLayout", 1, 1, 4);
        document.ResizeForeground(32, 64);
        document.Save();
        var reopened = MapDocument.Open(Source);
        Assert.Equal(4, reopened.Copy("BackgroundLayout", 1, 1, 1, 1).Cells[0]);
        Assert.Equal(-1, reopened.Copy("BackgroundLayout", 1, 2, 1, 1).Cells[0]);
    }

    [Fact]
    public void UndoRedoRestoresInheritedAxesTerrainAndCroppedCellsInOneStep()
    {
        var document = New();
        var project = document.Project;
        project.Layers.Add(new() { Name = "Clouds", Height = 2, Cells = new int[64 * 2] });
        project.Layers.Add(new() { Name = "Rain", Width = 3, Cells = new int[3 * 32] });
        project.Layers.Add(new() { Name = "Border", Width = 2, Height = 1, Cells = [3, 2], Locked = true });
        var foreground = project.Layers[0];
        var terrain = new TerrainSet { Tiles = new() { [15] = 1 } };
        project.Terrains.Add(terrain);
        foreground.TerrainCells[12 * 64 + 10] = terrain.Id;
        foreground.TerrainCells[12 * 64 + 40] = terrain.Id;
        foreground.TerrainCells[23 * 64 + 10] = terrain.Id;
        document.Save();
        string Snapshot() => JsonSerializer.Serialize(project, LevelProject.JsonOptions);
        string before = Snapshot();
        document.ResizeForeground(32, 16);
        Assert.Equal((64, 2), document.Size(project.Layers[2]));
        Assert.Equal((3, 32), document.Size(project.Layers[3]));
        Assert.Equal((2, 1), document.Size(project.Layers[4]));
        Assert.Equal(terrain.Id, Assert.Single(foreground.TerrainCells).Value);
        Assert.True(foreground.TerrainCells.ContainsKey(12 * 32 + 10));
        string resized = Snapshot();
        Assert.True(document.Dirty);
        document.Undo();
        Assert.Equal(before, Snapshot());
        Assert.False(document.CanUndo);
        Assert.False(document.Dirty);
        document.Redo();
        Assert.Equal(resized, Snapshot());
        Assert.True(document.Dirty);
        document.Save();
        document.Undo();
        Assert.True(document.Dirty);
        document.Redo();
        Assert.False(document.Dirty);
    }

    [Fact]
    public void NoOpOrRejectedResizeLeavesRedoAndOriginalLayersIntact()
    {
        var document = New();
        var layer = document.Project.Layers[0];
        document.Paint(layer.Name, 0, 0, 4);
        document.Undo();
        int events = 0;
        document.Changed += () => events++;
        document.ResizeForeground(64, 32);
        Assert.False(document.Dirty);
        Assert.True(document.CanRedo);
        Assert.Throws<ArgumentOutOfRangeException>(() => document.ResizeForeground(0, 16));
        Assert.Throws<ArgumentOutOfRangeException>(() => document.ResizeForeground(4096, 257));
        layer.Locked = true;
        Assert.Throws<InvalidOperationException>(() => document.ResizeForeground(32, 16));
        Assert.Equal((0, 0), (layer.Width, layer.Height));
        Assert.Equal((64, 32), document.Size(layer));
        Assert.False(document.CanUndo);
        Assert.True(document.CanRedo);
        Assert.Equal(0, events);
    }

    public void Dispose()
    {
        if (Directory.Exists(root)) Directory.Delete(root, true);
    }
}
