using System.Text.Json.Nodes;
using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private SettingsSelection settingsSelection = new("metadata");
    private bool SettingsMode => tabs.SelectedTab == settingsTab;
    private void ChooseMusic()
    {
        if (document == null)
            return;
        MusicAssetEditor.Choose(document, this);
        OpenSettings(false);
    }
    private void RefreshSettingsTree()
    {
        if (document == null)
            return;
        bool before = updating;
        updating = true;
        settingsTree.BeginUpdate();
        settingsTree.Nodes.Clear();
        settingsTree.Nodes.Add(new TreeNode("Level metadata / music / sprite layers") { Tag = new SettingsSelection("metadata") });
        var checkpoints = settingsTree.Nodes.Add("Checkpoints");
        for (int i = 0; i < document.Project.Checkpoints.Count; i++)
            checkpoints.Nodes.Add(new TreeNode($"Checkpoint {i}") { Tag = new SettingsSelection("checkpoint", i) });
        var triggers = settingsTree.Nodes.Add("Camera lock regions");
        foreach (var entity in document.Project.Entities.Where(e => e.ClassName == "trigger_camera_lock"))
            triggers.Nodes.Add(new TreeNode(string.IsNullOrWhiteSpace(entity.TargetName) ? $"Camera lock ({entity.X}, {entity.Y})" : entity.TargetName) { Tag = new SettingsSelection("trigger", Trigger: entity.Id) });
        var nodes = settingsTree.Nodes.Cast<TreeNode>().SelectMany(n => new[] { n }.Concat(n.Nodes.Cast<TreeNode>())).ToArray();
        var selected = nodes.FirstOrDefault(n => Equals(n.Tag, settingsSelection)) ?? settingsTree.Nodes[0];
        settingsSelection = (SettingsSelection) selected.Tag;
        settingsTree.SelectedNode = selected;
        settingsTree.ExpandAll();
        settingsTree.EndUpdate();
        updating = before;
        SyncSettingsCanvas();
    }
    private void SettingsSelected(object? sender, TreeViewEventArgs e)
    {
        if (updating || e.Node?.Tag is not SettingsSelection selection)
            return;
        settingsSelection = selection;
        canvas.SelectedEntity = selection.Trigger;
        SyncSettingsCanvas();
        RefreshSelection();
        canvas.Invalidate();
    }
    private void SyncSettingsCanvas()
    {
        canvas.SelectedCheckpoint = SettingsMode && settingsSelection.Kind == "checkpoint" ? settingsSelection.Checkpoint : null;
        if (SettingsMode && settingsSelection.Kind == "trigger")
            canvas.SelectedEntity = settingsSelection.Trigger;
    }
    private void OpenSettings(bool checkpoints)
    {
        if (document == null)
            return;
        settingsSelection = checkpoints && document.Project.Checkpoints.Count != 0 ? new("checkpoint", 0) : new("metadata");
        tabs.SelectedTab = settingsTab;
        RefreshSettingsTree();
        RefreshSelection();
    }
    private void AddCheckpoint(bool duplicate)
    {
        Safe(() =>
    {
        if (document == null)
            return;
        int id = LevelSettingsEditor.AddCheckpoint(document, duplicate && settingsSelection.Kind == "checkpoint" ? settingsSelection.Checkpoint : null);
        settingsSelection = new("checkpoint", id);
        RefreshDocument();
    });
    }

    private void RemoveCheckpoint()
    {
        Safe(() =>
        {
            if (document == null || settingsSelection.Kind != "checkpoint")
                return;
            LevelSettingsEditor.RemoveCheckpoint(document, settingsSelection.Checkpoint);
            settingsSelection = new("metadata");
            RefreshDocument();
        });
    }

    private void CenterOnSettings()
    {
        if (document == null)
            return;
        if (settingsSelection.Kind == "checkpoint")
        {
            var point = document.Project.Checkpoints[settingsSelection.Checkpoint]!["spawn"];
            canvas.CenterAt(LevelSettingsEditor.Number(point?["x"]), LevelSettingsEditor.Number(point?["y"]));
        }
        else if (settingsSelection.Trigger is Guid id && document.Project.Entities.FirstOrDefault(e => e.Id == id) is { } entity)
            canvas.CenterAt(entity.X, entity.Y);
        else
            CenterOnSpawn();
    }
    private void SettingsTool(MapTool tool)
    {
        if (document == null)
            return;
        if (settingsSelection.Kind == "metadata")
        {
            state.Text = "Select a checkpoint or camera lock region first.";
            return;
        }
        SelectTool(tool);
        SyncSettingsCanvas();
        canvas.Invalidate();
    }
    private void AddCameraLock()
    {
        Safe(() =>
    {
        if (document == null)
            return;
        var spawn = document.Project.Metadata["spawn"];
        double x = LevelSettingsEditor.Number(spawn?["x"]), y = LevelSettingsEditor.Number(spawn?["y"]);
        var entity = new ProjectEntity
        {
            ClassName = "trigger_camera_lock",
            X = x,
            Y = y,
            Properties = new() { ["boundingBox"] = LevelSettingsEditor.Box(new(x, y, 256, 224)), ["extensions"] = new JsonArray() }
        };
        document.AddEntity(entity);
        settingsSelection = new("trigger", Trigger: entity.Id);
        RefreshDocument();
        SettingsTool(MapTool.CameraBounds);
    });
    }

    private void AddCameraExtension(bool remove)
    {
        Safe(() =>
        {
            if (document == null || settingsSelection.Trigger is not Guid id)
                return;
            LevelSettingsEditor.Edit(document, remove ? "Remove camera extension" : "Add camera extension", p =>
            {
                var entity = p.Entities.Single(e => e.Id == id);
                bool explicitLimits = entity.Properties.Any(property =>
                    property.Key.Equals("MinimumX", StringComparison.OrdinalIgnoreCase) ||
                    property.Key.Equals("MaximumX", StringComparison.OrdinalIgnoreCase) ||
                    property.Key.Equals("MinimumY", StringComparison.OrdinalIgnoreCase) ||
                    property.Key.Equals("MaximumY", StringComparison.OrdinalIgnoreCase));
                if (explicitLimits)
                {
                    LevelSettingsEditor.ApplyCameraLimits(p, id, canvas.Preview.SelectedLock(p, entity), canvas.Preview.Width, canvas.Preview.Height);
                    foreach (string name in new[] { "MinimumX", "MaximumX", "MinimumY", "MaximumY" })
                        entity.Properties.Remove(name);
                }
                entity.Properties["extensions"] ??= new JsonArray();
                var points = entity.Properties["extensions"]!.AsArray();
                if (remove)
                {
                    if (points.Count != 0)
                        points.RemoveAt(points.Count - 1);
                }
                else
                    points.Add(ProjectTemplate.Position(entity.X + 256, entity.Y));
            });
        });
    }
}
