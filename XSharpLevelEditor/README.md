# XSharp Level Editor

The Windows editor creates JSON source projects (`.xproject`) with separate
referenced assets and compiles them into engine packages (`.xlevel`). Editing
does not start the game renderer. Audio output is opened only when Preview is
requested in the music picker.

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

Use **Level > Choose music...**, the **Choose music...** settings button, or the
ellipsis on `music > file` to open the searchable audio library. Filter by
Music/Effects/Other audio or folder, select a row and click **Preview** to listen.
Preview volume is independent of game volume; Stop, changing selection and
closing the picker release playback. **Manifest loop** repeats a native loop
when available. Double-clicking a row also previews it; it does not apply it.
**Use selected** stores the relative path as one undoable change. Choosing the
current track preserves its existing timings; choosing another resets explicit
timings so the runtime can use its audio manifest. No files are copied or decoded
while merely browsing. The library is discovered under the checkout's
`XSharp/Assets/Sounds`, or `Assets/Sounds` beside the editor/project outside a checkout.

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

`--self-test-music` checks picker bindings and real WAV/MP3/FLAC decoding without
opening a sound device. Add `--device` to also run all three formats through the
physical output at zero preview volume. Its report is
`$env:TEMP/xsharp-editor-music-smoke.log`.

Entity audio properties use this same picker. Place/select `ambient_generic`,
then click the ellipsis on **Properties > file**. All audio categories are
available, including effects; Preview and Stop work exactly as for level music.
Use selected changes only the emitter and supports undo/redo. Switching its
file assigns a matching cache name and clears the previous track's explicit
timings, while preserving channel, startSilent, targetname and outputs.
Reselecting its current file preserves existing settings.

Custom entities can mark a writable string path with
`[XSharp.Engine.Entities.AudioAsset]` alongside `[Property]` to opt into the same
editor. The attribute is an authoring hint: the entity's asset precache and
playback implementation remain responsible for using that path. Cached sound
names and unrelated strings are not treated as file paths automatically.
