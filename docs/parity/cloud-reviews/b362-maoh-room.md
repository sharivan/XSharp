# B362. Maoh the Giant from the last checkpoint

The X3 USA CPU probe takes the stage 00 checkpoint 2 entrance,
climbs to the door, runs the camera transition and both loading
services, and reaches the first attack without repositioning the
player, editing the terrain or inserting the boss. The three
important boundaries are the first X threshold at visit 381, the
active transition at 488 and the first descending fade at 653.
The last two are 165 visits apart in this schedule.

## Inputs and boundaries

Use the USA SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`.
Times below are zero-based CPU gameplay visits after READY.
Addresses, selectors and state bytes are hexadecimal. File offsets
are headerless. Coordinates, counters and pose numbers are decimal.

* Run the [checkpoint setup](../../../tools/parity/test_x3_stage01_checkpoint.py)
  with the original terrain buffers, eight entry sweeps, held Right
  from t0 through t479 and Jump in 23-visit pulses beginning at
  60, 85, 110, 135, 160, 185 and 210. Release Jump after 224.
  The last pulse is truncated. Use native input mappings, supplied
  logic counters $09CB and $09CC and initial seed $8A95.
  Supply $8040 at $7E:FFC0 and $20 at $7E:FFC2 during setup.
* Grant the copied CPU list readers between visits. Run the
  [job scheduler](../../../tools/parity/test_x3_intro_identity.py)
  with immediate grants and no additional resource-reader stalls.
  Clear work counter $1F38 after each gameplay pass.
  Set $1FB2 at 1034 to bypass an external command handshake.
  Stop each stage pass at $00:9C57 before the display packer.
  A CPU visit does not establish elapsed hardware time.
* Start four independent controls from the same post-fill state,
  changing only the supplied incoming RNG word and the stated inputs.
  These are controlled branches of the encounter. No capture or
  recorded input timing is claimed.

## Door, marker admission and activation

| Stage marker | Slot | First live record | Original position | Type and ID |
| --- | --- | ---: | --- | --- |
| 90 | $1548 | 147 | 6648,375 | 0 / $07, subtype $88 |
| 93 | $0D18 | 301 | 6688,368 | 3 / $50 |
| 94 | $1D78 | 340 | 6784,384 | 2 / $10 |

The [door](../native-code/x3/x3-boss-door.md) writes modes $04,
$06, $08 and $0A on visits 235, 287,
405 and 487. On the last visit the same pass
writes $0A to $1549, then clears $1548 and $1549. A snapshot
at the end of that pass sees zero. The camera moves from
(6400,256) through (6656,256) to (6784,256). Both the
[body](../native-code/x3/x3-actor-50.md) and
[fade event](../native-code/x3/x3-event-0f.md) have records during
the crossing. Their first observed dispatches occur only at
487. X has already passed the threshold then.

At 488 the body advances its setup step and the transition passes
the threshold. At 489 the native initializer requests two leaders
and six followers, in subtype order 1, 0, 2, 3, 4, 5, 6, 7. Each
stores $0D18 at +$3E. The allocated slots are $0D58 through $0F18
in $40-byte steps. Leaders receive +$02=$12 and followers $14.
Separate tests exhaust the 15-slot pool with 0 through 8 vacancies
after the parent. They preserve only the admitted prefix. A single
vacancy gives subtype 1. This does not establish that a shortage
occurs on the original approach.

### Loading and fade

The blocker at $39:BD2D (file $1CBD2D) reads $0040. The second
wait at $39:BD64 (file $1CBD64) checks $1F5D bit 2. Keep the
selectors and busy flags separate. The table uses the values at
job entry, including the increment before each tile service.

| Visits | Job | $1F18 | $1F19 | Grants |
| --- | --- | --- | --- | ---: |
| 487–497 | 00:B1FC | 06 | 00 | 11 |
| 621–623 | 00:B1FC | 10 | 02 | 3 |
| 624–632 | 00:B5CC | 11 | 02 | 9 |
| 633–635 | 00:B1FC | 11 | 03 | 3 |
| 636–643 | 00:B5CC | 12 | 03 | 8 |
| 644–646 | 00:B1FC | 12 | 04 | 3 |
| 647–651 | 00:B5CC | 13 | 04 | 5 |

The fade climbs through t612, drops BG3 from the main-screen mask
($17 to $13) and holds black for eight visits. At 620 the event
zeros both BG2 coordinates and sets offsets (256,1008). The three
loader pairs place resources $82, $A2 and $A3 using stage records
$06:A13B, $06:A146 and $06:A151. The source of each upload is
$7F:0000. The sizes are 8192, 6304 and 4096 bytes at VRAM words
$4000, $0000 and $07FC. The event restores selector 6, clears
$1F19 and restores $17 at 653. The 127 descending updates finish
at 779. The next 30 tracked updates publish $7F:CDA0 at 809.
Only the next actor pass stores D at $1F1F and enters the rise.

```asm
39:BDC0  LDA #$01         ; M8/X8, event D=$1D78
39:BDC2  STA $7FCDA0      ; readiness after tracking
02:E923  REP #$20         ; file $016923, body D=$0D18, DBR=$06
02:E925  LDA $09DD        ; M16/X8
02:E928  CMP #$1AFE       ; X >= 6910 in this room
02:E92B  BMI $E94A        ; negative result waits
02:E92D  LDA $7FCDA0
02:E931  AND #$00FF
02:E934  BEQ $E94A        ; the X threshold alone cannot start the rise
02:E936  TDC
02:E937  STA $1F1F        ; retain the parent pointer
02:E93A  SEP #$30
02:E93C  LDA #$02
02:E93E  STA $02
02:E963  DEC $08          ; later visits, M16/X8, world Y 472 to 315
02:E965  INC $1EA4        ; add one to the BG2 vertical offset
```

## Body on BG2 and component sprites

The probe tracks two 16-color shadows from t380 through t1034.

| Visit | Row | Source bus / file |
| ---: | --- | --- |
| 487 | BG 1 | 0C:BD20 / 063D20 |
| 495 | OBJ 4 | 0C:E908 / 066908 |

Selector 6 at $08:88EE supplies OBJ resource $48, 6432 bytes from
$21:C87B. The palette program is $06:8532 with adjustment $40.
The $82 worker reads $27:99F4. Its 256 tiles supply BG2 characters
768 through 1023. Decode the current scene and map buffers
($7E:EC00 and $7E:A600), then resolve the 16×16 descriptors at
$18:8000. Each nonzero tile touched below is low priority, palette 1.
The native tile-zero initialization is transparent.

Keep world X at +$3C separate from the projected X at +$05.
At $02:E876 the controller restores the raw coordinate. At $02:E89A
it adds the low nine camera bits and subtracts the low eight BG2
bits. At the settled camera this gives 6912 + 128 − 64 = 6976.
The two leaders start 80 pixels to either side. Reapplying the
correction to the last projected X would cause drift.

Read the real pointer lists, filter to actor $50 and preserve
their order. During the rise queue 4 contains $0D58 and $0D98,
then queue 6 contains $0D18. Six allocated followers stay out of
the list. The group is $45, attribute $29. The leaders use
$0F:B72B and the body uses $0F:B78D on pose 2. The fill-exit
body assembly is 0F:B7B1.

Run the CPU packer and CX4 command zero with 16 reserved entries.
Check the $210F/$2110 writes from $7E:20D2 on a copy. HOFS is
3648 in every row. Use VOFS + screen Y + 1 for the source row.
The last four columns count accepted pieces, opaque OBJ points
and their overlap with the background after counting BG2 points.
OBJ2 wins over low BG2 on every overlap.

| t | Body Y | Camera Y | $1EA4 | VOFS | Pose | BG2 rows | BG2 | Pieces | OBJ | Shared |
| ---: | ---: | ---: | ---: | ---: | ---: | --- | ---: | ---: | ---: | ---: |
| 653 | 472 | 256 | 1008 | 1136 | 2 | 143–223 | 9358 | 28 | 1427 | 1099 |
| 809 | 472 | 256 | 1008 | 1136 | 2 | 143–223 | 9358 | 28 | 1427 | 1099 |
| 810 | 472 | 256 | 1008 | 1136 | 2 | 143–223 | 9358 | 28 | 1427 | 1099 |
| 811 | 471 | 258 | 1009 | 1138 | 2 | 141–223 | 9632 | 32 | 1535 | 1179 |
| 849 | 433 | 258 | 1047 | 1176 | 2 | 103–223 | 14450 | 42 | 1887 | 1316 |
| 900 | 382 | 256 | 1098 | 1226 | 2 | 53–223 | 20730 | 42 | 1887 | 1304 |
| 967 | 315 | 256 | 1165 | 1293 | 2 | 0–181 | 22350 | 42 | 1887 | 1304 |
| 968 | 315 | 256 | 1165 | 1293 | 2 | 0–181 | 22350 | 42 | 1887 | 1304 |
| 1034 | 315 | 256 | 1165 | 1293 | 6 | 0–181 | 22350 | 42 | 1887 | 1304 |

The Y test runs before the decrement. The 157 moves finish at 967.
The next visit selects the fill and sets timer 2. From 970 through
1032 every second visit adds one HP. At 1034 the full-bar test
restores receiver $10 from $1F57 and selects action $06.

## First attacks and damage

The [attack dispatch](../native-code/x3/x3-actor-50.md) at
$02:E9B2 (file $0169B2) consumes an RNG result and checks
$1F56. Two consecutive oscillations force an attack choice. The
following controls supply the RNG at $09D6 just before t1035.

* **Aim, $8A95.** Action $0A sets marker $81. The active leader
  is $0D98. The body speed template is (248,992) in 8.8 units.
  The unsteered player loses one HP at 1045 ($10 to $8F, low seven
  bits 15). The camera then follows the displacement.
* **Vertical, $1001.** Action $08 sets marker $80. Leader $0D58
  moves at the opposite side with template (0,1024). Its projected
  X is 7056, beyond the right edge of this view. More OAM entries
  alone do not prove more visible pixels.
* **Oscillate, $07C2.** Action $0C returns to $06 at 1162 and
  starts another oscillation at 1163. The $60 countdown expires
  before the Y equality. No player or boss HP is lost in this
  no-input window.

| Trial | t | Body step | Leader +$03 | Leader X,Y | Queued | Pieces | OBJ |
| --- | ---: | --- | --- | --- | ---: | ---: | ---: |
| aim | 1035 | 0A | 04 | 6896, 315 | 6 | 54 | 1887 |
| aim | 1052 | 0A | 06 | 6913, 383 | 6 | 54 | 3335 |
| aim | 1112 | 0A | 08 | 6917, 383 | 6 | 54 | 3405 |
| aim | 1129 | 0A | 02 | 6901, 318 | 6 | 54 | 2029 |
| aim | 1130 | 06 | 02 | 6901, 315 | 3 | 42 | 2029 |
| vertical | 1035 | 08 | 04 | 7056, 315 | 6 | 54 | 1887 |
| vertical | 1052 | 08 | 06 | 7056, 383 | 6 | 54 | 1887 |
| vertical | 1112 | 08 | 08 | 7056, 383 | 6 | 54 | 1887 |
| vertical | 1129 | 08 | 02 | 7056, 315 | 6 | 54 | 1887 |
| vertical | 1130 | 06 | 02 | 7056, 315 | 3 | 42 | 1887 |

Aim adds $0DD8, $0E58 and $0ED8 to queue 4. Vertical adds $0E18,
$0E98 and $0F18 instead. The leader holds for 60 visits, then
returns. It clears the parent marker at 1129. The parent observes
that change at 1130, when the three extra records leave the queue.

**Shot, $07C2.** Supply Jump at 1065–1099 and Fire at 1086. Use
the live $10D8 projectile and original collision path without
injecting a hit. A missing pellet is shown as a dash.

| t | Pellet X,Y | Body Y | +$27 | HP | +$28 | +$37 | Body / leader attributes |
| ---: | --- | ---: | --- | ---: | --- | ---: | --- |
| 1086 | 6934, 320 | 310 | 20 | 32 | 10 | 0 | 29 / 29 |
| 1090 | 6952, 320 | 312 | 20 | 32 | 10 | 0 | 29 / 29 |
| 1091 | 6957, 320 | 313 | 9E | 30 | 01 | 60 | 29 / 29 |
| 1092 | – | 313 | 1E | 30 | 01 | 59 | 21 / 21 |
| 1150 | – | 310 | 1E | 30 | 01 | 1 | 29 / 29 |
| 1151 | – | 310 | 1E | 30 | 10 | 0 | 29 / 29 |

The [receiver](../native-code/x3/x3-boss-damage.md) loses two HP.
The hit bit clears on the next visit. The 60-visit protection ends
at 1151. The two leaders copy the parent's flash. On 1092 the six
unqueued followers still have $29.

## Engine handoff and limits

The stage 00 package and `ParallaxPlane.cs` at XSharp `79557df3`
use activation X 6672, switch 132, start delay 140,
fade 127, wait 30, rise threshold 6910 and travel 157.

The source sets delay on the first eligible call to `Advance` and
decrements it on later calls. Assuming a call on every visit,
starting at the first X crossing (381) would give a BG2 switch at
513 and a descending fade at 521. Starting at the active event
(488) would give a switch at 620, matching the native reset, but
a descending fade at 628, still 25 visits early in this schedule.
The actual host call cadence during the door lock is unverified.
Check that lock and loading grants independently before tuning any
fixed duration. Preserve the BG2 body, the per-side follower queues
and the body-relative receiver position.

These are CPU and isolated projection controls. They omit full
PPU timing, BG1, BG3 composition, HUD, player occlusion and
other objects. No claim is made about an exact final screenshot
or a measured XSharp run. The packaged fight still needs both
mixed and X3 profiles. The nonlethal controls end at 1169.
For the separately seeded defeat and exit see
[the background boss controls](../../../tools/parity/test_x3_background_defeat.py)
and [the fixed-slot handoff](../../../tools/parity/test_x3_maoh_exit.py).
X1 and X2 do not run this X3 encounter.

With the pinned private image available, run in `tools/parity`.

```sh
python -B native_x3_maoh_room.py --write
python -B -m unittest test_x3_maoh_room
```

Omitting `--write` compares the report in place.
