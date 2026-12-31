# P01 · X2 USA · Speed Burner across the Heart Tank

**The weapon and camera gates are one visit apart.** The heart
closes late terrain and camera work on **610–698**. The weapon keeps
its prior animation and still submits on **611–699**. When X resumes,
the camera clamps his integer X to 1016 *after* the aura has copied
1019–1021. Floor contact stays $04. Left input ends the rightward
dash on 716 with **five counts left**.

[Receipt](p01-burner-aura.json) · [Generator](../../../tools/parity/native_x2_burner_aura.py) ·
[Tests](../../../tools/parity/test_x2_burner_aura.py) · [Earlier free release](p01-burner-recovery.md) ·
[Heart timing](p01-moth-workers.md)

## Engine handoff

The local Release comparisons on [`78be450ea`](https://github.com/sharivan/XSharp/tree/78be450ea58391343df487a277d8339b13e9d38e)
and [`12d90e3ea`](https://github.com/sharivan/XSharp/tree/12d90e3ea87b48a14846a9298e24379a6834dbf2) returned
the same predictions for the 114 displays. Keep the following boundaries
separate in a longer admission test.

* On 607 [ReleaseAirborneBurner](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp.Gameplay.X2/X2AirborneBurnerTask.cs)
  requires a free rising jump in $06/02. The recording releases in
  $10/04 during a wall kick. On all 20 subsequent dash decisions the
  same file's `MeasureAirborneBurner` rejects the live inputs even
  with shot and arm fields supplied. On 608 the owner still enters
  as $10/04. On 609 onward the prior floor bit is set. On 700 the
  player first has to consume a pending request in $18.
* [FromInitialState](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp.Gameplay.X2/X2NormalGameplayClock.cs) exposes zero
  for both weapon counts in all 114 sampled entries. On 608–717
  the source bytes are both one. This describes the narrow import
  helper. The carrier test supplies the live post-player motion,
  action and counts explicitly and keeps one task across the scan.
* `X2AirborneBurnerTask.Visit` agrees on **22/22** admitted
  handlers and **132,338** intrinsic master clocks. This includes
  charge ownership, visibility, integer copies with the slot's own
  fractions, image, timer, attributes, retirement and the contact
  gate. [X2SpeedBurnerDashControl](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharpShared/Engine/Players/X2/X2SpeedBurnerDashControl.cs)
  agrees on **20/20** decisions when given the contacts and input,
  including 19 displacements and the ground recovery on 716.
  These controls rely on the caller to choose their visits.
* [Late terrain](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp.Gameplay.X2/X2LatePlayerWorkPlanner.cs) and
  [camera tracking](https://github.com/sharivan/XSharp/blob/12d90e3ea87b48a14846a9298e24379a6834dbf2/XSharp.Gameplay.X2/X2TrackingCameraWorkPlanner.cs) agree
  on all **25** calls each, totaling **410,320** and **139,826**
  clocks respectively. The camera test imports bounds once and
  feeds the terrain result into tracking. A direct player-to-aura
  comparison against end-of-display coordinates would miss both
  the floor correction on 608 and the camera writes on 704–715.

## Ordering and clocks

The display number follows the Burner recording. Coordinates here
are integer pixels. Player is the interval `00:CEA4→CEA8`. Scan is
`CEA8→CEBD`. Handler is the $F9CC wrapper including its RTS inside
the scan. Terrain is `CF1A→CF1E`. Camera is `CF26→CF29`. A zero in
these last three cost columns marks a skipped call. Gated submission
is already included in Scan.

| Display | Action/step | +52 | Early X,Y | Slot X,Y | Final X,Y | Player | Scan | Handler | Terrain | Camera |
|---:|---|---:|---|---|---|---:|---:|---:|---:|---:|
| 607 | 10/04 | 20 | 983, 599 | 983, 599 | 983, 599 | 23,490 | 9,664 | 6,802 | 22,428 | 5,534 |
| 608 | 5E/01 | 23 | 988, 599 | 988, 599 | 988, 591 | 18,392 | 5,310 | 2,448 | 24,494 | 5,534 |
| 609 | 5E/01 | 22 | 992, 591 | 992, 591 | 992, 591 | 15,722 | 13,930 | 11,068 | 16,508 | 5,534 |
| 610 | 5E/01 | 21 | 997, 591 | 997, 591 | 997, 591 | 11,712 | 5,310 | 2,448 | 0 | 0 |
| 611 | 18/00 | 21 | 997, 591 | 997, 591 | 997, 591 | 9,460 | 3,444 | 0 | 0 | 0 |
| 612 | 18/00 | 21 | 997, 591 | 997, 591 | 997, 591 | 8,986 | 3,444 | 0 | 0 | 0 |
| 630 | 18/00 | 21 | 997, 591 | 997, 591 | 997, 591 | 9,010 | 3,444 | 0 | 0 | 0 |
| 631 | 18/00 | 21 | 997, 591 | 997, 591 | 997, 591 | 9,036 | 3,444 | 0 | 0 | 0 |
| 699 | 18/00 | 21 | 997, 591 | 997, 591 | 997, 591 | 9,036 | 3,444 | 0 | 16,508 | 5,534 |
| 700 | 5E/01 | 20 | 1001, 591 | 1001, 591 | 1001, 591 | 17,170 | 13,854 | 10,992 | 16,508 | 5,534 |
| 703 | 5E/01 | 17 | 1015, 591 | 1015, 591 | 1015, 591 | 11,076 | 5,310 | 2,448 | 16,508 | 5,534 |
| 704 | 5E/01 | 16 | 1019, 591 | 1019, 591 | 1016, 591 | 11,758 | 5,310 | 2,448 | 16,508 | 5,644 |
| 705 | 5E/01 | 15 | 1021, 591 | 1021, 591 | 1016, 591 | 11,052 | 13,962 | 11,100 | 16,508 | 5,644 |
| 715 | 5E/01 | 5 | 1020, 591 | 1020, 591 | 1016, 591 | 11,052 | 5,310 | 2,448 | 16,508 | 5,644 |
| 716 | 20/00 | 5 | 1016, 591 | 1020, 591 | 1016, 591 | 11,184 | 12,470 | 9,608 | 6,200 | 5,644 |
| 717 | 06/00 | 5 | 1016, 591 | – | 1016, 591 | 16,932 | 3,406 | 544 | 12,044 | 5,644 |

1. **607–609.** The player spends two energy units, $1FC9 going
   from $5A to $58. With D=$09D8 the allocator increments +35
   and occupies $10D8 with ID $17. [The weapon](../native-code/x2/x2-pool-f90d-17.md)
   sets +7D and queues $DC then $DE because player +5E bit 2
   is clear. On 608 the player enters $5E/01, sets the high VY
   byte to $FF and keeps the low $13, giving −237. Each dash
   step adds $0475 to X in 1/256 pixels. Only X integrates here.
   Later on 608, $08:D261 writes integer Y 591 over 599. The
   player's Y fraction remains $CB. The weapon's own X and Y
   fractions remain $40 and $10. It first sees 591 on 609.
2. **610.** After the fourth weapon call the
   [heart](../native-code/x2/x2-life-cycle.md#01e488)
   sets the seven gates. [The hold request](../native-code/x2/x2-intro-door.md#08dc64)
   saves $5E/01 at player +6A/+A6. It sets +6E and queues $98
   in +A3. The late bypass costs 188 clocks through $CF2F.
3. **611–699.** The regular player dispatch still runs on all 89
   visits, totaling **803,702** clocks. +52 stays 21 while
   [the direction timer](../native-code/x2/x2-shared-08c52e.md#08c558)
   counts down from 20. The parser clears +7F on 630. The weapon
   scan costs **3,444** each time. All 64 slot bytes match their
   610 values. $D859 resubmits the slot on each of these visits.
   The two grants on 694 and 698 still have the dirty HP bit
   at $CF49. The later HUD work clears that bit. On 699 the
   item reopens the gates after the scan, so terrain and camera
   can run in this same visit.
4. **700.** The release queued $DE in +A3 with +A5 bit 7 set.
   $08:962B restores step **1** from +A6 after action initialization.
   The $AD01 setup is skipped and the timer moves to 20. Raw X
   increases from 255,304 to 256,445. The image timer of one
   expires, advancing the aura from image 2 to 0.
5. **704–717.** The horizontal [camera](../native-code/x2/x2-camera-scroll.md#00e08f)
   exceeds effective maximum 768 during follow. The right edge
   comparison uses the player's integer X plus eight. Equality
   qualifies for a write. $00:E0B0 writes 1016 on 14 visits,
   changing the integer on the first 12. The low fraction keeps
   advancing. On 716 and 717 the same store writes 1016 over 1016.
   All 14 pay the extra 110 clocks.
6. **716–718.** [The airborne action](../native-code/x2/x2-speed-burner.md#08ad4c)
   exits on the opposite direction before motion or decrement.
   It clears +30, selects $20 from the floor bit and leaves +52=5.
   The slot moves to routine $0A with +30=$0A and loses submission.
   The next player visit selects $06/00. The following weapon
   scan clears both counts and frees $10D8 on 717, leaving stale
   coordinates. The jump reaches $06/02 on 718.

## Instruction boundaries

Headerless X2 USA SHA-1 `637079014421563283CDED6AEAA0604597B2E33C`. Bus and file
offsets are hexadecimal. DB=$06 in these local dispatches. M and X
denote operand and index widths. Direct pages differ by owner.

| SNES | File | M/X | Decoded operation and effect |
|---|---|---|---|
| `00:CEA8` | `004EA8` | 8/8 | `STZ $0A04` clears player +2C. With $1F35 clear, `LDA $1F25 / BEQ $CEBA` selects the regular scan. |
| `00:D0C2` | `0050C2` | 16/8 after REP | `LDA #$10D8 / TCD` starts the nine-slot scan. `LDA $00 / BEQ / BPL` separates empty, positive and negative status. For the positive slot `LDA $0E / BPL` skips submission when N clears. |
| `00:F9CC` | `0079CC` | 8/8 | `JSL $02B04C / RTS`. With D=$10D8, `LDX $01 / JMP ($B051,X)` indexes the state words without doubling. States $00, $02 and $0A occur here. |
| `02:B04C` | `01304C` | 8/8 | State zero initializes. `JSR $B10C` copies integer words. At $B0CD, `LDA $30 / EOR #$01 / STA $30` alternates contact. The gated scan skips this entire handler. |
| `02:B0BE` | `0130BE` | 8/8 | `LDA #$0A / STA $01 / STA $30` defers release. $B102 and $B105 clear player +35 and +7D only on the next admitted scan. |
| `01:E48E` | `00E48E` | 8/8 | `STA $1F25` starts the seven stores. $E4AE calls $08:DC64. $01:E502 starts the corresponding clears and $E51F calls $08:DC9C. |
| `08:DC64` | `045C64` | 8/8 after SEP | `LDX $0A7B / BPL $DC7B` selects saving the current action and step. The release uses `ORA #$80 / STA $0A7B` and `TSB $0A7D`. |
| `08:9611` | `041611` | 8/8 | With D=$09D8, `LDA $A3` supplies the pending action. `LDA $A5 / BPL $962D` skips the saved step when N clears. Otherwise `TRB $A5 / LDA $A6 / STA $03` restores it. |
| `08:AD27` | `042D27` | 8/8 | `LDA $5E / BIT $04` uses the direct-page fraction as a mask. When Z clears, `STZ $2F` costs 24 extra clocks. The trace takes this path nine times. |
| `08:AD37` | `042D37` | 8/8 | `BIT $5E / BNE $AD47` would stop on side contact. Here `BIT $37 / BEQ $AD4C` selects motion unless left is held. In recovery, `BIT #$04` at $BA7D chooses the ground branch. |
| `00:E08F` | `00608F` | 16/8 | With D=$1E58, `LDA $10 / CMP $05 / BPL $E0B3` bypasses right correction at equal camera positions. With a greater candidate, `ADC #$0008 / CMP $0000 / BMI $E0B3` compares against the right edge. $E0B0 writes only $09DD..DE. |

## Isolated controls

These branches change in-memory probe inputs only. They do not
occur on the recorded path.

| Change | Result |
|---|---|
| Open $1F25 for the 611 scan and carry only that resulting slot into a second open scan | $18 fails the burning-action test. The slot begins retirement at 611 and clears on 612, **105 displays early**. The forced managed visits also cost 9,608 and 544 before the fixed scan overhead of 2,862. |
| On 611 clear only bit 7 of weapon +0E | The gated scan skips $D859, costing 2,546 instead of 3,444. |
| On 700 clear +A5 bit 7 | The same raw X hides a different pose and timer 23. The player costs 18,630, **1,460 more**. Keeping the restore flag and forcing saved step zero gives 18,744. |
| On 704 give the effective maximum X the value 776 | Camera reaches 776. Player X stays 1019. Separate $E08F controls exercise values either side of the equality tests. |
| On 716 clear Left in both held and newly pressed directions | Movement reaches 1021 before terrain, in $5E/01 with four counts. Keeping Left and removing support gives $56/00. Adding side contact reaches $20/00 by the earlier branch. |

## Checks and limits

The comparison begins at the pinned movie state and predicts
through display 718. On 189–718 it checks 16,000 scheduled CPU
callbacks and all 530 low-WRAM blocks against the paired controls.
A fresh muted Linux BizHawk 2.11 BSNESv115+ run under Xvfb with
Lua collected 19,545 callbacks and 798 matching memory states.
Its log reports one Waterbox hash warning and two X11 BadMatch
warnings. On 605–718 the check compares **1,051** entries at
ten sites, including CPU registers, timestamps and beam positions.
It independently reruns each player, weapon and late interval
from its local entry, checking clocks and both the player block
(192 bytes) and weapon block (64 bytes), **342** intervals.
The CPU comparisons do not establish pixel parity, damage outcomes
against an enemy or a complete managed replay. This is an X2-only
test. No equivalent timing in X1 or X3 is assumed.

`visits` stores display, seven clock counts (player, scan, handler,
terrain, camera, late envelope and AD27 branch), action, step,
+52, +5E, +7F, +80, early and final raw XY, final +2B, +35, +7D,
+6A, +6E, +A3, +A5, +A6, slot +00, +01, +0E, +13, +17, +30,
integer slot X and Y, then the two gate samples. `writes` stores
display, writer PC, low address, bit width and value. `variants`
stores clocks, mode, step, timer, raw player X, slot +01/+0E/+30,
AD01 and E0B0 execution flags, then camera X.

```sh
cd tools/parity
python -B native_x2_burner_aura.py --verify
python -B -m unittest test_x2_burner_aura
python -B native_x2_burner_aura.py --verify --rom
python -B native_x2_burner_aura.py --verify --private "$PAIRED" \
  --reference-dir "$LOW_SERIES" --tasks "$TASK_SERIES" --build "$TRUSTED_GAMEPLAY_BUILD"
```

Use the approved `XSHARP_TEST_ROM_X2` and the Burner route from
[the paired collector](../../../tools/parity/linux_x2_moth_full.py).
For the independent task capture see `x2_stage_task_clock.py` at
the referenced engine revision. Use a trusted Release build with
portable symbols for the 29 source checks. Add
`--earlier-build` for the optional earlier revision comparison.
Use `--write` with the private arguments for regeneration.
Keep the movie, state, image, firmware and raw traces private.
