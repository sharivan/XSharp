# B307 · Both factory chute outputs can become platforms

The shooter becomes a platform **before the press reaches the belt**.
Its first shot can still escape. The other output supports X even on the
way down, loses that support during its rebound and allows a wall kick
from either side on the belt. Both compressed variants put the player's
standing origin at the same height despite their different actor origins.

This extends [R160](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/docs/parity/cloud-reviews/field-reports-2026-12-29.md#r160-factory-ceiling-chute-actors-b307)
and the [timer](../native-code/x1/x1-event-1c.md),
[surface](../native-code/x1/x1-shared-879d6a.md),
[shot](../native-code/x1/x1-shared-879e3f.md) and
[press](../native-code/x1/x1-actor-compressor.md) analyses with six
CPU runs on the original stage 04 foreground. X1 USA 1.0, SHA-1
`449a00631208fbcc8d58209e66d0d488674b7fb1`. Coordinates, visits and event indices are decimal.
Address pairs give SNES bus and headerless ROM offset in hex.

## Bind the emitter to type 2

The [packaged stage](https://github.com/sharivan/XSharp/blob/8a7af9301c118ab7fd0a0ed2444e5d8aa37d093b/XSharp.LevelSandbox/Assets/Levels/X1/04.xlevel) at `8a7af9301` has the original
rows in `events/native.json`. In `entities/entities.json`, the four presses
use `original_object` ID 57 and parameter zero. There is no entity origin
at any of the three chute coordinates below. Verify admission separately
from the data export in the host. A fixed type 3 placement would bypass
the random draw, the occupancy rules and the independent source lifetime.

| Chute | Bus / offset | Origin | Press | Bus / offset | Origin | Camera X | Player X |
| ---: | --- | --- | ---: | --- | --- | ---: | ---: |
| 55 | `85:906E` / `02906E` | 4464,265 | 56 | `85:9076` / `029076` | 4576,263 | 4384 | 4400 |
| 57 | `85:907E` / `02907E` | 4720,265 | 58 | `85:9086` / `029086` | 4818,263 | 4640 | 4656 |
| 60 | `85:9096` / `029096` | 5072,265 | 59 | `85:908E` / `02908E` | 4978,263 | 4928 | 5136 |

The other six type 2 `$1C` rows have Y 523 and parameter 3. The three above
have parameter zero. The belt below row 60 carries left toward row 59.
Press 61 at X 5232 lies on the other side of the chute.

For each pair the original directory builder and two controlled right-edge
crossings claim the source records in ascending column order. The press
occupies `$0E68` and the emitter `$1D08`. Their `+$0C` links point to their
own five-byte records under `$7E:FA02`. Hold the listed camera X, camera Y
256 and player Y 400. On t−1 the press and event initialize. On t0 the
event allocates `$0EA8` with ID `$2A`, no source link and phase zero.
The regular sweep has already passed. On t1 the child initializes.
The two supplied `$0BA6` words `0102` and `0100` become `0305` and `0303`
through `$84:9086`. Their bit 1 selects parameter 0 (8 HP) and 1 (12 HP).

## First child through release

Each t counts one `$80:D267` through `$80:D2AC` window. The landing column
marks entry into rebound `08`. The next eight visits execute the rebound.
Only variant 0 next spends 53 visits in phase `04`. The belt column gives
the visit entering `06`. Pressure starts the press tremor, conversion changes
the child's descriptor and impact is the later press-to-floor contact.

| Row/variant | Landing t at X,Y | Material | Belt t | Shot t | Pressure t | Conversion t | Impact t | Leave belt t at X | Enter `0A` t | Free t at Y |
| --- | --- | --- | ---: | --- | ---: | ---: | ---: | --- | ---: | --- |
| 55/0 | 34 at 4465,416 | `38` | 95 | 119, 222 | 193 | 232 | 235 | 423 at 4652 | 438 | 484 at 546 |
| 55/1 | 33 at 4465,409 | `38` | 41 | — | 185 | 223 | 227 | 421 at 4655 | 436 | 484 at 545 |
| 57/0 | 29 at 4721,384 | `38` | 90 | 114 | 160 | 195 | 198 | 418 at 4908 | 440 | 485 at 546 |
| 57/1 | 28 at 4721,377 | `38` | 36 | — | 152 | 185 | 190 | 416 at 4911 | 438 | 485 at 545 |
| 60/0 | 29 at 5071,384 | `37` | 90 | 114 | 150 | 185 | 188 | 354 at 4915 | 376 | 421 at 546 |
| 60/1 | 28 at 5071,377 | `37` | 36 | — | 143 | 176 | 181 | 353 at 4912 | 375 | 422 at 545 |

All six leave the belt through phase `02`, encounter material `33` and
enter `0A` with `$1F96` bit 6 clear. The final Y leaves the padded camera
range ending at 543. `$82:8398` clears child activity and phase. The
[terminal particle path](../native-code/x1/x1-pool-f3cf-28.md) does not
run here. The source remains claimed. An independent event pass at
camera X = source X + 64 retains it. One more pixel releases the source
row via `$82:8387`. A fresh column crossing then reclaims that same row
with the timer and phase clear.

Variant 0 alone allocates hostile `$13` with parameter 9 and descriptor
`$86:CE3E`. The rows below are creation values. Hostile movement and
impacts fall outside this scheduler window.

| Chute | Visit | Shot origin | X pixels/visit |
| ---: | ---: | --- | ---: |
| 55 | 119 | 4475,412 | -4 |
| 55 | 222 | 4527,412 | -4 |
| 57 | 114 | 4731,380 | -4 |
| 60 | 114 | 5060,380 | +4 |

The 240-visit interval reaches one on t239. At t240 the main runs move
the player to horizontal separation 39 and hold it there to isolate the
first child. The following forks run only the event pass from the same
row 55 shooter state. Four matching slots include the original child.
The full-pool control fills the 13 remaining slots with other IDs.

| Separation | Occupancy | Count calls | Allocation calls | Draws | Timer after | Result |
| ---: | --- | ---: | ---: | ---: | ---: | --- |
| 39 | Original pair | 0 | 0 | 0 | 1 | Blocked before count |
| 40 | Original pair | 1 | 1 | 1 | 240 | Variant 1 at `$0EE8` |
| 40 | Four `$2A` | 1 | 0 | 0 | 1 | Cap holds the interval |
| 40 | No vacancy | 1 | 1 | 0 | 240 | Lose the interval |

## Collision controls and moving rider

For isolated child dispatches use the standing player descriptor
`$86:A552` and 16 HP. Relative coordinates subtract the child's integer
origin **before** the visit. At X offset zero, each inclusive range below
sets bit 0 of child `+$2C` and bit 2 of `$0BD4`. One pixel above or below
fails the carry test. The sides set `01` on the left and `02` on the right.
Testing the stated horizontal limit, one pixel in and one pixel out
distinguishes contact, a one-pixel push and a miss.

| DBR $86 descriptor | Top ΔY | Side limit, absolute ΔX | First standing Y |
| --- | --- | ---: | ---: |
| `CE2A` | -29 through -23 | 22 | 380 |
| `CE20` | -7 through -1 | 27 | 409 |
| `CE34` | 0 through 6 | 26 | 409 |

The first control uses t42 and the last two use t360. At t23 the
falling variant carries X down six pixels at ΔY −29. The first and
last rebound visits (34 and 41) give no support there. The falling
variant also has an underside exception. With `$0BD3 & 4` set, ΔY 31
through 37 at ΔX zero reaches `$84:9D07` through `$87:9CB0`. At 38
the caller still requests the check but the second rectangle test
misses. At 30 and 39 the call is absent. Clearing the floor bit
suppresses every request in this range. The shooter on t96 reaches
the same boundary at ΔX −17 and +19, and misses at −18 and +20,
at ΔY zero facing left. The probe stops before the device access.
These results establish contact eligibility only.

For the movement trials fork immediately before t42, install the
ordinary falling action `0208` with vertical rate −256 and enable
the player terrain pass. Run the input mapper, action, regular actors
and terrain as in the [Mammoth player controls](../../../tools/parity/test_x1_player_stagger.py).
No contact, subsequent position or velocity is injected. Neutral starts
at (0,−31) relative to the block. The wall trials start at (−22,−11)
and (+22,−11) and press toward the block. Add Jump on t45. Starting
at horizontal separation 31 instead leaves `0208` on t45 for both sides.

| Trial | t | Player X,Y | Block X | Action word | Prior flags | Current actor flags | Right,up in 1/256 px |
| --- | ---: | --- | ---: | --- | ---: | ---: | --- |
| Neutral | 42 | 4465,379 | 4466 | `0208` | 0 | 0 | 0,-320 |
| Neutral | 43 | 4465,380 | 4466 | `0208` | 0 | 4 | 0,-384 |
| Neutral | 45 | 4466,380 | 4467 | `020A` | 4 | 4 | 0,-384 |
| Neutral | 50 | 4469,380 | 4470 | `0200` | 4 | 4 | 0,0 |
| Neutral | 56 | 4472,380 | 4473 | `0200` | 4 | 4 | 0,0 |
| Right + Jump | 42 | 4443,399 | 4466 | `0208` | 0 | 1 | 376,-320 |
| Right + Jump | 43 | 4444,400 | 4466 | `0012` | 1 | 1 | 376,-384 |
| Right + Jump | 45 | 4444,400 | 4467 | `0010` | 1 | 0 | 256,0 |
| Right + Jump | 50 | 4444,400 | 4470 | `0410` | 0 | 0 | -376,1363 |
| Right + Jump | 53 | 4440,386 | 4471 | `0410` | 0 | 0 | -376,1171 |
| Left + Jump | 42 | 4487,399 | 4466 | `0208` | 0 | 2 | -376,-320 |
| Left + Jump | 43 | 4488,400 | 4466 | `0012` | 2 | 2 | -376,-384 |
| Left + Jump | 45 | 4489,400 | 4467 | `0010` | 2 | 2 | -256,0 |
| Left + Jump | 50 | 4491,400 | 4470 | `0410` | 2 | 2 | 376,1363 |
| Left + Jump | 53 | 4495,386 | 4471 | `0410` | 0 | 0 | 376,1171 |

A side flag reaches the player action one visit later. The wall action
`12` permits a kick `10` on t45 via `$81:9687`. Its launch velocity appears
on t50. The neutral player stays at Y 380 from t43 through t56 and
moves seven integer pixels right. No ordinary body test runs in those
player windows.

## CPU checkpoints

DBR is `$86`. D follows the event or regular slot. Byte accumulator and
index widths are restored at the outer window exit. These are selected
instructions decoded from the private image. The linked routine pages
give the surrounding branches.

| Bus / offset | M/X bits | Instruction | Interpretation |
| --- | --- | --- | --- |
| `80:D271` / `005271` | 8/8 | `JSR $D500` | Visit the 15 regular records in address order. |
| `80:D2AA` / `0052AA` | 8/8 | `JSR $D3B1` | The type 2 event sweep follows the regular sweep. |
| `83:FED1` / `01FED1` | 16/8 | `DEC $02` | Spend one eligible visit. Z set permits reload and an attempt. |
| `83:FF08` / `01FF08` | 8/8 | `JSL $828321` | Z set on return means the regular allocator found a slot. |
| `83:FF29` / `01FF29` | 8/16 | `AND #$02` | The zero result selects the shooter. X still addresses the child. |
| `87:9C77` / `039C77` | 8/8 | `JSL $82D7D0` | Falling platform. The caller also reads the overlap scratch words on a miss. |
| `87:9CB0` / `039CB0` | 8/8 | `JSL $849B03` | The floor bit can enable a second underside check. |
| `87:9D85` / `039D85` | 8/8 | `JSL $82D7D0` | Test the upper face or the sides before the belt moves the actor. |
| `87:9D98` / `039D98` | 8/8 | `JSR $9FCB` | The first overlapping regular record must be a descending $39. |
| `87:9DD4` / `039DD4` | 8/8 | `JSL $828358` | Allocate in the hostile pool. Success leaves M8/X16 and Z set. |
| `87:A00D` / `03A00D` | 8/8 | `STA $39` | Latch conversion. The old ordinary body check is now suppressed. |
| `82:C71A` / `01471A` | 16/8 | `STA $0BAD` | Transfer integer X motion to the rider and preserve both fractions. |
| `87:9BD8` / `039BD8` | 8/8 | `BCC $87:9BDE` | Carry clear retains the child. Carry set falls through to release. |

## Reproduce and remaining checks

Run `python -B tools/parity/native_x1_factory_chute.py --write --check-host`
with `XSHARP_TEST_ROM_X1` and the pinned Git revision available. Omit
`--write` to compare the document, and omit `--check-host` to run without
the historical package. Run `python -B -m unittest discover -s tools/parity -p test_x1_factory_chute.py`
for the [regressions](../../../tools/parity/test_x1_factory_chute.py).

The [generator](../../../tools/parity/native_x1_factory_chute.py) fixes
the camera and skips player integration in the long runs via `$1F19`.
It uses the original terrain, allocator, regular, small-effect and event
passes. Queue consumption, interrupts, surrounding actors, the hostile
pass, the full route, rendering and host execution remain unmeasured.
The short player forks use separate bounded windows. Confirm the
world geometry, repeat spawns and visual alignment in the packaged
stage. These X1 findings establish no X2 or X3 equivalence.
