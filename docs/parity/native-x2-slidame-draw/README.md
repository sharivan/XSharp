# B37 Slidame on the package actor layer

This is a controlled comparison with XSharp
`999a448e642383ac27becbd99b747a622864db12`. The [CPU and command
receipts](../native-x2-slidame-pieces/README.md) cover all five shafts
in the approved X2 USA revision. The same clocks and coordinate
system apply here. Time zero is the first controller visit.
An age with a plus sign counts from the end of the rise.

## Submission path

The reference checks in `XSharp.Tests/X2SlidamePresentationTests.cs`
authenticate isolated fronts and check selected script poses. To
exercise the actor layer the [managed control](../../../tools/parity/managed_x2_slidame_drawing.py)
combines two existing fixtures.

* `X2RoomGraphicsTests.PrepareRoomGraphics` supplies a memory device.
  In one mode `NativeObjectBank.OpenObjectAsset` falls back to the
  enemy assembly. In the other the test assembly is registered as
  an asset source. Both contain the original three
  `Objects/X2/Slidame*.bin` resources. The test verifies both copies
  against the pinned hashes in `build/StageEffectResources.targets`,
  the actual lookup result and the palettes installed in the engine.
  This mounted source is a stand-in for `XSharp.Assets.X2.dll`.
* `X2SlidameEncounterTests.LoadSlidamePlacement` loads the stage 00 or
  09 package and its foreground. The probe keeps the original marker
  and player coordinate with the player controller held. The fixture
  replaces the sprite sheet tables while preparing the player. Restore
  the two previously loaded front banks. The body uses the package
  definition's sequence indices, pivots and bounds with empty texture
  handles of the declared size. All 32 bounds are checked against
  CPU group $02. This tests body submission and row selection without
  decoding the body's PNG.

The movement helper `AdvanceSlidameEncounter` finishes all new
entities at the end of its loop and bypasses the render lists.
Reusing its loop for a draw would admit the side devices a visit
early. Instead, enroll the already initialized body as the first
sprite on its resolved layer. Run `CompleteGameplaySpawns`,
`AdvanceEntityControllers` and `AdvanceAfterCameraControllers`,
with pre/post callbacks, removal and the same controlled camera
as in the CPU receipts. These are the package's admission and
controller methods. No display frame, camera controller, player
motion, music or full stage loop is required. The control checks
the draw switch and gameplay actor layer and excludes the flash,
beam and alarm passes.

The input fixture enables original object slots. Ordinary engine
startup leaves that option off. The test uses both settings with
each asset source. It changes the setting before the encounter
creates either pool and checks the captured policy at $1818 and
$1518 when the fronts start to move. No other actors compete for
these slots.

`SnesColorComposition.DrawWorldActors` calls `Sprite.Render`,
`Slidame.RenderAnimation` for the body and `Animation.Render`.
The test captures the resulting `RenderSprite` arguments.
It identifies the exact frame by texture identity, checks the
selected palette by object identity, applies the actual mirror
transform and compares screen-relative, half-open bounds. The
front textures must pass the room fixture's opacity check.

## What changes on screen-bound commands

The four resource and slot-policy combinations agree in every
visit. The three palettes match all 16 words after the engine's normal five-bit conversion
and index-zero transparency. For the fronts, the two copies of
the assembly directories agree byte for byte with the counted
CPU records. That covers all 19 poses including offsets, size,
orientation, tile references and component order. A composed front
takes one managed draw call. It represents four, eight or nine
original components.

All 3,635 front commands match by pose, orientation, bounds and
relative order. This includes both unequal bank counts at event 82,
the 16-pixel shift at event 40, the 64-pixel upper passage at event
21 and the overlapping heights at event 56. See the [shaft
joins](../native-x2-slidame-pieces/README.md#shaft-joins) for each
separation. This control found differences in the attachments and
joints that move with the central body.

| Stage / event | Top visits | CPU submissions | Managed calls | Visits matching all poses and bounds |
|---|---:|---:|---:|---:|
| 00 / 56 | 321 | 4,002 | 3,982 | 179 |
| 09 / 55 | 370 | 4,149 | 4,129 | 228 |
| 09 / 40 | 391 | 4,212 | 4,192 | 249 |
| 09 / 21 | 391 | 4,494 | 4,474 | 249 |
| 09 / 82 | 428 | 4,464 | 4,444 | 286 |
| Total | 1,901 | 21,321 | 21,221 | 1,191 |

For each of the 70 additional lower views, the managed camera is
moved to the same offset on the measured visits of a fresh fixture.
It follows the upper prescription on intervening visits. The CPU
uses independent pre-visit forks. The 392 queued fronts agree in
all draws. Of those, 312 intersect the screen. The managed actor
layer also submits 70 bodies, 70 rotors, 140 side devices and 580
joints above the screen. That is 860 extra calls before clipping,
with no corresponding on-screen bounds.

## Why 142 top visits per event differ

* On the initial visit each side of the comparison submits body
  pose 8. The CPU also submits the rotor and mount, poses 1 and 14.
  The managed controller creates them on that visit, then admits
  them at the start of the next visit. The rotor and mount agree
  from that point onward.
* At ages +1, +5, +9 and every fourth visit through +33 the newest
  pair of joints is missing from the managed calls. This accounts
  for another 18 missed draws in nine visits. Existing pairs and
  both devices agree during that interval.
* The return from +75 through +206 contributes the other 132 visits.
  All joints alternate between poses 24 and 25 one tick late. The
  two poses have equal width and height and differ by one pixel in
  Y. Both last two visits. This moves an envelope on each odd age.
  The active pair also moves half a pixel early, so its integer X
  differs on the right at odd ages and on the left at even ages.

The last outward pair is in slots $1A58 and $1A78, representing
generation 9. Distances below are the absolute X offsets from the
body. The test compares signed values in both directions and keeps
all subpixels.

| Age | CPU distance | CPU pose | Managed distance | Managed pose |
|---:|---:|---:|---:|---:|
| +74 | 74 | 24 | 74 | 24 |
| +75 | 74 | 25 | 73.5 | 24 |
| +76 | 73.5 | 25 | 73 | 25 |
| +77 | 73 | 24 | 72.5 | 25 |

At +74, $01:E9E4 enters state $06 and $08:C677 spends one of the
two animation ticks. At +75, $01:E9FD writes the low velocity byte
and $01:EA06 enters state $08. The animation advances again. The
first X integration reaches $00:D9B6 at +76. The same distinction
applies when the next generation takes over. In
`SlidameSideDevice.cs`, lines 417–438, `SlidameTrail` returns
immediately after `SetOriginalAnimation(9)`. On its next update
the active generation moves before the ordinary animation tick.
The new script thus starts one tick late and each newly moving
generation spends its first half pixel too early.

## Independent interventions

The reference output above comes from the unmodified controller.
Three further fixtures isolate timing decisions. They run only
in the ephemeral test process. No engine source or assembly is
changed.

1. Admit the two `SlidameAttachment` and each new `SlidameTrail`
   through the engine's spawn callback, followed by `PreThink`,
   at the end of the after-camera phase. Their first controller
   update stays on the following visit. This tests the admission
   behavior in `BaseEngine.InitializeLateSpawns`.
2. Spend one additional animation tick on all 18 joints when both
   devices enter their inward phase at +74.
3. Keep the pre-update position for the first inward movement of
   each newly active joint. The test requires a signed half-pixel
   displacement before restoring that single position.

| Intro control | Different visits | Missing CPU bounds | Extra managed bounds |
|---|---:|---:|---:|
| Reference | 142 | 698 | 678 |
| Admission only | 132 | 678 | 678 |
| Animation tick only | 142 | 152 | 132 |
| First movement only | 76 | 632 | 612 |
| All three | 0 | 0 | 0 |

The joint clock alone removes many mismatched bounds but leaves
one displaced joint per return visit. Applying all three controls
together also matches every upper view at the four stage 09 events.
The result concerns the multiset of poses and rectangles. Order is
checked separately.

## Overlap and order

With timing aligned, the ordered lists still differ on 208 visits
per event. The CPU sends the side devices before the rotor. The
managed layer sends the rotor first. Both systems submit the
body first. This matters because smaller OAM numbers win on the console. In the
reference source, `XSharpDX9/Engine/DX9Engine.cs` lines 381–462
open and end an alpha-blended draw around each sprite. The test
checks the submitted order and leaves final blending unmeasured.

Counting a pair once when any of its projected components overlap
inside the 256 by 224 view gives 12,086 pairs across the upper
series. The device/rotor swap does not reverse any of those pairs.
A component's rectangular extent can contain transparent pixels.

| First CPU role | Second CPU role | Intersections |
|---|---|---:|
| Body | Rotor | 1,901 |
| Body | Mount | 856 |
| Body | Device | 310 |
| Body | Joint | 2,135 |
| Device | Joint | 3,850 |
| Joint | Joint | 1,685 |
| Device | Front | 1,301 |
| Mount | Front | 48 |

The actor definition calls its default row diagnostic grayscale.
The submitted body uses `X2.Slidame` in these tests. The indexed
body texture, mounted profile DLL, ordinary level streaming,
live player contacts, final composition with the foreground and
Windows output remain outside this result. A difference in the
reported white head cannot be assigned to a missing palette at
this boundary. The [contact tests](../native-x2-slidame-closure/README.md)
cover the ladder routes separately.

## Revision boundary

A source comparison with
`ec8ed7b1f05dcf0276c00523dfdbc5686c5e08a7`
found a defeat-time item roll in `Slidame.cs` and new lethal-hit
tests. The two controllers in `SlidameArt.cs` and
`SlidameSideDevice.cs`, the native animation reader and the
Slidame resource entries are unchanged. The shared pool helpers
gain active-slot queries. The color dispatcher adds Ostrich launch
handling. Other changed shared files include the player, package
loader and health or room-transition paths. The numerical results
above are from 999a448e. Defeat, capacity exhaustion and checkpoint
transfers require their own comparisons.

## Reproduction

Follow the [local build instructions](../native-field-controls/README.md)
for the pinned reference. Both `XSharp.Enemies.X2` and
`XSharp.Tests` need their normal three Slidame resources and
matching portable symbols. Set `XSHARP_TEST_ROM_X2` to the approved
USA image and `XSHARP_TEST_CLOCK_BUILD` to the directory containing
the build. Run the optional [CPU and drawing comparison](../../../tools/parity/test_x2_slidame_drawing.py) with

```sh
python tools/parity/test_x2_slidame_drawing.py --replay
```

The comparison uses 92 managed fixtures for 10,748 measured
visits, including the timing interventions. It checks 1,971 CPU
command sets and both outer joints at three ages in each shaft.
It also checks installed colors, component directories, animation
clocks and numeric drawing arguments. The control compiles
outside the checkout. No graphics or raw palette
records are written.
