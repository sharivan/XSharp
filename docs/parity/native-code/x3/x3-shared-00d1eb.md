# X3 — Direct pause label streams, paired icon writes and the fixed exit row

$00:D1EB (headerless file offset $0051EB). The opening sequence scans equipment a second time for labels and icons. $00:D23C (file $00523C) shares its inner writers for exit after the separate life counter. D zero, DBR=$06, binary M8/X8. Bit six of each high byte becomes V through memory BIT. A variable-length stream writes one low-byte token and one attribute per nonzero byte. A fixed two-by-two word icon follows even when that stream is empty. The direct writers use row indices without the remapping in the later slide queue.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $0A0B | 1 | Equipped even displacement, read separately for the base and special passes. | `00:D1F2`, `00:D20F` |
| Low WRAM | $1FBC + 2*i | 1 | Bit six of each potential weapon high byte gates both draws via V. | `00:D217`, `00:D21A` |
| Low WRAM | $0006 | 1 | Selection displacement for comparison. | `00:D214`, `00:D21C` |
| D zero | $00 | 2 | Temporary second icon word. | `00:D292`, `00:D29D` |
| Low WRAM | $0002 | 2 | Label attribute byte, then the word mask for the icon. | `00:D250`, `00:D26B`, `00:D275`, `00:D278`, `00:D288` |
| D zero | $10 | 2 | Near pointer to the stream, later an icon destination word. | `00:D25E`, `00:D264`, `00:D283`, `00:D294` |
| ROM bank $06 | $9FC0 | 24 | Twelve icon positions, in VRAM word units. | `00:D27D` |
| ROM bank $06 | $9FD8 | 24 | Twelve label positions. | `00:D255` |
| ROM bank $06 | $9FF0 | 24 | Twelve starting words. Token and icon payloads remain in the source image. | `00:D285` |
| ROM bank $06 | $A010 | 24 | Twelve near pointers to zero-terminated token streams in the same bank. | `00:D25B`, `00:D264`, `00:D266` |
| I/O mirror | $2116 | 2 | VMADD. The empty stream still writes this address. | `00:D258`, `00:D280`, `00:D29A` |
| I/O mirror | $2118 | 2 | Each token produces a pair of byte stores. Each icon produces four word stores. | `00:D268`, `00:D26E`, `00:D28B`, `00:D28F`, `00:D2A3`, `00:D2A7` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:CC5F` | `EB D1` | `00` | `00:D1EB` | `00:CC5E` | Opening descriptions. |
| `00:CC62` | `51 D4` | `00` | `00:D451` | `00:CC61` | Life counter. |
| `00:CC65` | `3C D2` | `00` | `00:D23C` | `00:CC64` | Exit. |
| `00:D1FA` | `50 D2` | `00` | `00:D250` | `00:D1F9` | Selected base label. |
| `00:D1FF` | `75 D2` | `00` | `00:D275` | `00:D1FE` | Selected base icon. |
| `00:D206` | `50 D2` | `00` | `00:D250` | `00:D205` | Inactive base label. |
| `00:D20B` | `75 D2` | `00` | `00:D275` | `00:D20A` | Inactive base icon. |
| `00:D224` | `50 D2` | `00` | `00:D250` | `00:D223` | Selected special label. |
| `00:D229` | `75 D2` | `00` | `00:D275` | `00:D228` | Selected special icon. |
| `00:D230` | `50 D2` | `00` | `00:D250` | `00:D22F` | Inactive special label. |
| `00:D235` | `75 D2` | `00` | `00:D275` | `00:D234` | Inactive special icon. |
| `00:D246` | `50 D2` | `00` | `00:D250` | `00:D245` | Inactive exit label. |
| `00:D24B` | `75 D2` | `00` | `00:D275` | `00:D24A` | Inactive exit icon. |
| `06:A010` | `28 A0` | `06` | `06:A028` | `00:D25B` | Row 0, 7 nonzero tokens before the terminator. |
| `06:A012` | `30 A0` | `06` | `06:A030` | `00:D25B` | Row 1, 6 nonzero tokens before the terminator. |
| `06:A014` | `37 A0` | `06` | `06:A037` | `00:D25B` | Row 2, 8 nonzero tokens before the terminator. |
| `06:A016` | `40 A0` | `06` | `06:A040` | `00:D25B` | Row 3, 7 nonzero tokens before the terminator. |
| `06:A018` | `48 A0` | `06` | `06:A048` | `00:D25B` | Row 4, 6 nonzero tokens before the terminator. |
| `06:A01A` | `4F A0` | `06` | `06:A04F` | `00:D25B` | Row 5, 6 nonzero tokens before the terminator. |
| `06:A01C` | `56 A0` | `06` | `06:A056` | `00:D25B` | Row 6, 8 nonzero tokens before the terminator. |
| `06:A01E` | `5F A0` | `06` | `06:A05F` | `00:D25B` | Row 7, 6 nonzero tokens before the terminator. |
| `06:A020` | `66 A0` | `06` | `06:A066` | `00:D25B` | Row 8, 7 nonzero tokens before the terminator. |
| `06:A022` | `6E A0` | `06` | `06:A06E` | `00:D25B` | Row 9, 0 nonzero tokens before the terminator. |
| `06:A024` | `6F A0` | `06` | `06:A06F` | `00:D25B` | Row 10, 8 nonzero tokens before the terminator. |
| `06:A026` | `78 A0` | `06` | `06:A078` | `00:D25B` | Row 11, 4 nonzero tokens before the terminator. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:9FC0` | `031FC0` | `00:D27D` | 12 | 2 | 2 | 24 | Icon destinations. |
| `06:9FD8` | `031FD8` | `00:D255` | 12 | 2 | 2 | 24 | Label destinations. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CC5B

Existing opening order.

```asm
; Source    M   X   Instruction       Interpretation
00:CC5B   8   8   JSR $D113
00:CC5E   8   8   JSR $D1EB         ; Label pass after bars.
00:CC61   8   8   JSR $D451         ; Life display starts with carry clear after the last icon.
00:CC64   8   8   JSR $D23C         ; Exit always inactive at this point.
00:CC67   8   8   JSR $D160         ; Next draw owned ride armor.
```

### 00:D1EB

Base weapon and selected case.

```asm
; Source    M   X   Instruction       Interpretation
00:D1EB   8   8   LDA #$80
00:D1ED   8   8   STA $2115         ; VMAIN increments after the high byte.
00:D1F0   8   8   LDX #$14          ; Last weapon row, X=$14.
00:D1F2   8   8   LDA $0A0B
00:D1F5   8   8   BNE $00:D203      ; Nonzero equipment deactivates the base row.
00:D1F7   8   8   LDA #$30
00:D1F9   8   8   JSR $D250         ; $30 label attribute.
00:D1FC   8   8   LDA #$28
00:D1FE   8   8   JSR $D275         ; $28 icon attribute.
00:D201   8   8   BRA $00:D20D
```

### 00:D203

Base weapon inactive.

```asm
; Source    M   X   Instruction       Interpretation
00:D203   8   8   LDA #$3C
00:D205   8   8   JSR $D250         ; $3C label attribute.
00:D208   8   8   LDA #$34
00:D20A   8   8   JSR $D275         ; $34 icon attribute.
```

### 00:D20D

Special weapon iteration.

```asm
; Source    M   X   Instruction       Interpretation
00:D20D   8   8   LDX #$12
00:D20F   8   8   LDA $0A0B
00:D212   8   8   DEC A
00:D213   8   8   DEC A
00:D214   8   8   STA $0006         ; Store equipped offset minus two, modulo 256.
00:D217   8   8   BIT $1FBC,X       ; Memory BIT copies operand bit six into V regardless of A.
00:D21A   8   8   BVC $00:D237      ; V clear skips this row, including an unowned row matching the selected offset.
00:D21C   8   8   CPX $0006         ; The ownership test has passed. Check for the selected row.
00:D21F   8   8   BNE $00:D22D
00:D221   8   8   LDA #$30
00:D223   8   8   JSR $D250         ; Issue active label then icon.
00:D226   8   8   LDA #$28
00:D228   8   8   JSR $D275
00:D22B   8   8   BRA $00:D237      ; Do not fall through the inactive calls.
```

### 00:D22D

Inactive row and loop end.

```asm
; Source    M   X   Instruction       Interpretation
00:D22D   8   8   LDA #$3C
00:D22F   8   8   JSR $D250         ; Write the inactive label.
00:D232   8   8   LDA #$34
00:D234   8   8   JSR $D275         ; Then a four-word icon.
00:D237   8   8   DEX
00:D238   8   8   DEX
00:D239   8   8   BPL $00:D217      ; Ten offsets from $12 through zero. INX is never needed inside the writers.
00:D23B   8   8   RTS               ; Also the early return used by every label terminator. At outer exit X=$FE, N set, Z clear. C remains clear from the last icon addition.
```

### 00:D23C

Exit display, separate entry.

```asm
; Source    M   X   Instruction       Interpretation
00:D23C   8   8   LDA #$80
00:D23E   8   8   STA $2115         ; Select the same VMAIN mode.
00:D241   8   8   LDX #$16          ; Byte displacement $16 selects row eleven, independently of the reserve cursor that also uses $16.
00:D243   8   8   LDA #$3C
00:D245   8   8   JSR $D250         ; Fixed inactive label.
00:D248   8   8   LDA #$34
00:D24A   8   8   JSR $D275         ; Fixed inactive icon.
00:D24D   8   8   SEP #$20
00:D24F   8   8   RTS               ; X=$16 and Y=4 for this revision. C/V/N/Z clear.
```

### 00:D250

Label writer with near pointer in the data bank.

```asm
; Source    M   X   Instruction       Interpretation
00:D250   8   8   STA $0002         ; Remember the supplied attribute.
00:D253   8   8   REP #$20
00:D255  16   8   LDA $9FD8,X       ; The destination table consists of twelve little-endian words.
00:D258  16   8   STA $2116         ; Set the destination before examining the first token.
00:D25B  16   8   LDA $A010,X       ; Parallel near pointers resolve through DBR $06.
00:D25E  16   8   STA $10
00:D260  16   8   SEP #$20
00:D262   8   8   LDY #$00
00:D264   8   8   LDA ($10),Y       ; Index with byte Y. The twelve streams have lengths from zero to eight before the zero byte.
00:D266   8   8   BEQ $00:D23B      ; The shared RTS at $D23B consumes the return address of the label JSR. No output for a zero token.
00:D268   8   8   STA $2118
00:D26B   8   8   LDA $0002
00:D26E   8   8   STA $2119         ; High byte follows each token.
00:D271   8   8   INY               ; Y becomes the stream length at termination. No explicit maximum here.
00:D272   8   8   BRA $00:D264
```

### 00:D275

Two-by-two icon writer.

```asm
; Source    M   X   Instruction       Interpretation
00:D275   8   8   STA $0003
00:D278   8   8   STZ $0002         ; The word at $0002 now has zero in its low byte and the supplied attribute in its high byte.
00:D27B   8   8   REP #$20
00:D27D  16   8   LDA $9FC0,X       ; Read the parallel destination table at the same displacement.
00:D280  16   8   STA $2116
00:D283  16   8   STA $10
00:D285  16   8   LDA $9FF0,X       ; Fetch the starting word and combine it with the attribute using OR.
00:D288  16   8   ORA $0002
00:D28B  16   8   STA $2118         ; First two words at adjacent destinations.
00:D28E  16   8   INC A
00:D28F  16   8   STA $2118
00:D292  16   8   STA $00
00:D294  16   8   LDA $10
00:D296  16   8   CLC
00:D297  16   8   ADC #$0020        ; Address the next row 32 words later.
00:D29A  16   8   STA $2116
00:D29D  16   8   LDA $00
00:D29F  16   8   CLC
00:D2A0  16   8   ADC #$000F        ; Saved value already includes one. Add fifteen to get the base plus sixteen.
00:D2A3  16   8   STA $2118
00:D2A6  16   8   INC A
00:D2A7  16   8   STA $2118         ; The fourth word is base plus seventeen.
00:D2AA  16   8   SEP #$20
00:D2AC   8   8   RTS               ; Return byte A and indexes, keeping X and Y. The current word ranges leave C and V clear.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-00d415.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-00c80c.md`
- `docs/parity/native-code/x3/x3-pause-open.md`
- `XSharpShared/Engine/Menus/X3PauseMenuRaster.cs`
- `XSharpShared/Engine/Menus/X3PauseMenuController.cs`

## Open questions

- Regression. Compare each ordinary opening row, selected or inactive, against the later four records for that cursor, including destination words and all attributes. The exit row matches its three inactive records. Confirm the zero-token case still issues the destination and then both icon rows.
- X3PauseMenuRaster.LabelAndIcon combines the same attributes and geometry for its supported rows. X3PauseMenuController excludes cursor ten. If a fixture sets bit six at $1FCE, direct row nine uses an empty label, while the later cursor $14 remaps to row eight with seven tokens. This distinction requires a synthetic state and is separate from normal equipment parity.
- V at the end of the outer loop is clear. A final unowned row contributes zero via BIT and a final owned row ends with arithmetic on the icon. Verify PPU contents after interrupt enable and subsequent queued writes independently.
