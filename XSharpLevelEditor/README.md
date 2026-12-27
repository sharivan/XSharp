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

Use **File > Import Tiled map...** to open an orthogonal `.tmj`, `.json` or
`.tmx` map as a new source project. Choose X1, X2 or X3 and an unused
`.xproject` name. The editor keeps your Tiled files intact and refuses to
replace an existing project or its `.assets` folder. Review conversion warnings
in **Output**. Reopen the resulting project from **File > Recent projects**.
See [Tiled map import](../docs/levels/tiled-map-import.md) for supported
tilesets, layer mapping and object properties.

- Paint with Pencil, Line, Rectangle, Fill or Terrain. Right-click picks a tile;
  the wheel zooms and middle drag pans. Ctrl+Z/Y undo and redo document edits.
- Use the menu beside **Select** to choose a target. **Automatic** picks visible
  entities first. **Tiles only** lets you start on a sprite, trigger or resize
  handle. Click for one cell or drag a rectangle on the active layer. Drag
  inside to move it, or Shift+drag to start a new rectangle. Esc cancels the
  drag or clears the selection. **Entities only** leaves tiles untouched when
  clicking or dragging in empty space.
- With the map focused, Ctrl+C copies tiles and Ctrl+X cuts them. Ctrl+V pastes
  at the pointer and activates **Move**. Drag the pasted area to adjust its
  position and restore the tiles it covered. Hold V for temporary Move.
- Choose tile and entity categories above their searchable palettes. Double-click
  a tile to edit indexed pixels, palette colors, quadrants and collision.
- **Level > New terrain set** and **Edit terrain patterns** define the sixteen
  edge-neighbor patterns. Terrain painting updates adjacent cells automatically.
- **Level > Load dev tiles (MegaManLove)** imports the bundled development
  library, source image and notices. Switching a populated layer's tilemap asks
  before clearing it; that operation is undoable.
- Open **Toolbox** from **View > Entity toolbox** (Ctrl+Alt+X). Click **Engine**,
  **X1**, **X2** or **X3** to filter the list, or open the arrow on each button
  to pick a component by category. The category box narrows a search. Words
  can match both a group and a class, for example `x1 ride armor`. **All**
  clears both filters.
- Click a component once or press Enter on a search result, then click the
  map to place it. The editor switches to Foreground when needed and returns
  to Select after placement. Esc or the toolbox pointer cancels placement.
  The main **Entity** tool reuses the highlighted class.
- Select a placed entity to edit Properties and Outputs. The Input column
  offers suggestions and accepts custom input names.
- **All Outputs** beside the diagnostics below the map lists every authored
  connection, including unnamed or disabled sources and incomplete rows.
  Search by name, class, selector, parameter, status or ID. Click a column
  header to sort ascending, descending or back into project order.
  Double-click **Source** or **Target** to center the entity. Repeat **Next
  target** to visit each match. **Edit output** or Enter opens the selected
  connection in the Outputs inspector. Ctrl+F focuses search and Ctrl+Enter
  visits a target. The status reports initial source flags and static target
  matches. Dynamic selectors and forwarded replies resolve at runtime.
- Ctrl+S saves source and external assets. Ctrl+B builds a runtime package.
  F5 builds and starts a separate **muted** LevelSandbox process.
- **Level > Metadata / music / spawn** opens visual settings in the right-hand
  tree and Properties panel. Expand points/music to edit individual fields.
  Select a checkpoint to add, duplicate, remove or place its spawn/camera point.
  **Edit bounds** enables eight resize handles; drag inside to move, outside to
  draw a replacement. **Fit limits** frames the region. Ctrl uses one-pixel
  precision and Esc cancels the current drag. All changes support undo/redo.

**View > Document Outline** (Ctrl+Alt+T) lists every placed entity, including
hidden and disabled ones. Search by name, class, position or GUID. Matching
rows keep their ancestors for context. F3 and Shift+F3 cycle through matches,
Esc clears the search and Ctrl+F returns to the search box from the tree.
Selecting a row updates the map and inspector. A map pick reveals the matching
row, clearing the filter if necessary. Double-click a row or press Enter to
show entities, switch to the foreground and center the selection.

The tree follows authored `Parent` / `parentname` references. When more than
one placement matches, it shows the first in map order and flags the ambiguity.
Missing, invalid, runtime-only or cyclic links are labeled at the root. Browsing
leaves the stored references unchanged.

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

Use **File > Import Aseprite Animation...** to preview animation tags and
convert a sprite or JSON export to an engine manifest and PNG. The
[Aseprite import guide](../docs/development/aseprite-import.md) covers project
attachments, runtime loading and the noninteractive `--import-aseprite` command.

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
