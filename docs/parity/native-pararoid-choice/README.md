# X2 Pararoid S-38 detached jump selection

The first decision can match while the shared random state has already
diverged. Two separate inputs matter. A surviving component consumes draws
after the detached body update, and the body reads a different high byte
from the one stored at $09D7. The second recorded decision distinguishes
the two return values even with synchronized seeds.

## Comparison

The .NET fixture runs `PararoidS38FreeMotion.Advance` with the real
`RNG` class. Each first-window case begins at the recorded end of frame
19040 with seed 54069, logic counter 251 and script 7. The camera stays
at (3840,1792). The fixture uses the verified collision cells, the recorded
player X at the two facing decisions on 19123 and 19124, and a fixed X
of 3873 elsewhere.

* **stored** passes `NextValue` as in `PararoidS38Free.Advance`.
* **accumulator** changes only the body callback to `NextAccumulatorValue`.
* **emissions** adds the terminal $15/0A draw after the body on the 64
  indicated passes, still returning the stored word.
* **combined** uses that schedule and the accumulator callback.
* The two **second** trials start separately with the observed end state of
  19341, including seed 1948, logic counter 40, script 0 and cursor 3. They
  test the body callback with no surviving emitter.

| Trial | Visits | Different rows | First | Seed | Draw | Action | Y |
| --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| stored | 148 | 148 | 19041 | 148 | 1 | 0 | 0 |
| accumulator | 148 | 148 | 19041 | 148 | 1 | 65 | 54 |
| emissions | 148 | 1 | 19124 | 0 | 1 | 0 | 0 |
| combined | 148 | 0 | none | 0 | 0 | 0 | 0 |
| second-stored | 11 | 11 | 19342 | 0 | 1 | 11 | 0 |
| second-accumulator | 11 | 0 | none | 0 | 0 | 0 | 0 |

The pairs are CPU / managed. All values are decimal. The last column is
the signed upward launch speed on the **next** visit in 1/256 pixels.

| Trial | Frame | End seed | Draw | Script | Action | Launch speed |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| stored | 19124 | 958 / 12949 | 12734 / 12949 | 0 / 0 | 2 / 2 | 1024 / 1024 |
| accumulator | 19124 | 958 / 12949 | 12734 / 10645 | 0 / 6 | 2 / 6 | 1024 / 1280 |
| emissions | 19124 | 958 / 958 | 12734 / 958 | 0 / 0 | 2 / 2 | 1024 / 1024 |
| combined | 19124 | 958 / 958 | 12734 / 12734 | 0 / 0 | 2 / 2 | 1024 / 1024 |
| second-stored | 19342 | 17654 / 17654 | 5878 / 17654 | 6 / 4 | 6 / 2 | 1280 / 1024 |
| second-accumulator | 19342 | 17654 / 17654 | 5878 / 5878 | 6 / 6 | 6 / 6 | 1280 / 1280 |

At $01:C4A4 the body calls $08:CB42. XBA in the RNG leaves the low byte
of three times the prior seed in B. The body swaps it into A low at
$01:C4A8 and selects one of sixteen values with AND #$0F. At 19124,
$31BE and $03BE map to the same program. Omitting the 64-draw schedule
also gives a short jump with the stored callback, but produces a different
seed and can change the action when only the callback is corrected. At
19342, $16F6 picks action six while $44F6 picks action two.

## Native evidence and limits

The X2 USA [detachment capture](../../enemies/native/pararoid-s38-source.json)
uses checkpoint 3 in stage 01 and a controlled destruction signal.
`test_x2_pararoid_free.py` starts with the observed position, the pending
$0E dispatch and three surviving components. It runs the normal $00:98FB
draw, counter increment, ascending type 3 scan and subsequent small-object
scan. The fixture supplies player coordinates, original foreground and
initially empty small slots. Presentation queues drain between visits.
It reproduces all 16 checked body fields over 551 calls through 19591,
and the ten recorded body RNG sites and results using the ROM routine.

* The [emitter](../native-code/x2/x2-pool-f653-16.md) in $0F98 passes
  $04:908D on even $09CC. The first 148 end seeds agree without reseeding.
  The last request occurs on 19167, after the chassis clears in the same
  enemy scan. Peak occupancy is 12. Disabling the small-object scan fills
  all 40 slots, rejects the last 24 requests and selects script 4 at 19124.
  Disabling only the emitter selects script 6. The original path selects 0.
* On 19189 the reduced schedule ends at 40950 while the archive has 53436.
  Starting there, the test records **26** different end seeds and uses the
  last archived seed on the following visit at each such boundary. Their
  remaining producers are unresolved. Both compared windows have no such
  boundary inside them.
* The [body choice](../native-code/x2/x2-shared-01c48f.md),
  [ascent and landing](../native-code/x2/x2-shared-01c745.md) and
  [exit](../native-code/x2/x2-shared-01c55b.md) share the animation advance.
  The existing managed trace test supplies the captured return words. That
  proves a useful motion control while leaving the caller's RNG convention
  open. The managed probes above supply schedules and terrain directly.
  They do not measure host frame order, enemy pool occupancy or damage.

Run `python -B tools/parity/native_pararoid_choice.py` against the saved
results or add `--compare-managed` to remeasure. [managed.csv](managed.csv)
records the case followed by frame, tick, seed, draw, action, step, gate, script, cursor, right, x256, y256, horizontal, upward. Draw is -1 outside
the selection call, right is the facing bit and the last four fields use
1/256 pixel units. [comparison.json](comparison.json) records the revision
and source hashes.
