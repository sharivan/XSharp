# X3 — Foreground and background fills, row segmentation and large queue cursors

$00:B819 (headerless file offset $003819). The foreground and $00:B822 background entries (file $003822) each submit sixteen 16-pixel rows from bottom to top. Seven inner scheduler yields split each pass. The pair at $A285 leaves the last two foreground rows pending when the first two background rows are submitted. A horizontal strip contains eighteen map cells across two or three 256-pixel pages. Each page fragment uses two variable-length records. The same row producer at $B913 (file $003913) serves camera motion. Inputs are D zero, a low-WRAM mirror in DBR and binary arithmetic.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FE2 | 2 | Layer tilemap base for $BC60. | `00:B81D`, `00:B826`, `00:BA32` |
| Low WRAM | $1FE4 | 4 | Sampled integer X and Y. Both persist across yields unless changed externally. | `00:B842`, `00:B847` |
| Low WRAM | $1FEC | 2 | Base within $7E of the unpacked scene words. | `00:BAA2` |
| Low WRAM | $1FEE | 3 | Map definition pointer. Offset and bank are consumed separately. | `00:BACE`, `00:BAD6` |
| Low WRAM | $00A6 | 2 | Raw queue end offset. This writer masks only its input. The NMI reader checks each updated cursor against $0800 after transfer. | `00:BA50`, `00:BA53`, `00:BB68` |
| D zero | $00 | 4 | World X and Y in pixels. The page loop mutates only X. | `00:B845`, `00:B84A`, `00:BAA8`, `00:BAB5`, `00:BB51` |
| D zero | $04 | 4 | Current cell count and residual count. Both finish at zero. | `00:BA46`, `00:BA4E`, `00:BB0A`, `00:BB23`, `00:BB28`, `00:BB2E` |
| D zero | $0E | 2 | Temporary scene offset or layout column. | `00:BAA6`, `00:BAB3`, `00:BB40` |
| D zero | $10 | 2 | Destination word address = layer base + 4*(X & $0100) + 4*(Y & $00F0) + ((X & $00F0) >> 3). | `00:BA32`, `00:BA7B`, `00:BB5B` |
| D zero | $14 | 2 | Near pointer into the current 32 by 32 grid. The page transition preserves its row bits. | `00:BA98`, `00:BB49` |
| D zero | $18 | 2 | Address within bank $7E of one mutable scene word. | `00:BABE`, `00:BAC8`, `00:BB06` |
| D zero | $1C | 2 | Definition cursor within the bank at $1FF0. Advances by eight for a full cell. | `00:BAD2`, `00:BADE`, `00:BAFC`, `00:BB00` |
| D zero | $20 | 8 | Two long pointers in four-byte slots, addressing paired queue headers. | `00:BA5A`, `00:BA65`, `00:BA6A`, `00:BA6C`, `00:BB16`, `00:BB38` |
| Each $7E:F000 record | +$00 | 4 | Control byte $80, little-endian destination word, payload size in bytes. The lower record starts four plus size bytes after the upper. | `00:BA74`, `00:BA76`, `00:BA7D`, `00:BA83`, `00:BA8D`, `00:BA8F` |
| Each $7E:F000 record | +$04 | 4 | Two words per map cell. An 18-cell strip costs $A0 bytes for two page fragments and $A8 for three. | `00:BAE4`, `00:BAEE`, `00:BAF8`, `00:BB02` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:A283` | `52 E5` | `00` | `00:E552` | `00:A282` | Initialize the camera. |
| `00:A286` | `19 B8` | `00` | `00:B819` | `00:A285` | Foreground. |
| `00:A289` | `22 B8` | `00` | `00:B822` | `00:A288` | Background. |
| `00:A28C` | `62 81` | `00` | `00:8162` | `00:A28B` | Post-fill yield. |
| `00:CCA2` | `19 B8` | `00` | `00:B819` | `00:CCA1` | Foreground only. |
| `00:B81E` | `9E BC` | `00` | `00:BC9E` | `00:B81D` | Primary descriptor. |
| `00:B827` | `D5 BC` | `00` | `00:BCD5` | `00:B826` | Secondary descriptor. |
| `00:B82D` | `40 B8` | `00` | `00:B840` | `00:B82C` | First row. |
| `00:B832` | `40 B8` | `00` | `00:B840` | `00:B831` | Second row. |
| `00:B838` | `62 81` | `00` | `00:8162` | `00:B837` | Between pairs. |
| `00:B84D` | `13 B9` | `00` | `00:B913` | `00:B84C` | Shared row wrapper. |
| `00:B917` | `32 BA` | `00` | `00:BA32` | `00:B916` | Row producer. |
| `00:BA33` | `60 BC` | `00` | `00:BC60` | `00:BA32` | Grid and destination. |
| `00:BB5E` | `6E BA` | `00` | `00:BA6E` | `00:BB5D` | Repeat with a new page. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:A282

Existing checkpoint route. Two passes with no intervening yield.

```asm
; Source    M   X   Instruction       Interpretation
00:A282   8   8   JSR $E552         ; Populate camera records first.
00:A285   8   8   JSR $B819         ; Primary camera.
00:A288   8   8   JSR $B822         ; Secondary camera. The pending queue cursor survives the layer switch.
00:A28B   8   8   JSR $8162         ; One more yield after the second return.
```

### 00:CC9B

Pause path with D already zero.

```asm
; Source    M   X   Instruction       Interpretation
00:CC9B   8   8   STZ $00B4
00:CC9E   8   8   JSR $8162         ; Yield before the foreground pass.
00:CCA1   8   8   JSR $B819         ; One layer only here.
00:CCA4   8   8   JSR $8162         ; Yield again with its last two rows still pending.
```

### 00:B819

Primary descriptor.

```asm
; Source    M   X   Instruction       Interpretation
00:B819   8   8   PHB               ; Save DBR outside the saved P.
00:B81A   8   8   PHP
00:B81B   8   8   REP #$30
00:B81D  16  16   JSR $BC9E         ; Existing $BC9E descriptor setup. Destination $5000, grid $7E:E800, scene words $7E:2800 and definitions via $09C5.
00:B820  16  16   BRA $00:B829
```

### 00:B822

Secondary descriptor.

```asm
; Source    M   X   Instruction       Interpretation
00:B822   8   8   PHB               ; Same stack order.
00:B823   8   8   PHP
00:B824   8   8   REP #$30
00:B826  16  16   JSR $BCD5         ; Existing $BCD5 descriptor setup. Destination $5800, grid $7E:EC00, scene words $7E:A600 and definitions via $09C8.
```

### 00:B829

Pair loop with word A and indexes.

```asm
; Source    M   X   Instruction       Interpretation
00:B829  16  16   LDA #$00F0        ; First row at sampled Y plus 240.
00:B82C  16  16   JSR $B840         ; Returns offset minus sixteen in A with subtraction flags.
00:B82F  16  16   BMI $00:B83D      ; The normal first call in each pair ends nonnegative.
00:B831  16  16   JSR $B840
00:B834  16  16   BMI $00:B83D      ; The eighth pair ends at $FFF0, leaving without a final inner yield.
00:B836  16  16   PHA               ; Keep the next offset on the task stack.
00:B837  16  16   JSR $8162         ; One countdown after each of the first seven pairs. DBR is the definition bank at this site.
00:B83A  16  16   PLA               ; Recover the offset even though the scheduler uses A.
00:B83B  16  16   BRA $00:B82C
```

### 00:B83D

Restore incoming widths.

```asm
; Source    M   X   Instruction       Interpretation
00:B83D  16  16   PLP               ; PLP restores C and V before PLB sets N/Z.
```

### 00:B83E

Return to the byte-mode caller.

```asm
; Source    M   X   Instruction       Interpretation
00:B83E   8   8   PLB               ; DBR restored. B:A=$FFF0, X unchanged for the reviewed callers, Y the final record size including its header.
00:B83F   8   8   RTS
```

### 00:B840

One row and its signed loop result.

```asm
; Source    M   X   Instruction       Interpretation
00:B840  16  16   PHA               ; Save the current offset before all row scratch is overwritten.
00:B841  16  16   CLC
00:B842  16  16   ADC $1FE6         ; Sampled integer Y plus offset modulo $10000.
00:B845  16  16   STA $02
00:B847  16  16   LDA $1FE4         ; Start at the same unrounded X for every row.
00:B84A  16  16   STA $00
00:B84C  16  16   JSR $B913         ; The inner call can leave DBR changed. The stage banks still mirror low WRAM.
00:B84F  16  16   PLA
00:B850  16  16   SEC
00:B851  16  16   SBC #$0010        ; Only the result sign matters to the pair loop.
00:B854  16  16   RTS
```

### 00:B913

Shared row wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:B913  16  16   PHP               ; Read scratch X/Y at D zero with descriptor already prepared.
00:B914  16  16   REP #$30
00:B916  16  16   JSR $BA32         ; Append records. X is unused by the writer but the SEP at $BA6E truncates both indexes.
00:B919  16  16   PLP               ; Preserve entry status, including widths, without restoring DBR.
```

### 00:B91A

Return to row caller.

```asm
; Source    M   X   Instruction       Interpretation
00:B91A  16  16   RTS               ; A holds the new cursor. Y is four plus four times the final segment length.
```

### 00:BA32

Determine the first segment and both record addresses.

```asm
; Source    M   X   Instruction       Interpretation
00:BA32  16  16   JSR $BC60         ; Existing $BC60. Compute grid byte address and destination word from X and Y.
00:BA35  16  16   LDA $00
00:BA37  16  16   AND #$00F0        ; Bits 4..7 select a map column within this page.
00:BA3A  16  16   LSR A
00:BA3B  16  16   LSR A
00:BA3C  16  16   LSR A
00:BA3D  16  16   LSR A
00:BA3E  16  16   STA $04
00:BA40  16  16   LDA #$0010
00:BA43  16  16   SEC
00:BA44  16  16   SBC $04           ; First segment = 16 minus that column. At least one cell.
00:BA46  16  16   STA $04
00:BA48  16  16   LDA #$0012
00:BA4B  16  16   SEC
00:BA4C  16  16   SBC $04           ; Reserve 18 cells overall. The remainder ranges from 2 through 17.
00:BA4E  16  16   STA $06
00:BA50  16  16   LDA $00A6
00:BA53  16  16   AND #$07FF        ; Mask the starting cursor once. This does not constrain the end of this row.
00:BA56  16  16   CLC
00:BA57  16  16   ADC #$F000
00:BA5A  16  16   STA $20           ; First header at $7E:F000 plus masked cursor.
00:BA5C  16  16   LDA $04
00:BA5E  16  16   ASL A
00:BA5F  16  16   ASL A
00:BA60  16  16   ADC #$0004        ; Header length four plus four payload bytes per cell on this scanline.
00:BA63  16  16   ADC $20
00:BA65  16  16   STA $24           ; Second header immediately follows the first payload.
00:BA67  16  16   LDA #$007E
00:BA6A  16  16   STA $22
00:BA6C  16  16   STA $26           ; Both long pointers refer to bank $7E.
```

### 00:BA6E

Build paired horizontal headers and select the first scene word.

```asm
; Source    M   X   Instruction       Interpretation
00:BA6E  16  16   SEP #$30          ; Start each segment with byte registers, clearing the high halves of X and Y.
00:BA70   8   8   LDY #$00
00:BA72   8   8   LDA #$80
00:BA74   8   8   STA [$20],Y       ; VMAIN=$80 for the upper record.
00:BA76   8   8   STA [$24],Y       ; Same increment mode for the lower record.
00:BA78   8   8   INY
00:BA79   8   8   REP #$20
00:BA7B  16   8   LDA $10
00:BA7D  16   8   STA [$20],Y       ; Destination is a word address. X bit eight chooses the $0400-word page.
00:BA7F  16   8   CLC
00:BA80  16   8   ADC #$0020        ; Lower record is one 32-word tile row down.
00:BA83  16   8   STA [$24],Y
00:BA85  16   8   INY
00:BA86  16   8   INY
00:BA87  16   8   SEP #$20
00:BA89   8   8   LDA $04
00:BA8B   8   8   ASL A
00:BA8C   8   8   ASL A
00:BA8D   8   8   STA [$20],Y       ; Both counts are payload bytes only.
00:BA8F   8   8   STA [$24],Y
00:BA91   8   8   INY
00:BA92   8   8   SEP #$20
00:BA94   8   8   LDA #$7E
00:BA96   8   8   PHA
00:BA97   8   8   PLB               ; DBR=$7E for the grid lookup.
00:BA98   8   8   LDA ($14)         ; One scene ID from the 32 by 32 grid.
00:BA9A   8   8   REP #$20
00:BA9C  16   8   AND #$00FF
00:BA9F  16   8   XBA
00:BAA0  16   8   ASL A             ; ID times 512 in the low word.
00:BAA1  16   8   CLC
00:BAA2  16   8   ADC $001FEC       ; Add layer scene base via explicit bank zero.
00:BAA6  16   8   STA $0E
00:BAA8  16   8   LDA $00
00:BAAA  16   8   AND #$00F0
00:BAAD  16   8   LSR A             ; Three shifts turn the local X high nibble into a byte displacement 0..30.
00:BAAE  16   8   LSR A
00:BAAF  16   8   LSR A
00:BAB0  16   8   CLC
00:BAB1  16   8   ADC $0E
00:BAB3  16   8   STA $0E
00:BAB5  16   8   LDA $02
00:BAB7  16   8   AND #$00F0
00:BABA  16   8   ASL A
00:BABB  16   8   CLC               ; Vertical byte displacement 32 times local map row.
00:BABC  16   8   ADC $0E
00:BABE  16   8   STA $18           ; Near pointer to the first word ID in the selected scene.
```

### 00:BAC0

Resolve one cell and scatter its four words across the pair.

```asm
; Source    M   X   Instruction       Interpretation
00:BAC0   8   8   SEP #$20
00:BAC2   8   8   LDA #$7E
00:BAC4   8   8   PHA
00:BAC5   8   8   PLB               ; Reset DBR to WRAM before every scene read.
00:BAC6   8   8   REP #$20
00:BAC8  16   8   LDA ($18)         ; Read a 16-bit map ID.
00:BACA  16   8   ASL A
00:BACB  16   8   ASL A
00:BACC  16   8   ASL A
00:BACD  16   8   CLC
00:BACE  16   8   ADC $001FEE       ; Add eight times the ID to the near definition address, ignoring overflow into the bank.
00:BAD2  16   8   STA $1C
00:BAD4  16   8   SEP #$20
00:BAD6   8   8   LDA $001FF0
00:BADA   8   8   PHA
00:BADB   8   8   PLB               ; Read definitions through their own bank.
00:BADC   8   8   REP #$20
00:BADE  16   8   LDA ($1C)
00:BAE0  16   8   INC $1C
00:BAE2  16   8   INC $1C
00:BAE4  16   8   STA [$20],Y       ; Top left.
00:BAE6  16   8   INY
00:BAE7  16   8   INY
00:BAE8  16   8   LDA ($1C)
00:BAEA  16   8   INC $1C
00:BAEC  16   8   INC $1C
00:BAEE  16   8   STA [$20],Y       ; Top right.
00:BAF0  16   8   DEY               ; Rewind Y to the matching displacement in the lower record.
00:BAF1  16   8   DEY
00:BAF2  16   8   LDA ($1C)
00:BAF4  16   8   INC $1C
00:BAF6  16   8   INC $1C
00:BAF8  16   8   STA [$24],Y       ; Bottom left.
00:BAFA  16   8   INY
00:BAFB  16   8   INY
00:BAFC  16   8   LDA ($1C)
00:BAFE  16   8   INC $1C
00:BB00  16   8   INC $1C
00:BB02  16   8   STA [$24],Y       ; Bottom right.
00:BB04  16   8   INY
00:BB05  16   8   INY
00:BB06  16   8   INC $18           ; Next adjacent scene word.
00:BB08  16   8   INC $18
00:BB0A  16   8   DEC $04           ; Count cells in this segment.
00:BB0C  16   8   BNE $00:BAC0
00:BB0E  16   8   LDA $06
00:BB10  16   8   BEQ $00:BB60      ; No cells left beyond it. Finish without advancing to another page.
```

### 00:BB12

Place the next header and cap the next segment at 16.

```asm
; Source    M   X   Instruction       Interpretation
00:BB12  16   8   TYA               ; Y now spans one complete record. Add it to the lower header address.
00:BB13  16   8   CLC
00:BB14  16   8   ADC $24
00:BB16  16   8   STA $20
00:BB18  16   8   LDA $06
00:BB1A  16   8   CMP #$0010        ; A remainder of exactly 16 uses this full-page path with zero residual.
00:BB1D  16   8   BCC $00:BB2C
00:BB1F  16   8   SEC
00:BB20  16   8   SBC #$0010        ; Only the 17-cell remainder leaves one additional cell.
00:BB23  16   8   STA $06
00:BB25  16   8   LDA #$0010
00:BB28  16   8   STA $04
00:BB2A  16   8   BRA $00:BB30
```

### 00:BB2C

Final partial page.

```asm
; Source    M   X   Instruction       Interpretation
00:BB2C  16   8   STA $04
00:BB2E  16   8   STZ $06           ; All remaining cells belong to the next pair.
```

### 00:BB30

Advance both page systems independently.

```asm
; Source    M   X   Instruction       Interpretation
00:BB30  16   8   ASL A
00:BB31  16   8   ASL A
00:BB32  16   8   CLC
00:BB33  16   8   ADC #$0004
00:BB36  16   8   ADC $20           ; The second long pointer keeps its $7E bank byte.
00:BB38  16   8   STA $24
00:BB3A  16   8   LDA $14
00:BB3C  16   8   INC A
00:BB3D  16   8   AND #$001F        ; Increment the layout column modulo 32.
00:BB40  16   8   STA $0E
00:BB42  16   8   LDA $14
00:BB44  16   8   AND #$FFE0        ; Keep the layout row, even across column 31.
00:BB47  16   8   ORA $0E
00:BB49  16   8   STA $14
00:BB4B  16   8   LDA $00
00:BB4D  16   8   ORA #$00FF
00:BB50  16   8   INC A             ; Move the world X scratch to the next 256-pixel boundary modulo $10000.
00:BB51  16   8   STA $00
00:BB53  16   8   LDA $10
00:BB55  16   8   EOR #$0400        ; Toggle the tilemap page.
00:BB58  16   8   AND #$FFE0        ; Clear the local tile column, retaining the vertical position.
00:BB5B  16   8   STA $10
00:BB5D  16   8   JMP $BA6E         ; Emit this new segment with Y reset to zero.
```

### 00:BB60

Publish the end cursor.

```asm
; Source    M   X   Instruction       Interpretation
00:BB60  16   8   TYA               ; Final record byte span.
00:BB61  16   8   CLC
00:BB62  16   8   ADC $24
00:BB64  16   8   SEC
00:BB65  16   8   SBC #$F000        ; Subtract the buffer origin without reapplying the $07FF mask.
00:BB68  16   8   STA $00A6         ; Store via the final definition bank. All 37 raw foreground and background directory rows select banks that mirror low WRAM.
00:BB6B  16   8   RTS               ; Return M16/X8 to the wrapper. No capacity check here.
```

### 00:8162

Existing one-count scheduler entry, here with both indexes wide.

```asm
; Source    M   X   Instruction       Interpretation
00:8162  16  16   PHX               ; Unlike the ordinary byte caller this saves two bytes each for X and Y.
00:8163  16  16   PHY
00:8164  16  16   PHP               ; The saved P selects the matching widths at resume.
00:8165  16  16   REP #$20
00:8167  16  16   SEP #$10
00:8169  16   8   LDA #$0102        ; State two and countdown one.
00:816C  16   8   BRA $00:8178
```

## Sources

- `docs/parity/native-code/x3/x3-additional-checkpoints-00.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-stage-variant.md`
- `docs/parity/native-code/x3/x3-service-01e317.md`
- `docs/parity/native-code/x3/x3-shared-009619.md`
- `docs/parity/native-code/x3/x3-service-7e219d.md`
- `XSharp/Engine/IO/JsonLevelLoader.cs`
- `XSharp/Engine/Demos/X3StageOpening.cs`

## Open questions

- Regression. For every starting column, distinguish upper and lower payloads across layout column 31, including column 14 splitting into 2+16 and column 15 into 1+16+1. With a foreground start at $1FFA and background at $1EDF, a simulated drain at each yield sees seven $0150 batches, one mixed $0290, then seven $0140 batches including the caller yield.
- JsonLevelLoader builds scenes, blocks and maps from a package. X3StageOpening models a 32-pixel adjustment per tick in the Catfish handoff. A pair of rows here also advances 32 pixels, but this earlier $A285 route only builds queued records. Compare camera publication, task resumes and the post-decode opening separately before changing that timing.
- The one-count save path and the relocated $7E:244E reader can be exercised separately. Actual interrupt timing, other producers sharing $00A6 and the reachability of an oversized end cursor remain open. A synthetic high initial cursor shows that this producer can cross the consumer limit.
