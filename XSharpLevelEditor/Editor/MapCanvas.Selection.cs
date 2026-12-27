using System.ComponentModel;

namespace XSharp.Editor;

internal enum SelectionTarget { Automatic, Tiles, Entities }

internal sealed partial class MapCanvas
{
    private SelectionTarget selectionTarget;
    private Rectangle tileSelection, selectionPreview;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    internal SelectionTarget SelectionTarget
    {
        get => selectionTarget;
        set
        {
            if (selectionTarget == value) return;
            CancelPointerGesture();
            selectionTarget = value;
            if (value == SelectionTarget.Tiles) DeselectEntity();
            if (value == SelectionTarget.Entities) ClearTileSelection();
            UpdateToolPresentation();
            Invalidate();
        }
    }

    // Keep the editing target of Delete and Ctrl+D while Space temporarily pans.
    internal bool TileSelectionTool => temporaryMove || movingTiles || selectedTool == MapTool.Move ||
        selectedTool == MapTool.Select && SelectionTarget == SelectionTarget.Tiles;

    // Standalone previews need no tile layer. A detached layer in the editor,
    // however, is no longer a valid foreground view.
    internal bool CanSelectEntities => ShowEntities && !IsBackground && !TileSelectionTool &&
        Document is { } document && (Layer == null || document.Project.Layers.Contains(Layer));

    // A removed layer can still be the active tree node until the queued UI refresh.
    // Validate the actual object before any command resolves a target by name.
    internal bool CanSelectTiles => Layer is { Visible: true, Opacity: > 0 } layer &&
        (layer.DownLayerVisible || layer.UpLayerVisible) && Document?.Project.Layers.Contains(layer) == true;

    internal void SelectionDocumentChanged()
    {
        CancelPendingSelectionGesture();
        ResetEntityPick();
        PruneEntitySelection();
        if (!CanSelectTiles) ClearTileSelection();
    }

    public Rectangle Selection
    {
        get
        {
            // Escape and capture loss discard only the preview. Undo and redo own
            // the location and lifetime of a movable paste, including its underlay.
            if (!selectingForMove && movablePaste == null && tileSelection.IsEmpty) return Rectangle.Empty;
            if (!CanSelectTiles || ActiveTool == MapTool.Select && SelectionTarget == SelectionTarget.Entities) return Rectangle.Empty;
            if (selectingForMove) return selectionPreview;
            if (movablePaste == null) return ClipToLayer(tileSelection);
            return movablePaste.CanMove && movablePaste.LayerName == Layer?.Name
                ? new Rectangle(movablePaste.X, movablePaste.Y, movablePaste.Width, movablePaste.Height)
                : Rectangle.Empty;
        }
        private set => tileSelection = value;
    }

    private Rectangle ClipToLayer(Rectangle region)
    {
        if (Document == null || Layer == null || region.IsEmpty) return Rectangle.Empty;
        var (width, height) = Document.Size(Layer);
        var clipped = Rectangle.Intersect(region, new Rectangle(0, 0, width, height));
        // Intersect can return a positioned zero-width edge. Rectangle.IsEmpty
        // alone would accept it as a selection and pass invalid sizes to Copy.
        return clipped.Width > 0 && clipped.Height > 0 ? clipped : Rectangle.Empty;
    }

    internal bool CancelPendingSelectionGesture()
    {
        // Undo, duplication or focus changes can invalidate the snapshot or
        // redirect a still-held mouse button to a different placement.
        if (!movingTiles && !selectingForMove && !entityDragDelta.HasValue && resizeBounds == null) return false;
        CancelPointerGesture();
        return true;
    }

    internal void ClearTileSelection()
    {
        movablePaste = null;
        Selection = Rectangle.Empty;
    }

    private void DeselectEntity()
    {
        if (!SelectedEntity.HasValue) return;
        SelectedEntity = null;
        EntitySelected?.Invoke(null);
        Invalidate();
    }
}
