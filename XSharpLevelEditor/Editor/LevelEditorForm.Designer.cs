#nullable enable annotations
namespace XSharp.Editor;

partial class LevelEditorForm
{
    private System.ComponentModel.IContainer? components;
    private MenuStrip menu = null!;
    private ToolStripMenuItem recentProjectsMenu = null!;
    private ToolStrip tools = null!;
    private StatusStrip status = null!;
    private ToolStripStatusLabel position = null!, state = null!;
    private SplitContainer workspace = null!, center = null!, sidebar = null!;
    private MapCanvas canvas = null!;
    private ComboBox layers = null!, terrains = null!;
    private ComboBox tilemaps = null!, tileCategory = null!, catalogCategory = null!;
    private TextBox tileSearch = null!;
    private CheckBox visible = null!, locked = null!;
    private NumericUpDown opacity = null!;
    private ListBox catalogList = null!, entityList = null!, assetList = null!;
    private TextBox catalogSearch = null!;
    private PropertyGrid inspector = null!;
    private DataGridView outputs = null!;
    private Panel palette = null!;
    private TabControl tabs = null!;
    private TabPage settingsTab = null!;
    private TreeView settingsTree = null!;
    private ToolStripMenuItem undoItem = null!, redoItem = null!;
    protected override void Dispose(bool disposing)
    { if (disposing) { images?.Dispose(); entitySprites?.Dispose(); components?.Dispose(); } base.Dispose(disposing); }
    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container(); menu = new MenuStrip(); tools = new ToolStrip(); status = new StatusStrip();
        position = new ToolStripStatusLabel { Spring = true, TextAlign = ContentAlignment.MiddleLeft }; state = new ToolStripStatusLabel();
        workspace = new SplitContainer(); center = new SplitContainer(); sidebar = new SplitContainer(); canvas = new MapCanvas();
        layers = new ComboBox(); terrains = new ComboBox(); visible = new CheckBox(); locked = new CheckBox(); opacity = new NumericUpDown();
        tilemaps = new ComboBox(); tileCategory = new ComboBox(); catalogCategory = new ComboBox(); tileSearch = new TextBox();
        catalogList = new ListBox(); entityList = new ListBox(); assetList = new ListBox(); catalogSearch = new TextBox(); inspector = new PropertyGrid(); outputs = new DataGridView(); palette = new Panel(); tabs = new TabControl();
        SuspendLayout(); ClientSize = new Size(1440, 900); MinimumSize = new Size(1000, 650); StartPosition = FormStartPosition.CenterScreen; Text = "XSharp Level Editor";
        var file = new ToolStripMenuItem("&File");
        file.DropDownItems.Add(MenuAction("&New project...", Keys.Control | Keys.N, (_, _) => NewProject()));
        file.DropDownItems.Add(MenuAction("&Open project...", Keys.Control | Keys.O, (_, _) => OpenProject()));
        recentProjectsMenu = new ToolStripMenuItem("Recent projects");
        file.DropDownItems.Add(recentProjectsMenu);
        file.DropDownItems.Add(MenuAction("&Import runtime level...", Keys.None, (_, _) => ImportProject()));
        file.DropDownItems.Add(new ToolStripSeparator());
        file.DropDownItems.Add(MenuAction("&Save", Keys.Control | Keys.S, (_, _) => SaveProject(false)));
        file.DropDownItems.Add(MenuAction("Save &as...", Keys.Control | Keys.Shift | Keys.S, (_, _) => SaveProject(true)));
        file.DropDownItems.Add(MenuAction("&Build runtime level...", Keys.Control | Keys.B, (_, _) => BuildProject()));
        file.DropDownItems.Add(MenuAction("Run in Sandbox (muted)", Keys.F5, (_, _) => RunProject()));
        var edit = new ToolStripMenuItem("&Edit");
        undoItem = MenuAction("&Undo", Keys.Control | Keys.Z, (_, _) => document?.Undo()); redoItem = MenuAction("&Redo", Keys.Control | Keys.Y, (_, _) => document?.Redo());
        edit.DropDownItems.AddRange([undoItem, redoItem, new ToolStripSeparator(),
            MenuAction("&Copy tiles", Keys.Control | Keys.C, (_, _) => canvas.Copy()), MenuAction("&Paste tiles", Keys.Control | Keys.V, (_, _) => canvas.Paste()),
            MenuAction("Cu&t tiles", Keys.Control | Keys.X, (_, _) => { canvas.Copy(); canvas.EraseSelection(); }),
            MenuAction("&Duplicate entity", Keys.Control | Keys.D, (_, _) => DuplicateEntity()), MenuAction("&Delete selection", Keys.Delete, (_, _) => DeleteSelection())]);
        var projectMenu = new ToolStripMenuItem("&Level");
        projectMenu.DropDownItems.AddRange([MenuAction("&Metadata / music / spawn...", Keys.None, (_, _) => EditMetadata()), MenuAction("&Checkpoints / camera bounds...", Keys.None, (_, _) => EditCheckpoints()),
            MenuAction("Choose &music...", Keys.None, (_, _) => ChooseMusic()),
            MenuAction("&Resize foreground...", Keys.None, (_, _) => ResizeMap()), MenuAction("&Validate runtime build", Keys.F7, (_, _) => ValidateProject()),
            MenuAction("New &terrain set...", Keys.None, (_, _) => NewTerrain()), MenuAction("Edit terrain &patterns...", Keys.None, (_, _) => EditTerrain()),
            MenuAction("Import &PNG tilesheet...", Keys.None, (_, _) => ImportTilesheet()), MenuAction("Add &Lua script...", Keys.None, (_, _) => AddScript()),
            MenuAction("Import tile &definitions...", Keys.None, (_, _) => ImportTileDefinitions()), MenuAction("Export tile definitions...", Keys.None, (_, _) => ExportTileDefinitions()),
            MenuAction("Edit tile categories / names...", Keys.None, (_, _) => EditTileDefinitions()), MenuAction("Load dev tiles (MegaManLove)", Keys.None, (_, _) => LoadDevTiles())]);
        var view = new ToolStripMenuItem("&View");
        var grid = new ToolStripMenuItem("Tile &grid") { Checked = true, CheckOnClick = true }; grid.CheckedChanged += (_, _) => { canvas.Grid = grid.Checked; canvas.Invalidate(); };
        var collisions = new ToolStripMenuItem("&Collision overlay") { CheckOnClick = true }; collisions.CheckedChanged += (_, _) => { canvas.Collisions = collisions.Checked; canvas.Invalidate(); };
        view.DropDownItems.AddRange([grid, collisions, MenuAction("Center on &spawn", Keys.Control | Keys.Home, (_, _) => CenterOnSpawn())]);
        menu.Items.AddRange([file, edit, projectMenu, view]); menu.Dock = DockStyle.Top; MainMenuStrip = menu;
        MapTool[] toolOrder = [MapTool.Select, MapTool.Pan, .. Enum.GetValues<MapTool>().Where(tool => tool is not (MapTool.Select or MapTool.Pan))];
        foreach (MapTool tool in toolOrder)
        {
            var button = new ToolStripButton(tool.ToString()) { Tag = tool, CheckOnClick = false, Checked = tool == MapTool.Pencil,
                ToolTipText = tool == MapTool.Pan ? "Pan: drag the map, or hold Space temporarily." : tool.ToString() };
            button.Click += ToolClick; tools.Items.Add(button);
        }
        tools.Items.Add(new ToolStripSeparator()); var zoomOut = new ToolStripButton("-"); var zoomIn = new ToolStripButton("+");
        zoomOut.Click += (_, _) => canvas.ZoomAt(new(canvas.Width / 2, canvas.Height / 2), 0.8f); zoomIn.Click += (_, _) => canvas.ZoomAt(new(canvas.Width / 2, canvas.Height / 2), 1.25f);
        tools.Items.AddRange([zoomOut, zoomIn]); tools.Dock = DockStyle.Top;
        workspace.Dock = DockStyle.Fill; workspace.Size = new Size(1440, 820); workspace.SplitterDistance = 1040; workspace.FixedPanel = FixedPanel.Panel2;
        center.Dock = DockStyle.Fill; center.Size = new Size(1040, 820); center.SplitterDistance = 240; center.FixedPanel = FixedPanel.Panel1;
        var left = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 11 };
        left.RowStyles.Add(new(SizeType.Absolute, 26)); left.RowStyles.Add(new(SizeType.Absolute, 30)); left.RowStyles.Add(new(SizeType.Absolute, 32)); left.RowStyles.Add(new(SizeType.Absolute, 26));
        left.RowStyles.Add(new(SizeType.Absolute, 28)); left.RowStyles.Add(new(SizeType.Absolute, 28)); left.RowStyles.Add(new(SizeType.Absolute, 28)); left.RowStyles.Add(new(SizeType.Absolute, 26)); left.RowStyles.Add(new(SizeType.Absolute, 22)); left.RowStyles.Add(new(SizeType.Percent, 100)); left.RowStyles.Add(new(SizeType.Absolute, 28));
        left.Controls.Add(new Label { Text = "Layer", Dock = DockStyle.Fill }, 0, 0); layers.Dock = DockStyle.Fill; layers.DropDownStyle = ComboBoxStyle.DropDownList; layers.SelectedIndexChanged += LayerChanged; left.Controls.Add(layers, 0, 1);
        var options = new FlowLayoutPanel { Dock = DockStyle.Fill, WrapContents = false }; visible.Text = "Visible"; visible.Width = 65; locked.Text = "Lock"; locked.Width = 54; opacity.Minimum = 0; opacity.Maximum = 100; opacity.Value = 100; opacity.Width = 60;
        visible.CheckedChanged += LayerOptionsChanged; locked.CheckedChanged += LayerOptionsChanged; opacity.ValueChanged += LayerOptionsChanged; options.Controls.AddRange([visible, locked, opacity]); left.Controls.Add(options, 0, 2);
        left.Controls.Add(new Label { Text = "Terrain set", Dock = DockStyle.Fill }, 0, 3); terrains.Dock = DockStyle.Fill; terrains.DropDownStyle = ComboBoxStyle.DropDownList; terrains.SelectedIndexChanged += (_, _) => canvas.Terrain = terrains.SelectedItem is TerrainChoice choice ? choice.Id : null; left.Controls.Add(terrains, 0, 4);
        tilemaps.Dock = tileCategory.Dock = tileSearch.Dock = DockStyle.Fill; tilemaps.DropDownStyle = tileCategory.DropDownStyle = ComboBoxStyle.DropDownList; tilemaps.AccessibleName = "Tile set"; tileCategory.AccessibleName = "Tile category"; tileSearch.PlaceholderText = "Filter tiles by name or ID...";
        tilemaps.SelectedIndexChanged += TilemapChanged; tileCategory.SelectedIndexChanged += (_, _) => FilterTiles(); tileSearch.TextChanged += (_, _) => FilterTiles();
        left.Controls.Add(tilemaps, 0, 5); left.Controls.Add(tileCategory, 0, 6); left.Controls.Add(tileSearch, 0, 7); left.Controls.Add(new Label { Text = "Tiles (right-click map to pick)", Dock = DockStyle.Fill }, 0, 8);
        palette.Dock = DockStyle.Fill; palette.AutoScroll = true; palette.BackColor = Color.FromArgb(46, 48, 54); palette.Paint += PalettePaint; palette.MouseDown += PaletteMouseDown; left.Controls.Add(palette, 0, 9);
        var editTile = new Button { Text = "Edit selected tile / resources", Dock = DockStyle.Fill }; editTile.Click += (_, _) => EditSelectedMap(); left.Controls.Add(editTile, 0, 10);
        center.Panel1.Controls.Add(left); center.Panel2.Controls.Add(canvas); workspace.Panel1.Controls.Add(center);
        sidebar.Dock = DockStyle.Fill; sidebar.Orientation = Orientation.Horizontal; sidebar.Size = new Size(396, 820); sidebar.SplitterDistance = 310;
        tabs.Dock = DockStyle.Fill;
        var catalogTab = new TabPage("Entity catalog"); catalogSearch.Dock = DockStyle.Top; catalogSearch.PlaceholderText = "Filter entity classes..."; catalogSearch.TextChanged += (_, _) => FilterCatalog();
        catalogCategory.Dock = DockStyle.Top; catalogCategory.DropDownStyle = ComboBoxStyle.DropDownList; catalogCategory.AccessibleName = "Entity category"; catalogCategory.SelectedIndexChanged += (_, _) => FilterCatalog();
        catalogList.Dock = DockStyle.Fill; catalogList.DoubleClick += (_, _) => SelectTool(MapTool.Entity); catalogTab.Controls.Add(catalogList); catalogTab.Controls.Add(catalogSearch); catalogTab.Controls.Add(catalogCategory);
        var entitiesTab = new TabPage("Placed entities"); entityList.Dock = DockStyle.Fill; entityList.SelectedIndexChanged += EntityListChanged; entityList.DoubleClick += (_, _) => CenterOnSelection(); entitiesTab.Controls.Add(entityList);
        var assetsTab = new TabPage("Assets"); assetList.Dock = DockStyle.Fill; assetList.DoubleClick += (_, _) => EditAsset(); assetsTab.Controls.Add(assetList);
        settingsTab = new TabPage("Level settings"); settingsTree = new TreeView { Dock = DockStyle.Fill, HideSelection = false, AccessibleName = "Level metadata and checkpoints" };
        settingsTree.AfterSelect += SettingsSelected;
        var settingsTools = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 100, AutoScroll = true };
        void SettingsButton(string text, Action action) { var button = new Button { Text = text, AutoSize = true }; button.Click += (_, _) => Safe(action); settingsTools.Controls.Add(button); }
        SettingsButton("Add checkpoint", () => AddCheckpoint(false)); SettingsButton("Duplicate", () => AddCheckpoint(true)); SettingsButton("Remove checkpoint", RemoveCheckpoint);
        SettingsButton("Choose music...", ChooseMusic);
        SettingsButton("Center", CenterOnSettings); SettingsButton("Fit limits", () => canvas.FitCameraRegion()); SettingsButton("Edit bounds", () => SettingsTool(MapTool.CameraBounds));
        SettingsButton("Place spawn", () => SettingsTool(MapTool.CheckpointSpawn)); SettingsButton("Place camera", () => SettingsTool(MapTool.CheckpointCamera));
        SettingsButton("Add camera lock", AddCameraLock); SettingsButton("+ extension", () => AddCameraExtension(false)); SettingsButton("- extension", () => AddCameraExtension(true));
        settingsTab.Controls.Add(settingsTree); settingsTab.Controls.Add(settingsTools);
        tabs.TabPages.AddRange([catalogTab, entitiesTab, assetsTab, settingsTab]); sidebar.Panel1.Controls.Add(tabs);
        tabs.SelectedIndexChanged += (_, _) => { if (document != null) { SyncSettingsCanvas(); RefreshSelection(); canvas.Invalidate(); } };
        var propertyTabs = new TabControl { Dock = DockStyle.Fill }; var props = new TabPage("Properties"); inspector.Dock = DockStyle.Fill; inspector.PropertyValueChanged += (_, _) => RefreshSelection(); props.Controls.Add(inspector);
        var io = new TabPage("Outputs"); outputs.Dock = DockStyle.Fill; outputs.AutoGenerateColumns = false; outputs.AllowUserToAddRows = false; outputs.RowHeadersVisible = false; outputs.SelectionMode = DataGridViewSelectionMode.FullRowSelect; outputs.MultiSelect = false; outputs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
        outputs.Columns.Add(new DataGridViewColumn(new InputChoiceCell()) { Name = "Output", HeaderText = "Output" }); outputs.Columns.Add(new DataGridViewColumn(new InputChoiceCell()) { Name = "Target", HeaderText = "Target / GUID" });
        outputs.Columns.Add(new DataGridViewColumn(new InputChoiceCell()) { Name = "Input", HeaderText = "Input" });
        outputs.Columns.Add(new DataGridViewColumn(new InputChoiceCell()) { Name = "Parameter", HeaderText = "Parameter" }); outputs.Columns.Add(new DataGridViewTextBoxColumn { Name = "Delay", HeaderText = "Delay (s)" }); outputs.Columns.Add(new DataGridViewCheckBoxColumn { Name = "Once", HeaderText = "Once" });
        outputs.CellEndEdit += OutputEdited; outputs.EditingControlShowing += OutputEditingControl; outputs.DataError += (_, e) => { state.Text = e.Exception?.Message ?? "Invalid output value"; e.ThrowException = false; };
        var ioTools = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 34 }; var addOutput = new Button { Text = "Add output", AutoSize = true }; var removeOutput = new Button { Text = "Remove", AutoSize = true };
        addOutput.Click += (_, _) => AddOutput(); removeOutput.Click += (_, _) => RemoveOutput(); ioTools.Controls.AddRange([addOutput, removeOutput]); io.Controls.Add(outputs); io.Controls.Add(ioTools); propertyTabs.TabPages.AddRange([props, io]); sidebar.Panel2.Controls.Add(propertyTabs); workspace.Panel2.Controls.Add(sidebar);
        status.Items.AddRange([position, state]); Controls.Add(workspace); Controls.Add(tools); Controls.Add(menu); Controls.Add(status);
        FormClosing += EditorClosing; ResumeLayout(true);
    }
}
