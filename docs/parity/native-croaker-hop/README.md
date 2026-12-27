# X2 Croaker Hopper hop timing

Each cell gives CPU / XSharp with visit zero at [body activation](../native-code/x2/x2-actor-croaker-hopper.md).
The companion appears on 1, the first decision runs on 2 and the selected hop starts on 3.
The first body movement of the double hop agrees at 14, even though its marker, velocity
and companion motion already differ. The single hop has a separate marker delay.

| Body X | Player ΔX | First rise of each arc | Landing poses | Companion moves | Companion leaves | Decision ready |
|---:|---:|---|---|---|---|---|
| 432 | 0 | 14, 45 / 14, 40 | 27, 57 / 28, 54 | 13 / 9 | kept / kept | 69 / 66 |
| 432 | -1 | 14, 45 / 14, 40 | 27, 57 / 28, 54 | 13 / 9 | kept / kept | 69 / 66 |
| 432 | 64 | 10 / 4 | 31 / 26 | 10 / 4 | kept / kept | 42 / 37 |
| 432 | -64 | 10 / 4 | 31 / 26 | 10 / 4 | kept / kept | 42 / 37 |
| 1416 | 0 | 14, 45 / 14, 40 | 27, 57 / 28, 54 | 13 / 9 | 67 / 62 | 69 / 66 |
| 1416 | -1 | 14, 45 / 14, 40 | 27, 69 / 28, 65 | 13 / 9 | kept / 65 | 81 / 77 |
| 1416 | 64 | 10 / 4 | 31 / 26 | 10 / 4 | kept / kept | 42 / 37 |
| 1416 | -64 | 10 / 4 | 31 / 26 | 10 / 4 | kept / kept | 42 / 37 |

## Two clocks behind a matching first displacement

* **Single hop.** With a target 64 pixels away and seed $0080, $07:A7B2 reads action 8.
  The CPU sets horizontal magnitude 384 and upward speed 768 on visit 3, then holds
  the position. The marker appears at the end of visit 8. The gate at $07:AAF4 accepts
  it on 9. The first gravity step on 10 moves the body up by 704/256 pixels. The host
  enters Airborne directly on 3 and integrates on 4. Both show the first marker on 8.
* **Double hop.** The CPU seeds a four-visit count on 3, decrements through 7, then
  selects pose 6 with velocity (±672, -512) in screen units of 1/256 pixel per visit.
  The marker appears at the end of 12. The companion runs later in that scan,
  sees the marker and moves on 13. The owner reads it on 13 and moves on 14.
  The managed pose 4 marker appears on 8, accelerating the companion to a first move on 9.
  The owner's four-update delay follows that marker. It launches on 13 and still moves on 14.
* **Second arc.** The first landing starts on 27 in the CPU and 28 in XSharp.
  At $07:AAC2 the CPU returns to the pose gate on 38. The new marker appears on 43.
  The gate advances on 44 and movement resumes on 45. The host goes straight from
  its landing sequence to Airborne and moves on 40.

Compare the position and vertical speed on visit 27 separately from the markers. At the flat
placement the CPU snaps Y to 948 and keeps a quarter pixel of fraction. The controller still
has Y=946.25. At the next decision the CPU's horizontal displacement is 70.875 pixels and
XSharp's is 78.75. Both signs reproduce the difference. This fixture exercises the collision
services of each runtime. It leaves the specific cause of the earlier CPU landing open.

## A change in the companion's fate

With the target at (1416,900), the wall at X=1440 stops horizontal motion in the first arc.
The second rise stays vertical. With the target one pixel to the left the child returns
on the CPU path, publishing reply 8 on visit 63. The owner reaches (1313.625,932.5) on the
lower floor. The managed child leaves on 65. The managed owner finishes at (1308.375,932.75).
The fixture retains contact, pose and motion differences together. A separate collision test
is needed to isolate a particular threshold.

## Controls and rerun

The direct cases use stage 02 events (432,948) and (1416,900), parameter 1, the original
foreground, fixed target Y equal to owner Y, seed 1 for near targets and 128 for far ones.
The comparison supplies an active scene in both runtimes. CPU tests also admit the eastern
body on tick 105 of the [stage weather run](../native-croaker-weather/README.md). The small-object
pass publishes 3 on 106. Both near-target paths then reproduce every measured actor field
through the next decision. The local controls omit other actors, damage and moving cameras.

The fixture uses TickCroaker with the original controller. It installs the tested terrain
classes in the two local windows. The CPU test checks every cell of those windows against the
expanded stage. Frame 13 without a marker identifies landing entry. Companion loss here means
exit from native phase 2 or a managed removal request. The actor slot can remain occupied
during cleanup. The [field comparison](comparison.json) includes the first differing visit per
field over the common interval and the final position for each separate endpoint.

The [managed rows](managed.csv) give the case ID followed by
visit, action, frame, marker, x, y, vx, vy, companion, childX, childY. Positions and velocities use 256 units per pixel with positive Y
downward. Inactive companion coordinates use zero. Use `python -B tools/parity/native_croaker_hop.py`
with X2 USA, adding `--compare-managed` for a fresh assembly run.
