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
    private void BeginTileMove(Point cell)
    {
        if (!CanSelectTiles)
        {
            ClearTileSelection();
            DeselectEntity();
            UpdateToolPresentation();
            Invalidate();
            return;
        }
        var region = Selection;
        // Locked layers remain readable. Always start a new selection there.
        if (!Layer!.Locked && region.Contains(cell) && (ModifierKeys & Keys.Shift) == 0)
        {
            moveSource = moveDestination = region;
            moveStart = cell;
            moveStamp = Document!.Copy(Layer.Name, region.X, region.Y, region.Width, region.Height);
            movingTiles = true;
        }
        else
        {
            start = last = cell;
            selectingForMove = true;
            selectionPreview = ClipToLayer(CellRegion(start, cell));
        }
        DeselectEntity();
        Capture = true;
        UpdateToolPresentation();
        Invalidate();
    }

    private bool UpdateTileMove(Point screen)
    {
        if (!movingTiles && !selectingForMove) return false;
        if (!CanSelectTiles || movingTiles && Layer!.Locked)
        {
            CancelPointerGesture();
            return true;
        }
        var cell = last = Cell(screen);
        if (selectingForMove)
            selectionPreview = ClipToLayer(CellRegion(start, cell));
        else
        {
            var size = Document!.Size(Layer!);
            moveDestination = new(System.Math.Clamp(moveSource.X + cell.X - moveStart.X, 0, size.Width - moveSource.Width),
                System.Math.Clamp(moveSource.Y + cell.Y - moveStart.Y, 0, size.Height - moveSource.Height), moveSource.Width, moveSource.Height);
        }
        Invalidate();
        return true;
    }

    private bool EndTileMove(Point screen)
    {
        if (!movingTiles && !selectingForMove) return false;
        UpdateTileMove(screen);
        if (selectingForMove)
        {
            movablePaste = null;
            Selection = selectionPreview;
        }
        bool commit = movingTiles;
        movingTiles = selectingForMove = false;
        if (commit && Document != null && Layer != null)
            TryEdit(() =>
            {
                if (MovingPaste) Document.MovePaste(movablePaste!, moveDestination.X, moveDestination.Y);
                else Document.MoveTiles(Layer.Name, moveSource.X, moveSource.Y, moveSource.Width, moveSource.Height, moveDestination.X, moveDestination.Y);
                Selection = moveDestination;
            });
        moveStamp = null;
        Capture = false;
        UpdateToolPresentation();
        Invalidate();
        return true;
    }

    private bool HideMovingCell(TileLayer layer, int x, int y) => movingTiles && ReferenceEquals(layer, Layer) && (moveSource.Contains(x, y) || moveDestination.Contains(x, y));
    private void DrawTileMove(ViewportGraphics graphics, Point top, Point bottom)
    {
        if (!movingTiles || moveStamp == null || Images == null || Layer == null || !CanSelectTiles) return;
        bool? previewBackground = PreviewCamera ? IsBackground : null;
        void DrawCell(int x, int y, int id)
        {
            if (Images.Get(Layer.Tilemap, id, Layer.DownLayerVisible, Layer.UpLayerVisible, previewBackground) is { } image)
                graphics.DrawImage(image, x * 16, y * 16, 16, 16, Layer.Opacity);
        }
        var viewport = Rectangle.FromLTRB(top.X / 16, top.Y / 16, bottom.X / 16 + 1, bottom.Y / 16 + 1);
        if (MovingPaste)
        {
            var source = Rectangle.Intersect(viewport, moveSource);
            for (int y = source.Top; y < source.Bottom; y++) for (int x = source.Left; x < source.Right; x++)
                if (!moveDestination.Contains(x, y) && movablePaste!.CoveredTile(x, y) is int id)
                    DrawCell(x, y, id);
        }
        var destination = Rectangle.Intersect(viewport, moveDestination);
        for (int y = destination.Top; y < destination.Bottom; y++) for (int x = destination.Left; x < destination.Right; x++)
        {
            int slot = (y - moveDestination.Y) * moveStamp.Width + x - moveDestination.X;
            DrawCell(x, y, moveStamp.Cells[slot]);
        }
        using var pen = new Pen(Color.Lime, 2 / Zoom);
        graphics.DrawRectangle(pen, moveDestination.X * 16, moveDestination.Y * 16, moveDestination.Width * 16, moveDestination.Height * 16);
    }
}
