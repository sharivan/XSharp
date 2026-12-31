# B362. Maoh's floor, buster damage and room exit

The X3 USA control connects the [checkpoint 2 approach](b362-maoh-room.md)
to 16 successful buster hits and the stage victory request. X finishes
with 8 HP. The first hold of a descending arm can change terrain.
During the second half of this fight a landing depends on the map
immediately left of X's center. The ten observed impacts also
resolve the [eleventh map write](../native-code/x3/x3-shared-02edbc.md)
against the original stage 00 layout.

## Inputs and scope

Use SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. Addresses, register values,
state bytes and selectors are hexadecimal. Visit numbers, map IDs,
coordinates and HP are decimal. File offsets exclude a copier header.
Times start at the same zero-based gameplay origin as the approach.
The isolated CPU schedule omits display packing and hardware timing.

* Run the final READY state change at $00:9C19, selecting $D2=04
  and incrementing $1F39. Supply command suppression $1FB2=01
  for the optional sound request at $02:E80B and subsequent
  commands. Keep the approach inputs, counters, resource grants
  and initial seed $8A95. The RNG word at the completed fill is
  $5034. The combat run leaves that state in place.
* Start a 67-visit cycle on visit 1065. Hold Jump at offsets 0–31
  and press Fire at offsets 19 and 27. At offsets 0–15 hold Left
  only if the starting X coordinate exceeds 6911, using 6834 from visit 2601 onward.
  At offsets 16 and 17 hold Right. Override direction with Left
  throughout visits 2601–2682. Release the buttons after the lethal
  hit. No hit, actor, health change or relocation is injected.
* The main run uses the two copied list readers and grants the
  scheduler between gameplay passes. For the dialogue job supply
  bit 7 of the mapped input word $0A0E on each admission. The
  separate scratch and foot tests below use copies of a single
  visit and do not feed changes back into the fight.

## Hand impacts in the live room

The first hold requires timer 60, low Y below $82 and bit 2 of
+$2B. Every observed entry has Y=383. The ten sampled cells
cover five columns at 16-pixel spacing. The lower row at Y=403
is read right to left, then the upper row at Y=387 left to right.
The displayed center X includes the adjustment from $7F:CDA2
and $7F:CDA4. The table shows the three inner lower IDs in read
order. Changes count the first ten cells. Refreshes count entries
to $00:BBAA after clipping.

| Visit | Leader | Center X | Before | After | Changes | Refreshes | Extra destination |
| ---: | --- | ---: | --- | --- | ---: | ---: | --- |
| 1181 | 0D58 | 7057 | 295, 294, 295 | 176, 241, 25 | 8 | 4 | 7E:2900 |
| 1277 | 0D98 | 6914 | 294, 295, 294 | 24, 240, 175 | 8 | 10 | 7E:290E |
| 1380 | 0D98 | 6969 | 295, 294, 295 | 176, 241, 25 | 6 | 10 | 7E:2916 |
| 1611 | 0D98 | 6914 | 24, 240, 175 | 24, 240, 175 | 0 | 10 | 7E:290E |
| 1965 | 0D98 | 6933 | 25, 24, 240 | 77, 241, 240 | 2 | 10 | 7E:2910 |
| 2319 | 0D98 | 6901 | 240, 175, 295 | 240, 241, 25 | 3 | 10 | 7E:290C |
| 2543 | 0D58 | 7056 | 176, 241, 25 | 176, 241, 25 | 0 | 4 | 7E:2900 |
| 2639 | 0D98 | 6896 | 240, 241, 25 | 240, 241, 25 | 0 | 10 | 7E:290C |
| 2874 | 0D98 | 6806 | 295, 294, 295 | 176, 241, 25 | 8 | 10 | 7E:2900 |
| 2981 | 0D98 | 6896 | 240, 241, 25 | 240, 241, 25 | 0 | 10 | 7E:290C |

The writer runs eleven times per qualifying impact, including
repeat hits with zero changes. Across 10 entries, the probe
checks 110 map writes and 88
accepted refreshes. Each write is checked against the layout
address for that coordinate. The routine leaves +$35=$16,
+$36=$2C and +$3A=$3B.

### What the extra write touches

The coordinate pairs begin at $06:CE1D, file $034E1D. The extra
pair at $06:CE45 reads the first two delay and script pairs as
+$0A78 and +$0C0A. The observations matter for the map writer,
which runs before display clipping.

```asm
02:EDBC  REP #$20         ; file $016DBC, word accumulator
02:EDBE  SEP #$10         ; byte indices, DBR=$06
02:EF1E  LDA $CE1D,Y      ; later commit loop, Y=$28 on the last pass
02:EF3A  LDA $7FCDB0,X    ; X=$14 reads the word after ten sampled IDs
02:EF3E  STA $0008        ; pass the selected map ID
02:EF41  JSL $04BEC0      ; resolve scene and write the cell
02:EF45  JSL $00BB6C      ; apply the separate refresh bounds
02:EF55  STX $35          ; after adding two
02:EF57  CPX #$16
02:EF59  BMI $EF1E        ; N=1 repeats in the observed range
04:BED1  STA $7E2800,X    ; inside the writer, M16/X16, X is the map offset
```

The [grid clear](../native-code/x3/x3-stage-variant.md) at $00:BE81
zeros both 1,024-byte grids. A second CPU probe first fills the
tested padding bytes with $FF, executes the clear and runs the
original foreground expansion. The 28×8 layout has
36 scene definitions. The extra Y is $0D89. The world writer
uses its high byte 13 and the low five bits of the high X byte.
The resulting scene selectors are $7E:E9A5 and $7E:E9A6, both
in the cleared padding. They resolve to scene 0.

Scene 0 contains 256 zero map IDs and is referenced at 175
layout positions. The extra write reaches row 8 of that shared
definition at 5 distinct addresses.
It never reaches the two room definitions 6 and 7. The CP2 harness
does not initialize $7F:CDC4. The probe returns zero for unset
WRAM, so the extra writes keep those scene 0 IDs at zero. This
does not establish the source word after a full hardware boot.

On a copy of visit 1181, supplying the valid floor ID
295 at $7F:CDC4 preserves the ten normal writes and
changes 7E:2900 to that ID. The extra refresh
remains clipped. This establishes address sharing. It does not
establish that the alternate value occurs in play or becomes visible.

## Landing and collision

Read the four descriptors for map m at $18:8000 + 8m and its
material at $14:D000 + m. The (6,2,6) package state agrees on
the material, palette, priority and flip fields for all 11
map IDs used by these writes. Initial scene references alone
would miss 24, 25, 77, 175, 176, 240, 241.
The emitted maps with material $3B are
24, 25, 77, 175, 176, 294, 295.
Maps 0, 240, 241, 292 have material zero.

The next table records changes of grounded Y when $0A03 bit 2
is set. The last three columns describe the Y=400 row at the
columns immediately left of, under and right of X's center.

| Visit | X | Y | X mod 16 | Left | Center | Right |
| ---: | ---: | ---: | ---: | ---: | ---: | ---: |
| 1035 | 6912 | 383 | 0 | 294 | 295 | 294 |
| 1977 | 6926 | 399 | 14 | 175 | 240 | 241 |
| 2110 | 6913 | 383 | 1 | 175 | 240 | 241 |
| 2334 | 6929 | 399 | 1 | 240 | 241 | 77 |
| 2650 | 6871 | 383 | 7 | 295 | 294 | 25 |

At visits 1977 and 2110 the three IDs agree, yet the landing
heights differ. At visit 2110 X starts at (6913,383) with the
floor bit clear. The unmodified pass sets it and keeps Y=383.
For each row below start again from that same pre-visit state.
Change one map word, keep identical input and run the whole pass.

| Map address | Old ID | New ID | X | Y | $0A03 & 4 |
| --- | ---: | ---: | ---: | ---: | --- |
| 7E:353E | 175 | 240 | 6913 | 387 | 00 |
| 7E:3720 | 240 | 295 | 6913 | 383 | 04 |
| 7E:3722 | 241 | 294 | 6913 | 383 | 04 |

Only removing the left support in these three trials prevents
this landing. A center-only material check misses that dependency.

## Damage and defeat

| Visit | X position | Slot | Pellet position | Body Y | Boss HP | Player HP |
| ---: | --- | --- | --- | ---: | ---: | ---: |
| 1089 | 6913,330 | 10D8 | 6958,320 | 312 | 30 | 16 |
| 1156 | 6913,330 | 10D8 | 6959,320 | 313 | 28 | 16 |
| 1223 | 6913,330 | 10D8 | 6958,320 | 315 | 26 | 16 |
| 1357 | 6914,330 | 10D8 | 6960,321 | 315 | 24 | 15 |
| 1424 | 6914,330 | 10D8 | 6960,321 | 315 | 22 | 14 |
| 1692 | 6913,330 | 10D8 | 6959,321 | 314 | 20 | 13 |
| 1759 | 6913,330 | 10D8 | 6959,321 | 313 | 18 | 13 |
| 1826 | 6913,330 | 10D8 | 6959,320 | 312 | 16 | 13 |
| 1893 | 6913,330 | 10D8 | 6959,320 | 310 | 14 | 13 |
| 2161 | 6913,330 | 10D8 | 6959,321 | 310 | 12 | 11 |
| 2228 | 6913,330 | 10D8 | 6959,321 | 312 | 10 | 11 |
| 2295 | 6913,330 | 10D8 | 6959,320 | 314 | 8 | 11 |
| 2709 | 6837,359 | 10D8 | 6956,320 | 315 | 6 | 9 |
| 2776 | 6837,355 | 10D8 | 6956,320 | 314 | 4 | 9 |
| 2843 | 6837,356 | 10D8 | 6956,321 | 314 | 2 | 9 |
| 2987 | 6824,383 | 1118 | 6957,324 | 315 | 0 | 8 |

The player loses one HP at visits 1267, 1359, 1602, 1945, 2037, 2301, 2622, 2861.
The final pellet uses the second slot. The shared damage path
reaches $04:CF5C and selects body step $04 at 2987. Unlike the
[isolated defeat](../../../tools/parity/test_x3_background_defeat.py),
the setup includes the original terrain, existing effects and
linked parts. The next table uses raw little-endian words.

| Visit | Since hit | $0D19 | $0D1B | $0CC8 | $0CCA | $09DA | $1F36 |
| ---: | ---: | --- | --- | --- | --- | --- | --- |
| 2988 | 1 | 0004 | 0000 | 0000 | 00 | 0000 | 00 |
| 2989 | 2 | 0004 | 0002 | 0000 | 00 | 0200 | 00 |
| 2990 | 3 | 0004 | 0002 | 0000 | 00 | 0018 | 00 |
| 3049 | 62 | 0204 | 0000 | 0000 | 00 | 0018 | 00 |
| 3050 | 63 | 0204 | 0002 | 0000 | 00 | 041E | 00 |
| 3539 | 552 | 0204 | 0004 | 0000 | 00 | 041E | 00 |
| 3571 | 584 | 0404 | 0000 | 0000 | 00 | 041E | 00 |
| 3881 | 894 | 0000 | 0000 | 06FF | 00 | 041E | 00 |
| 3882 | 895 | 0000 | 0000 | 06FF | 02 | 041E | 00 |
| 3896 | 909 | 0000 | 0000 | 06FF | 04 | 041E | 00 |
| 3904 | 917 | 0000 | 0000 | 06FF | 06 | 041E | 00 |
| 4271 | 1284 | 0000 | 0000 | 06FF | 08 | 041E | 00 |
| 4331 | 1344 | 0000 | 0000 | 06FF | 0A | 041E | 00 |
| 4339 | 1352 | 0000 | 0000 | 06FF | 0C | 041E | 00 |
| 4355 | 1368 | 0000 | 0000 | 06FF | 0E | 041E | 00 |
| 4356 | 1369 | 0000 | 0000 | 0600 | 0E | 001A | 01 |

* The palette task $00:96F6 runs in slot $20 on 3050–3570,
  with 521 grants. The phase byte $58 first shows 1, 2, 3, 4,
  5 and $FF on 3113, 3205, 3297, 3419, 3539, 3571. The eight
  linked slots become free one at a time at
  3611, 3641, 3661, 3671, 3681, 3701, 3721, 3741. The parent hands off
  to the fixed slot 894 visits after the hit.
* The [exit control](../../../tools/parity/test_x3_maoh_exit.py)
  starts from a synthetic free effects pool. Here ID $33 records
  remain at $1818 and $1838 when the text task posts. The ID $2A
  window occupies $1858, appearing at 3904 and
  releasing at 4271. The $00:E624 task takes
  234 grants in slot $30, on 4003–4236.
* On 4356 the script publishes $1F36=01. The tail at $00:9C5D
  selects $D2=08, $D6=01E0 (480 visits).
  The raw HP byte is $88, with 8 HP in its low seven
  bits. The next stage visit calls $04:9D12 and changes $09DA
  from 001A to 041A.

## From the signal to the stage transition

The continuation calls $00:9D5F with the Cx4 ready and drains the
previous lists before each visit. The signal is visit zero. The
victory pose starts at +251. The departure starts at +309 and the
upward velocity at +317. The first displacement is one visit later.
At +336, X reaches the upper retirement margin
and $D2 advances to 10 with 144 visits left.

The [packaged test](../../../XSharp.Tests/MaohStageTests.cs)
compares both object allocation policies. Each sample contains Q8
coordinates, integer camera position, the deadline and four flags
for victory, preparation, teleport and visibility. SHA-256 over
337 samples is `7082F5618B761B9A4EAC34F1B0D912F2E9E1825FB5D9BCCC6BFBD85CEF6C09F1`.
The ensuing fade and single-level campaign callback are host checks.

## Engine checks and limits

The stage-specific controller should handle the linked arms, local
collision edits and display refresh as separate operations.
At XSharp `ce0f310a6`, `MapPatch.Write` bounds each destination
against the layout. This does not model the shared blank-scene
lookup. Its visible consequence remains unverified. Use the
observed landing and subsequent handoff as checks in mixed profiles.
The packaged X3 route controls the seed at combat entry. PPU output,
audio timing and X1/X2 equivalents are outside this comparison.

Reproduce in `tools/parity` with the pinned private image.

```sh
python -B native_x3_maoh_floor.py --write
python -B -m unittest test_x3_maoh_floor
```

Omit `--write` to compare the report. The full CPU replay runs
through 4,693 gameplay visits plus the separate controls.
