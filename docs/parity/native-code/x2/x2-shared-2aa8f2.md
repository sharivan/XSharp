# X2 — Pararoid S-38 tube queue and scroll limits

X2 USA, $2A:A8F2 at headerless file offset $1528F2. Map stores precede the independent queue test. At the first alignment two four-cell strips each produce two 16-byte rows. The right edge of the horizontal test has a special equality case. It can enter without a vertical comparison.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FE0 | 2 | Accepted cells in the current run. | `2A:A8F6`, `2A:A984`, `2A:AA4F`, `2A:AABA` |
| Low WRAM | $1FE2 | 2 | Whether the run already has a first cell. | `2A:A8FC`, `2A:A8FE` |
| Low WRAM | $00A6 | 2 | Queue byte count. | `2A:AA43`, `2A:AAC7` |
| Scratch at D=0 | +$0C | 2 | Destination of the first accepted cell. | `2A:AB3C`, `2A:AA71` |
| Scratch at D=0 | +$1C | 2 | First accepted input, then the current word. | `2A:A903`, `2A:AA8A`, `2A:AAB6` |
| WRAM bank $7E | $F000 | 4 | First record header with the supplied empty queue. | `2A:AA6A`, `2A:AA73`, `2A:AA83` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2A:A8F0` | `09 A9` | `2A` | `2A:A909` | `2A:A8EF` | Test admission for this cell. |
| `2A:A906` | `19 AB` | `2A` | `2A:AB19` | `2A:A905` | Find the first destination. |
| `2A:A961` | `84 A9` | `2A` | `2A:A984` | `2A:A960` | Check for a split horizontal run. |
| `2A:A980` | `43 AA` | `2A` | `2A:AA43` | `2A:A97F` | Queue a pair of rows. |
| `2A:AAB3` | `CB AA` | `2A` | `2A:AACB` | `2A:AAB2` | Append data for one cell. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2A:A8EF

Queue one more cell or return immediately. D=0 and DBR=$04.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EF  16  16   JSR $A909         ; Use the scroll test below after $2A:A8C4 has written the map.
2A:A8F2  16  16   BEQ $2A:A8F6      ; Z accepts either comparison at exact equality, before checking carry.
2A:A8F4  16  16   BCS $2A:A908      ; A strictly greater unsigned result rejects this cell.
2A:A8F6  16  16   INC $1FE0         ; Count one more admitted cell in the strip.
2A:A8F9  16  16   LDA $1FE2
2A:A8FC  16  16   BNE $2A:A908      ; Only the first such cell sets the coordinates and source.
2A:A8FE  16  16   INC $1FE2
2A:A901  16  16   LDA $24
2A:A903  16  16   STA $1C           ; For scroll X=2945 the source starts one word later than at 2944.
2A:A905  16  16   JSR $AB19         ; Compute the first queue destination.
2A:A908  16  16   RTS
```

### 2A:A909

Select the two foreground scroll words.

```asm
; Source    M   X   Instruction       Interpretation
2A:A909  16  16   LDA #$1E5D
2A:A90C  16  16   STA $14           ; Use $1E5D for X.
2A:A90E  16  16   LDA #$1E60
2A:A911  16  16   STA $18           ; Use $1E60 for Y.
2A:A913  16  16   LDA $28
2A:A915  16  16   BEQ $2A:A921      ; Both tube strips have zero layer bias.
```

### 2A:A921

Unsigned clipping on aligned cell centers.

```asm
; Source    M   X   Instruction       Interpretation
2A:A921  16  16   LDA ($14)
2A:A923  16  16   CLC
2A:A924  16  16   ADC #$0080
2A:A927  16  16   STA $22
2A:A929  16  16   LDA $00
2A:A92B  16  16   AND #$FFF0
2A:A92E  16  16   CLC
2A:A92F  16  16   ADC #$0008        ; Center at aligned X plus eight.
2A:A932  16  16   SEC
2A:A933  16  16   SBC $22
2A:A935  16  16   CLC
2A:A936  16  16   ADC #$0098
2A:A939  16  16   CMP #$0130        ; Compare (aligned X + 32 − scroll X) modulo 65536 with 304.
2A:A93C  16  16   BCS $2A:A959      ; X=2912 and scroll X=2640 give equality. Exit here with Z=1 without sampling Y. The caller accepts it even with scroll Y=530.
2A:A93E  16  16   LDA ($18)         ; Only a strictly smaller X result reaches the vertical comparison.
2A:A940  16  16   CLC
2A:A941  16  16   ADC #$0070
2A:A944  16  16   STA $22
2A:A946  16  16   LDA $02
2A:A948  16  16   AND #$FFF0
2A:A94B  16  16   CLC
2A:A94C  16  16   ADC #$0008
2A:A94F  16  16   SEC
2A:A950  16  16   SBC $22
2A:A952  16  16   CLC
2A:A953  16  16   ADC #$0078
2A:A956  16  16   CMP #$00F0        ; Compare (aligned Y + 16 − scroll Y) modulo 65536 with 240. Y=336 and scroll Y=112 are an accepted equality.
2A:A959  16  16   RTS               ; Return the comparison flags intact.
```

### 2A:A95A

Queue the current horizontal run.

```asm
; Source    M   X   Instruction       Interpretation
2A:A95A  16  16   PHY
2A:A95B  16  16   LDA $08
2A:A95D  16  16   LSR A             ; The $20 row stride has a clear low bit.
2A:A95E  16  16   BCS $2A:A967
2A:A960  16  16   JSR $A984         ; Check the rightmost word for a row split.
2A:A963  16  16   BCS $2A:A97F      ; Neither strip crosses the boundary in the tested views.
```

### 2A:A97F

Single run per strip.

```asm
; Source    M   X   Instruction       Interpretation
2A:A97F  16  16   JSR $AA43         ; At alignment the two runs are ($554C,$E1A0,4) and ($558C,$E1A8,4).
2A:A982  16  16   PLY
2A:A983  16  16   RTS
```

### 2A:A984

Test horizontal crossing.

```asm
; Source    M   X   Instruction       Interpretation
2A:A984  16  16   LDA $1FE0
2A:A987  16  16   ASL A
2A:A988  16  16   DEC A
2A:A989  16  16   CLC
2A:A98A  16  16   ADC $0C
2A:A98C  16  16   STA $22           ; Last requested word address.
2A:A98E  16  16   LDA $0C
2A:A990  16  16   ORA #$001F
2A:A993  16  16   CMP $22
2A:A995  16  16   BCS $2A:A9E8      ; A last address at most the current row limit returns carry set.
```

### 2A:A9E8

Unsplit.

```asm
; Source    M   X   Instruction       Interpretation
2A:A9E8  16  16   RTS               ; Return without clearing carry.
```

### 2A:AB19

Queue address for the first admitted cell.

```asm
; Source    M   X   Instruction       Interpretation
2A:AB19  16  16   LDA $00
2A:AB1B  16  16   AND #$0100
2A:AB1E  16  16   ASL A
2A:AB1F  16  16   ASL A
2A:AB20  16  16   CLC
2A:AB21  16  16   ADC $1FDE         ; Add the X page bit contribution to the $5000 foreground base.
2A:AB24  16  16   STA $0C
2A:AB26  16  16   LDA $00
2A:AB28  16  16   AND #$00F0
2A:AB2B  16  16   LSR A
2A:AB2C  16  16   LSR A
2A:AB2D  16  16   LSR A
2A:AB2E  16  16   STA $0E           ; Convert the within-page X coordinate to a word column.
2A:AB30  16  16   LDA $02
2A:AB32  16  16   AND #$00F0
2A:AB35  16  16   ASL A
2A:AB36  16  16   ASL A
2A:AB37  16  16   CLC
2A:AB38  16  16   ADC $0E
2A:AB3A  16  16   ADC $0C
2A:AB3C  16  16   STA $0C           ; Combine the row, column and page. At normal scroll the starts are $554C and $558C.
2A:AB3E  16  16   RTS
```

### 2A:AA43

Set up two queue entries per accepted run.

```asm
; Source    M   X   Instruction       Interpretation
2A:AA43  16  16   LDA $00A6         ; Start at the old queue count. The two normal calls see zero then forty.
2A:AA46  16  16   AND #$07FF
2A:AA49  16  16   CLC
2A:AA4A  16  16   ADC #$F000
2A:AA4D  16  16   STA $14           ; Use the bank $7E queue at $F000 plus the masked count.
2A:AA4F  16  16   LDA $1FE0
2A:AA52  16  16   ASL A
2A:AA53  16  16   ASL A
2A:AA54  16  16   ADC #$0004
2A:AA57  16  16   ADC $14
2A:AA59  16  16   STA $18           ; The next header is four bytes plus four bytes per admitted cell later.
2A:AA5B  16  16   LDA #$007E
2A:AA5E  16  16   STA $16
2A:AA60  16  16   STA $1A
2A:AA62  16  16   SEP #$20
2A:AA64   8  16   LDY #$0000
2A:AA67   8  16   LDA $1FE4
2A:AA6A   8  16   STA [$14],Y       ; Both headers use control $80.
2A:AA6C   8  16   STA [$18],Y
2A:AA6E   8  16   INY
2A:AA6F   8  16   REP #$20
2A:AA71  16  16   LDA $0C
2A:AA73  16  16   STA [$14],Y       ; First destination.
2A:AA75  16  16   CLC
2A:AA76  16  16   ADC $08
2A:AA78  16  16   STA [$18],Y       ; Second destination lies $20 words beyond it.
2A:AA7A  16  16   INY
2A:AA7B  16  16   INY
2A:AA7C  16  16   SEP #$20
2A:AA7E   8  16   LDA $1FE0
2A:AA81   8  16   ASL A
2A:AA82   8  16   ASL A
2A:AA83   8  16   STA [$14],Y       ; Each data length is 4, 12 or 16 bytes in the tested controls.
2A:AA85   8  16   STA [$18],Y
2A:AA87   8  16   INY
2A:AA88   8  16   REP #$20
2A:AA8A  16  16   LDA ($1C)         ; Advance through the admitted index words.
2A:AA8C  16  16   ASL A
2A:AA8D  16  16   ASL A
2A:AA8E  16  16   ASL A
2A:AA8F  16  16   CLC
2A:AA90  16  16   ADC $1FEA         ; Add eight times the index to the layout definition base.
2A:AA93  16  16   STA $24
2A:AA95  16  16   PHB
2A:AA96  16  16   SEP #$20
2A:AA98   8  16   LDA $09C7         ; Read bank $18 for this foreground.
2A:AA9B   8  16   PHX
2A:AA9C   8  16   LDX $28
2A:AA9E   8  16   BEQ $2A:AAA3      ; The tube has zero layout displacement.
```

### 2A:AAA3

Prepare the horizontal writer in M8/X16, then restore M16.

```asm
; Source    M   X   Instruction       Interpretation
2A:AAA3   8  16   PLX
2A:AAA4   8  16   PHA
2A:AAA5   8  16   PLB               ; Install the definition bank temporarily.
2A:AAA6   8  16   REP #$20
2A:AAA8  16  16   LDA $1FE6
2A:AAAB  16  16   BEQ $2A:AAB2      ; Both strips take the horizontal path.
```

### 2A:AAB2

Account for the written pair.

```asm
; Source    M   X   Instruction       Interpretation
2A:AAB2  16  16   JSR $AACB         ; Fill both headers' data areas for this cell.
2A:AAB5  16  16   PLB               ; Restore the recipe bank.
2A:AAB6  16  16   INC $1C
2A:AAB8  16  16   INC $1C
2A:AABA  16  16   DEC $1FE0
2A:AABD  16  16   BNE $2A:AA8A      ; Continue with the next index in this run.
2A:AABF  16  16   TYA
2A:AAC0  16  16   CLC
2A:AAC1  16  16   ADC $18
2A:AAC3  16  16   SEC
2A:AAC4  16  16   SBC #$F000
2A:AAC7  16  16   STA $00A6         ; Write the new queue count. The aligned total is 80 bytes.
2A:AACA  16  16   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-actor-pararoid-s38.md`
- `docs/parity/native-code/x2/x2-shared-01c8b7.md`
- `docs/parity/native-code/x2/x2-event-1b.md`
- `MegaEDXCore/MegaEDX/Mmx2MapRecipes.cs`
- `MegaEDXCore/MegaEDX/Mmx2SlidameExitMaps.cs`
- `tools/parity/test_x2_bank04_pararoid.py`
- `tools/parity/test_x2_bank02_actors.py`
- `tools/parity/test_x2_slidame_kick.py`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38.cs`
- `XSharp.Enemies.X2/Enemies/Functional/PararoidS38Opening.cs`
- `tools/parity/test_x2_pararoid_tube.py`

## Open questions

- X2 USA stage 01, placed type 3 selector $12. Initialize only the chosen encounter and the actual foreground. Supply aligned scroll (2816,256) for #62 or (3840,1792) for #118, focus thresholds (0,256) and (0,224), a right-facing player in fall with 16 HP, default button assignments, a clock and empty queues. At each visit map raw input with $00:E52E, run $00:CE73 through its own return and check the scroll. The 2197 start and clock (visit − 2198 + 100) modulo 256 follow the earlier CPU opening fixture. They are local labels. No checkpoint traversal, intervening placements, asynchronous queue consumer, rendering or measured frame time is claimed.
- Aligned scroll gives header destinations $554C, $556C, $558C and $55AC in that order, with length 16 each. Empty on entry, the queue now occupies 80 bytes. This is evidence of scheduled display work. No transfer completion or drawn result is asserted.
- Fork the end of visit 2415, change only the scroll words and run the normal enemy scan from $00:D1C1 with the next clock and empty queues. With Y=256, X=2944 retains both full strips. At X=2945 each destination increases by two and length falls to 12, for a total of 64 bytes. At X=2639 neither strip queues anything. The foreground still receives all eight stores in every control.
- At scroll (2640,530) only the X=2912 column qualifies, through equality. Neither strip samples Y. Four four-byte lengths produce a total of 32 bytes. At (2641,530) the vertical comparison is reached for that column and the queue stays empty.
- At X=2816 compare scroll Y=111,112,352,353,368 and 369. The admitted rows respectively are none, first only, both, second only, second only and none. Each row means two records. These are deliberate off-center controls. They do not assert that the live arena allows every tested scroll.
- XSharp master 999a448e642383ac27becbd99b747a622864db12, docs/parity/cloud-reviews/field-reports-2026-12-27.md B94. Source comparison only. A missing visual change can be investigated separately from the WRAM index change. The common queue worker depends on scroll even when all eight WRAM stores succeed. No corresponding managed transfer queue was tested.
