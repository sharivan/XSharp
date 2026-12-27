# XSharp Level Editor

The Windows editor creates JSON source projects (`.xproject`) with separate
referenced assets and compiles them into engine packages (`.xlevel`). Editing
does not start the game renderer. Audio output is opened only when Preview is
requested in the music picker.

[Build and test a room](../docs/levels/editor-guide.md) walks through a timer,
a console message and a muted playtest. It also covers overlapping entities,
the document outline and animation preview controls.

## Start the editor

On Windows with the .NET 9 SDK, run these commands from the repository root.

```powershell
dotnet build XSharp.LevelSandbox
dotnet run --project XSharpLevelEditor
```

Use **File > New project...** (**Ctrl+N**) to start a playable map or
**File > Import runtime level...** to edit an existing engine package.
Use **Ctrl+O** to open an existing source project, such as
`Examples/ChillPenguin/SnowTraining.xproject`. **Ctrl+Shift+S** saves a
separate copy with its assets.

Use **File > Import Tiled map...** to open an orthogonal `.tmj`, `.json` or
`.tmx` map as a new source project. Choose X1, X2 or X3 and an unused
`.xproject` name. The editor keeps your Tiled files intact and refuses to
replace an existing project or its `.assets` folder. Review conversion warnings
in **Output**. Reopen the resulting project from **File > Recent projects**.
See [Tiled map import](../docs/levels/tiled-map-import.md) for supported
tilesets, layer mapping and object properties.

## Edit a map

- Paint with Pencil, Line, Rectangle, Fill or Terrain. Right-click picks a tile.
  The wheel zooms and middle-button drag pans. With the map focused, hold
  Space for temporary Pan. Ctrl+Z and Ctrl+Y undo and redo document edits.
- Use the menu beside **Select** to choose a target. **Automatic** picks visible
  entities first. **Tiles only** lets you start on a sprite, trigger or resize
  handle. Click for one cell or drag a rectangle on the active layer. Drag
  inside to move it, or Shift+drag to start a new rectangle. Esc cancels the
  drag or clears the selection. **Entities only** leaves tiles untouched when
  clicking or dragging in empty space.
- When several entities overlap, the status bar shows the current selection
  mode and stack position. Click again or use **PgDn** for the next entity
  and **PgUp** for the previous one. The keys work while the map has focus.
  Hiding trigger bounds leaves the point icons available.
- A locked tile layer allows selection and copying. To select tiles, the active
  layer must be visible with nonzero opacity and at least one priority plane
  shown.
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
  Double-click **Source** or a resolved **Target** to center the entity.
  Repeat **Next target** to visit every match. From the grid, Enter opens
  the selected connection in the Outputs inspector, Ctrl+F focuses search
  and Ctrl+Enter visits a target. Status describes initial source flags
  and static matches. Selectors such as `!activator` and forwarded replies
  resolve at runtime.
- Ctrl+S saves the source and external assets. F7 validates the runtime build.
  Ctrl+B writes a runtime package. F5 builds a temporary package and starts
  a separate **muted** LevelSandbox process.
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

In **Document Outline** or **Placed entities**, right-click a row and choose
**Rename and update references...** or press F2. Review the list of exact
output targets, entity-valued input parameters, parent links and other known
entity references. Camera group member lists keep their order and spacing.
A single Undo restores the original names and spelling.
Cancel leaves the project unchanged. Editing `targetname` directly in Properties
still changes only that placement.

The preview blocks ambiguous names, names that would capture another selector
and changes to wildcard membership. GUIDs, procedural selectors, wildcard
expressions, scripts and free text stay intact. Review any matching text
parameters flagged by the preview separately. Inherited values get local
overrides, so other placements keep their shared defaults.

The runtime reports a broken output connection once and isolates it so
other connections can continue. Validation and builds still report structural
project errors.

## Choose music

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

## Choose entity audio

Entity audio properties use the music picker. Place or select `ambient_generic`,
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

## Import a sprite animation

Use **File > Import Aseprite Animation...** to preview animation tags and
convert a sprite or JSON export to an engine manifest and PNG. The
[Aseprite import guide](../docs/development/aseprite-import.md) covers project
attachments, runtime loading and the noninteractive `--import-aseprite` command.

## Test the editor

The authoring/compiler API is in `XSharp.LevelEditing`; extraction and batch
compilation are available through [ROMExporter](../ROMExporter/README.md).
See the [workflow and current boundaries](../docs/level-editor.md),
[tile-library format](../docs/tile-definitions.md), and
[validation record](../docs/level-editor-validation.json).

Run the interface smoke test from the repository root. The DLL command waits
for the editor to finish writing its report.

```powershell
dotnet build XSharpLevelEditor
if ($LASTEXITCODE -ne 0) { throw 'Editor build failed' }
$editor = '.\XSharpLevelEditor\bin\Debug\net9.0-windows7.0\XSharpLevelEditor.dll'
dotnet $editor --self-test
$result = $LASTEXITCODE
Get-Content -LiteralPath "$env:TEMP\xsharp-editor-smoke.log"
if ($result -ne 0) { throw 'Editor smoke test failed' }
```

The full smoke includes the Tiled and Aseprite dialogs, entity selection,
the outline and output editing. For a focused check, run one command below
in the same PowerShell session. The Sandbox check requires the Sandbox build.

| Command | Coverage | Report in `%TEMP%` |
| --- | --- | --- |
| `dotnet $editor --self-test-aseprite` | Preview, attachment and command-line conversion | `xsharp-editor-aseprite-smoke.log` |
| `dotnet $editor --self-test-rendering` | Viewport painting, icons and connections | `xsharp-editor-rendering.log` |
| `dotnet $editor --self-test-sandbox` | Build and launch a muted Sandbox for 120 frames | `xsharp-editor-sandbox.log` |

`--self-test-music` checks picker bindings and real WAV/MP3/FLAC decoding without
opening a sound device. Add `--device` to also run all three formats through the
physical output at zero preview volume. Its report is
`$env:TEMP/xsharp-editor-music-smoke.log`.
