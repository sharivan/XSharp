# B169 · Crystal Snail floor clearance, plume and released rings

The closed shell leaves **two empty rows** above the original floor when
settled. The packaged XSharp frame leaves **three**. The center and terrain
correction agree. The first extra row comes from sampling the shell at zero
rotation. Moving the boss to close the entire gap would change the collision
and emergence positions.

The plume and the released rings have different clocks. The first ring
position error on this rush comes from taking the origin **after** the
ceiling correction. Its first submission is still behind the shell. The
four ring silhouettes and pivots agree on both headings.

[ENG-20261229-09](engine-feedback.md#eng-20261229-09) supplied no visit
number. The following two counters are local to the respective controls.

## Closed presentation

In X2 USA, Stage 06 event 125 places actor $1D at (5584,512), slot $0D18.
Freeze the camera at (5376,512). Start the slot wrapper at visit 0, complete
the room request on 1 and retain the original trajectory. Both sides of the
floor were queried through $08:CB60. At x=5584, y=703 has map word 94 and
material $00. At y=704 the word is 565 with material $3B. The material edge
also holds at x=5424.

| Visit | Original observation |
| --- | --- |
| 0–1 | The slot exists. No body goes to the actor queue. |
| 2–4 | Group $2F pose 2 uses the direct page. Centers y=512,519,524. The top of the view clips these submissions. |
| 5 | Center y=529. The first three completed bands publish angle 0. The accumulator has already advanced to 470. |
| 62–370 | The center waits at y=657 through the spin. The aligned page on 370 ends at y=672. This leaves 31 empty rows. |
| 385, 413, 437, 457, 473 | Five ground contacts at y=686. The collision radius is 17. The bottom sensor reaches y=703. |
| 473–503 | The final rebound has ended. All 31 visits keep y=686 and the angle-zero page. The accumulator reads 504. |
| 504 | Group $2E pose 19, center y=681 and radius 22. The sensor stays at y=703. |
| 627–689 | Raw +$27 rises from $81 to $A0 in steps of two visits. The shell had already opened. |

The actor still submits **nine 16×16 pieces** at rest. Their cell starts
24 pixels left and 24 pixels above the center. The bottom cell row extends
through world y=709. Most of the lower cell is transparent. The following
counts use the committed low and high OAM entries, before backgrounds.

| Page at (5584,686) | Opaque positions | Last world y | Empty rows before 704 |
| --- | ---: | ---: | ---: |
| Direct source, used as a control | 950 | 700 | 3 |
| Original aligned output, also at all five contacts | 1,020 | 701 | 2 |
| Managed frame 50, with or without the optional texture | 950 | 700 | 3 |

The literal source and the packed input agree before rotation. At angle
zero the CX4 reports sine 0 and cosine 4095 in Q12. For either axis the
source coordinate is `24 + (((destination - 24) * 4095) >> 12)`. It repeats
coordinate 24 on the positive side. Checking every opaque position and
palette nibble reproduces the device output. A managed identity transform
uses the original coordinates. The first fully visible sample of this
difference is visit 5. The two unsubmitted visits have no equivalent
on-screen anchor to compare.

## First rush and dive

Use the [B75 controls](../../../tools/parity/test_x2_snail_trail.py). Begin
at the exposed idle state. Hold the target at (5400,687) for a left launch
from x=5584 and (5608,687) for a right launch from x=5424. Keep the same
floor fraction 76, force the rush on visits 0 and 1, set the native draw
state to 31 and supply 31 to the managed controller. These controls reset
the visit parity independently of the presentation.

- At 11 and 12 the direct poses use vertical pivots 17 and 19. The launch
  at 31 changes to pivot 24. Through 81 the body has no integrated plume.
- On 32, $07:C038 positions a small object at the body's current integer
  center, before $07:B696 and the terrain pass. Its two fractions belong
  to the allocated slot. $00:D008 initializes it without a submission.
  The first rise velocity in world Q8 is (−99,+501) left and (+99,+501)
  right. The body is already moving up.
- On 33, slot $1818 submits four pieces centered at (5583,678) left or
  (5424,678) right. All 208 opaque positions fall behind the body. On 34
  the ring contributes 54 positions to the actor-only OBJ plane. On 40
  four rings contribute 60, 58, 226 and 14 positions in queue order.
- The request at 80 reads the ordinary page for band 0. Requests 81–82
  read the plume page for bands 1–2. Pose 3 is selected at 81, but the
  completed plume is present only on **82–84**. It adds 136 opaque
  positions. Relative to the center they lie at x=−23..−6 on the left
  control and x=+5..+22 on the right, y=+10..+23. The managed banked path
  shows frame 51 for these same visits. It uses the original 1,088-point
  input against 1,156 points after the zero-angle transform. With atlas
  creation withheld, frames 50 and 51 use the same 950-point crop.
- On 175–176 all three bands still show angle 188. The final partial
  request on 176 rewrites band 0. On 177–232 the command shows angles
  (164,188,188). The managed frame uses one rotation of 188. Against a
  uniform native 188 control the mixed page changes 13 opaque positions
  and 89 shared color indices. On 233 all bands agree again at 164.
- The first dive ring is born at 178. Its world Q8 velocity is (+425,−284)
  left or (−425,−284) right. It too is completely covered on first
  submission. The last ring submits through 238. No ring remains at 239.

### First position differences

`CrystalSnail.OnThink` applies the terrain result before
`CrystalSnailShot.Handle`. The latter reads `boss.Control.Position`.
The existing slot's fractions agree. The integer coordinate used by
`Allocate` is already clamped. Keep the pre-sweep coordinate for this
release when evaluating a change. The body itself needs the corrected one.

| Birth | Native origin | Managed origin | Subsequent draw offset |
| --- | --- | --- | --- |
| 32–62, even | Rising center | Same | 0 |
| 64 | y=549 | y=550 | +1 y |
| 66–78, even | y=546 | y=550 | +4 y |
| 178–228, even | Moving center | Same | 0 |
| 230 | x=5406 left, 5601 right | x=5410 left, 5597 right | +4 x left, −4 x right |

Each heading yields 51 births, 408 ring submissions and 51 retirements.
The hidden birth has native pose 42 and the managed initial frame 0.
Neither contributes to the draw list. Visible ages 1–8 use frames
42, 43, 43, 46, 46, 47, 47, 47. All four masks and pivots match after
undoing the direction flip. **336 draws per heading match the native
center and 72 retain the release offset.** On 65 the first affected
actor, $1838, submits at y=551 native and 552 managed.

As a separate control, change only the ring positions in the native
actor plane. Preserve each OAM mask and the measured order. On 64–67
there is no visible change in this plane. On 68 the translation changes
14 coverage positions and 18 additional palette indices. The wall
difference is initially covered too. On 238 it changes coverage at
71 positions. These are isolated position effects. No final screen
comparison, HUD overlap or interrupt-to-display latency is inferred.

## Reproduction and scope

From the repository root set `XSHARP_TEST_ROM_X2` and `XSHARP_TEST_CX4`
to the local pinned USA image and CX4 data ROM. The second command also
needs .NET 9 and `XSHARP_TEST_CA_SNAIL_BUILD` pointing to the local test
output with portable symbols, test dependencies and the Stage 06 package
available at the pinned source path.

```sh
python tools/parity/test_x2_snail_jet.py --replay
python tools/parity/test_x2_snail_jet.py --managed
```

[Native control](../../../tools/parity/native_x2_snail_jet.py) runs 692 entry
visits and two 293-visit rush tests. Stage 06 selector 8 at $2A:BA3D
provides the body and staging sources. It checks the $07:BE33 parameters
and actual source writes, then runs selected bands at CX4 PC $700. The
existing host hook at $08:E39B is retained. The test applies the six
192-byte transfer records to the corresponding local command results.
It compares $00:D25A and CX4 PC $000 with the independent piece predictor
on 142 selected visits, covering 478 submissions and 2,616 committed
pieces after the 24-slot reservation.

[Managed control](../../../tools/parity/managed_x2_snail_jet.py) checks
source hashes and symbols against
`ca446c283199bf107b5a92f8aff9a1259dec39bd`. The field comparison used a
private test projection with the revision's sheet and the verified
`CrystalSnailShell` bank built by `StageEffectResources.targets`. The
bank is required. A second atlas pass simulates an unavailable texture
by returning null. It does not load a second library. The checked
Crystal Snail sources are unchanged in the requested `18b2d013`.
The shared BaseEngine file changed in that interval for X3 armor
followers. No execution of that later binary is claimed.

The managed harness exercises the packaged sheet cropper, the terrain
fixture, the controller and the actual small-object allocator. It calls
the synchronization, effect and individual rendering methods in isolation,
recording 2,092 calls to the mock renderer. It excludes the stage loop,
player contact, scripted camera changes, audio and GPU composition.
Neither command writes images, device buffers or extracted game assets.
