# X3 — Pause slide edges dispatch through the current cursor twice

$00:CA81 (headerless file offset $004A81). The return slide tail-calls one active row writer through a 16-word table. Its outbound counterpart at $00:CAA9 (file $004AA9) selects inactive attributes. Both load the current even offset from $1EE2 and enter existing weapon and reserve handlers just past their usual LDA. Consequently the departing highlight uses the current selection even if the old cursor at $1F0E differs. One round trip from zero scroll submits an inactive row on outward call one and an active row on return call 39.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Menu D=$1ED8 | +$02 | 2 | Page and nested state. The outbound call runs once at entry and the return call runs after the saved state is installed. | `00:C996`, `00:C99A`, `00:C9B5`, `00:C9B7`, `00:C9DB` |
| Menu D=$1ED8 | +$0A | 1 | Raw cursor offset, transferred to both A and X before the indirect jump. | `00:CA83`, `00:CA85`, `00:CAAB`, `00:CAAD` |
| Menu D=$1ED8 | +$34 | 1 | Start bypass flag cleared when a slide completes. | `00:C9B9`, `00:C9E2` |
| Menu D=$1ED8 | +$37 | 2 | Saved page and nested byte, restored by one word store. | `00:C9B1`, `00:C9CC`, `00:C9D9`, `00:C9DB` |
| Low WRAM | $00B5 | 2 | Horizontal offset, normally zero to minus 115 and back. | `00:C9A1`, `00:C9C0`, `00:C9D0`, `00:C9E9` |
| Program bank $00 | $CA89 | 32 | Active entry table. Eleven weapon, four reserve and one exit word. | `00:CA86` |
| Program bank $00 | $CAB1 | 32 | Same grouping with inactive attributes. | `00:CAAE` |
| DBR $06 | $9F65 | 11 | Cursor-to-row byte lookup. The last two entries select the same label and icon row. | `00:C7F9`, `00:C81D` |
| Low WRAM | $00A5 | 1 | End of the $0600 queue. With room available a weapon update uses 54, 56 or 58 bytes for these table entries. Reserve uses 16, exit 28. | `00:C7FF`, `00:C804`, `00:C809`, `00:C8E6`, `00:C981`, `00:C990` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:CA89` | `0E C8` | `00` | `00:C80E` | `00:CA86` | Active weapon cursor $00. Enter at TAY. |
| `00:CA8B` | `0E C8` | `00` | `00:C80E` | `00:CA86` | Active weapon cursor $02. Enter at TAY. |
| `00:CA8D` | `0E C8` | `00` | `00:C80E` | `00:CA86` | Active weapon cursor $04. Enter at TAY. |
| `00:CA8F` | `0E C8` | `00` | `00:C80E` | `00:CA86` | Active weapon cursor $06. Enter at TAY. |
| `00:CA91` | `0E C8` | `00` | `00:C80E` | `00:CA86` | Active weapon cursor $08. Enter at TAY. |
| `00:CA93` | `0E C8` | `00` | `00:C80E` | `00:CA86` | Active weapon cursor $0A. Enter at TAY. |
| `00:CA95` | `0E C8` | `00` | `00:C80E` | `00:CA86` | Active weapon cursor $0C. Enter at TAY. |
| `00:CA97` | `0E C8` | `00` | `00:C80E` | `00:CA86` | Active weapon cursor $0E. Enter at TAY. |
| `00:CA99` | `0E C8` | `00` | `00:C80E` | `00:CA86` | Active weapon cursor $10. Enter at TAY. |
| `00:CA9B` | `0E C8` | `00` | `00:C80E` | `00:CA86` | Active weapon cursor $12. Enter at TAY. |
| `00:CA9D` | `0E C8` | `00` | `00:C80E` | `00:CA86` | Active weapon cursor $14. Enter at TAY. |
| `00:CA9F` | `EB C8` | `00` | `00:C8EB` | `00:CA86` | Active reserve 0. Enter at SEC. |
| `00:CAA1` | `EB C8` | `00` | `00:C8EB` | `00:CA86` | Active reserve 1. Enter at SEC. |
| `00:CAA3` | `EB C8` | `00` | `00:C8EB` | `00:CA86` | Active reserve 2. Enter at SEC. |
| `00:CAA5` | `EB C8` | `00` | `00:C8EB` | `00:CA86` | Active reserve 3. Enter at SEC. |
| `00:CAA7` | `87 C9` | `00` | `00:C987` | `00:CA86` | Active exit label and icon. |
| `00:CAB1` | `EA C7` | `00` | `00:C7EA` | `00:CAAE` | Inactive weapon cursor $00. Enter at TAY. |
| `00:CAB3` | `EA C7` | `00` | `00:C7EA` | `00:CAAE` | Inactive weapon cursor $02. Enter at TAY. |
| `00:CAB5` | `EA C7` | `00` | `00:C7EA` | `00:CAAE` | Inactive weapon cursor $04. Enter at TAY. |
| `00:CAB7` | `EA C7` | `00` | `00:C7EA` | `00:CAAE` | Inactive weapon cursor $06. Enter at TAY. |
| `00:CAB9` | `EA C7` | `00` | `00:C7EA` | `00:CAAE` | Inactive weapon cursor $08. Enter at TAY. |
| `00:CABB` | `EA C7` | `00` | `00:C7EA` | `00:CAAE` | Inactive weapon cursor $0A. Enter at TAY. |
| `00:CABD` | `EA C7` | `00` | `00:C7EA` | `00:CAAE` | Inactive weapon cursor $0C. Enter at TAY. |
| `00:CABF` | `EA C7` | `00` | `00:C7EA` | `00:CAAE` | Inactive weapon cursor $0E. Enter at TAY. |
| `00:CAC1` | `EA C7` | `00` | `00:C7EA` | `00:CAAE` | Inactive weapon cursor $10. Enter at TAY. |
| `00:CAC3` | `EA C7` | `00` | `00:C7EA` | `00:CAAE` | Inactive weapon cursor $12. Enter at TAY. |
| `00:CAC5` | `EA C7` | `00` | `00:C7EA` | `00:CAAE` | Inactive weapon cursor $14. Enter at TAY. |
| `00:CAC7` | `D3 C8` | `00` | `00:C8D3` | `00:CAAE` | Inactive reserve 0. Enter at SEC. |
| `00:CAC9` | `D3 C8` | `00` | `00:C8D3` | `00:CAAE` | Inactive reserve 1. Enter at SEC. |
| `00:CACB` | `D3 C8` | `00` | `00:C8D3` | `00:CAAE` | Inactive reserve 2. Enter at SEC. |
| `00:CACD` | `D3 C8` | `00` | `00:C8D3` | `00:CAAE` | Inactive reserve 3. Enter at SEC. |
| `00:CACF` | `78 C9` | `00` | `00:C978` | `00:CAAE` | Inactive exit label and icon. |
| `00:C99D` | `A9 CA` | `00` | `00:CAA9` | `00:C99C` | Departure. |
| `00:C9E0` | `81 CA` | `00` | `00:CA81` | `00:C9DF` | Return. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:9F65` | `031F65` | `00:C81D` | 11 | 1 | 1 | 11 | Eleven byte displacements for the existing weapon row handlers. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:C996

Existing outbound slide. D=$1ED8, DBR=$06, binary mode.

```asm
; Source    M   X   Instruction       Interpretation
00:C996   8   8   LDA $03
00:C998   8   8   BNE $00:C99F      ; The first visit changes nested state zero to one before the call.
00:C99A   8   8   INC $03
00:C99C   8   8   JSR $CAA9         ; Deactivate the currently selected row once.
00:C99F   8   8   REP #$20
00:C9A1  16   8   LDA $00B5
00:C9A4  16   8   SEC
00:C9A5  16   8   SBC #$0003        ; Move the horizontal word by minus three.
00:C9A8  16   8   CMP #$FF8D
00:C9AB  16   8   BPL $00:C9C0      ; Equality continues. From zero the first overshoot occurs on visit 39.
00:C9AD  16   8   SEP #$20
00:C9AF   8   8   LDA #$02
00:C9B1   8   8   STA $38
00:C9B3   8   8   LDA #$08
00:C9B5   8   8   STA $02           ; Commit secondary page eight and unlock Start.
00:C9B7   8   8   STZ $03
00:C9B9   8   8   STZ $34
00:C9BB   8   8   REP #$20
00:C9BD  16   8   LDA #$FF8D
00:C9C0  16   8   STA $00B5
00:C9C3  16   8   JMP $CF2E         ; Tail into the existing common update with M16, including the adjacent byte in its first test.
```

### 00:C9C6

Existing return slide.

```asm
; Source    M   X   Instruction       Interpretation
00:C9C6   8   8   LDA $03
00:C9C8   8   8   BNE $00:C9CE
00:C9CA   8   8   INC $03
00:C9CC   8   8   STZ $38           ; Clear the saved high byte on first entry.
00:C9CE   8   8   REP #$20
00:C9D0  16   8   LDA $00B5
00:C9D3  16   8   CLC
00:C9D4  16   8   ADC #$0003
00:C9D7  16   8   BMI $00:C9E9      ; Stay on page $0E while the new position remains negative.
00:C9D9  16   8   LDA $37
00:C9DB  16   8   STA $02           ; Restore the page before dispatching a highlight.
00:C9DD  16   8   SEP #$20
00:C9DF   8   8   JSR $CA81         ; Read the cursor again on this visit. No comparison with the departing value.
00:C9E2   8   8   STZ $34           ; Unlock after submitting the active row.
00:C9E4   8   8   REP #$20
00:C9E6  16   8   LDA #$0000
00:C9E9  16   8   STA $00B5         ; The last update publishes zero.
00:C9EC  16   8   JMP $CF2E
```

### 00:CA81

Return highlight.

```asm
; Source    M   X   Instruction       Interpretation
00:CA81   8   8   SEP #$30          ; Force A and both indexes to eight bits.
00:CA83   8   8   LDX $0A           ; Cursor is already a byte offset into a two-byte table.
00:CA85   8   8   TXA               ; Prepare A as well as X. This replaces the ordinary LDA at each weapon and reserve entry.
00:CA86   8   8   JMP ($CA89,X)     ; Indirect JMP in PBR zero. The final RTS uses the return address from $C9DF.
```

### 00:CAA9

Departure highlight.

```asm
; Source    M   X   Instruction       Interpretation
00:CAA9   8   8   SEP #$30          ; Same widths, D and DBR.
00:CAAB   8   8   LDX $0A           ; Use +$0A even though the targets use inactive attributes.
00:CAAD   8   8   TXA               ; No +$36 read on this path.
00:CAAE   8   8   JMP ($CAB1,X)     ; Table immediately follows the jump, with no local bounds or alignment check.
```

### 00:C80E

Active weapon entry in the existing row handler.

```asm
; Source    M   X   Instruction       Interpretation
00:C80E   8   8   TAY               ; Copy the cursor to Y for a possible energy lookup.
00:C80F   8   8   LSR A             ; Halve the even offset for the row directory. Cursor zero substitutes 28 units.
00:C810   8   8   TAX
00:C811   8   8   BNE $00:C817
00:C813   8   8   LDY #$1C
00:C815   8   8   BRA $00:C81D
```

### 00:C817

Active weapon records.

```asm
; Source    M   X   Instruction       Interpretation
00:C817   8   8   LDA $1FBA,Y       ; Otherwise read the selected high byte. This entry has no ownership guard.
00:C81A   8   8   AND #$1F
00:C81C   8   8   TAY
00:C81D   8   8   LDA $9F65,X       ; Lookup using the halved cursor. Entries nine and ten share offset $10.
00:C820   8   8   TAX
00:C821   8   8   LDA #$30
00:C823   8   8   JSR $D2D7         ; Meter and its two caps account for 22 queue bytes.
00:C826   8   8   LDA #$30
00:C828   8   8   JSR $D373         ; Variable-length label adds four plus twice the stream length.
00:C82B   8   8   LDA #$28
00:C82D   8   8   JMP $D3C9         ; Two icon rows add sixteen. Return through the original slide caller.
```

### 00:C8EB

Active reserve pair only.

```asm
; Source    M   X   Instruction       Interpretation
00:C8EB   8   8   SEC               ; Subtract $16 then halve for the slot. No old-cursor load.
00:C8EC   8   8   SBC #$16
00:C8EE   8   8   LSR A
00:C8EF   8   8   TAX
00:C8F0   8   8   LDA $1FB7,X       ; Read one slot and restrict its low nibble to at most fourteen.
00:C8F3   8   8   AND #$0F
00:C8F5   8   8   TAY
00:C8F6   8   8   CMP #$0F
00:C8F8   8   8   BCC $00:C8FC
00:C8FA   8   8   LDY #$0E
00:C8FC   8   8   LDA #$2C
00:C8FE   8   8   JMP $D4AF         ; The pair costs sixteen bytes. No reserve label update is issued here.
```

### 00:C987

Active exit refresh.

```asm
; Source    M   X   Instruction       Interpretation
00:C987   8   8   LDX #$16          ; Replace the menu cursor with display-row displacement $16.
00:C989   8   8   LDA #$30
00:C98B   8   8   JSR $D373         ; Four label words give a twelve-byte record.
00:C98E   8   8   LDA #$28
00:C990   8   8   JSR $D3C9         ; Two icon rows add sixteen bytes.
00:C993   8   8   SEP #$20
00:C995   8   8   RTS               ; RTS to the slide itself.
```

### 00:C7EA

Inactive weapon entry in the existing row handler.

```asm
; Source    M   X   Instruction       Interpretation
00:C7EA   8   8   TAY               ; Copy the cursor to Y for a possible energy lookup.
00:C7EB   8   8   LSR A             ; Halve the even offset for the row directory. Cursor zero substitutes 28 units.
00:C7EC   8   8   TAX
00:C7ED   8   8   BNE $00:C7F3
00:C7EF   8   8   LDY #$1C
00:C7F1   8   8   BRA $00:C7F9
```

### 00:C7F3

Inactive weapon records.

```asm
; Source    M   X   Instruction       Interpretation
00:C7F3   8   8   LDA $1FBA,Y       ; Otherwise read the selected high byte. This entry has no ownership guard.
00:C7F6   8   8   AND #$1F
00:C7F8   8   8   TAY
00:C7F9   8   8   LDA $9F65,X       ; Lookup using the halved cursor. Entries nine and ten share offset $10.
00:C7FC   8   8   TAX
00:C7FD   8   8   LDA #$3C
00:C7FF   8   8   JSR $D2D7         ; Meter and its two caps account for 22 queue bytes.
00:C802   8   8   LDA #$3C
00:C804   8   8   JSR $D373         ; Variable-length label adds four plus twice the stream length.
00:C807   8   8   LDA #$34
00:C809   8   8   JMP $D3C9         ; Two icon rows add sixteen. Return through the original slide caller.
```

### 00:C8D3

Inactive reserve pair only.

```asm
; Source    M   X   Instruction       Interpretation
00:C8D3   8   8   SEC               ; Subtract $16 then halve for the slot. No old-cursor load.
00:C8D4   8   8   SBC #$16
00:C8D6   8   8   LSR A
00:C8D7   8   8   TAX
00:C8D8   8   8   LDA $1FB7,X       ; Read one slot and restrict its low nibble to at most fourteen.
00:C8DB   8   8   AND #$0F
00:C8DD   8   8   TAY
00:C8DE   8   8   CMP #$0F
00:C8E0   8   8   BCC $00:C8E4
00:C8E2   8   8   LDY #$0E
00:C8E4   8   8   LDA #$38
00:C8E6   8   8   JMP $D4AF         ; The pair costs sixteen bytes. No reserve label update is issued here.
```

### 00:C978

Inactive exit refresh.

```asm
; Source    M   X   Instruction       Interpretation
00:C978   8   8   LDX #$16          ; Replace the menu cursor with display-row displacement $16.
00:C97A   8   8   LDA #$3C
00:C97C   8   8   JSR $D373         ; Four label words give a twelve-byte record.
00:C97F   8   8   LDA #$34
00:C981   8   8   JSR $D3C9         ; Two icon rows add sixteen bytes.
00:C984   8   8   SEP #$20
00:C986   8   8   RTS               ; RTS to the slide itself.
```

## Sources

- `docs/parity/native-code/x3/x3-pause-open.md`
- `docs/parity/native-code/x3/x3-boot-scheduler.md`
- `docs/parity/native-code/x3/x3-shared-00c80c.md`
- `docs/parity/native-code/x3/x3-shared-00c8e9.md`
- `docs/parity/native-code/x3/x3-shared-00d415.md`
- `docs/parity/native-code/x3/x3-shared-00cf2e.md`
- `XSharpShared/Engine/Menus/X3PauseMenuController.cs`
- `XSharpShared/Engine/Menus/X3PauseMenuRaster.cs`

## Open questions

- Regression. Execute both dispatchers for all 16 even offsets while placing $FF in the previous-cursor byte. Compare record destinations, lengths and active or inactive attributes. Drive 39 outward and 39 return updates from mapped input at $C6D9 for weapon, reserve and exit starts.
- The final queue writers determine A, X, Y and flags, as documented for $C80C and $C8E9. Exit returns A=$28 or $34 and X=$16. All observed empty-queue calls leave N/Z/C/V clear, M8/X8, D=$1ED8 and DBR=$06. The slide callers set their arithmetic widths again.
- X3PauseMenuController explicitly disables the page keys and excludes cursor ten. X3PauseMenuRaster uses cursor comparisons to choose active attributes. The synthetic offset $14 aliases the preceding weapon during these queue updates, while the opening scan can address the separate row nine. Neither ordinary reachability of this slot nor real transfer timing is inferred.
