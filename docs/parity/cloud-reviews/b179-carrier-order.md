# R31 / B179 · Ganseki Carrier, the payload and the rear support

**The payload covers the rear support at every tested shared point in
X3 USA.** In the held rock pose there are 348 such points in each
direction. The rock wins 324 and the main body wins 24. The support
wins zero. A change to the support's OBJ priority alone leaves the
same winners. Moving it to the payload queue puts it in front at
exactly those 324 points.

## Reproduce the order

These are local calls with fixed player coordinates, no player sprite
and 16 reserved OAM entries. The ordinal depends on other submissions
in a live stage. The comparison uses the original level foreground,
not a screenshot or a reported movie frame.

| Stage and marker | Body | Resource set | Carrier and payload resources | Camera |
| --- | --- | --- | --- | --- |
| 7, event 1 | `$35/01` at (896,1840) | 0 | `$8A` and `$AC` | (768,1740) |
| 0, event 58 | `$35/04` at (5760,584) | 4 | `$8A` and `$31` | (5632,484) |

Stage 7 also has a rock carrier at (640,1840). The four entries in
stage 13 have parameter 2. The mine control here uses the intro dive.
Supply X at ±76 pixels from the placement and Y at +60. Take visit 0
as the first ordinary patrol or dive initialization. For each visit
clear the submission counts and advance `$09CC`. Run `$00:DC59`,
`$00:DCC0` and `$00:DB07` in order. The projectile enters the sweep
before both enemy records. The camera pass consumes their live fields
later, including writes made after submission.

| Part and slot | Group | Held rock / mine pose | Selector `+$12` | List and position |
| --- | ---: | --- | ---: | --- |
| Body `$0D18` | `$91` | 1 / 0 | 4 | `$07C0` first |
| Rock `$33/82` or mine `$1B/81` or `$1B/80` at `$0D58` | `$84` / `$32` | 1 / 0 | 6 | `$0800` first |
| Exhaust `$1818` | `$91` | cycling | 6 | `$0800` second |
| Support `$18/01` at `$1318` | `$91` | 12 / 11 | 8 | `$0840` first |

Pose is `+$17 & $7F`. All pieces use OBJ2. The rock and mine use
palette 5. Body and support use palette 4 in stage 7 and 6 in stage 0.
The support's facing follows the body. The two cargo attributes are
both `$2B` in these held controls.

## Witnesses before release

R is the first body visit that signals the cargo and support. Positions
below are screen coordinates in the isolated composition at R−1.
Each pair gives physical OAM index and CGRAM index, both decimal.
The first opaque candidate wins. Two mine pieces can cover the same
point.

| Payload and facing | R | X,Y | Opaque candidates in order |
| --- | ---: | --- | --- |
| Rock right | 10 | 133,100 | rock 53/212, support 62/207 |
| Rock left | 9 | 108,100 | rock 54/209, support 63/207 |
| Mine right | 50 | 101,100 | mine 44/210, mine 49/209, support 61/239 |
| Mine left | 50 | 150,100 | mine 44/209, support 62/238 |

The number of overlapping pixels changes even when the list order
does not. Each cell below is payload wins / main body wins. The
exhaust and support each win zero in this intersection.

| Facing | R−1 | R | R+1 | R+6 | R+12 |
| --- | ---: | ---: | ---: | ---: | ---: |
| Rock either way | 324/24 | 324/24 | 324/24 | 201/11 | 0/0 |
| Mine right | 221/88 | 223/88 | 245/88 | 246/8 | 0/0 |
| Mine left | 223/88 | 223/88 | 248/88 | 246/10 | 8/0 |

## Consecutive support and cargo visits

The [shared measurements](b179-carrier-overlap.csv) cover each visit
from the first draw with all four components through R+30. A row
identifies the stage, facing bit, age relative to release, support
pose and integer cargo position. The last three fields count winners
and check their exact screen positions. The checksum covers a 256×224
byte array in row order. A zero means the cargo or support was clear,
one identifies a cargo win and two a body win.

| Facing | First joint draw | Visits | Cargo wins | Body wins |
| --- | ---: | ---: | ---: | ---: |
| Rock left | R−7 | 38 | 5,266 | 341 |
| Rock right | R−8 | 39 | 5,591 | 364 |
| Mine left | R−44 | 75 | 10,318 | 3,834 |
| Mine right | R−44 | 75 | 10,326 | 3,818 |

The 227 visits contain 143 nonempty intersections. The rock clears
the support on R+12. A left-facing mine clears it on R+11 but covers
eight pixels again on R+12. A right-facing mine still covers 17 on
R+11 and clears it on R+12. Earlier sparse checks did not distinguish
these two sequences.

The first experiment extending the previous R+12 endpoint expected
phase 2 throughout and failed for both rocks. In the original,
`$08:CAF4` checks the animation end flag before advancing. The last
pose (15) appears at R+18 for a rock and R+24 for a mine. The following
projectile pass sets phase 4 at `$08:CB00`. The pose stays at 15.

The [managed test](../../../XSharp.Tests/X3GansekiCarrierLayerTests.cs)
uses the packaged art, observes the engine's draw queues and composes
the four parts from the indexed draw calls. Both allocation modes
must respect the same boundaries. Without slot limits the rock
support used to appear on visit 1, one visit before the original.
The [attachment](../../../XSharp.Enemies.X3/Enemies/Functional/GansekiCarrierShot.cs)
now keeps the initialization visit hidden in both modes. The original
`$08:CA35..4F` initializes its selector, queue and owner-dependent
state before the first visible update. The first joint draw occurs on
visit 2 with the rock and visit 6 with the diving mine. The dive begins
above the camera.

The comparison checks which component won each overlap. Separate checks cover
the palette witnesses at R−1, the ordering of all four draw calls and
the native priority changes. This test does not compare the entire
Windows framebuffer or establish the exact camera in the field report.

## CPU and device checks

* [Carrier](../native-code/x3/x3-actor-ganseki-carrier.md) `$3C:AB5B`
  (file `$1E2B5B`) selects 4. [Rock](../native-code/x3/x3-actor-rolling-rock.md)
  `$02:E2BD` (`$0162BD`) and mine `$07:C795` (`$03C795`) select 6.
  [Support](../native-code/x3/x3-pool-f8d8-18.md) `$08:CA37`
  (`$044A37`) selects 8. The moving projectile at `$08:CA01` uses 4.
* The [rock check](../native-code/x3/x3-shared-3cb0f6.md) compares
  unsigned absolute X distance against 72 before the shot test.
  `$3C:AD49/$AD52` set cargo `+$3B` and support `+$35` via the
  owner's two 16-bit links at `+$39` and `+$3C`. The dive uses
  `$3C:AEC6/$AECD`. These writes use M8 and X16. The cargo sees the
  request on R. `$08:CAE0` sees it on R+1 and advances `+$03` from
  0 to 2. The first pose change occurs at R+6.
* `$02:D65B` (`$01565B`) uses byte indexes for the selector and
  doubles the list count before storing a word pointer. The counts at
  `$EB..ED` are 1, 2 and 1. The [packer](../../../tools/parity/native_x3_object_order.py)
  runs `$03:8DA0` (`$018DA0`) through command setup and checks the
  CX4 output against projected entries. A counterfactual selector 6
  for the support makes it first in its tied list by sweep order.
* [Pixel checks](../../../tools/parity/native_x3_object_pixels.py)
  rerun the private resource workers and require each referenced tile
  to have been transferred. At R−1 raising only the support to OBJ3
  preserves the earlier winners. In mode 9 a synthetic opaque low BG1
  leaves OBJ2 visible. High BG1 covers it even when the covered support
  has priority 3. This controls the mask without assuming the BG tile
  at the unreported field position.

Run `python -B tools/parity/test_x3_carrier_order.py` with
`XSHARP_TEST_ROM_X3` set to the pinned image. The
[tests](../../../tools/parity/test_x3_carrier_order.py) cover
227 natural compositions and eight isolated order or priority changes.
They exclude HUD ink, unrelated actors, rotating priority, color math,
and full engine rendering. No observed frame establishes which
component the field report calls the dark rear foot.
