namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private readonly RecentProjectStore recentProjects;
    private void RefreshRecentProjects()
    {
        recentProjectsMenu.DropDownItems.Clear();
        var paths = recentProjects.Read();
        recentProjectsMenu.Enabled = paths.Count != 0;
        for (int i = 0; i < paths.Count; i++)
        {
            string path = paths[i];
            var item = new ToolStripMenuItem($"&{i + 1} {Path.GetFileName(path)}")
            {
                Tag = path, ToolTipText = path, Enabled = File.Exists(path)
            };
            item.Click += (_, _) => { if (ConfirmClose()) Safe(() => LoadProject(path)); };
            recentProjectsMenu.DropDownItems.Add(item);
        }
        if (paths.Count != 0)
        {
            recentProjectsMenu.DropDownItems.Add(new ToolStripSeparator());
            recentProjectsMenu.DropDownItems.Add(MenuAction("Clear list", Keys.None, (_, _) =>
            {
                recentProjects.Clear(); RefreshRecentProjects();
            }));
        }
    }
    private void RecordRecentProject()
    {
        if (document == null) return;
        try { recentProjects.Record(document.FilePath); RefreshRecentProjects(); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            state.Text = "Project opened/saved; recent list could not be saved: " + e.Message;
        }
    }
}
