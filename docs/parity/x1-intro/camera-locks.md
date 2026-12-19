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
controller, swapped type, wrong phase or nonzero fraction. The event check
excludes the highway light's own lifecycle and splitter side history.
