# P01 · X2 USA · Neons, extra life to heart tank

**Keep the floor bit in the freed item slot.** On 614 the life
leaves $1518 with Y fraction $DC, VY −110 and floor flags $04.
The heart inherits all three on 623. It resets VY on 625. On 627
it consumes bit 2 of +$2B **before** its own first floor check.
Clearing just that byte delays the supported state until 631 and
adds **26,288 intrinsic master clocks** to the isolated item calls.
Clearing just the Y fraction changes the resting Y by 36 subpixels
even though the total work still agrees.

[Data](p01-neons-life.json) ·
[Generator](../../../tools/parity/native_x2_neons_life.py) ·
[Tests](../../../tools/parity/test_x2_neons_life.py) ·
[Related Reploid slot](p01-neons-release.md)

## Engine handoff

At [`78be450ea`](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Tests/X2AirborneSearchTests.Approach.cs)
[X2PlacedLifeWork](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Gameplay.X2/X2PlacedLifeWork.cs) agrees on **88/88**
supported visits from 525 to 612. Each test compares all 48 slot
bytes, the submitted sprite record and handler clocks, totaling
995,512. Three calls need further work in this path.

1. **613** reaches the vertical contact test. The helper refuses
   the visit before writing any state. With player X836 it agrees
   on 11,156 clocks. Setting the HP byte to $80 instead gives 8,778.
   The actual award costs **12,360** and leaves the item queued
   for drawing on this visit.
2. **614** enters routine 04. The helper rejects this mode. The
   CPU spends **792** clocks, clears the slot header and keeps the
   placement marker at `7E:FA34` equal to 1.
3. **623** reaches the heart with all sixteen item slots supplied.
   [X2TriggerPlacementBuffer.Allocate](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/XSharp.Gameplay.X2/X2TriggerPlacementBuffer.cs)
   currently accepts type 0 only for selector/subtype 04/80. It
   refuses 0B/01. A control changes only that pair to 04/80. The
   accepted path preserves all three fields and returns 1,770
   clocks. This control checks retention, without assigning that
   cost to a future heart implementation.

## Where the life is awarded

The slot at D=$1518 is the first of sixteen 48-byte records.
`00:CFF1` copies the integer X and Y words to +$22/+24, clears
bit 7 of +$0E and jumps through `($F59A,X)` with twice the ID.
This preamble costs 360 and is outside the table. DBR is $06
and A/I are 8-bit on entry at `00:F5E0 JSL $01D90E` for the
life or `00:F603 JSL $01E345` for the heart. The listed clocks
include JSL and RTS. For headerless file offsets, bank $00 uses
the low 15 bits and bank $01 adds $8000. Bank $08 adds $40000.

The life comes from `29:D673` (file $14D673), selector 04 with
subtype $80, at (848,688). Its original event link is $FA34.
The [placement](https://github.com/sharivan/XSharp/blob/78be450ea58391343df487a277d8339b13e9d38e/docs/parity/x2-moth-interrupt-boundary.md) and first
landing precede this window. In the table, X and Y are the
player's integer coordinates during the item call. Item raw Y
and signed upward VY use 1/256 pixel. +$2F controls floor reach.

| Display | Player | Mode/action/step | Item raw Y | VY | +2B | +2F | Lives | Clocks |
| --- | --- | --- | ---: | ---: | --- | --- | ---: | ---: |
| 525 | 796,788 | 02/04/01 | 176,092 | -110 | 04 | 00 | 2 | 11,156 |
| 589 | 825,709 | 02/04/01 | 176,092 | -110 | 04 | 00 | 2 | 11,124 |
| 612 | 836,673 | 02/04/01 | 176,092 | -110 | 04 | 00 | 2 | 11,156 |
| 613 | 839,674 | 04/04/01 | 176,092 | -110 | 04 | 00 | 3 | 12,360 |
| 614 | 843,676 | 00/00/00 | 176,092 | -110 | 04 | 00 | 3 | 792 |
| 624 | 869,670 | 02/00/00 | 153,052 | -110 | 04 | 28 | 3 | 3,024 |
| 625 | 873,668 | 02/00/01 | 153,052 | 0 | 04 | 28 | 3 | 1,328 |
| 626 | 876,666 | 02/02/01 | 153,107 | 0 | 04 | 28 | 3 | 3,466 |
| 627 | 880,665 | 02/04/01 | 153,418 | -55 | 04 | 00 | 3 | 12,460 |
| 628 | 883,663 | 02/04/01 | 153,418 | -55 | 04 | 00 | 3 | 11,008 |
| 660 | 988,613 | 02/04/01 | 153,418 | -55 | 04 | 00 | 3 | 11,008 |
| 685 | 992,589 | 02/04/01 | 153,418 | -55 | 04 | 00 | 3 | 11,008 |
| 686 | 996,591 | 02/06/02 | 153,418 | -55 | 04 | 00 | 3 | 13,426 |

The life costs **1,008,664** across 90 calls. `01:D90E LDX $01 /
JSR ($D917,X)` selects $D945 at mode 02. `01:D95B JMP ($D95E,X)`
selects $DA17 at action 04. With support, the negative subtype
skips the dynamic lifetime. `01:DA49 JSL $00D859` precedes the
award check. `LDA $09FF / AND #$7F / BEQ $DA63` skips contact at
masked HP zero. Otherwise `REP #$10 / LDX #$09D8 / JSL $08D865`
tests the player. The result is carry, preserved by `SEP #$10`.

On 612 the descriptor at `06:E34D` places the receiver at
(849,685) with half sizes (6,9). `06:A153` places the player
at (836,672) with half sizes (6,14). Horizontal separation 13
exceeds 12. On 613 the player center is (839,673), within both
limits. The overlap routine starts at 8,212 on each visit and
returns at 10,444 and 11,204 respectively. Tests at the four
edges confirm inclusive player-origin ranges **837–861** and
**663–709**. Crossing to a negative component adds 54 per axis
when the branch reaches that component.

On carry set `01:DA6D LDA #$09 / CMP $1FB3` distinguishes three
cases. Below nine, `JSL $008549` queues request $1A and `INC
$1FB3` takes the count from 2 to 3. Exactly nine skips both
operations and costs 11,754. Above nine clamps to nine without a
request and costs 11,818. All three branches write mode 04.
On the next visit `01:DA68 JSL $00DB5C` clears words +$00,
+$02 and +$0E. `01:DA89` still refreshes descriptor +$20.
The vacant record stays unchanged through 622.

## Reuse controls

The heart comes from `29:D69A` (file $14D69A), selector 0B and
mask $01, at (1008,597). `00:DD69..DD92` writes integer Y,
selector, mask, integer X, status and link $FA4D. The new marker
at `7E:FA4D` is 1 alongside the previous marker. See the
[decoded life and heart branches](../native-code/x2/x2-life-cycle.md).

- **624** checks the mask against $1FD3, installs descriptor
  $E66D at +$20 and writes $28 to +$2F. No motion occurs.
- **625** takes `01:E3B5 REP #$20 / STZ $1A / STZ $1C`, removing
  both velocity words. Gravity at +$1E becomes 55.
- **626** tests bit 3 of +$2B. It is clear. `JSL $00D919`
  adds 55 to raw Y. Fraction $DC becomes $13 with a carry into
  integer Y. The negative speed selects action 02 and resets VY.
- **627** takes `01:E3F6 LDA $2B / BIT #$04`. The inherited bit
  selects `STZ $2F` and action 04. It still integrates another
  55 and submits the sprite before `01:E41A JSL $01D386`.
  The widened floor check changes integer Y from 598 to 599 at
  `08:D261` while retaining fraction $4A. +$2B is recomputed
  as $04 only after the action choice.

Each control changes only the listed inputs on 624. It carries
the complete resulting slot forward through 686 while supplying
the same camera, player and other external inputs on each visit.
A separate CPU fixture creates and collects a life from scratch
and reproduces the first twelve heart calls of every case.

| Initial fraction | +2B | Initial VY | First action 04 | Last raw Y | Last VY | 63 calls | Difference |
| ---: | --- | ---: | ---: | ---: | ---: | ---: | ---: |
| 220 | 04 | -110 | 627 | 153,418 | -55 | 675,146 | +0 |
| 0 | 04 | -110 | 627 | 153,454 | -55 | 675,146 | +0 |
| 220 | 00 | -110 | 631 | 153,420 | -275 | 701,434 | +26,288 |
| 220 | 04 | 0 | 627 | 153,418 | -55 | 675,146 | +0 |
| 0 | 00 | 0 | 632 | 153,530 | -330 | 709,730 | +34,584 |

The controls reach contact on 686 with the same external player
trajectory. Altering total work could change the full scheduler.
Only the first row has an independently observed route.

## Contact changes the current dispatch

Before player terrain correction on 660 the item reads X988. The
display ends at X985. For the pickup use coordinates at dispatch.
On 685 the horizontal separation is 16. On 686 the heart at
(1008,599) sees a player origin of (996,591). Its descriptor
`06:E66D` has half sizes (6,8). The separation equals the inclusive
X limit 12. On copies of 686, X995 misses. At X996, Y578 and
622 hit while 577 and 623 miss. Masked HP zero and $1F1D nonzero
also prevent contact in `01:D40B`.

`01:E452..E45B` selects action 06, writes $1F4F and immediately
enters $E463. `TSB $1FD3` changes $B6 to $B7. With capacity below
32 the routine sets $1F25–$1F2B to 1 and raises bit 7 of the
item header. In the very same display `00:CF21 LDX $1F2B / BNE
$CF2F` skips `$CF26`. The paired task trace has **seven** of the
usual eight callbacks. Subsequent [held visits](p01-moth-workers.md)
and [HUD release](p01-moth-full.md) are covered separately.

## Reproduction and scope

The [recording checks](p01-neons-exit.md#reproduction-and-scope)
cover 498 low-WRAM samples and 18,368 callbacks through 686.
The additional pass verifies 1,247 timestamps and beam positions
on 531–686, including 631 beyond the [second hop](p01-neons-second-hop.md).
All 153 item handlers run again from independent copies of the
CPU state with ordered marker times, 48 slot bytes and five flags
or counters compared. The receipt also checks 31 selected writes.
This is X2 USA CPU evidence. Graphics, audio and a complete managed
route beyond the entrance remain unverified.

`visits` records display, clocks, player X/Y, descriptor, flags,
status, mode, action, step, raw Y, VY, +$2B, +$2F, lives, heart
mask, $1F4F and both event markers. Write records contain display,
instruction, low-WRAM offset, width, value and resulting fraction.
The last dispatch digest covers only the seven observed PC and
clock pairs and a separate 54-byte state. The preceding dispatch
digests accumulate from 492.

```sh
cd tools/parity
python -B native_x2_neons_life.py --verify
python -B -m unittest test_x2_neons_life
python -B native_x2_neons_life.py --verify --rom
python -B native_x2_neons_life.py --verify --private "$PAIRED" \
  --reference-dir "$LOW_SERIES" --tasks "$TASK_SERIES" --build "$TRUSTED_GAMEPLAY_BUILD"
```

Use the approved `XSHARP_TEST_ROM_X2`, private recording directories
and a trusted Release build with portable symbols. The check verifies
8 source documents. Use `--write` with the full private inputs to
regenerate the report. Keep media, state and raw traces private.
