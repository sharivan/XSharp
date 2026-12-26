# X2 — Giga Crush scanline plotters, shared cursor and WRAM aliases

Entry `$08:A38E` at file offset `$04238E` in the unheadered image. With D=$09D8, DBR=$06, M8/X8 and decimal clear, $08:A38E plots the outer shape and $08:A430 at file $042430 plots the inner shape. Each latches the integer screen center. Bit $04 of +$87 selects a ten-byte staging packet and a bank-$7F output base. Starting at extent index 127, draw one right bound and one left bound at each of two cursors. Saturate the right byte at 255 on carry, the left byte at zero on borrow. The first zero extent switches both cursors to empty intervals. The word helper $08:A588 at file $042588 stops the fill only after the bottom was already $0200 and the updated top equals zero. The final PLB sets DBR=$06 and N=Z=0. The plotters return short with byte widths, carry set from the final bottom comparison and D unchanged.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Bank $7F | $C640 | 512 | Outer B left and right bytes. Row 256 starts in the next area. | `08:A3C7`, `08:A3DD` |
| Bank $7F | $B800 | 512 | Outer A left and right bytes. Row 256 starts in the next area. | `08:A3DA`, `08:A3DD` |
| Bank $7F | $BA00 | 128 | Outer extent start and descending lookup at indices 127 through zero. | `08:A3E8`, `08:A401` |
| Bank $7F | $CA40 | 512 | Inner B left and right bytes. Row 256 starts in the next area. | `08:A467`, `08:A47D` |
| Bank $7F | $C840 | 512 | Inner A left and right bytes. Row 256 starts in the next area. | `08:A47A`, `08:A47D` |
| Bank $7F | $CC40 | 128 | Inner extent start and descending lookup at indices 127 through zero. | `08:A488`, `08:A4A1` |
| Player at $09D8 | +$05 | 2 | Integer player X. Subtract camera X at $1E5D. | `08:A390`, `08:A393`, `08:A432`, `08:A435` |
| Player at $09D8 | +$08 | 2 | Integer player Y. Subtract camera Y at $1E60. | `08:A398`, `08:A39B`, `08:A43A`, `08:A43D` |
| Player at $09D8 | +$87 | 1 | Bit two selects B. The word BIT uses only this low-byte bit. | `08:A3B2`, `08:A3B4`, `08:A452`, `08:A454` |
| Player at $09D8 | +$91 | 2 | Screen X word, used as a byte when clipping. | `08:A396`, `08:A3EE`, `08:A3FE`, `08:A438`, `08:A48E`, `08:A49E` |
| Player at $09D8 | +$93 | 2 | Top byte offset, initially twice the clamped center. | `08:A3AE`, `08:A44E`, `08:A588`, `08:A58C`, `08:A59C` |
| Player at $09D8 | +$95 | 2 | Bottom byte offset, saturated at 512. | `08:A3B0`, `08:A450`, `08:A590`, `08:A599` |
| Player at $09D8 | +$97 | 2 | Bank-$7F output pointer. The inner plot replaces the outer pointer. | `08:A3DD`, `08:A3F7`, `08:A40E`, `08:A47D`, `08:A497`, `08:A4AE` |
| Low WRAM | $0952 | 10 | Outer staging packet. | `08:A3C3`, `08:A3D6` |
| Low WRAM | $095C | 10 | Inner staging packet. | `08:A463`, `08:A476` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:A3C8` | `40 C6` | `7F` | `7F:C640` | `08:A3C7` | Outer B bounds in bank $7F. |
| `06:B01A` | `40 C6` | `7F` | `7F:C640` | `08:A3C3` | Outer B source for row 0. |
| `06:B01D` | `20 C7` | `7F` | `7F:C720` | `08:A3C3` | Outer B source for row 112. |
| `06:B020` | `00 C8` | `7F` | `7F:C800` | `08:A3C3` | Outer B source for row 224. |
| `08:A3DB` | `00 B8` | `7F` | `7F:B800` | `08:A3DA` | Outer A bounds in bank $7F. |
| `06:B010` | `00 B8` | `7F` | `7F:B800` | `08:A3D6` | Outer A source for row 0. |
| `06:B013` | `E0 B8` | `7F` | `7F:B8E0` | `08:A3D6` | Outer A source for row 112. |
| `06:B016` | `C0 B9` | `7F` | `7F:B9C0` | `08:A3D6` | Outer A source for row 224. |
| `08:A468` | `40 CA` | `7F` | `7F:CA40` | `08:A467` | Inner B bounds in bank $7F. |
| `06:B02E` | `40 CA` | `7F` | `7F:CA40` | `08:A463` | Inner B source for row 0. |
| `06:B031` | `20 CB` | `7F` | `7F:CB20` | `08:A463` | Inner B source for row 112. |
| `06:B034` | `00 CC` | `7F` | `7F:CC00` | `08:A463` | Inner B source for row 224. |
| `08:A47B` | `40 C8` | `7F` | `7F:C840` | `08:A47A` | Inner A bounds in bank $7F. |
| `06:B024` | `40 C8` | `7F` | `7F:C840` | `08:A476` | Inner A source for row 0. |
| `06:B027` | `20 C9` | `7F` | `7F:C920` | `08:A476` | Inner A source for row 112. |
| `06:B02A` | `00 CA` | `7F` | `7F:CA00` | `08:A476` | Inner A source for row 224. |
| `08:A413` | `88 A5` | `08` | `08:A588` | `08:A412` | Move both cursors in word mode. Ignore Z for occupied rows. |
| `08:A428` | `88 A5` | `08` | `08:A588` | `08:A427` | Use this call’s final Z as the loop condition. |
| `08:A4B3` | `88 A5` | `08` | `08:A588` | `08:A4B2` | Move both cursors in word mode. Ignore Z for occupied rows. |
| `08:A4C8` | `88 A5` | `08` | `08:A588` | `08:A4C7` | Use this call’s final Z as the loop condition. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:B019` | `033019` | `08:A3C3` | 10 | 1 | 1 | 10 | Outer B packet. Two 112-line spans followed by one extra row and a zero terminator. |
| `06:B00F` | `03300F` | `08:A3D6` | 10 | 1 | 1 | 10 | Outer A packet. Two 112-line spans followed by one extra row and a zero terminator. |
| `80:B9EA` | `0039EA` | `08:A3E8` | 22 | 1 | 1 | 22 | Operand `7F:BA00`, first byte index 65514. Outer synthetic X underflow, last zero through first nonzero in ascending address order. |
| `06:B02D` | `03302D` | `08:A463` | 10 | 1 | 1 | 10 | Inner B packet. Two 112-line spans followed by one extra row and a zero terminator. |
| `06:B023` | `033023` | `08:A476` | 10 | 1 | 1 | 10 | Inner A packet. Two 112-line spans followed by one extra row and a zero terminator. |
| `80:CC3F` | `004C3F` | `08:A488` | 1 | 1 | 1 | 1 | Operand `7F:CC40`, first byte index 65535. Inner synthetic X underflow, immediate zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:A38E

Outer center and negative Y path.

```asm
; Source    M   X   Instruction       Interpretation
08:A38E   8   8   REP #$30          ; Widen accumulator and indexes.
08:A390  16  16   LDA $05
08:A392  16  16   SEC
08:A393  16  16   SBC $1E5D
08:A396  16  16   STA $91           ; Keep integer player X minus camera X as a word.
08:A398  16  16   LDA $08
08:A39A  16  16   SEC
08:A39B  16  16   SBC $1E60         ; Subtract camera Y.
08:A39E  16  16   BPL $08:A3A5
08:A3A0  16  16   LDA #$0000        ; Negative word result maps to zero.
08:A3A3  16  16   BRA $08:A3AD      ; Skip the high clamp for negative inputs.
```

### 08:A3A5

Outer upper clamp and buffer choice.

```asm
; Source    M   X   Instruction       Interpretation
08:A3A5  16  16   CMP #$00E0        ; At 224 or higher use 224.
08:A3A8  16  16   BCC $08:A3AD
08:A3AA  16  16   LDA #$00E0
08:A3AD  16  16   ASL A             ; Double the center for a byte offset.
08:A3AE  16  16   STA $93           ; Initialize both cursors to the same row.
08:A3B0  16  16   STA $95
08:A3B2  16  16   LDA $87
08:A3B4  16  16   BIT #$0004        ; Select B when bit two is set.
08:A3B7  16  16   BEQ $08:A3CC
```

### 08:A430

Inner center and buffer choice.

```asm
; Source    M   X   Instruction       Interpretation
08:A430   8   8   REP #$30          ; Widen accumulator and indexes.
08:A432  16  16   LDA $05
08:A434  16  16   SEC
08:A435  16  16   SBC $1E5D
08:A438  16  16   STA $91           ; Latch horizontal difference again.
08:A43A  16  16   LDA $08
08:A43C  16  16   SEC
08:A43D  16  16   SBC $1E60         ; Subtract camera Y.
08:A440  16  16   BPL $08:A445
08:A442  16  16   LDA #$0000        ; On negative use zero and still run the unsigned high clamp.
08:A445  16  16   CMP #$00E0
08:A448  16  16   BCC $08:A44D
08:A44A  16  16   LDA #$00E0
08:A44D  16  16   ASL A             ; Double the clamped value.
08:A44E  16  16   STA $93           ; Restart both cursors.
08:A450  16  16   STA $95
08:A452  16  16   LDA $87
08:A454  16  16   BIT #$0004        ; Test the same bit without toggling it.
08:A457  16  16   BEQ $08:A46C
```

### 08:A3B9

Outer buffer B.

```asm
; Source    M   X   Instruction       Interpretation
08:A3B9  16  16   PHB               ; Preserve the entry bank.
08:A3BA  16  16   LDX #$B019        ; Select the bank-$06 packet.
08:A3BD  16  16   LDY #$0952
08:A3C0  16  16   LDA #$0009
08:A3C3  16  16   MVN $06,$00       ; Copy ten bytes to staging. DBR becomes zero.
08:A3C6  16  16   PLB               ; Recover the caller bank.
08:A3C7  16  16   LDX #$C640        ; Select the matching output base.
08:A3CA  16  16   BRA $08:A3DD
```

### 08:A3CC

Outer buffer A.

```asm
; Source    M   X   Instruction       Interpretation
08:A3CC  16  16   PHB               ; Preserve the entry bank.
08:A3CD  16  16   LDX #$B00F        ; Select the bank-$06 packet.
08:A3D0  16  16   LDY #$0952
08:A3D3  16  16   LDA #$0009
08:A3D6  16  16   MVN $06,$00       ; Copy ten bytes to staging. DBR becomes zero.
08:A3D9  16  16   PLB               ; Recover the caller bank.
08:A3DA  16  16   LDX #$B800        ; Select the matching output base.
```

### 08:A3DD

Outer plot setup.

```asm
; Source    M   X   Instruction       Interpretation
08:A3DD  16  16   STX $97           ; Save the short pointer before choosing DBR.
08:A3DF  16  16   SEP #$20          ; Byte bounds with word indexes.
08:A3E1   8  16   PEA $067F         ; Force $7F for all output and $06 for return.
08:A3E4   8  16   PLB
08:A3E5   8  16   LDX #$007F        ; Start one byte below the midpoint storage peak.
```

### 08:A3E8

Outer occupied rows.

```asm
; Source    M   X   Instruction       Interpretation
08:A3E8   8  16   LDA $BA00,X       ; Read the extent. Absolute indexed addressing carries into the next bank on overflow.
08:A3EB   8  16   BEQ $08:A41A      ; A zero byte starts the empty tail.
08:A3ED   8  16   CLC
08:A3EE   8  16   ADC $91           ; Add the low center byte. Upper center bits do not participate.
08:A3F0   8  16   BCC $08:A3F4
08:A3F2   8  16   LDA #$FF          ; Saturate on carry.
08:A3F4   8  16   LDY $93
08:A3F6   8  16   INY
08:A3F7   8  16   STA ($97),Y       ; Top right.
08:A3F9   8  16   LDY $95
08:A3FB   8  16   INY
08:A3FC   8  16   STA ($97),Y       ; Bottom right.
08:A3FE   8  16   LDA $91
08:A400   8  16   SEC
08:A401   8  16   SBC $BA00,X       ; Fetch the same extent to subtract it.
08:A404   8  16   BCS $08:A408
08:A406   8  16   LDA #$00          ; Saturate on borrow.
08:A408   8  16   LDY $93
08:A40A   8  16   STA ($97),Y       ; Top left.
08:A40C   8  16   LDY $95
08:A40E   8  16   STA ($97),Y       ; Bottom left.
08:A410   8  16   REP #$20
08:A412  16  16   JSR $A588         ; Move both cursors in word mode. Ignore Z for occupied rows.
08:A415  16  16   SEP #$20
08:A417   8  16   DEX               ; Descend the extent index, including $0000 to $FFFF.
08:A418   8  16   BRA $08:A3E8
```

### 08:A41A

Outer empty tail and return.

```asm
; Source    M   X   Instruction       Interpretation
08:A41A   8  16   REP #$20
08:A41C  16  16   LDA #$00FF        ; Empty interval with left 255 and right zero.
08:A41F  16  16   LDY $93
08:A421  16  16   STA ($97),Y       ; Top word.
08:A423  16  16   LDY $95
08:A425  16  16   STA ($97),Y       ; Bottom word, including offset $0200.
08:A427  16  16   JSR $A588         ; Use this call’s final Z as the loop condition.
08:A42A  16  16   BNE $08:A41C      ; Continue until the shared cursor signals completion.
08:A42C  16  16   SEP #$30
08:A42E   8   8   PLB               ; DBR returns to $06. This also clears Z and N.
08:A42F   8   8   RTS
```

### 08:A459

Inner buffer B.

```asm
; Source    M   X   Instruction       Interpretation
08:A459  16  16   PHB               ; Preserve the entry bank.
08:A45A  16  16   LDX #$B02D        ; Select the bank-$06 packet.
08:A45D  16  16   LDY #$095C
08:A460  16  16   LDA #$0009
08:A463  16  16   MVN $06,$00       ; Copy ten bytes to staging. DBR becomes zero.
08:A466  16  16   PLB               ; Recover the caller bank.
08:A467  16  16   LDX #$CA40        ; Select the matching output base.
08:A46A  16  16   BRA $08:A47D
```

### 08:A46C

Inner buffer A.

```asm
; Source    M   X   Instruction       Interpretation
08:A46C  16  16   PHB               ; Preserve the entry bank.
08:A46D  16  16   LDX #$B023        ; Select the bank-$06 packet.
08:A470  16  16   LDY #$095C
08:A473  16  16   LDA #$0009
08:A476  16  16   MVN $06,$00       ; Copy ten bytes to staging. DBR becomes zero.
08:A479  16  16   PLB               ; Recover the caller bank.
08:A47A  16  16   LDX #$C840        ; Select the matching output base.
```

### 08:A47D

Inner plot setup.

```asm
; Source    M   X   Instruction       Interpretation
08:A47D  16  16   STX $97           ; Save the short pointer before choosing DBR.
08:A47F  16  16   SEP #$20          ; Byte bounds with word indexes.
08:A481   8  16   PEA $067F         ; Force $7F for all output and $06 for return.
08:A484   8  16   PLB
08:A485   8  16   LDX #$007F        ; Start one byte below the midpoint storage peak.
```

### 08:A488

Inner occupied rows.

```asm
; Source    M   X   Instruction       Interpretation
08:A488   8  16   LDA $CC40,X       ; Read the extent. Absolute indexed addressing carries into the next bank on overflow.
08:A48B   8  16   BEQ $08:A4BA      ; A zero byte starts the empty tail.
08:A48D   8  16   CLC
08:A48E   8  16   ADC $91           ; Add the low center byte. Upper center bits do not participate.
08:A490   8  16   BCC $08:A494
08:A492   8  16   LDA #$FF          ; Saturate on carry.
08:A494   8  16   LDY $93
08:A496   8  16   INY
08:A497   8  16   STA ($97),Y       ; Top right.
08:A499   8  16   LDY $95
08:A49B   8  16   INY
08:A49C   8  16   STA ($97),Y       ; Bottom right.
08:A49E   8  16   LDA $91
08:A4A0   8  16   SEC
08:A4A1   8  16   SBC $CC40,X       ; Fetch the same extent to subtract it.
08:A4A4   8  16   BCS $08:A4A8
08:A4A6   8  16   LDA #$00          ; Saturate on borrow.
08:A4A8   8  16   LDY $93
08:A4AA   8  16   STA ($97),Y       ; Top left.
08:A4AC   8  16   LDY $95
08:A4AE   8  16   STA ($97),Y       ; Bottom left.
08:A4B0   8  16   REP #$20
08:A4B2  16  16   JSR $A588         ; Move both cursors in word mode. Ignore Z for occupied rows.
08:A4B5  16  16   SEP #$20
08:A4B7   8  16   DEX               ; Descend the extent index, including $0000 to $FFFF.
08:A4B8   8  16   BRA $08:A488
```

### 08:A4BA

Inner empty tail and return.

```asm
; Source    M   X   Instruction       Interpretation
08:A4BA   8  16   REP #$20
08:A4BC  16  16   LDA #$00FF        ; Empty interval with left 255 and right zero.
08:A4BF  16  16   LDY $93
08:A4C1  16  16   STA ($97),Y       ; Top word.
08:A4C3  16  16   LDY $95
08:A4C5  16  16   STA ($97),Y       ; Bottom word, including offset $0200.
08:A4C7  16  16   JSR $A588         ; Use this call’s final Z as the loop condition.
08:A4CA  16  16   BNE $08:A4BC      ; Continue until the shared cursor signals completion.
08:A4CC  16  16   SEP #$30
08:A4CE   8   8   PLB               ; DBR returns to $06. This also clears Z and N.
08:A4CF   8   8   RTS
```

### 08:A588

Cursor advance with both register classes wide. All ordinary input offsets are even.

```asm
; Source    M   X   Instruction       Interpretation
08:A588  16  16   LDA $93
08:A58A  16  16   BEQ $08:A590      ; Top zero stays zero.
08:A58C  16  16   DEC $93           ; Otherwise subtract two from the top cursor.
08:A58E  16  16   DEC $93
08:A590  16  16   LDA $95
08:A592  16  16   CMP #$0200        ; Compare the old bottom against 512, allowing one extra row.
08:A595  16  16   BEQ $08:A59C      ; Only an already full bottom tests the top cursor.
08:A597  16  16   INC $95
08:A599  16  16   INC $95           ; The final INC leaves Z clear even on first arrival at 512.
08:A59B  16  16   RTS
```

### 08:A59C

Bottom was already 512.

```asm
; Source    M   X   Instruction       Interpretation
08:A59C  16  16   LDA $93           ; Return Z from the updated top and carry set from CMP.
08:A59E  16  16   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-pool-f9ea-00.md`
- `docs/parity/native-code/x2/x2-pool-f90d-0f.md`
- `docs/parity/native-code/x2/x2-shared-00859d.md`
- `docs/parity/x2-giga-crush-source.json`
- `XSharpShared/Engine/Players/X2/X2GigaWindowControl.cs`
- `XSharp.Tests/X2GigaWindowTests.cs`
- `XSharpShared/Engine/Players/X2/X2GigaCrushData.g.cs`
- `XSharp.Tests/Fixtures/Armor/x2-giga-raster.csv`
- `XSharp.Tests/Fixtures/Armor/x2-giga-window-boundaries.csv`
- `tools/parity/test_x2_bank08_services.py`

## Open questions

- X2GigaWindowControl.Plot reproduces the row-256 aliasing and the prior-bottom test. At an empty center Y of 128 the fill writes row zero. At 129, 224 or a clamped 320, the top can reach zero after the last write to row one, leaving the original row zero intact. The probe checks these boundaries, all four tables and the overwrite at each base plus $0200.
- When all 128 starting bytes are nonzero, X underflows to $FFFF. Absolute indexed addition carries DBR $7F into the LoROM mirror in bank $80. The supplemental reads run down from $80:B9FF to $80:B9EA or stop immediately at $80:CC3F. The receipts give ascending file ranges. The test forces both synthetic paths and compares the descending bytes including each terminating zero to the existing source extraction. None of the 1,053 captured rows exhausted the 128 starting slots.
- The native instructions write the right bytes of both rows before either left byte. The managed model writes complete row pairs instead. The captured state matches at update boundaries. Timing of interrupts inside a plot and actual display of the extra row remain separate questions.
