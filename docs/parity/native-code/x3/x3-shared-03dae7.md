# X3 — Ride Armor selector register setup, active table and 52-visit reveal

$03:DAE7 (headerless file offset $01DAE7). The station saves existing mirrors and clears 256 boundary words before this call. $03:DB3D (file $01DB3D) installs a seven-byte channel record and a ten-byte staging table. The caller enables channel seven after both moves. The existing relocated display scanner and $0952 copy explain how an indirect table at $00:0902 reads rows from $7F:B800. D is the station slot, DBR=$06 after $03:DB5E, M8/X8 with binary arithmetic.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $00C1 | 2 | Two screen layer mirrors. | `03:DAFA`, `03:DAFD` |
| Low WRAM | $00C5 | 2 | Window selection. | `03:DAEB`, `03:DAF0` |
| Low WRAM | $00C8 | 1 | OBJ and color shadow. | `03:DAF5` |
| Low WRAM | $1FA9 | 1 | Main window mask, mirrored to $212E. | `03:DB0A`, `03:DB0D` |
| Low WRAM | $08D1 | 7 | Channel seven descriptor enabled after staging. | `03:DB4A`, `03:D832` |
| Low WRAM | $0952 | 10 | First ten bytes of the normal 80-byte HDMA staging area. | `03:DB56` |
| Station | +$35 | 1 | Remaining updates before selection. | `03:D879`, `03:D87F` |
| Station | +$36 | 2 | Upper and lower byte indexes. | `03:D873`, `03:D875`, `03:D88C`, `03:D88E` |
| Station | +$38 | 2 | Packed horizontal endpoints. | `03:D865`, `03:D899`, `03:D8A6` |
| Bank $7F | $B800 | 512 | Two bytes per row, initialized over 256 rows. The indirect list describes 225. | `03:D829`, `03:D89B`, `03:D8A8` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:D826` | `7F 8C 04` | encoded | `04:8C7F` | `03:D825` | Save display state. |
| `03:D82A` | `5E DB` | `03` | `03:DB5E` | `03:D829` | Initialize the buffer. |
| `03:D82D` | `E7 DA` | `03` | `03:DAE7` | `03:D82C` | Write the masks. |
| `03:D830` | `3D DB` | `03` | `03:DB3D` | `03:D82F` | Install both records. |
| `03:D88A` | `A4 DA` | `03` | `03:DAA4` | `03:D889` | Opening complete. |
| `03:D8AF` | `A4 DA` | `03` | `03:DAA4` | `03:D8AE` | Updated boundaries. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:C471` | `034471` | `03:DB4A` | 7 | 1 | 1 | 7 | Live zero, mode $41, B-bus $26, direct table $00:0902, indirect bank $7F. |
| `06:C478` | `034478` | `03:DB56` | 10 | 1 | 1 | 10 | Three indirect line records and a zero terminator. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:D821

Opening state four advances to six.

```asm
; Source    M   X   Instruction       Interpretation
03:D821   8   8   INC $02
03:D823   8   8   INC $02
03:D825   8   8   JSL $048C7F       ; Save the display mirrors before changing them.
03:D829   8   8   JSR $DB5E         ; Existing routine initializes all rows to $00FF and leaves DBR=$06.
03:D82C   8   8   JSR $DAE7         ; Prepare the window and screen masks.
03:D82F   8   8   JSR $DB3D         ; Copy both records before publication.
03:D832   8   8   INC $08D1         ; Enable the channel by changing the copied zero to one.
03:D835   8   8   REP #$20
```

### 03:DAE7

Program registers and shadows.

```asm
; Source    M   X   Instruction       Interpretation
03:DAE7   8   8   SEP #$20          ; Force byte A, leaving index width alone.
03:DAE9   8   8   LDA #$22
03:DAEB   8   8   STA $00C5
03:DAEE   8   8   LDA #$22
03:DAF0   8   8   STA $00C6         ; Both BG selection bytes are $22.
03:DAF3   8   8   LDA #$00
03:DAF5   8   8   STA $00C8         ; Clear OBJ and color selection.
03:DAF8   8   8   LDA #$13
03:DAFA   8   8   STA $00C1
03:DAFD   8   8   STA $00C2         ; Main and sub screen shadows $13.
03:DB00   8   8   LDA #$FF
03:DB02   8   8   STA $2126         ; Blank window one with left 255 and right zero.
03:DB05   8   8   STZ $2127
03:DB08   8   8   LDA #$17
03:DB0A   8   8   STA $1FA9
03:DB0D   8   8   STA $212E         ; Write $17 to TMW after its mirror.
03:DB10   8   8   RTS               ; Return low A=$17, N/Z clear, C/V, B, indexes, D and DBR preserved.
```

### 03:DB3D

Copy channel and staging data.

```asm
; Source    M   X   Instruction       Interpretation
03:DB3D   8   8   REP #$30
03:DB3F  16  16   PHB
03:DB40  16  16   PHD
03:DB41  16  16   LDX #$C471
03:DB44  16  16   LDY #$08D1
03:DB47  16  16   LDA #$0006
03:DB4A  16  16   MVN $06,$00       ; Move seven bytes to $00:08D1. DMAP=$41 uses two consecutive registers starting at $2126.
03:DB4D  16  16   LDX #$C478
03:DB50  16  16   LDY #$0952
03:DB53  16  16   LDA #$0009
03:DB56  16  16   MVN $06,$00       ; Move ten bytes to $00:0952. The $F0 records read 112 pairs each from $B800 and $B8E0. The single-line tail uses $B9C0.
03:DB59  16  16   PLD
03:DB5A  16  16   PLB               ; Restore DBR after D. For bank $06 the final pull clears N/Z.
03:DB5B  16  16   SEP #$30
03:DB5D   8   8   RTS               ; RTS with B:A=$FFFF, X=$82, Y=$5C, M8/X8 and entry C/V. Enabling is caller work.
```

### 03:D837

First horizontal endpoints and center scanline.

```asm
; Source    M   X   Instruction       Interpretation
03:D837  16   8   LDA $1FAE
03:D83A  16   8   AND #$00FF
03:D83D  16   8   DEC A
03:D83E  16   8   TAX               ; Use the low byte of stage minus one.
03:D83F  16   8   LDA $B0F4,X
03:D842  16   8   AND #$00FF
03:D845  16   8   BIT #$0080
03:D848  16   8   BEQ $03:D84D      ; Sign extend the offset from the low byte.
03:D84A  16   8   ORA #$FF00
03:D84D  16   8   STA $0000
03:D850  16   8   LDA $05
03:D852  16   8   CLC
03:D853  16   8   ADC $0000
03:D856  16   8   SEC
03:D857  16   8   SBC $1E5D         ; Compute left as a full word relative to the camera.
03:D85A  16   8   STA $0000
03:D85D  16   8   CLC
03:D85E  16   8   ADC #$0020
03:D861  16   8   XBA
03:D862  16   8   ORA $0000         ; OR the full left value into byte-swapped left plus 32. For left 0..223 this packs an inclusive 33-pixel band. Out-of-bounds high bytes can change either endpoint.
03:D865  16   8   STA $38
03:D867  16   8   LDA $08
03:D869  16   8   SEC
03:D86A  16   8   SBC #$0024
03:D86D  16   8   SEC
03:D86E  16   8   SBC $1E60
03:D871  16   8   SEP #$20
03:D873   8   8   STA $36           ; Both row indexes start at the low byte of station Y minus 36 minus camera Y.
03:D875   8   8   STA $37
03:D877   8   8   LDA #$34
03:D879   8   8   STA $35           ; Initialize 52 remaining visits.
03:D87B   8   8   STZ $34
03:D87D   8   8   BRA $03:D890      ; The first pair is written before any decrement.
```

### 03:D87F

Opening loop.

```asm
; Source    M   X   Instruction       Interpretation
03:D87F   8   8   DEC $35
03:D881   8   8   BNE $03:D88C      ; Remaining values 51 through one each extend by a row at both ends.
03:D883   8   8   INC $02
03:D885   8   8   INC $02
03:D887   8   8   INC $3A           ; On the 52nd visit enter substate eight and increment the selector flag. No additional boundary store.
03:D889   8   8   JMP $DAA4
```

### 03:D88C

Two indexed writes.

```asm
; Source    M   X   Instruction       Interpretation
03:D88C   8   8   DEC $36           ; Byte indexes wrap independently.
03:D88E   8   8   INC $37
03:D890   8   8   REP #$30
03:D892  16  16   LDA $36
03:D894  16  16   AND #$00FF
03:D897  16  16   ASL A
03:D898  16  16   TAX
03:D899  16  16   LDA $38
03:D89B  16  16   STA $7FB800,X     ; Store the same word at each boundary.
03:D89F  16  16   LDA $37
03:D8A1  16  16   AND #$00FF
03:D8A4  16  16   ASL A
03:D8A5  16  16   TAX
03:D8A6  16  16   LDA $38
03:D8A8  16  16   STA $7FB800,X     ; The two writes coincide at radius zero. Last radius 51 covers 103 rows.
03:D8AC  16  16   SEP #$30
03:D8AE   8   8   JMP $DAA4
```

## Sources

- `docs/parity/native-code/x3/x3-ride-dock.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-event-07.md`
- `docs/parity/native-code/x3/x3-shared-048cd4.md`
- `docs/parity/native-code/x3/x3-shared-03db75.md`
- `XSharp/Engine/Entities/Objects/RideArmorStation.cs`

## Open questions

- Regression. Seed mirrors and active-table sentinels. Run station state four and 52 visits of state six. Verify the initial one-row pair and final 103 rows. Execute the boot-copied $7E:2156 and $7E:2314 paths and verify channel seven, mask $80 and the $0952 to $0902 copy.
- RideArmorStation.Window uses width 33 and radius 52 minus timer on opening, matching the in-bounds case. The native full-word packing gives $FFFF for a synthetic left of minus one and $00E1 for 224. The managed rectangle keeps its width and uses renderer clipping. Check reachable camera limits and the independently wrapping row bytes before treating these synthetic boundaries as visible discrepancies.
- The CPU fixture observes register writes and staging, without simulating PPU scanlines or races with another producer.
