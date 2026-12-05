using XSharp.LevelEditing;
namespace XSharp.Editor;
public partial class LevelEditorForm
{
    private bool refreshingLayers;
    private record PriorityPlane(TileLayer Layer, bool Upper);
    private void InitializeLayerCommands()
    {
        layerTree.AfterSelect += (_, e) =>
        {
            if (refreshingLayers) return;
            var layer = e.Node?.Tag is PriorityPlane plane ? plane.Layer : e.Node?.Tag as TileLayer;
            if (layer != null) layers.SelectedItem = layer.Name;
        };
        layerTree.AfterCheck += (_, e) =>
        {
            if (refreshingLayers || document == null || e.Node == null) return;
            bool value = e.Node.Checked;
            if (e.Node.Tag is PriorityPlane plane)
            {
                bool old = plane.Upper ? plane.Layer.UpLayerVisible : plane.Layer.DownLayerVisible;
                void Set(bool v) { if (plane.Upper) plane.Layer.UpLayerVisible = v; else plane.Layer.DownLayerVisible = v; }
                document.Edit("Change priority plane visibility", () => Set(old), () => Set(value));
            }
            else if (e.Node.Tag is TileLayer layer)
            {
                bool old = layer.Visible; document.Edit("Change layer visibility", () => layer.Visible = old, () => layer.Visible = value);
            }
        };
        layerTree.BeforeLabelEdit += (_, e) => e.CancelEdit = e.Node?.Tag is not TileLayer layer || layer.Name is "ForegroundLayout" or "BackgroundLayout";
        layerTree.AfterLabelEdit += (_, e) =>
        {
            e.CancelEdit = true;
            if (document == null || e.Node?.Tag is not TileLayer layer || e.Label == null) return;
            Safe(() =>
            {
                if (string.IsNullOrWhiteSpace(e.Label) || document.Project.Layers.Any(l => l != layer && l.Name == e.Label)) throw new ArgumentException("Choose a unique nonempty layer name.");
                string old = layer.Name; document.Edit("Rename layer", () => layer.Name = old, () => layer.Name = e.Label);
            });
        };
        Command(addLayerButton, () =>
        {
            if (document == null || canvas.Layer == null) return;
            string parent = canvas.IsBackground ? "BackgroundLayout" : "ForegroundLayout", name; int number = 1;
            do { name = "Layer " + number++; } while (document.Project.Layers.Any(l => l.Name == name));
            var layer = document.AddTileLayer(parent, name, layerAboveActors.Checked);
            RefreshLayerTree(); layers.SelectedItem = layer.Name;
        });
        Command(removeLayerButton, () => { if (document != null && canvas.Layer is { } layer) document.RemoveTileLayer(layer); });
        Command(layerEarlierButton, () => { if (document != null && canvas.Layer is { } layer) document.MoveTileLayer(layer, -1); });
        Command(layerLaterButton, () => { if (document != null && canvas.Layer is { } layer) document.MoveTileLayer(layer, 1); });
        layerAboveActors.CheckedChanged += (_, _) =>
        {
            if (refreshingLayers || document == null || canvas.Layer is not { } layer || layer.Name is "ForegroundLayout" or "BackgroundLayout") return;
            bool old = layer.AboveActors, next = layerAboveActors.Checked;
            document.Edit("Change layer render order", () => layer.AboveActors = old, () => layer.AboveActors = next);
        };
    }
    private void RefreshLayerTree()
    {
        if (document == null || refreshingLayers) return;
        refreshingLayers = true;
        try
        {
            string? current = canvas.Layer?.Name;
            bool prior = updating; updating = true;
            layers.Items.Clear(); foreach (var layer in document.Project.Layers) layers.Items.Add(layer.Name);
            layers.SelectedItem = current != null && layers.Items.Contains(current) ? current : "ForegroundLayout";
            updating = prior;
            if (!document.Project.Layers.Contains(canvas.Layer!)) canvas.SwitchLayer(document.Project.Layers.First(l => l.Name == layers.SelectedItem?.ToString()));
            layerTree.BeginUpdate(); layerTree.Nodes.Clear();
            TreeNode Node(TileLayer layer)
            {
                var node = new TreeNode(layer.Name) { Tag = layer, Checked = layer.Visible };
                node.Nodes.Add(new TreeNode("downlayer") { Tag = new PriorityPlane(layer, false), Checked = layer.DownLayerVisible });
                node.Nodes.Add(new TreeNode("uplayer") { Tag = new PriorityPlane(layer, true), Checked = layer.UpLayerVisible });
                return node;
            }
            foreach (var parent in document.Project.Layers.Where(l => l.Name is "ForegroundLayout" or "BackgroundLayout"))
            {
                var root = Node(parent); layerTree.Nodes.Add(root);
                foreach (var layer in document.Project.Layers.Where(l => l.Name is not ("ForegroundLayout" or "BackgroundLayout") && l.ParentLayout == parent.Name)) root.Nodes.Add(Node(layer));
                root.Expand();
            }
            foreach (TreeNode root in layerTree.Nodes)
            {
                if (root.Tag == canvas.Layer) layerTree.SelectedNode = root;
                foreach (TreeNode node in root.Nodes) if (node.Tag == canvas.Layer) layerTree.SelectedNode = node;
            }
            bool custom = canvas.Layer?.Name is not (null or "ForegroundLayout" or "BackgroundLayout");
            removeLayerButton.Enabled = layerEarlierButton.Enabled = layerLaterButton.Enabled = layerAboveActors.Enabled = custom;
            layerAboveActors.Checked = canvas.Layer?.AboveActors == true;
            layerTree.EndUpdate();
        }
        finally { refreshingLayers = false; }
        canvas.Invalidate();
    }
    private void BrowseResources()
    {
        if (document == null || canvas.Layer == null) return;
        using var form = new ResourceBrowserForm(document, canvas.Layer.Tilemap, canvas.Tile);
        if (form.ShowDialog(this) != DialogResult.OK) return;
        var changed = form.Assets.Where(p => !document.Assets[p.Key].AsSpan().SequenceEqual(p.Value)).ToDictionary(p => p.Key, p => p.Value);
        var before = changed.Keys.ToDictionary(k => k, k => document.Assets[k]);
        var oldLibrary = LevelProject.Clone(document.Project.Compositions); var newLibrary = LevelProject.Clone(form.Compositions);
        if (changed.Count > 0 || System.Text.Json.JsonSerializer.Serialize(oldLibrary) != System.Text.Json.JsonSerializer.Serialize(newLibrary))
        {
            void Apply(Dictionary<string, byte[]> assets, List<TileComposition> library)
            {
                foreach (var pair in assets) document.Assets[pair.Key] = pair.Value;
                document.Project.Compositions = LevelProject.Clone(library); RebuildImages();
            }
            document.Edit("Edit visual resources", () => Apply(before, oldLibrary), () => Apply(changed, newLibrary));
        }
        if (form.Placement is { } stamp) { canvas.ClipboardStamp = stamp; SelectTool(MapTool.Move); canvas.Focus(); state.Text = "Resource brush copied. Paste (Ctrl+V) at the desired position, then drag to adjust."; }
    }
}
