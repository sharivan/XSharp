# Native pause menus: implementation and original-code evidence

The native pause-menu goal remains in progress. The game still renders the
existing custom equipment panel. The identities, CPU graphics decoder and page
flow below are groundwork; selecting `PauseMenuProfile.X3` does not yet produce
the complete native X3 menu in the running engine.

## Profile and extension policy

`PauseMenuProfile` has separate X1, X2 and X3 descendants and a custom profile.
Each native `PlayerProfile` exposes its matching menu through a computed
`PauseMenu` property. This preserves the existing serialized player-profile
field layout. Automatic application by the engine is pending until the native
presentation is ready. A host can still select its custom menu independently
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

## Remaining integration

- Extract every weapon, armor, reserve, disabled/exit and X3 inventory-page state
  into per-game data-only asset packages. Runtime menu loading must not need ROMs.
- Adapt each original menu's cursor rules, availability, sounds and energy bars.
- Implement native opening/closing clocks and input-history handling per game,
  retaining snapshot/demo reproducibility without stage RNG advancement.
- Bind native presentation and host extension pages to the engine and apply
  player-bundle defaults only when their native presentation is available.
- Validate transitions and held/pulsed actions against original captures, then
  perform muted runtime rendering checks. Keep Zero selection disabled.
