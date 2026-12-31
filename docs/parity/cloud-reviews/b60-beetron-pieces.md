# X2 B60 | Beetron fragment visibility after impact

The two consecutive lethal contacts have different causes for an empty image. Tick 56 cancels the
wall edit and suppresses the terminal burst. Tick 57 executes the edit first, then issues seven
more pieces at the end of the fall. All seven can miss the screen. Changing only the camera after
they initialize gives **70 visits with visible pieces**. At a wall, queue choice alone changes the
winning OBJ color index at 413 screen points across the burst.

USA X2 SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. These are controlled CPU and CX4 executions with a
reconstructed 256 × 224 OBJ plane. The earlier [wall](../native-code/x2/x2-shared-07d47b.md)
and [fatal contact](../native-code/x2/x2-shared-07d558.md) studies establish the mechanics.
This test follows every terminal fragment from allocation through packing, clipping and overlap.

## Counts after the terminal request

Age 0 is the initialization pass. The first empty age includes all remaining small effects.
Each actor is one submitted fragment on one visit. Cells count its accepted OAM components.
Dots count coordinates whose first opaque OBJ belongs to a fragment, once per visit. Visible
counts visits with at least one such dot, with first and last ages in parentheses. Gaps are possible.
The last column compares native order with sorting the same projected objects by increasing WRAM
address. It counts owner changes involving a fragment, then changes that also select another
CGRAM index. The comparison retains internal component order.

| Trial | Origin | Camera | Born | Actors | Cells | Dots | Visible | Empty age | Owner / index |
| --- | --- | --- | ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| Wall 2 | 331,2747 | 192,2640 | 23 | 708 | 1141 | 43,383 | 73 (1–75) | 84 | 439 / 413 |
| Wall 45 | 1723,1563 | 1584,1456 | 23 | 708 | 1141 | 43,383 | 73 (1–75) | 84 | 439 / 413 |
| Hit 17 | 280,2818 | 192,2640 | 7 | 180 | 568 | 19,461 | 55 (1–57) | 74 | 333 / 312 |
| Hit 55 | 357,2866 | 192,2640 | 7 | 160 | 490 | 17,957 | 52 (1–56) | 68 | 384 / 363 |
| Hit 56 | 357,2866 | 192,2640 | 0 | 0 | 0 | 0 | 0 | 17 | 0 / 0 |
| Hit 57 | 581,2786 | 192,2640 | 7 | 0 | 0 | 0 | 0 | 1 | 0 / 0 |
| Hit 57 centered | 581,2786 | 453,2674 | 7 | 216 | 680 | 25,504 | 70 (1–74) | 82 | 83 / 62 |

- Walls use stage 04 events 2 and 45 and the strips at (384,2704) and (1776,1520).
  The [wall fixture](../../../tools/parity/test_x2_beetron_walls.py) admits the actor and both links,
  places the body at impact, runs $07:D403 and starts the edit at the same controlled tick 155.
  Both allocate seven body pieces followed by sixteen $CC pieces. Age 0 submits none of them.
  Age 1 submits 12 (18 cells, 609 dots), age 2 submits 11 (20 cells, 800 dots).
- The [damage fixture](../../../tools/parity/test_x2_beetron_defeat.py) reapplies a published
  buster record 16 times, controlling the final hit tick. The next visit initializes the fall.
  Its 180th step is age 0 here, at hit + 181. Totals exclude the earlier wall burst on tick 57.
  Tick 56 still has 17 nonempty effect commands after descent despite zero terminal fragments.
- Both tick 57 runs give the same digest for seven 32-byte slots before the camera change.
  Relative X is 389. Even the leftmost piece at −18 fails the broad test at age 1.
  Moving the camera to (453,2674) immediately after initialization preserves the allocations
  and exposes the first four submissions (10 cells, 442 dots). This is a sensitivity control.
  The actual camera path and firing cadence in a casual playthrough remain open.

## Which color wins

At age 1, OAM coordinate (120,98) on event 2 has **slot 19** from $18D8 ($CA, queue 0)
in front of slot 33 from $1818 ($C4, queue 2). With priority rotation disabled the smaller
physical OAM index wins between opaque OBJs. The result is CGRAM $D1 instead of $DF,
BGR555 $28C5 versus $10A6 in the initial palette.
Event 45 has the same geometry with $E1 and $EF under the alternate binding.
The first visible visit already accounts for 199 owner changes and 196 index changes per wall.
An index difference is not necessarily a color difference at every coordinate.

The CPU runs $00:D25A to $00:D29D in a copy after each enemy and small-slot pass.
The probe records $00:D42A and checks every packed $6220 + 16i entry, including its assembly
pointer. All 417 visits are counted, including 358 nonempty commands. Each nonempty command
runs the CX4 object program. Accepted components and their physical slots match the projection
after a 16-slot reservation. Per-row checks reject more than 32 OBJs or 34 tile columns from
the included actors. Each opaque point comes from the selected 4bpp tile, with flips and clipping.

## Selector path and state

Small ID $2B uses $06:EB38 + 4 × (launch selector & $7F). Its descriptor supplies resource $3F,
group $32, animation and queue. Here +$11 holds attributes, +$12 the queue, +$14 the animation
PC, +$16 the group, +$17 the image with a flag in bit 7, and +$18 the tile bias. The script
begins with duration 16 and flag $80. All rows below were seen on live slots of the controlled
passes. $C9 is absent and $CB precedes $CA. SNES bus addresses and headerless file offsets
are hexadecimal. Image and queue are decimal.

| Launch | Descriptor bus / file | Script | Start bus / file | Image | Assembly bus / file | Queue |
| --- | --- | --- | --- | ---: | --- | ---: |
| $C4 | 06:EC48 / 036C48 | $11 | 2F:E905 / 17E905 | 30 | 0E:DF90 / 075F90 | 2 |
| $C5 | 06:EC4C / 036C4C | $12 | 2F:E90A / 17E90A | 31 | 0E:DF99 / 075F99 | 0 |
| $C6 | 06:EC50 / 036C50 | $13 | 2F:E90F / 17E90F | 32 | 0E:DFAA / 075FAA | 2 |
| $C7 | 06:EC54 / 036C54 | $14 | 2F:E914 / 17E914 | 33 | 0E:DFBB / 075FBB | 0 |
| $C8 | 06:EC58 / 036C58 | $15 | 2F:E919 / 17E919 | 34 | 0E:DFD0 / 075FD0 | 0 |
| $CB | 06:EC64 / 036C64 | $18 | 2F:E928 / 17E928 | 36 | 0E:DFDD / 075FDD | 0 |
| $CA | 06:EC60 / 036C60 | $17 | 2F:E923 / 17E923 | 35 | 0D:C661 / 06C661 | 0 |
| $CC | 06:EC68 / 036C68 | $19 | 2F:E92D / 17E92D | 37 | 0D:D2DD / 06D2DD | 0 |

Stage 04 entry $2A:B2DC points to $2A:B366. The controlled selectors 0 and 2 choose lists
$2A:B7E0 and $2A:B812. Their $3F records at $2A:B7EC and $2A:B81E select the same 3,584 bytes
and destination words $7200, $7400, $7600 and $7800 (1,024 / 1,024 / 1,024 / 512 bytes).
The stage loader supplies bias $20 and attributes $2B or $2D, with the same palette from
$05:B8C0 (file $02B8C0) in OBJ 5 or 6. Common effect tiles use the shared page. Each binding
is injected at $7F:823F and $7F:833F. Which list is resident at each wall during a full run
requires a separate room capture.

D is $0D18 for the body and $1818 + 32i for a small slot. DBR is $06. Decimal mode is clear.
Widths precede each selected instruction. The release gate uses camera-relative X in [−64,320)
and Y in [−64,288) before flight. The draw gate uses X in [−32,288) and Y in [−16,240)
after motion. A piece can survive offscreen, advance its animation and alternate submissions.

```asm
File    Bus       M  X  Instruction      Effect
03D489  07:D489   8  8  JSR $D717        Wall burst before the terrain edit
03D5CC  07:D5CC   8  8  JSR $D717        Timed fall with the terminal latch set
00F090  01:F090   8 16  LDA ($0E),Y      Descriptor in bank $06 via slot scratch
00F0DF  01:F0DF  16 16  TDC              Start deriving slot parity from D
00F0E8  01:F0E8   8 16  STA $0B          Replace launch selector with $00 or $20
00F10C  01:F10C   8  8  JSL $00D813      C clear permits motion
00F11B  01:F11B   8  8  JML $00DB5C      Outside the broad window, release
00F11F  01:F11F   8  8  JSL $00D919      Integrate each surviving piece
00F123  01:F123   8  8  JSL $08C673      Run animation even if this age will be hidden
00F127  01:F127   8  8  LDA $10          Age in small slot
00F129  01:F129   8  8  LSR A            C holds age parity
00F12A  01:F12A   8  8  LDX $0B          Z set for even slot, C remains intact
00F12E  01:F12E   8  8  BCS $01:F138     Odd slot skips odd age
00F132  01:F132   8  8  BCC $01:F138     Even slot skips even age
00F134  01:F134   8  8  JML $00D859      Check tighter window for submission
00F138  01:F138   8  8  RTL              Hidden visit returns to dispatcher
```

## Engine handoff

At [XSharp 79557df3ad](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Enemies.X2/X2EnemyDebris.cs), [body emission](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Enemies.X2/Enemies/Functional/Beetron.Defeat.cs#L59-L89)
and [wall emission](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Enemies.X2/Enemies/Functional/Beetron.Wall.cs#L52-L80) agree on the order. The [image table](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Enemies.X2/X2DebrisMotion.cs#L100-L107),
[flight and gates](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Enemies.X2/X2DebrisMotion.cs#L366-L391) and [first hidden pass](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Enemies.X2/X2EnemyDebris.cs#L143-L174)
match these controls. The open point is foreground ordering during scatter.
[Debris](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp.Enemies.X2/X2EnemyDebris.cs#L38-L62) selects Beetron's sheet and named palette,
with no fragment-specific queue override. [Sprite](https://github.com/sharivan/XSharp/blob/79557df3ad0057453b814c19d0a5fc44f185ef4f/XSharp/Engine/Entities/Sprite.cs#L146-L184)
defaults X2 to no original queue and returns −1 for an unclassified draw group.
Check which fragment wins at (120,98) in the packaged renderer before changing the order.
The WRAM-address comparison is a counterfactual. No Windows render or z-buffer result was measured.

Scope is the included actor list and initial palettes. Other scene actors, HUD contents,
backgrounds, color math, room-wide scanline pressure, DMA timing and the final display remain
unverified. No X1 or X3 timing is inferred from this X2-only actor.

## Reproduction

```sh
python -B tools/parity/native_x2_beetron_pieces.py
python -B tools/parity/test_x2_beetron_pieces.py -v
python -B tools/parity/native_x2_beetron_pieces.py --rom --write
```

The first command checks [numeric results](b60-beetron-pieces.json) and text offline.
Set `XSHARP_TEST_ROM_X2` to the private headerless revision for the full test or regeneration.
`slotDigest` hashes initialized fragment records in ascending slot order. `digest` covers the
JSON array of age, live pieces, submissions, cells, winning pieces, dots, owner changes and
index changes for every visit. Only aggregate numbers and digests are retained.
