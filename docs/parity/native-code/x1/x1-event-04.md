# X1 — Player crossing actions and platform group allocation

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. A direct scan of the thirteen stage streams at $8582C2 found eighteen type 2 ID $04 records, all with header $02. Stage 02 has two foreground switches, 03 has one shaft transfer, 05 has ten platform markers, 09 and 10 have two platform markers each and 11 has one blend switch. The shaft uses player Y across a horizontal line. All other parameters use X. Initial observation seeds the side on a cleared slot. Crossing to equality counts as forward. Each action precedes camera retirement. A failed platform allocation stops the loop without undoing earlier allocations, and even one matching item suppresses a later duplicate creation. Evidence is static and revision-specific.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 event direct page at $1D08 + $10 * slot, 0 through 15 | +$00 | 1 | Status tested for nonzero by the ordinary pass and by bit 7 in the restricted pass. | `80:D3B9`, `80:D3DA`, `82:839A` |
| Type 2 event direct page at $1D08 + $10 * slot, 0 through 15 | +$01 | 1 | An even phase offset. Zero initializes the side, two runs the resident check. | `81:F91F`, `81:F936` |
| Type 2 event direct page at $1D08 + $10 * slot, 0 through 15 | +$02 | 1 | Side latch. Zero means the player is equal to or beyond the coordinate. Two means smaller. A forward transition clears the adjacent byte as well. | `81:F93F`, `81:F941`, `81:F951`, `81:F960` |
| Type 2 event direct page at $1D08 + $10 * slot, 0 through 15 | +$05 | 2 | Marker integer X in pixels. Parameters $01 through $0B select this coordinate. | `81:F96C`, `81:F973`, `82:8071` |
| Type 2 event direct page at $1D08 + $10 * slot, 0 through 15 | +$08 | 2 | Marker integer Y in pixels. Parameter $00 selects this coordinate. | `81:F96C`, `81:F973`, `82:8080` |
| Type 2 event direct page at $1D08 + $10 * slot, 0 through 15 | +$0A | 1 | Event ID $04 selects the word at $80F5B8 in either pass. | `80:D3BD`, `80:D3DE` |
| Type 2 event direct page at $1D08 + $10 * slot, 0 through 15 | +$0B | 1 | Unscaled index into the twelve-byte axis table. The two direction tables use twice this number as a byte offset. | `81:F96A`, `81:F953`, `81:F962` |
| Type 2 event direct page at $1D08 + $10 * slot, 0 through 15 | +$0C | 2 | Little-endian pointer to the placement state byte in bank $7E. Zero skips the rearm write. | `82:838B`, `82:8394` |
| ROM bank $86 | $E45B | 12 | Axis byte offsets relative to $0BA8 for the player and D for the marker. Entry zero is eight, the remaining eleven are five. Only the low byte of each word fetch survives TAX. | `81:F96C`, `81:F96F`, `81:F970`, `81:F973` |
| ROM bank $86 | $E467 | 7 | Item $13 subtype directory. Reading indices 6 down to 0 produces $1B, $16, $12, $0F, $09, $06, $00. | `81:FB7B`, `81:FB8E`, `81:FB91` |
| ROM bank $86 | $E46E | 3 | Item $14 subtype directory. Indices 2, 1, 0 yield $84, $82, $00. | `81:FBE0`, `81:FBF3`, `81:FBF6` |
| Item pool at $1628 + $30 * index, 0 through 15 | +$00 | 2 | The allocator and group scans treat a zero word as free. Creation increments the status byte only. Removal clears the whole word. | `82:82BE`, `81:FA93`, `81:FAA3`, `81:FAE1`, `81:FB23`, `81:FB86`, `81:FBEB` |
| Item pool at $1628 + $30 * index, 0 through 15 | +$02 | 2 | Removal also clears both bytes of this word on every matching item. | `81:FAA6`, `81:FB4B`, `81:FBB0`, `81:FC15` |
| Item pool at $1628 + $30 * index, 0 through 15 | +$0A | 1 | Item ID $0E, $0F, $13 or $14. Any occupied slot with the same ID suppresses a fresh group regardless of its subtype. | `81:FABF`, `81:FAE6`, `81:FB28`, `81:FB8B`, `81:FBF0` |
| Item pool at $1628 + $30 * index, 0 through 15 | +$0B | 1 | Index or table-supplied subtype. The high bit distinguishes indices 6 through 9 of item $0E. Item $0F takes indices 11 through zero unchanged. | `81:FAF0`, `81:FB2C`, `81:FB91`, `81:FBF6` |
| Low WRAM | $0000 | 4 | Absolute scratch words holding the old foreground camera X then Y in pixels during the shaft move. | `81:F9AA`, `81:F9B0`, `81:F9E7`, `81:F9F7` |
| Low WRAM | $1E4D | 2 | Foreground camera X in pixels. The shaft switches this word to 256 before the retirement test. | `81:F9A7`, `81:F9B6`, `82:8073` |
| Low WRAM | $1E50 | 2 | Foreground camera Y in pixels. The new value is 2048. | `81:F9AD`, `81:F9CB`, `82:8082` |
| Low WRAM | $1E56 | 4 | First horizontal bound pair set to 256 for the shaft transfer. | `81:F9C2`, `81:F9C5` |
| Low WRAM | $1E5E | 4 | Second horizontal bound pair also set to 256. | `81:F9BC`, `81:F9BF` |
| Low WRAM | $1E6A | 4 | Paired foreground camera words. The destination is 256, 2048. | `81:F9B9`, `81:F9CE` |
| Low WRAM | $1E8D | 2 | Background X receives 128, mirrored at $1EAA. | `81:F9DD`, `81:F9E0` |
| Low WRAM | $1E90 | 2 | Background Y receives 896, mirrored at $1EAC. | `81:F9D4`, `81:F9D7` |
| Low WRAM | $0BAD | 2 | Player integer X, mirrored after relocation at $0BCA. | `81:F970`, `81:F9E3`, `81:F9ED`, `81:F9F0` |
| Low WRAM | $0BB0 | 2 | Player integer Y, mirrored after relocation at $0BCC. The stage 03 threshold is 1712. | `81:F970`, `81:F9F3`, `81:F9FD`, `81:FA00` |
| Shaft loop at $1228 + $40 * i, i = 0 through 7 | +$05 | 2 | Integer X translated by addition and mirrored at +$22. The loop visits every slot. | `81:FA08`, `81:FA13`, `81:FA16` |
| Shaft loop at $1228 + $40 * i, i = 0 through 7 | +$08 | 2 | Integer Y translated by addition and mirrored at +$24. | `81:FA19`, `81:FA24`, `81:FA27` |
| Shaft loop at $0C98 + $20 * i, i = 0 through 11 | +$05 | 2 | Integer X recomposed with OR and stored again at +$22. Its low byte has already been touched by the previous Y mirror for i greater than zero. | `81:FA38`, `81:FA42`, `81:FA45`, `81:FA55` |
| Shaft loop at $0C98 + $20 * i, i = 0 through 11 | +$08 | 2 | Integer Y recomposed with OR. The +$24 store overlaps the next stride at +$04 and +$05 before the next X read. Final write spans $0E1C and $0E1D. | `81:FA48`, `81:FA52`, `81:FA55`, `81:FA5A`, `81:FA61` |
| Low WRAM | $00C0 | 2 | Main and sub-screen layer masks. The stage 11 disable action changes only the second byte of this pair. | `81:FA6A`, `81:FA6F`, `81:FA81`, `81:FA84`, `81:FC28`, `81:FC2D`, `81:FC3D` |
| Low WRAM | $00C9 | 2 | Color math operand and operation bytes. The two enable handlers write different second bytes. Both disable handlers clear this pair. | `81:FA74`, `81:FA79`, `81:FA87`, `81:FA8A`, `81:FC32`, `81:FC37`, `81:FC40`, `81:FC43` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F5B8` | `0A F6` | `80` | `80:F60A` | `80:D3C1` | The ordinary and restricted passes use the same word at offset eight for ID $04. |
| `80:F60B` | `1A F9 81` | encoded | `81:F91A` | `80:F60A` | Crossing controller selected by the ID $04 veneer. |
| `81:F925` | `6E 80 82` | encoded | `82:806E` | `81:F924` | Test this marker against the current camera after the action. |
| `81:F92B` | `87 83 82` | encoded | `82:8387` | `81:F92A` | Rearm the linked placement if present, then clear the event. |
| `81:F939` | `6A F9` | `81` | `81:F96A` | `81:F938` | Compute the sign of the selected integer coordinate difference. |
| `81:F94B` | `6A F9` | `81` | `81:F96A` | `81:F94A` | Compute the sign of the selected integer coordinate difference. |
| `81:F95C` | `6A F9` | `81` | `81:F96A` | `81:F95B` | Compute the sign of the selected integer coordinate difference. |
| `81:F930` | `34 F9` | `81` | `81:F934` | `81:F921` | Seed the baseline. |
| `81:F932` | `41 F9` | `81` | `81:F941` | `81:F921` | Use the saved side. |
| `81:F946` | `4A F9` | `81` | `81:F94A` | `81:F943` | Watch for backward motion. |
| `81:F948` | `5B F9` | `81` | `81:F95B` | `81:F943` | Watch for forward motion. |
| `81:FADC` | `B9 82 82` | encoded | `82:82B9` | `81:FADB` | Reserve a free candidate for item 0E. The caller activates it only on Z set. |
| `81:FB1E` | `B9 82 82` | encoded | `82:82B9` | `81:FB1D` | Reserve a free candidate for item 0F. The caller activates it only on Z set. |
| `81:FB81` | `B9 82 82` | encoded | `82:82B9` | `81:FB80` | Reserve a free candidate for item 13. The caller activates it only on Z set. |
| `81:FBE6` | `B9 82 82` | encoded | `82:82B9` | `81:FBE5` | Reserve a free candidate for item 14. The caller activates it only on Z set. |
| `81:F976` | `A6 F9` | `81` | `81:F9A6` | `81:F957` | Parameter 00 backward crossing to no reverse transfer. Bank $81 entry at twice the parameter. |
| `81:F98E` | `A7 F9` | `81` | `81:F9A7` | `81:F966` | Parameter 00 forward crossing to relocate the shaft. Bank $81 entry at twice the parameter. |
| `81:F978` | `66 FA` | `81` | `81:FA66` | `81:F957` | Parameter 01 backward crossing to enable stage 02 blending. Bank $81 entry at twice the parameter. |
| `81:F990` | `7D FA` | `81` | `81:FA7D` | `81:F966` | Parameter 01 forward crossing to restore stage 02 settings. Bank $81 entry at twice the parameter. |
| `81:F97A` | `7D FA` | `81` | `81:FA7D` | `81:F957` | Parameter 02 backward crossing to restore stage 02 settings. Bank $81 entry at twice the parameter. |
| `81:F992` | `66 FA` | `81` | `81:FA66` | `81:F966` | Parameter 02 forward crossing to enable stage 02 blending. Bank $81 entry at twice the parameter. |
| `81:F97C` | `8E FA` | `81` | `81:FA8E` | `81:F957` | Parameter 03 backward crossing to remove item 0E. Bank $81 entry at twice the parameter. |
| `81:F994` | `B5 FA` | `81` | `81:FAB5` | `81:F966` | Parameter 03 forward crossing to create item 0E. Bank $81 entry at twice the parameter. |
| `81:F97E` | `B5 FA` | `81` | `81:FAB5` | `81:F957` | Parameter 04 backward crossing to create item 0E. Bank $81 entry at twice the parameter. |
| `81:F996` | `8E FA` | `81` | `81:FA8E` | `81:F966` | Parameter 04 forward crossing to remove item 0E. Bank $81 entry at twice the parameter. |
| `81:F980` | `33 FB` | `81` | `81:FB33` | `81:F957` | Parameter 05 backward crossing to remove item 0F. Bank $81 entry at twice the parameter. |
| `81:F998` | `F7 FA` | `81` | `81:FAF7` | `81:F966` | Parameter 05 forward crossing to create item 0F. Bank $81 entry at twice the parameter. |
| `81:F982` | `F7 FA` | `81` | `81:FAF7` | `81:F957` | Parameter 06 backward crossing to create item 0F. Bank $81 entry at twice the parameter. |
| `81:F99A` | `33 FB` | `81` | `81:FB33` | `81:F966` | Parameter 06 forward crossing to remove item 0F. Bank $81 entry at twice the parameter. |
| `81:F984` | `98 FB` | `81` | `81:FB98` | `81:F957` | Parameter 07 backward crossing to remove item 13. Bank $81 entry at twice the parameter. |
| `81:F99C` | `5A FB` | `81` | `81:FB5A` | `81:F966` | Parameter 07 forward crossing to create item 13. Bank $81 entry at twice the parameter. |
| `81:F986` | `5A FB` | `81` | `81:FB5A` | `81:F957` | Parameter 08 backward crossing to create item 13. Bank $81 entry at twice the parameter. |
| `81:F99E` | `98 FB` | `81` | `81:FB98` | `81:F966` | Parameter 08 forward crossing to remove item 13. Bank $81 entry at twice the parameter. |
| `81:F988` | `FD FB` | `81` | `81:FBFD` | `81:F957` | Parameter 09 backward crossing to remove item 14. Bank $81 entry at twice the parameter. |
| `81:F9A0` | `BF FB` | `81` | `81:FBBF` | `81:F966` | Parameter 09 forward crossing to create item 14. Bank $81 entry at twice the parameter. |
| `81:F98A` | `BF FB` | `81` | `81:FBBF` | `81:F957` | Parameter 0A backward crossing to create item 14. Bank $81 entry at twice the parameter. |
| `81:F9A2` | `FD FB` | `81` | `81:FBFD` | `81:F966` | Parameter 0A forward crossing to remove item 14. Bank $81 entry at twice the parameter. |
| `81:F98C` | `24 FC` | `81` | `81:FC24` | `81:F957` | Parameter 0B backward crossing to enable the fortress blend. Bank $81 entry at twice the parameter. |
| `81:F9A4` | `3B FC` | `81` | `81:FC3B` | `81:F966` | Parameter 0B forward crossing to disable the fortress blend. Bank $81 entry at twice the parameter. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:E45B` | `03645B` | `81:F96C` | 12 | 1 | 2 | 13 | The 18 type-2 marker records use all parameters 0 through 11, without scaling X. The twelve overlapping word loads at file $03645B fetch 13 distinct bytes under DBR $86. The following TAX keeps the first byte only. Parameter zero selects integer Y at +$08, the rest select X at +$05. The last high byte belongs to the following data and does not imply a thirteenth axis selector. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D3B1

Walk the sixteen type 2 direct pages.

```asm
; Source    M   X   Instruction       Interpretation
80:D3B1   8   8   REP #$20
80:D3B3  16   8   LDA #$1D08
80:D3B6  16   8   TCD               ; Use the current $10-byte slot as D, beginning at $1D08.
80:D3B7  16   8   SEP #$30
80:D3B9   8   8   LDA $00
80:D3BB   8   8   BEQ $80:D3C4      ; Skip a zero status in the ordinary pass.
80:D3BD   8   8   LDA $0A           ; Read the event ID. Both widths were set to eight before the status test.
80:D3BF   8   8   ASL A
80:D3C0   8   8   TAX
80:D3C1   8   8   JSR ($F5B0,X)     ; Dispatch by twice the ID through the bank $80 directory at $F5B0. ID $04 indexes $F5B8.
80:D3C4   8   8   REP #$21
80:D3C6  16   8   TDC
80:D3C7  16   8   ADC #$0010        ; Step forward by $10 bytes with carry cleared by REP.
80:D3CA  16   8   CMP #$1E08
80:D3CD  16   8   BCC $80:D3B6      ; Continue for bases strictly below $1E08.
80:D3CF  16   8   SEP #$30
80:D3D1   8   8   RTS
```

### 80:D3D2

Walk the sixteen type 2 direct pages.

```asm
; Source    M   X   Instruction       Interpretation
80:D3D2   8   8   REP #$20
80:D3D4  16   8   LDA #$1D08
80:D3D7  16   8   TCD               ; Use the current $10-byte slot as D, beginning at $1D08.
80:D3D8  16   8   SEP #$30
80:D3DA   8   8   LDA $00
80:D3DC   8   8   BPL $80:D3E5      ; In the restricted pass require status bit 7.
80:D3DE   8   8   LDA $0A           ; Read the event ID. Both widths were set to eight before the status test.
80:D3E0   8   8   ASL A
80:D3E1   8   8   TAX
80:D3E2   8   8   JSR ($F5B0,X)     ; Dispatch by twice the ID through the bank $80 directory at $F5B0. ID $04 indexes $F5B8.
80:D3E5   8   8   REP #$21
80:D3E7  16   8   TDC
80:D3E8  16   8   ADC #$0010        ; Step forward by $10 bytes with carry cleared by REP.
80:D3EB  16   8   CMP #$1E08
80:D3EE  16   8   BCC $80:D3D7      ; Continue for bases strictly below $1E08.
80:D3F0  16   8   SEP #$30
80:D3F2   8   8   RTS
```

### 80:F60A

Bridge the bank-local event table to the crossing controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F60A   8   8   JSL $81F91A       ; Long call from the ID $04 veneer with D set to the event slot.
80:F60E   8   8   RTS               ; The long routine restored the caller status before this local return.
```

### 81:F91A

Save the incoming widths and dispatch the primary phase.

```asm
; Source    M   X   Instruction       Interpretation
81:F91A   8   8   PHP               ; The veneer enters in byte mode.
81:F91B   8   8   REP #$20          ; Use word A for the coordinate comparison.
81:F91D  16   8   SEP #$10          ; Force byte indexes so the phase and axis selection both use one byte.
81:F91F  16   8   LDX $01           ; Load an already scaled offset of zero or two.
81:F921  16   8   JSR ($F930,X)     ; Call a word in bank $81. The selected phase returns here after any crossing action.
```

### 81:F924

Check the event position after completing the action.

```asm
; Source    M   X   Instruction       Interpretation
81:F924  16   8   JSL $82806E       ; Shown for the unchanged-side path. Actions can return other widths. The helper sets M16 immediately and uses no indexes.
81:F928  16   8   BCC $81:F92E      ; Carry clear retains the marker. A shaft transfer has already moved the camera when this test runs.
```

### 81:F92A

Release a marker outside the retention area.

```asm
; Source    M   X   Instruction       Interpretation
81:F92A   8   8   JSL $828387       ; The helper forces byte A and word indexes before reading the placement link.
```

### 81:F92E

Recover caller status.

```asm
; Source    M   X   Instruction       Interpretation
81:F92E   8   8   PLP               ; Shown for a retained marker. Removal may leave X16. PLP restores both widths in either case.
```

### 81:F92F

Return to the veneer.

```asm
; Source    M   X   Instruction       Interpretation
81:F92F   8   8   RTL               ; Resume in bank $80 with byte widths.
```

### 81:F934

Initialize the resident phase and seed the side.

```asm
; Source    M   X   Instruction       Interpretation
81:F934  16   8   LDX #$02
81:F936  16   8   STX $01           ; Set phase two before taking the baseline.
81:F938  16   8   JSR $F96A         ; Compare integer coordinates along the selected axis.
81:F93B  16   8   BPL $81:F941      ; A nonnegative difference leaves the original side byte untouched. A fresh zero slot therefore keeps side zero.
81:F93D  16   8   LDX #$02
81:F93F  16   8   STX $02           ; A negative difference seeds side two. Continue immediately to the resident comparison.
```

### 81:F941

Enter the handler for the saved side.

```asm
; Source    M   X   Instruction       Interpretation
81:F941  16   8   LDX $02           ; Use the previous side byte as a byte displacement.
81:F943  16   8   JMP ($F946,X)     ; Tail jump. The eventual RTS returns to the post-action camera test at $81F924.
```

### 81:F94A

Backward crossing from the greater or equal side.

```asm
; Source    M   X   Instruction       Interpretation
81:F94A  16   8   JSR $F96A         ; Recompare the live player to the marker.
81:F94D  16   8   BPL $81:F95A      ; Remain on side zero while the difference has no sign bit.
81:F94F  16   8   LDX #$02
81:F951  16   8   STX $02           ; Commit side two with a single byte before acting.
81:F953  16   8   LDA $0B           ; The word fetch includes +$0C. After doubling, TAX keeps only the low byte.
81:F955  16   8   ASL A
81:F956  16   8   TAX
81:F957  16   8   JSR ($F976,X)     ; Call the backward action using twice the parameter as a byte displacement.
```

### 81:F95A

Finish the backward check.

```asm
; Source    M   X   Instruction       Interpretation
81:F95A  16   8   RTS               ; Unchanged-side widths shown. The return has no operands and also follows actions that changed M or X.
```

### 81:F95B

Forward crossing from the smaller side.

```asm
; Source    M   X   Instruction       Interpretation
81:F95B  16   8   JSR $F96A         ; Use the same axis test while side two is active.
81:F95E  16   8   BMI $81:F969      ; A negative difference retains side two. Zero takes the action.
81:F960  16   8   STZ $02           ; M16 makes this a word clear of both +$02 and +$03 before dispatch.
81:F962  16   8   LDA $0B
81:F964  16   8   ASL A
81:F965  16   8   TAX               ; Byte X takes the low eight bits of twice the parameter.
81:F966  16   8   JSR ($F98E,X)     ; Use the separate forward table. No index validation occurs here.
```

### 81:F969

Finish the forward check.

```asm
; Source    M   X   Instruction       Interpretation
81:F969  16   8   RTS               ; Unchanged-side widths shown. A completed action also reaches this operand-free return.
```

### 81:F96A

Compare player and marker using the parameter axis.

```asm
; Source    M   X   Instruction       Interpretation
81:F96A  16   8   LDX $0B           ; Read the raw parameter byte. All eighteen source records use $00 through $0B.
81:F96C  16   8   LDA $E45B,X       ; A word read starts at DBR:$E45B plus the unscaled parameter.
81:F96F  16   8   TAX               ; Byte X discards the adjacent table byte. Parameter zero yields eight for Y, all others yield five for X.
81:F970  16   8   LDA $0BA8,X       ; Fetch player integer Y at $0BB0 or X at $0BAD.
81:F973  16   8   CMP $00,X         ; Set N from the 16-bit difference player minus marker. The callers branch on N instead of carry.
81:F975  16   8   RTS
```

### 81:F9A6

Ignore the reverse shaft crossing.

```asm
; Source    M   X   Instruction       Interpretation
81:F9A6  16   8   RTS               ; The side already changed. There is no inverse camera transfer.
```

### 81:F9A7

Set the shaft destination and reposition the player.

```asm
; Source    M   X   Instruction       Interpretation
81:F9A7  16   8   LDA $1E4D
81:F9AA  16   8   STA $0000         ; Save the old foreground X at absolute $0000, outside the event direct page.
81:F9AD  16   8   LDA $1E50
81:F9B0  16   8   STA $0002         ; Save the old foreground Y at absolute $0002.
81:F9B3  16   8   LDA #$0100
81:F9B6  16   8   STA $1E4D         ; Set foreground camera X to 256.
81:F9B9  16   8   STA $1E6A         ; Use the same X for the paired camera word.
81:F9BC  16   8   STA $1E5E         ; Write the first horizontal bound pair.
81:F9BF  16   8   STA $1E60         ; Both members receive 256.
81:F9C2  16   8   STA $1E56         ; Write the other horizontal pair without changing the vertical limits.
81:F9C5  16   8   STA $1E58         ; The last of the horizontal bounds also receives 256.
81:F9C8  16   8   LDA #$0800
81:F9CB  16   8   STA $1E50         ; Set foreground camera Y to 2048.
81:F9CE  16   8   STA $1E6C         ; Copy Y into its paired camera word.
81:F9D1  16   8   LDA #$0380
81:F9D4  16   8   STA $1E90         ; Set background Y to 896.
81:F9D7  16   8   STA $1EAC         ; Mirror background Y.
81:F9DA  16   8   LDA #$0080
81:F9DD  16   8   STA $1E8D         ; Set background X to 128.
81:F9E0  16   8   STA $1EAA         ; Mirror background X.
81:F9E3  16   8   LDA $0BAD
81:F9E6  16   8   SEC
81:F9E7  16   8   SBC $0000
81:F9EA  16   8   ORA #$0100        ; OR $0100 into the player X displacement from the previous foreground camera.
81:F9ED  16   8   STA $0BAD         ; Store the integer result. The fractional byte is untouched.
81:F9F0  16   8   STA $0BCA         ; Update the comparison X word to match.
81:F9F3  16   8   LDA $0BB0
81:F9F6  16   8   SEC
81:F9F7  16   8   SBC $0002
81:F9FA  16   8   ORA #$0800        ; OR $0800 into the player Y displacement.
81:F9FD  16   8   STA $0BB0         ; Set the new integer Y.
81:FA00  16   8   STA $0BCC         ; Keep the comparison Y word aligned.
```

### 81:FA03

Translate eight $40-byte slots by addition.

```asm
; Source    M   X   Instruction       Interpretation
81:FA03  16   8   REP #$10
81:FA05  16  16   LDX #$1228        ; Word X starts at $1228. There is no occupancy check in this loop.
81:FA08  16  16   LDA $0005,X
81:FA0B  16  16   SEC
81:FA0C  16  16   SBC $0000
81:FA0F  16  16   CLC
81:FA10  16  16   ADC #$0100        ; Add 256 after subtracting the old camera X.
81:FA13  16  16   STA $0005,X       ; Write current integer X.
81:FA16  16  16   STA $0022,X       ; Duplicate it at slot +$22.
81:FA19  16  16   LDA $0008,X
81:FA1C  16  16   SEC
81:FA1D  16  16   SBC $0002
81:FA20  16  16   CLC
81:FA21  16  16   ADC #$0800        ; Add 2048 after subtracting the old camera Y.
81:FA24  16  16   STA $0008,X       ; Write current integer Y.
81:FA27  16  16   STA $0024,X       ; Duplicate it at slot +$24.
81:FA2A  16  16   TXA
81:FA2B  16  16   CLC
81:FA2C  16  16   ADC #$0040        ; Advance by 64 bytes.
81:FA2F  16  16   TAX
81:FA30  16  16   CMP #$1428
81:FA33  16  16   BCC $81:FA08      ; The last visited base is $13E8. Stop at $1428.
```

### 81:FA35

Relocate twelve $20-byte slots with the same OR operations used on the player.

```asm
; Source    M   X   Instruction       Interpretation
81:FA35  16  16   LDX #$0C98        ; Start at $0C98. No occupancy, ownership or parent condition is read.
81:FA38  16  16   LDA $0005,X
81:FA3B  16  16   SEC
81:FA3C  16  16   SBC $0000
81:FA3F  16  16   ORA #$0100        ; Set bit 8 of the X displacement.
81:FA42  16  16   STA $0005,X       ; Write current integer X.
81:FA45  16  16   STA $0022,X       ; Mirror X at +$22. With a $20 stride this falls in the next stride interval.
81:FA48  16  16   LDA $0008,X
81:FA4B  16  16   SEC
81:FA4C  16  16   SBC $0002
81:FA4F  16  16   ORA #$0800        ; Set bit 11 of the Y displacement.
81:FA52  16  16   STA $0008,X       ; Write current integer Y.
81:FA55  16  16   STA $0024,X       ; Mirror Y at +$24. The fraction fields are outside the current coordinate stores.
81:FA58  16  16   TXA
81:FA59  16  16   CLC
81:FA5A  16  16   ADC #$0020        ; Advance by $20 despite the stores at +$22 and +$24.
81:FA5D  16  16   TAX
81:FA5E  16  16   CMP #$0E18
81:FA61  16  16   BCC $81:FA38      ; Continue below $0E18. The last base is $0DF8, so the final mirrors are $0E1A and $0E1C.
81:FA63  16  16   SEP #$10          ; Restore byte indexes before returning.
81:FA65  16   8   RTS
```

### 81:FA66

Enable the stage 02 foreground composition.

```asm
; Source    M   X   Instruction       Interpretation
81:FA66  16   8   SEP #$30          ; Narrow A and indexes for four separate byte writes.
81:FA68   8   8   LDA #$13
81:FA6A   8   8   STA $00C0         ; Set the main-screen layer mask.
81:FA6D   8   8   LDA #$10
81:FA6F   8   8   STA $00C1         ; Set the sub-screen layer mask.
81:FA72   8   8   LDA #$02
81:FA74   8   8   STA $00C9         ; Choose the sub-screen operand source.
81:FA77   8   8   LDA #$4B
81:FA79   8   8   STA $00CA         ; Set the color math operation and participating layers.
81:FA7C   8   8   RTS
```

### 81:FC24

Enable the stage 11 fortress composition.

```asm
; Source    M   X   Instruction       Interpretation
81:FC24  16   8   SEP #$30          ; Narrow A and indexes for four separate byte writes.
81:FC26   8   8   LDA #$17
81:FC28   8   8   STA $00C0         ; Set the main-screen layer mask.
81:FC2B   8   8   LDA #$15
81:FC2D   8   8   STA $00C1         ; Set the sub-screen layer mask.
81:FC30   8   8   LDA #$02
81:FC32   8   8   STA $00C9         ; Choose the sub-screen operand source.
81:FC35   8   8   LDA #$7F
81:FC37   8   8   STA $00CA         ; Set the color math operation and participating layers.
81:FC3A   8   8   RTS
```

### 81:FA7D

Restore the stage 02 foreground settings.

```asm
; Source    M   X   Instruction       Interpretation
81:FA7D  16   8   SEP #$30
81:FA7F   8   8   LDA #$17
81:FA81   8   8   STA $00C0         ; Restore the main-screen mask to $17.
81:FA84   8   8   STZ $00C1         ; Clear the sub-screen layer mask.
81:FA87   8   8   STZ $00C9         ; Clear the operand selection byte.
81:FA8A   8   8   STZ $00CA         ; Clear the color math byte.
81:FA8D   8   8   RTS
```

### 81:FC3B

Disable the stage 11 fortress composition.

```asm
; Source    M   X   Instruction       Interpretation
81:FC3B  16   8   SEP #$30
81:FC3D   8   8   STZ $00C1         ; Clear the sub-screen mask and leave the main-screen mask untouched.
81:FC40   8   8   STZ $00CA         ; Clear color math before the source selection.
81:FC43   8   8   STZ $00C9         ; Clear the operand selector.
81:FC46   8   8   RTS
```

### 81:FA8E

Remove all occupied slots matching item 0E.

```asm
; Source    M   X   Instruction       Interpretation
81:FA8E  16   8   REP #$30          ; Widen A and both indexes to inspect slot words.
81:FA90  16  16   LDX #$1628        ; Scan from $1628 up in ascending order.
81:FA93  16  16   LDA $0000,X
81:FA96  16  16   BEQ $81:FAA9      ; Skip a slot whose first word is zero.
81:FA98  16  16   LDA $000A,X
81:FA9B  16  16   AND #$00FF        ; Extract only the ID byte at +$0A, ignoring the subtype at +$0B.
81:FA9E  16  16   CMP #$000E
81:FAA1  16  16   BNE $81:FAA9      ; Keep slots with any other ID.
81:FAA3  16  16   STZ $0000,X       ; Clear status and phase as a word.
81:FAA6  16  16   STZ $0002,X       ; Also clear the next two bytes. No placement link is followed.
81:FAA9  16  16   TXA
81:FAAA  16  16   CLC
81:FAAB  16  16   ADC #$0030        ; Advance by $30 bytes.
81:FAAE  16  16   TAX
81:FAAF  16  16   CMP #$1928
81:FAB2  16  16   BCC $81:FA93      ; Continue while X is below $1928, even after finding a match.
81:FAB4  16  16   RTS
```

### 81:FAB5

Suppress a duplicate group of item 0E.

```asm
; Source    M   X   Instruction       Interpretation
81:FAB5  16   8   REP #$30          ; Use word A and indexes for the full occupancy and ID checks.
81:FAB7  16  16   LDX #$1628        ; Start at the first of sixteen slots.
81:FABA  16  16   LDA $0000,X
81:FABD  16  16   BEQ $81:FACB      ; A zero first word skips the ID comparison.
81:FABF  16  16   LDA $000A,X
81:FAC2  16  16   AND #$00FF        ; Ignore subtype by masking to the low byte.
81:FAC5  16  16   CMP #$000E
81:FAC8  16  16   BNE $81:FACB      ; Continue scanning on a different ID.
81:FACA  16  16   RTS               ; One occupied matching slot is sufficient to suppress the entire group, even after partial allocation.
```

### 81:FACB

Complete the duplicate search and prepare item 0E in descending order.

```asm
; Source    M   X   Instruction       Interpretation
81:FACB  16  16   TXA
81:FACC  16  16   CLC
81:FACD  16  16   ADC #$0030        ; Advance by one $30-byte slot.
81:FAD0  16  16   TAX
81:FAD1  16  16   CMP #$1928
81:FAD4  16  16   BCC $81:FABA      ; Check every slot below $1928 before creating the first item.
81:FAD6  16  16   LDY #$0009        ; Start at index 9 for a maximum of 10 allocations.
81:FAD9  16  16   SEP #$30          ; Set M8 and X8 before the first call. The allocator returns X16.
```

### 81:FADB

Request the first available slot for item 0E.

```asm
; Source    M   X   Instruction       Interpretation
81:FADB   8   8   JSL $8282B9       ; First entry shown. Loop reentry has X16. The allocator forces both widths to 16 and preserves Y.
```

### 81:FADF

Commit the allocated item 0E and repeat until complete or full.

```asm
; Source    M   X   Instruction       Interpretation
81:FADF   8  16   BNE $81:FAF6      ; Nonzero signals exhaustion. Stop immediately and keep any earlier group members.
81:FAE1   8  16   INC $0000,X       ; Mark only the low status byte of the selected free word.
81:FAE4   8  16   LDA #$0E
81:FAE6   8  16   STA $000A,X       ; Write ID 0E at +$0A.
81:FAE9   8  16   TYA               ; Take the low byte of Y.
81:FAEA   8  16   CMP #$06
81:FAEC   8  16   BCC $81:FAF0      ; Indices zero through five are stored unchanged.
81:FAEE   8  16   ORA #$80          ; Set the high bit on indices six through nine.
81:FAF0   8  16   STA $000B,X       ; Write the item parameter to the new slot.
81:FAF3   8  16   DEY               ; Decrement the 16-bit Y index preserved across allocation.
81:FAF4   8  16   BPL $81:FADB      ; Repeat through index zero. The underflow to $FFFF terminates the loop.
81:FAF6   8  16   RTS
```

### 81:FB33

Remove all occupied slots matching item 0F.

```asm
; Source    M   X   Instruction       Interpretation
81:FB33  16   8   REP #$30          ; Widen A and both indexes to inspect slot words.
81:FB35  16  16   LDX #$1628        ; Scan from $1628 up in ascending order.
81:FB38  16  16   LDA $0000,X
81:FB3B  16  16   BEQ $81:FB4E      ; Skip a slot whose first word is zero.
81:FB3D  16  16   LDA $000A,X
81:FB40  16  16   AND #$00FF        ; Extract only the ID byte at +$0A, ignoring the subtype at +$0B.
81:FB43  16  16   CMP #$000F
81:FB46  16  16   BNE $81:FB4E      ; Keep slots with any other ID.
81:FB48  16  16   STZ $0000,X       ; Clear status and phase as a word.
81:FB4B  16  16   STZ $0002,X       ; Also clear the next two bytes. No placement link is followed.
81:FB4E  16  16   TXA
81:FB4F  16  16   CLC
81:FB50  16  16   ADC #$0030        ; Advance by $30 bytes.
81:FB53  16  16   TAX
81:FB54  16  16   CMP #$1928
81:FB57  16  16   BCC $81:FB38      ; Continue while X is below $1928, even after finding a match.
81:FB59  16  16   RTS
```

### 81:FAF7

Suppress a duplicate group of item 0F.

```asm
; Source    M   X   Instruction       Interpretation
81:FAF7  16   8   REP #$30          ; Use word A and indexes for the full occupancy and ID checks.
81:FAF9  16  16   LDX #$1628        ; Start at the first of sixteen slots.
81:FAFC  16  16   LDA $0000,X
81:FAFF  16  16   BEQ $81:FB0D      ; A zero first word skips the ID comparison.
81:FB01  16  16   LDA $000A,X
81:FB04  16  16   AND #$00FF        ; Ignore subtype by masking to the low byte.
81:FB07  16  16   CMP #$000F
81:FB0A  16  16   BNE $81:FB0D      ; Continue scanning on a different ID.
81:FB0C  16  16   RTS               ; One occupied matching slot is sufficient to suppress the entire group, even after partial allocation.
```

### 81:FB0D

Complete the duplicate search and prepare item 0F in descending order.

```asm
; Source    M   X   Instruction       Interpretation
81:FB0D  16  16   TXA
81:FB0E  16  16   CLC
81:FB0F  16  16   ADC #$0030        ; Advance by one $30-byte slot.
81:FB12  16  16   TAX
81:FB13  16  16   CMP #$1928
81:FB16  16  16   BCC $81:FAFC      ; Check every slot below $1928 before creating the first item.
81:FB18  16  16   LDY #$000B        ; Start at index 11 for a maximum of 12 allocations.
81:FB1B  16  16   SEP #$30          ; Set M8 and X8 before the first call. The allocator returns X16.
```

### 81:FB1D

Request the first available slot for item 0F.

```asm
; Source    M   X   Instruction       Interpretation
81:FB1D   8   8   JSL $8282B9       ; First entry shown. Loop reentry has X16. The allocator forces both widths to 16 and preserves Y.
```

### 81:FB21

Commit the allocated item 0F and repeat until complete or full.

```asm
; Source    M   X   Instruction       Interpretation
81:FB21   8  16   BNE $81:FB32      ; Nonzero signals exhaustion. Stop immediately and keep any earlier group members.
81:FB23   8  16   INC $0000,X       ; Mark only the low status byte of the selected free word.
81:FB26   8  16   LDA #$0F
81:FB28   8  16   STA $000A,X       ; Write ID 0F at +$0A.
81:FB2B   8  16   TYA               ; Pass the descending index from eleven through zero directly.
81:FB2C   8  16   STA $000B,X       ; Write the item parameter to the new slot.
81:FB2F   8  16   DEY               ; Decrement the 16-bit Y index preserved across allocation.
81:FB30   8  16   BPL $81:FB1D      ; Repeat through index zero. The underflow to $FFFF terminates the loop.
81:FB32   8  16   RTS
```

### 81:FB98

Remove all occupied slots matching item 13.

```asm
; Source    M   X   Instruction       Interpretation
81:FB98  16   8   REP #$30          ; Widen A and both indexes to inspect slot words.
81:FB9A  16  16   LDX #$1628        ; Scan from $1628 up in ascending order.
81:FB9D  16  16   LDA $0000,X
81:FBA0  16  16   BEQ $81:FBB3      ; Skip a slot whose first word is zero.
81:FBA2  16  16   LDA $000A,X
81:FBA5  16  16   AND #$00FF        ; Extract only the ID byte at +$0A, ignoring the subtype at +$0B.
81:FBA8  16  16   CMP #$0013
81:FBAB  16  16   BNE $81:FBB3      ; Keep slots with any other ID.
81:FBAD  16  16   STZ $0000,X       ; Clear status and phase as a word.
81:FBB0  16  16   STZ $0002,X       ; Also clear the next two bytes. No placement link is followed.
81:FBB3  16  16   TXA
81:FBB4  16  16   CLC
81:FBB5  16  16   ADC #$0030        ; Advance by $30 bytes.
81:FBB8  16  16   TAX
81:FBB9  16  16   CMP #$1928
81:FBBC  16  16   BCC $81:FB9D      ; Continue while X is below $1928, even after finding a match.
81:FBBE  16  16   RTS
```

### 81:FB5A

Suppress a duplicate group of item 13.

```asm
; Source    M   X   Instruction       Interpretation
81:FB5A  16   8   REP #$30          ; Use word A and indexes for the full occupancy and ID checks.
81:FB5C  16  16   LDX #$1628        ; Start at the first of sixteen slots.
81:FB5F  16  16   LDA $0000,X
81:FB62  16  16   BEQ $81:FB70      ; A zero first word skips the ID comparison.
81:FB64  16  16   LDA $000A,X
81:FB67  16  16   AND #$00FF        ; Ignore subtype by masking to the low byte.
81:FB6A  16  16   CMP #$0013
81:FB6D  16  16   BNE $81:FB70      ; Continue scanning on a different ID.
81:FB6F  16  16   RTS               ; One occupied matching slot is sufficient to suppress the entire group, even after partial allocation.
```

### 81:FB70

Complete the duplicate search and prepare item 13 in descending order.

```asm
; Source    M   X   Instruction       Interpretation
81:FB70  16  16   TXA
81:FB71  16  16   CLC
81:FB72  16  16   ADC #$0030        ; Advance by one $30-byte slot.
81:FB75  16  16   TAX
81:FB76  16  16   CMP #$1928
81:FB79  16  16   BCC $81:FB5F      ; Check every slot below $1928 before creating the first item.
81:FB7B  16  16   LDY #$0006        ; Start at index 6 for a maximum of 7 allocations.
81:FB7E  16  16   SEP #$30          ; Set M8 and X8 before the first call. The allocator returns X16.
```

### 81:FB80

Request the first available slot for item 13.

```asm
; Source    M   X   Instruction       Interpretation
81:FB80   8   8   JSL $8282B9       ; First entry shown. Loop reentry has X16. The allocator forces both widths to 16 and preserves Y.
```

### 81:FB84

Commit the allocated item 13 and repeat until complete or full.

```asm
; Source    M   X   Instruction       Interpretation
81:FB84   8  16   BNE $81:FB97      ; Nonzero signals exhaustion. Stop immediately and keep any earlier group members.
81:FB86   8  16   INC $0000,X       ; Mark only the low status byte of the selected free word.
81:FB89   8  16   LDA #$13
81:FB8B   8  16   STA $000A,X       ; Write ID 13 at +$0A.
81:FB8E   8  16   LDA $E467,Y       ; Use the seven bytes at $86E467 in reverse order.
81:FB91   8  16   STA $000B,X       ; Write the item parameter to the new slot.
81:FB94   8  16   DEY               ; Decrement the 16-bit Y index preserved across allocation.
81:FB95   8  16   BPL $81:FB80      ; Repeat through index zero. The underflow to $FFFF terminates the loop.
81:FB97   8  16   RTS
```

### 81:FBFD

Remove all occupied slots matching item 14.

```asm
; Source    M   X   Instruction       Interpretation
81:FBFD  16   8   REP #$30          ; Widen A and both indexes to inspect slot words.
81:FBFF  16  16   LDX #$1628        ; Scan from $1628 up in ascending order.
81:FC02  16  16   LDA $0000,X
81:FC05  16  16   BEQ $81:FC18      ; Skip a slot whose first word is zero.
81:FC07  16  16   LDA $000A,X
81:FC0A  16  16   AND #$00FF        ; Extract only the ID byte at +$0A, ignoring the subtype at +$0B.
81:FC0D  16  16   CMP #$0014
81:FC10  16  16   BNE $81:FC18      ; Keep slots with any other ID.
81:FC12  16  16   STZ $0000,X       ; Clear status and phase as a word.
81:FC15  16  16   STZ $0002,X       ; Also clear the next two bytes. No placement link is followed.
81:FC18  16  16   TXA
81:FC19  16  16   CLC
81:FC1A  16  16   ADC #$0030        ; Advance by $30 bytes.
81:FC1D  16  16   TAX
81:FC1E  16  16   CMP #$1928
81:FC21  16  16   BCC $81:FC02      ; Continue while X is below $1928, even after finding a match.
81:FC23  16  16   RTS
```

### 81:FBBF

Suppress a duplicate group of item 14.

```asm
; Source    M   X   Instruction       Interpretation
81:FBBF  16   8   REP #$30          ; Use word A and indexes for the full occupancy and ID checks.
81:FBC1  16  16   LDX #$1628        ; Start at the first of sixteen slots.
81:FBC4  16  16   LDA $0000,X
81:FBC7  16  16   BEQ $81:FBD5      ; A zero first word skips the ID comparison.
81:FBC9  16  16   LDA $000A,X
81:FBCC  16  16   AND #$00FF        ; Ignore subtype by masking to the low byte.
81:FBCF  16  16   CMP #$0014
81:FBD2  16  16   BNE $81:FBD5      ; Continue scanning on a different ID.
81:FBD4  16  16   RTS               ; One occupied matching slot is sufficient to suppress the entire group, even after partial allocation.
```

### 81:FBD5

Complete the duplicate search and prepare item 14 in descending order.

```asm
; Source    M   X   Instruction       Interpretation
81:FBD5  16  16   TXA
81:FBD6  16  16   CLC
81:FBD7  16  16   ADC #$0030        ; Advance by one $30-byte slot.
81:FBDA  16  16   TAX
81:FBDB  16  16   CMP #$1928
81:FBDE  16  16   BCC $81:FBC4      ; Check every slot below $1928 before creating the first item.
81:FBE0  16  16   LDY #$0002        ; Start at index 2 for a maximum of 3 allocations.
81:FBE3  16  16   SEP #$30          ; Set M8 and X8 before the first call. The allocator returns X16.
```

### 81:FBE5

Request the first available slot for item 14.

```asm
; Source    M   X   Instruction       Interpretation
81:FBE5   8   8   JSL $8282B9       ; First entry shown. Loop reentry has X16. The allocator forces both widths to 16 and preserves Y.
```

### 81:FBE9

Commit the allocated item 14 and repeat until complete or full.

```asm
; Source    M   X   Instruction       Interpretation
81:FBE9   8  16   BNE $81:FBFC      ; Nonzero signals exhaustion. Stop immediately and keep any earlier group members.
81:FBEB   8  16   INC $0000,X       ; Mark only the low status byte of the selected free word.
81:FBEE   8  16   LDA #$14
81:FBF0   8  16   STA $000A,X       ; Write ID 14 at +$0A.
81:FBF3   8  16   LDA $E46E,Y       ; Use the three bytes at $86E46E in reverse order, retaining their high bits.
81:FBF6   8  16   STA $000B,X       ; Write the item parameter to the new slot.
81:FBF9   8  16   DEY               ; Decrement the 16-bit Y index preserved across allocation.
81:FBFA   8  16   BPL $81:FBE5      ; Repeat through index zero. The underflow to $FFFF terminates the loop.
81:FBFC   8  16   RTS
```

### 82:82B9

Find the first free item slot without changing the group counter.

```asm
; Source    M   X   Instruction       Interpretation
82:82B9   8   8   REP #$30          ; Widen A and both indexes even when reentered with X16.
82:82BB  16  16   LDX #$1628        ; Start each request at $1628.
82:82BE  16  16   LDA $0000,X
82:82C1  16  16   BEQ $82:833B      ; A zero first word branches to the success return with the slot address still in X.
82:82C3  16  16   TXA
82:82C4  16  16   CLC
82:82C5  16  16   ADC #$0030        ; Otherwise advance by $30.
82:82C8  16  16   TAX
82:82C9  16  16   CPX #$1928
82:82CC  16  16   BCC $82:82BE      ; Check sixteen slots, ending before $1928.
82:82CE  16  16   SEP #$20          ; Select byte A. The index registers remain 16-bit.
82:82D0   8  16   LDA #$01          ; Return one and clear Z to indicate exhaustion.
82:82D2   8  16   RTL
```

### 82:833B

Return the candidate slot.

```asm
; Source    M   X   Instruction       Interpretation
82:833B  16  16   SEP #$22          ; Set M and Z. The caller sees success and a 16-bit X, with Y unchanged.
82:833D   8  16   RTL
```

### 82:806E

Check the marker against a 384 by 352 pixel retention rectangle.

```asm
; Source    M   X   Instruction       Interpretation
82:806E  16   8   REP #$20          ; Use word A regardless of the final action width. No index operand is used.
82:8070  16   8   SEC
82:8071  16   8   LDA $05
82:8073  16   8   SBC $1E4D         ; Subtract the post-action foreground camera X from the marker X.
82:8076  16   8   CLC
82:8077  16   8   ADC #$0040
82:807A  16   8   CMP #$0180        ; The biased horizontal difference must be strictly below 384 as an unsigned word.
82:807D  16   8   BCS $82:808C      ; On horizontal failure skip Y and retain carry set.
82:807F  16   8   SEC
82:8080  16   8   LDA $08
82:8082  16   8   SBC $1E50         ; Subtract the current foreground camera Y.
82:8085  16   8   CLC
82:8086  16   8   ADC #$0040
82:8089  16   8   CMP #$0160        ; Unsigned difference plus 64 must be below 352. The retained relative Y range is -64 through 287.
82:808C  16   8   SEP #$20          ; Restore byte A and preserve carry for the caller.
82:808E   8   8   RTL
```

### 82:8387

Release the placement claim and reset the local event.

```asm
; Source    M   X   Instruction       Interpretation
82:8387   8   8   SEP #$20
82:8389   8   8   REP #$10          ; Use word indexes for the placement address, even if the action returned in byte mode.
82:838B   8  16   LDX $0C           ; Load a word pointing to the admission byte in bank $7E.
82:838D   8  16   BEQ $82:8398      ; A null link bypasses the WRAM write.
82:838F   8  16   PHB
82:8390   8  16   LDA #$7E
82:8392   8  16   PHA
82:8393   8  16   PLB               ; Temporarily select DBR $7E.
82:8394   8  16   STZ $0000,X       ; Clear one placement byte so the scanner can admit it again.
82:8397   8  16   PLB               ; Restore the previous data bank.
82:8398   8  16   REP #$20
82:839A  16  16   STZ $00           ; Clear status and phase in this event direct page.
82:839C  16  16   STZ $02           ; Clear the side and adjacent byte.
82:839E  16  16   STZ $0E           ; Clear the final word at +$0E. Coordinates and the link are outside these stores.
82:83A0  16  16   SEP #$20          ; Return with M8 and X16 before the event restores its saved status.
82:83A2   8  16   RTL
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/parity/native-code/x1/x1-camera-lock.md`
- `docs/parity/native-code/x1/x1-proximity.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp/Engine/Entities/Triggers/PlayerCrossingTrigger.cs`
- `XSharp/Engine/Entities/Triggers/SplitterTrigger.cs`
- `XSharp/Engine/Entities/Triggers/SceneTransferTrigger.cs`
- `XSharp/Engine/Entities/Triggers/ForegroundBlendTrigger.cs`
- `tools/levels/hooks/x1_crossings.py`
- `tools/levels/hooks/X1/05/Crossings.lua`
- `tools/parity/test_x1_motion_rows.py`

## Open questions

- Static X1 USA 1.0 only. The normal and restricted passes have different status gates. Exact scanner scheduling, slot contention in live play and other revisions were not measured. The table interpretation assumes DBR $86 as established at reset.
- PlayerCrossingTrigger observes the player before proximity retirement and SplitterTrigger seeds its first observation. The native subtraction uses the word sign bit. Equivalence for very distant coordinates, wraparound or stale nonzero state at activation was not established.
- SceneTransferTrigger translates the player and independent live player weapons by the camera delta. Native code loops over two fixed slot ranges without checking occupancy and uses OR for the player and the second range. For an X displacement of $0100, OR with $0100 gives $0100 while addition gives $0200. Whether such offsets occur on an active transfer remains unverified.
- The crossing hook and stage scripts address groups by target name. The ROM uses first-free slots, stops immediately on exhaustion and suppresses creation if any matching ID exists. Partial group behavior, later item initialization and composition timing have no dynamic comparison here.
