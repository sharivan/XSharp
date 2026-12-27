namespace XSharp.Editor;

public partial class LevelEditorForm
{
    private void DisposeEditorResources() { images?.Dispose(); entitySprites?.Dispose(); }
    private void Command(ToolStripItem item, Action action) => item.Click += (_, _) => Safe(action);
    private void Command(Control item, Action action) => item.Click += (_, _) => Safe(action);
    private void InitializeEditorCommands()
    {
        foreach (var item in new[] { undoItem, redoItem, copyItem, pasteItem, cutItem, duplicateItem, deleteItem })
        { item.ShortcutKeyDisplayString = new KeysConverter().ConvertToString(item.ShortcutKeys); item.ShortcutKeys = Keys.None; }
        outputs.AllowUserToDeleteRows = false;
        outputs.KeyDown += OutputKeyDown;

        InitializeLayerCommands();
        Command(selectAutomaticItem, () => ChooseSelectionTarget(SelectionTarget.Automatic));
        Command(selectTilesItem, () => ChooseSelectionTarget(SelectionTarget.Tiles));
        Command(selectEntitiesItem, () => ChooseSelectionTarget(SelectionTarget.Entities));
        Command(browseResourcesItem, BrowseResources);
        Command(editTileButton, BrowseResources);
        Command(newProjectItem, () => NewProject());
        Command(openProjectItem, () => OpenProject());
        Command(importProjectItem, () => ImportProject());
        Command(importTiledMapItem, ImportTiledMap);
        Command(saveProjectItem, () => SaveProject(false));
        Command(saveProjectAsItem, () => SaveProject(true));
        Command(buildProjectItem, () => BuildProject());
        Command(runProjectItem, () => RunProject());
        Command(importAsepriteItem, ImportAseprite);
        Command(undoItem, () => document?.Undo());
        Command(redoItem, () => document?.Redo());
        Command(copyItem, () => canvas.Copy());
        Command(pasteItem, () => canvas.Paste());
        Command(cutItem, canvas.Cut);
        Command(duplicateItem, () => DuplicateEntity());
        Command(deleteItem, () => DeleteSelection());
        Command(metadataItem, () => EditMetadata());
        Command(checkpointsItem, () => EditCheckpoints());
        Command(chooseMusicItem, () => ChooseMusic());
        Command(resizeItem, () => ResizeMap());
        Command(validateItem, () => ValidateProject());
        Command(newTerrainItem, () => NewTerrain());
        Command(editTerrainItem, () => EditTerrain());
        Command(importTilesheetItem, () => ImportTilesheet());
        Command(addScriptItem, () => AddScript());
        Command(importDefinitionsItem, () => ImportTileDefinitions());
        Command(exportDefinitionsItem, () => ExportTileDefinitions());
        Command(editDefinitionsItem, () => EditTileDefinitions());
        Command(devTilesItem, () => LoadDevTiles());
        Command(resetPreviewItem, () => canvas.ResetPreview());
        Command(centerSpawnItem, () => CenterOnSpawn());
        Command(addCheckpointButton, () => AddCheckpoint(false));
        Command(duplicateCheckpointButton, () => AddCheckpoint(true));
        Command(removeCheckpointButton, () => RemoveCheckpoint());
        Command(settingsMusicButton, () => ChooseMusic());
        Command(settingsCenterButton, () => CenterOnSettings());
        Command(fitLimitsButton, () => canvas.FitCameraRegion());
        Command(editBoundsButton, () => SettingsTool(MapTool.CameraBounds));
        Command(placeSpawnButton, () => SettingsTool(MapTool.CheckpointSpawn));
        Command(placeCameraButton, () => SettingsTool(MapTool.CheckpointCamera));
        Command(addCameraLockButton, () => AddCameraLock());
        Command(addExtensionButton, () => AddCameraExtension(false));
        Command(removeExtensionButton, () => AddCameraExtension(true));
        Command(addOutputButton, () => AddOutput());
        Command(removeOutputButton, () => RemoveOutput());
        triggerBoundsItem.CheckedChanged += (_, _) => { canvas.TriggerBounds = triggerBoundsItem.Checked; canvas.Invalidate(); };
        entitiesItem.CheckedChanged += (_, _) => { canvas.ShowEntities = entitiesItem.Checked; canvas.Invalidate(); };
        connectionsItem.CheckedChanged += (_, _) => { canvas.ShowConnections = connectionsItem.Checked; canvas.Invalidate(); };
        sceneGridItem.CheckedChanged += (_, _) => { canvas.SceneGrid = sceneGridItem.Checked; canvas.Invalidate(); };
        cameraPreviewItem.CheckedChanged += (_, _) =>
        {
            bool active = cameraPreviewItem.Checked;
            canvas.PreviewCamera = active;
            pausePreviewItem.Enabled = stepPreviewItem.Enabled = active;
            if (!active) pausePreviewItem.Checked = false;
            images?.SelectResources(active ? canvas.Preview.Resources : null);
            palette.Invalidate();
            canvas.Invalidate();
            ShowPlaybackStatus();
        };
        pausePreviewItem.CheckedChanged += (_, _) =>
        {
            canvas.PreviewPaused = pausePreviewItem.Checked;
            ShowPlaybackStatus();
        };
        Command(stepPreviewItem, StepPreview);
        gridItem.CheckedChanged += (_, _) => { canvas.Grid = gridItem.Checked; canvas.Invalidate(); };
        collisionsItem.CheckedChanged += (_, _) => { canvas.Collisions = collisionsItem.Checked; canvas.Invalidate(); };
        foreach (var button in tools.Items.OfType<ToolStripButton>().Where(b => b.Name.StartsWith("tool", StringComparison.Ordinal)))
        { button.Tag = Enum.Parse<MapTool>(button.Name[4..]); button.Click += ToolClick; }
        zoomOut.Click += (_, _) => canvas.ZoomAt(new(canvas.Width / 2, canvas.Height / 2), 0.8f);
        zoomIn.Click += (_, _) => canvas.ZoomAt(new(canvas.Width / 2, canvas.Height / 2), 1.25f);
        cameraSize.SelectedIndexChanged += (_, _) => SetPreviewCameraSize();
        cameraSize.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { SetPreviewCameraSize(); e.SuppressKeyPress = true; } };
        layers.SelectedIndexChanged += LayerChanged;
        visible.CheckedChanged += LayerOptionsChanged; locked.CheckedChanged += LayerOptionsChanged; opacity.ValueChanged += LayerOptionsChanged;
        terrains.SelectedIndexChanged += (_, _) => canvas.Terrain = terrains.SelectedItem is TerrainChoice choice ? choice.Id : null;
        tilemaps.SelectedIndexChanged += TilemapChanged; tileCategory.SelectedIndexChanged += (_, _) => FilterTiles(); tileSearch.TextChanged += (_, _) => FilterTiles();
        palette.Render = PalettePaint; palette.MouseDown += PaletteMouseDown;
        viewportTabs.SelectedIndexChanged += (_, _) => ViewportChanged();
        InitializeToolbox();
        entityList.SelectedIndexChanged += EntityListChanged; entityList.DoubleClick += (_, _) => CenterOnSelection(); assetList.DoubleClick += (_, _) => EditAsset();
        settingsTree.AfterSelect += SettingsSelected;
        tabs.SelectedIndexChanged += (_, _) => { if (document != null) { SyncSettingsCanvas(); RefreshSelection(); canvas.Invalidate(); } };
        inspector.PropertyValueChanged += (_, _) => RefreshSelection();
        for (int i = 0; i < 4; i++) outputs.Columns[i].CellTemplate = new InputChoiceCell();
        outputs.CellEndEdit += OutputEdited; outputs.EditingControlShowing += OutputEditingControl;
        outputs.DataError += (_, e) => { state.Text = e.Exception?.Message ?? "Invalid output value"; e.ThrowException = false; };
        outputMaxFireCountColumn.ToolTipText = "Blank = use Once; -1 = unlimited; positive = maximum firings per source entity.";
        outputOverrideParameterColumn.ToolTipText = "Checked: always send the parameter, even if empty.";
        InitializeAllOutputs();
        diagnosticGrid.CellDoubleClick += DiagnosticSelected;
        FormClosing += EditorClosing;
    }
    private void StepPreview()
    {
        if (!canvas.PreviewCamera) return;
        pausePreviewItem.Checked = true;
        canvas.StepPreview();
        ShowPlaybackStatus();
    }

    private void ShowPlaybackStatus()
    {
        state.Text = !canvas.PreviewCamera ? "Camera preview off." : canvas.PreviewPaused
            ? $"Preview paused at tick {canvas.PreviewTick} ({canvas.PreviewTick * XSharp.Engine.Consts.TICK:F3} s). Press P to play."
            : "Camera preview playing. With the canvas focused, press P to pause or period to advance one tick.";
    }

    private void SetPreviewCameraSize() => Safe(() =>
    {
        string[] parts = cameraSize.Text.Split('x', 'X');
        if (parts.Length != 2 || !int.TryParse(parts[0], out int width) || !int.TryParse(parts[1], out int height))
            throw new InvalidDataException("Use width x height, for example 384x224.");
        canvas.Preview.Resize(width, height); canvas.ResetPreview();
    });
}
