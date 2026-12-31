# B362 · Maoh's background keeps counting during the door lock

**The packaged plane latches 107 visits before the original
event.** With the X3 stage 00 player and camera positions,
both X3 and visiting strict X1 give the same result. Freezing
sprites, holding player input and setting the camera trigger
hold still let the plane run. At the native door release on
visit 487 its background darkness is already
26 of 31. The event has yet to start the fade.

## Door, fade and rise

The [original checkpoint 2 control](b362-maoh-room.md) supplies
one player position and one camera position per gameplay visit.
At 381 the player reaches X=6672 while the door is in mode six.
The [event record](../native-code/x3/x3-event-0f.md) already
exists, but its dispatch begins at 487. Only the following call
on 488 takes the threshold branch. The first increase to
darkness one is at 492.

In the compiled host the first threshold crossing starts the
plane on 381. The first nonzero darkness is at 385. BG2
ownership starts at 513 and the BG3 scenery becomes
active at 521. The original BG2 reset is at 620. The BG3
main-screen bit returns on 653. This is a comparison between
the managed `Active` transition and the native restoration.
Neither is a timestamp for an observed display.

The table gives the first visit for each change. Start means
threshold accepted. Switch means `ControlsBackground` becomes
true. Descend means `Active` and the first decrement of the
127-count fade. Done is counter zero. First and last rise
use the motion from Y=1136 to 1293. The last three columns
count visits with at least one unequal field in each group.

| Extra reader yields | Managed control | Start | Switch | Descend | Done | First rise | Last rise | Fade | BG2 | BG3 |
| ---: | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 0 | Free | 381 | 513 | 521 | 647 | 679 | 835 | 391 | 306 | 16 |
| 0 | Lock | 381 | 513 | 521 | 647 | 679 | 835 | 391 | 306 | 16 |
| 0 | Lock plus trigger hold | 381 | 513 | 521 | 647 | 679 | 835 | 391 | 306 | 16 |
| 0 | Start on release | 487 | 619 | 627 | 753 | 785 | 941 | 177 | 200 | 16 |
| 0 | Start on event | 488 | 620 | 628 | 754 | 786 | 942 | 145 | 181 | 16 |
| 0 | Skip calls | 488 | 620 | 653 | 779 | 811 | 967 | 0 | 36 | 0 |
| 0 | Service count | 488 | 620 | 653 | 779 | 811 | 967 | 0 | 0 | 0 |
| 1 | Fixed delay | 488 | 620 | 653 | 779 | 811 | 967 | 31 | 157 | 16 |
| 1 | Service count | 488 | 620 | 654 | 780 | 812 | 968 | 0 | 0 | 0 |

* **Free, lock and lock plus trigger hold.** Dispatch on every
  visit. The last two add the door calls at 235 and 487,
  using both values of `DoorHoldsCameraTriggers`. All 1,035
  results agree between these three runs, including the
  plane's frame counter. The [sprite freeze](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp/Engine/BaseEngine.cs#L2688-L2703)
  excludes sprites outside the exception set. The plane
  inherits `LogicalEntity`. It passes the
  [after-camera test](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp/Engine/BaseEngine.cs#L2419-L2428).
* **Start on release or event.** Delay the first call until
  487 or 488. Starting on release is still one visit early
  for the switch. Starting on the event matches the switch
  but leaves the descending fade 25 visits early.
* **Skip calls.** Start on 488 and suppress 628–652. This
  gives exactly the observed darkness. It loses 36 visits
  of BG2 agreement, from 628 through 663. At 653 the
  managed scroll is (3484, 992), compared to
  (3648, 1136) with continuous tracking.
* **Service count.** Start on 488. Keep the switch at elapsed
  132 and supply a delay derived from the actual loader calls.
  Both profiles match the 1,035 sets of low five fade bits
  and the 415 BG2 positions from the reset onward. They also
  match all 382 active BG3 positions
  on the first route and 381 on the second.
* **Fixed delay.** Reuse the first route's 165 on the second
  route. A one-visit lead changes 31 fade samples,
  157 BG2 positions and 16 BG3 positions.

## Count the service visits

After the switch, slot `$10` runs `$00:B1FC` and slot
`$20` runs `$00:B5CC` for each of the three requests.
The six durations on the first route are 3, 9, 3, 8, 3
and 5 visits. There is one completion dispatch after the
last job, then the restoration. The observed delay is
132 + 31 + 2 = 165. The
[package expression](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/ROMExporter/LevelWriter.Animations.cs#L127-L144)
uses 132 + 6 + 2 = 140, the immediate completion case.
The earlier 11-visit request at 487 starts before reset
and is excluded.

The second route forks just after 620. Supply the high bit
of `$09CE` at only the first `$00:8189` status poll of
the first post-reset object service. The reader is in slot
`$60` for resource `$82` with 8,192 bytes remaining.
The loader takes four visits instead of three. It still
makes 1,655 polls. Each saved stack returns with P, S, X
and Y checked. The other five service durations stay fixed.
The observed delay becomes 166. These two schedules
are CPU controls, so neither delay is a universal constant.

On the baseline the BG2 position is (0,0) at 620,
(3372,880) at 621 and (3648,1136) at 653. At that last
step, the BG3 target is (832,0) and history starts at (192,0).
The first corrected X is 576, one page before the target.
The original [boss routine](../native-code/x3/x3-actor-50.md)
reads the ready flag on 810 after its publication on 809.
Its first rise on 811 increments `$1EA4` from 1008 to 1009.
With camera Y=258, the actual BG2 Y becomes 1138.
The offset is incremented 157 times. The managed comparison
uses both camera coordinates, including the shake.

### Selected instructions

A and X give widths in bits. File offsets assume headerless
LoROM. Event D is `$1D78`. Actor D is `$0D18`.

```asm
; Bus       File    A  X   Instruction
$39:BCE4  $1CBCE4 16  8   CMP #$1A10        ; Event $10. Compare X to the threshold 6672.
$39:BCE9  $1CBCE9  8  8   BCC $39:BCEF      ; SEP left C intact. Carry clear keeps waiting.
$39:BCEB  $1CBCEB  8  8   INC $02           ; Carry set. Two increments select phase two.
$39:BCF0  $1CBCF0  8  8   INC $03           ; Count from one. Bits 2–6 set the fade shadows.
$39:BD11  $1CBD11  8  8   STA $00C1         ; At 124, set $C1 to $13 and wait eight calls.
$39:BD19  $1CBD19  8  8   JSR $BDE2         ; After the wait, reset BG2 and set its offsets.
$39:BD30  $1CBD30  8  8   BNE $39:BD52      ; Z clear on busy $0040. Do not post the first selector yet.
$39:BD41  $1CBD41  8  8   JSL $00B1DC       ; Request the first object service.
$00:B762  $003762 16 16   JSR $8187         ; First poll from the reader before the first control byte.
$00:8187  $000187 16 16   SEP #$20          ; Narrow A. This caller retains word indexes.
$00:8189  $000189  8 16   BIT $09CE         ; N follows the high bit of the supplied status.
$00:818C  $00018C  8 16   BMI $00:818F      ; The extra yield takes this branch on poll one.
$39:BD56  $1CBD56  8  8   BNE $39:BD63      ; Wait on $0040 before each tile request.
$39:BD67  $1CBD67  8  8   BIT #$04          ; Test the tile busy bit in $1F5D.
$39:BD69  $1CBD69  8  8   BNE $39:BD7F      ; Wait for bit two to clear.
$39:BD75  $1CBD75  8  8   CMP #$05          ; Tile selector five ends the sequence.
$39:BD80  $1CBD80  8  8   JSR $BE17         ; Initialize the BG3 history with an X offset of 192.
$39:BD8D  $1CBD8D  8  8   STA $00C1         ; Restore $17. Fall through to the first descending visit.
$39:BD94  $1CBD94  8  8   JSR $BE40         ; Update BG3 before decrementing the fade.
$39:BD97  $1CBD97  8  8   DEC $03           ; Start at 127. Preserve Z from DEC across the writes.
$39:BDAA  $1CBDAA  8  8   BNE $39:BDB4      ; If the counter is still nonzero, return before the wait.
$39:BDC2  $1CBDC2  8  8   STA $7FCDA0       ; After the following 30 visits, publish one.
$02:E928  $016928 16  8   CMP #$1AFE        ; Maoh. Check X against 6910 before reading readiness.
$02:E934  $016934 16  8   BEQ $02:E94A      ; Return if the low byte of $7F:CDA0 is zero.
$02:E937  $016937 16  8   STA $1F1F         ; Store D=$0D18 as the boss reference.
$02:E965  $016965 16  8   INC $1EA4         ; Increase BG2 Y offset once after decrementing body Y.
```

## Engine boundaries and reproduction

The .NET 9 Release build is `ce0f310a6`. This test checks 19
portable PDB documents. Seventeen match `78be450ea` byte for
byte. In the other two, the player entry and release methods
and the relevant door calls agree. [The newer door](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp/Engine/Entities/Objects/BossDoor.cs#L80-L86)
uses the single-panel hold for the X3 vertical passage. The
control calls both variants directly. Movement changes during
crossing do not enter the test because each player position
comes from the original X3 run.

The test reads the actual stage package, validates selector
two and applies the authored plane properties through
`EntitySchema`. The stage is bound to the in-memory player
fixture. Bank two is preselected so its setter needs no new
graphics allocation. The plane is the only entity in the
post-camera set. The test calls `PreThink` and
`AdvanceAfterCameraControllers`, with sprite freeze and
player lock supplied on the stated interval. The camera is
positioned without fixture map clamping. The two delay
experiments change the controller inputs in memory.
The [plane code](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp/Engine/Entities/Logical/ParallaxPlane.cs#L71-L126)
and the package remain unchanged.

The original comparison masks `$CB–$CD` to five bits,
checks `$1E9D,$1EA0` after the reset and uses
`$BD,$BF` only after the first native tracking call.
It does not compare the preexisting scenery on either plane.
Door physics, natural input in the visiting profile, asset
uploads and frame presentation need a complete stage run.
This encounter is specific to X3.

Set `XSHARP_TEST_ROM_X3` to the private USA image and
`XSHARP_TEST_X3_STAGE_BUILD` to the trusted test output.
From `tools/parity` run

```sh
python -B managed_x3_maoh_plane.py --directory "$XSHARP_TEST_X3_STAGE_BUILD"
python -B -m unittest test_x3_maoh_plane_managed
```

Add `--write` to regenerate the report.
