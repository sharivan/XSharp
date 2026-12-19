# Bomb Been carrier and child slots on the highway

The reference is USA Rev 1 (SHA-1 `C65216760BA99178100A10D98457CF11496C2097`), [falling floor clip 2](2.json), BSNESv115+. Samples below are zero based. The normal-speed and stepped runs agreed on WRAM. Sample 829 repeats a dispatch, so the fuse runs on actor updates.

## Carrier

The carrier uses the enemy bank starting at `$0E68`. The native code
dispatches before testing retirement, collisions and draw eligibility.

* `$82:9F8D` selects a horizontal velocity of 320 subpixels per update
  toward the player's integer X. Equal X selects left. Initialization
  leaves position unchanged. `$82:9FE4` integrates only during flight.
  The 90-update decision uses `$84:AC35` with mask 3. The first attempt
  always attacks without advancing the RNG. Later attempts allow at
  most two consecutive attacks or waits.
* `$82:A0BC` compares integer X against the two tables at
  `$86:CAFE` and `$86:CB02`. The Intro corridor is
  `$0F80 < X <= $12E0`. A nonzero stage selects
  `0 < X <= $05A0`. Outside that interval the carrier sets VX to zero,
  sets upward speed to one pixel per tick and switches to phase 10.
* `$82:A00E` opens the bay in three eight-update intervals. VX stays
  stored while X stops advancing. Scripts `$AF:B650/B65B/B666` cycle
  images 0–2, 3–5 and 6–8 at one update each. At the last interval the
  carrier records the sign of player X minus carrier X. The aim applies
  to the entire salvo even if the player crosses underneath.
* `$82:A040` issues the first bomb on the next update, then after 24
  and 48 more. Allocation failure at `$82:A048` branches to `$82:A084`
  to close the bay, just like the third release. `$82:A091` changes the
  script every eight updates and advances it on the selection tick.
* `$84:9B43` reads the previous submission flag before `$82:80B4`
  decides visibility for this update. An offscreen carrier can still
  tick, hold its slot and launch another bomb.

Clip 2 contains 235 initialized records across 224 samples, alongside
six pending births. The carrier initialized on 619 opens on 710, changes
image groups on 718 and 726, latches right on 734 and launches on 735
and 760. Its X remains `$1140.05` while VX stays at –320. Samples
752–773 have a cleared draw flag. These samples cover the first two
launches. The third launch, recovery, slot exhaustion and turns at the
corridor edges have [separate tests](../../../XSharp.Tests/BombBeenCarrierTests.cs).
The [replay comparison](../../../tools/parity/x1_bomb_carrier.py)
checks initialized records by position, velocity, HP, phase, active
timer, decision history, aim and salvo when active, image and visibility.
The uninterrupted `transfers0` run matched all three carrier checks on
224 of 224 occupied samples, including the offscreen release on 760.

## Carrier pixels on the falling floor

Assembly $24 resolves through `$8D:8BBB`. The wing tip on poses 2,
5 and 8 uses tile $23 at (+18, −9) in `$8E:A7F2`, `$8E:A885` and
`$8E:A924`. The old pose 8 had only three of the seven opaque texels
from this tile. During precache the engine reuses the two missing
columns from pose 5 on the temporary texture. The PNG is unchanged.
All nine prepared poses now account for the same 4,254 opaque texels
and palette indices as the static composition of graphics page $21.
Two opaque sky-colored pixels per pose have no match in the indexed
palette and correctly remain transparent.

The normal-speed [clip 2 reference](frame-advance-falling-floor.json)
shows the four white wing pixels at offsets (+19..20, −5..−4) on
samples 728, 731, 734, 737 and 740. For example the next displayed
image, 729, has RGB555 (23, 23, 27) at (19..20, 11..12) after the
highway subtraction of (7, 7, 3).

`$80:D76A` rejects an OBJ starting in the final screen column. The
carrier uses the composed frame until a part reaches that column.
Some native rectangles overlap. Cropping at their seams prevents the
already composed wing from showing through an adjacent part that
still draws. This removed 9, 6, 7, 2 and 9 unwanted pixels on samples
404, 468, 665, 672 and 804 respectively, without erasing the rest of
the column.

The [pixel regression](../../../tools/parity/test_x1_bomb_pixels.py)
uses the ordered normal-speed image hashes, camera and slot coordinates,
highway light level and flash palette. With `XSHARP_TEST_X1_INTRO_VIDEO`
set to the directory containing `2/normal`, run
`python -B -m unittest tools.parity.test_x1_bomb_pixels`.
It counts each visible carrier submission once, omitting repeated
logic samples and fully clipped poses. Of 195 on-screen submissions,
187 match at every projected opaque pixel. The other eight include
foreground or weapon overlays in the original video.

| WRAM sample | Carrier slot | Differing pixels | Visible overlay |
| --- | --- | ---: | --- |
| 408 | $0E68 | 42 | Roadside light pole |
| 481 | $0E68 | 13 | Shot across the palette flash |
| 482–486 | $0E68 | 56, 45, 55, 46, 26 | Impact spark |
| 674 | $0EA8 | 6 | Blue projectile |

The raw total is **71,181 of 71,470 pixels**. The test keeps all 289
differences in the counts and checks their distribution by sample
and slot. This compares the isolated carrier projected onto the
recorded view. It does not establish compositing order or GPU output
for the whole scene.

## Allocation and motion

* At `$82:A040` the carrier checks its timer. `$82:A044` calls `$82:8358` to acquire a 64-byte child record. `$82:A04A..A068` marks the child, assigns its variant and type `$0B`, writes integer X at +5 and integer Y plus 10 at +8. The fractions at +4/+7 and signed velocities at +$1A/+$1C survive this allocation. Both records expose `$F4B8/$F4B8` on their birth sample.
* `$82:8C53` dispatches via the phase at +1. The next update at `$82:8C62` initializes assembly `$24` and image 9, gravity `$40` and the horizontal speed from `$86:C11F` (128, 384 or 768 subpixels per update, sign from the variant). The first motion is on the following update at `$82:8CA2`. It integrates movement, checks retirement via `$82:806E`, then resolves terrain via `$84:91BE`.
* `$82:8CB9..8CE6` changes phase on contact. It leaves both speeds in the record and stops integrating. These values persist through the explosion, release and subsequent reuse. The sign of native Y velocity is positive upward.
* `$82:80B4` updates the draw flag (+$0E) separately. Relative to the camera during the actor pass, the horizontal interval is `[-32, width+32)` and the vertical interval is `[-16, height+16)`. In clip 2 the first bomb is submitted on samples 736–758, the second never enters this window. The camera has already moved by the end of sample 758.

| Child | Allocated | Initialized | Floor contact | Contact X,Y (hex, 8-bit fraction) | Stored VX,VY | Blast starts | Vacant |
| --- | ---: | ---: | ---: | --- | --- | ---: | ---: |
| `$1428` | 735 | 736 | 756 | `114A.28,0149.98` | `0080,FB40` | 837 | 879 |
| `$1468` | 760 | 761 | 780 | `115D.28,0149.58` | `0180,FB40` | 861 | 903 |

## Fuse and blast

Phase 4 (`$82:8CE8`) samples support 12 pixels below. Phase 6 (`$82:8D1F`) probes 8 pixels to either side according to the horizontal flip. Losing support starts the blast immediately. Otherwise +$37 selects the stage and +$38 counts down the durations from `$86:C125` (40, 20, 10, 10). The corresponding scripts at `$AF:B676..B6B5` alternate floor images A/B or wall images C/D every 8, 4, 2 or 1 updates. Initial contact loads the first image. Subsequent stage changes consume one animation tick via `$84:8EEA` on the same update.

At `$82:8D72` the child issues sound `$23`, sets phase 8 and selects assembly `$25` with script `$AF:B6B8`. The ten images last 2, 2, 4, 6, 6, 6, 4, 4, 4 and 4 updates. `$82:8D5E` checks the terminal flag immediately after advancing the script and releases the same child slot. The optional X1 module supplies this assembly through the existing Sky Claw blast sheet. Without that module the generic explosion remains available.

[The integration tests](../../../XSharp.Tests/BombBeenBombTests.cs) check both launch records, the transitions of all four timers, animation selection through the 42 blast updates, visibility across the left fringe and velocities left on release. The trace covers 287 occupied samples, including both pending births. The images on the pending samples are stale. Both explosions are outside the viewport. This clip validates their script and lifetime but cannot verify their rendered pixels or the wall poses. The built-in Bomb Been atlas only supplies falling and floor images.
