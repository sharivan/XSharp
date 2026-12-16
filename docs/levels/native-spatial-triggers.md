# Camera locks and dynamic splitters in X1, X2 and X3

The revision-pinned [source bytes](native-spatial-triggers-source.json)
retain bounded control spans for the same three ROMs as the
[native event root inventory](native-event-handlers-source.json).
This review covers camera event 00 and dynamic events 15..1A. Other type2
events, indirect extra actions and all placements still require review.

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

The native body also calls the shared event retirement helper after its
control dispatch. This span is retained but its complete helper behavior
is not established by this note. No live emulator setup was required for
this static review.
