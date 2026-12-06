using Xunit;

namespace XSharp.LevelEditing.Tests;

public sealed class MovablePasteTests
{
    private static MapDocument Document() => new(new LevelProject { Width = 8, Height = 4,
        Layers = [new() { Cells = Enumerable.Range(0, 32).ToArray() }] }, Path.Combine(Path.GetTempPath(), "movable-paste.xproject"));
    [Theory] [InlineData(2)] [InlineData(4)] [InlineData(0)]
    public void RepeatedOverlappingMovesRestoreCoveredTilesAndTerrainWithUndo(int destination)
    {
        var doc = Document(); var layer = doc.Project.Layers[0]; var terrain = Guid.NewGuid(); layer.TerrainCells[9] = terrain;
        var before = layer.Cells.ToArray(); var paste = doc.PasteMovable(layer.Name, 1, 1, new(2, 1, [99, 98]));
        Assert.True(paste.CanMove); doc.MovePaste(paste, destination, 1);
        Assert.Equal(new[] {99,98}, layer.Cells.Skip(8 + destination).Take(2));
        doc.MovePaste(paste, 6, 2);
        Assert.Equal(before.Take(16), layer.Cells.Take(16)); Assert.Equal(terrain, layer.TerrainCells[9]);
        doc.Undo(); Assert.Equal(destination, paste.X); Assert.True(paste.CanMove);
        doc.Redo(); Assert.Equal(6, paste.X); Assert.True(paste.CanMove);
        doc.Undo(); doc.Undo(); doc.Undo(); Assert.Equal(before, layer.Cells); Assert.Equal(terrain, layer.TerrainCells[9]); Assert.False(paste.CanMove);
        doc.Redo(); Assert.True(paste.CanMove); Assert.Equal(1, paste.X);
    }
    [Fact] public void ClippedPasteIsMovableAndUnrelatedEditsDoNotOverwriteNewWork()
    {
        var doc = Document(); var layer = doc.Project.Layers[0];
        var paste = doc.PasteMovable(layer.Name, 7, 3, new(2, 2, [90,91,92,93]));
        Assert.Equal(1, paste.Width); Assert.Equal(1, paste.Height); doc.MovePaste(paste, 0, 0);
        Assert.Equal(31, layer.Cells[31]); Assert.Equal(90, layer.Cells[0]);
        doc.Paint(layer.Name, 1, 0, 75); var before = layer.Cells.ToArray();
        Assert.False(paste.CanMove); Assert.Throws<InvalidOperationException>(() => doc.MovePaste(paste, 2, 0)); Assert.Equal(before, layer.Cells);
        doc.Undo(); Assert.True(paste.CanMove);
    }
}
