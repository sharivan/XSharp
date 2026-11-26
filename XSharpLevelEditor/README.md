# XSharp Level Editor

The Windows editor creates JSON source projects (`.xproject`) with separate
referenced assets and compiles them into engine packages (`.xlevel`). Editing
does not start the game renderer or audio backend.

From the repository root, with the .NET 9 SDK installed:

```powershell
dotnet build XSharp.LevelSandbox
dotnet run --project XSharpLevelEditor -- Examples/ChillPenguin/SnowTraining.xproject
```

Use **File > New project** to start a playable map, or **File > Import runtime
level** to edit an existing engine package. The two Chill Penguin examples are
available under `Examples/ChillPenguin`.

- Paint with Pencil, Line, Rectangle, Fill or Terrain. Right-click picks a tile;
  the wheel zooms and middle drag pans. Ctrl+Z/Y undo and redo document edits.
- Choose tile and entity categories above their searchable palettes. Double-click
  a tile to edit indexed pixels, palette colors, quadrants and collision.
- **Level > New terrain set** and **Edit terrain patterns** define the sixteen
  edge-neighbor patterns. Terrain painting updates adjacent cells automatically.
- **Level > Load dev tiles (MegaManLove)** imports the bundled development
  library, source image and notices. Switching a populated layer's tilemap asks
  before clearing it; that operation is undoable.
- Select a catalog entity, choose the Entity tool and click the map. Select the
  placed entity to edit Properties and Outputs. The Input column is an editable
  dropdown: suggestions do not prevent custom input names.
- Ctrl+S saves source and external assets. Ctrl+B builds a runtime package.
  F5 builds and starts a separate **muted** LevelSandbox process.
- **Level > Metadata / music / spawn** opens visual settings in the right-hand
  tree and Properties panel. Expand points/music to edit individual fields.
  Select a checkpoint to add, duplicate, remove or place its spawn/camera point.
  **Edit bounds** enables eight resize handles; drag inside to move, outside to
  draw a replacement. **Fit limits** frames the region. Ctrl uses one-pixel
  precision and Esc cancels the current drag. All changes support undo/redo.

The runtime diagnoses and isolates a broken output connection once instead of
stopping the game or flooding its console. Structural project errors are still
reported when validating/building.

The authoring/compiler API is in `XSharp.LevelEditing`; extraction and batch
compilation are available through [ROMExporter](../ROMExporter/README.md).
See the [workflow and current boundaries](../docs/level-editor.md),
[tile-library format](../docs/tile-definitions.md), and
[validation record](../docs/level-editor-validation.json).

For an automated STA interface smoke test:

```powershell
dotnet build XSharpLevelEditor
& ./XSharpLevelEditor/bin/Debug/net9.0-windows7.0/XSharpLevelEditor.exe --self-test
Get-Content "$env:TEMP/xsharp-editor-smoke.log"
```
