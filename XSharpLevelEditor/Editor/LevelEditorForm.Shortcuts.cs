namespace XSharp.Editor;

public partial class LevelEditorForm
{
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (DispatchCanvasShortcut(keyData, canvas.ContainsFocus)) return true;
        return base.ProcessCmdKey(ref msg, keyData);
    }
    internal bool DispatchCanvasShortcut(Keys keys, bool canvasFocused)
    {
        if (!canvasFocused) return false;
        Action? action = keys switch
        {
            Keys.Escape when canvas.ActiveTool == MapTool.Entity => () => SelectTool(MapTool.Select),
            Keys.P when canvas.PreviewCamera => () => pausePreviewItem.Checked = !pausePreviewItem.Checked,
            Keys.OemPeriod when canvas.PreviewCamera => StepPreview,
            Keys.Delete => DeleteSelection,
            Keys.Control | Keys.C => canvas.Copy,
            Keys.Control | Keys.V => canvas.Paste,
            Keys.Control | Keys.X => canvas.Cut,
            Keys.Control | Keys.D => DuplicateEntity,
            Keys.Control | Keys.Z => () => document?.Undo(),
            Keys.Control | Keys.Y => () => document?.Redo(),
            _ => null
        };
        if (action == null) return false;
        // An empty undo/redo stack raises no document change to cancel a drag.
        if (keys == (Keys.Control | Keys.Z) || keys == (Keys.Control | Keys.Y))
            canvas.CancelPendingSelectionGesture();
        Safe(action); return true;
    }
    private void OutputKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Delete || outputs.IsCurrentCellInEditMode) return;
        RemoveOutput(); e.Handled = e.SuppressKeyPress = true;
    }
}
