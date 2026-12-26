# X3 — Pause weapon row selection and four queued updates

X3 USA SHA-1 B226F7EC59283B05C1E276E2F433893F45027CAC. All three verified $00:C80C calls use JSR in program bank $00 with M8/X8, menu D = $1ED8 and DBR $06. Bank $80 is a byte mirror. The service reads the current even cursor at +$0A and appends a meter record, a variable-length label record and two related icon records to the queue at $0600. It does not change the cursor, spend energy or equip a weapon. The former-row service at $00:C7E8 instead reads +$36 and uses different attributes. If Q is the initial byte at $00A5 and L is the count of nonzero label entries, the selected-row service finishes with $00A5 = Q + 42 + 2L modulo 256. A = $28, X = mapped even row displacement, Y = Q + 26 + 2L modulo 256. D, DBR and both byte widths are restored. The N and Z flags are clear. Carry and overflow are from the final byte addition of $10 to Y in binary mode. No caller branches on these results. X3PauseMenuRaster.Bar and LabelAndIcon use the same seven four-unit groups, selected and inactive attributes, and row displacement divided by two. An independent arithmetic check matched the meter levels for all 32 masked values. Applying the reviewed cursor decisions to 270 existing mapped-input cases predicted 90 visits to $C7A9, 12 to $C85F and five to $C94A with no destination mismatches. These counts come from a fixture calculation without observing executed calls.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Menu D = $1ED8 | +$01 | 1 | Lifecycle at $1ED9. Offset two selects active processing. | `00:C5D6`, `00:C5D8`, `00:C70D` |
| Menu D = $1ED8 | +$02 | 1 | Panel at $1EDA. Zero selects weapons, two reserves and four exit. Both return callers explicitly set zero after the row operation. | `00:C710`, `00:C7D8`, `00:C862`, `00:C878`, `00:C94D`, `00:C968` |
| Menu D = $1ED8 | +$03 | 1 | Nested action at $1EDB. Reserve navigation uses zero. Leaving a panel clears this field. | `00:C830`, `00:C832`, `00:C87A`, `00:C96A` |
| Menu D = $1ED8 | +$0A | 1 | Current even offset at $1EE2. Zero denotes buster, $02..$12 nine ordinary slots, $14 normally excluded, $16..$1C reserves and $1E exit. The row helper expects only the weapon subset. | `00:C651`, `00:C79D`, `00:C80C`, `00:C85D`, `00:C948` |
| Menu D = $1ED8 | +$28 | 1 | Remembered even weapon cursor at $1F00 for returning from either side panel. | `00:C7B7`, `00:C7CD`, `00:C85B`, `00:C946` |
| Menu D = $1ED8 | +$35 | 1 | Opening selection at $1F0D, distinct from the side-panel return cursor. | `00:C653` |
| Menu D = $1ED8 | +$36 | 1 | Former cursor at $1F0E. Holds a weapon on vertical movement or a tank on reserve departure. | `00:C760`, `00:C7E8`, `00:C83E`, `00:C87C` |
| Low WRAM | $0000 | 1 | Absolute scratch. Meter amount saved before X becomes a counter. Zeroed later as the low byte of the icon attribute mask. | `00:D2DB`, `00:D30B`, `00:D3CC`, `00:D3F4` |
| Low WRAM | $0001 | 1 | Current attribute byte for label or icon. Reloaded as the final A. | `00:D374`, `00:D3A4`, `00:D3C9`, `00:D411` |
| Low WRAM | $0002 | 1 | Remaining meter positions, then label record start. | `00:D310`, `00:D332`, `00:D37B`, `00:D3B9` |
| Low WRAM | $0003 | 1 | Label word count, doubled to obtain the payload length. | `00:D37E`, `00:D3AD`, `00:D3BC`, `00:D3C0` |
| Low WRAM | $0004 | 1 | Meter attribute saved for all nine payload words. | `00:D2D8`, `00:D2FC`, `00:D325`, `00:D35F`, `00:D36F` |
| Low WRAM | $0010 | 2 | Meter byte offset in the low byte, later a full bank-$06 indirect source address. Temporarily setting D to zero lets ($10),Y use it. | `00:D308`, `00:D32B`, `00:D391`, `00:D398`, `00:D39D` |
| Low WRAM | $00A5 | 1 | Queue byte offset. Each selected or former weapon appends 22 bytes, then 4 + twice label count, then 16. The exit variant omits the 22-byte meter. | `00:D2DE`, `00:D36B`, `00:D3B6`, `00:D3CF`, `00:D40E` |
| Low WRAM | $0A0B | 1 | Equipped weapon offset used at opening. The three selected-row paths read the menu copy and do not update this byte. | `00:C64E`, `00:C651` |
| Low WRAM | $0A13 | 1 | High mapped input byte. Bit masks one and two select Right and Left, four and eight Down and Up, $10 Start. | `00:C6E0`, `00:C762`, `00:C765`, `00:C783`, `00:C845`, `00:C852`, `00:C93F`, `00:C951` |
| Low WRAM | $1FB7 | 4 | Reserve ownership in bit 7. The fourth byte at $1FBA overlaps the base of the indexed weapon calculation, so cursor zero bypasses the indexed energy read. | `00:C7B2`, `00:C80C`, `00:C813`, `00:C886`, `00:C955` |
| Low WRAM | $1FBC | 19 | From $1FBC through $1FCE, probe every second byte. The even cursor is added to $1FBA. Bit 6 admits a candidate, bits 0..4 supply the displayed amount. The tenth probe is normally unavailable. | `00:C5CA`, `00:C77C`, `00:C798`, `00:C817`, `00:C81A` |
| Queue record | +$00 | 1 | Control byte $80 per record. Header offsets are relative to $0600 plus the current queue index. | `00:D2E3`, `00:D383`, `00:D3D4`, `00:D3D7` |
| Queue record | +$01 | 2 | Little-endian destination word. The second icon destination is the first plus $20. | `00:D2EE`, `00:D2F4`, `00:D38B`, `00:D3E7`, `00:D3EE` |
| Queue record | +$03 | 1 | Payload length in bytes, excluding this four-byte header. Meter $12, label twice the count, each icon record four. | `00:D2E8`, `00:D3C0`, `00:D3DC`, `00:D3DF` |
| Queue record | +$04 | 2 | First attributed word. Each successive payload element steps by two bytes. | `00:D2F9`, `00:D2FF`, `00:D3A1`, `00:D3A7`, `00:D3F7` |
| ROM bank $06 | $9F65 | 11 | One-byte remap from cursor divided by two to an even table displacement. Slot zero maps to $14. Slots 1..9 map to twice (slot minus one). Slot ten repeats $10. Exit uses fixed $16 without a lookup. | `00:C7F9`, `00:C81D`, `00:C978`, `00:C987` |
| ROM bank $06 | $9FAA | 22 | Meter destinations, word indexed by the mapped byte displacement. Maximum weapon displacement $14. | `00:D2EB`, `00:D2F1` |
| ROM bank $06 | $9FC0 | 24 | Icon destination words. $16 selects the exit pair. | `00:D3E4`, `00:D3EB` |
| ROM bank $06 | $9FD8 | 24 | Label destination words, two bytes per row. | `00:D388` |
| ROM bank $06 | $9FF0 | 24 | Base words for the two icon records, indexed by even offset. | `00:D3F1`, `00:D3F4` |
| ROM bank $06 | $A010 | 24 | Source address words for the variable-length records. The reviewed callers select even offsets zero through $10, then $14 and $16. Displacement $12 is outside those paths. | `00:D38E`, `00:D391`, `00:D39D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:C5E2` | `D6 C6` | `00` | `00:C6D6` | `00:C5D8` | JSR in bank $00, word at $C5E0 + $02. Active lifecycle checks page transitions and Start before ordinary panel navigation. |
| `00:C715` | `5E C7` | `00` | `00:C75E` | `00:C712` | JMP in bank $00, word at $C715 + $00. Weapon panel saves the old even offset and prioritizes Down. |
| `00:C717` | `30 C8` | `00` | `00:C830` | `00:C712` | JMP in bank $00, word at $C715 + $02. Reserve panel routes only its navigation phase to the return path. |
| `00:C719` | `3F C9` | `00` | `00:C93F` | `00:C712` | JMP in bank $00, word at $C715 + $04. Caller three restores a weapon from the exit panel. |
| `00:C838` | `3C C8` | `00` | `00:C83C` | `00:C832` | JSR in bank $00, word at $C838 + $00. Reserve input preserves the old tank cursor. |
| `00:C824` | `D7 D2` | `00` | `00:D2D7` | `00:C823` | Append the 22-byte meter using A = $30, preserving X. |
| `00:C829` | `73 D3` | `00` | `00:D373` | `00:C828` | Append the label using A = $30, preserving X and D. |
| `00:C82E` | `C9 D3` | `00` | `00:D3C9` | `00:C82D` | Tail-jump to the two-record writer. Its RTS consumes the original JSR return address. |
| `00:C800` | `D7 D2` | `00` | `00:D2D7` | `00:C7FF` | Append the old meter with $3C. |
| `00:C805` | `73 D3` | `00` | `00:D373` | `00:C804` | Append the old label with $3C. |
| `00:C80A` | `C9 D3` | `00` | `00:D3C9` | `00:C809` | Tail-jump to append both old icon records with $34. |
| `00:C6D7` | `6E CD` | `00` | `00:CD6E` | `00:C6D6` | Run the menu update. |
| `00:C6DA` | `2B C7` | `00` | `00:C72B` | `00:C6D9` | Check page-transition requests. |
| `00:C6F4` | `F4 CE` | `00` | `00:CEF4` | `00:C6F3` | Test exit eligibility. |
| `00:C6FD` | `2B 80 01` | encoded | `01:802B` | `00:C6FC` | Request the confirmation command. |
| `00:C708` | `6E 81` | `00` | `00:816E` | `00:C707` | Call the transition service. |
| `00:C776` | `E5 C7` | `00` | `00:C7E5` | `00:C775` | A full circuit does not append a selection pair. |
| `00:C792` | `E5 C7` | `00` | `00:C7E5` | `00:C791` | Returning to the old cursor skips redraw. |
| `00:C7A1` | `C3 B6 04` | encoded | `04:B6C3` | `00:C7A0` | Pass its even byte offset to the preview service in A. |
| `00:C7A7` | `E8 C7` | `00` | `00:C7E8` | `00:C7A6` | Append the former row from +$36 using inactive attributes. |
| `00:C7AA` | `0C C8` | `00` | `00:C80C` | `00:C7A9` | Append the selected row from +$0A. |
| `00:C7BC` | `15 D4` | `00` | `00:D415` | `00:C7BB` | Highlight the reserve label. |
| `00:C7C3` | `E9 C8` | `00` | `00:C8E9` | `00:C7C2` | Highlight it. |
| `00:C7D4` | `87 C9` | `00` | `00:C987` | `00:C7D3` | Highlight the exit row. |
| `00:C7DD` | `E8 C7` | `00` | `00:C7E8` | `00:C7DC` | Redraw only the former weapon. |
| `00:C7E2` | `2B 80 01` | encoded | `01:802B` | `00:C7E1` | Submit the command. |
| `00:C7E6` | `2E CF` | `00` | `00:CF2E` | `00:C7E5` | Tail-jump to the common panel update. |
| `00:C836` | `2E CF` | `00` | `00:CF2E` | `00:C835` | Both return here for the common update. |
| `00:C860` | `0C C8` | `00` | `00:C80C` | `00:C85F` | Append the selected weapon row. |
| `00:C874` | `87 C9` | `00` | `00:C987` | `00:C873` | Highlight exit. |
| `00:C87D` | `D1 C8` | `00` | `00:C8D1` | `00:C87C` | Redraw the former tank from +$36. |
| `00:C882` | `15 D4` | `00` | `00:D415` | `00:C881` | Deactivate the reserve label. |
| `00:C893` | `D1 C8` | `00` | `00:C8D1` | `00:C892` | Deactivate old reserve. |
| `00:C896` | `E9 C8` | `00` | `00:C8E9` | `00:C895` | Activate new reserve. |
| `00:C89B` | `2B 80 01` | encoded | `01:802B` | `00:C89A` | Submit the movement command. |
| `00:C94B` | `0C C8` | `00` | `00:C80C` | `00:C94A` | Append its active row, also reached via $C958. |
| `00:C95F` | `E9 C8` | `00` | `00:C8E9` | `00:C95E` | Highlight the first reserve. |
| `00:C964` | `15 D4` | `00` | `00:D415` | `00:C963` | Highlight the reserve label. |
| `00:C96D` | `78 C9` | `00` | `00:C978` | `00:C96C` | Deactivate the old exit row. |
| `00:C972` | `2B 80 01` | encoded | `01:802B` | `00:C971` | Submit the movement command. |
| `00:C976` | `2E CF` | `00` | `00:CF2E` | `00:C975` | Continue through the common update. |
| `00:C97D` | `73 D3` | `00` | `00:D373` | `00:C97C` | Append the inactive label directly without a weapon meter. |
| `00:C982` | `C9 D3` | `00` | `00:D3C9` | `00:C981` | Append both inactive icon records and return here. |
| `00:C98C` | `73 D3` | `00` | `00:D373` | `00:C98B` | Append the active label without reading weapon energy. |
| `00:C991` | `C9 D3` | `00` | `00:D3C9` | `00:C990` | Append both active icon records as a subroutine. |
| `06:A010` | `28 A0` | `06` | `06:A028` | `00:D38E` | DBR $06 stream pointer, even displacement $00. The service copies this word to absolute $0010 and follows it with D zero. |
| `06:A012` | `30 A0` | `06` | `06:A030` | `00:D38E` | DBR $06 stream pointer, even displacement $02. The service copies this word to absolute $0010 and follows it with D zero. |
| `06:A014` | `37 A0` | `06` | `06:A037` | `00:D38E` | DBR $06 stream pointer, even displacement $04. The service copies this word to absolute $0010 and follows it with D zero. |
| `06:A016` | `40 A0` | `06` | `06:A040` | `00:D38E` | DBR $06 stream pointer, even displacement $06. The service copies this word to absolute $0010 and follows it with D zero. |
| `06:A018` | `48 A0` | `06` | `06:A048` | `00:D38E` | DBR $06 stream pointer, even displacement $08. The service copies this word to absolute $0010 and follows it with D zero. |
| `06:A01A` | `4F A0` | `06` | `06:A04F` | `00:D38E` | DBR $06 stream pointer, even displacement $0A. The service copies this word to absolute $0010 and follows it with D zero. |
| `06:A01C` | `56 A0` | `06` | `06:A056` | `00:D38E` | DBR $06 stream pointer, even displacement $0C. The service copies this word to absolute $0010 and follows it with D zero. |
| `06:A01E` | `5F A0` | `06` | `06:A05F` | `00:D38E` | DBR $06 stream pointer, even displacement $0E. The service copies this word to absolute $0010 and follows it with D zero. |
| `06:A020` | `66 A0` | `06` | `06:A066` | `00:D38E` | DBR $06 stream pointer, even displacement $10. The service copies this word to absolute $0010 and follows it with D zero. |
| `06:A024` | `6F A0` | `06` | `06:A06F` | `00:D38E` | DBR $06 stream pointer, even displacement $14. The service copies this word to absolute $0010 and follows it with D zero. |
| `06:A026` | `78 A0` | `06` | `06:A078` | `00:D38E` | DBR $06 stream pointer, even displacement $16. The service copies this word to absolute $0010 and follows it with D zero. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:C80C

Selected weapon row, buster case.

```asm
; Source    M   X   Instruction       Interpretation
00:C80C   8   8   LDA $0A           ; Fetch +$0A from $1EE2 independently of the equipped weapon byte.
00:C80E   8   8   TAY               ; Keep the raw even offset in Y.
00:C80F   8   8   LSR A             ; Divide by two. The shift carry is unused.
00:C810   8   8   TAX               ; Move the slot number to X and set Z.
00:C811   8   8   BNE $00:C817      ; A nonzero slot has an inventory entry.
00:C813   8   8   LDY #$1C          ; Buster uses the constant 28, avoiding the fourth tank at $1FBA.
00:C815   8   8   BRA $00:C81D      ; Join row mapping with Y = 28.
```

### 00:C817

Special-weapon amount.

```asm
; Source    M   X   Instruction       Interpretation
00:C817   8   8   LDA $1FBA,Y       ; Index by the original even cursor in Y.
00:C81A   8   8   AND #$1F          ; Keep five energy bits. There is no ownership check here.
00:C81C   8   8   TAY               ; Pass the amount to the meter builder.
```

### 00:C81D

Map the logical slot and append selected records.

```asm
; Source    M   X   Instruction       Interpretation
00:C81D   8   8   LDA $9F65,X       ; $06:9F65 is byte indexed by the halved cursor.
00:C820   8   8   TAX               ; The mapped value is already a word-table displacement.
00:C821   8   8   LDA #$30
00:C823   8   8   JSR $D2D7         ; Append the 22-byte meter using A = $30, preserving X.
00:C826   8   8   LDA #$30
00:C828   8   8   JSR $D373         ; Append the label using A = $30, preserving X and D.
00:C82B   8   8   LDA #$28          ; Set the icon attribute byte to $28.
00:C82D   8   8   JMP $D3C9         ; Tail-jump to the two-record writer. Its RTS consumes the original JSR return address.
```

### 00:C7E8

Old-row variant, buster case.

```asm
; Source    M   X   Instruction       Interpretation
00:C7E8   8   8   LDA $36           ; Read the previous cursor at +$36.
00:C7EA   8   8   TAY
00:C7EB   8   8   LSR A
00:C7EC   8   8   TAX
00:C7ED   8   8   BNE $00:C7F3      ; A nonzero half-index reads its inventory amount.
00:C7EF   8   8   LDY #$1C          ; The previous buster also displays 28.
00:C7F1   8   8   BRA $00:C7F9      ; Skip the inventory access.
```

### 00:C7F3

Same mapping, inactive attributes.

```asm
; Source    M   X   Instruction       Interpretation
00:C7F3   8   8   LDA $1FBA,Y       ; Read the old energy byte with the unscaled offset.
00:C7F6   8   8   AND #$1F          ; Mask the same five bits.
00:C7F8   8   8   TAY
00:C7F9   8   8   LDA $9F65,X       ; Use the same row mapping.
00:C7FC   8   8   TAX
00:C7FD   8   8   LDA #$3C
00:C7FF   8   8   JSR $D2D7         ; Append the old meter with $3C.
00:C802   8   8   LDA #$3C
00:C804   8   8   JSR $D373         ; Append the old label with $3C.
00:C807   8   8   LDA #$34
00:C809   8   8   JMP $D3C9         ; Tail-jump to append both old icon records with $34.
```

### 00:D2D7

Meter record header and working state.

```asm
; Source    M   X   Instruction       Interpretation
00:D2D7   8   8   PHX               ; Preserve the mapped row.
00:D2D8   8   8   STA $0004         ; Save A in absolute scratch, separate from menu D.
00:D2DB   8   8   STY $0000         ; Save energy Y.
00:D2DE   8   8   LDY $00A5         ; Index the queue by its current byte offset.
00:D2E1   8   8   LDA #$80
00:D2E3   8   8   STA $0600,Y       ; Write control $80.
00:D2E6   8   8   LDA #$12
00:D2E8   8   8   STA $0603,Y       ; Write payload length $12 for nine words.
00:D2EB   8   8   LDA $9FAA,X       ; Copy the destination word as two byte reads from DBR $06.
00:D2EE   8   8   STA $0601,Y
00:D2F1   8   8   LDA $9FAB,X
00:D2F4   8   8   STA $0602,Y
00:D2F7   8   8   LDA #$10
00:D2F9   8   8   STA $0604,Y       ; Emit the first boundary word with the supplied attribute.
00:D2FC   8   8   LDA $0004
00:D2FF   8   8   STA $0605,Y
00:D302   8   8   LDA $00A5
00:D305   8   8   CLC
00:D306   8   8   ADC #$06
00:D308   8   8   STA $0010         ; Set the first interior offset to Q + 6.
00:D30B   8   8   LDX $0000         ; Load X with the energy amount.
00:D30E   8   8   LDA #$07
00:D310   8   8   STA $0002         ; Set seven interior positions.
```

### 00:D313

Count up to four units per position.

```asm
; Source    M   X   Instruction       Interpretation
00:D313   8   8   LDY #$04          ; Reset the inner counter.
00:D315   8   8   LDA #$11          ; Start at the empty level.
00:D317   8   8   DEX               ; Decrement the amount before testing.
00:D318   8   8   BMI $00:D31E      ; Negative means no more available units.
00:D31A   8   8   INC A             ; Raise this position by one unit.
00:D31B   8   8   DEY
00:D31C   8   8   BNE $00:D317      ; Continue until four units are assigned.
```

### 00:D31E

Append one completed position.

```asm
; Source    M   X   Instruction       Interpretation
00:D31E   8   8   PHY               ; Save the inner index while addressing the queue.
00:D31F   8   8   LDY $0010
00:D322   8   8   STA $0600,Y       ; Store the level and then its attribute.
00:D325   8   8   LDA $0004
00:D328   8   8   STA $0601,Y
00:D32B   8   8   INC $0010         ; Advance the byte offset by two.
00:D32E   8   8   INC $0010
00:D331   8   8   PLY
00:D332   8   8   DEC $0002         ; Decrement the number of positions remaining.
00:D335   8   8   BEQ $00:D357      ; Stop after seven regardless of residual energy.
00:D337   8   8   CPX #$FF
00:D339   8   8   BNE $00:D313      ; X other than $FF starts another position.
00:D33B   8   8   LDX $0002         ; On exhaustion reuse X for the remaining empty positions.
```

### 00:D33E

Fill all remaining positions empty.

```asm
; Source    M   X   Instruction       Interpretation
00:D33E   8   8   PHY
00:D33F   8   8   LDY $0010
00:D342   8   8   LDA #$11
00:D344   8   8   STA $0600,Y       ; Store the empty level.
00:D347   8   8   LDA $0004
00:D34A   8   8   STA $0601,Y       ; Store its attribute.
00:D34D   8   8   INC $0010         ; Advance by one word.
00:D350   8   8   INC $0010
00:D353   8   8   PLY
00:D354   8   8   DEX
00:D355   8   8   BNE $00:D33E      ; Loop over the remaining count without spending more units.
```

### 00:D357

Close the meter record.

```asm
; Source    M   X   Instruction       Interpretation
00:D357   8   8   LDY $0010
00:D35A   8   8   LDA #$16
00:D35C   8   8   STA $0600,Y       ; Emit the last boundary word.
00:D35F   8   8   LDA $0004
00:D362   8   8   STA $0601,Y
00:D365   8   8   LDA $00A5
00:D368   8   8   CLC
00:D369   8   8   ADC #$16          ; Add $16 bytes including the four-byte header.
00:D36B   8   8   STA $00A5         ; Publish the next offset.
00:D36E   8   8   PLX               ; Restore mapped X.
00:D36F   8   8   LDA $0004         ; Return the attribute in A. The caller reloads A before the next helper.
00:D372   8   8   RTS
```

### 00:D373

Start the variable label record.

```asm
; Source    M   X   Instruction       Interpretation
00:D373   8   8   PHX               ; Save mapped X.
00:D374   8   8   STA $0001         ; Save the caller attribute.
00:D377   8   8   TXY               ; Use the row displacement in Y.
00:D378   8   8   LDX $00A5
00:D37B   8   8   STX $0002         ; Save this record start.
00:D37E   8   8   STZ $0003         ; Clear the payload element counter.
00:D381   8   8   LDA #$80
00:D383   8   8   STA $0600,X       ; Write the control byte.
00:D386   8   8   REP #$20          ; Widen A only for destination and pointer words.
```

### 00:D388

Resolve the bank-$06 indirect source with D temporarily zero.

```asm
; Source    M   X   Instruction       Interpretation
00:D388  16   8   LDA $9FD8,Y       ; Load the mapped destination word.
00:D38B  16   8   STA $0601,X       ; Set header bytes one and two.
00:D38E  16   8   LDA $A010,Y       ; Read a 16-bit source pointer at $06:A010 + Y.
00:D391  16   8   STA $0010         ; Store the pointer in absolute $0010.
00:D394  16   8   PHD               ; Save D = $1ED8.
00:D395  16   8   LDA #$0000
00:D398  16   8   TCD               ; Set D to zero so ($10),Y uses this scratch pointer.
00:D399  16   8   SEP #$20          ; Restore byte A with indexes still eight bits.
```

### 00:D39B

Initialize stream index.

```asm
; Source    M   X   Instruction       Interpretation
00:D39B   8   8   LDY #$00          ; Start Y at zero once per record.
```

### 00:D39D

Expand each nonzero source byte to one attributed word.

```asm
; Source    M   X   Instruction       Interpretation
00:D39D   8   8   LDA ($10),Y       ; Read through the low-memory pointer using DBR $06.
00:D39F   8   8   BEQ $00:D3B2      ; A zero terminates before writing.
00:D3A1   8   8   STA $0604,X       ; Write the payload byte after the four-byte header.
00:D3A4   8   8   LDA $0001
00:D3A7   8   8   STA $0605,X       ; Pair it with the saved attribute.
00:D3AA   8   8   INY               ; Advance the source by one byte.
00:D3AB   8   8   INX               ; Advance the output by two bytes.
00:D3AC   8   8   INX
00:D3AD   8   8   INC $0003         ; Count one word.
00:D3B0   8   8   BRA $00:D39D      ; Repeat without resetting Y.
```

### 00:D3B2

Publish the label record.

```asm
; Source    M   X   Instruction       Interpretation
00:D3B2   8   8   TXA
00:D3B3   8   8   CLC
00:D3B4   8   8   ADC #$04          ; Add the header size to the advanced X.
00:D3B6   8   8   STA $00A5         ; Publish start plus four plus twice the count.
00:D3B9   8   8   LDX $0002         ; Reload the record start.
00:D3BC   8   8   LDA $0003
00:D3BF   8   8   ASL A             ; Double the word count for the payload byte count.
00:D3C0   8   8   STA $0603,X       ; Backfill length.
00:D3C3   8   8   PLD               ; Restore menu D.
00:D3C4   8   8   PLX               ; Restore the mapped row.
00:D3C5   8   8   LDA $0001         ; Return the attribute byte.
00:D3C8   8   8   RTS
```

### 00:D3C9

Begin two fixed icon records.

```asm
; Source    M   X   Instruction       Interpretation
00:D3C9   8   8   STA $0001         ; Save the icon attribute as the high byte at $0001.
00:D3CC   8   8   STZ $0000         ; Zero the low byte of the attribute word.
00:D3CF   8   8   LDY $00A5         ; Y is the first record start.
00:D3D2   8   8   LDA #$80
00:D3D4   8   8   STA $0600,Y       ; Write two $80 controls eight bytes apart.
00:D3D7   8   8   STA $0608,Y
00:D3DA   8   8   LDA #$04
00:D3DC   8   8   STA $0603,Y       ; Each payload is four bytes.
00:D3DF   8   8   STA $060B,Y
00:D3E2   8   8   REP #$20          ; Widen A for word operations.
```

### 00:D3E4

Two destinations and four related payload words.

```asm
; Source    M   X   Instruction       Interpretation
00:D3E4  16   8   LDA $9FC0,X       ; Load the destination by even row displacement.
00:D3E7  16   8   STA $0601,Y       ; Set the first destination.
00:D3EA  16   8   CLC
00:D3EB  16   8   ADC #$0020        ; Add $20 for the second destination.
00:D3EE  16   8   STA $0609,Y
00:D3F1  16   8   LDA $9FF0,X       ; Load the mapped base word.
00:D3F4  16   8   ORA $0000         ; Merge the attribute from absolute scratch.
00:D3F7  16   8   STA $0604,Y       ; Write the first pair as base and successor.
00:D3FA  16   8   INC A
00:D3FB  16   8   STA $0606,Y
00:D3FE  16   8   ADC #$000F        ; Add $0F to the successor. ADC inherits carry from the destination addition because ORA and INC preserve it. The reviewed destinations all add $20 without carry.
00:D401  16   8   STA $060C,Y       ; Write the second pair.
00:D404  16   8   INC A
00:D405  16   8   STA $060E,Y
00:D408  16   8   SEP #$20          ; Return to M8.
```

### 00:D40A

Finish and return directly to the menu caller.

```asm
; Source    M   X   Instruction       Interpretation
00:D40A   8   8   TYA               ; Copy the starting queue offset from Y.
00:D40B   8   8   CLC               ; Clear carry before advancing.
00:D40C   8   8   ADC #$10          ; Add 16 bytes. This sets the outgoing C and V flags.
00:D40E   8   8   STA $00A5         ; Store the queue offset.
00:D411   8   8   LDA $0001         ; Reload A from $0001, setting N and Z. X and Y retain their mapped row and record start.
00:D414   8   8   RTS               ; Return to the original caller on the selected and old-row paths.
```

### 00:8036

Initial data bank convention.

```asm
; Source    M   X   Instruction       Interpretation
00:8036  16  16   SEP #$30          ; Force byte registers.
00:8038   8   8   LDA #$06          ; Select bank $06.
00:803A   8   8   PHA
00:803B   8   8   PLB               ; Install DBR for low WRAM and table accesses.
```

### 00:C5BC

Menu reset excludes the tenth special slot.

```asm
; Source    M   X   Instruction       Interpretation
00:C5BC   8   8   SEP #$30          ; Normalize byte widths.
00:C5BE   8   8   STZ $1ED9         ; Clear lifecycle, panel and nested action.
00:C5C1   8   8   STZ $1EDA
00:C5C4   8   8   STZ $1EDB
00:C5C7   8   8   STZ $1FCD         ; Clear both bytes of the otherwise addressable tenth entry.
00:C5CA   8   8   STZ $1FCE         ; In particular bit 6 of $1FCE starts clear.
00:C5CD   8   8   RTS
```

### 00:C5CE

Establish the pause direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:C5CE   8   8   PHP               ; Preserve caller status and D.
00:C5CF   8   8   PHD
00:C5D0   8   8   SEP #$30          ; Force M8/X8 before the dispatch.
00:C5D2   8   8   PEA $1ED8
00:C5D5   8   8   PLD               ; Install D = $1ED8 from the stacked literal.
00:C5D6   8   8   LDX $01
00:C5D8   8   8   JSR ($C5E0,X)     ; Lifecycle two calls the active menu handler.
00:C5DB   8   8   PLD               ; Restore original D.
00:C5DC   8   8   PLP               ; Restore caller flags.
```

### 00:C64E

Initialize menu cursor from the equipped offset.

```asm
; Source    M   X   Instruction       Interpretation
00:C64E   8   8   LDA $0A0B         ; Read $0A0B once during opening.
00:C651   8   8   STA $0A           ; Seed +$0A.
00:C653   8   8   STA $35           ; Keep the opening selection in +$35 separately from the navigation return cursor.
00:C655   8   8   STZ $34           ; Clear the input lock.
00:C657   8   8   STZ $38
00:C659   8   8   STZ $2E
```

### 00:C6D6

Active lifecycle checks page transitions and Start before ordinary panel navigation.

```asm
; Source    M   X   Instruction       Interpretation
00:C6D6   8   8   JSR $CD6E         ; Run the menu update.
00:C6D9   8   8   JSR $C72B         ; Check page-transition requests.
00:C6DC   8   8   LDA $34
00:C6DE   8   8   BNE $00:C710      ; Active lock dispatches directly without handling Start.
00:C6E0   8   8   LDA $0A13
00:C6E3   8   8   BIT #$10
00:C6E5   8   8   BEQ $00:C710      ; No Start press dispatches by panel.
00:C6E7   8   8   LDA $02
00:C6E9   8   8   CMP #$06
00:C6EB   8   8   BPL $00:C710      ; Other pages also dispatch directly.
00:C6ED   8   8   LDA $02
00:C6EF   8   8   CMP #$04
00:C6F1   8   8   BNE $00:C70B      ; Start outside exit goes to closing.
00:C6F3   8   8   JSR $CEF4         ; Test exit eligibility.
00:C6F6   8   8   BEQ $00:C70F      ; Ineligible exit returns.
00:C6F8   8   8   INC $27           ; Record accepted exit.
00:C6FA   8   8   LDA #$1D
00:C6FC   8   8   JSL $01802B       ; Request the confirmation command.
00:C700   8   8   PHD
00:C701   8   8   PEA $0000
00:C704   8   8   PLD               ; Use a temporary zero direct page.
00:C705   8   8   LDA #$3C
00:C707   8   8   JSR $816E         ; Call the transition service.
00:C70A   8   8   PLD               ; Restore menu D.
00:C70B   8   8   LDA #$04
00:C70D   8   8   STA $01           ; Select closing lifecycle.
00:C70F   8   8   RTS
```

### 00:C710

Active panel selector.

```asm
; Source    M   X   Instruction       Interpretation
00:C710   8   8   LDX $02           ; Load the raw panel displacement.
00:C712   8   8   JMP ($C715,X)     ; Offsets zero, two and four lead to weapons, reserves and exit.
```

### 00:C75E

Weapon panel saves the old even offset and prioritizes Down.

```asm
; Source    M   X   Instruction       Interpretation
00:C75E   8   8   LDX $0A
00:C760   8   8   STX $36           ; Save +$0A into +$36 before examining input.
00:C762   8   8   LDA $0A13
00:C765   8   8   BIT #$04
00:C767   8   8   BEQ $00:C783      ; No Down bit goes to Up.
00:C769   8   8   INX               ; Advance by two bytes.
00:C76A   8   8   INX
00:C76B   8   8   CPX #$16
00:C76D   8   8   BNE $00:C771      ; Keep candidates below $16.
00:C76F   8   8   LDX #$00          ; Wrap back to buster.
00:C771   8   8   CPX $0A
00:C773   8   8   BNE $00:C778      ; Test ownership only if the cursor changed.
00:C775   8   8   JMP $C7E5         ; A full circuit does not append a selection pair.
```

### 00:C778

Forward availability.

```asm
; Source    M   X   Instruction       Interpretation
00:C778   8   8   CPX #$00
00:C77A   8   8   BEQ $00:C79D      ; Zero is always selectable.
00:C77C   8   8   BIT $1FBA,X       ; BIT transfers ownership bit 6 to V.
00:C77F   8   8   BVS $00:C79D      ; Accept a set bit.
00:C781   8   8   BRA $00:C769      ; Continue searching otherwise.
```

### 00:C783

Up reverses the same search.

```asm
; Source    M   X   Instruction       Interpretation
00:C783   8   8   BIT #$08
00:C785   8   8   BEQ $00:C7AE      ; No Up bit goes to the side panels.
00:C787   8   8   DEX
00:C788   8   8   DEX
00:C789   8   8   BPL $00:C78D      ; A nonnegative result does not wrap.
00:C78B   8   8   LDX #$14          ; Underflow tries the tenth offset $14 first.
00:C78D   8   8   CPX $0A
00:C78F   8   8   BNE $00:C794      ; A changed candidate proceeds to validation.
00:C791   8   8   JMP $C7E5         ; Returning to the old cursor skips redraw.
```

### 00:C794

Backward availability.

```asm
; Source    M   X   Instruction       Interpretation
00:C794   8   8   CPX #$00
00:C796   8   8   BEQ $00:C79D      ; Zero bypasses the inventory probe.
00:C798   8   8   BIT $1FBA,X       ; Read V from the candidate byte.
00:C79B   8   8   BVC $00:C787      ; Skip unavailable slots.
```

### 00:C79D

Caller one updates two weapon rows.

```asm
; Source    M   X   Instruction       Interpretation
00:C79D   8   8   STX $0A           ; Commit new cursor X before either row operation.
00:C79F   8   8   TXA
00:C7A0   8   8   JSL $04B6C3       ; Pass its even byte offset to the preview service in A.
00:C7A4   8   8   SEP #$30          ; Reassert byte widths.
00:C7A6   8   8   JSR $C7E8         ; Append the former row from +$36 using inactive attributes.
00:C7A9   8   8   JSR $C80C         ; Append the selected row from +$0A.
00:C7AC   8   8   BRA $00:C7DF      ; Unconditional branch discards the return flags.
```

### 00:C7AE

Remember the weapon on a transition to reserves.

```asm
; Source    M   X   Instruction       Interpretation
00:C7AE   8   8   BIT #$01
00:C7B0   8   8   BEQ $00:C7C9      ; Without Right, test Left.
00:C7B2   8   8   LDA $1FB7
00:C7B5   8   8   BPL $00:C7CD      ; No owned first tank goes to exit instead.
00:C7B7   8   8   STX $28           ; Save X before changing panels.
00:C7B9   8   8   LDA #$30
00:C7BB   8   8   JSR $D415         ; Highlight the reserve label.
00:C7BE   8   8   LDX #$16
00:C7C0   8   8   STX $0A           ; Choose the first reserve.
00:C7C2   8   8   JSR $C8E9         ; Highlight it.
00:C7C5   8   8   LDA #$02
00:C7C7   8   8   BRA $00:C7D8      ; Join the panel change with A = two.
```

### 00:C7C9

Remember the weapon on entry to exit and finish movement.

```asm
; Source    M   X   Instruction       Interpretation
00:C7C9   8   8   BIT #$02
00:C7CB   8   8   BEQ $00:C7E5      ; No lateral command skips redraw.
00:C7CD   8   8   STX $28           ; Save X at +$28 on entry to exit.
00:C7CF   8   8   LDX #$1E
00:C7D1   8   8   STX $0A           ; Set exit cursor $1E.
00:C7D3   8   8   JSR $C987         ; Highlight the exit row.
00:C7D6   8   8   LDA #$04
00:C7D8   8   8   STA $02           ; Set the new panel.
00:C7DA   8   8   STZ $03           ; Clear its nested action.
00:C7DC   8   8   JSR $C7E8         ; Redraw only the former weapon.
00:C7DF   8   8   LDA #$1C          ; Overwrite A with the movement request.
00:C7E1   8   8   JSL $01802B       ; Submit the command.
00:C7E5   8   8   JMP $CF2E         ; Tail-jump to the common panel update.
```

### 00:C830

Reserve panel routes only its navigation phase to the return path.

```asm
; Source    M   X   Instruction       Interpretation
00:C830   8   8   LDX $03           ; Fetch the nested action.
00:C832   8   8   JSR ($C838,X)     ; Offset zero selects navigation and two runs the separate transfer loop.
00:C835   8   8   JMP $CF2E         ; Both return here for the common update.
```

### 00:C83C

Reserve input preserves the old tank cursor.

```asm
; Source    M   X   Instruction       Interpretation
00:C83C   8   8   LDA $0A
00:C83E   8   8   STA $36           ; Save the old tank offset.
00:C840   8   8   SEC
00:C841   8   8   SBC #$16          ; Subtract $16 then divide by two to recover slot 0..3.
00:C843   8   8   LSR A
00:C844   8   8   TAX
00:C845   8   8   LDA $0A13
00:C848   8   8   BIT #$0C
00:C84A   8   8   BEQ $00:C852      ; With no vertical bits test Left.
00:C84C   8   8   TXA
00:C84D   8   8   EOR #$02          ; Toggle row by XOR two.
00:C84F   8   8   TAX
00:C850   8   8   BRA $00:C886      ; Validate the requested reserve.
```

### 00:C852

Caller two restores a weapon from the left tank column.

```asm
; Source    M   X   Instruction       Interpretation
00:C852   8   8   BIT #$02
00:C854   8   8   BEQ $00:C866      ; No Left goes to Right.
00:C856   8   8   DEX               ; Decrement the slot before shifting a copy.
00:C857   8   8   TXA
00:C858   8   8   LSR A
00:C859   8   8   BCC $00:C886      ; Carry clear means the old slot was odd and the predecessor is another tank.
00:C85B   8   8   LDA $28           ; Old slots zero and two recover the saved weapon.
00:C85D   8   8   STA $0A           ; Restore +$0A first.
00:C85F   8   8   JSR $C80C         ; Append the selected weapon row.
00:C862   8   8   LDA #$00          ; Explicitly replace the returned $28 with panel zero.
00:C864   8   8   BRA $00:C878      ; Join common panel bookkeeping.
```

### 00:C866

Other horizontal moves and common reserve departure.

```asm
; Source    M   X   Instruction       Interpretation
00:C866   8   8   BIT #$01
00:C868   8   8   BEQ $00:C89F      ; No Right goes to the reserve action test.
00:C86A   8   8   INX
00:C86B   8   8   TXA
00:C86C   8   8   LSR A
00:C86D   8   8   BCS $00:C886      ; An odd successor is a tank candidate.
00:C86F   8   8   LDA #$1E
00:C871   8   8   STA $0A           ; Otherwise select exit.
00:C873   8   8   JSR $C987         ; Highlight exit.
00:C876   8   8   LDA #$04
00:C878   8   8   STA $02           ; Store destination panel zero or four.
00:C87A   8   8   STZ $03           ; Clear the nested action.
00:C87C   8   8   JSR $C8D1         ; Redraw the former tank from +$36.
00:C87F   8   8   LDA #$3C
00:C881   8   8   JSR $D415         ; Deactivate the reserve label.
00:C884   8   8   BRA $00:C898      ; Join the movement command.
```

### 00:C886

Validate reserve target and signal a move.

```asm
; Source    M   X   Instruction       Interpretation
00:C886   8   8   LDA $1FB7,X
00:C889   8   8   BPL $00:C86F      ; Bit 7 clear falls back to exit.
00:C88B   8   8   TXA
00:C88C   8   8   ASL A
00:C88D   8   8   CLC
00:C88E   8   8   ADC #$16
00:C890   8   8   STA $0A           ; Convert the slot to an even reserve offset.
00:C892   8   8   JSR $C8D1         ; Deactivate old reserve.
00:C895   8   8   JSR $C8E9         ; Activate new reserve.
00:C898   8   8   LDA #$1C
00:C89A   8   8   JSL $01802B       ; Submit the movement command.
00:C89E   8   8   RTS
```

### 00:C93F

Caller three restores a weapon from the exit panel.

```asm
; Source    M   X   Instruction       Interpretation
00:C93F   8   8   LDA $0A13
00:C942   8   8   BIT #$01
00:C944   8   8   BEQ $00:C951      ; No Right goes to the Left test.
00:C946   8   8   LDA $28           ; Recover the remembered weapon.
00:C948   8   8   STA $0A           ; Restore +$0A before the call.
00:C94A   8   8   JSR $C80C         ; Append its active row, also reached via $C958.
00:C94D   8   8   LDA #$00          ; Discard the returned attribute and select panel zero.
00:C94F   8   8   BRA $00:C968      ; Join common exit departure.
```

### 00:C951

Exit fallback and panel bookkeeping.

```asm
; Source    M   X   Instruction       Interpretation
00:C951   8   8   BIT #$02
00:C953   8   8   BEQ $00:C975      ; No Left leaves the panel unchanged.
00:C955   8   8   LDA $1FB7
00:C958   8   8   BPL $00:C946      ; No first tank routes Left to the same weapon restore as Right.
00:C95A   8   8   LDA #$16
00:C95C   8   8   STA $0A           ; Otherwise choose reserve zero.
00:C95E   8   8   JSR $C8E9         ; Highlight the first reserve.
00:C961   8   8   LDA #$30
00:C963   8   8   JSR $D415         ; Highlight the reserve label.
00:C966   8   8   LDA #$02
00:C968   8   8   STA $02           ; Commit the destination panel.
00:C96A   8   8   STZ $03           ; Clear nested action.
00:C96C   8   8   JSR $C978         ; Deactivate the old exit row.
00:C96F   8   8   LDA #$1C
00:C971   8   8   JSL $01802B       ; Submit the movement command.
00:C975   8   8   JMP $CF2E         ; Continue through the common update.
```

### 00:C978

Exit deactivation shares the last two builders.

```asm
; Source    M   X   Instruction       Interpretation
00:C978   8   8   LDX #$16          ; Force mapped displacement $16 for exit.
00:C97A   8   8   LDA #$3C
00:C97C   8   8   JSR $D373         ; Append the inactive label directly without a weapon meter.
00:C97F   8   8   LDA #$34
00:C981   8   8   JSR $D3C9         ; Append both inactive icon records and return here.
00:C984   8   8   SEP #$20          ; Normalize M8.
00:C986   8   8   RTS
```

### 00:C987

Exit activation shares the last two builders.

```asm
; Source    M   X   Instruction       Interpretation
00:C987   8   8   LDX #$16          ; Use the same exit displacement.
00:C989   8   8   LDA #$30
00:C98B   8   8   JSR $D373         ; Append the active label without reading weapon energy.
00:C98E   8   8   LDA #$28
00:C990   8   8   JSR $D3C9         ; Append both active icon records as a subroutine.
00:C993   8   8   SEP #$20          ; Normalize M8.
00:C995   8   8   RTS
```

### 00:C89F

With no movement, reserve use does not restore the weapon cursor.

```asm
; Source    M   X   Instruction       Interpretation
00:C89F   8   8   BIT #$40
00:C8A1   8   8   BEQ $00:C8D0      ; Require activation bit 6.
00:C8A3   8   8   LDA $0A8E
00:C8A6   8   8   BNE $00:C8D0      ; Reject the alternate player.
00:C8A8   8   8   LDA $09FF
00:C8AB   8   8   AND #$7F
00:C8AD   8   8   CMP $1FD2
00:C8B0   8   8   BEQ $00:C8D0      ; At full health skip the action.
00:C8B2   8   8   STZ $2D
00:C8B4   8   8   LDA $1FB7,X
00:C8B7   8   8   AND #$1F
00:C8B9   8   8   BEQ $00:C8D0      ; Empty amount also skips.
00:C8BB   8   8   STX $2C           ; Keep the reserve index for the transfer loop.
00:C8BD   8   8   CMP #$0E
00:C8BF   8   8   BNE $00:C8C4      ; Amount 14 falls through to the double-length case.
00:C8C1   8   8   INC $2D
00:C8C3   8   8   ASL A
00:C8C4   8   8   STA $2B           ; Save the remaining transfer count.
00:C8C6   8   8   LDA #$02
00:C8C8   8   8   STA $2A           ; Initialize its divider and lock.
00:C8CA   8   8   STA $34
00:C8CC   8   8   LDA #$02
00:C8CE   8   8   STA $03           ; Change the nested action instead of entering $C80C.
00:C8D0   8   8   RTS
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `EnemyExtractor/Cpu65816.cs`
- `docs/native-pause-menus.md`
- `docs/parity/native-code/x3/x3-pause-open.md`
- `docs/parity/native-code/x3/x3-sub-tanks.md`
- `XSharpShared/Engine/Menus/X3PauseMenuController.cs`
- `XSharpShared/Engine/Menus/X3PauseMenuRaster.cs`
- `XSharp/Engine/NativePauseMenu.cs`
- `XSharp.Tests/X3PauseMenuTests.cs`
- `docs/parity/pause-menus/x3-navigation.csv`

## Open questions

- The queue producer has no local capacity check. Byte offsets and counters can wrap. The size equation assumes a terminating stream and intact scratch and records. Queue drain timing, graphics output and runtime behavior were not measured.
- XSharp normalizes weapon energy against capacity and validates a view range of 0..28 or absent. The native helper masks five bits and its seven groups saturate visually at 28 even for 29..31. This is a difference in accepted inputs, with no evidence that out-of-range amounts occur during normal play.
- The ROM cursor search tests bit 6 for the tenth candidate at $1FCE. Pause setup clears it, and the managed controller excludes index ten outright. If set externally, the native remap aliases the ninth special row. Such external state is outside the tested navigation cases.
- The managed controller stores Cursor and ReturnWeapon as unscaled indices. The ROM saves even offsets. XSharp computes the selected state directly during rendering. The tested cursor agreement does not establish byte-for-byte queue or transfer timing equivalence.
