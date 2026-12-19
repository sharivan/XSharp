# X1 semi-charge presentation

The USA Rev 1 controller for projectile 1 selects assembly $0E. The
trilogy sheet already has all nine cells. Its shared sequence previously
advanced to the end of the five-entry firing animation halfway through
the X1 muzzle phase. That could leave the wrong image at the muzzle
without changing the simulated shot position.

## Clocks and origin

$81:A304 initializes the shot and sets its speed to six pixels per
dispatch in the selected direction. $81:A34A prepares the firing
script through $84:8F07 and advances it through $84:8EEA. $81:A377
also advances on entry to flight. The first two-tick cell therefore
appears for one update on the first cycle. $81:A3D9 installs the impact
script on its own dispatch. A contact can already have selected state
8 while the old image is still on screen. The verifier distinguishes
the phases using the script cursor at +$14 instead of inferring a pose
from the state byte.

| Phase | Script | Displayed cells by update |
| --- | --- | --- |
| Muzzle | $AF:AB41 | 0 0 1 1 2 2 3 3 3 3 |
| Flight | $AF:AB52 | 4 5 6 6 5 4, then repeat |
| Impact | $AF:AB60 | 7 7 8 8 8 8 7 7 7 7 |

The last two cells use images 0 and 1 with the impact tile source.
The X1 render path selects a cell from the projectile age or impact
countdown. Rendering alone cannot consume a tick. The X2, X3 and
custom profiles keep their existing sequences. The gameplay collision
boxes remain separate from sprite rectangles.

$8D:8606 supplies the seven OBJ assemblies. The atlas removes transparent
margins. The flight pivots in the three crops are (4,11), (4,6) and
(3,10). The renderer retains the untrimmed OBJ origins for the visibility
test at $80:D76A. An OBJ starting at column 255 is rejected as a unit.
For example, at update 1568 in the first clip the origin is (251,91).
Only a seven-by-eight fragment of the tall flight cell is submitted.

## Verification

The continuous transfer-timed run checks the identity, fractional
position and draw flag of each occupied buster slot at $1228–$1427.
It also checks signed velocities with the existing motion comparison.
For the semi-charge it compares the active phase, source rectangle,
pivot and mirroring of each submitted part in draw order. A hidden shot
must retain its slot without submitting a draw.

| Clip | Buster slot observations | Semi-charge | Semi-charge draw flag |
| --- | ---: | ---: | ---: |
| First Bee Blader | 1,322 | 110 | 109 |
| Second Bee Blader | 439 | 40 | 39 |
| Falling floor | 387 | 40 | 39 |
| Jamminger | 183 | 80 | 78 |
| TAScar | 201 | 61 | 61 |
| Cars before Vile | 304 | 0 | 0 |
| Vile | 73 | 0 | 0 |
| Total | 2,909 | 331 | 326 |

Run `python -B tools/parity/test_x1_intro_buster.py` with
`XSHARP_TEST_ROM_X1_REV1` and `XSHARP_TEST_X1_INTRO_VIDEO`. This
checks the native assemblies, duplicate slot ownership, the contact
transition, right-edge clipping and a clear video sample of each cell.
All 2,529 opaque pixels in those nine samples match in RGB555. The first
movie supplies the nine updates 920, 922, 924, 926, 930, 931, 932,
1190 and 1192. Compare against the next video sample after each update.

This establishes the atlas mapping for the sampled right-facing shots.
It does not establish equality of the final composed scene. A separate
scan of 284 on-screen projections without a held update found 4,649
differences out of 72,652 projected pixels across 73 samples. Those
comparisons paste individual shots over the final native picture and
do not resolve occlusion or palette effects. They remain outside the
pixel-equality claim.
