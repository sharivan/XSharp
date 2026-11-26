# Native pause menus: implementation and original-code evidence

The native pause-menu goal remains in progress. X2 now has a runtime equipment
display, original cursor navigation, weapon preview palettes, reserve handling
and menu save-state restoration. Its graphics load from a 46-KiB data package,
without a runtime ROM. Opening/closing clocks and original unpause input history
are not integrated yet. X1/X3 still require native runtime integration; requesting
their native presentation fails during precache rather than silently displaying
a custom panel. The existing custom equipment menu remains available.

## Profile and extension policy

`PauseMenuProfile` has separate X1, X2 and X3 descendants and a custom profile.
Each native `PlayerProfile` exposes its matching menu through a computed
`PauseMenu` property. This preserves the existing serialized player-profile
field layout. The X2 asset player bundle now applies its native menu descriptor.
Automatic menu application from the plain player property, and native X1/X3
bundle integration, remain pending. A host can select a menu independently
of the stage's source game.

Zero selection is disabled. The X3 original's character screen and the
availability of its character selector are separate concerns: even the intro
state captured here allows opening its second screen, which shows static on
the portrait display. Opening that screen is not evidence that Zero can be
selected in that stage.

Optional extension pages use stable IDs, not CLR type names. A menu descriptor
can declare them with:

```json
{
  "schema": 1,
  "kind": "pause-menu",
  "base": "x3",
  "name": "x3-with-settings",
  "extensionPages": [
    { "id": "input", "title": "Controls" },
    { "id": "graphics", "title": "Graphics" }
  ]
}
```

`PauseMenuPageFlow` provides routing, transition updates and validated state
restoration without graphics, sound, a ROM or an engine host. The default
profiles contain no extension pages. `equipment` and `zero` are reserved IDs;
registering an ordinary page cannot turn on a character switch. Native X3
transitions use three pixels per update with a 115-pixel displacement, taking
39 updates in either direction. The source is `$00:C996..C9EC`, including the
clamps to `$FF8D` and zero. Custom menus can switch immediately.

The page model is implemented and tested. Binding these pages to the running
menu, drawing their content, and providing actual settings controllers remain
pending. No settings screen is added to the original profiles by default.

## Pixel reconstruction

`SnesTileRenderer` and `SnesHdmaTable` are device-independent components in
`XSharpShared`. The raster probe reconstructs captured VRAM/CGRAM/OAM using
tile attributes, original palette expansion, OBJ geometry and a direct HDMA
color window. It does not copy pixels from the reference image into its output.

Three captured menu states reproduce **57,344 of 57,344 pixels** each:

| Game | BG1/BG2 scroll Y | OBJ character base | OBJ name offset | Color math |
| --- | --- | --- | --- | --- |
| X1 | 1 | `$4000` | `$8000` | BG1, subtract 8 outside the selection window |
| X2 | 7 | `$8000` | `$6000` | BG1, subtract 12 outside the selection window |
| X3 | 1 | `$C000` | `$2000` | BG2, subtract 12 inside the selection window |

The text layer uses VRAM map `$A000`, the background map `$B000`, and both use
character base `$2000` with four bitplanes. Addresses are **byte offsets**.
Each observed OBJ configuration uses 8/16-pixel sizes and zero vertical offset.
Subtraction clamps in five-bit space before expanding RGB to eight bits.
Reusing X2's color-math settings for X3 is incorrect.

[X1 reference](parity/pause-menus/x1-reference.png),
[X2 reference](parity/pause-menus/x2-reference.png),
[X3 reference](parity/pause-menus/x3-reference.png).
The [source record](parity/pause-menus/source.json) preserves ROM hashes,
reviewed spans, capture hashes, geometry and comparison reports. These results
cover three static states with minimal inventory. They do not establish the
runtime menu, other inventory states, animation or transitions as exact.

### X2 runtime display and input

The source-adapted `X2PauseMenuRaster` paints labels, icons, seven-part weapon
meters, HP/capacity, the two-tile lives digit, and mirrored reserve halves from
the current session view. It uses the native selection HDMA tables and the
armor projections and weapon-preview palettes extracted from original captures.
The operands in `$00:C838..CB04` refer to **data bank `$06`**, not code bank `$00`.
The selected reserve pane moves `SUB.T` between BG1 and BG2 (`$00:C96C`). The
weapon preview changes six colors in X's portrait, even while the equipped
gameplay weapon stays unchanged.

The [66 native display fixtures](../XSharp.Tests/Fixtures/Profiles/x2-native-menu-views.json)
cover empty/full inventory, all 16 armor masks, weapon-preview and cursor states,
and 29 combinations of intermediate weapon/reserve energy, HP, capacity and
lives. **All 3,784,704 reference pixels match exactly** through SHA-256 comparisons
of canonical BGRA output. These are original display states, not continuous
opening/closing movie equivalence. The fixtures retain original PNG hashes and
their native display values. Full WRAM and save states remain local.

`X2PauseMenuController` follows `$00:C183..C32E`, skips locked weapons and uses
the original 2-by-2 reserve routing and return column. Closing from a weapon row
commits its selection; closing from a reserve preserves the prior equipped
weapon. Cursor and denied-exit cues use native commands `$1C` and `$5A`. Stage
exit eligibility/destination are host policy through `GameManager.CanExitLevel`
and `ExitLevel`; native game-specific exit exceptions and the original close/exit
delays still need integration. Base test/demo managers deny stage exit.

With an X2 menu selected, reserve transfer follows the X2 cadence even on an
X1 stage. An optional `xsharp-pause-menu:v1` save extension preserves the cursor,
return weapon and configured weapon-slot bindings. Rendering updates an existing
texture only when the display view changes. Package IO, decoding, texture
creation, initial upload and native menu sound preparation occur during precache.

Mount `XSharp.Assets.X2` and either apply `Profiles/X2/player.json`, set
`engine.PauseMenu = PauseMenuProfile.X2`, or use `XSHARP_PAUSE_MENU=x2`. Canonical
weapon IDs follow the native row order: `crystal_hunter`, `bubble_splash`,
`silk_shot`, `spin_wheel`, `sonic_slicer`, `strike_chain`, `magnet_mine`,
`speed_burner`, `giga_crush`, `item_tracer`. Register/unlock gameplay weapon
controllers separately. Authored IDs can use `BindNativePauseMenuWeapon(slot,id)`
for slots 1..10 during configuration. Slot zero is always the buster. The native
projection uses the originals' 16..32 HP capacities and 0..9 lives; general
custom displays remain a separate profile.

The muted DX9 smoke loaded an imported X1 Penguin stage with this X2 menu. It
verified precache, cursor navigation, deferred weapon selection, reserve use,
save/load and device recreation while paused, and unchanged simulation frame/RNG/player position.
Its GPU capture matched all **57,344** CPU reference pixels at the center of
each integer-scaled texel. This verifies one running display state, not all
native transitions or all renderer backends.

[Runtime capture](parity/pause-menus/x2-runtime.png),
[original full inventory](parity/pause-menus/x2-full-inventory.png),
[original reserve selection](parity/pause-menus/x2-reserve-selected.png).
The [X2 source/runtime record](parity/pause-menus/x2-runtime.json) pins the
relevant code/data spans, package hash, fixture hash and validation scope.

```powershell
dotnet run --project tests/XSharp.LevelSmoke -c Debug -- --penguin 0 --native-pause-x2 --asset-package=<XSharp.Assets.X2.dll> --content-root=<XSharp-source-content-root> --capture=<output.png>
```

## Native input and unpause investigation

Original input sampling stores current/previous/pressed controller words at
`$A7/$A9/$AB` in X1 and `$A8/$AA/$AC` in X2/X3. Pressed is
`(current XOR previous) AND current`. Hardware input is rejected when the low
four controller bits are nonzero. The source spans are revision-pinned in the
record, rather than assumed interchangeable between the games.

The X2 pause dispatcher is `$00:C0B0`, with direct page `$1ED8`. Its navigation
reads the player's **mapped** pressed buttons at `$0A13`, not the raw SNES
controller word. `$00:C331` closes the menu, `$00:C46E` restores stage resources,
and `$00:E52E` translates input and computes mapped edges. The unrelated
`$00:C005` dispatch path must not be treated as this pause initializer.

The [X2 experiment](parity/pause-menus/x2-buffering.json) records 294 complete
cases and 28,224 native video-frame rows. For Jump and Dash held from offsets
43 through 48, motion begins at relative frame 51. Holding either from offsets
0 through 42 produces no such action. Single-frame pulses through offset 48
produce no motion. Offset zero is the first Start-close frame; lag frames are
retained. Shot cases were captured but are not classified through player
motion, since that does not establish whether a projectile was spawned.

The [focused write trace](parity/pause-menus/x2-unpause-held-jump-writes.csv)
distinguishes held Jump beginning at offsets 42 and 43. The mapped player input
is sampled before the final brightness ramp and remains unchanged during that
ramp, while the NMI's raw controller word continues updating. The earlier held
Jump is already present in the mapped previous word when gameplay resumes;
the later one produces a new mapped edge. This is not a general queue of every
button pressed during the fade. Matching X1/X3 and other native load/lag paths,
then integrating this history into XSharp, is still required.

## Reproducing captures

Use `tools/parity/capture_pause_menu.py` with a supported local ROM, an absent
output directory and either a matching movie/state or native boot routing.
The script creates a private muted, unthrottled BSNESv115+ instance, redirects
writable paths, and checks the source ROM/config/movie/state hashes, including
on capture failure. A process-local `RunAsInvoker` compatibility setting avoids
the installation's elevation requirement without changing its registry flags.

For X3 fresh boot, use `--boot --wait-frames 4200 --settle-frames 1800
--skip-dialogue-frames 240`. Wait through the released-button dialogue interval
before opening the menu. Earlier captures of the flight/dialogue sequence are
not menu references. Inspect the screenshot before classifying a capture.
X1's `--x1-stage 8` uses the existing native Stage Select route. X1 Rev 1 user
movies do not match the locally pinned X1 USA ROM used in these references.

The capture writes `opened.bgra` automatically. Run the raster comparison with:

```powershell
dotnet run --project tools/PauseMenuRasterProbe -c Release -- <capture-directory> <scroll-y> <matching-ROM>
```

`--trace-control` records bounded write callbacks with frame/input labels.
`--probe-pages` captures shoulder-button page transitions. `--probe-buffering`
restores the same native state for each pulse/held action and offset; use
`--buffer-offset-start 42 --buffer-offset-end 43` for a focused run. Raw save
states and full PPU/WRAM captures stay local, outside tracked source assets.
For reviewed X2 inventory experiments, `--full-inventory --probe-armor`,
`--full-inventory --probe-meters` and `--full-inventory --probe-preview` change
only the private emulated inventory and capture its native rendering. These
are explicitly controlled-memory experiments, not controller-only gameplay.
See [PauseMenuExtractor](../tools/PauseMenuExtractor/README.md) for packaging
these graphics and bounded original tables into the runtime asset.

## Remaining integration

- Finish X1/X3 inventory/presentation extraction into their data-only packages,
  including X3 inventory pages. The X2 runtime package is implemented.
- Adapt X1/X3 cursor rules, availability, sounds and energy bars. Finish native
  opening/closing and game-specific exit behavior for X2.
- Implement native opening/closing clocks and input-history handling per game,
  retaining snapshot/demo reproducibility without stage RNG advancement.
- Bind X1/X3 presentation and host extension pages to the engine. Apply plain
  player-property menu defaults when the matching presentations are available.
- Validate transitions and held/pulsed actions against original captures, then
  perform muted runtime rendering checks. Keep Zero selection disabled.
