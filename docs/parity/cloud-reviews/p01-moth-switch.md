# P01 • Why the first Burner player call takes 20,042 more clocks

On display 189, use the last **mapped** button state when switching
weapons. Burner has $20 held on both raw samples, so the raw edge is
zero. The mapper still remembers zero for this button. It generates
one edge on 189 and none on 190. Replacing just that remembered byte
reproduces the short Neons path. See [the READY handoff](p01-moth-ready.md)
and [the pause return mapper](../native-code/x2/x2-pause-return.md).

## Player cost on X2 USA

Entry is the usable master clock of $00:CEA4 from V225 H0. Lead ends
before $08:946D. Selection includes its JSR $BECC through the RTS.
The tail begins at $08:9470 and stops before $00:CEA8. Wall includes
refresh. Ops count executed instructions. Hooks count observations
of the player path in a normal-speed BSNESv115+ run.

| Route and display | Entry | Lead | Selection | Tail | Usable | Wall | Ops | Hooks |
|---|---:|---:|---:|---:|---:|---:|---:|---:|
| Neons 189 | 16,102 | 4,744 | 740 | 11,164 | 16,648 | 17,168 | 594 | 8 |
| Burner 189 | 16,102 | 4,744 | 20,782 | 11,164 | 36,690 | 37,810 | 1,300 | 13 |
| Neons 190 | 19,668 | 4,734 | 740 | 7,140 | 12,614 | 12,974 | 441 | 8 |
| Burner 190 | 25,828 | 4,734 | 740 | 7,226 | 12,700 | 13,060 | 445 | 8 |

On 189 the surrounding player code is identical in cost. Four calls
inside the selector add 18,964 clocks. The remaining work inside
selection costs 1,818 versus 740. The 20,042 usable clocks plus 15
additional refresh periods give the observed 20,642 wall clocks.
On 190 both selectors take 740. The remaining player difference
is 86 usable clocks, all after the selector.

| Call site | Target | Offset from $CEA4 | Inclusive clocks | Ops |
|---|---|---:|---:|---:|
| $08:BF5E | $08:BD44 | 5,766 | 5,964 | 209 |
| $08:BF70 | $00:8707 | 11,926 | 2,872 | 100 |
| $08:BF8E | $01:8000 | 15,102 | 5,102 | 177 |
| $08:BF9D | $01:8011 | 20,326 | 5,026 | 175 |

## Instruction and memory checks

Offsets below use headerless LoROM. The mapper starts with D=0,
DB=$06. Player code uses D=$09D8 and DB=$06. The first differing
pre-instruction register is A on instruction 159 of the player
path. The first different fetch is instruction 195.

| Bus | File | M/X | Instruction | Effect |
|---|---|---|---|---|
| $00:E530 | $006530 | 16/8 | LDA $0A0E | Read prior mapped held, player +$36. |
| $00:E533 | $006533 | 16/8 | STA $0A10 | Remember in +$38 before remapping. |
| $00:E55C | $00655C | 16/8 | LDA $0A10 | Read that remembered word. |
| $00:E55F | $00655F | 16/8 | EOR #$FFFF | Invert previous held. |
| $00:E562 | $006562 | 16/8 | AND $0A0E | Retain newly mapped presses. |
| $00:E565 | $006565 | 16/8 | STA $0A12 | Publish player +$3A independently of raw $AC. |
| $00:CEA4 | $004EA4 | 8/8 | JSL $089428 | Both call stacks enter with S=$0136. |
| $08:9450 | $041450 | 16/8 | LDA $3A | A differs at $9452, before STA $A0. |
| $08:946D | $04146D | 8/8 | JSR $BECC | Selector starts at file $043ECC. |
| $08:BECC | $043ECC | 8/8 | LDA $AB | Nonzero decrements once and returns. |
| $08:BF0B | $043F0B | 8/8 | BIT #$30 | Test mapped presses loaded at $BF09. |
| $08:BF0D | $043F0D | 8/8 | BEQ $BF17 | Z=1 on Neons. Burner falls through to $BF0F. |
| $08:BF0F | $043F0F | 8/8 | LDA $36 | Both held bits set together route to $BF38. |
| $08:BF19 | $043F19 | 8/8 | BIT #$20 | The $20 edge takes the backward search. |
| $08:BF32 | $043F32 | 8/8 | LDA #$14 | Wrap from zero and store in +$33. |
| $08:BF2B | $043F2B | 8/8 | BIT $1FB9,X | X=$14 reads $1FCD. BVS accepts bit 6. |
| $08:BF5A | $043F5A | 8/8 | LDA $8E | Nonzero skips $BD44 and the three clears. |
| $08:BF81 | $043F81 | 8/8 | LDA $AF56,X | X=selector/2. Write the table byte to +$67. |
| $08:BF92 | $043F92 | 8/8 | REP #$31 | Clear M, X and carry for the word argument. |
| $08:BF9D | $043F9D | 16/16 | JSL $018011 | Y=$0114. $BFA1 restores 8/8. |

At selector return the $A4 descriptor cursor is 0 for Neons and
16 for Burner. The ordinary tail adds 16 to each. The cursor counts
bytes in the descriptor list. Keep it separate from DMA byte totals.
The selector stays at $14 on 190 even though no second switch fires.

## Independent probes from the Burner state before 189

Each row changes one field or one input condition in a fresh CPU
copy. The counts below come from the instruction probe. Only the
original inputs have emulator observations. The last column lists
sites inside the selector. Checks count visits to $08:BF2B.

| Change | Selector | Player | +$33 | Exit $A4 | Checks | Nested calls |
|---|---:|---:|---:|---:|---:|---|
| Set mapped held +$36 low to $20 before mapping | 740 | 16,648 | $00 | 16 | 0 | none |
| Clear raw held $A8 low before NMI | 20,782 | 36,690 | $14 | 32 | 1 | $BF5E, $BF70, $BF8E, $BF9D |
| Remove $20 from the current input | 740 | 16,648 | $00 | 16 | 0 | none |
| Remove $0100 only | 20,782 | 36,690 | $14 | 32 | 1 | $BF5E, $BF70, $BF8E, $BF9D |
| Hold both switch bits | 11,404 | 27,312 | $00 | 16 | 0 | $BF8E, $BF9D |
| Set +$AB to 1 | 178 | 16,086 | $00 | 16 | 0 | none |
| Set +$8E to 2 | 14,734 | 30,642 | $14 | 32 | 1 | $BF70, $BF8E, $BF9D |
| Clear bit 6 of $1FCD | 22,442 | 38,350 | $10 | 40 | 3 | $BF5E, $BF70, $BF8E, $BF9D |

## Reproduction and limits

[The probe](../../../tools/parity/native_x2_moth_switch.py) restores
each pinned movie, runs [the boot tasks](p01-moth-boot.md) and READY,
then predicts both displays before consulting the matching observation
files. It checks the low 8 KiB at 188, 189 and 190, each ordinary
callback and transfer on the last two, plus A/X/Y/P/D/DB/S, the beam
clock and cursor at the player hooks. The controls use the original
USA revision `637079014421563283cded6aeaa0604597b2e33c`. These costs belong to this
equipment, slot population and mapping in X2. They do not establish
X1 or X3 costs, XSharp parity, or a whole-scene match.

Use [the private collector](../../../tools/parity/linux_x2_moth_full.py)
with `--key MN` or `--key MB` and `--mode normal`, outside Git.
The optional full comparison also requires `--mode paused-a` for
both movies. Keep all recordings, state files and screenshots private.

```sh
python tools/parity/native_x2_moth_switch.py
python tools/parity/native_x2_moth_switch.py --base "$XSHARP_TEST_MOTH_FULL" --root "$XSHARP_TEST_SCENE_DIR" --write
python -m unittest discover -s tools/parity -p 'test_x2_moth_switch.py'
```
