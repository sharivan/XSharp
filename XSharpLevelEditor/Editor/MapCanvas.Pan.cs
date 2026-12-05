namespace XSharp.Editor;

internal sealed partial class MapCanvas
{
    private MapTool selectedTool = MapTool.Select;
    private bool temporaryPan;
    internal MapTool ActiveTool => temporaryPan || panning ? MapTool.Pan : selectedTool;
    internal event Action? ActiveToolChanged;

    private void UpdateToolPresentation()
    {
        Cursor = ActiveTool == MapTool.Pan ? Cursors.Hand : Cursors.Default;
        ActiveToolChanged?.Invoke();
    }

    private void CancelPointerGesture()
    {
        // Keep already-painted cells in their existing undoable stroke; abandon
        // uncommitted line/entity/camera previews. A pan must never paint cells.
        previewDragging = false;
        cameraDrag = null;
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
        => (keyData & Keys.KeyCode) == Keys.Space || base.IsInputKey(keyData);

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
        base.OnKeyDown(e);
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space && temporaryPan)
        {
            ReleaseTemporaryPan();
            e.Handled = e.SuppressKeyPress = true;
        }
        base.OnKeyUp(e);
    }

    protected override void OnLostFocus(EventArgs e)
    {
        ReleaseTemporaryPan();
        if (panning) CancelPointerGesture();
        base.OnLostFocus(e);
    }
}
