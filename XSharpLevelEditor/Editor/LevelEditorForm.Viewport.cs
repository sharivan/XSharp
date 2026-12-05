using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private void ViewportChanged()
    {
        if (updating || document == null) return;
        string name = viewportTabs.SelectedTab == backgroundView ? "BackgroundLayout" : "ForegroundLayout";
        int index = document.Project.Layers.FindIndex(l => l.Name == name);
        if (index < 0) { state.Text = "This project has no background layout."; viewportTabs.SelectedTab = foregroundView; return; }
        layers.SelectedIndex = index;
        SyncViewport();
    }
    private void SyncViewport()
    {
        bool previous = updating; updating = true;
        var tab = canvas.IsBackground ? backgroundView : foregroundView;
        viewportTabs.SelectedTab = tab;
        if (canvas.Parent != tab) tab.Controls.Add(canvas);
        if (canvas.IsBackground && canvas.Tool is MapTool.Entity or MapTool.Spawn or MapTool.CameraBounds or MapTool.CheckpointSpawn or MapTool.CheckpointCamera or MapTool.CameraPreview)
            SelectTool(MapTool.Select);
        foreach (var button in tools.Items.OfType<ToolStripButton>().Where(b => b.Tag is MapTool))
            button.Enabled = !canvas.IsBackground || button.Tag is not (MapTool.Entity or MapTool.Spawn or MapTool.CameraBounds or MapTool.CheckpointSpawn or MapTool.CheckpointCamera or MapTool.CameraPreview);
        updating = previous;
    }
}
