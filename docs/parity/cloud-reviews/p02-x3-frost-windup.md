# P02 · Frost Shield from launch to flight

The [tap clock](p02-x3-tap-clock.md) left 1,154 clocks at sample 220.
Three live tests exposed an earlier problem. On updates 168–170 the
trace stopped at the nested upload at `$00:872F`. The actual return
from the family call was `$00:F839`. Eleven other cases lacked a
windup record. The collector now pairs each call with the instruction
after its own JSL.

## Measurements from the US X3 program

The [dry shot](../native-code/x3/x3-frost-shield.md) takes its launch
offset from the player's pose. A missing offset keeps the old slot
position. The first launch sets the residency byte at `$1F64`. Each
upload advances `$A4` by eight. The last one clears the contact gate
before the countdown. Resident graphics skip all three requests.

| Sample | Body clocks | Event |
| --- | ---: | --- |
| 168 | 6,748 | Setup and request `$66` |
| 169, 170 | 3,060 and 3,046 | Requests `$64` and `$62` |
| 182, 183 | 1,814 and 1,200 | One queued command, then the same marker |
| 220 | 1,154 | Ordinary windup |
| 236 | 1,292 | Changed marker with no command |
| 238 | 3,614 | Install the flight script |
| 573, 574 | 4,896 and 1,192 | Reuse graphics and count down |
| 621, 643 | 2,308 and 4,768 | Two windups, then one transition |
| 653 | 3,614 | The second shot enters flight |

The material query, contact, movement, animation tick and visibility
retain their own intervals. The CPU tests in `test_x3_frost_windup`
cover launches in both directions, the missing anchor, offscreen
exit and each live transition. All command checks ran muted.

## XSharp validation

`X3FrostWindupClockTests` and `X3TaskClockCaptureTests` verify the
script installation, flags, queue and upload cursors and body costs.
The 133 Release checks including `X3FrostSubmissionOrderTests` passed
with both exports. Removing only `Windups` preserves all 5,541 prior
records. The CPU selection passed 91 tests.

The export covers 710 bodies. Through 733, the 213 bodies explain
273,032 clocks. The remaining gap is 1,080,728 clocks. Of the 721
ordinary updates, 364 now have zero residual, including 220 and 621.
This timing check uses measured actor inputs. The first independent
playback difference remains at 734.
