# X2 Slidame trail pressure and field release

An occupied trail slot can stop one device early. The next body visit
clears a one-sided failure in the original game. The managed device
keeps a separate allocation flag through its return. The result changes
the number of fields launched with one or 17 trail slots available.

| Free trail slots | Visits | Trails left / right | Return | First stop mismatch | First field mismatch | Fields CPU / managed |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 0 | 42 | 0 / 0 | 146 | none | none | 0 / 0 |
| 1 | 46 | 1 / 0 | 150 | 107 | 150 | 6 / 0 |
| 16 | 74 | 8 / 8 | 178 | none | none | 0 / 0 |
| 17 | 75 | 9 / 8 | 179 | 139 | 179 | 6 / 3 |
| 18 | 75 | 9 / 9 | 179 | none | none | 6 / 6 |
| 38 | 75 | 9 / 9 | 179 | none | none | 6 / 6 |

## Comparison clock

The [body and device note](../native-code/x2/x2-actor-slidame.md) covers
the type 3 pair and its two small attachments. Visit zero accepts the
Intro placement (6528,688). The body reaches (6528,410) on visit 105.
The CPU runs the field and enemy scans before the small-object scan.
The small ID $05 creates both sides after their first possible enemy
visit. Their native phase and timer are still zero at the end of 105.
The managed constructor has set both to phase two with timer three.
All six cases agree on both positions and the two initial trail requests
on 106, including their success or failure.

The [controlled capture](../../enemies/native/slidame-encounter-source.json)
records this ordinary sequence at frames 1877, 1982 and 1983. Waiting
and retraction start on frames 2016 and 2056. This study uses visits
139 and 179 for those landmarks when 18 or more slots are available.
The pressure cases are separate experiments with prepared occupancy.

## Why one lost request matters

* $01:B252 increments bit zero of the device stop byte +$37 after an
  unsuccessful $00:DA97 request. A terrain stop on $3B goes directly to
  the shared wait without setting the bit.
* $01:AFAC reads the first device and ANDs the second flag. If bit zero
  is clear, $01:AFBF and $01:AFC9 clear both low bits before the devices
  advance. The full byte at $01:B3BF gates the record loop at $01:B3C3.
* With one free trail slot the right side fails on 106 and the left on
  110. The body erases the right flag on 107 and the left flag on 111.
  Both sides count down together from 40. The CPU launches three fields
  per side on 150 and the managed fixture launches none.
* With 17 free slots the last left request succeeds on 138 and the right
  fails. The left contacts terrain on 139 after the body has erased the
  right flag. On 179 both sides retract with timers 5 and 21. Only the
  managed right device suppresses its three fields.
* With zero or 16 slots both requests fail together, preserving both
  flags. All six tests agree on X, Y, trail counts, generation ordinals
  and the launch visit. `SlidameSideDevice.SlideOutward` sets
  `allocationStopped` on failure. `ClearFieldStop` changes
  `FieldStopped` only. The fixture checks that `FieldStopped` remains
  false through launch. `AdvanceActive` tests `allocationStopped`
  before `ReleaseFields`.

## Reproduction and limits

`test_x2_slidame_pressure.py` loads the X2 USA Intro foreground and one
real event. The probe holds the player at (6464,656), keeps the camera
at (6400,560) and drains per-visit presentation cursors. The six trials
copy the entire visit-105 state. The low two small slots already hold
attachments. The test temporarily reserves a suffix of the remaining
38 slots only while the enemy allocator can see them. Every actual
trail still gets its own small-object pass.

The .NET fixture calls the real test host's `AdvanceSlidameEncounter`.
It enables original slot limits, reserves two pool entries for the
native attachments and reserves the same suffix. It uses a translated
room with X reduced by 6272, the player's offset (-64,-32), camera
offset (-128,-128), solid stops at (160,400) and (336,400) and host
frame 51 on acceptance. Reported positions restore the X offset.
It supplies no original graphics or sound. Phase values use the
corresponding native codes. No trial models other actors competing
for slots, proves natural exhaustion, or measures post-launch damage.

The CPU tests also check all five placements, including 45 field
constructors and all ten directory words. They check exhausted side and
field pools separately and stop before the next affected dispatch.
Neither of those two shortages is required for this comparison.

Run `python -B tools/parity/native_slidame_pressure.py` against the
saved observations or add `--compare-managed` for a new measurement.
[managed.csv](managed.csv) contains the trial key followed by
visit, bodyX, bodyY, trails, leftState, leftX, leftY, leftGeneration, leftTimer, leftStop, rightState, rightX, rightY, rightGeneration, rightTimer, rightStop, fields. Coordinates are integer pixels and timers count
visits. Stop compares the native +$37 field gate with the managed
allocation flag. [comparison.json](comparison.json) records the
revision, input hashes and per-field differences.
