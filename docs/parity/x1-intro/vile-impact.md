# Vile's armor flash and buster impact slots

The reference is Mega Man X USA Rev 1, headerless SHA-1
`C65216760BA99178100A10D98457CF11496C2097`. Addresses below use the SNES
CPU address space. The samples come from clip 6 in the
[Intro capture set](6.json), with frame zero preceding the first input.

## Impact order

The armor dispatch at `$83:CFAC` calls the weapon scan at `$84:9B43`
after moving. On an accepted hit, `$83:D002..D00C` checks the armor's
byte at `+$3C`. Zero starts a five-update delay and requests effect
`$2C`, selector `$0D`. The first decrement at `$83:D01D..D022` occurs
on this same update. Further hits still change health and recoil during
the delay. Running out of effect slots consumes the delay too.

`$83:CD18` calls `$82:82D3` to find the first free 32-byte record in
`$1928..$1D07`. It saves the armor's address at `+$0C` and leaves both
coordinates intact. On the following update the pellet in phase 8 calls
`$84:A524` from `$81:A2C4`. Its separate `$09/01` impact must skip the
occupied armor records. The two effects have different owners.

| Armor hit | Armor HP | Flash slot | Occupied samples | Pellet slot | Impact slot | Impact samples |
| ---: | ---: | --- | --- | --- | --- | --- |
| 680 | 126 | `$1928` | 680–700 | `$1228` | `$1948` | 681–687 |
| 691 | 125 | `$1948` | 691–711 | `$1268` | `$1968` | 692–698 |

Before the combat flash was implemented, the clock-aligned replay used
`$1928` for both pellet impacts. It matched both shot addresses and the
impact times. Comparing by effect slot exposed the mismatch on all 14
samples. The second flash reuses the first pellet impact's record.

## Animation and retirement

The dispatcher at `$80:F511` calls `$83:F9F4`. The initial update selects
assembly `$4F`, animation 13, without drawing. The first retained position
is (7490 + 208/256, 288) on 680. The next flash starts at
(7544 + 64/256, 428 + 124/256) on 691. From the next update,
`$83:FA16` copies the integer coordinates of the owner at `$0EA8`
and keeps the slot's own fractions. `$83:FA32` submits the image through
`$82:80B4` when it is inside the drawing window.

The script at `$AF:C3ED` selects images 35 through 39, twice, for two
updates per image. Its last entry at `$AF:C40B` keeps image 39 and sets
flag `$80`. On the following update the effect copies the owner's
position once more and retires through `$82:8398`. Each flash thus
occupies a slot for 21 logic samples including its hidden initialization.
The rescue starts another flash in `$1968` on 1547 after the arm and
explosion. It retires on 1584, spanning 16 additional video samples
during the music upload.

## Impact colors and retreat layers

At `$83:F9F4` the flash takes its attributes from `$7F:8349` and its
orientation from bit 6 of the allocated record. The visible rescue
effect in `$1968` has attributes `$29`, selecting OBJ bank 4. Its
assembly is shared with Armor Soldier. In the Intro, the active bank
comes from Vile's palette at `$85:C0A2`. Index 2 is purple (24,10,29
in RGB555) and index 12 is gray (30,30,30). Using the Armor Soldier
palette turned the purple pixels blue (14,23,28). The first detected
difference in the isolated draw was at (194,167) on display 1549.

`IntroArmorFlashUsesThePassengerColorsThroughTheRightEdge` compares
the submitted pixels on Direct3D 11 and OpenGL. With
`XSHARP_TEST_X1_INTRO_VIDEO` set it reads the normal-speed clip 6
frames. The hashes also run without that capture on a configured host.

| Draw | Displays | Opaque pixel samples |
| --- | --- | ---: |
| Flash alone, including the final hold | 1549 and 1574–1584 | 756 |
| Pilot, disarmed armor, flash, drifting smoke and ground dust | 1569–1578 | 24,202 |
| Rightmost column of the pilot, disarmed armor and remaining flash | 1579–1683 | 6,925 |

The test supplies armor positions and pose choices, puff starts, initial
fractions and drift directions. It advances the flash and puff animations
and checks the combined draw in engine order. It excludes the earlier
overlap with the detached arm and explosion. It does not prove emission
timing, arbitrary camera positions or the complete movie.

The first discrepancy on the retreat was at screen X 255 on display
1579. In image 27, assembly `$8F:D0ED` uses 38 OBJ anchors. The submission
routine at `$80:D76A` omits each OBJ beginning at the last viewport column.
It can expose a lower layer at the same pixel. The armor and pilot now
retain those anchors across atlas cuts. The hidden portions of the hip,
sole and cockpit use narrow crops from other cells of the supplied sheet.
The cockpit crop at (270,944) matches the exposed colors. Its underlying
tile identity remains unverified.

The test compares every row from 118 through 190 against the clear column
on display 1571. There are 105 reference displays, including 86 repeats of
one stationary pose. It checks the union of opaque pixels and the positions
of empty rows. A separate unit test checks both orientations of all 38
anchors. Only the left-facing retreat has this pixel reference.

## How the armor reuses the second impact slot

Grounded recoil calls `$83:CDB3` from `$83:CC08` after the main armor
action and before the recoil displacement. The dash calls it from
`$83:D25B` before the timer, contact checks and horizontal movement.
The delayed combo calls it from `$83:D33F` once its startup has ended.
The separate dash punch at `$83:D2C0` skips this step.

The caller shares a four-puff budget at `+$31`. It resets on a hit at
`$83:CBC1`, on normal dash entry at `$83:D249` and on combo launch at
`$83:D328`. `$83:CDEA` checks for mud at Y + 34 and Y + 16. The emitter
requires a dry surface and a logic clock (`$0B9C`) divisible by four.
Only a successful allocation consumes one puff. The effect uses the
armor's integer X and Y + 32, retains both slot fractions and consumes no
random values. The engine shares the existing `RideArmorDust` entity and
the rescue's centered emitter. The two randomized landing puffs are a
separate mechanism.

| Sample | Logic clock | Caller | Slot | Integer X | Integer Y | First vacant sample |
| ---: | ---: | --- | --- | ---: | ---: | ---: |
| 693 | 8 | Recoil | `$1988` | 7556 | 446 | 717 |
| 697 | 12 | Dash | `$19A8` | 7545 | 446 | 721 |
| 701 | 16 | Dash | `$1968` | 7529 | 446 | 725 |
| 705 | 20 | Dash | `$1928` | 7513 | 446 | 729 |
| 709 | 24 | Dash | `$19C8` | 7497 | 446 | 733 |

The third puff inherits the second shot impact's fractions. At the
start of sample 701 the first armor flash still occupies `$1928`.
It retires later in the same update, after the dust reservation. The
next puff can reuse that earlier slot on 705.

## Regression coverage and limits

`IntroArmorFlashTests` exercises the live damage callback, delayed reuse,
retained position, animation, overlapping flashes, and exhaustion of the
small-effect pool. The combat callback and rescue share the existing
`IntroArmorFlash` entity and Armor Soldier art. The controller never
selects slots or waits based on movie frame numbers. `IntroArmorDustTests`
checks pre-movement emission, the shared budget and reuse of a released
dust slot by a hidden armor flash.

The initial clock-aligned replay (`clock4`, clip 6) after adding the
combat flashes and before adding dust matched the pellet
impact slot, fractional position, source and animation on all 14 samples.
The two combat flashes overlap on 691–700. The comparator checks both
records independently and counts each video sample once.

| Flash metric | Combat | Rescue | Combined |
| --- | ---: | ---: | ---: |
| Slot and initialization | 32/32 | 37/37 | 69/69 |
| Fractional position | 32/32 | 36/37 | 68/69 |
| Script, remaining time, flags and image | 32/32 | 37/37 | 69/69 |
| Visibility | 32/32 | 37/37 | 69/69 |

The first difference in that run occurred on 1547, the hidden
initialization of the rescue flash. XSharp still had the
second pellet impact position (7548 + 176/256, 428 + 9/256) in `$1968`.
The original reused that record for `$09/00` dash dust on 701, leaving
(7529 + 176/256, 446 + 9/256). The retained fractions agreed. Both sides
copied the owner's integer position on 1548 and agreed through retirement.
The next measured divergence started with the scene change on 2922.
With the recoil and dash dust enabled, the five actual reservations are
slots 3, 4, 2, 0 and 5 on 693, 697, 701, 705 and 709. The new trace at
1547 contains (7529.6875, 446.03515625) in slot 2, before the flash
becomes visible. All four flash metrics now agree on all 69 samples.
The partial regression requires all 69 including the invisible update.
The clock-aligned run does not establish parity for pixel compositing or
autonomous encounter timing.

## Stun round contact

The following check uses X1 USA v1.0 (`449A00631208FBCC8D58209E66D0D488674B7FB1`)
from research snapshot `3710007c`. Its scope is separate from the Rev 1
flash measurements above.

```asm
81:B45B  JSL $82820A    ; Advance both fixed-point coordinates
81:B45F  JSL $849B03    ; Test integer centers with previous visibility
81:B463  BEQ $B479      ; Continue flight on a miss
81:B465  LDA #$02
81:B467  STA $02        ; Enter attachment on the next visit
```

The player half extents are expanded by eight pixels on both axes.
The inclusive standing rectangle spans 29 by 45 positions, or 1,305
contacts. `StunContactIncludesEveryEdgeAndCornerAfterMovement` also covers
the shorter posture, one pixel outside each edge and an invisible shot.
The packaged intro test exercises the subsequent capture and rescue.
