using XSharp.LevelEditing;

namespace XSharp.Editor;

internal sealed partial class MapCanvas
{
    private bool movingTiles, selectingForMove;
    private Rectangle moveSource, moveDestination;
    private TileStamp? moveStamp;
    private Point moveStart;
    private MovableTilePaste? movablePaste;
    private bool MovingPaste => movablePaste?.CanMove == true && movablePaste.LayerName == Layer?.Name
        && moveSource == new Rectangle(movablePaste.X, movablePaste.Y, movablePaste.Width, movablePaste.Height);
    private bool BeginTileMove(Point screen, bool allowSelection)
    {
        if (Document == null || Layer == null) return false;
        if (movablePaste?.CanMove == true && movablePaste.LayerName == Layer.Name)
            Selection = new(movablePaste.X, movablePaste.Y, movablePaste.Width, movablePaste.Height);
        var cell = Cell(screen); var size = Document.Size(Layer);
        var region = Rectangle.Intersect(Selection, new(0, 0, size.Width, size.Height));
        if (!region.IsEmpty && region.Contains(cell))
        {
            if (Layer.Locked) { EditError?.Invoke(new InvalidOperationException("The selected layer is locked.")); return true; }
            moveSource = moveDestination = region; moveStart = cell;
            moveStamp = Document.Copy(Layer.Name, region.X, region.Y, region.Width, region.Height);
            movingTiles = true; SelectedEntity = null; EntitySelected?.Invoke(null); Capture = true;
            UpdateToolPresentation(); return true;
        }
        movablePaste = null;
        if (!allowSelection) return false;
        start = last = cell; selectingForMove = true; Selection = Rectangle.Empty;
        SelectedEntity = null; EntitySelected?.Invoke(null); Capture = true; return true;
    }
    private bool UpdateTileMove(Point screen)
    {
        if ((!movingTiles && !selectingForMove) || Document == null || Layer == null) return false;
        var cell = Cell(screen); var size = Document.Size(Layer);
        if (selectingForMove) Selection = Rectangle.Intersect(CellRegion(start, cell), new(0, 0, size.Width, size.Height));
        else moveDestination = new(System.Math.Clamp(moveSource.X + cell.X - moveStart.X, 0, size.Width - moveSource.Width),
            System.Math.Clamp(moveSource.Y + cell.Y - moveStart.Y, 0, size.Height - moveSource.Height), moveSource.Width, moveSource.Height);
        Invalidate(); return true;
    }
    private bool EndTileMove()
    {
        if (!movingTiles && !selectingForMove) return false;
        bool commit = movingTiles; movingTiles = selectingForMove = false;
        if (commit && Document != null && Layer != null)
            TryEdit(() => {
                if (MovingPaste) Document.MovePaste(movablePaste!, moveDestination.X, moveDestination.Y);
                else Document.MoveTiles(Layer.Name, moveSource.X, moveSource.Y, moveSource.Width, moveSource.Height, moveDestination.X, moveDestination.Y);
                Selection = moveDestination;
            });
        moveStamp = null; Capture = false; UpdateToolPresentation(); Invalidate(); return true;
    }
    private bool HideMovingCell(TileLayer layer, int x, int y) => movingTiles && ReferenceEquals(layer, Layer) && (moveSource.Contains(x, y) || moveDestination.Contains(x, y));
    private void DrawTileMove(ViewportGraphics graphics)
    {
        if (!movingTiles || moveStamp == null || Images == null || Layer == null) return;
        if (MovingPaste)
            for (int y = 0; y < moveSource.Height; y++) for (int x = 0; x < moveSource.Width; x++)
                if (!moveDestination.Contains(moveSource.X + x, moveSource.Y + y) && movablePaste!.CoveredTile(moveSource.X + x, moveSource.Y + y) is int id
                    && Images.Get(Layer.Tilemap, id) is { } covered)
                    graphics.DrawImage(covered, (moveSource.X + x) * 16, (moveSource.Y + y) * 16, 16, 16);
        for (int y = 0; y < moveStamp.Height; y++) for (int x = 0; x < moveStamp.Width; x++)
            if (Images.Get(Layer.Tilemap, moveStamp.Cells[y * moveStamp.Width + x]) is { } image)
                graphics.DrawImage(image, (moveDestination.X + x) * 16, (moveDestination.Y + y) * 16, 16, 16);
        using var pen = new Pen(Color.Lime, 2 / Zoom);
        graphics.DrawRectangle(pen, moveDestination.X * 16, moveDestination.Y * 16, moveDestination.Width * 16, moveDestination.Height * 16);
    }
}
