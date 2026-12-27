using System.Reflection;
using XSharp.LevelEditing;

namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private static void RunOutlineSmoke(string root, IReadOnlyList<CatalogItem> catalog)
    {
        static void Need(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }

        static ProjectEntity Timer(string name, int x, string? parent = null)
        {
            var entity = new ProjectEntity { ClassName = "logic_timer", X = x, Y = 96 };
            entity.Properties["targetname"] = name;
            if (parent != null) entity.Properties["Parent"] = parent;
            return entity;
        }

        string path = Path.Combine(root, "Outline.xproject");
        ProjectTemplate.Create(path);
        var project = ProjectStorage.Load(path);
        var parent = Timer("Group", 96);
        var child = Timer("Child", 128);
        child.Properties["parentname"] = "GROUP";
        child.Properties["Enabled"] = false;
        var leaf = Timer("Leaf", 160, "@" + child.Id.ToString("N"));
        var other = Timer("Other", 192);
        project.Entities.AddRange([leaf, child, parent, other]);
        ProjectStorage.Save(project, path);

        using var form = new LevelEditorForm(null, new RecentProjectStore(Path.Combine(root, "outline-recent.json")));
        form.catalog = catalog;
        form.LoadProject(path);
        var document = form.document!;
        var tree = form.outlineTree;
        var canvas = form.canvas;
        _ = form.tabs.Handle;
        _ = form.viewportTabs.Handle;
        form.entitiesItem.Checked = false;
        form.documentOutlineItem.PerformClick();
        _ = tree.Handle; // Exercise WinForms AfterSelect notifications without showing a window.
        TreeNode Node(ProjectEntity entity) => form.outlineNodes[entity.Id];
        Need(form.tabs.SelectedTab == form.outlineTab && tree.GetNodeCount(true) == 4 &&
            Node(leaf).Parent == Node(child) && Node(child).Parent == Node(parent) &&
            Node(child).Text.Contains("disabled", StringComparison.OrdinalIgnoreCase),
            "The document outline omitted hidden entities, a forward parentname or a GUID parent.");
        tree.SelectedNode = Node(child);
        Need(canvas.SelectedEntity == child.Id && form.Selected?.Id == child.Id &&
            form.inspector.SelectedObject is EntityInspector && !canvas.ShowEntities,
            "Browsing the outline lost the inspector selection or changed canvas visibility.");
        var stable = Node(child);
        form.RefreshDocument();
        Need(Node(child) == stable && tree.SelectedNode == stable, "Unchanged document refresh rebuilt the outline.");
        form.outlineSearch.Text = "leAF timer";
        Need(tree.GetNodeCount(true) == 3 && Node(leaf).Parent == Node(child) && Node(child).Parent == Node(parent) &&
            canvas.SelectedEntity == child.Id, "Search lost context, included unrelated entities or edited the selection.");
        form.outlineSearch.Text = "not-found";
        Need(tree.GetNodeCount(true) == 0 && !form.outlineReveal.Enabled && canvas.SelectedEntity == child.Id,
            "No results must leave the canvas selection alone.");
        form.SelectEntity(child.Id);
        Need(tree.SelectedNode == Node(child) && form.outlineSearch.Text.Length == 0,
            "Picking the same entity again did not reveal it outside the current filter.");
        form.outlineSearch.Text = "@" + leaf.Id.ToString("N");
        form.ChooseSelectionTarget(SelectionTarget.Tiles);
        form.layers.SelectedItem = "BackgroundLayout";
        Need(canvas.IsBackground, "The outline smoke could not open the background.");
        var enter = new KeyEventArgs(Keys.Enter);
        form.OutlineKeyDown(form.outlineSearch, enter);
        Need(enter.SuppressKeyPress && form.Selected?.Id == leaf.Id && tree.SelectedNode == Node(leaf) &&
            canvas.ShowEntities && !canvas.IsBackground && canvas.Tool == MapTool.Select &&
            canvas.SelectionTarget == SelectionTarget.Automatic && form.selectAutomaticItem.Checked &&
            canvas.Offset == new PointF(canvas.Width / 2f - (float) leaf.X * canvas.Zoom, canvas.Height / 2f - (float) leaf.Y * canvas.Zoom),
            "Enter did not reveal the direct match on the foreground canvas.");

        form.outlineSearch.Clear();
        canvas.SelectEntities([other.Id, leaf.Id]);
        form.outlineSearch.Text = "@" + leaf.Id.ToString("N");
        Need(canvas.EntitySelectionCount == 2 && !form.outlineNodes.ContainsKey(other.Id),
            "Filtering alone changed the group or exposed the unrelated row.");
        form.OutlineKeyDown(form.outlineSearch, new KeyEventArgs(Keys.Enter));
        form.DispatchCanvasShortcut(Keys.Delete, true);
        Need(document.Project.Entities.All(e => e.Id != leaf.Id) && document.Project.Entities.Any(e => e.Id == other.Id),
            "Revealing the active row left a filtered-out companion subject to Delete.");
        document.Undo();
        form.RefreshDocument();
        form.SelectEntity(leaf.Id);

        var click = new MouseEventArgs(MouseButtons.Left, 1, (int) (canvas.Offset.X + other.X * canvas.Zoom),
            (int) (canvas.Offset.Y + other.Y * canvas.Zoom), 0);
        foreach (string method in new[] { "OnMouseDown", "OnMouseUp" })
            typeof(MapCanvas).GetMethod(method, BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(canvas, [click]);
        Need(tree.SelectedNode == Node(other) && form.outlineSearch.Text.Length == 0 && !document.Dirty,
            "A canvas pick did not expose the filtered-out row or navigation changed the project.");
        form.SelectEntity(null);
        Need(tree.SelectedNode == null && !form.outlineReveal.Enabled, "Deselecting left a stale outline row.");

        form.ExpandOutline(false);
        form.outlineSearch.Text = "Leaf";
        Need(Node(parent).IsExpanded && Node(child).IsExpanded, "A collapsed ancestor hid the search result.");
        form.OutlineKeyDown(form.outlineSearch, new KeyEventArgs(Keys.Escape));
        Need(!Node(parent).IsExpanded && form.outlineSearch.Text == "", "Clearing search lost collapsed branches.");
        form.ExpandOutline(true);
        form.outlineSearch.Text = "timer";
        form.OutlineKeyDown(form.outlineSearch, new KeyEventArgs(Keys.F3));
        Need(tree.SelectedNode == Node(parent), "Find next did not follow displayed order.");
        form.OutlineKeyDown(form.outlineSearch, new KeyEventArgs(Keys.Shift | Keys.F3));
        Need(tree.SelectedNode == Node(other) && !document.Dirty, "Find previous did not wrap or mutated the map.");
        form.outlineSearch.Clear();

        form.SelectEntity(child.Id);
        stable = Node(child);
        document.UpdateEntity(child.Id, e => e.MoveTo(224, 96));
        form.RefreshDocument();
        Need(stable == Node(child) && stable.Text.Contains("224"), "Moving an entity rebuilt its unchanged branch.");
        document.Undo();
        form.RefreshDocument();
        document.UpdateEntity(child.Id, e =>
        {
            e.Properties["targetname"] = "Renamed";
            e.Properties["parentname"] = "Other";
            e.MoveTo(240, 112);
        });
        form.RefreshDocument();
        Need(Node(child).Parent == Node(other) && tree.SelectedNode == Node(child) &&
            Node(child).Text.Contains("Renamed") && Node(child).Text.Contains("240"),
            "The outline missed a rename, move or reparent.");
        document.Undo();
        form.RefreshDocument();
        Need(Node(child).Parent == Node(parent) && tree.SelectedNode == Node(child), "Undo lost the hierarchy or selection.");
        document.Redo();
        form.RefreshDocument();
        document.RemoveEntity(other.Id);
        form.RefreshDocument();
        Need(Node(child).Parent == null && Node(child).Text.Contains("missing parent", StringComparison.OrdinalIgnoreCase) &&
            Node(leaf).Parent == Node(child), "A deleted parent hid its surviving branch.");
        document.Undo();
        form.RefreshDocument();
        Need(Node(child).Parent == Node(other), "Undo did not restore an orphaned branch.");
        form.outlineSearch.Text = "renamed";
        form.LoadProject(path);
        Need(tree.GetNodeCount(true) == 4 && form.outlineSearch.Text == "" && tree.SelectedNode == null &&
            Node(child).Parent == Node(parent), "Opening another document retained outline state.");

        var first = Timer("first", 0, "second");
        var second = Timer("second", 0, "first");
        var descendant = Timer("descendant", 0, "first");
        var self = Timer("self", 0, "!self");
        var dynamicOwner = Timer("runtime", 0, "!player");
        var hidden = Timer("hiddenChild", 0, "f?rst");
        hidden.Properties["Visible"] = false;
        var duplicate = Timer("FIRST", 0);
        var unresolved = Timer("unresolved", 0, "logic_timer");
        var malformed = Timer("malformed", 0);
        malformed.Properties["Parent"] = new System.Text.Json.Nodes.JsonObject();
        project.Entities = [descendant, first, second, self, dynamicOwner, hidden, duplicate, unresolved, malformed];
        var rows = EntityOutlineRow.Build(project, new ProjectOutputIndex(project)).ToDictionary(row => row.Id);
        Need(rows.Count == project.Entities.Count &&
            new[] { first, second, self }.All(e => rows[e.Id].ParentId == null &&
                rows[e.Id].Label.Contains("cycle", StringComparison.OrdinalIgnoreCase)) &&
            rows[descendant.Id].ParentId == first.Id && rows[dynamicOwner.Id].ParentId == null &&
            rows[hidden.Id].ParentId == first.Id && rows[hidden.Id].Label.Contains("[hidden]") &&
            rows[hidden.Id].Label.Contains("multiple matches") && rows[unresolved.Id].Label.Contains("missing parent") &&
            rows[malformed.Id].ParentId == null && rows[malformed.Id].Label.Contains("invalid parent"),
            "A parent cycle, dynamic selector, hidden entity or repeated target name broke the outline.");

        // Reverse source order is the worst case for a recursive parent walk.
        project.Entities = Enumerable.Range(0, 1788).Select(i => Timer("node" + i, i, i == 0 ? null : "node" + (i - 1))).Reverse().ToList();
        var deep = EntityOutlineRow.Build(project, new ProjectOutputIndex(project));
        Need(deep.Count == project.Entities.Count && deep[0].Id == project.Entities[^1].Id &&
            deep[^1].Id == project.Entities[0].Id && deep[^1].ParentId == deep[^2].Id,
            "A full-size chain was truncated or ordered child before parent.");
    }
}
