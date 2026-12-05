namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private WindowStateStore? windowStateStore;
    private bool lastWindowMaximized;
    private void InitializeWindowState(WindowStateStore? store)
    {
        windowStateStore = store;
        if (store?.Read() is { } state)
        {
            var bounds = WindowStateStore.VisibleBounds(state, Screen.AllScreens.Select(s => s.WorkingArea).ToArray());
            MinimumSize = new(System.Math.Min(MinimumSize.Width, bounds.Width), System.Math.Min(MinimumSize.Height, bounds.Height));
            StartPosition = FormStartPosition.Manual; Bounds = bounds;
            WindowState = state.Maximized ? FormWindowState.Maximized : FormWindowState.Normal;
            lastWindowMaximized = state.Maximized;
        }
        Resize += (_, _) => { if (WindowState != FormWindowState.Minimized) lastWindowMaximized = WindowState == FormWindowState.Maximized; };
    }
    private void SaveWindowState()
    {
        if (windowStateStore == null) return;
        var bounds = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
        windowStateStore.Write(new(bounds.X, bounds.Y, bounds.Width, bounds.Height, lastWindowMaximized));
    }
}
