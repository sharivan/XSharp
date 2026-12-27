#nullable disable
namespace XSharp.Editor
{
    partial class LevelEditorForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                DisposeEditorResources();
                if (components != null) components.Dispose();
            }
            base.Dispose(disposing);
        }
        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            editorViewSplit = new SplitContainer();
            outputTabs = new TabControl();
            allOutputsTab = new TabPage();
            allOutputsTools = new ToolStrip();
            allOutputsFind = new ToolStripLabel();
            allOutputsSearch = new ToolStripTextBox();
            allOutputsClear = new ToolStripButton();
            allOutputsSeparator = new ToolStripSeparator();
            allOutputsSource = new ToolStripButton();
            allOutputsTarget = new ToolStripButton();
            allOutputsEdit = new ToolStripButton();
            allOutputsCount = new ToolStripLabel();
            allOutputsGrid = new DataGridView();
            allSourceColumn = new DataGridViewTextBoxColumn();
            allOutputColumn = new DataGridViewTextBoxColumn();
            allTargetColumn = new DataGridViewTextBoxColumn();
            allInputColumn = new DataGridViewTextBoxColumn();
            allStatusColumn = new DataGridViewTextBoxColumn();
            allParameterColumn = new DataGridViewTextBoxColumn();
            allDelayColumn = new DataGridViewTextBoxColumn();
            allOnceColumn = new DataGridViewCheckBoxColumn();
            allMaxColumn = new DataGridViewTextBoxColumn();
            allOverrideColumn = new DataGridViewCheckBoxColumn();
            diagnosticTab = new TabPage();
            diagnosticGrid = new DataGridView();
            severityColumn = new DataGridViewTextBoxColumn();
            sourceColumn = new DataGridViewTextBoxColumn();
            messageColumn = new DataGridViewTextBoxColumn();
            menu = new MenuStrip();
            fileMenu = new ToolStripMenuItem();
            newProjectItem = new ToolStripMenuItem();
            openProjectItem = new ToolStripMenuItem();
            recentProjectsMenu = new ToolStripMenuItem();
            importProjectItem = new ToolStripMenuItem();
            importTiledMapItem = new ToolStripMenuItem();
            importAsepriteItem = new ToolStripMenuItem();
            fileSeparator = new ToolStripSeparator();
            saveProjectItem = new ToolStripMenuItem();
            saveProjectAsItem = new ToolStripMenuItem();
            buildProjectItem = new ToolStripMenuItem();
            runProjectItem = new ToolStripMenuItem();
            editMenu = new ToolStripMenuItem();
            undoItem = new ToolStripMenuItem();
            redoItem = new ToolStripMenuItem();
            copyItem = new ToolStripMenuItem();
            pasteItem = new ToolStripMenuItem();
            cutItem = new ToolStripMenuItem();
            duplicateItem = new ToolStripMenuItem();
            deleteItem = new ToolStripMenuItem();
            levelMenu = new ToolStripMenuItem();
            metadataItem = new ToolStripMenuItem();
            checkpointsItem = new ToolStripMenuItem();
            chooseMusicItem = new ToolStripMenuItem();
            resizeItem = new ToolStripMenuItem();
            validateItem = new ToolStripMenuItem();
            newTerrainItem = new ToolStripMenuItem();
            editTerrainItem = new ToolStripMenuItem();
            importTilesheetItem = new ToolStripMenuItem();
            addScriptItem = new ToolStripMenuItem();
            importDefinitionsItem = new ToolStripMenuItem();
            exportDefinitionsItem = new ToolStripMenuItem();
            editDefinitionsItem = new ToolStripMenuItem();
            devTilesItem = new ToolStripMenuItem();
            viewMenu = new ToolStripMenuItem();
            triggerBoundsItem = new ToolStripMenuItem();
            entitiesItem = new ToolStripMenuItem();
            connectionsItem = new ToolStripMenuItem();
            sceneGridItem = new ToolStripMenuItem();
            cameraPreviewItem = new ToolStripMenuItem();
            pausePreviewItem = new ToolStripMenuItem();
            stepPreviewItem = new ToolStripMenuItem();
            gridItem = new ToolStripMenuItem();
            collisionsItem = new ToolStripMenuItem();
            resetPreviewItem = new ToolStripMenuItem();
            centerSpawnItem = new ToolStripMenuItem();
            documentOutlineItem = new ToolStripMenuItem();
            tools = new ToolStrip();
            toolSelect = new ToolStripButton();
            selectionTargetButton = new ToolStripDropDownButton();
            selectAutomaticItem = new ToolStripMenuItem();
            selectTilesItem = new ToolStripMenuItem();
            selectEntitiesItem = new ToolStripMenuItem();
            toolPan = new ToolStripButton();
            toolMove = new ToolStripButton();
            toolPencil = new ToolStripButton();
            toolErase = new ToolStripButton();
            toolLine = new ToolStripButton();
            toolRectangle = new ToolStripButton();
            toolFill = new ToolStripButton();
            toolTerrain = new ToolStripButton();
            toolEntity = new ToolStripButton();
            toolSpawn = new ToolStripButton();
            toolCameraBounds = new ToolStripButton();
            toolCheckpointSpawn = new ToolStripButton();
            toolCheckpointCamera = new ToolStripButton();
            toolCameraPreview = new ToolStripButton();
            toolSeparator = new ToolStripSeparator();
            zoomOut = new ToolStripButton();
            zoomIn = new ToolStripButton();
            cameraLabel = new ToolStripLabel();
            cameraSize = new ToolStripComboBox();
            status = new StatusStrip();
            position = new ToolStripStatusLabel();
            state = new ToolStripStatusLabel();
            workspace = new SplitContainer();
            center = new SplitContainer();
            left = new TableLayoutPanel();
            layerLabel = new Label();
            layers = new ComboBox();
            layerOptions = new FlowLayoutPanel();
            visible = new CheckBox();
            locked = new CheckBox();
            opacity = new NumericUpDown();
            terrainLabel = new Label();
            terrains = new ComboBox();
            tilemaps = new ComboBox();
            tileCategory = new ComboBox();
            tileSearch = new TextBox();
            tileLabel = new Label();
            palette = new TilePalettePanel();
            editTileButton = new Button();
            viewportTabs = new TabControl();
            foregroundView = new TabPage();
            canvas = new MapCanvas();
            backgroundView = new TabPage();
            sidebar = new SplitContainer();
            tabs = new TabControl();
            catalogTab = new TabPage();
            viewToolboxItem = new ToolStripMenuItem();
            catalogTools = new ToolStrip();
            catalogPointer = new ToolStripButton();
            catalogSeparator = new ToolStripSeparator();
            catalogAll = new ToolStripButton();
            catalogHint = new Label();
            catalogTip = new ToolTip(components);
            catalogList = new ListBox();
            catalogSearch = new TextBox();
            catalogCategory = new ComboBox();
            entitiesTab = new TabPage();
            entityList = new ListBox();
            entityRenameMenu = new ContextMenuStrip(components);
            outlineTab = new TabPage();
            outlineSearch = new TextBox();
            outlineImages = new ImageList(components);
            outlineTree = new TreeView();
            outlineTools = new ToolStrip();
            outlineReveal = new ToolStripButton();
            outlineExpand = new ToolStripButton();
            outlineCollapse = new ToolStripButton();
            outlineClear = new ToolStripButton();
            outlineCount = new ToolStripLabel();
            assetsTab = new TabPage();
            assetList = new ListBox();
            settingsTab = new TabPage();
            settingsTree = new TreeView();
            settingsTools = new FlowLayoutPanel();
            addCheckpointButton = new Button();
            duplicateCheckpointButton = new Button();
            removeCheckpointButton = new Button();
            settingsMusicButton = new Button();
            settingsCenterButton = new Button();
            fitLimitsButton = new Button();
            editBoundsButton = new Button();
            placeSpawnButton = new Button();
            placeCameraButton = new Button();
            addCameraLockButton = new Button();
            addExtensionButton = new Button();
            removeExtensionButton = new Button();
            propertyTabs = new TabControl();
            propertiesTab = new TabPage();
            layerTab = new TabPage();
            layerTree = new TreeView();
            layerButtons = new FlowLayoutPanel();
            addLayerButton = new Button();
            removeLayerButton = new Button();
            layerEarlierButton = new Button();
            layerLaterButton = new Button();
            layerAboveActors = new CheckBox();
            browseResourcesItem = new ToolStripMenuItem();
            inspector = new PropertyGrid();
            outputsTab = new TabPage();
            outputs = new DataGridView();
            outputOutputColumn = new DataGridViewTextBoxColumn();
            outputTargetColumn = new DataGridViewTextBoxColumn();
            outputInputColumn = new DataGridViewTextBoxColumn();
            outputParameterColumn = new DataGridViewTextBoxColumn();
            outputDelayColumn = new DataGridViewTextBoxColumn();
            outputOnceColumn = new DataGridViewCheckBoxColumn();
            outputMaxFireCountColumn = new DataGridViewTextBoxColumn();
            outputOverrideParameterColumn = new DataGridViewCheckBoxColumn();
            outputTools = new FlowLayoutPanel();
            addOutputButton = new Button();
            removeOutputButton = new Button();
            menu.SuspendLayout();
            tools.SuspendLayout();
            status.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize) workspace).BeginInit();
            workspace.Panel1.SuspendLayout();
            workspace.Panel2.SuspendLayout();
            workspace.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize) center).BeginInit();
            center.Panel1.SuspendLayout();
            center.Panel2.SuspendLayout();
            center.SuspendLayout();
            left.SuspendLayout();
            layerOptions.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize) opacity).BeginInit();
            viewportTabs.SuspendLayout();
            foregroundView.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize) sidebar).BeginInit();
            sidebar.Panel1.SuspendLayout();
            sidebar.Panel2.SuspendLayout();
            sidebar.SuspendLayout();
            tabs.SuspendLayout();
            catalogTab.SuspendLayout();
            catalogTools.SuspendLayout();
            entitiesTab.SuspendLayout();
            outlineTab.SuspendLayout();
            outlineTools.SuspendLayout();
            assetsTab.SuspendLayout();
            settingsTab.SuspendLayout();
            settingsTools.SuspendLayout();
            propertyTabs.SuspendLayout();
            propertiesTab.SuspendLayout();
            outputsTab.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize) outputs).BeginInit();
            outputTools.SuspendLayout();
            SuspendLayout();
            //
            // menu
            //
            menu.Items.AddRange(new ToolStripItem[] { fileMenu, editMenu, levelMenu, viewMenu });
            menu.Location = new Point(0, 0);
            menu.Name = "menu";
            menu.Size = new Size(1440, 24);
            menu.TabIndex = 2;
            //
            // fileMenu
            //
            fileMenu.DropDownItems.AddRange(new ToolStripItem[] { newProjectItem, openProjectItem, recentProjectsMenu, importProjectItem, importTiledMapItem, importAsepriteItem, fileSeparator, saveProjectItem, saveProjectAsItem, buildProjectItem, runProjectItem });
            fileMenu.Name = "fileMenu";
            fileMenu.Size = new Size(37, 20);
            fileMenu.Text = "&File";
            //
            // newProjectItem
            //
            newProjectItem.Name = "newProjectItem";
            newProjectItem.ShortcutKeys =  Keys.Control | Keys.N;
            newProjectItem.Size = new Size(223, 22);
            newProjectItem.Text = "&New project...";
            //
            // openProjectItem
            //
            openProjectItem.Name = "openProjectItem";
            openProjectItem.ShortcutKeys =  Keys.Control | Keys.O;
            openProjectItem.Size = new Size(223, 22);
            openProjectItem.Text = "&Open project...";
            //
            // recentProjectsMenu
            //
            recentProjectsMenu.Name = "recentProjectsMenu";
            recentProjectsMenu.Size = new Size(223, 22);
            recentProjectsMenu.Text = "Recent projects";
            //
            // importProjectItem
            //
            importProjectItem.Name = "importProjectItem";
            importProjectItem.Size = new Size(223, 22);
            importProjectItem.Text = "&Import runtime level...";
            //
            // importTiledMapItem
            //
            importTiledMapItem.Name = "importTiledMapItem";
            importTiledMapItem.Size = new Size(223, 22);
            importTiledMapItem.Text = "Import &Tiled map...";
            //
            // importAsepriteItem
            //
            importAsepriteItem.Name = "importAsepriteItem";
            importAsepriteItem.Size = new Size(223, 22);
            importAsepriteItem.Text = "Import &Aseprite Animation...";
            //
            // fileSeparator
            //
            fileSeparator.Name = "fileSeparator";
            fileSeparator.Size = new Size(220, 6);
            //
            // saveProjectItem
            //
            saveProjectItem.Name = "saveProjectItem";
            saveProjectItem.ShortcutKeys =  Keys.Control | Keys.S;
            saveProjectItem.Size = new Size(223, 22);
            saveProjectItem.Text = "&Save";
            //
            // saveProjectAsItem
            //
            saveProjectAsItem.Name = "saveProjectAsItem";
            saveProjectAsItem.ShortcutKeys =  Keys.Control | Keys.Shift | Keys.S;
            saveProjectAsItem.Size = new Size(223, 22);
            saveProjectAsItem.Text = "Save &as...";
            //
            // buildProjectItem
            //
            buildProjectItem.Name = "buildProjectItem";
            buildProjectItem.ShortcutKeys =  Keys.Control | Keys.B;
            buildProjectItem.Size = new Size(223, 22);
            buildProjectItem.Text = "&Build runtime level...";
            //
            // runProjectItem
            //
            runProjectItem.Name = "runProjectItem";
            runProjectItem.ShortcutKeys = Keys.F5;
            runProjectItem.Size = new Size(223, 22);
            runProjectItem.Text = "Run in Sandbox (muted)";
            //
            // editMenu
            //
            editMenu.DropDownItems.AddRange(new ToolStripItem[] { undoItem, redoItem, copyItem, pasteItem, cutItem, duplicateItem, deleteItem });
            editMenu.Name = "editMenu";
            editMenu.Size = new Size(39, 20);
            editMenu.Text = "&Edit";
            //
            // undoItem
            //
            undoItem.Name = "undoItem";
            undoItem.ShortcutKeys =  Keys.Control | Keys.Z;
            undoItem.Size = new Size(199, 22);
            undoItem.Text = "&Undo";
            //
            // redoItem
            //
            redoItem.Name = "redoItem";
            redoItem.ShortcutKeys =  Keys.Control | Keys.Y;
            redoItem.Size = new Size(199, 22);
            redoItem.Text = "&Redo";
            //
            // copyItem
            //
            copyItem.Name = "copyItem";
            copyItem.ShortcutKeys =  Keys.Control | Keys.C;
            copyItem.Size = new Size(199, 22);
            copyItem.Text = "&Copy tiles";
            //
            // pasteItem
            //
            pasteItem.Name = "pasteItem";
            pasteItem.ShortcutKeys =  Keys.Control | Keys.V;
            pasteItem.Size = new Size(199, 22);
            pasteItem.Text = "&Paste tiles";
            //
            // cutItem
            //
            cutItem.Name = "cutItem";
            cutItem.ShortcutKeys =  Keys.Control | Keys.X;
            cutItem.Size = new Size(199, 22);
            cutItem.Text = "Cu&t tiles";
            //
            // duplicateItem
            //
            duplicateItem.Name = "duplicateItem";
            duplicateItem.ShortcutKeys =  Keys.Control | Keys.D;
            duplicateItem.Size = new Size(199, 22);
            duplicateItem.Text = "&Duplicate entity";
            //
            // deleteItem
            //
            deleteItem.Name = "deleteItem";
            deleteItem.ShortcutKeys = Keys.Delete;
            deleteItem.Size = new Size(199, 22);
            deleteItem.Text = "&Delete selection";
            //
            // levelMenu
            //
            levelMenu.DropDownItems.AddRange(new ToolStripItem[] { metadataItem, checkpointsItem, chooseMusicItem, resizeItem, validateItem, newTerrainItem, editTerrainItem, importTilesheetItem, addScriptItem, importDefinitionsItem, exportDefinitionsItem, editDefinitionsItem, devTilesItem });
            levelMenu.Name = "levelMenu";
            levelMenu.Size = new Size(46, 20);
            levelMenu.Text = "&Level";
            //
            // metadataItem
            //
            metadataItem.Name = "metadataItem";
            metadataItem.Size = new Size(242, 22);
            metadataItem.Text = "&Metadata / music / spawn...";
            //
            // checkpointsItem
            //
            checkpointsItem.Name = "checkpointsItem";
            checkpointsItem.Size = new Size(242, 22);
            checkpointsItem.Text = "&Checkpoints / camera bounds...";
            //
            // chooseMusicItem
            //
            chooseMusicItem.Name = "chooseMusicItem";
            chooseMusicItem.Size = new Size(242, 22);
            chooseMusicItem.Text = "Choose &music...";
            //
            // resizeItem
            //
            resizeItem.Name = "resizeItem";
            resizeItem.Size = new Size(242, 22);
            resizeItem.Text = "&Resize foreground...";
            //
            // validateItem
            //
            validateItem.Name = "validateItem";
            validateItem.ShortcutKeys = Keys.F7;
            validateItem.Size = new Size(242, 22);
            validateItem.Text = "&Validate runtime build";
            //
            // newTerrainItem
            //
            newTerrainItem.Name = "newTerrainItem";
            newTerrainItem.Size = new Size(242, 22);
            newTerrainItem.Text = "New &terrain set...";
            //
            // editTerrainItem
            //
            editTerrainItem.Name = "editTerrainItem";
            editTerrainItem.Size = new Size(242, 22);
            editTerrainItem.Text = "Edit terrain &patterns...";
            //
            // importTilesheetItem
            //
            importTilesheetItem.Name = "importTilesheetItem";
            importTilesheetItem.Size = new Size(242, 22);
            importTilesheetItem.Text = "Import &PNG tilesheet...";
            //
            // addScriptItem
            //
            addScriptItem.Name = "addScriptItem";
            addScriptItem.Size = new Size(242, 22);
            addScriptItem.Text = "Add &Lua script...";
            //
            // importDefinitionsItem
            //
            importDefinitionsItem.Name = "importDefinitionsItem";
            importDefinitionsItem.Size = new Size(242, 22);
            importDefinitionsItem.Text = "Import tile &definitions...";
            //
            // exportDefinitionsItem
            //
            exportDefinitionsItem.Name = "exportDefinitionsItem";
            exportDefinitionsItem.Size = new Size(242, 22);
            exportDefinitionsItem.Text = "Export tile definitions...";
            //
            // editDefinitionsItem
            //
            editDefinitionsItem.Name = "editDefinitionsItem";
            editDefinitionsItem.Size = new Size(242, 22);
            editDefinitionsItem.Text = "Edit tile categories / names...";
            //
            // devTilesItem
            //
            devTilesItem.Name = "devTilesItem";
            devTilesItem.Size = new Size(242, 22);
            devTilesItem.Text = "Load dev tiles (MegaManLove)";
            //
            // viewMenu
            //
            viewMenu.DropDownItems.AddRange(new ToolStripItem[] { triggerBoundsItem, entitiesItem, connectionsItem, sceneGridItem, cameraPreviewItem, pausePreviewItem, stepPreviewItem, gridItem, collisionsItem, resetPreviewItem, centerSpawnItem, documentOutlineItem });
            viewMenu.Name = "viewMenu";
            viewMenu.Size = new Size(44, 20);
            viewMenu.Text = "&View";
            //
            // triggerBoundsItem
            //
            triggerBoundsItem.Checked = true;
            triggerBoundsItem.CheckOnClick = true;
            triggerBoundsItem.CheckState = CheckState.Checked;
            triggerBoundsItem.Name = "triggerBoundsItem";
            triggerBoundsItem.Size = new Size(268, 22);
            triggerBoundsItem.Text = "Trigger bounds";
            //
            // entitiesItem
            //
            entitiesItem.Checked = true;
            entitiesItem.CheckOnClick = true;
            entitiesItem.CheckState = CheckState.Checked;
            entitiesItem.Name = "entitiesItem";
            entitiesItem.Size = new Size(268, 22);
            entitiesItem.Text = "Entities";
            //
            // connectionsItem
            //
            connectionsItem.Checked = true;
            connectionsItem.CheckOnClick = true;
            connectionsItem.CheckState = CheckState.Checked;
            connectionsItem.Name = "connectionsItem";
            connectionsItem.Size = new Size(268, 22);
            connectionsItem.Text = "Selected entity connections";
            //
            // sceneGridItem
            //
            sceneGridItem.CheckOnClick = true;
            sceneGridItem.Name = "sceneGridItem";
            sceneGridItem.Size = new Size(268, 22);
            sceneGridItem.Text = "Scene grid (256 pixels)";
            //
            // cameraPreviewItem
            //
            cameraPreviewItem.CheckOnClick = true;
            cameraPreviewItem.Name = "cameraPreviewItem";
            cameraPreviewItem.Size = new Size(268, 22);
            cameraPreviewItem.Text = "Camera preview";
            //
            // pausePreviewItem
            //
            pausePreviewItem.CheckOnClick = true;
            pausePreviewItem.Enabled = false;
            pausePreviewItem.Name = "pausePreviewItem";
            pausePreviewItem.ShortcutKeyDisplayString = "P";
            pausePreviewItem.Size = new Size(268, 22);
            pausePreviewItem.Text = "Pause preview";
            //
            // stepPreviewItem
            //
            stepPreviewItem.Enabled = false;
            stepPreviewItem.Name = "stepPreviewItem";
            stepPreviewItem.ShortcutKeyDisplayString = ".";
            stepPreviewItem.Size = new Size(268, 22);
            stepPreviewItem.Text = "Step preview one tick";
            //
            // gridItem
            //
            gridItem.Checked = true;
            gridItem.CheckOnClick = true;
            gridItem.CheckState = CheckState.Checked;
            gridItem.Name = "gridItem";
            gridItem.Size = new Size(268, 22);
            gridItem.Text = "Tile &grid";
            //
            // collisionsItem
            //
            collisionsItem.CheckOnClick = true;
            collisionsItem.Name = "collisionsItem";
            collisionsItem.Size = new Size(268, 22);
            collisionsItem.Text = "&Collision overlay";
            //
            // resetPreviewItem
            //
            resetPreviewItem.Name = "resetPreviewItem";
            resetPreviewItem.Size = new Size(268, 22);
            resetPreviewItem.Text = "Reset preview to selected checkpoint";
            //
            // centerSpawnItem
            //
            centerSpawnItem.Name = "centerSpawnItem";
            centerSpawnItem.ShortcutKeys =  Keys.Control | Keys.Home;
            centerSpawnItem.Size = new Size(268, 22);
            centerSpawnItem.Text = "Center on &spawn";
            //
            // documentOutlineItem
            //
            documentOutlineItem.Name = "documentOutlineItem";
            documentOutlineItem.ShortcutKeys = Keys.Control | Keys.Alt | Keys.T;
            documentOutlineItem.Text = "Document &Outline";
            //
            // tools
            //
            tools.Items.AddRange(new ToolStripItem[] { toolSelect, selectionTargetButton, toolPan, toolMove, toolPencil, toolErase, toolLine, toolRectangle, toolFill, toolTerrain, toolEntity, toolSpawn, toolCameraBounds, toolCheckpointSpawn, toolCheckpointCamera, toolCameraPreview, toolSeparator, zoomOut, zoomIn, cameraLabel, cameraSize });
            tools.Location = new Point(0, 24);
            tools.Name = "tools";
            tools.Size = new Size(1440, 25);
            tools.TabIndex = 1;
            //
            // toolSelect
            //
            toolSelect.Checked = true;
            toolSelect.CheckState = CheckState.Checked;
            toolSelect.Name = "toolSelect";
            toolSelect.Size = new Size(42, 22);
            toolSelect.Text = "Select";
            toolSelect.ToolTipText = "Select using the target chosen in the adjacent menu.";
            //
            // selectionTargetButton
            //
            selectionTargetButton.AccessibleName = "Selection target";
            selectionTargetButton.DisplayStyle = ToolStripItemDisplayStyle.Text;
            selectionTargetButton.DropDownItems.AddRange(new ToolStripItem[] { selectAutomaticItem, selectTilesItem, selectEntitiesItem });
            selectionTargetButton.Name = "selectionTargetButton";
            selectionTargetButton.Text = "Automatic";
            selectionTargetButton.ToolTipText = "Choose what Select can pick. Use Tiles only to select beneath entities.";
            //
            // selectAutomaticItem
            //
            selectAutomaticItem.Checked = true;
            selectAutomaticItem.CheckState = CheckState.Checked;
            selectAutomaticItem.Name = "selectAutomaticItem";
            selectAutomaticItem.Text = "Automatic";
            selectAutomaticItem.ToolTipText = "Pick visible entities first. Click again to cycle overlaps or drag empty space to select tiles.";
            //
            // selectTilesItem
            //
            selectTilesItem.Name = "selectTilesItem";
            selectTilesItem.Text = "Tiles only";
            selectTilesItem.ToolTipText = "Select tiles through sprites, triggers and resize handles.";
            //
            // selectEntitiesItem
            //
            selectEntitiesItem.Name = "selectEntitiesItem";
            selectEntitiesItem.Text = "Entities only";
            selectEntitiesItem.ToolTipText = "Pick visible entities. Clicking empty space clears the selection.";
            //
            // toolPan
            //
            toolMove.Name = "toolMove";
            toolMove.Text = "Move";
            toolMove.ToolTipText = "Move a tile selection, or hold V temporarily.";
            toolPan.Name = "toolPan";
            toolPan.Size = new Size(31, 22);
            toolPan.Text = "Pan";
            toolPan.ToolTipText = "Pan: drag the map, or hold Space temporarily.";
            //
            // toolPencil
            //
            toolPencil.Name = "toolPencil";
            toolPencil.Size = new Size(43, 22);
            toolPencil.Text = "Pencil";
            toolPencil.ToolTipText = "Pencil";
            //
            // toolErase
            //
            toolErase.Name = "toolErase";
            toolErase.Size = new Size(38, 22);
            toolErase.Text = "Erase";
            toolErase.ToolTipText = "Erase";
            //
            // toolLine
            //
            toolLine.Name = "toolLine";
            toolLine.Size = new Size(33, 22);
            toolLine.Text = "Line";
            toolLine.ToolTipText = "Line";
            //
            // toolRectangle
            //
            toolRectangle.Name = "toolRectangle";
            toolRectangle.Size = new Size(63, 22);
            toolRectangle.Text = "Rectangle";
            toolRectangle.ToolTipText = "Rectangle";
            //
            // toolFill
            //
            toolFill.Name = "toolFill";
            toolFill.Size = new Size(26, 22);
            toolFill.Text = "Fill";
            toolFill.ToolTipText = "Fill";
            //
            // toolTerrain
            //
            toolTerrain.Name = "toolTerrain";
            toolTerrain.Size = new Size(46, 22);
            toolTerrain.Text = "Terrain";
            toolTerrain.ToolTipText = "Terrain";
            //
            // toolEntity
            //
            toolEntity.Name = "toolEntity";
            toolEntity.Size = new Size(41, 22);
            toolEntity.Text = "Entity";
            toolEntity.ToolTipText = "Entity";
            //
            // toolSpawn
            //
            toolSpawn.Name = "toolSpawn";
            toolSpawn.Size = new Size(46, 22);
            toolSpawn.Text = "Spawn";
            toolSpawn.ToolTipText = "Spawn";
            //
            // toolCameraBounds
            //
            toolCameraBounds.Name = "toolCameraBounds";
            toolCameraBounds.Size = new Size(92, 22);
            toolCameraBounds.Text = "CameraBounds";
            toolCameraBounds.ToolTipText = "CameraBounds";
            //
            // toolCheckpointSpawn
            //
            toolCheckpointSpawn.Name = "toolCheckpointSpawn";
            toolCheckpointSpawn.Size = new Size(107, 22);
            toolCheckpointSpawn.Text = "CheckpointSpawn";
            toolCheckpointSpawn.ToolTipText = "CheckpointSpawn";
            //
            // toolCheckpointCamera
            //
            toolCheckpointCamera.Name = "toolCheckpointCamera";
            toolCheckpointCamera.Size = new Size(113, 22);
            toolCheckpointCamera.Text = "CheckpointCamera";
            toolCheckpointCamera.ToolTipText = "CheckpointCamera";
            //
            // toolCameraPreview
            //
            toolCameraPreview.Name = "toolCameraPreview";
            toolCameraPreview.Size = new Size(93, 22);
            toolCameraPreview.Text = "CameraPreview";
            toolCameraPreview.ToolTipText = "CameraPreview";
            //
            // toolSeparator
            //
            toolSeparator.Name = "toolSeparator";
            toolSeparator.Size = new Size(6, 25);
            //
            // zoomOut
            //
            zoomOut.Name = "zoomOut";
            zoomOut.Size = new Size(23, 22);
            zoomOut.Text = "-";
            //
            // zoomIn
            //
            zoomIn.Name = "zoomIn";
            zoomIn.Size = new Size(23, 22);
            zoomIn.Text = "+";
            //
            // cameraLabel
            //
            cameraLabel.Name = "cameraLabel";
            cameraLabel.Size = new Size(51, 22);
            cameraLabel.Text = "Camera:";
            //
            // cameraSize
            //
            cameraSize.AutoSize = false;
            cameraSize.Items.AddRange(new object[] { "256x224", "320x240", "384x224", "426x240" });
            cameraSize.Name = "cameraSize";
            cameraSize.Size = new Size(100, 23);
            cameraSize.Text = "256x224";
            cameraSize.ToolTipText = "Preview viewport width x height (64..4096). Editing only.";
            //
            // status
            //
            status.Items.AddRange(new ToolStripItem[] { position, state });
            status.Location = new Point(0, 878);
            status.Name = "status";
            status.Size = new Size(1440, 22);
            status.TabIndex = 3;
            //
            // position
            //
            position.Name = "position";
            position.Size = new Size(1425, 17);
            position.Spring = true;
            position.TextAlign = ContentAlignment.MiddleLeft;
            //
            // state
            //
            state.Name = "state";
            state.Size = new Size(0, 17);
            //
            // workspace
            //
            workspace.Dock = DockStyle.Fill;
            workspace.FixedPanel = FixedPanel.Panel2;
            workspace.Location = new Point(0, 49);
            workspace.Name = "workspace";
            //
            // workspace.Panel1
            //
            workspace.Panel1.Controls.Add(center);
            //
            // workspace.Panel2
            //
            workspace.Panel2.Controls.Add(sidebar);
            workspace.Size = new Size(1440, 829);
            workspace.SplitterDistance = 1040;
            workspace.TabIndex = 0;
            //
            // center
            //
            center.Dock = DockStyle.Fill;
            center.FixedPanel = FixedPanel.Panel1;
            center.Location = new Point(0, 0);
            center.Name = "center";
            //
            // center.Panel1
            //
            center.Panel1.Controls.Add(left);
            //
            // center.Panel2
            //
            center.Panel2.Controls.Add(editorViewSplit);
            center.Size = new Size(1040, 829);
            center.SplitterDistance = 240;
            center.TabIndex = 0;
            //
            // left
            //
            left.ColumnCount = 1;
            left.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            left.Controls.Add(layerLabel, 0, 0);
            left.Controls.Add(layers, 0, 1);
            left.Controls.Add(layerOptions, 0, 2);
            left.Controls.Add(terrainLabel, 0, 3);
            left.Controls.Add(terrains, 0, 4);
            left.Controls.Add(tilemaps, 0, 5);
            left.Controls.Add(tileCategory, 0, 6);
            left.Controls.Add(tileSearch, 0, 7);
            left.Controls.Add(tileLabel, 0, 8);
            left.Controls.Add(palette, 0, 9);
            left.Controls.Add(editTileButton, 0, 10);
            left.Dock = DockStyle.Fill;
            left.Location = new Point(0, 0);
            left.Name = "left";
            left.RowCount = 11;
            left.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            left.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            left.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            left.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            left.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            left.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            left.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            left.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            left.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            left.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            left.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            left.Size = new Size(240, 829);
            left.TabIndex = 0;
            //
            // layerLabel
            //
            layerLabel.Dock = DockStyle.Fill;
            layerLabel.Location = new Point(3, 0);
            layerLabel.Name = "layerLabel";
            layerLabel.Size = new Size(234, 26);
            layerLabel.TabIndex = 0;
            layerLabel.Text = "Layer";
            //
            // layers
            //
            layers.Dock = DockStyle.Fill;
            layers.DropDownStyle = ComboBoxStyle.DropDownList;
            layers.Location = new Point(3, 29);
            layers.Name = "layers";
            layers.Size = new Size(234, 23);
            layers.TabIndex = 1;
            //
            // layerOptions
            //
            layerOptions.Controls.Add(visible);
            layerOptions.Controls.Add(locked);
            layerOptions.Controls.Add(opacity);
            layerOptions.Dock = DockStyle.Fill;
            layerOptions.Location = new Point(3, 59);
            layerOptions.Name = "layerOptions";
            layerOptions.Size = new Size(234, 26);
            layerOptions.TabIndex = 2;
            layerOptions.WrapContents = false;
            //
            // visible
            //
            visible.Location = new Point(3, 3);
            visible.Name = "visible";
            visible.Size = new Size(65, 24);
            visible.TabIndex = 0;
            visible.Text = "Visible";
            //
            // locked
            //
            locked.Location = new Point(74, 3);
            locked.Name = "locked";
            locked.Size = new Size(54, 24);
            locked.TabIndex = 1;
            locked.Text = "Lock";
            //
            // opacity
            //
            opacity.Location = new Point(134, 3);
            opacity.Name = "opacity";
            opacity.Size = new Size(60, 23);
            opacity.TabIndex = 2;
            opacity.Value = new decimal(new int[] { 100, 0, 0, 0 });
            //
            // terrainLabel
            //
            terrainLabel.Dock = DockStyle.Fill;
            terrainLabel.Location = new Point(3, 88);
            terrainLabel.Name = "terrainLabel";
            terrainLabel.Size = new Size(234, 26);
            terrainLabel.TabIndex = 3;
            terrainLabel.Text = "Terrain set";
            //
            // terrains
            //
            terrains.Dock = DockStyle.Fill;
            terrains.DropDownStyle = ComboBoxStyle.DropDownList;
            terrains.Location = new Point(3, 117);
            terrains.Name = "terrains";
            terrains.Size = new Size(234, 23);
            terrains.TabIndex = 4;
            //
            // tilemaps
            //
            tilemaps.AccessibleName = "Tile set";
            tilemaps.Dock = DockStyle.Fill;
            tilemaps.DropDownStyle = ComboBoxStyle.DropDownList;
            tilemaps.Location = new Point(3, 145);
            tilemaps.Name = "tilemaps";
            tilemaps.Size = new Size(234, 23);
            tilemaps.TabIndex = 5;
            //
            // tileCategory
            //
            tileCategory.AccessibleName = "Tile category";
            tileCategory.Dock = DockStyle.Fill;
            tileCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            tileCategory.Location = new Point(3, 173);
            tileCategory.Name = "tileCategory";
            tileCategory.Size = new Size(234, 23);
            tileCategory.TabIndex = 6;
            //
            // tileSearch
            //
            tileSearch.Dock = DockStyle.Fill;
            tileSearch.Location = new Point(3, 201);
            tileSearch.Name = "tileSearch";
            tileSearch.PlaceholderText = "Filter tiles by name or ID...";
            tileSearch.Size = new Size(234, 23);
            tileSearch.TabIndex = 7;
            //
            // tileLabel
            //
            tileLabel.Dock = DockStyle.Fill;
            tileLabel.Location = new Point(3, 224);
            tileLabel.Name = "tileLabel";
            tileLabel.Size = new Size(234, 22);
            tileLabel.TabIndex = 8;
            tileLabel.Text = "Tiles (right-click map to pick)";
            //
            // palette
            //
            palette.AutoScroll = true;
            palette.BackColor = Color.FromArgb(  46,   48,   54);
            palette.Dock = DockStyle.Fill;
            palette.Location = new Point(3, 249);
            palette.Name = "palette";
            palette.Size = new Size(234, 549);
            palette.TabIndex = 9;
            //
            // editTileButton
            //
            editTileButton.Dock = DockStyle.Fill;
            editTileButton.Location = new Point(3, 804);
            editTileButton.Name = "editTileButton";
            editTileButton.Size = new Size(234, 22);
            editTileButton.TabIndex = 10;
            editTileButton.Text = "Browse / edit visual resources";
            //
            // viewportTabs
            //
            viewportTabs.Controls.Add(foregroundView);
            viewportTabs.Controls.Add(backgroundView);
            viewportTabs.Dock = DockStyle.Fill;
            viewportTabs.Location = new Point(0, 0);
            viewportTabs.Name = "viewportTabs";
            viewportTabs.SelectedIndex = 0;
            viewportTabs.Size = new Size(796, 829);
            viewportTabs.TabIndex = 0;
            //
            // foregroundView
            //
            foregroundView.Controls.Add(canvas);
            foregroundView.Location = new Point(4, 24);
            foregroundView.Name = "foregroundView";
            foregroundView.Size = new Size(788, 801);
            foregroundView.TabIndex = 0;
            foregroundView.Text = "Foreground";
            //
            // canvas
            //
            canvas.BackColor = Color.FromArgb(  34,   38,   44);
            canvas.Dock = DockStyle.Fill;
            canvas.Location = new Point(0, 0);
            canvas.Name = "canvas";
            canvas.Size = new Size(788, 801);
            canvas.TabIndex = 0;
            //
            // backgroundView
            //
            backgroundView.Location = new Point(4, 24);
            backgroundView.Name = "backgroundView";
            backgroundView.Size = new Size(788, 801);
            backgroundView.TabIndex = 1;
            backgroundView.Text = "Background";
            //
            // sidebar
            //
            sidebar.Dock = DockStyle.Fill;
            sidebar.Location = new Point(0, 0);
            sidebar.Name = "sidebar";
            sidebar.Orientation = Orientation.Horizontal;
            //
            // sidebar.Panel1
            //
            sidebar.Panel1.Controls.Add(tabs);
            //
            // sidebar.Panel2
            //
            sidebar.Panel2.Controls.Add(propertyTabs);
            sidebar.Size = new Size(396, 829);
            sidebar.SplitterDistance = 313;
            sidebar.TabIndex = 0;
            //
            // tabs
            //
            layerTab.Text = "Layers";
            layerTab.Name = "layerTab";
            layerTree.Dock = DockStyle.Fill;
            layerTree.CheckBoxes = true;
            layerTree.LabelEdit = true;
            layerTree.HideSelection = false;
            layerButtons.Dock = DockStyle.Bottom;
            layerButtons.Height = 65;
            addLayerButton.Text = "Add layer";
            removeLayerButton.Text = "Remove";
            layerEarlierButton.Text = "Earlier";
            layerLaterButton.Text = "Later";
            layerAboveActors.Text = "Above actors";
            layerAboveActors.AutoSize = true;
            layerButtons.Controls.Add(addLayerButton);
            layerButtons.Controls.Add(removeLayerButton);
            layerButtons.Controls.Add(layerEarlierButton);
            layerButtons.Controls.Add(layerLaterButton);
            layerButtons.Controls.Add(layerAboveActors);
            layerTab.Controls.Add(layerTree);
            layerTab.Controls.Add(layerButtons);
            tabs.Controls.Add(layerTab);
            browseResourcesItem.Text = "Visual resources (palettes, tiles, blocks, scenes)...";
            browseResourcesItem.Name = "browseResourcesItem";
            browseResourcesItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.R;
            levelMenu.DropDownItems.Add(browseResourcesItem);
            tabs.Controls.Add(catalogTab);
            tabs.Controls.Add(entitiesTab);
            tabs.Controls.Add(outlineTab);
            tabs.Controls.Add(assetsTab);
            tabs.Controls.Add(settingsTab);
            tabs.Dock = DockStyle.Fill;
            tabs.Location = new Point(0, 0);
            tabs.Multiline = true;
            tabs.Name = "tabs";
            tabs.SelectedIndex = 0;
            tabs.Size = new Size(396, 313);
            tabs.TabIndex = 0;
            //
            // catalogTab
            //
            catalogTab.Controls.Add(catalogList);
            catalogTab.Controls.Add(catalogHint);
            catalogTab.Controls.Add(catalogSearch);
            catalogTab.Controls.Add(catalogCategory);
            catalogTab.Controls.Add(catalogTools);
            catalogTab.Location = new Point(4, 24);
            catalogTab.Name = "catalogTab";
            catalogTab.Size = new Size(388, 285);
            catalogTab.TabIndex = 0;
            catalogTab.Text = "Toolbox";
            //
            // viewToolboxItem
            //
            viewToolboxItem.Name = "viewToolboxItem";
            viewToolboxItem.ShortcutKeys = Keys.Control | Keys.Alt | Keys.X;
            viewToolboxItem.Text = "Entity &toolbox";
            viewMenu.DropDownItems.Add(viewToolboxItem);
            //
            // catalogTools
            //
            catalogTools.AccessibleName = "Entity components";
            catalogTools.Dock = DockStyle.Top;
            catalogTools.GripStyle = ToolStripGripStyle.Hidden;
            catalogTools.Items.AddRange(new ToolStripItem[] { catalogPointer, catalogSeparator, catalogAll });
            catalogTools.Location = new Point(0, 0);
            catalogTools.Name = "catalogTools";
            catalogTools.Size = new Size(388, 25);
            catalogTools.TabIndex = 0;
            //
            // catalogPointer
            //
            catalogPointer.Checked = true;
            catalogPointer.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            catalogPointer.Name = "catalogPointer";
            catalogPointer.Text = "Select";
            catalogPointer.ToolTipText = "Select entities and cancel placement (Esc)";
            //
            // catalogSeparator
            //
            catalogSeparator.Name = "catalogSeparator";
            //
            // catalogAll
            //
            catalogAll.DisplayStyle = ToolStripItemDisplayStyle.Text;
            catalogAll.Name = "catalogAll";
            catalogAll.Text = "All";
            catalogAll.ToolTipText = "Show all components and clear the search";
            //
            // catalogCategory
            //
            catalogCategory.AccessibleName = "Entity category";
            catalogCategory.Dock = DockStyle.Top;
            catalogCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            catalogCategory.Location = new Point(0, 25);
            catalogCategory.Name = "catalogCategory";
            catalogCategory.Size = new Size(388, 23);
            catalogCategory.TabIndex = 1;
            //
            // catalogSearch
            //
            catalogSearch.AccessibleName = "Search entity components";
            catalogSearch.Dock = DockStyle.Top;
            catalogSearch.Location = new Point(0, 48);
            catalogSearch.Name = "catalogSearch";
            catalogSearch.PlaceholderText = "Search by class or category (Ctrl+Alt+X)";
            catalogSearch.Size = new Size(388, 23);
            catalogSearch.TabIndex = 2;
            //
            // catalogList
            //
            catalogList.AccessibleDescription = "Click a component or press Enter, then click the map to place it.";
            catalogList.AccessibleName = "Available components";
            catalogList.Dock = DockStyle.Fill;
            catalogList.DrawMode = DrawMode.OwnerDrawFixed;
            catalogList.IntegralHeight = false;
            catalogList.ItemHeight = 22;
            catalogList.Location = new Point(0, 71);
            catalogList.Name = "catalogList";
            catalogList.Size = new Size(388, 192);
            catalogList.TabIndex = 3;
            //
            // catalogHint
            //
            catalogHint.AutoEllipsis = true;
            catalogHint.Dock = DockStyle.Bottom;
            catalogHint.Location = new Point(0, 263);
            catalogHint.Name = "catalogHint";
            catalogHint.Padding = new Padding(4, 0, 4, 0);
            catalogHint.Size = new Size(388, 22);
            catalogHint.TabIndex = 4;
            catalogHint.Text = "Click a component or press Enter";
            catalogHint.TextAlign = ContentAlignment.MiddleLeft;
            catalogHint.UseMnemonic = false;
            //
            // entitiesTab
            //
            entitiesTab.Controls.Add(entityList);
            entitiesTab.Location = new Point(4, 24);
            entitiesTab.Name = "entitiesTab";
            entitiesTab.Size = new Size(388, 285);
            entitiesTab.TabIndex = 1;
            entitiesTab.Text = "Placed entities";
            //
            // entityList
            //
            entityList.ContextMenuStrip = entityRenameMenu;
            entityList.Dock = DockStyle.Fill;
            entityList.Location = new Point(0, 0);
            entityList.Name = "entityList";
            entityList.Size = new Size(388, 285);
            entityList.TabIndex = 0;
            //
            // entityRenameMenu
            //
            entityRenameMenu.Name = "entityRenameMenu";
            //
            // outlineTab
            //
            outlineTab.Controls.Add(outlineTree);
            outlineTab.Controls.Add(outlineSearch);
            outlineTab.Controls.Add(outlineTools);
            outlineTab.Location = new Point(4, 44);
            outlineTab.Name = "outlineTab";
            outlineTab.Size = new Size(388, 265);
            outlineTab.TabIndex = 5;
            outlineTab.Text = "Document Outline";
            //
            // outlineSearch
            //
            outlineSearch.AccessibleName = "Search document outline";
            outlineSearch.AccessibleDescription = "Type to filter. F3 selects the next match, Enter reveals it, and Escape clears the search.";
            outlineSearch.Dock = DockStyle.Top;
            outlineSearch.Location = new Point(0, 0);
            outlineSearch.Name = "outlineSearch";
            outlineSearch.PlaceholderText = "Find by name, class, ID or position...";
            outlineSearch.Size = new Size(388, 23);
            outlineSearch.TabIndex = 0;
            //
            // outlineImages
            //
            outlineImages.ColorDepth = ColorDepth.Depth32Bit;
            outlineImages.ImageSize = new Size(16, 16);
            outlineImages.TransparentColor = Color.Transparent;
            //
            // outlineTree
            //
            outlineTree.AccessibleName = "Map entity hierarchy";
            outlineTree.AccessibleDescription = "Select to inspect an entity. Double-click or press Enter to reveal it on the map.";
            outlineTree.ContextMenuStrip = entityRenameMenu;
            outlineTree.Dock = DockStyle.Fill;
            outlineTree.HideSelection = false;
            outlineTree.ImageList = outlineImages;
            outlineTree.Location = new Point(0, 23);
            outlineTree.Name = "outlineTree";
            outlineTree.ShowNodeToolTips = true;
            outlineTree.Size = new Size(388, 217);
            outlineTree.TabIndex = 1;
            //
            // outlineTools
            //
            outlineTools.Dock = DockStyle.Bottom;
            outlineTools.GripStyle = ToolStripGripStyle.Hidden;
            outlineTools.Items.AddRange(new ToolStripItem[] { outlineReveal, outlineExpand, outlineCollapse, outlineClear, outlineCount });
            outlineTools.Location = new Point(0, 240);
            outlineTools.Name = "outlineTools";
            outlineTools.Size = new Size(388, 25);
            outlineTools.TabIndex = 2;
            outlineTools.TabStop = true;
            outlineTools.Text = "Document outline actions";
            //
            // outlineReveal
            //
            outlineReveal.Enabled = false;
            outlineReveal.Name = "outlineReveal";
            outlineReveal.Text = "Reveal on map";
            outlineReveal.ToolTipText = "Show the selected entity on the foreground map (Enter)";
            //
            // outlineExpand
            //
            outlineExpand.DisplayStyle = ToolStripItemDisplayStyle.Image;
            outlineExpand.Enabled = false;
            outlineExpand.Name = "outlineExpand";
            outlineExpand.Text = "Expand all";
            //
            // outlineCollapse
            //
            outlineCollapse.DisplayStyle = ToolStripItemDisplayStyle.Image;
            outlineCollapse.Enabled = false;
            outlineCollapse.Name = "outlineCollapse";
            outlineCollapse.Text = "Collapse all";
            //
            // outlineClear
            //
            outlineClear.DisplayStyle = ToolStripItemDisplayStyle.Image;
            outlineClear.Enabled = false;
            outlineClear.Name = "outlineClear";
            outlineClear.Text = "Clear search";
            outlineClear.ToolTipText = "Clear search (Esc)";
            //
            // outlineCount
            //
            outlineCount.Alignment = ToolStripItemAlignment.Right;
            outlineCount.Name = "outlineCount";
            outlineCount.Text = "0 entities";
            outlineCount.ToolTipText = "All map entities are included, even when hidden. F3 and Shift+F3 cycle through search results.";
            //
            // assetsTab
            //
            assetsTab.Controls.Add(assetList);
            assetsTab.Location = new Point(4, 24);
            assetsTab.Name = "assetsTab";
            assetsTab.Size = new Size(388, 285);
            assetsTab.TabIndex = 2;
            assetsTab.Text = "Assets";
            //
            // assetList
            //
            assetList.Dock = DockStyle.Fill;
            assetList.Location = new Point(0, 0);
            assetList.Name = "assetList";
            assetList.Size = new Size(388, 285);
            assetList.TabIndex = 0;
            //
            // settingsTab
            //
            settingsTab.Controls.Add(settingsTree);
            settingsTab.Controls.Add(settingsTools);
            settingsTab.Location = new Point(4, 24);
            settingsTab.Name = "settingsTab";
            settingsTab.Size = new Size(388, 285);
            settingsTab.TabIndex = 3;
            settingsTab.Text = "Level settings";
            //
            // settingsTree
            //
            settingsTree.AccessibleName = "Level metadata and checkpoints";
            settingsTree.Dock = DockStyle.Fill;
            settingsTree.HideSelection = false;
            settingsTree.Location = new Point(0, 0);
            settingsTree.Name = "settingsTree";
            settingsTree.Size = new Size(388, 185);
            settingsTree.TabIndex = 0;
            //
            // settingsTools
            //
            settingsTools.AutoScroll = true;
            settingsTools.Controls.Add(addCheckpointButton);
            settingsTools.Controls.Add(duplicateCheckpointButton);
            settingsTools.Controls.Add(removeCheckpointButton);
            settingsTools.Controls.Add(settingsMusicButton);
            settingsTools.Controls.Add(settingsCenterButton);
            settingsTools.Controls.Add(fitLimitsButton);
            settingsTools.Controls.Add(editBoundsButton);
            settingsTools.Controls.Add(placeSpawnButton);
            settingsTools.Controls.Add(placeCameraButton);
            settingsTools.Controls.Add(addCameraLockButton);
            settingsTools.Controls.Add(addExtensionButton);
            settingsTools.Controls.Add(removeExtensionButton);
            settingsTools.Dock = DockStyle.Bottom;
            settingsTools.Location = new Point(0, 185);
            settingsTools.Name = "settingsTools";
            settingsTools.Size = new Size(388, 100);
            settingsTools.TabIndex = 1;
            //
            // addCheckpointButton
            //
            addCheckpointButton.AutoSize = true;
            addCheckpointButton.Location = new Point(3, 3);
            addCheckpointButton.Name = "addCheckpointButton";
            addCheckpointButton.Size = new Size(101, 25);
            addCheckpointButton.TabIndex = 0;
            addCheckpointButton.Text = "Add checkpoint";
            //
            // duplicateCheckpointButton
            //
            duplicateCheckpointButton.AutoSize = true;
            duplicateCheckpointButton.Location = new Point(110, 3);
            duplicateCheckpointButton.Name = "duplicateCheckpointButton";
            duplicateCheckpointButton.Size = new Size(75, 25);
            duplicateCheckpointButton.TabIndex = 1;
            duplicateCheckpointButton.Text = "Duplicate";
            //
            // removeCheckpointButton
            //
            removeCheckpointButton.AutoSize = true;
            removeCheckpointButton.Location = new Point(191, 3);
            removeCheckpointButton.Name = "removeCheckpointButton";
            removeCheckpointButton.Size = new Size(122, 25);
            removeCheckpointButton.TabIndex = 2;
            removeCheckpointButton.Text = "Remove checkpoint";
            //
            // settingsMusicButton
            //
            settingsMusicButton.AutoSize = true;
            settingsMusicButton.Location = new Point(3, 34);
            settingsMusicButton.Name = "settingsMusicButton";
            settingsMusicButton.Size = new Size(101, 25);
            settingsMusicButton.TabIndex = 3;
            settingsMusicButton.Text = "Choose music...";
            //
            // settingsCenterButton
            //
            settingsCenterButton.AutoSize = true;
            settingsCenterButton.Location = new Point(110, 34);
            settingsCenterButton.Name = "settingsCenterButton";
            settingsCenterButton.Size = new Size(75, 25);
            settingsCenterButton.TabIndex = 4;
            settingsCenterButton.Text = "Center";
            //
            // fitLimitsButton
            //
            fitLimitsButton.AutoSize = true;
            fitLimitsButton.Location = new Point(191, 34);
            fitLimitsButton.Name = "fitLimitsButton";
            fitLimitsButton.Size = new Size(75, 25);
            fitLimitsButton.TabIndex = 5;
            fitLimitsButton.Text = "Fit limits";
            //
            // editBoundsButton
            //
            editBoundsButton.AutoSize = true;
            editBoundsButton.Location = new Point(272, 34);
            editBoundsButton.Name = "editBoundsButton";
            editBoundsButton.Size = new Size(80, 25);
            editBoundsButton.TabIndex = 6;
            editBoundsButton.Text = "Edit bounds";
            //
            // placeSpawnButton
            //
            placeSpawnButton.AutoSize = true;
            placeSpawnButton.Location = new Point(3, 65);
            placeSpawnButton.Name = "placeSpawnButton";
            placeSpawnButton.Size = new Size(82, 25);
            placeSpawnButton.TabIndex = 7;
            placeSpawnButton.Text = "Place spawn";
            //
            // placeCameraButton
            //
            placeCameraButton.AutoSize = true;
            placeCameraButton.Location = new Point(91, 65);
            placeCameraButton.Name = "placeCameraButton";
            placeCameraButton.Size = new Size(87, 25);
            placeCameraButton.TabIndex = 8;
            placeCameraButton.Text = "Place camera";
            //
            // addCameraLockButton
            //
            addCameraLockButton.AutoSize = true;
            addCameraLockButton.Location = new Point(184, 65);
            addCameraLockButton.Name = "addCameraLockButton";
            addCameraLockButton.Size = new Size(106, 25);
            addCameraLockButton.TabIndex = 9;
            addCameraLockButton.Text = "Add camera lock";
            //
            // addExtensionButton
            //
            addExtensionButton.AutoSize = true;
            addExtensionButton.Location = new Point(3, 96);
            addExtensionButton.Name = "addExtensionButton";
            addExtensionButton.Size = new Size(79, 25);
            addExtensionButton.TabIndex = 10;
            addExtensionButton.Text = "+ extension";
            //
            // removeExtensionButton
            //
            removeExtensionButton.AutoSize = true;
            removeExtensionButton.Location = new Point(88, 96);
            removeExtensionButton.Name = "removeExtensionButton";
            removeExtensionButton.Size = new Size(76, 25);
            removeExtensionButton.TabIndex = 11;
            removeExtensionButton.Text = "- extension";
            //
            // propertyTabs
            //
            propertyTabs.Controls.Add(propertiesTab);
            propertyTabs.Controls.Add(outputsTab);
            propertyTabs.Dock = DockStyle.Fill;
            propertyTabs.Location = new Point(0, 0);
            propertyTabs.Name = "propertyTabs";
            propertyTabs.SelectedIndex = 0;
            propertyTabs.Size = new Size(396, 512);
            propertyTabs.TabIndex = 0;
            //
            // propertiesTab
            //
            propertiesTab.Controls.Add(inspector);
            propertiesTab.Location = new Point(4, 24);
            propertiesTab.Name = "propertiesTab";
            propertiesTab.Size = new Size(388, 484);
            propertiesTab.TabIndex = 0;
            propertiesTab.Text = "Properties";
            //
            // inspector
            //
            inspector.BackColor = SystemColors.Control;
            inspector.Dock = DockStyle.Fill;
            inspector.Location = new Point(0, 0);
            inspector.Name = "inspector";
            inspector.Size = new Size(388, 484);
            inspector.TabIndex = 0;
            //
            // outputsTab
            //
            outputsTab.Controls.Add(outputs);
            outputsTab.Controls.Add(outputTools);
            outputsTab.Location = new Point(4, 24);
            outputsTab.Name = "outputsTab";
            outputsTab.Size = new Size(388, 484);
            outputsTab.TabIndex = 1;
            outputsTab.Text = "Outputs";
            //
            // outputs
            //
            outputs.AllowUserToAddRows = false;
            outputs.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            outputs.Columns.AddRange(new DataGridViewColumn[] { outputOutputColumn, outputTargetColumn, outputInputColumn, outputParameterColumn, outputDelayColumn, outputOnceColumn, outputMaxFireCountColumn, outputOverrideParameterColumn });
            outputs.Dock = DockStyle.Fill;
            outputs.Location = new Point(0, 0);
            outputs.MultiSelect = false;
            outputs.Name = "outputs";
            outputs.RowHeadersVisible = false;
            outputs.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            outputs.Size = new Size(388, 450);
            outputs.TabIndex = 0;
            //
            // outputOutputColumn
            //
            outputOutputColumn.HeaderText = "Output";
            outputOutputColumn.Name = "outputOutputColumn";
            outputOutputColumn.Width = 70;
            //
            // outputTargetColumn
            //
            outputTargetColumn.HeaderText = "Target / GUID";
            outputTargetColumn.Name = "outputTargetColumn";
            outputTargetColumn.Width = 102;
            //
            // outputInputColumn
            //
            outputInputColumn.HeaderText = "Input";
            outputInputColumn.Name = "outputInputColumn";
            outputInputColumn.Width = 60;
            //
            // outputParameterColumn
            //
            outputParameterColumn.HeaderText = "Parameter";
            outputParameterColumn.Name = "outputParameterColumn";
            outputParameterColumn.Width = 86;
            //
            // outputDelayColumn
            //
            outputDelayColumn.HeaderText = "Delay (s)";
            outputDelayColumn.Name = "outputDelayColumn";
            outputDelayColumn.Width = 77;
            //
            // outputOnceColumn
            //
            outputOnceColumn.HeaderText = "Once";
            outputOnceColumn.Name = "outputOnceColumn";
            outputOnceColumn.Width = 41;
            //
            // outputMaxFireCountColumn
            //
            outputMaxFireCountColumn.HeaderText = "Max fires";
            outputMaxFireCountColumn.Name = "outputMaxFireCountColumn";
            outputMaxFireCountColumn.Width = 80;
            //
            // outputOverrideParameterColumn
            //
            outputOverrideParameterColumn.HeaderText = "Override";
            outputOverrideParameterColumn.Name = "outputOverrideParameterColumn";
            outputOverrideParameterColumn.Width = 58;
            //
            // outputTools
            //
            outputTools.Controls.Add(addOutputButton);
            outputTools.Controls.Add(removeOutputButton);
            outputTools.Dock = DockStyle.Bottom;
            outputTools.Location = new Point(0, 450);
            outputTools.Name = "outputTools";
            outputTools.Size = new Size(388, 34);
            outputTools.TabIndex = 1;
            //
            // addOutputButton
            //
            addOutputButton.AutoSize = true;
            addOutputButton.Location = new Point(3, 3);
            addOutputButton.Name = "addOutputButton";
            addOutputButton.Size = new Size(78, 25);
            addOutputButton.TabIndex = 0;
            addOutputButton.Text = "Add output";
            //
            // removeOutputButton
            //
            removeOutputButton.AutoSize = true;
            removeOutputButton.Location = new Point(87, 3);
            removeOutputButton.Name = "removeOutputButton";
            removeOutputButton.Size = new Size(75, 25);
            removeOutputButton.TabIndex = 1;
            removeOutputButton.Text = "Remove";
            //
            // LevelEditorForm
            //
            ((System.ComponentModel.ISupportInitialize)editorViewSplit).BeginInit();
            editorViewSplit.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)diagnosticGrid).BeginInit();
            allOutputsTab.SuspendLayout();
            allOutputsTools.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)allOutputsGrid).BeginInit();
            editorViewSplit.Dock = DockStyle.Fill;
            editorViewSplit.Orientation = Orientation.Horizontal;
            editorViewSplit.Size = new Size(796, 829);
            editorViewSplit.FixedPanel = FixedPanel.Panel2;
            editorViewSplit.SplitterDistance = 650;
            editorViewSplit.Panel2MinSize = 80;
            editorViewSplit.Name = "editorViewSplit";
            editorViewSplit.Panel1.Controls.Add(viewportTabs);
            editorViewSplit.Panel2.Controls.Add(outputTabs);
            outputTabs.Dock = DockStyle.Fill;
            outputTabs.Name = "outputTabs";
            outputTabs.Controls.Add(diagnosticTab);
            outputTabs.Controls.Add(allOutputsTab);
            outputTabs.SelectedIndex = 0;
            diagnosticTab.Text = "Output";
            diagnosticTab.Name = "diagnosticTab";
            diagnosticTab.Controls.Add(diagnosticGrid);
            diagnosticGrid.Dock = DockStyle.Fill;
            diagnosticGrid.Name = "diagnosticGrid";
            diagnosticGrid.ReadOnly = true;
            diagnosticGrid.AllowUserToAddRows = false;
            diagnosticGrid.AllowUserToDeleteRows = false;
            diagnosticGrid.RowHeadersVisible = false;
            diagnosticGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            diagnosticGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            diagnosticGrid.Columns.AddRange(new DataGridViewColumn[] { severityColumn, sourceColumn, messageColumn });
            severityColumn.HeaderText = "Severity";
            severityColumn.FillWeight = 15F;
            sourceColumn.HeaderText = "Source / entity";
            sourceColumn.FillWeight = 25F;
            messageColumn.HeaderText = "Message";
            messageColumn.FillWeight = 60F;
            ((System.ComponentModel.ISupportInitialize)diagnosticGrid).EndInit();
            //
            // allOutputsTab
            //
            allOutputsTab.Controls.Add(allOutputsGrid);
            allOutputsTab.Controls.Add(allOutputsTools);
            allOutputsTab.Name = "allOutputsTab";
            allOutputsTab.TabIndex = 1;
            allOutputsTab.Text = "All Outputs";
            allOutputsTab.UseVisualStyleBackColor = true;
            //
            // allOutputsTools
            //
            allOutputsTools.Dock = DockStyle.Top;
            allOutputsTools.GripStyle = ToolStripGripStyle.Hidden;
            allOutputsTools.Items.AddRange(new ToolStripItem[] { allOutputsFind, allOutputsSearch, allOutputsClear, allOutputsSeparator, allOutputsSource, allOutputsTarget, allOutputsEdit, allOutputsCount });
            allOutputsTools.Name = "allOutputsTools";
            allOutputsTools.TabIndex = 0;
            allOutputsTools.TabStop = true;
            allOutputsFind.Name = "allOutputsFind";
            allOutputsFind.Text = "Find";
            allOutputsSearch.Name = "allOutputsSearch";
            allOutputsSearch.AccessibleName = "Search all outputs";
            allOutputsSearch.AutoSize = false;
            allOutputsSearch.Size = new Size(205, 25);
            allOutputsSearch.ToolTipText = "Filter by source, target, class, output, input, parameter, status or ID";
            allOutputsClear.Name = "allOutputsClear";
            allOutputsClear.Text = "Clear";
            allOutputsClear.ToolTipText = "Clear the search (Esc)";
            allOutputsClear.DisplayStyle = ToolStripItemDisplayStyle.Text;
            allOutputsClear.Enabled = false;
            allOutputsSeparator.Name = "allOutputsSeparator";
            allOutputsSource.Name = "allOutputsSource";
            allOutputsSource.Text = "Source";
            allOutputsSource.ToolTipText = "Select and center the source entity";
            allOutputsSource.DisplayStyle = ToolStripItemDisplayStyle.Text;
            allOutputsSource.Enabled = false;
            allOutputsTarget.Name = "allOutputsTarget";
            allOutputsTarget.Text = "Target";
            allOutputsTarget.ToolTipText = "Select and center the target entity (Ctrl+Enter)";
            allOutputsTarget.DisplayStyle = ToolStripItemDisplayStyle.Text;
            allOutputsTarget.Enabled = false;
            allOutputsEdit.Name = "allOutputsEdit";
            allOutputsEdit.Text = "Edit output";
            allOutputsEdit.ToolTipText = "Edit this connection in the Outputs inspector (Enter)";
            allOutputsEdit.DisplayStyle = ToolStripItemDisplayStyle.Text;
            allOutputsEdit.Enabled = false;
            allOutputsCount.Name = "allOutputsCount";
            allOutputsCount.Text = "No project";
            //
            // allOutputsGrid
            //
            allOutputsGrid.AccessibleName = "All entity outputs";
            allOutputsGrid.AllowUserToAddRows = false;
            allOutputsGrid.AllowUserToDeleteRows = false;
            allOutputsGrid.AllowUserToResizeRows = false;
            allOutputsGrid.BackgroundColor = SystemColors.Window;
            allOutputsGrid.BorderStyle = BorderStyle.None;
            allOutputsGrid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            allOutputsGrid.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText;
            allOutputsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            allOutputsGrid.Columns.AddRange(new DataGridViewColumn[] { allSourceColumn, allOutputColumn, allTargetColumn, allInputColumn, allStatusColumn, allParameterColumn, allDelayColumn, allOnceColumn, allMaxColumn, allOverrideColumn });
            allOutputsGrid.Dock = DockStyle.Fill;
            allOutputsGrid.MultiSelect = false;
            allOutputsGrid.Name = "allOutputsGrid";
            allOutputsGrid.ReadOnly = true;
            allOutputsGrid.RowHeadersVisible = false;
            allOutputsGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            allOutputsGrid.TabIndex = 1;
            allOutputsGrid.VirtualMode = true;
            allSourceColumn.Name = "allSourceColumn";
            allSourceColumn.HeaderText = "Source";
            allSourceColumn.SortMode = DataGridViewColumnSortMode.Programmatic;
            allSourceColumn.Width = 180;
            allSourceColumn.ToolTipText = "Authored name or coordinates and entity class. Double-click to inspect.";
            allOutputColumn.Name = "allOutputColumn";
            allOutputColumn.HeaderText = "Output";
            allOutputColumn.SortMode = DataGridViewColumnSortMode.Programmatic;
            allOutputColumn.Width = 108;
            allTargetColumn.Name = "allTargetColumn";
            allTargetColumn.HeaderText = "Target";
            allTargetColumn.SortMode = DataGridViewColumnSortMode.Programmatic;
            allTargetColumn.Width = 127;
            allTargetColumn.ToolTipText = "Double-click to visit each matching placement.";
            allInputColumn.Name = "allInputColumn";
            allInputColumn.HeaderText = "Input";
            allInputColumn.SortMode = DataGridViewColumnSortMode.Programmatic;
            allInputColumn.Width = 104;
            allStatusColumn.Name = "allStatusColumn";
            allStatusColumn.HeaderText = "Status";
            allStatusColumn.SortMode = DataGridViewColumnSortMode.Programmatic;
            allStatusColumn.Width = 160;
            allStatusColumn.ToolTipText = "Initial source state and target matches in the project. Runtime dispatch can differ.";
            allParameterColumn.Name = "allParameterColumn";
            allParameterColumn.HeaderText = "Parameter";
            allParameterColumn.SortMode = DataGridViewColumnSortMode.Programmatic;
            allParameterColumn.Width = 120;
            allParameterColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            allParameterColumn.MinimumWidth = 120;
            allDelayColumn.Name = "allDelayColumn";
            allDelayColumn.HeaderText = "Delay (s)";
            allDelayColumn.SortMode = DataGridViewColumnSortMode.Programmatic;
            allDelayColumn.Width = 82;
            allOnceColumn.Name = "allOnceColumn";
            allOnceColumn.HeaderText = "Once";
            allOnceColumn.SortMode = DataGridViewColumnSortMode.Programmatic;
            allOnceColumn.Width = 58;
            allOnceColumn.ToolTipText = "Applies only when Max fires is blank.";
            allMaxColumn.Name = "allMaxColumn";
            allMaxColumn.HeaderText = "Max fires";
            allMaxColumn.SortMode = DataGridViewColumnSortMode.Programmatic;
            allMaxColumn.Width = 88;
            allMaxColumn.ToolTipText = "Blank uses Once. -1 means unlimited.";
            allOverrideColumn.Name = "allOverrideColumn";
            allOverrideColumn.HeaderText = "Override";
            allOverrideColumn.SortMode = DataGridViewColumnSortMode.Programmatic;
            allOverrideColumn.Width = 80;
            allOverrideColumn.ToolTipText = "Always send the parameter, even if empty.";
            ((System.ComponentModel.ISupportInitialize)allOutputsGrid).EndInit();
            allOutputsTools.ResumeLayout(false);
            allOutputsTools.PerformLayout();
            allOutputsTab.ResumeLayout(false);
            allOutputsTab.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)editorViewSplit).EndInit();
            editorViewSplit.ResumeLayout(false);
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1440, 900);
            Controls.Add(workspace);
            Controls.Add(tools);
            Controls.Add(menu);
            Controls.Add(status);
            MainMenuStrip = menu;
            MinimumSize = new Size(1000, 650);
            Name = "LevelEditorForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "XSharp Level Editor";
            menu.ResumeLayout(false);
            menu.PerformLayout();
            tools.ResumeLayout(false);
            tools.PerformLayout();
            status.ResumeLayout(false);
            status.PerformLayout();
            workspace.Panel1.ResumeLayout(false);
            workspace.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize) workspace).EndInit();
            workspace.ResumeLayout(false);
            center.Panel1.ResumeLayout(false);
            center.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize) center).EndInit();
            center.ResumeLayout(false);
            left.ResumeLayout(false);
            left.PerformLayout();
            layerOptions.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize) opacity).EndInit();
            viewportTabs.ResumeLayout(false);
            foregroundView.ResumeLayout(false);
            sidebar.Panel1.ResumeLayout(false);
            sidebar.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize) sidebar).EndInit();
            sidebar.ResumeLayout(false);
            tabs.ResumeLayout(false);
            catalogTab.ResumeLayout(false);
            catalogTab.PerformLayout();
            catalogTools.ResumeLayout(false);
            catalogTools.PerformLayout();
            entitiesTab.ResumeLayout(false);
            outlineTab.ResumeLayout(false);
            outlineTab.PerformLayout();
            outlineTools.ResumeLayout(false);
            outlineTools.PerformLayout();
            assetsTab.ResumeLayout(false);
            settingsTab.ResumeLayout(false);
            settingsTools.ResumeLayout(false);
            settingsTools.PerformLayout();
            propertyTabs.ResumeLayout(false);
            propertiesTab.ResumeLayout(false);
            outputsTab.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize) outputs).EndInit();
            outputTools.ResumeLayout(false);
            outputTools.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion
        private System.Windows.Forms.MenuStrip menu;
        private System.Windows.Forms.ToolStrip tools;
        private System.Windows.Forms.StatusStrip status;
        private System.Windows.Forms.ToolStripStatusLabel position;
        private System.Windows.Forms.ToolStripStatusLabel state;
        private System.Windows.Forms.SplitContainer workspace;
        private System.Windows.Forms.SplitContainer center;
        private System.Windows.Forms.SplitContainer sidebar;
        private System.Windows.Forms.SplitContainer editorViewSplit;
        private System.Windows.Forms.TabControl outputTabs;
        private System.Windows.Forms.TabPage allOutputsTab;
        private System.Windows.Forms.ToolStrip allOutputsTools;
        private System.Windows.Forms.ToolStripLabel allOutputsFind;
        private System.Windows.Forms.ToolStripTextBox allOutputsSearch;
        private System.Windows.Forms.ToolStripButton allOutputsClear;
        private System.Windows.Forms.ToolStripSeparator allOutputsSeparator;
        private System.Windows.Forms.ToolStripButton allOutputsSource;
        private System.Windows.Forms.ToolStripButton allOutputsTarget;
        private System.Windows.Forms.ToolStripButton allOutputsEdit;
        private System.Windows.Forms.ToolStripLabel allOutputsCount;
        private System.Windows.Forms.DataGridView allOutputsGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn allSourceColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn allOutputColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn allTargetColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn allInputColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn allStatusColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn allParameterColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn allDelayColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn allOnceColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn allMaxColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn allOverrideColumn;
        private System.Windows.Forms.TabPage diagnosticTab;
        private System.Windows.Forms.DataGridView diagnosticGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn severityColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn sourceColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn messageColumn;
        private System.Windows.Forms.TabControl viewportTabs;
        private System.Windows.Forms.TabPage foregroundView;
        private System.Windows.Forms.TabPage backgroundView;
        private System.Windows.Forms.ComboBox layers;
        private System.Windows.Forms.ComboBox terrains;
        private System.Windows.Forms.CheckBox visible;
        private System.Windows.Forms.CheckBox locked;
        private System.Windows.Forms.NumericUpDown opacity;
        private System.Windows.Forms.ComboBox tilemaps;
        private System.Windows.Forms.ComboBox tileCategory;
        private System.Windows.Forms.ToolStripMenuItem viewToolboxItem;
        private System.Windows.Forms.ToolStrip catalogTools;
        private System.Windows.Forms.ToolStripButton catalogPointer;
        private System.Windows.Forms.ToolStripSeparator catalogSeparator;
        private System.Windows.Forms.ToolStripButton catalogAll;
        private System.Windows.Forms.Label catalogHint;
        private System.Windows.Forms.ToolTip catalogTip;
        private System.Windows.Forms.ComboBox catalogCategory;
        private System.Windows.Forms.TextBox tileSearch;
        private System.Windows.Forms.ListBox catalogList;
        private System.Windows.Forms.ListBox entityList;
        private System.Windows.Forms.ListBox assetList;
        private System.Windows.Forms.TextBox catalogSearch;
        private System.Windows.Forms.PropertyGrid inspector;
        private System.Windows.Forms.DataGridView outputs;
        private TilePalettePanel palette;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage settingsTab;
        private System.Windows.Forms.TreeView settingsTree;
        private System.Windows.Forms.TableLayoutPanel left;
        private System.Windows.Forms.FlowLayoutPanel layerOptions;
        private System.Windows.Forms.Label layerLabel;
        private System.Windows.Forms.Label terrainLabel;
        private System.Windows.Forms.Label tileLabel;
        private System.Windows.Forms.Button editTileButton;
        private System.Windows.Forms.TabPage catalogTab;
        private System.Windows.Forms.TabPage entitiesTab;
        private System.Windows.Forms.TabPage outlineTab;
        private System.Windows.Forms.TextBox outlineSearch;
        private System.Windows.Forms.ImageList outlineImages;
        private System.Windows.Forms.ContextMenuStrip entityRenameMenu;
        private System.Windows.Forms.TreeView outlineTree;
        private System.Windows.Forms.ToolStrip outlineTools;
        private System.Windows.Forms.ToolStripButton outlineReveal;
        private System.Windows.Forms.ToolStripButton outlineExpand;
        private System.Windows.Forms.ToolStripButton outlineCollapse;
        private System.Windows.Forms.ToolStripButton outlineClear;
        private System.Windows.Forms.ToolStripLabel outlineCount;
        private System.Windows.Forms.TabPage assetsTab;
        private System.Windows.Forms.FlowLayoutPanel settingsTools;
        private System.Windows.Forms.TabControl propertyTabs;
        private System.Windows.Forms.TabPage propertiesTab;
        private System.Windows.Forms.TabPage layerTab;
        private System.Windows.Forms.TreeView layerTree;
        private System.Windows.Forms.FlowLayoutPanel layerButtons;
        private System.Windows.Forms.Button addLayerButton;
        private System.Windows.Forms.Button removeLayerButton;
        private System.Windows.Forms.Button layerEarlierButton;
        private System.Windows.Forms.Button layerLaterButton;
        private System.Windows.Forms.CheckBox layerAboveActors;
        private System.Windows.Forms.ToolStripMenuItem browseResourcesItem;
        private System.Windows.Forms.TabPage outputsTab;
        private System.Windows.Forms.FlowLayoutPanel outputTools;
        private System.Windows.Forms.Button addOutputButton;
        private System.Windows.Forms.Button removeOutputButton;
        private System.Windows.Forms.ToolStripComboBox cameraSize;
        private System.Windows.Forms.ToolStripLabel cameraLabel;
        private System.Windows.Forms.ToolStripButton zoomIn;
        private System.Windows.Forms.ToolStripButton zoomOut;
        private XSharp.Editor.MapCanvas canvas;
        private System.Windows.Forms.ToolStripMenuItem fileMenu;
        private System.Windows.Forms.ToolStripMenuItem editMenu;
        private System.Windows.Forms.ToolStripMenuItem levelMenu;
        private System.Windows.Forms.ToolStripMenuItem viewMenu;
        private System.Windows.Forms.ToolStripMenuItem newProjectItem;
        private System.Windows.Forms.ToolStripMenuItem openProjectItem;
        private System.Windows.Forms.ToolStripMenuItem recentProjectsMenu;
        private System.Windows.Forms.ToolStripMenuItem importProjectItem;
        private System.Windows.Forms.ToolStripMenuItem importTiledMapItem;
        private System.Windows.Forms.ToolStripMenuItem importAsepriteItem;
        private System.Windows.Forms.ToolStripSeparator fileSeparator;
        private System.Windows.Forms.ToolStripMenuItem saveProjectItem;
        private System.Windows.Forms.ToolStripMenuItem saveProjectAsItem;
        private System.Windows.Forms.ToolStripMenuItem buildProjectItem;
        private System.Windows.Forms.ToolStripMenuItem runProjectItem;
        private System.Windows.Forms.ToolStripMenuItem undoItem;
        private System.Windows.Forms.ToolStripMenuItem redoItem;
        private System.Windows.Forms.ToolStripMenuItem copyItem;
        private System.Windows.Forms.ToolStripMenuItem pasteItem;
        private System.Windows.Forms.ToolStripMenuItem cutItem;
        private System.Windows.Forms.ToolStripMenuItem duplicateItem;
        private System.Windows.Forms.ToolStripMenuItem deleteItem;
        private System.Windows.Forms.ToolStripMenuItem metadataItem;
        private System.Windows.Forms.ToolStripMenuItem checkpointsItem;
        private System.Windows.Forms.ToolStripMenuItem chooseMusicItem;
        private System.Windows.Forms.ToolStripMenuItem resizeItem;
        private System.Windows.Forms.ToolStripMenuItem validateItem;
        private System.Windows.Forms.ToolStripMenuItem newTerrainItem;
        private System.Windows.Forms.ToolStripMenuItem editTerrainItem;
        private System.Windows.Forms.ToolStripMenuItem importTilesheetItem;
        private System.Windows.Forms.ToolStripMenuItem addScriptItem;
        private System.Windows.Forms.ToolStripMenuItem importDefinitionsItem;
        private System.Windows.Forms.ToolStripMenuItem exportDefinitionsItem;
        private System.Windows.Forms.ToolStripMenuItem editDefinitionsItem;
        private System.Windows.Forms.ToolStripMenuItem devTilesItem;
        private System.Windows.Forms.ToolStripMenuItem triggerBoundsItem;
        private System.Windows.Forms.ToolStripMenuItem entitiesItem;
        private System.Windows.Forms.ToolStripMenuItem connectionsItem;
        private System.Windows.Forms.ToolStripMenuItem sceneGridItem;
        private System.Windows.Forms.ToolStripMenuItem cameraPreviewItem;
        private System.Windows.Forms.ToolStripMenuItem pausePreviewItem;
        private System.Windows.Forms.ToolStripMenuItem stepPreviewItem;
        private System.Windows.Forms.ToolStripMenuItem gridItem;
        private System.Windows.Forms.ToolStripMenuItem collisionsItem;
        private System.Windows.Forms.ToolStripMenuItem resetPreviewItem;
        private System.Windows.Forms.ToolStripMenuItem centerSpawnItem;
        private System.Windows.Forms.ToolStripMenuItem documentOutlineItem;
        private System.Windows.Forms.ToolStripButton toolSelect;
        private System.Windows.Forms.ToolStripDropDownButton selectionTargetButton;
        private System.Windows.Forms.ToolStripMenuItem selectAutomaticItem;
        private System.Windows.Forms.ToolStripMenuItem selectTilesItem;
        private System.Windows.Forms.ToolStripMenuItem selectEntitiesItem;
        private System.Windows.Forms.ToolStripButton toolPan;
        private System.Windows.Forms.ToolStripButton toolMove;
        private System.Windows.Forms.ToolStripButton toolPencil;
        private System.Windows.Forms.ToolStripButton toolErase;
        private System.Windows.Forms.ToolStripButton toolLine;
        private System.Windows.Forms.ToolStripButton toolRectangle;
        private System.Windows.Forms.ToolStripButton toolFill;
        private System.Windows.Forms.ToolStripButton toolTerrain;
        private System.Windows.Forms.ToolStripButton toolEntity;
        private System.Windows.Forms.ToolStripButton toolSpawn;
        private System.Windows.Forms.ToolStripButton toolCameraBounds;
        private System.Windows.Forms.ToolStripButton toolCheckpointSpawn;
        private System.Windows.Forms.ToolStripButton toolCheckpointCamera;
        private System.Windows.Forms.ToolStripButton toolCameraPreview;
        private System.Windows.Forms.ToolStripSeparator toolSeparator;
        private System.Windows.Forms.Button addCheckpointButton;
        private System.Windows.Forms.Button duplicateCheckpointButton;
        private System.Windows.Forms.Button removeCheckpointButton;
        private System.Windows.Forms.Button settingsMusicButton;
        private System.Windows.Forms.Button settingsCenterButton;
        private System.Windows.Forms.Button fitLimitsButton;
        private System.Windows.Forms.Button editBoundsButton;
        private System.Windows.Forms.Button placeSpawnButton;
        private System.Windows.Forms.Button placeCameraButton;
        private System.Windows.Forms.Button addCameraLockButton;
        private System.Windows.Forms.Button addExtensionButton;
        private System.Windows.Forms.Button removeExtensionButton;
        private System.Windows.Forms.DataGridViewTextBoxColumn outputOutputColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn outputTargetColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn outputInputColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn outputParameterColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn outputDelayColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn outputOnceColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn outputMaxFireCountColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn outputOverrideParameterColumn;
    }
}
