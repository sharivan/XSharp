# X1 — RGB label runs, numeric rows, cursor and backdrop preview

X1 USA v1.0, $84:8AF0 at headerless file offset $020AF0. These $84 subroutines run with data bank $86, M8/X8 and mode D=$1E08. The four label records give lengths, tile coordinates and offsets into an ASCII label set. $84:8B18 sets D to zero and writes one tile word for each input byte at $7E:F000 plus a byte cursor, then queues an eight-byte DMA descriptor to a VRAM word address. $84:8BA0 displays one 16-color line in hexadecimal. $84:8C5E emits the focus indicators. $84:8EBC previews the chosen color by copying its word onto color zero before the row is read.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $1E08 | +$14 | 2 | WRAM output displacement. Accessed as absolute $1E1C while D is zero. | `84:8B4B`, `84:8B64` |
| D = $1E08 | +$07 | 2 | Active component and slot. | `84:8CF1`, `84:8CFD`, `84:8ED1` |
| D = $1E08 | +$10 | 2 | Palette line and half. | `84:8BA6`, `84:8BAC`, `84:8EBC`, `84:8EC2` |
| Low bank, DBR $86 | +$00 | 9 | Temporary characters. The three high digits are at offsets 1, 4 and 7. | `84:8BDE`, `84:8BCE`, `84:8C0C`, `84:8C2C` |
| Low bank, DBR $86 | +$10 | 1 | Source displacement within the run. | `84:8AFA`, `84:8B3E` |
| Low bank, DBR $86 | +$14 | 2 | Remaining and saved lengths. | `84:8AFF`, `84:8B24`, `84:8B26`, `84:8B60` |
| Low bank, DBR $86 | +$18 | 2 | Source base, zero for the generated characters. | `84:8B06`, `84:8B44`, `84:8C39`, `84:8C3E` |
| Low bank, DBR $86 | +$1C | 2 | Tile X,Y converted to a VRAM destination word. | `84:8B0B`, `84:8B28`, `84:8B32`, `84:8B3C` |
| Low bank, DBR $86 | +$A3 | 1 | Descriptor cursor consumed by $80:8332. | `84:8B69`, `84:8B99` |
| Low bank, DBR $86 | +$300 | 512 | Sixteen lines of sixteen palette words. Preview aliases the first entry. | `84:8BC5`, `84:8BE6`, `84:8EDC`, `84:8EDF` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `84:8B10` | `18 8B` | `84` | `84:8B18` | `84:8B0F` | Queue the requested label and preserve the outer loop index. |
| `84:8BA4` | `BC 8E` | `84` | `84:8EBC` | `84:8BA3` | Color zero becomes the backdrop preview. |
| `84:8C4F` | `18 8B` | `84` | `84:8B18` | `84:8C4E` | Queue this row and advance the source by two bytes. |
| `84:8C5A` | `BE 8B` | `84` | `84:8BBE` | `84:8C59` | Preview the selected word, then queue sixteen nine-character lines. |
| `84:8C83` | `18 8B` | `84` | `84:8B18` | `84:8C82` | First single-character request clears the opposite mark. |
| `84:8CB2` | `18 8B` | `84` | `84:8B18` | `84:8CB1` | Second single-character request selects BG or OBJ. |
| `84:8CEF` | `18 8B` | `84` | `84:8B18` | `84:8CEE` | Queue the whole line from column one, row six. |
| `84:8D25` | `18 8B` | `84` | `84:8B18` | `84:8D24` | Fourth request. All four together emit eleven tile words. |
| `84:8B04` | `AF A5` | `86` | `86:A5AF` | `84:8B03` | Label base. DBR=$86 in the direct call. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:A59F` | `03259F` | `84:8AF7`, `84:8AFC` | 4 | 2 | 1 + 1 | 8 | Offset and length for each heading. |
| `86:A5A7` | `0325A7` | `84:8B08` | 4 | 2 | 2 | 8 | Four pairs of X and Y tile coordinates. |
| `86:A5AF` | `0325AF` | `84:8B50` | 30 | 1 | 1 | 30 | Operand `86:0000`, first byte index 42415. Contiguous label run. Counts 8/7/8/7 cover the mode title, palette halves, line numbers and channel names. |
| `86:A5CD` | `0325CD` | `84:8BCB` | 16 | 1 | 1 | 16 | Character codes for digits 0..9 and uppercase A..F. The red low nibble alone can select all sixteen. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 84:8AF0

Queue the four labels from last to first.

```asm
; Source    M   X   Instruction       Interpretation
84:8AF0   8   8   PHD               ; Save the mode direct page and work with D=0.
84:8AF1   8   8   PEA $0000
84:8AF4   8   8   PLD
84:8AF5   8   8   LDX #$06          ; X takes 6, 4, 2, 0. Offset and count are adjacent bytes.
84:8AF7   8   8   LDA $A59F,X       ; Relative start within the packed label set.
84:8AFA   8   8   STA $10
84:8AFC   8   8   LDA $A5A0,X       ; Count bytes in this run.
84:8AFF   8   8   STA $14
84:8B01   8   8   REP #$20
84:8B03  16   8   LDA #$A5AF        ; Label base in data bank $86.
84:8B06  16   8   STA $18
84:8B08  16   8   LDA $A5A7,X       ; Tile X and Y as a word, X low.
84:8B0B  16   8   STA $1C
84:8B0D  16   8   SEP #$20
84:8B0F   8   8   JSR $8B18         ; Queue the requested label and preserve the outer loop index.
84:8B12   8   8   DEX
84:8B13   8   8   DEX
84:8B14   8   8   BPL $84:8AF7
84:8B16   8   8   PLD               ; Restore D after X wraps to $FE.
84:8B17   8   8   RTS
```

### 84:8B18

Append one row of tile words, then one channel-zero descriptor.

```asm
; Source    M   X   Instruction       Interpretation
84:8B18   8   8   PHX               ; Preserve X, Y, P and D for the caller.
84:8B19   8   8   PHY
84:8B1A   8   8   PHP
84:8B1B   8   8   PHD
84:8B1C   8   8   PEA $0000
84:8B1F   8   8   PLD
84:8B20   8   8   REP #$20
84:8B22  16   8   SEP #$10
84:8B24  16   8   LDX $14           ; Save the original run length separately. A zero byte would iterate 256 times.
84:8B26  16   8   STX $15
84:8B28  16   8   LDX $1D           ; Y coordinate times 32 in the 16-bit accumulator.
84:8B2A  16   8   TXA
84:8B2B  16   8   ASL A
84:8B2C  16   8   ASL A
84:8B2D  16   8   ASL A
84:8B2E  16   8   ASL A
84:8B2F  16   8   ASL A
84:8B30  16   8   STA $0E
84:8B32  16   8   LDX $1C
84:8B34  16   8   TXA
84:8B35  16   8   CLC               ; Add X and the $0800 word base.
84:8B36  16   8   ADC $0E
84:8B38  16   8   CLC
84:8B39  16   8   ADC #$0800
84:8B3C  16   8   STA $1C
84:8B3E  16   8   LDA $10
84:8B40  16   8   AND #$00FF
84:8B43  16   8   CLC
84:8B44  16   8   ADC $18           ; Offset plus source pointer. Labels come from ROM. Numbers and cursors use scratch in low WRAM.
84:8B46  16   8   REP #$10
84:8B48  16  16   TAY
84:8B49  16  16   SEP #$20
84:8B4B   8  16   LDX $1E1C         ; Offset in the $7E:F000 buffer, also saved for the descriptor.
84:8B4E   8  16   STX $20
84:8B50   8  16   LDA $0000,Y       ; Read one byte through DBR:Y.
84:8B53   8  16   STA $7EF000,X
84:8B57   8  16   LDA #$20          ; Every word gets an attribute byte of $20.
84:8B59   8  16   STA $7EF001,X
84:8B5D   8  16   INY
84:8B5E   8  16   INX
84:8B5F   8  16   INX
84:8B60   8  16   DEC $14           ; Advance input by one and output by two until the byte count reaches zero.
84:8B62   8  16   BNE $84:8B50
84:8B64   8  16   STX $1E1C         ; Save the next output cursor and return X to byte width.
84:8B67   8  16   SEP #$10
84:8B69   8   8   LDX $A3           ; Descriptor index from the independent $A3 byte.
84:8B6B   8   8   LDA #$80
84:8B6D   8   8   STA $0500,X       ; VMAIN $80 then VMADD from the computed coordinates.
84:8B70   8   8   LDA $1C
84:8B72   8   8   STA $0501,X
84:8B75   8   8   LDA $1D
84:8B77   8   8   STA $0502,X
84:8B7A   8   8   LDA $15           ; DMA length in bytes. Double in A8 and clear the high byte.
84:8B7C   8   8   ASL A
84:8B7D   8   8   STA $0503,X
84:8B80   8   8   STZ $0504,X
84:8B83   8   8   REP #$20
84:8B85  16   8   LDA $20
84:8B87  16   8   CLC
84:8B88  16   8   ADC #$F000        ; The DMA source starts at $F000 plus the previous output offset.
84:8B8B  16   8   STA $0505,X
84:8B8E  16   8   SEP #$20
84:8B90   8   8   LDA #$7E          ; WRAM bank $7E.
84:8B92   8   8   STA $0507,X
84:8B95   8   8   TXA
84:8B96   8   8   CLC
84:8B97   8   8   ADC #$08
84:8B99   8   8   STA $A3           ; Publish one more eight-byte entry.
84:8B9B   8   8   PLD               ; Restore D and P before pulling Y and X in their caller widths.
84:8B9C   8   8   PLP
```

### 84:8B9D

Append one row of tile words, then one channel-zero descriptor.

```asm
; Source    M   X   Instruction       Interpretation
84:8B9D   8   8   PLY               ; Pulls after PLP set N and Z. Other restored flags survive.
84:8B9E   8   8   PLX
84:8B9F   8   8   RTS
```

### 84:8BA0

Preview the selected word, then queue sixteen nine-character lines.

```asm
; Source    M   X   Instruction       Interpretation
84:8BA0   8   8   PHP               ; Save P, select byte widths and preview before the first row.
84:8BA1   8   8   SEP #$30
84:8BA3   8   8   JSR $8EBC         ; Color zero becomes the backdrop preview.
84:8BA6   8   8   LDA $11           ; Choose one of two groups of eight lines.
84:8BA8   8   8   ASL A
84:8BA9   8   8   ASL A
84:8BAA   8   8   ASL A
84:8BAB   8   8   CLC
84:8BAC   8   8   ADC $10
84:8BAE   8   8   REP #$30
84:8BB0  16  16   AND #$00FF
84:8BB3  16  16   ASL A
84:8BB4  16  16   ASL A
84:8BB5  16  16   ASL A
84:8BB6  16  16   ASL A
84:8BB7  16  16   ASL A
84:8BB8  16  16   TAX               ; Two-byte index into the color shadow. Y starts at zero.
84:8BB9  16  16   LDY #$0000
84:8BBC  16  16   SEP #$20
84:8BBE   8  16   LDA #$00
84:8BC0   8  16   XBA
84:8BC1   8  16   STZ $0000
84:8BC4   8  16   PHY               ; Keep the outer row while using Y as a character selector.
84:8BC5   8  16   LDA $0300,X
84:8BC8   8  16   AND #$0F
84:8BCA   8  16   TAY
84:8BCB   8  16   LDA $A5CD,Y       ; Low red digit indexed by the low four bits.
84:8BCE   8  16   STA $0002
84:8BD1   8  16   LDA $0300,X
84:8BD4   8  16   AND #$10
84:8BD6   8  16   LSR A
84:8BD7   8  16   LSR A
84:8BD8   8  16   LSR A
84:8BD9   8  16   LSR A
84:8BDA   8  16   TAY
84:8BDB   8  16   LDA $A5CD,Y       ; High red digit from bit four. Store it before the low digit.
84:8BDE   8  16   STA $0001
84:8BE1   8  16   STZ $0003         ; Zero separates the two-digit fields. Byte zero was cleared at the top of the loop.
84:8BE4   8  16   REP #$20
84:8BE6  16  16   LDA $0300,X
84:8BE9  16  16   STA $000E
84:8BEC  16  16   SEP #$20
84:8BEE   8  16   LDA #$00
84:8BF0   8  16   XBA
84:8BF1   8  16   LSR $000F         ; Shift original bit 8 into carry for the green low nibble.
84:8BF4   8  16   LDA $000E
84:8BF7   8  16   ROR A
84:8BF8   8  16   LSR A
84:8BF9   8  16   LSR A
84:8BFA   8  16   LSR A
84:8BFB   8  16   LSR A
84:8BFC   8  16   TAY
84:8BFD   8  16   LDA $A5CD,Y       ; Translate original bits 5..8.
84:8C00   8  16   STA $0005
84:8C03   8  16   LDA $000F
84:8C06   8  16   AND #$01
84:8C08   8  16   TAY
84:8C09   8  16   LDA $A5CD,Y       ; Green high digit from bit 9.
84:8C0C   8  16   STA $0004
84:8C0F   8  16   STZ $0006
84:8C12   8  16   LSR $000F
84:8C15   8  16   LDA $000F
84:8C18   8  16   AND #$0F
84:8C1A   8  16   TAY
84:8C1B   8  16   LDA $A5CD,Y       ; Blue low digit from bits 10..13.
84:8C1E   8  16   STA $0008
84:8C21   8  16   LDA $000F
84:8C24   8  16   LSR A
84:8C25   8  16   LSR A
84:8C26   8  16   LSR A
84:8C27   8  16   LSR A
84:8C28   8  16   TAY
84:8C29   8  16   LDA $A5CD,Y       ; Blue high digit includes bit 15 if present. Normal 15-bit colors have zero there.
84:8C2C   8  16   STA $0007
84:8C2F   8  16   STZ $0010
84:8C32   8  16   LDA #$09          ; Length nine, including gaps at offsets zero, three and six.
84:8C34   8  16   STA $0014
84:8C37   8  16   LDA #$00
84:8C39   8  16   STA $0018
84:8C3C   8  16   LDA #$00
84:8C3E   8  16   STA $0019
84:8C41   8  16   PLY
84:8C42   8  16   TYA
84:8C43   8  16   CLC
84:8C44   8  16   ADC #$0A          ; Destination rows ten through twenty-five.
84:8C46   8  16   STA $001D
84:8C49   8  16   LDA #$00
84:8C4B   8  16   STA $001C
84:8C4E   8  16   JSR $8B18         ; Queue this row and advance the source by two bytes.
84:8C51   8  16   INX
84:8C52   8  16   INX
84:8C53   8  16   INY
84:8C54   8  16   CPY #$0010
84:8C57   8  16   BEQ $84:8C5C      ; All sixteen entries cause 16 separate requests.
84:8C59   8  16   JMP $8BBE
```

### 84:8C5C

Preview the selected word, then queue sixteen nine-character lines.

```asm
; Source    M   X   Instruction       Interpretation
84:8C5C   8  16   PLP               ; Restore caller status before return.
```

### 84:8C5D

Preview the selected word, then queue sixteen nine-character lines.

```asm
; Source    M   X   Instruction       Interpretation
84:8C5D   8   8   RTS               ; Preview the selected word, then queue sixteen nine-character lines.
```

### 84:8C5E

Erase one marker and draw three indicators for palette half, line and channel.

```asm
; Source    M   X   Instruction       Interpretation
84:8C5E   8   8   LDA $11
84:8C60   8   8   BNE $84:8C66
84:8C62   8   8   LDA #$04          ; If half zero is selected, clear column four.
84:8C64   8   8   BRA $84:8C68
```

### 84:8C66

Erase one marker and draw three indicators for palette half, line and channel.

```asm
; Source    M   X   Instruction       Interpretation
84:8C66   8   8   LDA #$00          ; Otherwise clear column zero.
84:8C68   8   8   STA $001C
84:8C6B   8   8   LDA #$05
84:8C6D   8   8   STA $001D
84:8C70   8   8   LDA #$01
84:8C72   8   8   STA $0014
84:8C75   8   8   REP #$20
84:8C77  16   8   STZ $0018
84:8C7A  16   8   STZ $0010
84:8C7D  16   8   SEP #$20
84:8C7F   8   8   STZ $0000
84:8C82   8   8   JSR $8B18         ; First single-character request clears the opposite mark.
84:8C85   8   8   LDA $11           ; Selected half times four is the new column.
84:8C87   8   8   ASL A
84:8C88   8   8   ASL A
84:8C89   8   8   CLC
84:8C8A   8   8   ADC #$00
84:8C8C   8   8   STA $001C
84:8C8F   8   8   LDA #$05
84:8C91   8   8   STA $001D
84:8C94   8   8   REP #$20
84:8C96  16   8   STZ $0018
84:8C99  16   8   STZ $0010
84:8C9C  16   8   SEP #$20
84:8C9E   8   8   LDA #$3E
84:8CA0   8   8   STA $0000
84:8CA3   8   8   LDA $01           ; The active group uses $7C. Other groups use $3E.
84:8CA5   8   8   BNE $84:8CAC
84:8CA7   8   8   LDA #$7C
84:8CA9   8   8   STA $0000
84:8CAC   8   8   LDA #$01
84:8CAE   8   8   STA $0014
84:8CB1   8   8   JSR $8B18         ; Second single-character request selects BG or OBJ.
84:8CB4   8   8   REP #$20
84:8CB6  16   8   STZ $0000         ; Clear eight marker positions in scratch.
84:8CB9  16   8   STZ $0002
84:8CBC  16   8   STZ $0004
84:8CBF  16   8   STZ $0006
84:8CC2  16   8   SEP #$20
84:8CC4   8   8   LDA $01
84:8CC6   8   8   CMP #$02          ; Line selection is active at offset two.
84:8CC8   8   8   BEQ $84:8CCE
84:8CCA   8   8   LDA #$3E
84:8CCC   8   8   BRA $84:8CD0
```

### 84:8CCE

Erase one marker and draw three indicators for palette half, line and channel.

```asm
; Source    M   X   Instruction       Interpretation
84:8CCE   8   8   LDA #$7C
84:8CD0   8   8   LDX $10           ; Set the sole marker in the eight-byte row.
84:8CD2   8   8   STA $0000,X
84:8CD5   8   8   REP #$20
84:8CD7  16   8   STZ $0018
84:8CDA  16   8   STZ $0010
84:8CDD  16   8   SEP #$20
84:8CDF   8   8   LDA #$01
84:8CE1   8   8   STA $001C
84:8CE4   8   8   LDA #$06
84:8CE6   8   8   STA $001D
84:8CE9   8   8   LDA #$08
84:8CEB   8   8   STA $0014
84:8CEE   8   8   JSR $8B18         ; Queue the whole line from column one, row six.
84:8CF1   8   8   LDA $07           ; The component marker is in column 3*component.
84:8CF3   8   8   ASL A
84:8CF4   8   8   CLC
84:8CF5   8   8   ADC $07
84:8CF7   8   8   CLC
84:8CF8   8   8   ADC #$00
84:8CFA   8   8   STA $001C
84:8CFD   8   8   LDA $08
84:8CFF   8   8   CLC
84:8D00   8   8   ADC #$0A          ; Place it at row 10+slot.
84:8D02   8   8   STA $001D
84:8D05   8   8   LDA #$01
84:8D07   8   8   STA $0014
84:8D0A   8   8   REP #$20
84:8D0C  16   8   STZ $0018
84:8D0F  16   8   STZ $0010
84:8D12  16   8   SEP #$20
84:8D14   8   8   LDA #$3E
84:8D16   8   8   STA $0000
84:8D19   8   8   LDA $01
84:8D1B   8   8   CMP #$04          ; The component is active at offset four.
84:8D1D   8   8   BNE $84:8D24
84:8D1F   8   8   LDA #$7C
84:8D21   8   8   STA $0000
84:8D24   8   8   JSR $8B18         ; Fourth request. All four together emit eleven tile words.
84:8D27   8   8   RTS
```

### 84:8EBC

Preview the selected color at palette address zero.

```asm
; Source    M   X   Instruction       Interpretation
84:8EBC   8   8   LDA $11           ; Half times eight plus line.
84:8EBE   8   8   ASL A
84:8EBF   8   8   ASL A
84:8EC0   8   8   ASL A
84:8EC1   8   8   CLC
84:8EC2   8   8   ADC $10
84:8EC4   8   8   REP #$30
84:8EC6  16  16   AND #$00FF
84:8EC9  16  16   ASL A
84:8ECA  16  16   ASL A
84:8ECB  16  16   ASL A
84:8ECC  16  16   ASL A
84:8ECD  16  16   ASL A
84:8ECE  16  16   STA $0002         ; Displacement in bytes, 32 per line.
84:8ED1  16  16   LDA $08
84:8ED3  16  16   AND #$00FF
84:8ED6  16  16   ASL A
84:8ED7  16  16   CLC
84:8ED8  16  16   ADC $0002         ; Slot selects a two-byte entry.
84:8EDB  16  16   TAX
84:8EDC  16  16   LDA $0300,X       ; Read the shadow word before overwriting the preview destination.
84:8EDF  16  16   STA $0300         ; Color zero is a real alias when the first BG line is shown.
84:8EE2  16  16   SEP #$30
84:8EE4   8   8   LDA #$01
84:8EE6   8   8   STA $00A1         ; Request the palette update. Restore M8/X8 by selection, not PLP.
84:8EE9   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-service-8082c8.md`
- `docs/parity/native-code/x1/x1-shared-849156.md`
- `tools/parity/test_x1_bank84_rgb.py`
- `tools/parity/native_notes/x1-shared-84898a.json`
- `tools/parity/native_notes/x1-shared-848d57.json`

## Open questions

- The test verifies labels, descriptor lengths, source increments, all sixteen digit indices, the alias at slot zero and CPU requests only. No original art is required.
- DBR=$86 is supported by the label lengths, coordinates, title and complete hexadecimal table. The routine does not set DBR itself. Retail reachability and any XSharp equivalent remain unconfirmed.
