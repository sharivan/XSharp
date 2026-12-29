# P04 • Tornado Fang, from the two charged starts through release

The first disagreement with XSharp `999a448e` is a one-tick difference
in the firing timer at 784 and 1820. The first position error comes four
visits later. The stationary pose advances from 49 to 50 and the drill's
socket stays one pixel to the left. The two wall exits also lose a
contact each. Both ways of releasing the drill agree on the timing of
the final payment, the reservation and the next charge.

## Native control

The [four CPU probes](../../../tools/parity/test_x3_fang_release.py) use
the stage 01 foreground, X at (2495,1439) and a fixed camera. The first
sets phase eight, blink level one and both buster stocks to one, then
holds Shot. The other probes advance this charged drill to age 63 and
branch a copy. Each full step starts at $00:D98B and stops before
$00:DA08. The last probe enters $01:BEB4 directly with D=$10D8 and
M=8/X=8.

* The [player gate](../native-code/x3/x3-shared-04b7c5.md) at $04:B7F6
  reads only the six usable bits of $1FCA. Zero, one and 255 subunits
  all fail. With 256 or 512 subunits the new $17 actor starts and
  immediately reaches age one without a debit.
* The [sustain test](../native-code/x3/x3-pool-f7a8-11.md) at $01:AF60
  includes the fractional byte. $01:BEBA increments the byte age and
  $01:BEC4 calls $04:A556 every 64 visits, including the wrap to zero.
  Both 512 and 768 reach zero with the drill still attached. With 769
  subunits the remaining one keeps the drill active at age 65.
* Releasing Shot at age 63 or 255 skips both increment and payment.
  Empty energy skips the held check altogether. Both cancellations
  increment +$3E and select $0A. [$01:BF52](../native-code/x3/x3-tornado-fang.md)
  releases the four counts at $0A0D, $0A55, $0A9C and $1F35 one visit
  later. A successful projection alone reaches the $10 write at $01:BEF5.
* With action $08 and a left-facing player, $01:BED4 maps images 45
  and 46 to 40 and 41. Image 41 projects the drill at (+9,−16) with
  image 14. $01:BFC4 samples (+8,−16) from that socket even on this
  fall action. Moving the test origin down 64 pixels selects a solid
  cell. The resulting image 15 increments both $0A4F and drill +$3B.
  Substituting image 35 gives (−24,−7) and image 12 without that probe.
  The displaced sample is an isolated map query.

## Two input runs

The earlier [Tornado Fang check](../native-x3-tornado-route/README.md)
includes all charged slot records with the player's pose supplied to
the isolated controller. The [new check](../../../tools/parity/test_x3_catfish_managed_fang_release.py)
runs the managed X3 player and the charged weapon together. It starts
just before each admission, at 783 and 1819, with a free first weapon
slot, accumulated charge and arm upgrade. It imports the prior position
within a tile, facing, walking timer, logic clock, charge, energy, prior
pad and the nine retained bytes for fractions, script and velocity.
$04:BE53 supplies a local 20 by 13 grid of collision cells once per
entry. Only P1 input advances from there. Both windows use a fixed
camera and blank logical sequences, including six shooting ticks.

| Visits | Steps | Attached | Pending cleanup | Free |
| --- | ---: | ---: | ---: | ---: |
| 784–1225 | 442 | 418 | 1 | 23 |
| 1820–1910 | 91 | 64 | 1 | 26 |
| Both | 533 | 482 | 2 | 49 |

All 533 player positions, velocities, charge and stock fields, energy
and slot states agree. All 484 occupied drill records agree on both
velocity words, the retained script and ticks, age and graphics clock.
The raw exceptions below count overlapping fields. A gun query is
compared to the player's low seven image bits only while attaching.

| First visit | Field | Unequal records | Managed and native observations |
| ---: | --- | ---: | --- |
| 784 | Firing timer | 2 | 15 and 16, also at 1820 |
| 788 | Gun query and X | 67 each | 49 and 50 at the first error |
| 854 | Y | 12 | One pixel lower on wall entry |
| 1046 | Drill image | 2 | 12 and 15, also at 1126 |
| 1046 | Contact count | 157 | 147 and 148 initially, 204 and 206 by 1202 |

The timer in the fixture is `SHOT_DURATION - shotFrameCounter` while
shooting and $FF otherwise. `AdvanceWeaponFiringPoseClock` runs before
`X3TornadoFangWeapon.OnSpawn` attaches the new weapon. The first
`charge.Step` advances the drill without writing back to that clock.
Subsequent player updates already see the attachment.

`X3TornadoFangWeapon.TryAttachment` asks for `X3DrillGunPose` and the
weapon passes `PlayerOwner.WallSliding` as the contact predicate.
A separate observer leaves those calls intact. It selects
`MovementRequestPresentation`, then `X3StandingShotPresentation`, then
`WallSlidePresentation`, falling back to the current drill query.
It maps 45 and 46 as above, calls the managed attachment lookup and
retains the slot fractions. Its separate reservation starts active at
the known admissions, charges three units per 64 visits and checks
the current Shot input and remaining energy before each payment.

* At 1839 the request still carries 50 when pre-walking starts.
  The next four visits and the outgoing walk request at 1844 carry
  49. The socket query uses 13 throughout these six updates.
* At 1046 and 1126 the request still carries 41 while the player
  reports `FALL` and the drill query returns 35. Every observed image
  14 probe in these runs reaches cell $3B at the signed horizontal
  offset and 16 pixels above the socket. The observer consequently
  counts 206 contacts. The local grid contains only $00 and $3B.
  Secondary receivers, other collision values and debris allocation
  remain outside this projection.
* The observer agrees with all 482 attaching poses and all 484 occupied
  positions, images, contact counts and ages. It preserves the last
  projection during pending cleanup. Neither a replacement weapon nor
  a later recorded pose enters the player update.

| Cause | Last attached | Pending $0A | Free | Next charge check |
| --- | ---: | ---: | ---: | --- |
| Released at six units | 1201 | 1202 | 1203 | 1204, phase and counter zero |
| Held through empty | 1883 | 1884 | 1885 | 1886, phase two and counter one |

The timer reads 16, 15, 14 and 13 through both four-visit sequences.
These windows omit other actors, rendering and the preceding charge
build-up. General scene timing and the observer's behavior on other
terrain remain separate questions.

## Reproduction

Set `XSHARP_TEST_ROM_X3` to the reviewed USA image. The second module
also needs `XSHARP_TEST_X3_CAPTURES` for the private Tornado Fang
recording and `XSHARP_TEST_X3_WALL_MANAGED` for the directory of a
trusted .NET 9 test build of `999a448e`.

```sh
cd tools/parity
python3 -B -m unittest test_x3_fang_release
python3 -B -m unittest test_x3_catfish_managed_fang_release
```
