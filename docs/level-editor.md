# Level editor implementation

Start with [Build and test a room](levels/editor-guide.md) for a hands-on
walkthrough of the toolbox, selection, inspector, outline and **All Outputs**.
See [Tiled map import](levels/tiled-map-import.md) and
[Aseprite animation import](development/aseprite-import.md) for supported
formats, or [run the editor checks](../XSharpLevelEditor/README.md#test-the-editor).

The level editor provides a Windows editing host over the portable
XSharp.LevelEditing API. Graphics viewports initialize an editor-only hardware
Direct2D target, with GDI+ as a fallback; no gameplay engine is initialized. The
music picker opens audio output only on an explicit Preview request. See
[editor rendering](editor-rendering.md) for cache behavior, troubleshooting and
validation.
F5 builds the current document and opens a separate muted
LevelSandbox process.

## Source projects and assets

Pasted tile selections retain their covered tiles and terrain bindings while they
are repositioned. Moving a pasted selection restores its previous underlay;
ordinary moves of existing map tiles still clear their source. Undo/redo preserves
the pasted selection's underlay. An unrelated document edit finalizes the paste.

Duplicate Entity places and selects the copy at the last map-cursor position.
World-space camera/trigger activation boxes move with the copy; the original and
its output identities are preserved.

With Select active, a selected entity with configurable bounds has orange resize
handles. Drag edges or corners, hold Ctrl for single-pixel adjustment, or press
Esc to cancel. Resizing local `Bounds` keeps the entity's origin fixed.
For `boundingBox` and the legacy `boudingBox`, the entity follows the box's
top-left corner. **Editable hitbox** also offers numeric world bounds.
Read-only gameplay hitboxes stay read-only. Camera-lock entities expose
expandable **Camera limits** and **Extensions** groups in their property
grid. Camera limits remain at least as large as the selected viewport.

`XSharp.LevelEditing` provides a UI-independent .NET API. A `.xproject` is a
UTF-8 JSON document with format `xsharp.level-project`, version 1. It contains
map dimensions, linear foreground/background tile layers, metadata/checkpoints,
placed entities with stable GUIDs, their editable JSON properties and output
connections, and four-edge terrain definitions. World tiles are 16x16 pixels;
layer cells are row-major map IDs, with -1 meaning empty.

External asset references map runtime entry names to source file paths, relative
to the project file. Palettes, indexed 8x8 tile graphics, 16x16 tile definitions,
scripts and imported graphics snapshots live in separate editable files. The
project does not embed them. Save As copies assets beside the new project;
ordinary saves write changed asset files and then the source document.

`ProjectStorage.Import` opens an existing `.xlevel` without modifying it,
extracts its resources into a dedicated asset directory, and flattens its
map/block/scene hierarchy into editable layers. Native map IDs, palette banks,
flips, collision definitions, scripts, checkpoints, selectors and graphics
snapshots are retained. A layout currently uses one tilemap (matching all native
imports); importing a mixed-tilemap layout reports that restriction explicitly.

`ProjectCompiler` rebuilds the block/scene/layout hierarchy, deduplicating blocks
and scenes, preserving external resources, and writing a deterministic `.xlevel`.
It validates with the production `LevelPackage` reader before atomically replacing
the runtime output. Building never overwrites the source project or referenced
assets. The compiler writes layer visibility, priority-plane visibility and
opacity to the package. The editor's `Lock` setting protects tile edits only.

### Concurrent saves

The editor records the version of the manifest it actually read. Before
publishing a batch it checks the staged bytes and the version of each target
it replaces. It also checks the displaced file after each replacement. An
I/O failure rolls back earlier writes in reverse order. When a published
file has changed again, recovery leaves that version in place and reports
the available backup path. These checks cover errors returned during a save.
An abrupt process exit or power loss can still interrupt a multi-file save.

## Editing commands

`MapDocument` provides pencil/line/rectangle/flood fill, bounded stamp copy/paste,
four-edge terrain reflow, entity/property/output edits and JSON resource edits.
Undo/redo tracks sparse changed cells per stroke, not copies of the entire map.
History is capped at 200 edits and a cell-change budget, while allowing one large
operation to remain undoable. The saved revision is tracked separately, including
undoing back to the saved state and branching history after undo.

Terrain masks use north=1, east=2, south=4, west=8. Painting/erasing updates the
edited cell and adjacent terrain cells in the same undoable stroke. All sixteen
edge patterns can be assigned independently, following the
[edge-terrain workflow in Tiled](https://doc.mapeditor.org/en/stable/manual/terrain/).

## Editor workflow

Build XSharpLevelEditor and XSharp.LevelSandbox, then open a `.xproject` with
**File > Open project...** or pass its path on the editor command line.
**File > Import runtime level...** extracts a `.xlevel` to an editable source
tree. **File > New project...** creates indexed art, solid ground, player spawn,
a checkpoint and camera bounds. **Save** and **Save as...** write source
documents. **Build runtime level...** writes a separate runtime package.

**File > Run in Sandbox (muted)** (**F5**) builds a temporary level and opens it in a
separate muted Sandbox. The host is resolved beside the editor or from a Debug/
Release checkout build. Set `XSHARP_SANDBOX_EXE` to an explicit executable path
for another installation. The editor uses that host's asset directory. Startup,
exit status and runtime exceptions are recorded in Output; failed runs retain a
diagnostic log whose path is included in the error. Temporary levels are removed
after exit. This also supports older editor class definitions that still export
core actors as `original_object` with an explicit source game: actors belonging to
the current map can use the engine's existing factories when absent from an
optional roster; cross-game actors still require the appropriate content module.

`Select` is the initial tool. The canvas supports pencil, erase, line, rectangle, flood fill, four-edge terrain,
tile selection/stamps and entity placement. Mouse wheel zooms around the pointer;
middle drag or Alt+drag pans. The selection target menu sits between
**Select** and **Pan**.
With the map focused, hold Space for temporary Pan; release it to restore the
selected tool. Pan uses a hand cursor, including while dragging. Releasing Space
during a drag ends capture without painting; losing focus or deactivating the
editor also clears temporary Pan. A Pan selected explicitly by its button stays
selected after a Space press/release. Space in text fields remains ordinary text.
Right-click picks a map tile. **Automatic** picks visible entities before
tiles. **Tiles only** bypasses sprites and resize handles. **Entities only**
keeps empty-space clicks from selecting tiles. Repeated clicks cycle through
overlaps. Entity drags use eight-pixel steps or one pixel with Ctrl.

In Automatic or Entities only, Shift+click adds a visible entity to the selection.
On a stack, repeat it to pick the next unselected entity behind the first one.
With all hits selected, Shift+click removes the active hit or the top hit.
Drag a member to move the group. The inspector shows the active member.
Ctrl+D puts its copy at the pointer and keeps the other copies at their relative
offsets. Links that use explicit IDs within the group follow the copies. Shared
names still match both sets. Delete removes the selection. Each group operation
takes one undo step. Escape cancels a drag or clears an idle group.
With the map focused, Ctrl+C/X/V copy, cut or paste tiles. Ctrl+D duplicates
an entity. Ctrl+Z and Ctrl+Y undo and redo document edits.
Layer controls provide visibility, lock and opacity; foreground/background
dimensions remain independent.

File > Recent projects keeps the ten most recent successfully opened or saved
projects in `%LOCALAPPDATA%/XSharp/LevelEditor/recent-projects.json`. The list is
ordered, deduplicated without case sensitivity and saved atomically. Missing
projects remain listed but disabled; tooltips show the complete path. Clear list
removes history without touching projects. Editor self-tests use isolated history.

Entity enum and Boolean properties retain their real types even before an
override is configured: enums offer their named choices, and Booleans offer
True/False. Reset removes the override. Flag enums use a checkbox dropdown with
synchronized individual/composite values, preserve unnamed imported bits and
support Escape to cancel / Enter to accept. Opening an unchanged flag editor
does not dirty the project. Boolean values are stored as JSON Booleans.

The Outputs grid offers editable dropdowns for output, target, input and
parameter. Output suggestions come from the selected entity; input/parameter
suggestions follow the target. Custom names remain allowed. Suggestion widths
are measured from the items and capped at 250 pixels.

The searchable catalog includes all currently exposed built-in package classes,
attributed entities, enemy rosters and registered object/subtype placements from
installed X1/X2/X3 content modules (173 public entries in the validated build).
The previous generic entries and duplicate native aliases are consolidated under
public classnames; the smoke explicitly checks every roster actor remains present.
Enumeration constructs no actors. This is a catalog of
implemented content, not a claim that missing game bosses have been implemented.
Unreviewed generic enemy controllers remain idle.

Classnames are public authoring names such as `trigger_teleport`,
`enemy_scriver` and `vehicle_ride_armor`, independent of CLR namespaces/types.
Recognized native imports resolve to those named entries automatically. Hidden
adapter definitions retain source IDs and unknown subtype bits; authors select
intelligible Behavior properties such as facing, ceiling mounting or a movement
route. Only confirmed masks are exposed. Building/reimporting retains public
names, properties and opaque native flags. Older runtime adapters remain valid.
See [native keyvalue meanings and evidence](editor-native-keyvalues.md).

Placed actors display the first declared idle frame, with their original pivot,
alpha, orientation and appropriate composite parts. Direction changes repaint
the sprite immediately and are undoable. Selection/hit testing follows the
sprite bounds, and dragging previews the sprite at its new origin. The editor
reads art and metadata without running gameplay precache or AI. Logical
entities use editor icons, and other placements without art have fallback
markers. The earlier sprite smoke covered previews for 137 public classes,
including native rosters, legacy enemies, Ride Armor, pickups and the boss
door. Those checks cover presentation only.

Select an entity on the map, in **Placed entities** or in **Document Outline**.
The property grid shows available defaults and supports typed, undoable edits.
**Reset** removes an optional override or restores a required placement value.
In **Outputs**, edit **Output**, **Target / GUID**, **Input**, **Parameter**,
**Delay (s)**, **Once**, **Max fires** and **Override**. Input suggestions
follow the target, and custom names remain editable. The table scrolls
horizontally and the sidebar can be resized. **All Outputs** below the map
offers a searchable, read-only project view. **Edit output** opens the
selected connection in the inspector.

The tile-resource dialog edits 8x8 indexed pixels, palette colors/banks, four
quadrants of 16x16 maps, mirror/flip/priority and collision bytes. Clone map and
New tile extend the resources. Pixel/color edits update both previews immediately;
Apply is one undoable edit and Cancel leaves source assets unchanged.
Terrain patterns have a visual sixteen-row mask table, map previews and a
Use selected tile button. Editing patterns updates already-painted terrain;
undo restores imported map variations exactly.

PNG import creates separate palette/tileset/tilemap resources and retains the
source PNG as an external asset. Dimensions must be divisible by sixteen.
It supports fifteen opaque colors plus transparency per 8x8 tile, sixteen banks,
and up to 1024 maps/unique indexed tiles. It reports incompatible art instead of
silently quantizing it. Replacing a layer's tileset clears that layer with undo
support; the imported sheet is available as a paste stamp. Set collision in the
resource dialog after importing visual art.

Level metadata/music and checkpoints/camera limits are edited visually in the
Level settings tab and Properties panel. Lua source and raw asset source remain
available in source dialogs. Add Lua script creates a separate referenced file
and script-index entry; place logic_script to run it. The Assets tab edits JSON
or Lua source and validates a candidate resource change before applying it.

## Visual level settings

Level > Metadata / music / spawn and Checkpoints / camera bounds open the
Level settings tree. Select Level metadata / music / sprite layers to edit the project name,
game, stage, native-controller option, initial spawn/camera, resource selectors
and music. Expand nested entries in Properties; game/boolean fields have typed
choices, and coordinates/timing use numeric fields. Music file is relative to
the host's sound root and accepts WAV, FLAC or MP3. Set file first to configure
music, then optional name/stopTime/loopTime. Use Reset on music to remove it.
Choose music from the Level menu, the settings button, or the ellipsis on
music.file to avoid typing a path. The picker enumerates available WAV/MP3/FLAC
assets, with search, folder/category filters, manifest durations and loop markers.
It lists each file once even when native IDs alias that file. Scanning/decoding
run away from the UI thread; malformed manifests are reported without hiding
the remaining assets. Preview uses the game's decoder and PCM loop provider
without a game/renderer instance. Volume attenuates this preview's PCM only.
Stop, selection changes, cancellation and closing the picker release output and
decoded caches. Double-click previews; only Use selected applies the track.
Switching tracks resets explicit timing to -1 so the engine consults the new
asset's manifest. Reselecting the current path preserves its configured times.
Paths remain relative to the host's sound root; the source assets stay external.
The same picker is available on ambient_generic.file in the entity inspector,
with All audio as its initial category for an unconfigured emitter. Selecting
an entity asset never edits level music. An actual file change also assigns a
matching unique cache name, removes any stale SoundName override, and resets
stopTime/loopTime to manifest defaults in a single undo operation. Channel,
startSilent, targetname and outputs are preserved. Selecting the current file
does not reset configured timing. The unset runtime SoundName is not offered as
a second path field; imported explicit overrides remain visible until replaced.

Writable string properties marked [AudioAsset] also receive the shared picker,
including [Property] aliases and unset schema properties. This engine-side
metadata has no Windows/UI dependency and does not load/precache sounds by
itself. It identifies file paths explicitly rather than guessing from property
names such as SoundName, which can represent an existing cache key.
Imported extension fields are retained and shown as expandable properties;
source hashes, format version and native checkpoint records are read-only.

Select a checkpoint to edit spawn, initial camera, camera bounds, optional
background/forced-background coordinates, scroll, teleport collision delay and
resource selectors. Add checkpoint and Duplicate append a consecutive ID.
Remove checkpoint rejects a checkpoint still used by a trigger; removing an
unreferenced checkpoint renumbers later checkpoint triggers in the same undo
step. Script source may contain numeric checkpoint IDs and is not rewritten;
review those references if deleting checkpoints in a scripted imported stage.
Ctrl+D/Delete also duplicate/remove the selected checkpoint.

The selected checkpoint is overlaid on the map: green spawn cross, yellow
initial 256x224 camera view, blue camera limits. Place spawn / Place camera set
the selected checkpoint's point by clicking. Center moves the view to its
spawn. Fit limits frames the selected limits. Edit bounds / CameraBounds lets
you drag eight white handles to resize, drag inside to move, or drag outside
to draw replacement limits. Coordinates snap to eight pixels; hold Ctrl for
one-pixel precision. A drag is a preview until release, commits one undo entry,
and Esc or lost capture cancels it without changing persisted state.

Camera lock regions in the same tree are authored trigger_camera_lock entities.
Add camera lock creates one; their limits use the same map tools and expandable
Properties. + extension / - extension append/remove the last extension point;
expand extensions to edit every coordinate. Violet markers show these points.
The legacy boudingBox spelling and all existing extension points are preserved.
Moving/resizing keeps entity position and the runtime bounds origin aligned.

Every settings edit is validated with the production package reader before
entering history. Invalid values leave both the document and history unchanged.
Settings commands are part of the UI-independent LevelSettingsEditor API.

### Sprite layers

The **Sprite layers** section has two independent drop-downs. **Player layer**
sets the player plane. **Actor layer** sets the initial plane for other world
sprites, including effects and projectiles. The HUD and scene overlays have
their own passes.

| Choice | Result |
| --- | --- |
| Automatic | Inherit the next applicable setting or use native actor behavior. |
| BehindHighTiles | Draw after low tiles and before high foreground tiles. |
| AboveHighTiles | Draw after both foreground planes. |

For the player, a checkpoint selection takes precedence over the map. With
both set to Automatic, the active scene can change the native stage default.
In an entity's **Rendering > Sprite layer**, an explicit choice overrides the
map's actor setting. Reset returns to the inherited setting. A class default
or imported property still applies when the placement has no local override.
An actor's script can move it to another plane during play. `Priority` controls
the position within a plane. It does not move a sprite through tiles.

In **Camera preview**, static sprites respect the placement, class and map
settings, with the ordinary low plane as the default. The preview doesn't run
encounter scripts. Return to the editing view to see obscured sprites and
select them. Press Play to check scripted layer changes.

The package stores the choices as strings under `playerLayer` and `actorLayer`
in `level.json` and under `playerLayer` on checkpoint records. Sprite placements
keep the numeric `Layer` property (0 or 1). Omitting a setting selects Automatic.
Existing maps can keep their original fields.

## Validation

`XSharp.LevelEditing.Tests` covers deterministic runtime builds and production
preflight, external assets, import/atlas preservation, sparse undo/redo, terrain
adjacency, fill/stamps, entity properties/outputs in source documents, Save As,
source protection, invalid geometry and failed build preservation. These are
headless data/authoring tests. Additional tests cover indexed art color/bank
round trips, flips, invalid color counts, independently sized layers and terrain
pattern changes with exact undo.

Run XSharpLevelEditor.exe --self-test for an STA integration smoke (report:
%TEMP%/xsharp-editor-smoke.log). It exercises catalog placement, PropertyGrid and
output-grid bindings, history, Save/Save As/reopen, production runtime preflight,
resource-dialog construction and full-form painting. Desktop checks additionally
verified pencil/undo, selection/property display, output rows, and pixel/map
preview updates with cancellation. Native Snow Training runs 420 muted frames
and asserts exactly one authored console message, timer self-disable and an
empty pending queue. Full-stage completion is not claimed by those checks.

The validated extraction milestone adds `ROMExporter --format runtime|editable|both`,
package-to-project conversion, project compilation and two shared-asset
[Chill Penguin examples](../Examples/ChillPenguin/README.md). Native foreground
and background dimensions are retained independently, UTF-8 BOM-prefixed assets
remain editable, and camera trigger positions come from their bounds origin.
Authored maps can disable automatic original-game stage controllers with
`nativeControllers: false`; imported native stages retain the default behavior.
The examples' validation record compares geometry, checkpoints, all 92 entity
descriptors and eleven resource entries. Its muted gameplay checks cover
startup and landing for both compiled projects.

## Runtime entity properties and outputs

`EntitySchema` is shared by runtime loading and authoring. Concrete `[Entity]`
classes can be loaded from level descriptors, with writable supported data
properties and explicitly attributed inputs/outputs. Entity-valued properties
accept target names or authored GUIDs; forward references are resolved after all
roots exist. Runtime-only indices and lifetime flags cannot be configured.

`EntityOutputSystem` connects authored source GUIDs or target-name groups to
declared inputs. Connections carry an output value or a configured parameter,
delay in seconds, and an optional fire-once flag. Selectors include names,
wildcards, authored GUIDs, `!caller`/`!self`, `!activator` and `!player`. Only
declared inputs are callable. Common lifecycle outputs and Kill/Enable/Disable/
Toggle inputs are exposed. A 256-dispatch frame budget and 4096 pending-call
limit diagnose cycles without freezing gameplay.

Save states retain queued calls, once flags, stable caller identity and pending
property links. Generated handlers are transient and rebound after restoration;
an entity reusing a removed caller's slot cannot receive its delayed calls.
The output footer is optional for old save states. Full-engine muted DX9 checks
compared a 40-frame trace (frame, RNG, target state and pending count) after both
save-state restoration and BK2 recording/playback.

Missing targets, outputs/inputs and bad arguments emit a single warning and
isolate that connection without stopping other routes or repeating diagnostics.
Isolation survives state/demo restoration; see
[fault isolation](entity-io-fault-isolation.md).
Tile libraries and category files are described in
[tile definitions](tile-definitions.md).

The original entity-I/O milestone recorded 31 common-enemy fixture failures
both with and without that change. The historical run had 2,798 passes and
34 skips at baseline, then 2,818 passes and 34 skips with the twenty new
entity-I/O tests.


## Camera, background and trigger previews

The central **Foreground** and **Background** tabs edit separate tile layers.
Switching either the tab or the Layer selector keeps the other control in sync;
each layer retains its own pan/zoom. Foreground editing draws no background by
default. The background tab exposes its own dimensions, tiles, visibility, lock,
opacity, painting, terrain, selection, resource editing and undo/redo. Gameplay
placement buttons are disabled there. Choosing a toolbox component returns
the view to **Foreground**. Switching tabs preserves entity positions.

**View > Trigger bounds** starts enabled. Area triggers show their actual bounds;
all catalog classes derived from `SplitterTrigger` show purple lines rather than
boxes. For `trigger_change_dynamic_property`, horizontal means a horizontal line
crossed downward for Forward, upward for Backward; vertical means a vertical line
crossed rightward for Forward, leftward for Backward. Both changes exist in the
runtime. Arrows show these directions; selecting the line displays its forward
and backward values. The default centered activation extent matches
`BaseEngine.AddChangeDynamicPropertyTrigger` (256x224).

Selecting a camera lock displays its **resulting world limits in yellow** and
its independent activation area as a dashed box. Extensions are offsets from the
activation box center, as in `BaseEngine.UpdateCameraConstraintsBox`; the
activation rectangle is not itself the camera limit. The result is evaluated
against the selected preview checkpoint (zero after opening a project).
Use **Level settings > Camera lock regions > Camera limits** for numeric X/Y/
Width/Height editing, or **CameraBounds** to drag/resize the effective limits.
These operations clamp width/height to the preview camera dimensions and preserve
the activation box. Because extension signs encode their edges, authored limits
also contain the activation center; vertical zero offsets are avoided because
`(0,0)` encodes the right edge. Existing imported activation areas may remain
narrower than the camera. Numeric raw activation-box fields remain available for
editing the trigger itself, separately from the effective limits.

Choose **CameraPreview**, then click/drag a virtual target in the foreground.
The solid gold frame shows the camera viewport and a dashed frame shows the
current effective limits. Crossing camera-lock activation areas updates those
limits in traversal order. Fast pointer movements test the entire segment, so
thin triggers are not skipped. **View > Reset preview to selected checkpoint**
restarts the preview; choosing a checkpoint in Level settings resets it too.
The editable **Camera** toolbar size defaults to 256x224 and accepts other sizes,
including wide viewports; it changes editor visualization, not runtime settings.

With **View > Camera preview** enabled, the foreground composites background only
inside that viewport. The Background tab outlines the source region sampled by
the same camera, splitting the outline across wrapped edges where applicable.
Parallax, direct-scroll bit 0x02 and the two-scene horizontal repeat bit 0x10
follow `BackgroundLayout.Render` and the checkpoint camera/background offsets.

To [check tile playback](levels/editor-guide.md#check-animated-foreground-tiles),
enable **View > Camera preview**. With the canvas focused, press **P** to
pause or resume. Press the period key (`.`) to step one tick and stay paused.

Camera preview also plays `env_palette_animation` programs on the map canvas.
Use **View > Camera preview**, then move the virtual target or change the
checkpoint. The preview also advances enabled `env_background_scroll` entities
using the same camera scale, speed and wrapping as gameplay. The background
tab tracks the moving viewport. Reset restarts the scroll and palette clocks.
When a dynamic trigger switches resource snapshots, the preview restores the
new base palettes and reapplies the current frames of active programs without
advancing their clocks. Retired programs leave no colors in the new snapshot.
The tile browser, palette
editor, source assets and undo history retain their original colors.

The preview simulates a living target with an empty weapon inventory at
60 updates per second. It uses the runtime palette sequence clock, activation
bounds and camera event columns. Large pointer jumps scan the destination
view without simulating the intervening route. A UI stall advances at most
60 updates per timer callback. Scripts, inventory changes, freeze frames,
other palette writers and direct VRAM transfers are outside this preview.

The same preview target crosses `trigger_change_dynamic_property` lines in both
directions, respecting their activation extent. The status bar shows objectTile,
backgroundTile and palette. Imported `resources/index.json` states and their
packaged palette/tileset/tilemap snapshots update rendered tiles without modifying
authored assets. Reset restores the checkpoint selectors; disabling preview
restores authored base graphics. A missing resource state shows a status warning
and base graphics rather than inventing resources. Object-bank selectors are
reported; entity previews continue using their own extracted presentation assets.
The preview is geometric: it does not run physics, enemy controllers, output Lua,
camera easing, native loading side effects or full gameplay. Dynamic events other
than the imported camera/resource rules require running the level in Sandbox.

**View > Selected entity connections** draws directional green arrows for incoming
and outgoing outputs and typed entity-reference properties involving the selected
entity. Named targets, wildcards and authored GUIDs are resolved from the current
project; contextual `!activator`/`!picker` targets cannot be predicted statically.
`!self`/`!caller` are shown as self-links. Other compatible Hammer-style aids are
entity/bounds/connection visibility toggles, collision overlay, tile grid, optional
256-pixel scene grid and fit/center camera commands.

## Window persistence and designer organization

Normal position/size and maximization are saved atomically in
`%LOCALAPPDATA%/XSharp/LevelEditor/window.json` after an accepted close. Minimized
state is never restored. Startup checks current monitor working areas, preserves
valid negative monitor coordinates, fits oversized windows, and brings bounds
from a removed monitor back onto a visible screen. Invalid/unreadable settings
fall back to ordinary startup and cannot prevent opening the editor.

Forms retain the `.cs`, `.Designer.cs` and `.resx` structure, `SubType=Form` and
`DependentUpon` metadata. Behavior/test partials are nested under their main form.
Design-time construction exits before runtime catalog/configuration work.
`InitializeComponent` contains conventional WinForms construction, assignments and
control collections; command handlers live in behavior partials. Inferred locals,
local UI factories, anonymous handlers and collection expressions are kept out of
the Designer method. The reported Visual Studio CodeDOM parsing failure was fixed
by this separation; the user confirmed that the main form opens correctly in the
Visual Studio Designer. The same cleanup covers the music, resource, terrain and
text dialogs. Source guards validate all five form/resource/project associations
and reject the previous incompatible constructs; native construction and UI/audio
picker tests remain separate from that source check.

### Future property descriptions from engine documentation

Generate XML documentation from engine `///` comments and resolve property member
IDs through the editor's shared `EntitySchema`, including inherited members and
optional content assemblies. Ordinary C# reflection does not expose source
comments. Ship the XML files or a generated schema/documentation asset beside each
module, and support equivalent descriptions for future script-defined entities.
Use that data for PropertyGrid descriptions/tooltips without initializing a game,
render device or audio device. This documentation integration is a future feature;
existing explicit `DescriptionAttribute` and editor descriptions remain available.

Validation for this milestone is recorded in [the camera/Designer receipt](editor-camera-preview-validation.json).

### Recoverable loading, property defaults and tile moves

The Output pane below the viewport records recoverable project/asset/entity errors.
Double-click an entity diagnostic to select its source. Loading and editing preserve
invalid authored values; building remains strict. Missing assets remain declared,
and Save As refuses to relocate an incomplete project. Invalid root geometry or
unreadable source JSON still prevents opening.

Properties show their effective authored/constructor defaults. Overrides that differ
from those defaults appear in bold and Reset removes the override. Context-dependent
values without a safe construction-time default are labeled accordingly.

Map edit shortcuts apply only while the canvas has keyboard focus. Delete in an
output row removes that output; Delete while editing text remains a text operation.
Move follows Pan in the toolbar. Hold V for temporary Move, drag a tile selection,
and release to commit one undo step; Escape cancels. Paste selects the pasted region
and activates Move. Moves preserve terrain bindings and handle overlapping regions.

Validation: 49 shared authoring tests passed; the full editor self-test passed,
including diagnostics, default/reset/bold properties, focused shortcuts and Move.
The reported X1/08 source opened read-only with 93 entities and a warning for the
legacy `objectTile  ` spelling. Its source SHA256 remained unchanged.

### Tile layers and visual resource browser

The **Layers** tab exposes each foreground/background layout's native `downlayer`
and `uplayer` priority planes. Their checkboxes control visibility independently.
Use the active-grid dropdown at the left or select a grid in the tree to paint it.
The original tile priority bit is retained; editing a map's quadrant in the visual
resource editor chooses whether that tile belongs to downlayer or uplayer.

**Add layer** creates an independent tile grid in the current layout. Additional
grids can be renamed in the tree, hidden, locked, assigned an opacity or another
tilemap, removed, and reordered with **Earlier/Later**. **Above actors** selects
which side of the gameplay actor pass contains that grid; the list orders grids
within each pass. All these document edits support Undo/Redo and Save/Save As.
There is no fixed two-grid authoring limit. Additional grids are decorative:
foreground map collision remains owned by the main ForegroundLayout, so decorative
art cannot accidentally introduce a second floor. Background grids use the native
background camera/parallax and two-scene repeat rule. The foreground/background
viewport tabs remain separate.

Open **Level > Visual resources (palettes, tiles, blocks, scenes)** or press
**Ctrl+Shift+R**. The browser works with the active grid's tilemap; use the tilemap
selector at the left to choose another resource family. Each category has a
thumbnail list and a larger preview:

- **Palettes:** select a 16-color bank and Edit; right-click a nontransparent color
  in the palette to change it. New/Duplicate can add banks within the indexed
  palette capacity.
- **Tilesets:** inspect 8x8 indexed tiles; Edit opens the pixel canvas. Left-click
  paints the selected palette index and right-click clears to transparent.
- **Tilemaps:** inspect 16x16 maps; Edit chooses each 8x8 quadrant, tile ID, palette,
  reflection, priority and collision. New/Duplicate create new definitions.
- **Blocks:** edit 32x32 reusable templates by painting their four 16x16 map cells.
- **Scenes:** edit 256x256 reusable templates by painting their 16x16 map grid. The
  compiler reconstructs/deduplicates the underlying 32x32 blocks automatically.

For a block or scene, choose the map ID beside the name and paint the preview;
right-click erases. New/Duplicate and the name field manage templates. **Use as
brush** copies the selected map/block/scene to the canvas clipboard: move the
pointer to the desired location, Ctrl+V, then drag using Move if needed. Placement
copies cells; changing a template later does not rewrite its earlier placements.

The browser edits a detached copy. Apply commits resource/library changes as one
undoable command; Cancel discards them. Native imports retain blocks/scenes as
editable reusable templates. Older flat projects derive templates on first browse
without modifying the source until Apply/Save. Compiled levels preserve the library
in `authoring/compositions.json`, so importing a newly built package retains names,
IDs and cell definitions even for templates that are not placed in the level.

Runtime additions: optional layout records carry `parentLayout`, `aboveActors`,
`visible`, `downLayerVisible`, `upLayerVisible` and `opacity`. Old two-layout packages
remain valid. Extra grids own their map/block/scene storage and prepared texture;
level unload releases geometry and textures, and device/resource reload rebuilds
their graphics. These data/editor APIs remain independent of WinForms.
