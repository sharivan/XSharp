# X1 Intro camera lock lifetime

Before this change all four lock entities were live from sample zero. The
camera could still follow X correctly because a resident lock only writes
limits while X is inside it. The discrepancy was in the invisible actors.

## Original dispatch

X1 USA Rev 1 (`c65216760ba99178100a10d98457cf11496c2097`) steps sixteen
16-byte event records at `$1D08..$1E07` in `$80:D39B`. Event `+$0A = 0`
dispatches through `$80:F59A` and `$80:F5E0` to `$81:F6AB`.

* The entering column reserves a record with phase zero. Its world marker
  is still in `+5..6` and `+8..9`.
* `$81:F6B8` promotes it to phase two. It looks up the stage through
  `$86:E4E2` and uses `+$0B` to select the region. The pointer and scratch
  words replace the position. The Intro regions at `$86:E646`, `$E650`,
  `$E65A` and `$E664` have horizontal bounds 2496–2559, 2560–2623,
  3360–3423 and 3424–3487, respectively. All have vertical bounds 256–400.
* `$81:F6DC` tests X against the region. `$81:F722` then compares its
  bounds with the updated scroll at `$1E4D` and `$1E50`. On either axis
  a maximum below scroll − 64 or a minimum at least scroll + 320 retires
  the record. The next column scan can reuse it.

## Engine and regression

With original slots enabled, the X1 Intro loader matches each exported
region to its native marker by rounding the center up to the next integer.
The placement changes while the world hitbox stays fixed. The highway
light, splitters and locks share the event pool. Restoring live locks by
their region index preserves holes left by previous events. A hand-authored
lock without a matching native event retains its configured lifetime.

The continuous seven-clip replay contains these intervals. The allocation
sample is included and the first absent sample is excluded.

| Region | Slot | Allocation | Initialized | First absent |
| --- | --- | --- | --- | --- |
| 0 | `$1D18` | 0:1855 | 0:1856 | 1:15 |
| 1 | `$1D38` | 0:1899 | 0:1900 | 1:33 |
| 2 | `$1D18` | 1:306 | 1:307 | 2:94 |
| 3 | `$1D28` | 1:344 | 1:345 | 2:138 |

`tools/parity/x1_intro_locks.py` compares occupancy, slot address, phase
and both marker coordinates including fractional bits. For initialized
records it resolves the index against `events/native.json` in the shipped
Intro level. The continuous replay matched on 9,342 samples, including
2,112 individual observations of locks (1,078 + 804 + 230). Empty sets
are checked too. This comparison does not claim equality of every scratch
byte or of other controllers in the event pool.

## Shared allocation and independent starts

Events `$15..$1A` (dynamic property lines) compete for the same free slots.
Their marker words are still valid after initialization. A previous record
can leave stale bytes in `+4` and `+7`, as seen at 3:0. These are not part
of the new line's position. Import reserves the matched line or lock before
restarting the visibility scan, then restores the last observed player side
for initialized lines. The pool copies one aligned 16-byte record per owner.

| Clip | 0 | 1 | 2 | 3 | 4 | 5 | 6 |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Lock observations after sample zero | 1078 | 804 | 230 | 0 | 0 | 0 | 0 |
| Line observations after sample zero | 1131 | 0 | 758 | 80 | 413 | 0 | 0 |
| Independent sample zero, both kinds | 0 | 2 | 2 | 1 | 0 | 0 | 0 |

All five observations at independent starts matched, including the holes
in the slot table. The continuous run matched all 4,494 observations.
Its complete gameplay CSV, including player state, camera and RNG, remained
byte-identical to the pre-change run.
At 1:0 the first two locks occupy `$1D18` and `$1D38`. At 3:0 the line at
(5024, 384) occupies `$1D28` with `$1D18` vacant. The focused C# cases
exercise both gaps, the last slot at `$1DF8`, the retirement boundary and
the resident fallback. Python tests reject a shifted slot, extra or missing
controller, swapped type, wrong phase or nonzero fraction.

## Record contents

`audit_camera_records` includes the placement and phase check, plus
[splitter side history](splitter-retirement.md#observed-side). The
five-byte WRAM event records follow 257 column offsets at `$7E:F800`.
The allocator at `$80:DD8F` stores the selected record's address at
`+$0C`. The verifier resolves that address to the exported event index
using `$FA02 + 5 × index`, including other event types in the numbering.
The mapped position, kind and parameter must agree with the live actor.

For initialized locks the verifier checks the region address and all
four runtime bounds against the table reached through `$86:E4FC`. The
selected `$86:ECD0` entry writes the bottom scroll limit to `$1E6E`.
Adding the 224-pixel viewport gives the trigger's world-space maximum Y.
The final scratch words at `+6` and `+8` must equal world scroll Y + 320
and Y − 64, respectively. The current scroll includes shake.

The seven-clip run matched on all 4,494 event observations across 9,342
samples. The comparison validates the semantic fields and the captured lifecycle
flags. It does not compare raw allocator memory. In pending locks and
dynamic lines, the dispatcher leaves bytes `+4` and `+7` from the previous
occupant, and the line test ignores them. Damage tests
flip each of the 16 bytes of an initialized lock and each of the 14
meaningful bytes of an initialized dynamic line. The light's independent
controller is outside this check.

## Retirement words

At `$81:F722` the first comparison uses horizontal scroll. An exit on
this axis leaves X + 320 at +6 and X − 64 at +8. Only the surviving
regions reach the equivalent vertical check at `$81:F747`. An exit there
leaves Y + 320 and Y − 64 instead. The pointer at +4 still comes from
the [stage directory](../native-camera-locks/x1.md). All 165 directory
words were checked against USA Rev 1, including the three references to
the final rectangle.

The first two regions retire on samples 15 and 33 in the second Bee
capture. The next two retire on samples 94 and 138 in the falling floor
capture. All four leave the horizontal pair. At sample 33, for example,
the departing region at `$1D38` stores `$E650`, `$0BC0` and `$0A40`.
The later [foreground edit](event-reservations.md) writes new integer
positions, leaving `$50` at +4 and `$0B` at +7.

[Managed cases](../../../XSharp.Tests/X1RegionRetirementTests.cs) exercise
both axes, a simultaneous exit, a newly admitted region, and reuse of
the vacant record. [The capture check](../../../tools/parity/test_x1_intro_foreground_edits.py)
compares the release words and the previous placement reference directly.
A vertical exit has synthetic coverage only.

## Checkpoint $0B in the shared event pool

In the [falling floor clip](2.json) the [highway light](highway-lifetime.md),
locks 2 and 3 and a vertical splitter already own the first four slots.
When camera left advances from 3389 to 3393 at 2:37, the scanner reserves
`$1D48` for type 2, ID `$0B`. The pointer `$FB06` at `+$0C` selects event
52 in the exported level. Its marker is (3649, 384) and its parameter
`$01` selects checkpoint 1 with activation `PastX`.

| Clip 2 samples | Slot `$1D48` | Respawn point at `$1F81` |
| --- | --- | --- |
| 36 | Vacant | 0 |
| 37 | Pending, phase 0 | 0 |
| 38–116 | Phase 1 after the first dispatch at `$81:FF22` | 0 |
| 117 | Released, marker and ID still present | 1 |

Lock 2 leaves `$1D18` at 2:94. The checkpoint keeps its original slot.
Player X goes from 3648.875 at 2:116 to 3650.34375 at 2:117. The
controller requires integer X **greater than** 3649. Recording the new
respawn point leaves the active camera limits intact.

[The checkpoint audit](../../../tools/parity/x1_intro_locks.py) matched
all 80 occupied records and all absences in the continuous run. It checks
the slot, pending state, marker, activation, target and trigger flag
separately from the 4,494 lock and line observations. The capture skips
equality with the marker and includes no independent start mid-reservation.
[Engine tests](../../../XSharp.Tests/StreamedCheckpointTests.cs) cover
equality, a full pool and restoring both phases before the camera rescan.
Hand-authored touch triggers stay outside this comparison.
