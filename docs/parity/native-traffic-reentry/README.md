# X1 highway traffic on a repeated camera crossing

Event 2 on stage 00 places the standard car at (383, 368). Its record
at `$85:82F3` is type 1, ID `$21`, argument `$05`. The
[controller](../native-code/x1/x1-pool-f3cf-21.md) compares integer
player X with integer car X **at dispatch**. Equality removes the car.

When a car has been admitted once, the placement flag at `$7E:FA0C`
stays set after both tested exits. The next scan therefore skips that
record. Compare a full pool at the initial crossing. No reservation means
no flag, and the same camera path can admit the car when capacity returns.

8 of 18 cases match through the second crossing. The player
columns give X at the scan and at the first callback. Calls and slots
are shown as USA 1.0 / recorded .NET. The final column gives the first
checkpoint with any differing field. A dash means no held slot.

| Camera | Case | Player X | Used | Calls | After callbacks | After recross | First difference |
| --- | --- | --- | --- | --- | --- | --- | --- |
| right | ahead | 382 / 382 | 0 | 1 / 1 | $1928 / $1928 | $1928 / $1928 | Match |
| right | equal | 383 / 383 | 0 | 1 / 1 | — / — | — / $1928 | 3 |
| right | past | 384 / 384 | 0 | 1 / 1 | — / — | — / $1928 | 3 |
| right | enter | 383 / 382 | 0 | 1 / 1 | $1928 / $1928 | $1928 / $1928 | Match |
| right | leave | 382 / 383 | 0 | 1 / 1 | — / — | — / $1928 | 3 |
| right | jump | 384 / 382 | 0 | 1 / 1 | $1928 / $1928 | $1928 / $1928 | Match |
| right | last | 383 / 383 | 30 | 1 / 1 | — / — | — / $1CE8 | 3 |
| right | full | 383 / 383 | 31 | 0 / 0 | — / — | $1CE8 / $1CE8 | Match |
| right | expiry | 382 / 382 | 0 | 192 / 192 | — / — | — / $1928 | 3 |
| left | ahead | 382 / 382 | 0 | 1 / 1 | $1928 / $1928 | $1928 / $1928 | Match |
| left | equal | 383 / 383 | 0 | 1 / 1 | — / — | — / $1928 | 3 |
| left | past | 384 / 384 | 0 | 1 / 1 | — / — | — / $1928 | 3 |
| left | enter | 383 / 382 | 0 | 1 / 1 | $1928 / $1928 | $1928 / $1928 | Match |
| left | leave | 382 / 383 | 0 | 1 / 1 | — / — | — / $1928 | 3 |
| left | jump | 384 / 382 | 0 | 1 / 1 | $1928 / $1928 | $1928 / $1928 | Match |
| left | last | 383 / 383 | 30 | 1 / 1 | — / — | — / $1CE8 | 3 |
| left | full | 383 / 383 | 31 | 0 / 0 | — / — | $1CE8 / $1CE8 | Match |
| left | expiry | 382 / 382 | 0 | 49 / 49 | — / — | — / $1928 | 3 |

## Checkpoints

0. Cross the placement column once. Rightward uses camera X 95 to 96,
   leftward 384 to 383. The camera top is 256 throughout. The first
   available slot carries fractions (144, 72) in 1/256-pixel units.
1. Complete any pending birth. Move the player to the dispatch position
   after the managed pre-think callback. Dispatch one car update, or
   repeat to retirement for `expiry`. Finish the removal if requested.
2. Put player X at 382, move the camera back one pixel and scan.
   In `full` release the last occupied slot before this scan.
3. Cross again in the original direction. Sample a pending birth
   immediately, before any further car callback.

## What the test isolates

- `$80:DD75` writes the placement flag after successful allocation.
  `$80:DDA7` copies the backlink into slot +$0C. The admission failure
  at `$82:F55C` and the later window exit at `$82:F5B9` both jump to
  `$82:8398`. This clears the header and visibility words only.
- `expiry` starts one pixel ahead of the player and continues with a
  stationary camera. The integer window starts at relative X = -96.
  The car advances by -2 pixels per update. Initial relative X is
  287 or 0. Reaching -97 or -98 takes 192 or 49 calls respectively.
- The harness checks the marker against both the exported event stream
  and the authored `prop_highway_car` in `X1/00.xlevel`. It reproduces the
  factory's `Place()` plus these scalar settings on an isolated
  `HighwayCar`. It runs the X1 camera observer, spawn completion, real
  car callbacks and the host removal method. Check `RetireForProximity`,
  `CameraEventSpawner.Scan` and the respawn flag when diagnosing a
  discrepancy. An active, previously accepted car is a control against
  duplicate reservations.
- The test keeps unrelated occupied slots inert and steps the player
  and camera explicitly. It does not assert that these coordinates are
  reachable by ordinary input. It excludes textures, rendering, scene
  reloads, later claims and collisions with unrelated actors. The
  standard model has no exhaust. For the damaged model's timing, see
  `test_x1_highway_emitters.py`.

The headerless [managed rows](managed.csv) follow the column order of
[native rows](native.csv). Slot zero means absent. Positions are absolute
subpixels, 256 per pixel. [Case details](comparison.json) contain the
controlled positions, placement flags, slot histories, per-field
differences and hashes.

Repeat with `python -B tools/parity/native_traffic_reentry.py`.
Use `--compare-managed` for a fresh .NET measurement and append
`--write` only to replace the recorded comparison.
