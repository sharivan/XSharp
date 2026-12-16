# Camera locks and dynamic splitters in X1, X2 and X3

The revision-pinned [source bytes](native-spatial-triggers-source.json)
retain bounded control spans for the same three ROMs as the
[native event root inventory](native-event-handlers-source.json).
This review covers camera event 00 and dynamic events 15..1A. Other type2
events, indirect extra actions and all placements still require review.

## Respawn markers (type 2, event 0B)

The 78-byte handlers at X1 81:FF12, X2 01:FC64 and X3 3D:FF1D share
the same control flow. The checkpoint byte is 1F81, 1FB4 and 1FB5
respectively. Bits 0 through 5 select the point. Initialization rejects
points at or below the current one. Bit 6 selects Y instead of X. CMP
compares the event coordinate against the integer player coordinate.
ROR transfers carry into bit 7, then XOR selects the accepted side.

| High bits | Position that advances the respawn marker |
| --- | --- |
| 00 | Player X > marker X |
| 40 | Player Y > marker Y |
| 80 | Player X <= marker X |
| C0 | Player Y <= marker Y |

The side test precedes the camera retention check. It writes only the
respawn index. It does not request new camera limits or reload graphics.
XSharp also checks progression at delivery to prevent a stale waiting
marker from rolling back a later checkpoint. This is an engine safeguard.

The loader pairs the exported origin and point with the native event
record already carried in both project formats. It sets a semantic
`CheckpointActivation` and streams the marker through the camera bands.
Unmatched authored checkpoints retain their touch behavior. All 80 records
(20 X1, 32 X2, 28 X3) match the existing packages, including X1 stage 04
at (4192, 544) with parameter C1. No existing marker uses point bits 4 or 5.
The ROM and placement regression is in `test_native_event_handlers.py`.
`StreamedCheckpointTests` exercises all four sides, integer equality,
progression, camera retention and reentry. Movie timing remains open.

## X1 fortress gates (type 2, event 02)

The seven placements in decimal stages 9, 10 and 11 use 87:F797. The
exporter reads three foreground map words per row at 86:E41A, the maximum
camera origin at 86:E444 (add 256 for the right edge) and the signed
checkpoint byte at 86:E452. It exports these properties on
`logic_clear_gate`. Older packages are upgraded in memory only when their
native event, origin and old index match. Authored touch markers still work.

* 87:F7A4 checks the current checkpoint. An already-cleared gate sets the
  left camera bound to the next 16-pixel column and exits. Stage 9 uses FF,
  which bypasses this shortcut and leaves the respawn point unchanged.
* Otherwise the gate waits for all 15 enemy slots at 0E68..1227 to clear.
  Once clear the countdown runs independently of subsequent arrivals.
* 87:F7F1, 87:F829 and 87:F861 replace foreground maps at Y, Y+16 and
  Y+32 after 60, 70 and 80 updates. The final step releases the right
  camera bound and records the nonnegative respawn point.

The Python regression pins the routine and compares all exported rows
against the ROM. FortressCheckpointTests checks timing, occupied slots,
reentry, respawn and legacy loading. The engine also considers active
enemy actors without reserved slots. This approximation and the ordering
relative to boss retirement need movie validation. The 84:A4AB helper before
each write uses the shared small explosion and sound 23. Tests verify
three effect requests and their coordinates, not mixed audio timing.

## Camera region

X1 81:F69B, X2 02:EB1C and X3 03:DD76 dispatch initialization then check
the integer player origin against the selected rectangle. Right and bottom
are exclusive. Left and top are inclusive. No sprite hitbox overlap is used.
An accepted region writes the camera control timer (X1 1E52, X2/X3 1E62)
to 2. It then walks zero-terminated selectors, loading destination address
and value from the game's lock table. This happens on every admitted
update inside the rectangle, not only on entry.

CameraLockTrigger used OnStartTrigger, leaving an overlapping lock's values
in place when the player remained inside another region. OnStartTrigger still applies immediately on entry. OnTrigger now
reapplies constraints while touched. Box.Contains already implements the
same four edge rules and vector touching floors the player origin.
CameraConstraintObserverTests retains a failing-before/fixed-after overlap
case. Native update ordering among multiple simultaneous regions and the
timer's complete camera consequences remain part of the replay audit.

The exporter converts the original register writes into signed extensions.
Edges not present in the list retain their previous destinations. The
previous partial-request review remains applicable. Effective smoothing
limits and requested limits must be compared independently.

## Exported edge identity under review

A static diagnostic compared native write registers with the exporter's
signed-extension representation. The representation infers the destination
edge from the offset's sign relative to the trigger center. That loses edge
identity if a native minimum is equal to or beyond the center, or a maximum
is behind it. Confirmed source-table examples in the pinned revisions:

| Game | Stage | Parameter | Native edge | Value | Exported delta |
| --- | --- | --- | --- | --- | --- |
| X1 | 02 | 00 | minimum Y | 512 | 0 |
| X2 | 02 | 01 | minimum Y | 768 | +112 |
| X3 | 01 | 0E | maximum camera X | 2304 | -120 after adding 256 |

The X3 world maximum should be 2560, retaining the maximum-X identity.
A zero extension currently selects the engine's right edge. Positive Y
selects bottom and negative X selects left, so these require an explicit
edge representation and regenerated packages. The exporter now emits explicit optional MinimumX/MaximumX/MinimumY/MaximumY
world limits. Null leaves that edge unchanged; legacy extensions remain supported.
The engine sends the original edge mask and scalars to camera policies. The
editor uses the same limits and permits them to lie beyond the activation
center. It still enforces the viewport minimum when an author resizes a region.
The generated-map test compared all available native camera records in
all 41 regenerated maps with their exported edge identities and values
(165 X1 placements, 312 X2 placements and 405 X3 placements).
Runtime packages, the demo alias and editable snapshots were regenerated
using tools/levels/regenerate_levels.py. The diagnostic also found
unreviewed X1 stage-11 entries; they are not counted as verified problems.

## Editor preview and package validation

The preview tests camera locks with inclusive left/top and exclusive right/bottom
edges. Movement along an excluded edge does not enter a lock. A swept segment
still detects thin regions between pointer samples. At the endpoint, locks are
applied in placement order, including previously occupied regions unless
`ReapplyWhileTouching` is false. This lets a surrounding lock reclaim its limits
when the pointer leaves a nested lock. The dynamic splitter preview also excludes
the far end of the activation span.

The regeneration validator compares each type 2 selector `$15..$1A` against
its exported dynamic splitter, including coordinates, orientation, resource,
both direction values and multiplicity. The 2026-12-16 check matched 147 X1,
162 X2 and 167 X3 placements in 41 packages against the retained event inventory.
This verifies the mapping. It does not measure activation timing or reproduce
native actor slot order in the editor.

## Splitter state

All six dynamic events share a body in each game. Entry is X1 83:FD7B,
X2 01:FD1F and X3 39:BF8D. Initialization records the side in local state
02. It does not immediately load either resource. Subsequent updates compare
the integer player coordinate with the event coordinate using a signed
16-bit subtraction. A negative result is the backward side. Equality is
forward. A side transition updates the latch and dispatches by event ID.
The low subtype nibble selects forward, the high nibble backward. The
three handlers set object graphics, background graphics or palette.

XSharp's integer/equality convention and nibble translation agree with
these comparisons. Its SplitterTrigger checks current and immediately
previous player positions during touching. The original remembers the
last observed side in the event instance. These differ when a trigger
initializes or becomes active after movement, or observation has a gap.
SplitterTrigger now retains a per-activator observed-side latch. Entry
establishes its baseline, repeated same-side observations do not fire, and
leaving the region discards that baseline. Automated tests cover vertical
and horizontal crossings, equality, multiple position corrections, return
to the region and independent activators. The host's finite touch region,
native event allocation/retirement region, complete teleport/respawn cases
and output ordering still require movie-based comparisons before claiming
complete parity. CheckpointSplitterTrigger is a separate engine convenience
and is not proof of the native checkpoint event's semantics.

## Dynamic splitter lifetime

The three dispatchers call the side routine before the camera test. A carry
clear skips the rearm call. The latter clears the placement byte in bank 7E
when the placement pointer at offset 0C is nonzero, then clears local state.

| Game | Dispatcher | Camera test | Rearm |
| --- | --- | --- | --- |
| X1 | 83:FD7B | 82:806E | 82:8387 |
| X2 | 01:FD1F | 00:D813 | 00:DB4B |
| X3 | 39:BF8D | 02:D58A | 02:D917 |

Both unsigned 16-bit comparisons must pass to retain the instance.
The X test is event X minus camera left plus 64 below 384. The Y test is
event Y minus camera top plus 64 below 352. This gives the standard 256 by
224 viewport a 64-pixel margin with exclusive right and bottom edges.
The loader matches the retained type 2 events 15 through 1A by position,
axis and resource kind. This works for existing and regenerated packages.
The camera scanner activates the placement. While active, the player side
is sampled independently of the finite touch box, including the final
update before retirement. Ordinary touch outputs retain their geometry.
Custom view sizes use the engine live box. Unmatched authored splitters
retain the original touch-driven behavior.

The ROM checks in test_native_event_handlers.py pin both helper spans and
dispatch order. StreamedSplitterTests exercises crossing, retirement and a
fresh baseline after camera reentry. This is static and simulated evidence.
Live movie timing remains to verify.

## Package graphics switching

Level loading and graphics device reset prepare one CPU atlas per layout and
distinct snapshot, with palette bindings shared through the engine cache.
Selectors that alias the same snapshot share the prepared layers. Changing a
selector updates existing texture rows only when the indexed pixels differ.
This trades additional loading work and resident CPU memory for removing
archive reads, entity preparation and new texture allocation from a crossing.

LevelReaderTests checks different pixel and palette values in a synthetic
archive, including two aliases and return to the base. Its imported-level
test starts at the last listed state, cycles all available selectors and
checks both texture identities, pixel buffers and the foreground palette on
return. The 2026-12-16 inventory had 1,701 states across 41 levels with 176
distinct per-level snapshots including the base. These are memory texture
checks. They do not establish real driver latency or the correct original
frame for a given selector change.

The geometry uses stable map IDs across all snapshots. If the first map is
visible in even one variant, the layout reserves transparent slot zero in
every variant, including when starting at a checkpoint with a transparent
first map. If every variant starts transparent, native 1,024-map layouts
keep their full capacity. Runtime preflight rejects changes to the ranges of
map IDs. The transparency regression uses a synthetic palette change.
