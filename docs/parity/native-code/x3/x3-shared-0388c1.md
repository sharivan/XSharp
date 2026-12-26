# X3 — Map inspection, signed row alignment, map and material views

X3 USA, $03:88C1 at headerless file offset $0188C1. Phase four prepares a 12-row map view, phase ten prepares a 12-row material view. Each row fetches fifteen foreground words and formats fourteen. A zero material suppresses both halves even for a nonzero map ID. Each visible row adds two eight-byte transfer records. The real queue reader sees the resulting destinations, lengths and source halves. No rendering is inferred.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| D = $1E18, inspection state | +$01 | 1 | Even dispatch offset. | `03:87B1` |
| D = $1E18, inspection state | +$04 | 2 | Viewport X. | `03:88D3`, `03:88E3` |
| D = $1E18, inspection state | +$07 | 2 | Viewport Y. | `03:88DB`, `03:88F9` |
| D = $1E18, inspection state | +$16 | 3 | Long material pointer. | `03:893F`, `03:89EB` |
| D = $1E18, inspection state | +$23 | 2 | Map word displacement. Set and cleared in word mode, then advanced by two in byte mode while formatting. | `03:8D11`, `03:8D4C`, `03:8931`, `03:89AE`, `03:89DD`, `03:8A4A` |
| D = $1E18, inspection state | +$25 | 2 | Row start X. | `03:88D9`, `03:8D13` |
| D = $1E18, inspection state | +$27 | 2 | Row start Y. | `03:88E1`, `03:8D22` |
| D = $1E18, inspection state | +$29 | 1 | Row number from zero through eleven, then twelve at completion. | `03:88CB`, `03:8D18`, `03:89CB`, `03:8A64`, `03:8D55` |
| D = $1E18, inspection state | +$2B | 1 | Alternating attribute. | `03:88CF`, `03:897E`, `03:89AC`, `03:89C9`, `03:8A27`, `03:8A48`, `03:8A62` |
| Low WRAM | $0000 | 4 | Sample coordinates during row reads, then two digits and an input byte. | `03:8D15`, `03:8D24`, `03:8C0A`, `03:8C15`, `03:8C21` |
| Low WRAM | $0010 | 2 | Displacement into both 56-byte payloads. | `03:8933`, `03:89B8`, `03:89DF`, `03:8A54` |
| Low WRAM | $00A3 | 1 | Request byte. | `03:88C3`, `03:8923` |
| Low WRAM | $00A4 | 1 | Descriptor cursor. | `03:8D64`, `03:8D9C` |
| Low WRAM | $00AD | 1 | Wait advance control. | `03:8916` |
| Low WRAM | $00BD | 4 | Signed X and Y fine offsets. | `03:88F6`, `03:890C` |
| Low WRAM | $00C1 | 1 | Display bit four. | `03:88C8`, `03:8928` |
| Low WRAM | $0500 | 16 | Paired descriptors at the incoming cursor. | `03:8D67`, `03:8D6E`, `03:8D74`, `03:8D77`, `03:8D7D`, `03:8D83`, `03:8D92`, `03:8D95` |
| WRAM $7E | $F0C8 | 30 | Fifteen sampled words per row. | `03:8D38`, `03:893A`, `03:89E6` |
| WRAM $7E | $F000 | 56 | Four bytes per upper pair. | `03:894E`, `03:8973`, `03:8A1C` |
| WRAM $7E | $F100 | 56 | Four bytes per lower pair. | `03:8956`, `03:8993`, `03:8A33` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `03:87DF` | `C1 88` | `03` | `03:88C1` | `03:87B3` | Offset $04. Start map rows. |
| `03:87E1` | `2C 89` | `03` | `03:892C` | `03:87B3` | Offset $06. Publish map IDs. |
| `03:87E3` | `16 89` | `03` | `03:8916` | `03:87B3` | Offset $08. Wait after map rows. |
| `03:87E5` | `C1 88` | `03` | `03:88C1` | `03:87B3` | Offset $0A. Start material rows. |
| `03:87E7` | `D8 89` | `03` | `03:89D8` | `03:87B3` | Offset $0C. Publish material IDs. |
| `03:87E9` | `16 89` | `03` | `03:8916` | `03:87B3` | Offset $0E. Wait after material rows. |
| `03:8D2D` | `1B BF 04` | encoded | `04:BF1B` | `03:8D2C` | Use the 32-column grid through x3-service-04be4f. |
| `03:892F` | `0F 8D` | `03` | `03:8D0F` | `03:892E` | Read fifteen map words. |
| `03:896B` | `0A 8C` | `03` | `03:8C0A` | `03:896A` | Convert to two digits. |
| `03:898B` | `0A 8C` | `03` | `03:8C0A` | `03:898A` | Convert the lower pair. |
| `03:89C0` | `36 89` | `03` | `03:8936` | `03:89BF` | Next map word. |
| `03:89C3` | `53 8D` | `03` | `03:8D53` | `03:89C2` | Append the paired transfer. |
| `03:89DB` | `0F 8D` | `03` | `03:8D0F` | `03:89DA` | Read fifteen map words. |
| `03:8A14` | `0A 8C` | `03` | `03:8C0A` | `03:8A13` | Format the material byte. |
| `03:8A5C` | `53 8D` | `03` | `03:8D53` | `03:8A5B` | Append paired transfer. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:A619` | `032619` | `03:8C12` | 16 | 1 | 1 | 16 | DBR $06. X8 constrained to 0..15. The test converts all 256 byte values. |
| `06:A619` | `032619` | `03:8C1E` | 16 | 1 | 1 | 16 | DBR $06. X8 constrained to 0..15. The test converts all 256 byte values. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 03:87B1

One signaled update with D at $1E18, DBR $06, M8/X8 and binary mode. The camera study x3-shared-00b87b identifies the same phase-two entry.

```asm
; Source    M   X   Instruction       Interpretation
03:87B1   8   8   LDX $01           ; Even byte offset.
03:87B3   8   8   JSR ($87DB,X)     ; Short call through program bank $03. No bounds check.
```

### 03:88C1

The two setup entries clear the display mask bit before calculating origins. REP changes A only.

```asm
; Source    M   X   Instruction       Interpretation
03:88C1   8   8   LDA #$04
03:88C3   8   8   STA $00A3         ; Request four.
03:88C6   8   8   LDA #$10
03:88C8   8   8   TRB $00C1         ; Clear bit four.
03:88CB   8   8   STZ $29           ; Row zero.
03:88CD   8   8   LDA #$30
03:88CF   8   8   STA $2B           ; Initial attribute $30.
03:88D1   8   8   REP #$20
03:88D3  16   8   LDA $04
03:88D5  16   8   CLC
03:88D6  16   8   ADC #$0018        ; Viewport X plus 24, wrapping.
03:88D9  16   8   STA $25
03:88DB  16   8   LDA $07
03:88DD  16   8   CLC
03:88DE  16   8   ADC #$0018        ; Viewport Y plus 24.
03:88E1  16   8   STA $27
03:88E3  16   8   LDA $04
03:88E5  16   8   AND #$0008        ; Use bit three of the original X.
03:88E8  16   8   BEQ $03:88F1
03:88EA  16   8   LDA $04
03:88EC  16   8   ORA #$FFF0        ; Sign-extend negative low nibbles.
03:88EF  16   8   BRA $03:88F6
```

### 03:88F1

Horizontal fine offset and the same test on Y.

```asm
; Source    M   X   Instruction       Interpretation
03:88F1  16   8   LDA $04
03:88F3  16   8   AND #$000F        ; Keep zero through seven.
03:88F6  16   8   STA $00BD         ; Word −8 through +7.
03:88F9  16   8   LDA $07
03:88FB  16   8   AND #$0008        ; Sign of the Y nibble.
03:88FE  16   8   BEQ $03:8907
03:8900  16   8   LDA $07
03:8902  16   8   ORA #$FFF0        ; Negative low nibble.
03:8905  16   8   BRA $03:890C
```

### 03:8907

Finish with byte A.

```asm
; Source    M   X   Instruction       Interpretation
03:8907  16   8   LDA $07
03:8909  16   8   AND #$000F        ; Isolate positive Y.
03:890C  16   8   STA $00BF         ; Store fine Y.
03:890F  16   8   SEP #$20
03:8911   8   8   INC $01           ; Advance to phase six or twelve.
03:8913   8   8   INC $01
03:8915   8   8   RTS
```

### 03:8916

Wait phases eight and fourteen.

```asm
; Source    M   X   Instruction       Interpretation
03:8916   8   8   LDA $00AD
03:8919   8   8   AND #$40          ; Test advance bit.
03:891B   8   8   BEQ $03:892B      ; Without it, return to the common mask and exit tests.
03:891D   8   8   INC $01           ; Advance two.
03:891F   8   8   INC $01
03:8921   8   8   LDA #$04
03:8923   8   8   STA $00A3         ; Request four.
03:8926   8   8   LDA #$10
03:8928   8   8   TSB $00C1         ; Re-enable bit four before the next phase.
03:892B   8   8   RTS
```

### 03:8D0F

Common row reader, called by phases six and twelve after widening A, X and Y. Resolve the live foreground with a zero direct page, then restore mode D for the row cursor.

```asm
; Source    M   X   Instruction       Interpretation
03:8D0F  16  16   REP #$30
03:8D11  16  16   STZ $23           ; Clear the word cursor.
03:8D13  16  16   LDA $25
03:8D15  16  16   STA $0000         ; First world X.
03:8D18  16  16   LDA $29
03:8D1A  16  16   AND #$00FF        ; Only the low byte of the row contributes.
03:8D1D  16  16   ASL A
03:8D1E  16  16   ASL A
03:8D1F  16  16   ASL A
03:8D20  16  16   ASL A
03:8D21  16  16   CLC
03:8D22  16  16   ADC $27           ; World Y is origin plus 16 times row.
03:8D24  16  16   STA $0002
03:8D27  16  16   PHD
03:8D28  16  16   LDA #$0000
03:8D2B  16  16   TCD               ; D = 0.
03:8D2C  16  16   JSL $04BF1B       ; Use the 32-column grid through x3-service-04be4f.
03:8D30  16  16   PLD               ; D = $1E18 again.
03:8D31  16  16   LDA $7E2800,X     ; Fetch a full map word.
03:8D35  16  16   PHX
03:8D36  16  16   LDX $23
03:8D38  16  16   STA $7EF0C8,X     ; Store at offsets 0, 2, …, 28.
03:8D3C  16  16   CPX #$001C        ; Compare after storing.
03:8D3F  16  16   PLX               ; PLX restores the address result but leaves carry.
03:8D40  16  16   BCS $03:8D52      ; Exit at 28 after the fifteenth store.
03:8D42  16  16   LDA $0000
03:8D45  16  16   CLC
03:8D46  16  16   ADC #$0010        ; Next sample 16 pixels to the right.
03:8D49  16  16   STA $0000
03:8D4C  16  16   INC $23
03:8D4E  16  16   INC $23
03:8D50  16  16   BRA $03:8D27
```

### 03:8D52

Both callers resume in M16/X16.

```asm
; Source    M   X   Instruction       Interpretation
03:8D52  16  16   RTS               ; Row available in WRAM.
```

### 03:892C

Map view. Clear two word cursors after the row read. Each iteration widens both register groups before indexing through the long pointer.

```asm
; Source    M   X   Instruction       Interpretation
03:892C   8   8   REP #$30
03:892E  16  16   JSR $8D0F         ; Read fifteen map words.
03:8931  16  16   STZ $23           ; Source displacement.
03:8933  16  16   STZ $0010         ; Output displacement.
03:8936  16  16   REP #$30
03:8938  16  16   LDX $23
03:893A  16  16   LDA $7EF0C8,X     ; Map ID, including high bits.
03:893E  16  16   TAY
03:893F  16  16   LDA [$16],Y       ; Load a word from the material table.
03:8941  16  16   AND #$00FF        ; Discard the following byte.
03:8944  16  16   BNE $03:8962      ; Any nonzero byte enables output.
03:8946  16  16   SEP #$10
03:8948  16   8   LDX $0010
03:894B  16   8   LDA #$0000
03:894E  16   8   STA $7EF000,X     ; Blank the upper pair.
03:8952  16   8   STA $7EF002,X
03:8956  16   8   STA $7EF100,X     ; Blank the lower pair.
03:895A  16   8   STA $7EF102,X
03:895E  16   8   SEP #$20          ; Return to byte A before advancing.
03:8960   8   8   BRA $03:89A8
```

### 03:8962

Nonzero map cell. The first conversion leaves the low map byte parked in B. The formatter preserves Y, used here to save the original source cursor.

```asm
; Source    M   X   Instruction       Interpretation
03:8962  16  16   LDA $7EF0C8,X     ; Reload the full ID.
03:8966  16  16   SEP #$30
03:8968   8   8   XBA               ; Display the high byte first.
03:8969   8   8   TXY
03:896A   8   8   JSR $8C0A         ; Convert to two digits.
03:896D   8   8   LDX $0010
03:8970   8   8   LDA $0001
03:8973   8   8   STA $7EF000,X     ; First upper digit.
03:8977   8   8   LDA $0000
03:897A   8   8   STA $7EF002,X     ; Second upper digit.
03:897E   8   8   LDA $2B
03:8980   8   8   STA $7EF001,X     ; Attribute after each.
03:8984   8   8   STA $7EF003,X
03:8988   8   8   XBA               ; Recover the low byte.
03:8989   8   8   TYX
03:898A   8   8   JSR $8C0A         ; Convert the lower pair.
03:898D   8   8   LDX $0010
03:8990   8   8   LDA $0001
03:8993   8   8   STA $7EF100,X     ; First lower digit.
03:8997   8   8   LDA $0000
03:899A   8   8   STA $7EF102,X     ; Second lower digit.
03:899E   8   8   LDA $2B
03:89A0   8   8   STA $7EF101,X     ; Use the same attribute.
03:89A4   8   8   STA $7EF103,X
03:89A8   8   8   LDA $2B
03:89AA   8   8   EOR #$0C          ; Alternate $30/$3C even for a blank cell.
03:89AC   8   8   STA $2B
03:89AE   8   8   INC $23           ; Source advances two bytes.
03:89B0   8   8   INC $23
03:89B2   8   8   LDA $0010
03:89B5   8   8   CLC
03:89B6   8   8   ADC #$04          ; Output advances four.
03:89B8   8   8   STA $0010
03:89BB   8   8   CMP #$38          ; 56 bytes reached after fourteen cells.
03:89BD   8   8   BCS $03:89C2
03:89BF   8   8   JMP $8936         ; Next map word.
```

### 03:89C2

Map row complete.

```asm
; Source    M   X   Instruction       Interpretation
03:89C2   8   8   JSR $8D53         ; Append the paired transfer.
03:89C5   8   8   LDA $2B
03:89C7   8   8   EOR #$0C          ; Invert again for the next row.
03:89C9   8   8   STA $2B
03:89CB   8   8   INC $29           ; Increment row byte.
03:89CD   8   8   LDA $29
03:89CF   8   8   CMP #$0C          ; Stop at twelve.
03:89D1   8   8   BCC $03:89D7
03:89D3   8   8   INC $01           ; Wait phase eight.
03:89D5   8   8   INC $01
03:89D7   8   8   RTS
```

### 03:89D8

Material view. Index through the same full map word and test the material byte, without applying a collision-class mask.

```asm
; Source    M   X   Instruction       Interpretation
03:89D8   8   8   REP #$30
03:89DA  16  16   JSR $8D0F         ; Read fifteen map words.
03:89DD  16  16   STZ $23           ; Reset source.
03:89DF  16  16   STZ $0010         ; Reset destination.
03:89E2  16  16   REP #$30
03:89E4  16  16   LDX $23
03:89E6  16  16   LDA $7EF0C8,X     ; Load full map ID.
03:89EA  16  16   TAY
03:89EB  16  16   LDA [$16],Y       ; Lookup through the long pointer.
03:89ED  16  16   AND #$00FF        ; Keep eight bits.
03:89F0  16  16   BNE $03:8A10
03:89F2  16  16   SEP #$10
03:89F4  16   8   PHX               ; Save X8 across the blank writes.
03:89F5  16   8   LDX $0010
03:89F8  16   8   LDA #$0000
03:89FB  16   8   STA $7EF000,X     ; Upper pair.
03:89FF  16   8   STA $7EF002,X
03:8A03  16   8   STA $7EF100,X     ; Lower pair.
03:8A07  16   8   STA $7EF102,X
03:8A0B  16   8   PLX               ; Restore X.
03:8A0C  16   8   SEP #$20
03:8A0E   8   8   BRA $03:8A44
```

### 03:8A10

A nonzero material occupies the upper pair only.

```asm
; Source    M   X   Instruction       Interpretation
03:8A10  16  16   SEP #$30
03:8A12   8   8   PHX
03:8A13   8   8   JSR $8C0A         ; Format the material byte.
03:8A16   8   8   LDX $0010
03:8A19   8   8   LDA $0001
03:8A1C   8   8   STA $7EF000,X     ; First upper digit.
03:8A20   8   8   LDA $0000
03:8A23   8   8   STA $7EF002,X     ; Second upper digit.
03:8A27   8   8   LDA $2B
03:8A29   8   8   STA $7EF001,X     ; Attribute after each.
03:8A2D   8   8   STA $7EF003,X
03:8A31   8   8   LDA #$00
03:8A33   8   8   STA $7EF100,X     ; Clear all four lower bytes.
03:8A37   8   8   STA $7EF102,X
03:8A3B   8   8   STA $7EF101,X
03:8A3F   8   8   STA $7EF103,X
03:8A43   8   8   PLX
03:8A44   8   8   LDA $2B
03:8A46   8   8   EOR #$0C          ; Toggle cell attribute.
03:8A48   8   8   STA $2B
03:8A4A   8   8   INC $23           ; Next map word.
03:8A4C   8   8   INC $23
03:8A4E   8   8   LDA $0010
03:8A51   8   8   CLC               ; Next output position.
03:8A52   8   8   ADC #$04
03:8A54   8   8   STA $0010
03:8A57   8   8   CMP #$38          ; Fourteen positions only.
03:8A59   8   8   BCC $03:89E2
03:8A5B   8   8   JSR $8D53         ; Append paired transfer.
03:8A5E   8   8   LDA $2B
03:8A60   8   8   EOR #$0C          ; Toggle row parity.
03:8A62   8   8   STA $2B
03:8A64   8   8   INC $29
03:8A66   8   8   LDA $29
03:8A68   8   8   CMP #$0C          ; Finish after twelve rows.
03:8A6A   8   8   BCC $03:8A70
03:8A6C   8   8   INC $01           ; Wait phase fourteen.
03:8A6E   8   8   INC $01
03:8A70   8   8   RTS
```

### 03:8C0A

Two digits, low nibble at $0000 and high nibble at $0001. B and Y survive.

```asm
; Source    M   X   Instruction       Interpretation
03:8C0A   8   8   STA $0002         ; Keep the source byte.
03:8C0D   8   8   LSR A
03:8C0E   8   8   LSR A
03:8C0F   8   8   LSR A
03:8C10   8   8   LSR A
03:8C11   8   8   TAX
03:8C12   8   8   LDA $A619,X       ; Lookup the high nibble after four shifts.
03:8C15   8   8   STA $0001
03:8C18   8   8   LDA $0002
03:8C1B   8   8   AND #$0F          ; Low nibble.
03:8C1D   8   8   TAX
03:8C1E   8   8   LDA $A619,X       ; Use the same alphabet.
03:8C21   8   8   STA $0000         ; Write the low digit last.
03:8C24   8   8   RTS
```

### 03:8D53

M8/X8 entry. Only A widens for the word writes. X remains an eight-bit base across all sixteen descriptor bytes.

```asm
; Source    M   X   Instruction       Interpretation
03:8D53   8   8   REP #$20
03:8D55  16   8   LDA $29
03:8D57  16   8   AND #$00FF        ; Mask the adjacent byte.
03:8D5A  16   8   ASL A
03:8D5B  16   8   ASL A
03:8D5C  16   8   ASL A
03:8D5D  16   8   ASL A
03:8D5E  16   8   ASL A
03:8D5F  16   8   ASL A
03:8D60  16   8   CLC
03:8D61  16   8   ADC #$0842        ; First destination is $0842 plus 64 times the row.
03:8D64  16   8   LDX $00A4         ; Published end offset.
03:8D67  16   8   STA $0501,X       ; First destination.
03:8D6A  16   8   CLC
03:8D6B  16   8   ADC #$0020
03:8D6E  16   8   STA $0509,X       ; Second destination is 32 words later.
03:8D71  16   8   LDA #$0038
03:8D74  16   8   STA $0503,X       ; Each source has 56 bytes.
03:8D77  16   8   STA $050B,X
03:8D7A  16   8   LDA #$F000
03:8D7D  16   8   STA $0505,X       ; First source offset.
03:8D80  16   8   LDA #$F100
03:8D83  16   8   STA $050D,X       ; Second source offset.
03:8D86  16   8   SEP #$20
03:8D88   8   8   LDA #$80
03:8D8A   8   8   STA $0500,X       ; Control $80.
03:8D8D   8   8   STA $0508,X
03:8D90   8   8   LDA #$7E
03:8D92   8   8   STA $0507,X       ; Both sources in bank $7E.
03:8D95   8   8   STA $050F,X
03:8D98   8   8   TXA
03:8D99   8   8   CLC
03:8D9A   8   8   ADC #$10          ; Advance by sixteen with byte wrap.
03:8D9C   8   8   STA $00A4         ; Commit the end offset.
03:8D9F   8   8   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-shared-00b87b.md`
- `docs/parity/native-code/x3/x3-service-04be4f.md`
- `docs/parity/native-code/x3/x3-shared-00dd55.md`
- `docs/parity/native-code/x3/x3-service-7e26a0.md`
- `docs/parity/native-code/x3/x3-service-7e219d.md`
- `docs/parity/native-code/x3/x3-shared-03807d.md`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp/Engine/World/Layout.cs`
- `XSharp/Engine/World/Map.cs`
- `tools/parity/native_layouts.py`
- `docs/parity/native-code/x1/x1-shared-8484cd.md`
- `docs/parity/native-code/x1/x1-shared-84851b.md`
- `docs/parity/native-code/x1/x1-shared-84893d.md`
- `tools/parity/test_x1_map_inspector.py`
- `tools/parity/test_x3_map_inspector.py`

## Open questions

- Regression case. The ordinary and alternate layout test selects one scene in each of 17 foreground directory rows. Two modes times twelve output rows times fourteen positions yield 5,712 checked cells. The selected scenes in directory rows 2 and 14 include high material bits. The material view retains them. All 408 row reads fetch a fifteenth word which the formatter leaves unused.
- The original reset copy installs the descriptor reader at $7E:2239. For output row zero, a fresh queue produces destinations $0842 and $0862 with source offsets $F000 and $F100. A synthetic cursor of $F0 wraps to zero, so the reader skips both descriptors. Determine real occupancy near this limit. No device completion or interrupt scheduling is implied.
- The X1 handlers at $84:8516 and $84:85C2 agree on the output count and blanking. X3 uses $7E:2800 for foreground words and $00A4 for the descriptor cursor. The existing cross-title test compares the paired payloads directly. Neither the X2 label bytes nor the managed map bounds overlays establish a similar inspection loop.
- The direct tests supply signals and begin at explicit inspection states. BaseEngine uses D3 for level bounds. The managed Layout.GetMapAtCell retrieves a live map for collision. Neither establishes parity with this scheduled 12-row inspection process. Identify a caller and the display-side consumer timing before exposing it as a gameplay mode.
