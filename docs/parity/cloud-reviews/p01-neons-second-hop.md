# P01 · X2 USA · Neons, Disk Boy's second hop

**Test lifetime before motion.** On display 605 the body starts
287 pixels below the camera and ends 290 below. That call still
moves. On 606 the old Y is 293 pixels below the new camera. The
body and shield both enter mode 04 before any more motion, then
release their slots on 607. Budget **788 + 676** intrinsic master
clocks for 606 and **666 + 414** for 607.

[Visits and task digests](p01-neons-second-hop.json) ·
[Generator](../../../tools/parity/native_x2_neons_second_hop.py) ·
[Tests](../../../tools/parity/test_x2_neons_second_hop.py)

## Engine comparison

At [`78be450ea`](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Tests/X2AirborneSearchTests.Approach.cs)
the [guard](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Gameplay.X2/X2DiskBoyGuardWork.cs) and
[hop](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Gameplay.X2/X2DiskBoyHopWork.cs) helpers agree with **78 calls
per actor** on 528–605, both with live weapon slots and with the
two shot headers independently cleared. The body sprite presence
also agrees. On 606 `Measure` explicitly reports `Disk Boy left
the active window.` Its caller needs to take the retirement path.
On a fresh copy of 606 with camera Y580, the same helper agrees
with the CPU at **15,928** body clocks, with no submitted sprite.
No managed cleanup time was assumed.

[DiskBoyMotion](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Enemies.X2/Enemies/Functional/DiskBoyMotion.cs) and
[DiskBoyShieldMotion](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Enemies.X2/Enemies/Functional/DiskBoyShieldMotion.cs) also match
the 14 body and 11 shield state fields on every visit through 605.
This separate test starts at initialization on 397 using body
(720,896), player X578 and retained band 43. It skips the two
missed admissions 484 and 491. Inputs include native player X,
the two raw context bytes, stage collision cells and the observed
random returns. The shield's `Finished` flag on 606 requires an
explicit owner loss in this test. The work tests import each
call's initial state. These checks leave the integrated schedule
and the source of the context bytes open.

## Timing and visibility

D points at $0D18 for ID $49 or $0DD8 for ID $4A. DBR is $06,
A8 and I8 on entry. `00:FDC7 JSL $058C1F` and `00:FDCC JSL
$058E83` have file offsets $007DC7 and $007DCC. The totals include
the returning RTS. Bank $05 addresses below map to file $028000
plus the low 15 bits. Bank $00 maps to file offset 0 plus those
bits. Raw Y and upward VY are in 1/256 pixel. The shield column
reports its +$0E byte on return, independently of the owner flag.

| Display | Mode/action/step | Wait | Camera Y | Raw Y | VY | Body +0E | Shield +0E | Body | Shield |
| --- | --- | ---: | ---: | ---: | ---: | --- | --- | ---: | ---: |
| 528 | 02/02/02 | 44 | 682 | 228,662 | -1,145 | 01→81 | 81 | 11,880 | 12,168 |
| 549 | 02/02/02 | 23 | 682 | 228,662 | -1,145 | 01→81 | 81 | 9,444 | 9,732 |
| 562 | 02/02/02 | 10 | 661 | 228,662 | -1,145 | 01→81 | 81 | 7,008 | 7,296 |
| 569 | 02/02/02 | 3 | 653 | 228,662 | -1,145 | 01→00 | 00 | 6,624 | 6,912 |
| 570 | 02/02/02 | 2 | 648 | 228,662 | -1,145 | 00→00 | 00 | 2,244 | 2,532 |
| 571 | 02/02/02 | 1 | 644 | 228,662 | -1,145 | 00→00 | 00 | 2,244 | 2,532 |
| 572 | 02/06/02 | 0 | 640 | 228,662 | 1,287 | 00→00 | 00 | 5,468 | 798 |
| 573 | 02/06/02 | 0 | 636 | 227,439 | 1,223 | 00→00 | 00 | 3,208 | 798 |
| 584 | 02/06/02 | 0 | 613 | 218,210 | 519 | 00→81 | 00 | 3,592 | 798 |
| 585 | 02/06/02 | 0 | 613 | 217,755 | 455 | 01→81 | 00 | 7,972 | 798 |
| 592 | 02/06/02 | 0 | 613 | 216,362 | 7 | 01→81 | 00 | 7,972 | 798 |
| 593 | 02/06/04 | 0 | 613 | 216,419 | -57 | 01→81 | 00 | 8,052 | 798 |
| 594 | 02/06/04 | 0 | 613 | 216,540 | -121 | 01→81 | 00 | 20,768 | 798 |
| 597 | 02/06/04 | 0 | 603 | 217,287 | -313 | 01→00 | 00 | 20,308 | 798 |
| 605 | 02/06/04 | 0 | 577 | 222,095 | -825 | 00→00 | 00 | 15,928 | 798 |
| 606 | 04/06/04 | 0 | 574 | 222,095 | -825 | 00→00 | 00 | 788 | 676 |
| 607 | 00/00/00 | 0 | 571 | 222,095 | -825 | 00→00 | 00 | 666 | 414 |

The 80 calls per slot total **759,902** and **473,314**. Clearing
only $1118 and $1158 on fresh copies saves 2,436 per occupied shot
**for each actor**. Both slots participate on 528–548, then one on
549–561. The 64-byte actor results stay identical in each control.
The saving totals 133,980 per actor. This comparison holds the
rest of the world fixed for each call.

The guard's shield control at +$37 stays 1 on 569–571 even though
its draw bit is clear on return. Both actors still pay the longer
contact path on 569. On 572 the owner clears +$37 and the linked
shield stops following at integer Y893. The body returns to the
draw window on 584 and leaves it again on 597. Each change affects
the contact path on the next call. This is independent of the
[Reploid release](p01-neons-release.md) in the same room.

## Three dispatches inside display 572

1. `05:8C1F LDX $01 / JMP ($8C24,X)` selects mode 02 at $8C79.
   The action call `LDX $02 / JSR ($8CBF,X)` at $8C83 selects
   $8CC7, $8D40, $8DAE or $8DED for choice, guard, disk or hop.
   At +$02/+03 = 02/02, `05:8D65 LDA $36` sees an intact shield.
   `DEC $35` takes 1 to 0. Z set reaches `STZ $02 / STZ $03`.
   The return loop `LDA $03 / BEQ $8C83` repeats immediately.
2. `05:8CC7` clears +$34. A16 computes `$09DD − $05` and negates
   negative distances before `CMP #$0080`. C set keeps band 0.
   A8 otherwise increments to band 1, then to 2 for $1F1E zero,
   then to 3 for $0A07 zero. `ASL / TAX / JMP ($8CF7,X)` selects
   $8CFF, $8D03, $8D19 or $8D2F. Only band 0 skips `JSL $08CB42`.
   Here 817 − 720 = 97, $1F1E = 0, $0A07 = 8. Band 2 uses the
   low nibble 9 of $EA19. Its thresholds 2 and 6 select hop.
3. `05:8DED LDX $03 / JMP ($8DF2,X)` uses offsets 0/2/4/6 for $8DFA, $8E18,
   $8E25 and $8E44. On entry, A16 `STZ $1A / LDA #$0507 / STA
   $1C` stops X and loads upward speed. A8 sets gravity $40, hides
   the shield, installs animation 3 and writes step 02. The first
   `JSL $00D98D` is on **573**.

The three visits to $8C85 start at clocks 732, 1,160 and 2,516.
Keeping the pre-call random word at $4E2F and changing the two
context bytes yields guard in band 1 or disk in band 3. Guard
immediately decrements the new 60 to 59. The strict boundary
tests at player X847/848 and X593/592 show that distance 127
draws and 128 skips. Negating a negative distance costs 32.
These context tests are counterfactuals.

For n = display − 572, 1 through 33, VY = 1287 − 64n and
raw Y = 228662 − 1287n + 32n(n+1). This carries the $36 fraction
left by the first landing on 497. `05:8E1C LDA $1D / BPL $8E24`
falls through on 593 at VY −57 and sets step 04. The first floor
test `05:8E29 JSL $08CD5E` follows on 594 at VY −121.

## Deferred cleanup

- `00:D813..D833` compares the unsigned 16-bit values
  `x−cameraX+64` and `y−cameraY+64` to 384 and 352 before motion.
  C set reaches `05:8CB8 SEP #$30 / LDA #$04 / STA $01`.
  The separate `00:D859` draw checks run after motion and use
  [−32,287] and [−16,239]. On copies of 606, camera Y580 and
  931 pass lifetime. Y579 and 932 fail at the adjacent pixels.
- `05:8EBA JSR $8FD8` reads the shield's word +$37 with I16.
  It points to $0D18. `CMP #$04 / BEQ $8FF3` on owner +$01
  returns C set and I8. `05:8ED3` sets shield mode 04 before
  testing whether the owner wants it shown.
- On 607 `05:8E53 JML $00DB4B` loads the body's +$0C event
  pointer $FA1B, temporarily sets DBR $7E and clears one byte.
  `05:8FB6 JML $00DB5C` lets the shield skip that step. Both
  clear the +$00, +$02 and +$0E words. The independent control
  primes the event byte with 1 and confirms 1 on the first visit,
  0 on the second, retaining Y fraction $8F and speed −825.

## Reproduction

The [private capture](p01-neons-exit.md#reproduction-and-scope)
and paired references provide 419 low-WRAM observations and
16,314 callbacks through 607. The additional eight-site pass has
616 stamps on 531–607, including 264 beyond the previous report.
Direct dispatches compare 160 ordered marker sequences and
40,960 selected result bytes. This is CPU evidence for X2 USA.
It does not measure pixels or audio.

`visits` gives display, body and shield clocks, the same with
empty weapon headers, mode, action, step, wait, owner show flag,
camera Y, raw Y before and after, VY, body +$0E before and after
and shield +$0E after. Motion checks compare action, step, X/Y,
VY, facing, script, countdown, frame and animation flags for both,
plus wait, condition, show flag and band for the owner and HP for
the shield. `window` rows give camera Y, clocks, mode, raw Y, VY
and draw byte.

```sh
cd tools/parity
python -B native_x2_neons_second_hop.py --verify
python -B -m unittest test_x2_neons_second_hop
python -B native_x2_neons_second_hop.py --verify --rom
python -B native_x2_neons_second_hop.py --verify --private "$PAIRED" \
  --reference-dir "$LOW_SERIES" --tasks "$TASK_SERIES" --build "$TRUSTED_ENEMY_BUILD"
```

Use the approved `XSHARP_TEST_ROM_X2`, private directories and
a trusted Release build with portable symbols. This check verifies
15 source documents and two embedded resources. Use `--write`
with the full private arguments to regenerate. Keep media, state
and raw traces private.
