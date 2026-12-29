# Crystal Snail's exhaust rings (B169)

The bright mark on the rotating shell and the expanding rings have
different owners. This check follows the released rings. It uses the
two controlled stage-six approaches in the [original investigation](https://github.com/sharivan/XSharp/blob/f7c2dad8/docs/parity/cloud-reviews/b169-snail-jet.md).
The visit counters below start at the exposed idle state of each
approach. They are independent of the opening and life gauge.

## Where the ring begins

On the emission visit $07:C038 copies the boss's integer center into
a small-object slot. That slot retains its own two fraction bytes.
The boss then resolves its contact and terrain at $07:B696 and
$08:CD5E. Copying the center from the corrected boss put the last
rings too far from the ceiling and too far inside either wall.

| Visit in the controlled rush | Ring at release | Corrected boss |
| ---: | --- | --- |
| 32 | Y=677 | Y=677 |
| 64 | Y=549 | Y=550 |
| 66..78, even | Y=546 | Y=550 |
| 230, left | X=5406 | X=5410 |
| 230, right | X=5601 | X=5597 |

The body now records the source in the same action that requests the
effect. The slot allocator uses the recorded position and the two
existing fraction bytes. Collision, camera limits and the boss's
own pose still use the corrected position.

## What the player can see

The birth selects pose 42 and stays hidden. It runs in the small
pass after the body. Ages 1..8 submit poses 42, 43, 43, 46, 46, 47,
47, 47 in queue 6, behind the shell in queue 2. Age 9 releases the
effect. This matters even when all opaque points are covered. The
[first rise and dive controls](../../../tools/parity/test_x2_snail_exhaust.py)
check 51 births per heading. Nine are offset from the corrected body
and the first affected ring reaches the draw list one visit later.

[Managed placement and drawing](../../../XSharp.Tests/X2CrystalSnailExhaustTests.cs)
use the shipped foreground, the effect allocator and both slot modes.
The [earlier checks](../../../XSharp.Tests/X2CrystalSnailCaptureTests.cs)
also retire and reuse the slot. The controls isolate the release and
draw order. They do not establish full-scene coverage, the final GPU
image or a particular visit in the supplied images.
