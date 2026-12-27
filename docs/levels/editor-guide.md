# Build and test a room in XSharp

Make a timer print **Room ready** once in the Sandbox. On Windows, follow
the [startup instructions](../../XSharpLevelEditor/README.md#start-the-editor).
Choose **File > New project...** (**Ctrl+N**) and save `Room.xproject`.
The starter room includes ground, a spawn and a checkpoint. Keep `Room.assets`
beside the project.

If a project file changes on disk while you edit, a save can stop to protect
the other version. Choose **File > Save as...** and a new project name to keep
your edits. Before reopening the original, compare the two versions. If the
editor reports a backup path, keep that file until you finish the comparison.

## Wire the timer

1. Open **View > Entity toolbox** (**Ctrl+Alt+X**). Type `logic_timer`,
   press **Enter**, then click near the green spawn marker. Placement uses
   **Foreground** and returns to **Select** after one click. Press **Esc**
   on the map to cancel before placing.
2. In **Properties**, set **Identity > targetname** to `room_clock` and
   **RefireTime** to `1` (one second). Leave **UpDown** and **StartDisabled** off.
3. Open the toolbox again. Search for `point_console`, click its row once,
   then click elsewhere on the map. Set **targetname** to `room_log`.
4. Select the clock icon. In the right-hand **Outputs** tab click **Add output**.
   Replace the initial `!self` and `Kill` values. Enter this row and leave the
   cell to commit it.

| Output | Target / GUID | Input | Parameter | Delay (s) | Once | Max fires | Override |
| --- | --- | --- | --- | --- | --- | --- | --- |
| `OnTimer` | `room_log*` | `Log` | `Room ready` | `0` | Checked | Blank | Unchecked |

The asterisk matches names beginning with `room_log`. **Input** suggests
actions for the target and accepts typed names. Blank **Max fires** uses
**Once**. A positive count limits firings and `-1` allows unlimited firings.
A blank **Parameter** forwards the output value unless **Override** is checked.

## Trace the connection

In **All Outputs** below the map, click the grid and press **Ctrl+F**.
Search for `room_clock OnTimer` and press **Enter** to return to the grid.
Expect **1 match**. Double-click **Source** or **Target** to center it.
If the arrow is missing, check **View > Selected entity connections**.

Try a second destination. Click the console marker, move the pointer to a
free spot and press **Ctrl+D**. The copy keeps its name. **Next target (2)**
or **Ctrl+Enter** in the grid now visits each console in turn. Choose
**Edit > Undo** to remove the copy before testing.

- **Enter** or **F2** on a grid row opens that connection in **Outputs**.
  In that inspector, leave cell editing mode before pressing **Delete** to
  remove the row.
- The overview includes disabled sources and incomplete rows. For **No match**,
  check the name or ID. **Runtime** covers selectors such as `!activator` and
  forwarded replies. Playtest to verify delivery.

## Run the room

1. Press **Ctrl+S** to save and **F7** to validate. Check **Output** for
   diagnostics. Double-click an entity diagnostic to locate its source.
2. **F5** builds a temporary level and launches a separate muted Sandbox.
   Once gameplay starts, wait a few seconds. Press the **grave/backtick**
   key to open the [Sandbox console](../developer-console.md). Look for one
   `Room ready` message. **Esc** closes the console.
3. **Ctrl+B** builds a reusable `.xlevel` package. **Ctrl+O** reopens the
   editable `.xproject`. **Ctrl+Shift+S** saves a copy with its assets.

## Find and move entities

**View > Document Outline** (**Ctrl+Alt+T**) includes hidden and disabled
placements. Search by name, class, position or GUID. Cycle with **F3** and
**Shift+F3**. **Esc** clears the search. Select a row to inspect it, then
press **Enter** or double-click it to reveal the entity on the map.

To try a hierarchy, set the console's **Parent** to `room_clock`.
Search for `room_log` to see its parent in context. The tree shows startup
links from `Parent` or `parentname`. It flags ambiguous names and uses the
first match in map order. Missing, cyclic and runtime-only links appear at
the root.

Logical entities use editor icons. Actors with artwork show sprite previews.
**View > Trigger bounds** shows activation areas and directional splitter
lines. Click the same spot repeatedly without dragging to cycle overlaps.
Use **Shift+click** to select several entities, including stacked ones. Drag any
selected entity to move them together. **Ctrl+D** copies the group at the pointer
and **Delete** removes it. **Ctrl+Z** undoes the operation in one step.
Drag a marker in eight-pixel steps or hold **Ctrl** for single pixels.
Orange handles resize configurable hitboxes. Expand **Editable hitbox** in
**Properties** for numeric bounds. Bold values flag overrides that differ
from the available defaults.

## Edit the floor and camera

Choose the active **Layer** and use the menu beside **Select**.

| Target | What a click or drag selects |
| --- | --- |
| **Automatic** | Visible entities first, then tiles in empty space. |
| **Tiles only** | Tiles even under sprites, triggers and resize handles. |
| **Entities only** | Entities. Clicking empty space deselects. |

Placing an entity or revealing one from the outline or **All Outputs** clears
the tile selection and switches **Tiles only** back to **Automatic**.

With the map focused, drag a rectangle. **Ctrl+C** copies, **Ctrl+X** cuts
and **Ctrl+V** pastes at the pointer. Drag the paste to reposition it.
**Shift+drag** starts a new rectangle. Hold **V** to move tiles or **Space**
to pan. **Esc** cancels a drag. **Ctrl+Z** and **Ctrl+Y** undo and redo.

**Ctrl+Shift+R** opens the visual resource browser. **View > Collision overlay**
highlights cells with collision on the active grid. Use the mouse wheel to zoom.

**Ctrl+Home** centers the spawn. Choose **CameraPreview** and drag a virtual
target across the foreground. The solid gold frame shows the viewport.
**View > Reset preview to selected checkpoint** starts over.

## Import your own files

**File > Import Tiled map...** creates a new project from an orthogonal
`.tmj`, `.json` or `.tmx` map. Choose the **Target game** and an unused
**New project** path. Its sibling `.assets` folder must also be unused.
Keep tilesets and PNGs in the map folder or its subfolders. You can mix
atlas tilesets and collections of individual images on the same map.
Collections can have gaps in their tile IDs. Only `ForegroundLayout`
supplies gameplay collision. Place `spawn` or `logic_timer` as objects.
Check **Output** for skipped layers and objects retained only as metadata.
See [Tiled import limits](tiled-map-import.md).

**File > Import Aseprite Animation...** accepts `.ase`, `.aseprite` or a
JSON timeline with a PNG. Convert tilemap layers to image layers first.
Use **PNG override** if the JSON sheet is elsewhere. Choose **Preview**,
select a **Tag** and try **Previous** and **Next** with **Show pivot** enabled.

Under **Save as**, choose a fresh `.xanim` name. With a project open, check
**Add both files to ... as project assets** to attach the manifest and PNG.
To put the animation on the map, also check **Place sprite** and choose
**Import**. The editor selects a new `prop_sprite` near the center of the
visible foreground. In **Properties > Animation**, check **AnimationAsset**
and **AnimationTag**. The sprite uses the selected preview tag, or the first
tag when the preview is absent or the selected tag is no longer available.

Turn on **View > Camera preview** to see it animate. To add another sprite
with the same sheet, press **Ctrl+Alt+X**, search for `prop_sprite`, press
**Enter**, click the foreground and choose the asset and tag in **Properties**.
Save with **Ctrl+S**. One undo of the import removes both references and the
optional sprite, leaving the exported files on disk. See the
[Aseprite import guide](../development/aseprite-import.md) for batch conversion
and custom sprite code.

### Check animated foreground tiles

For [Tiled animations](tiled-map-import.md#animating-foreground-tiles),
paint a changing tile on `ForegroundLayout`. Use tile widths, heights and
combined layer offsets divisible by 16 pixels. After import, look for
`env_map_animation` in the outline. If you repaint a controlled cell, keep
its first map ID and the controller's offsets in sync.

Enable **View > Camera preview** and focus the map. **P** toggles
**View > Pause preview**. The period key (`.`) runs **View > Step preview
one tick** and leaves playback paused. At 60 ticks per second, a single
animation frame can span several ticks.

**Layer and build limits.** Background, extra and misaligned grids stay
static. Check **Output** for animation warnings. The shortcuts require
a build with both preview commands.
