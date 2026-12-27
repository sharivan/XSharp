namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private const string AllEntities = "All entities";
    private CatalogItem? armedComponent;

    private void InitializeToolbox()
    {
        catalogPointer.Image = EntityIcons.Get(EditorGlyph.Pointer);
        viewToolboxItem.Image = EntityIcons.Get(EditorGlyph.Search);
        Command(viewToolboxItem, () =>
        {
            tabs.SelectedTab = catalogTab;
            catalogCategory.SelectedItem = AllEntities;
            catalogSearch.Focus();
            catalogSearch.SelectAll();
        });
        Command(catalogPointer, () => SelectTool(MapTool.Select));
        Command(catalogAll, () => ShowCatalogCategory(AllEntities));
        catalogCategory.SelectedIndexChanged += (_, _) => FilterCatalog();
        catalogSearch.TextChanged += (_, _) => FilterCatalog();
        catalogList.DrawItem += DrawCatalogItem;
        catalogList.MouseMove += CatalogMouseMove;
        catalogList.MouseClick += CatalogMouseClick;
        catalogList.SelectedIndexChanged += (_, _) =>
        {
            // A list box can repeat the notification for a mouse selection on release.
            if (canvas.Tool == MapTool.Entity && !ReferenceEquals(armedComponent, catalogList.SelectedItem))
                canvas.Tool = MapTool.Select;
        };
        foreach (Control control in new Control[] { catalogSearch, catalogList })
        {
            control.PreviewKeyDown += (_, e) =>
            {
                if (e.KeyData is Keys.Enter or Keys.Escape or Keys.Down) e.IsInputKey = true;
            };
            control.KeyDown += CatalogKeyDown;
        }
        catalogList.DpiChangedAfterParent += (_, _) => SizeCatalogRows();
        catalogList.FontChanged += (_, _) => SizeCatalogRows();
        SizeCatalogRows();
    }

    private void SizeCatalogRows()
    {
        catalogList.ItemHeight = System.Math.Max(catalogList.Font.Height, LogicalToDeviceUnits(16)) + LogicalToDeviceUnits(6);
    }

    private void BuildCatalogTools()
    {
        // Keep the split buttons, category paths and placement commands on one catalog.
        // The main button filters the list. The arrow gives direct access to each class.
        catalogTools.SuspendLayout();
        try
        {
            foreach (var root in catalog.GroupBy(item => item.Group.Split('/')[0], StringComparer.OrdinalIgnoreCase))
            {
                var button = new ToolStripSplitButton(root.Key)
                {
                    DisplayStyle = ToolStripItemDisplayStyle.Text,
                    AccessibleName = root.Key + " components",
                    ToolTipText = $"Show {root.Key} components. Open the arrow to choose a class."
                };
                button.ButtonClick += (_, _) => ShowCatalogCategory(root.Key);
                foreach (var group in root.GroupBy(item => item.Group, StringComparer.OrdinalIgnoreCase))
                {
                    string label = group.Key[(group.Key.IndexOf('/') + 1)..];
                    var menu = new ToolStripMenuItem(label, EntityIcons.Get(EditorGlyph.Folder));
                    var show = new ToolStripMenuItem($"Show all {label}");
                    Command(show, () => ShowCatalogCategory(group.Key));
                    menu.DropDownItems.Add(show);
                    menu.DropDownItems.Add(new ToolStripSeparator());
                    foreach (var item in group)
                    {
                        var command = new ToolStripMenuItem(item.ToolboxLabel, EntityIcons.Get(item.ClassName)) { Tag = item };
                        Command(command, () =>
                        {
                            ShowCatalogCategory(item.Group);
                            catalogList.SelectedItem = item;
                            ActivateCatalogItem();
                        });
                        menu.DropDownItems.Add(command);
                    }
                    button.DropDownItems.Add(menu);
                }
                catalogTools.Items.Add(button);
            }
        }
        finally { catalogTools.ResumeLayout(); }
    }

    private void ShowCatalogCategory(string path)
    {
        catalogSearch.Clear();
        catalogCategory.SelectedItem = path;
        catalogList.Focus();
    }

    private void FilterCatalog()
    {
        if (catalogCategory.Items.Count == 0 && catalog.Count != 0)
        {
            BuildCatalogTools();
            catalogCategory.Items.Add(AllEntities);
            catalogCategory.Items.AddRange(CategoryPaths(catalog.Select(c => c.Group)).Cast<object>().ToArray());
            catalogCategory.SelectedIndex = 0; // SelectedIndexChanged fills the list.
            return;
        }

        string category = catalogCategory.SelectedItem as string ?? AllEntities;
        var words = catalogSearch.Text.Split((char[]?) null, StringSplitOptions.RemoveEmptyEntries);
        bool Matches(CatalogItem item) => (category == AllEntities || InCategory(item.Group, category)) &&
            words.All(word => item.ToolboxLabel.Contains(word, StringComparison.OrdinalIgnoreCase)
                || item.ClassName.Contains(word, StringComparison.OrdinalIgnoreCase)
                || item.Group.Contains(word, StringComparison.OrdinalIgnoreCase)
                || item.Schema?.Type.Name.Contains(word, StringComparison.OrdinalIgnoreCase) == true);

        // Filtering may implicitly select a different first result. Require an explicit click or Enter.
        if (canvas.Tool == MapTool.Entity) canvas.Tool = MapTool.Select;
        var previous = catalogList.SelectedItem;
        catalogTip.SetToolTip(catalogList, null);
        catalogList.BeginUpdate();
        try
        {
            catalogList.Items.Clear();
            catalogList.Items.AddRange(catalog.Where(Matches).Cast<object>().ToArray());
            if (catalogList.Items.Count > 0)
                catalogList.SelectedIndex = previous == null ? 0 : System.Math.Max(0, catalogList.Items.IndexOf(previous));
        }
        finally { catalogList.EndUpdate(); }
        UpdateToolboxPresentation();
    }

    private void UpdateToolboxPresentation()
    {
        catalogPointer.Checked = canvas.ActiveTool == MapTool.Select;
        catalogAll.Checked = catalogCategory.SelectedIndex == 0 && string.IsNullOrWhiteSpace(catalogSearch.Text);
        int count = catalogList.Items.Count;
        catalogHint.Text = count == 0 ? "No matches. Choose All to reset."
            : canvas.ActiveTool == MapTool.Entity ? $"Place {catalogList.SelectedItem}   •   Esc to cancel"
            : $"{count} {(count == 1 ? "component" : "components")}   •   Click or Enter, then click the map";
    }

    private void ActivateCatalogItem()
    {
        tabs.SelectedTab = catalogTab;
        if (catalogList.SelectedItem is not CatalogItem item || document == null)
        {
            state.Text = document == null ? "Create or open a project to place entities." : "Choose a component first.";
            catalogSearch.Focus();
            return;
        }
        if (canvas.IsBackground) viewportTabs.SelectedTab = foregroundView;
        if (canvas.IsBackground) return;
        armedComponent = item;
        SelectTool(MapTool.Entity);
    }

    private void CatalogKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyData == Keys.Enter) Safe(ActivateCatalogItem);
        else if (e.KeyData == Keys.Down && sender == catalogSearch && catalogList.Items.Count > 0) catalogList.Focus();
        else if (e.KeyData == Keys.Escape)
        {
            if (catalogSearch.TextLength > 0) catalogSearch.Clear();
            else if (canvas.Tool == MapTool.Entity) SelectTool(MapTool.Select);
            else canvas.Focus();
        }
        else return;
        e.Handled = e.SuppressKeyPress = true;
    }

    private int CatalogIndexAt(Point point)
    {
        int index = catalogList.IndexFromPoint(point);
        return index >= 0 && index < catalogList.Items.Count && catalogList.GetItemRectangle(index).Contains(point) ? index : -1;
    }

    private void CatalogMouseClick(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        int index = CatalogIndexAt(e.Location);
        if (index < 0) return;
        catalogList.SelectedIndex = index;
        Safe(ActivateCatalogItem);
    }

    private void CatalogMouseMove(object? sender, MouseEventArgs e)
    {
        int index = CatalogIndexAt(e.Location);
        string text = index >= 0 && catalogList.Items[index] is CatalogItem item ? $"{item.Group}   •   {item.ClassName}" : "";
        if (catalogTip.GetToolTip(catalogList) != text) catalogTip.SetToolTip(catalogList, text);
    }

    private void DrawCatalogItem(object? sender, DrawItemEventArgs e)
    {
        e.DrawBackground();
        if (e.Index < 0 || e.Index >= catalogList.Items.Count || catalogList.Items[e.Index] is not CatalogItem item) return;
        int pad = LogicalToDeviceUnits(5), size = LogicalToDeviceUnits(16);
        int left = e.Bounds.Left + pad;
        e.Graphics.DrawImage(EntityIcons.Get(item.ClassName, size), left, e.Bounds.Top + (e.Bounds.Height - size) / 2, size, size);
        left += size + pad;
        int right = e.Bounds.Right - pad;
        const TextFormatFlags measure = TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding;
        const TextFormatFlags flags = measure | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis;
        var font = catalogList.Font;
        int Measure(string text) => TextRenderer.MeasureText(e.Graphics, text, font, new Size(int.MaxValue, int.MaxValue), measure).Width;
        int groupWidth = Measure(item.Group), nameWidth = Measure(item.ToolboxLabel);
        if (right - left >= nameWidth + groupWidth + 3 * pad)
        {
            var color = (e.State & DrawItemState.Selected) != 0 || SystemInformation.HighContrast ? e.ForeColor : SystemColors.GrayText;
            var bounds = new Rectangle(right - groupWidth, e.Bounds.Top, groupWidth, e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, item.Group, font, bounds, color, flags | TextFormatFlags.Right);
            right -= groupWidth + pad;
        }
        if (right > left)
            TextRenderer.DrawText(e.Graphics, item.ToolboxLabel, font, new Rectangle(left, e.Bounds.Top, right - left, e.Bounds.Height), e.ForeColor, flags);
        e.DrawFocusRectangle();
    }
}
