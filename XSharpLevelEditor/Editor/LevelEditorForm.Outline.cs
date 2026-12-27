using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private LevelProject? outlineProject;
    private ProjectOutputIndex? outlineIndex;
    private IReadOnlyList<EntityOutlineRow> outlineRows = [];
    private readonly Dictionary<Guid, TreeNode> outlineNodes = [];
    private readonly Dictionary<Bitmap, int> outlineIcons = [];
    private readonly List<TreeNode> outlineMatches = [];
    private readonly HashSet<Guid> outlineCollapsed = [];
    private bool syncingOutline;

    private void InitializeDocumentOutline()
    {
        int size = LogicalToDeviceUnits(16);
        outlineImages.ImageSize = outlineTools.ImageScalingSize = new Size(size, size);
        outlineTree.ItemHeight = LogicalToDeviceUnits(22);
        documentOutlineItem.Image = EntityIcons.Get(EditorGlyph.Search, size);
        outlineReveal.Image = EntityIcons.Get(EditorGlyph.Reveal, size);
        outlineClear.Image = EntityIcons.Get(EditorGlyph.Clear, size);
        outlineExpand.Image = EntityIcons.Get(EditorGlyph.ExpandAll, size);
        outlineCollapse.Image = EntityIcons.Get(EditorGlyph.CollapseAll, size);
        Command(documentOutlineItem, () =>
        {
            tabs.SelectedTab = outlineTab;
            outlineSearch.Focus();
            outlineSearch.SelectAll();
        });
        Command(outlineReveal, () => ActivateOutlineNode(outlineTree.SelectedNode, true));
        Command(outlineClear, () => { outlineSearch.Clear(); outlineSearch.Focus(); });
        Command(outlineExpand, () => ExpandOutline(true));
        Command(outlineCollapse, () => ExpandOutline(false));

        outlineSearch.PreviewKeyDown += (_, e) =>
        {
            if (e.KeyCode is Keys.Enter or Keys.Escape or Keys.Down or Keys.Up) e.IsInputKey = true;
        };
        outlineSearch.KeyDown += OutlineKeyDown;
        outlineTree.KeyDown += OutlineKeyDown;
        outlineSearch.TextChanged += (_, _) => Safe(() => RenderOutline(false));
        outlineTree.AfterSelect += (_, e) =>
        {
            if (!syncingOutline && !updating && tabs.SelectedTab == outlineTab)
                Safe(() => ActivateOutlineNode(e.Node, false));
        };
        outlineTree.NodeMouseDoubleClick += (_, e) =>
        {
            if (e.Button == MouseButtons.Left) Safe(() => ActivateOutlineNode(e.Node, true));
        };
        outlineTree.AfterCollapse += (_, e) => RememberExpansion(e.Node, false);
        outlineTree.AfterExpand += (_, e) => RememberExpansion(e.Node, true);
    }

    private void RefreshOutline(ProjectOutputIndex index)
    {
        if (document == null) return;
        if (ReferenceEquals(index, outlineIndex)) return;
        var rows = EntityOutlineRow.Build(document.Project, index);
        outlineIndex = index;
        bool sameProject = ReferenceEquals(outlineProject, document.Project);
        if (sameProject && rows.SequenceEqual(outlineRows)) return;
        if (sameProject && CanUpdateOutlineLabels(rows))
        {
            for (int i = 0; i < rows.Count; i++)
            {
                var row = rows[i];
                if (row == outlineRows[i]) continue;
                var node = outlineNodes[row.Id];
                node.Text = row.Label;
                node.ToolTipText = row.ToolTip;
            }
            outlineRows = rows;
            return;
        }
        outlineRows = rows;
        if (!sameProject)
        {
            outlineProject = document.Project;
            outlineCollapsed.Clear();
            if (outlineSearch.Text.Length != 0)
            {
                outlineSearch.Clear(); // TextChanged renders the new project.
                return;
            }
        }
        RenderOutline(sameProject);
    }

    // Moving or renaming a placement normally changes just its label. Keep native
    // nodes, selection and scroll position unless ordering or filtering could change.
    private bool CanUpdateOutlineLabels(IReadOnlyList<EntityOutlineRow> rows)
    {
        if (outlineSearch.TextLength != 0 || rows.Count != outlineRows.Count || rows.Count != outlineNodes.Count) return false;
        for (int i = 0; i < rows.Count; i++)
        {
            var before = outlineRows[i];
            var after = rows[i];
            if (before.Id != after.Id || before.ParentId != after.ParentId || before.ClassName != after.ClassName)
                return false;
        }
        return true;
    }

    private void RenderOutline(bool keepScroll)
    {
        string[] terms = outlineSearch.Text.Replace(',', ' ').Split((char[]?) null, StringSplitOptions.RemoveEmptyEntries);
        bool filtering = terms.Length != 0;
        var direct = new HashSet<Guid>();
        var visibleRows = new HashSet<Guid>();
        if (filtering)
        {
            // Visit children before parents so context propagates up even the deepest chain once.
            for (int i = outlineRows.Count - 1; i >= 0; i--)
            {
                var row = outlineRows[i];
                if (terms.All(term => row.SearchText.Contains(term, StringComparison.OrdinalIgnoreCase)))
                {
                    direct.Add(row.Id);
                    visibleRows.Add(row.Id);
                }
                if (visibleRows.Contains(row.Id) && row.ParentId is Guid parent) visibleRows.Add(parent);
            }
        }

        var top = keepScroll && outlineTree.IsHandleCreated ? outlineTree.TopNode?.Tag : null;
        syncingOutline = true;
        outlineTree.BeginUpdate();
        try
        {
            outlineTree.Nodes.Clear();
            outlineNodes.Clear();
            outlineMatches.Clear();
            foreach (var row in outlineRows)
            {
                if (filtering && !visibleRows.Contains(row.Id)) continue;
                var image = EntityIcons.Get(row.ClassName, outlineImages.ImageSize.Width);
                if (!outlineIcons.TryGetValue(image, out int icon))
                {
                    icon = outlineImages.Images.Count;
                    outlineImages.Images.Add(image);
                    outlineIcons.Add(image, icon);
                }
                var node = new TreeNode(row.Label, icon, icon) { Tag = row.Id, ToolTipText = row.ToolTip };
                if (!filtering || direct.Contains(row.Id)) outlineMatches.Add(node);
                else node.ForeColor = SystemColors.GrayText;
                var siblings = row.ParentId is Guid id ? outlineNodes[id].Nodes : outlineTree.Nodes;
                siblings.Add(node);
                outlineNodes.Add(row.Id, node);
            }
            foreach (var (id, node) in outlineNodes)
                if (node.Nodes.Count > 0 && (filtering || !outlineCollapsed.Contains(id))) node.Expand();
            if (top is Guid first && outlineNodes.TryGetValue(first, out var previous)) outlineTree.TopNode = previous;
            outlineClear.Enabled = outlineSearch.Text.Length != 0;
            outlineExpand.Enabled = outlineCollapse.Enabled = outlineNodes.Count > outlineTree.Nodes.Count;
            outlineCount.Text = filtering
                ? outlineMatches.Count == 0 ? "No matches" : $"{outlineMatches.Count} of {outlineRows.Count}"
                : outlineRows.Count == 1 ? "1 entity" : $"{outlineRows.Count} entities";
        }
        finally
        {
            outlineTree.EndUpdate();
            syncingOutline = false;
        }
        SyncOutlineSelection(canvas.SelectedEntity);
    }

    private void SyncOutlineSelection(Guid? id)
    {
        if (syncingOutline) return;
        // A filter may hide the current row without changing the canvas selection.
        var node = id.HasValue ? outlineNodes.GetValueOrDefault(id.Value) : null;
        outlineReveal.Enabled = node != null;
        if (outlineTree.SelectedNode == node) return;
        syncingOutline = true;
        try
        {
            outlineTree.SelectedNode = node;
            if (outlineTree.IsHandleCreated) node?.EnsureVisible();
        }
        finally { syncingOutline = false; }
    }

    private void ActivateOutlineNode(TreeNode? node, bool reveal)
    {
        if (node?.Tag is not Guid id || document == null || !document.Project.Entities.Any(e => e.Id == id)) return;
        if (canvas.SelectedEntity != id) SelectEntity(id);
        if (!reveal || Selected is not { } entity) return;
        if (canvas.IsBackground) layers.SelectedItem = "ForegroundLayout";
        entitiesItem.Checked = true;
        SelectTool(MapTool.Select);
        if (canvas.TriggerBounds && CameraPreview.TriggerBounds(entity) is { } box)
            canvas.CenterAt(box.X + box.Width / 2, box.Y + box.Height / 2);
        else CenterOnSelection();
    }

    private void RememberExpansion(TreeNode? node, bool expanded)
    {
        if (syncingOutline || node?.Tag is not Guid id || !string.IsNullOrWhiteSpace(outlineSearch.Text)) return;
        if (expanded) outlineCollapsed.Remove(id);
        else outlineCollapsed.Add(id);
    }

    private void ExpandOutline(bool expand)
    {
        outlineTree.BeginUpdate();
        try
        {
            foreach (var node in outlineNodes.Values)
            {
                if (node.Nodes.Count == 0) continue;
                if (expand) node.Expand();
                else node.Collapse(ignoreChildren: true);
            }
        }
        finally { outlineTree.EndUpdate(); }
    }

    private void OutlineKeyDown(object? sender, KeyEventArgs e)
    {
        bool search = sender == outlineSearch;
        if (e.KeyData == Keys.Escape) outlineSearch.Clear();
        else if (e.KeyData == (Keys.Control | Keys.F))
        {
            outlineSearch.Focus();
            outlineSearch.SelectAll();
        }
        else if (e.KeyData == Keys.Enter)
        {
            var node = outlineTree.SelectedNode;
            if (search && (node == null || !outlineMatches.Contains(node))) node = outlineMatches.FirstOrDefault();
            Safe(() => ActivateOutlineNode(node, true));
        }
        else if (e.KeyData == Keys.F3 || e.KeyData == (Keys.Shift | Keys.F3) ||
            search && e.KeyData is Keys.Up or Keys.Down)
        {
            int count = outlineMatches.Count;
            if (count != 0)
            {
                bool previous = e.Shift || e.KeyCode == Keys.Up;
                int current = outlineMatches.IndexOf(outlineTree.SelectedNode!);
                int next = current < 0 ? previous ? count - 1 : 0 : (current + (previous ? -1 : 1) + count) % count;
                Safe(() => ActivateOutlineNode(outlineMatches[next], false));
            }
        }
        else return;
        e.Handled = e.SuppressKeyPress = true;
    }
}
