namespace XSharp.Editor;

internal sealed partial class MapCanvas
{
    private MapTool selectedTool = MapTool.Select;
    private bool temporaryPan, temporaryMove;
    internal MapTool ActiveTool => temporaryPan || panning ? MapTool.Pan : temporaryMove || movingTiles ? MapTool.Move : selectedTool;
    internal event Action? ActiveToolChanged;

    private void UpdateToolPresentation()
    {
        Cursor = ActiveTool switch
        {
            MapTool.Pan => Cursors.Hand,
            MapTool.Move => Cursors.SizeAll,
            MapTool.Entity => Cursors.Cross,
            _ => Cursors.Default
        };
        ActiveToolChanged?.Invoke();
    }

    private void CancelPointerGesture()
    {
        // Keep already-painted cells in their existing undoable stroke; abandon
        // uncommitted line/entity/camera previews. A pan must never paint cells.
        movingTiles = selectingForMove = false; moveStamp = null;
        previewDragging = false;
        cameraDrag = null;
        resizeBounds = null;
        ResetEntityPick();
        Document?.EndStroke();
        drawing = panning = false;
        dragEntity = null;
        if (Capture) Capture = false;
        UpdateToolPresentation();
        Invalidate();
    }

    internal void ReleaseTemporaryPan()
    {
        if (!temporaryPan) return;
        temporaryPan = false;
        if (panning) CancelPointerGesture();
        UpdateToolPresentation();
    }

    protected override bool IsInputKey(Keys keyData)
        => (keyData & Keys.KeyCode) is Keys.Space or Keys.V || base.IsInputKey(keyData);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        // Canvas-local input deliberately leaves text boxes, property grids and
        // editable output cells free to receive ordinary spaces.
        if (e.KeyCode == Keys.Space && e.Modifiers == Keys.None)
        {
            if (!temporaryPan)
            {
                CancelPointerGesture();
                temporaryPan = true;
                UpdateToolPresentation();
            }
            e.Handled = e.SuppressKeyPress = true;
        }
        if (e.KeyCode == Keys.V && e.Modifiers == Keys.None)
        {
            if (!temporaryMove) { CancelPointerGesture(); temporaryMove = true; UpdateToolPresentation(); }
            e.Handled = e.SuppressKeyPress = true;
        }
        base.OnKeyDown(e);
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space && temporaryPan)
        {
            ReleaseTemporaryPan();
            e.Handled = e.SuppressKeyPress = true;
        }
        if (e.KeyCode == Keys.V && temporaryMove) { ReleaseTemporaryMove(); e.Handled = e.SuppressKeyPress = true; }
        base.OnKeyUp(e);
    }

    internal void ReleaseTemporaryMove()
    {
        if (!temporaryMove) return; temporaryMove = false;
        if (movingTiles || selectingForMove) CancelPointerGesture();
        UpdateToolPresentation();
    }
    protected override void OnLostFocus(EventArgs e)
    {
        ResetEntityPick();
        ReleaseTemporaryPan(); ReleaseTemporaryMove();
        if (movingTiles || selectingForMove) CancelPointerGesture();
        if (panning) CancelPointerGesture();
        base.OnLostFocus(e);
    }
}
