# P01 · X2 USA · Neons, ramp landing to heart contact

**The four missing player calls are 617–620.** The player lands
on material 02, then walks at 376 subpixels per call. Substituting
material $3B gives the same velocity and coordinates here, but adds
**260 intrinsic master clocks per call**. There are two surface
classifications and each takes 130 more clocks on $3B.

[Receipt](p01-neons-climb.json) ·
[Generator](../../../tools/parity/native_x2_neons_climb.py) ·
[Tests](../../../tools/parity/test_x2_neons_climb.py) ·
[Previous three wall kicks](p01-neons-wall.md)

## Scope at `78be450ea`

* [MeasureCharging](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Gameplay.X2/X2PlayerDispatchWorkPlanner.Charge.cs)
  agrees on **79 of 83** visits beginning on 604, including the
  dash, launch, fourth wall kick and the player call on 686. The
  checks compare clocks, 21 movement fields, four animation fields,
  two timers and the small slot mask. The 79 accepted calls cost
  1,418,604 of 1,497,726 clocks. The charge controller independently
  agrees on seven fields across all 83 calls.
* [Movement](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Gameplay.X2/X2PlayerDispatchWorkPlanner.cs) restricts the
  landing branch to flat support. It rejects material 02 on 617,
  then rejects slope-specific walk speeds on 618–620. The four
  flat substitutions are separate controls on both the CPU and
  the helper. All agree with each other at the substituted costs.
  Both the entry and walking lookups must price the real material.
* [Late terrain](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Gameplay.X2/X2LatePlayerWorkPlanner.cs) agrees on all
  **82 actual calls**, totaling 1,624,100 clocks. The gate on 686
  skips the remaining call. These checks import the initial state
  at each dispatch. The [integrated entrance test](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Tests/X2AirborneSearchTests.Approach.cs)
  remains a separate measure.

## Call sequence

Coordinates in this table use 1/256 pixel. VY is positive upward.
The early call runs `00:CEA4 JSL $089428` through the return at
`00:CEA8`. The late column covers `00:CF1A JSL $08C314` through
the return at `00:CF1E`. Slope is +$2E before and after the late
pass. Contact is the resulting +$2B. Bold times mark the four
rejections. Headerless file offsets for bank $00 are the low 15
bits. For bank $08 add $40000 and for bank $06 add $30000.

| Display | Action/step | Early X | Early Y | VX | VY | Slope | Contact | Final X | Final Y | Early | Late |
| --- | --- | ---: | ---: | ---: | ---: | --- | --- | ---: | ---: | ---: | ---: |
| 604 | 06/02 | 206,978 | 172,334 | 885 | 787 | 00→00 | 00 | 206,978 | 172,334 | 13,718 | 22,286 |
| 612 | 08/02 | 214,058 | 172,296 | 885 | -384 | 00→01 | 00 | 214,058 | 172,296 | 14,052 | 23,730 |
| 616 | 08/02 | 217,598 | 174,472 | 885 | -640 | 02→02 | 04 | 217,598 | 173,704 | 13,984 | 16,688 |
| 617 | 04/02 | 217,974 | 173,704 | 376 | 0 | 02→02 | 04 | 217,974 | 173,448 | **27,218** | 16,768 |
| 618 | 04/02 | 218,350 | 173,448 | 376 | 0 | 02→02 | 04 | 218,350 | 173,448 | **16,672** | 16,768 |
| 619 | 04/02 | 218,726 | 173,448 | 376 | 0 | 02→02 | 04 | 218,726 | 173,192 | **18,560** | 16,768 |
| 620 | 04/02 | 219,102 | 173,192 | 376 | 0 | 02→02 | 04 | 219,102 | 172,936 | **16,672** | 16,768 |
| 621 | 14/01 | 219,987 | 172,936 | 885 | 0 | 02→02 | 04 | 219,987 | 172,424 | 31,732 | 16,768 |
| 623 | 14/01 | 221,757 | 172,168 | 885 | 0 | 02→01 | 04 | 221,757 | 171,656 | 25,124 | 20,696 |
| 632 | 14/01 | 229,722 | 168,072 | 885 | 0 | 02→3B | 04 | 229,722 | 167,816 | 13,356 | 16,530 |
| 633 | 14/01 | 230,607 | 167,816 | 885 | 0 | 3B→3B | 04 | 230,607 | 167,816 | 18,534 | 16,530 |
| 643 | 14/01 | 239,457 | 167,816 | 885 | 0 | 3B→3B | 04 | 239,457 | 167,816 | 24,854 | 16,530 |
| 644 | 06/00 | 239,457 | 167,816 | 0 | 1,363 | 3B→00 | 00 | 239,457 | 167,816 | 20,286 | 12,044 |
| 645 | 06/02 | 240,342 | 166,517 | 885 | 1,299 | 00→00 | 00 | 240,342 | 166,517 | 24,772 | 22,286 |
| 660 | 12/00 | 253,105 | 157,092 | 885 | -256 | 00→00 | 01 | 252,337 | 157,092 | 17,884 | 17,634 |
| 663 | 10/00 | 252,337 | 157,092 | 256 | 0 | 00→00 | 00 | 252,337 | 157,092 | 20,672 | 13,656 |
| 664 | 10/02 | 252,337 | 157,092 | 256 | 0 | 00→00 | 00 | 252,337 | 157,092 | 19,090 | 13,656 |
| 685 | 08/02 | 254,107 | 150,796 | 885 | -512 | 00→00 | 00 | 254,107 | 150,796 | 24,090 | 23,884 |
| 686 | 08/02 | 254,992 | 151,372 | 885 | -576 | 00→00 | 00 | 254,992 | 151,372 | 13,916 | 0 |

## Why the flat projection is 260 clocks longer

On 616 the first call ends at Y681 plus 136 subpixels, still in
free fall. The late pass snaps to Y678 with fraction 136 and
sets bit 2 of +$2B. The player enters the next call with VY −640.

1. `08:9428 PHP / PHD` saves status and D. `SEP #$30 / PEA
   $09D8 / PLD` selects A8, I8 and the unaligned player page.
   DBR is $06. `08:9430 JSL $08D71C` computes the directional
   surface class. `STA $65` saves it. `LDA $2B / ORA $2C / STA
   $5E` combines tile and actor contacts.
2. `08:98DC LDA $5E / BIT #$04` sees support. `JSR $BA31`
   clears the dash latch and floor reach and selects landing
   action $0A. `08:9989` sets +$4E to 4. After the landing
   request, `DEC $4E` leaves 3. Right is held, so $99C2 calls
   $B9BF and $99C5 immediately jumps to $97B1. The new walk
   action runs **within 617**. `08:97C1 JSR $BE74` has restored
   VX 376 and VY zero before the second classification.
3. `08:9803 JSR $B96A` stores the requested direction at +$69.
   `08:980F JSR $BE9B` calls $D71C again. This time it uses the
   newly loaded VX. `ASL / TAX / REP #$20 / LDA $AF11,X` reads
   a word. `BIT $68` takes V from bit 6 of +$69. V set keeps
   the positive speed. Otherwise the routine negates the word.
   `STA $1A / SEP #$20 / RTS` returns to $9812. The entry class
   at +$65 is copied to +$66 by $9497.

The [player state disassembly](../native-code/x2/x2-player-states.md)
decodes the tables and both sign tests. For the positive VX on
this route, material 02 takes the first `CPX #$03 / BPL` exit at
$D703. The raw class zero passes through `06:B08F` to class 1.
Material $3B reaches class 4 after all four thresholds. Both read
376 from different entries of `06:AF11`. The start of the walk
lookup shifts from clock 20,574 to 20,704. Its own cost then
rises from 770 to 900.

| Injected +2E | Class +65 and +66 | VX | $BE9B through RTS | First call on 617 | Difference |
| --- | ---: | ---: | ---: | ---: | ---: |
| 00 | 4 | 376 | 702 | 27,082 | -136 |
| 01 | 1 | 376 | 770 | 27,218 | +0 |
| 02 | 1 | 376 | 770 | 27,218 | +0 |
| 03 | 0 | 456 | 822 | 27,322 | +104 |
| 05 | 3 | 376 | 874 | 27,426 | +208 |
| 09 | 2 | 408 | 926 | 27,530 | +312 |
| 3B | 4 | 376 | 900 | 27,478 | +260 |

On 616 and 621 only the entry classifier runs. The same material
change costs 130. The 84 synthetic calls also test a stationary
player and opposite signs. On material 02 with positive previous
velocity, turning left in the isolated helper gives −376.
Entering with negative velocity and continuing left gives −456.
A zero VX takes the facing bit of +$11 for classification. Keep
the requested sign at +$69 separate.

## Dash and wall requests

* On 621 the dash starts at speed 885, timer 31. The late
  [floor resolver](../native-code/x2/x2-terrain-slopes.md) keeps
  the fractional Y byte through the ascent. The ground switches
  to $3B on 632.
* On 633 `08:BC79 INC $57 / LDA $57 / CMP #$50` reaches 80.
  `STA $5B / STA $5A` writes 2 and $58 advances to 6. The
  `08:9602 JSR $BBD1` interval costs 6,758. The other calls
  cost 1,140 (42), 6,642 (20) or 6,640 (20).
* Dust requests occupy slots 2, 4, 5, 6, 7 and 3 on 623, 627,
  631, 635, 639 and 643. Slot 3 was used by a spark on 624.
  Its integer position at allocation can still be stale. These
  checks compare the slot choices. They do not assign that old
  position to the displayed spark.
* On 644 `08:9CC3 JSL $08D5B5` checks clearance. `JSR $C3BF`
  restores descriptor $A153. `08:BA1B` loads air speed $0375.
  The first call leaves the position unchanged at VX 0 and
  VY 1,363. Movement on 645 adds 885 to X and subtracts 1,299
  from Y.
* The wall contact on 660 corrects X988 to 985 while retaining
  fraction 177. Action $10 starts on 663. On 664 the kick
  request places ID $10 in slot 2 at (999,631), +$11 = $64.

## The 686 gate

A separate call to the [heart handler](p01-neons-life.md) from
the item entry reproduces six writes to the player. `01:E4A3`
sets +$0E to 1. `08:DC7B..DC90` writes 8, 2, 1, $98 and $0B at
+$6A, +$A6, +$6E, +$A3 and +$A5 respectively. Four bytes change.
The heart's $1F2B latch takes both branches at $CF18 and $CF24.
The interval **$CF10 → $CF2F costs 188**, split into 102 before
$CF1E and 86 after.

Clearing the latch in a copy reaches $CF26 in 24,060 clocks.
This includes a 23,884-clock terrain call also accepted by the
late helper. The only player differences in that copy are +$29
and +$2A. The two paths end at different addresses. Never add
this hypothetical terrain call to the recorded display.

## Reproduction

The full replay checks the same 498 low-WRAM samples, 18,368
callbacks and 1,247 additional beam stamps as the item report.
It rechecks the complete 192-byte player at the two boundaries
on each visit and compares the early checkpoints. The receipt
includes hashes over the 83 small pools after the early calls.
This is CPU evidence for X2 USA. The placement and timing of
rendered pixels and host audio are outside the test.

`visits` gives display, early CPU, early managed, late CPU and
charge clocks, action, substate, early X/Y and VX/VY, early
+$2B/2D/2E/2F, final X/Y and +$2B/2D/2E, dash timer, dust count,
charge count, phase, level, timer and index. `slopes` records
material, early clocks, $D71C call count, $BE9B/$BEA3/$9812
offsets when present, VX, raw X and +$65/66. `controls` gives
material, entering VX, right flag, table byte index, new VX
and lookup clocks.

```sh
cd tools/parity
python -B native_x2_neons_climb.py --verify
python -B -m unittest test_x2_neons_climb
python -B native_x2_neons_climb.py --verify --rom
python -B native_x2_neons_climb.py --verify --private "$PAIRED" \
  --reference-dir "$LOW_SERIES" --tasks "$TASK_SERIES" --build "$TRUSTED_GAMEPLAY_BUILD"
```

Use the approved `XSHARP_TEST_ROM_X2`, private recording directories
and a trusted Release build with portable symbols. The check verifies
16 source documents. Use `--write` with all private arguments for
regeneration. Keep media, state and raw traces private.
