# X2 · Overdrive Ostrich blade lifetime and reuse

The [CPU test](../../../tools/parity/test_x2_ostrich_blades.py) starts stage
seven at checkpoint three with seed `$63D4`, waits for the real resource task
and keeps input neutral. Count the first ordinary `$D2=4` pass as t0.
The three body choices at 694, 911 and 1018 select volley, single, volley.
The fixture supplies the checkpoint, seed, foreground, presentation boundaries,
division response and synchronous CX4 completion. It measures CPU logic.
Device latency, image composition and a cold-start path to that seed remain open.

## Single projectile

The [single-shot routine](../native-code/x2/x2-shared-08fb12.md) allocates
`$1318` on t974. The projectile scan has already passed. Count t975 as visit
one. Replay its integer origin (5940,875), left facing, player (5944,939),
camera (5880,792). Both sides use the current magnitude before updating it.
The projection starts on visit eight. At `$08:FD3F` the CPU compares the
incremented word with `$0300`. A negative subtraction result falls through
to the replacement `$0500`. The historical `OverdriveBladeControl.Project`
and its test expect replacement when the increment reaches the threshold.

| Trial | Speed after visit 8 | First changed heading | First inactive visit |
| --- | ---: | ---: | ---: |
| 65C816 | 1280 | 33 | 37 |
| Managed | 641 | 55 | 64 |
| Managed with post-projection intervention | 1280 | 33 | 37 |

First different X visit is 9.
The intervention is a diagnostic trial in a separate controller instance.
After each flight visit it sets just the next magnitude to the CPU branch
result, preserving that visit's movement and all steering and culling.
Different columns in this trial are none.
Each trace lasts 96 visits, holding the retired slot still until the end.
No engine source or ROM code changes during either run.

## Reused slots

The [volley study](../native-code/x2/x2-shared-08fc4b.md) follows the first
impact at slot `$1398`. In the short reproduction the CPU checks actual
player overlap. The managed callback accepts only the observed visit 40.
Different display flags occur on visits 50.
At t852 the cleared CPU slot receives `+$0E=$81` again. The subsequent
`$00:D43F` read of its attributes confirms a presentation record with frame
20. Final pixels are unmeasured.

The second volley uses integer origin (5950,821) on t1108. Compare 16 visits
per child, five children per row. The first and third slots retain fractions
(2,161) and (0,128) in 1/256 pixels. Both sides start with integer positions
in the clean control. In the reused trial only the CPU starts with the observed
residues. In the supplied trial the test passes those same fractions into
`Initialize` directly. All trials use the same fixed camera and player.
The five final heights are in request order after column placement.

| Control | Integer position differences / 80 | Visibility differences / 80 | CPU Y | Managed Y |
| --- | ---: | ---: | --- | --- |
| clean | 0 | 0 | 723 / 723 / 723 / 723 / 723 | 723 / 723 / 723 / 723 / 723 |
| reused | 16 | 2 | 724 / 723 / 724 / 723 / 723 | 723 / 723 / 723 / 723 / 723 |
| supplied | 0 | 0 | 724 / 723 / 724 / 723 / 723 | 724 / 723 / 724 / 723 / 723 |

The standalone managed fixture tests the blade controller with body emission
arguments. Entity creation, real pool pressure and the managed frame of first
admission remain separate questions. The results distinguish handoff inputs
from internal movement. Horizontal relocation stores the integer word alone.

## Reproduction

Use the X2 USA image specified by `XSHARP_TEST_ROM_X2`. Run
`python -B tools/parity/native_blade_reuse.py` to verify the retained
observations or add `--compare-managed` for a new .NET run. The managed CSV
starts with the trial name and then `t phase x y frame remaining visible heading magnitude`. Position and speed
use 1/256 pixels. The phase column uses even native offsets and zero for an
inactive slot. `visible` is the CPU latch or the controller visibility flag.
