# X2 · Direct background tracking when a large object takes control

The CF-0 gate changes modes between two camera calls. Running the
ordinary half-speed background throughout the transition placed the
first idle position at Y=441 instead of 438, and missed the following
movement toward the actor's anchor. The return crosses a different tile
boundary on the idle visit.

## Caller and timing

* The initial effect selects routine $0A. $00:E078 enters $DF2A,
  bypassing the half-speed target calculation. The displayed position
  remains the target. The previous comparison position at +$22/24 may
  be older than that position.
* On the following visit $07:93D8 calls $00:E26D. With $1F3A clear it
  snapshots the current layer and supplies a one-use owner link at
  $1F42. The foreground then moves. $00:D228 forms each target as
  new foreground plus the owner's offset at +$12 or +$14 minus its
  coordinate at +$05 or +$08. It consumes the link before $CF2C.
* The normal and direct paths use the same signed movement limits.
  A distance below 16 reaches the target. From 16 through 263 the
  camera moves 16. Starting at 264 it stays 256 short of the target.
  The tile queue uses the old comparison position and this new result.

| Visit | Old Y | Target Y | New Y | Adjustment clocks | Background clocks | Posted bytes |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| First idle | 435 | 438 | 438 | 194 | 2,658 | 0 |
| Return idle | 439 | 442 | 442 | 194 | 36,512 | 160 |
| First owner | 438 | 2,080 | 1,824 | 614 | 65,844 | 296 |
| Return owner | 442 | 2,088 | 1,832 | 614 | 65,844 | 296 |

The values are intrinsic master clocks from $CF29 to $CF2C and from
$CF2C to $CF2F. Frame refresh, DMA and interrupt time are external.
The first owner also shifts X from 1156 to 1172 on each approach.
This difference in tile traffic occurs **after** the object loading
slot is idle. It cannot account for the extra decoder visit.

The [CPU controls](../../../tools/parity/test_x2_direct_background.py)
exercise an absent or inhibited owner and signed neighbors of both
thresholds. The [managed controls](../../../XSharp.Tests/X2DirectBackgroundTests.cs)
check the ordinary caller, the direct paths and their tile sizes. The
caller supplies the current registration and prior comparison words.
A registration is never inferred from a screen coordinate, a recording
or an elapsed delay.
