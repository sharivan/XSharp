namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private string SelectionHint()
    {
        string mode = canvas.ActiveTool == MapTool.Move ? "Move" : selectionTargetButton.Text;
        if (canvas.CanSelectEntities && canvas.EntitySelectionCount > 1)
            return $"{mode}   •   {canvas.EntitySelectionCount} entities   •   Drag to move. Ctrl+D duplicates. Shift+click toggles. Esc clears.";
        if (canvas.OverlapPosition is { } stack)
            return $"{mode}   •   Overlap {stack.Index}/{stack.Count}   •   PgUp / PgDn or click again";
        if (canvas.ActiveTool == MapTool.Select && canvas.SelectionTarget == SelectionTarget.Entities)
            return canvas.IsBackground || !canvas.ShowEntities
                ? $"{mode}   •   Show entities in the foreground to pick them."
                : $"{mode}   •   Click again to cycle overlaps. Shift+click adds or removes an entity.";
        if (canvas.Layer is { } layer && !canvas.CanSelectTiles)
        {
            string action = !layer.Visible ? "Show the active layer" : layer.Opacity <= 0 ? "Increase the layer opacity"
                : !layer.UpLayerVisible && !layer.DownLayerVisible ? "Show a priority plane" : "Choose an active layer";
            return $"{mode}   •   {action} to select tiles.";
        }
        if (canvas.Layer?.Locked == true)
            return $"{mode}   •   Layer locked. Select and copy tiles, or unlock to edit.";
        return canvas.SelectionTarget == SelectionTarget.Tiles
            ? $"{mode}   •   Drag inside to move. Shift+drag to reselect. Esc cancels or clears."
            : $"{mode}   •   Shift+click to select more. Click again to cycle. Use Tiles only beneath entities.";
    }
}
