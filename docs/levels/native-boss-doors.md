# Standard vertical boss doors

The item event with type 00 and ID 07 uses two foreground patterns. These
are 16x16 map IDs including collision and four tile references. The level's
background layer does not need to change. The addresses below are SNES
LoROM addresses, with the source revisions in native-boss-doors-source.json.

| Game | Reveal helper | Open table | Mask | Close helper | Closed table | Write map | Queue graphics |
|---|---|---|---|---|---|---|---|
| X1 US 1.1 | 81:E8DB | 86:D913 | 7F | 81:E83C | 86:D8CB | 84:9111 | 80:B8C1 |
| X2 US | 81:E240 | 86:E405 | 7F | 81:E192 | 86:E375 | 88:CBCD | 00:B69A |
| X3 US | 81:E317 | 86:D653 | 3F | 81:E269 | 86:D59F | 04:BEC0 | 00:BB6C |

The pinned X1 US 1.0 source uses 81:E8CB for reveal and the same two
tables as 1.1. X1 writes a word to indexed WRAM 7E:2000 after translating
the world position through the layout directory at 7E:E800. X2 and X3
use indexed 7E:2800. The graphics routines enqueue updates at 7E:F000.
The visible VRAM destination depends on scrolling.

Read six little-endian words at open table + 12 * (parameter & mask).
The left column runs from top to bottom, then the right column.
Sample the event X and X + 16, with Y offsets -16, 0, 16.
Read three words at closed table + 6 * stage and repeat both columns.
X2 and X3 alternate event families select other tables. Horizontal doors
have separate routines. This decoder applies only to the event above.

In Penguin, parameters 08 and 89 select records 8 and 9. The first
reveals 177, 1B0, 20B on both sides. The second reveals 176, 207, 209
on the left and the first pattern on the right. Both close with 172,
173, 174 per column. All IDs here are hexadecimal. Compared with the old
hand-authored 20F, 209 mirrors tile 57 (decimal) in the upper-left cell.
The other three tile descriptors and collision match.

## Reproduction and authoring

Run python tools/levels/regenerate_levels.py with the pinned local inputs.
Run python -m unittest discover -s tools/levels to check the packages.
MMXCore.ReadBossDoorMaps supplies both import paths. The generated
boss_door stores only OpeningMaps, ClosingMaps and the secondDoor flag
alongside the position. The Penguin Lua hooks are optional extensions.

Ready places ClosingMaps on the foreground. For imported maps the initial
underlay is OpeningMaps because native layouts can already include closed
doors. Omit OpeningMaps on a custom door to capture existing cells including
empty ones. Later closings capture the live foreground. Opening restores
the saved cells. AutoCross defaults to true for touch activation. With
AutoCross false, or when triggered by the Open input, the door waits in
Open until Close. See [door inputs and outputs](../entity-io-runtime.md#door-inputs-and-outputs) for lock behavior and animation callbacks. The sprite uses
the foreground atlas at both closed animation endpoints on SDL and DX9.
Intermediate frames still use the shared animation sheet. Per-game
animation art and exact crossing timing require separate verification.

## Camera during a standard vertical crossing

| Source | Write destination | Compare scroll | Requested min/max | Scroll |
|---|---|---|---|---|
| X1 US 1.0 | 81:E79F | 81:E7BA | 1E5E / 1E60 | 1E4D |
| X2 US | 81:E0BD | 81:E0EC | 1E6E / 1E70 | 1E5D |
| X3 US | 81:E199 | 81:E1C8 | 1E6E / 1E70 | 1E5D |

All three read saved X at direct-page offset 1A, add eight, write the
same result to both horizontal limits and wait for scroll equality. The
world-space right edge includes the viewport width. Vertical limits survive.
X2 helper 81:E306 selects an additional path on stage 08, event 07 with
bit 80 set. X3 helper 81:E3DD always returns one. X3 bit 40 also bypasses
part of the opening wait at 81:E167. Those special paths need separate
controller work. The shared camera write is independent of them.

In the X1 US 1.1 ending capture, the request becomes 7424. Camera X
starts at 7168 and reaches 7424 at comparison index 725. Closing starts
at 726. The first door's native slot at 1688 uses an 84-update closing
sequence (cursor 169C, timer 169B). Stored velocity and integrated motion
are distinct while the door holds the player. The original horizontal
velocity resumes at 810. These indices refer to the ending segment alone.
For custom maps ReapplyWhileTouching on trigger_camera_lock defaults to true.
False applies the limits on entry only.

See [reversible sprite placement](reversible-sprite-tiles.md) for planned generalization.

## Map changes in the LevelSandbox

The sprite sheet cache survives a map change. With one precache call per
session, loading X2/01 first prepared only the standard sheet. On loading
X2/00 the horizontal panel requested HorizontalDoor and failed during
Sprite.OnCreateResources. The equivalent X3 panel requires RoomDoor.

BossDoor and BossDoorSprite now recheck their declarations during level
loading. The engine reuses existing sheets, adds the horizontal sheet on
X2/00 and the room sheet on X3, and prepares the incoming sound context.
A standalone X1 demo still has no dependency on either special sheet.

The standard vertical door also shares its sheet across games. Before the
fix, X1/08 followed by X2/00 retained the 85-tick X1 closing sequence.
Starting in X2/01 and switching to X1/08 retained only 52 ticks. Each map
now rebuilds the closing sequence from cached poses. X1 counts the entry
tick plus the 84 updates described above. X2 and X3 keep the existing
52-tick reverse of the opening sequence. This checks consistency with
a fresh load, without a new ROM timing measurement for X2 and X3.

The LevelSmoke --room-doors option accepts repeated --switch-level paths
in load order, checks every standard closing pose on each map, and exercises
the doors on the final map. Test-Regressions runs X2/01 to X2/00 and
X1/08 to X2/00 to X3/01 to X1/08 to X2/00 to X3/01.
These checks use the same LoadLevelPackage entry point as the selector.
They verify the map change and controlled crossings, without UI automation.

## Returning from a scripted scroll

The X2 and X3 camera controller keeps requested bounds separate from
effective bounds. The crossing advances the camera directly while follow
is suspended. Until the handoff, the effective limits can therefore still
belong to the previous room. Releasing focus in the door update can occur
after the last player observer in the same tick. Waiting until the next
player update lets the old limits clamp the camera back one room for the
first boss update.

At scroll equality (X2 $81:E0EC, X3 $81:E1C8, X2 floor $01:DD7D), the
XSharp controller aligns the effective and requested coordinates on the
crossing axis with the completed scroll before restoring follow. It leaves
the other axis, transition speed, focus targets and queued level requests
intact. An exit with a larger range can still open beyond the door.
This bridges the separately implemented camera and door controllers. It
does not add a second scripted scroll. Hosts without the native controller
retain their existing camera path.

The X3/01 room smoke previously returned from X 2560 to 2304 at update
320. The boss smoke returned from 7936 to 7680 at update 294, one update
before admission. The checks now cover the closing animation, post-close
hold and subsequent player control. The Hornet smoke also checks camera
position during the encounter. These update numbers describe XSharp
fixtures and are independent of movie timing.

For Buffalo the arrival trigger requests the full two-page fight area.
The X3 US instructions at $00:E3B9..E3F8 compare the requested maximum
with the current scroll and use the positive part of player displacement
plus the boundary step when expanding away from the focus target. At
left scroll 5888 with X stationary near the entrance, the requested
maximum scroll is 6144 and the effective maximum is 5890. The corresponding
world edges are 6400 and 6146 at width 256. The smoke checks both and
keeps the camera at (5888, 768) throughout the entrance. See
[Buffalo's room](../bosses/review/X3-BlizzardBuffalo-details.md) and
[X3 camera transitions](../parity/x23-movies/README.md#x3-camera-limit-transitions).

## Interrupted crossings and save continuation

A script may remove a door through the Kill input. During an automatic
crossing the panel normally returns control through the end of its closing
animation or a later hold timer. Removing it also removes that callback.
The packaged Penguin test reproduced a permanent freeze when Kill arrived
during opening. X was still crossing, locked and unable to animate, and
the camera had no target.

Removing the active door cancels its hold, releases the indefinite sprite
freeze that included the panel, restores player collision and animation,
and resumes camera follow. It does not restore entry speed, report a
successful close or schedule a boss. A timed freeze owned by another
action keeps its timer and callback. A synchronous contact listener can
also remove the door before the acceptance checks finish. That path must
stop before reading the removed panel.

The following automated checks exercise packaged maps with muted output.

- `--penguin 2 --door-outputs` branches from the approach and the opening
  save. It checks contact cancellation, ordinary completion, restoration
  of the original activator, and Kill during opening, scroll and closing.
- `--room-doors` checks every intermediate panel. On the last crossing of
  each map it also saves after 24 scrolling updates, then restores and
  compares the remaining updates through 12 ticks after control returns.
  The X3/04 exit includes the 255-tick hold.
- `--blast-hornet`, `--wire-sponge` and `--flame-stag` repeat the scroll
  through room admission and the start of the boss descent. The X2 tests
  and the X2/00 floor panel also run with `--native-camera-bounds` to
  exercise the optional camera controller used for movie analysis.
  The default Sandbox module configuration is unchanged.

DoorReplay compares the restored initial sample and each subsequent
update against the uninterrupted XSharp run. It tracks door state,
camera scroll and follow, world bounds, effective and requested limits
when available, X's position, velocity, state and animation, control
locks, sprite freeze, encounter flags and boss presence and position.
These are deterministic save regressions. They do not qualify an
original-game movie for the full-scene parity registry.
