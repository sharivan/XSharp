using Xunit;
namespace XSharp.LevelEditing.Tests;
public sealed class TileMoveTests
{
    private static MapDocument Document()
    {
        var project = new LevelProject { Width = 8, Height = 4, Layers = [new() { Cells = Enumerable.Repeat(-1,32).ToArray() }] };
        project.Layers[0].Cells[9] = 1; project.Layers[0].Cells[10] = 2; project.Layers[0].Cells[11] = 3;
        return new(project, Path.Combine(Path.GetTempPath(), "tile-move-tests.xproject"));
    }
    [Theory] [InlineData(2)] [InlineData(0)]
    public void OverlappingMoveKeepsTilesTerrainAndOneUndoStep(int destination)
    {
        var document = Document(); var layer = document.Project.Layers[0]; var terrain = Guid.NewGuid(); layer.TerrainCells[10] = terrain;
        int[] before = layer.Cells.ToArray();
        document.MoveTiles(layer.Name,1,1,3,1,destination,1);
        Assert.Equal(new[]{1,2,3},layer.Cells.Skip(8+destination).Take(3)); Assert.Equal(terrain,layer.TerrainCells[8+destination+1]);
        document.Undo(); Assert.Equal(before,layer.Cells); Assert.Equal(terrain,layer.TerrainCells[10]); Assert.False(document.CanUndo);
        document.Redo(); Assert.Equal(new[]{1,2,3},layer.Cells.Skip(8+destination).Take(3));
    }
    [Fact] public void LockedAndOutOfBoundsMovesNeverMutateOrCreateHistory()
    {
        var document = Document(); var layer=document.Project.Layers[0]; var before=layer.Cells.ToArray();
        Assert.Throws<ArgumentOutOfRangeException>(()=>document.MoveTiles(layer.Name,1,1,3,1,7,1));
        layer.Locked=true; Assert.Throws<InvalidOperationException>(()=>document.MoveTiles(layer.Name,1,1,3,1,2,1));
        Assert.Equal(before,layer.Cells); Assert.False(document.Dirty); Assert.False(document.CanUndo);
    }
}
