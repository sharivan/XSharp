# X3 — Door panels update the world before queuing visible tile rows

X3 US item $07 and $11 doors write six 16-pixel foreground cells. Opening selects six words by the low six parameter bits and visits columns first. Closing selects three words by stage and visits each row twice, left then right. Each cell changes the world map before a separate camera test allows or skips two graphics records. For ordinary camera differences the accepted pixel intervals are [-16,272) horizontally and [-16,240) vertically. A fully visible six-cell pass appends 96 bytes. The opening routine can run both before and after the wait, with no equality check on the old map. The reviewed code executes in ROM. Bank $7E here holds mutable data and queued writes.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Door item at D | +$08 | 2 | Current vertical integer position in pixels. The writer uses Y minus 16, Y and Y plus 16. | `01:E346`, `01:E360`, `01:E376`, `01:E399`, `01:E3B3`, `01:E3C9` |
| Door item at D | +$0A | 1 | ID $07 selects the primary table pair. The other path covers intermediate item $11. | `01:E31C`, `01:E31E`, `01:E26E`, `01:E270` |
| Door item at D | +$0B | 1 | Bits 0 through 5 index the opening table. Bit 6 bypasses the initial call only. The closing bypass compares bits 0 through 4 with $11. | `01:E139`, `01:E13B`, `01:E328`, `01:E32A`, `01:E217`, `01:E219` |
| Door item at D | +$1A | 2 | Integer X saved from +$05. Both passes use this anchor and the point 16 pixels to its right. | `01:E08D`, `01:E08F`, `01:E341`, `01:E390`, `01:E291`, `01:E2A7` |
| Door item at D | +$27 | 2 | Near data pointer to the current map ID. Each pair of increments advances two bytes with M=16. The final displacement is 10 bytes for opening or 4 bytes for closing. | `01:E33A`, `01:E33C`, `01:E357`, `01:E359`, `01:E3C4`, `01:E28A`, `01:E2F6` |
| $06:D653 or $06:D737 | +12 * (parameter & $3F) | 12 | Six opening words. The first three run down the left column and the next three down the right. The adjacent bases differ by 19 records, with no range check here. | `01:E319`, `01:E322`, `01:E32A`, `01:E333`, `01:E337`, `01:E33C`, `01:E38B` |
| $06:D59F or $06:D5F9 | +6 * stage | 6 | Top, middle and bottom map IDs. Each row reuses one word for both columns. The bases are 15 records apart. | `01:E26B`, `01:E274`, `01:E284`, `01:E287`, `01:E28C`, `01:E2C6`, `01:E2F6` |
| Low RAM | $1FAE | 1 | Unsigned stage index used instead of the parameter for restoration. | `01:E27A`, `01:E27D` |
| Low RAM | $0000 | 2 | World X in integer pixels during both services. Also temporary arithmetic storage before the first cell. | `01:E32F`, `01:E343`, `01:E396`, `04:BF41`, `00:BB7C`, `00:BC60` |
| Low RAM | $0002 | 2 | World Y in integer pixels during both services. Initially holds the opening table base. | `01:E325`, `01:E34C`, `01:E362`, `01:E37C`, `04:BF39`, `00:BB93` |
| Low RAM | $0006 | 2 | Even byte displacement within a 16 by 16 grid of map words. | `04:BF4F`, `04:BF6E` |
| Low RAM | $0008 | 2 | Map ID supplied to the world writer. The graphics routine reads it back from the scene. | `01:E33E`, `01:E28E`, `04:BECF`, `04:BED1`, `00:BC14` |
| Low RAM | $0010 | 3 | World writer's temporary long layout pointer to $7E:E800. The queue path independently reuses its low word for the tilemap destination. | `04:BF32`, `04:BF37`, `04:BF65`, `00:BC83`, `00:BBC1` |
| $7E:E800 | +32 * scene row + scene column | 1 | Scene number for a 256-pixel square. Both indices are five bits. The two helpers use the same grid position. | `04:BF54`, `04:BF5B`, `04:BF65`, `04:BF67`, `00:BC98`, `00:BBE4` |
| $7E:2800 | +scene * $0200 + local byte displacement | 2 | Mutable map ID. The scene product and cell displacement form a 16-bit index. The graphics lookup also adds $2800 in a 16-bit word. | `04:BF6C`, `04:BF6E`, `04:BED1`, `00:BBEE`, `00:BC0A`, `00:BC14` |
| Low RAM | $1FE2 | 2 | Foreground tilemap base in word units. X bit 8 selects a second page $400 words later. | `00:BCA1`, `00:BC62`, `00:BC68` |
| Low RAM | $1FE4 | 2 | Integer camera X sampled from $1E5D on each call. | `00:BCA4`, `00:BCA7`, `00:BB7F` |
| Low RAM | $1FE6 | 2 | Integer camera Y sampled from $1E60 on each call. | `00:BCAA`, `00:BCAD`, `00:BB96` |
| Low RAM | $1FEC | 2 | WRAM foreground scene data base, set to $2800 for the graphics lookup. | `00:BCC5`, `00:BBEE` |
| Low RAM | $1FEE | 3 | The pointer at $09C5 through $09C7 is copied with overlapping word stores. Add eight times the map ID to the offset without carrying into the bank. | `00:BCC8`, `00:BCCB`, `00:BCCE`, `00:BCD1`, `00:BC1A`, `00:BC22` |
| Low RAM | $1FF1 | 2 | Offset of the foreground layout directory in bank $7E. | `00:BCBF`, `00:BC98` |
| Low RAM | $00A6 | 2 | Byte cursor into the pending graphics queue. Increases by 16 per accepted cell, including repeats. | `00:BBB1`, `00:BC52`, `00:BC56`, `00:BC59` |
| Queue pair at $7E:F000 + initial cursor | +$00 and +$08 | 1 | Control byte $80 for each eight-byte row record. | `00:BBB6`, `00:BBBA` |
| Queue pair at $7E:F000 + initial cursor | +$01 and +$09 | 2 | Little-endian destination word addresses. The second row begins $20 words after the first. | `00:BBC3`, `00:BBC8`, `00:BBCB` |
| Queue pair at $7E:F000 + initial cursor | +$03 and +$0B | 1 | Each row payload is four bytes long. | `00:BBD3`, `00:BBD5`, `00:BBD9` |
| Queue pair at $7E:F000 + initial cursor | +$04 and +$0C | 4 | Two adjacent 16-bit tile words for the upper or lower row, copied from successive offsets in the map definition. | `00:BC30`, `00:BC3A`, `00:BC44`, `00:BC4E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `01:E140` | `17 E3` | `01` | `01:E317` | `01:E13F` | Early reveal when bit 6 is clear. |
| `01:E18B` | `17 E3` | `01` | `01:E317` | `01:E18A` | Reveal again at the crossing handoff. |
| `01:E220` | `69 E2` | `01` | `01:E269` | `01:E21F` | Restore the stage-selected triplet unless the five-bit bypass applies. |
| `01:E350` | `C0 BE 04` | encoded | `04:BEC0` | `01:E34F` | First opening cell calls the foreground word writer. |
| `01:E354` | `6C BB 00` | encoded | `00:BB6C` | `01:E353` | First opening cell then calls the queue producer. |
| `01:E2A0` | `C0 BE 04` | encoded | `04:BEC0` | `01:E29F` | First closing cell calls the same foreground writer. |
| `01:E2A4` | `6C BB 00` | encoded | `00:BB6C` | `01:E2A3` | First closing cell calls the same queue producer. |
| `04:BEC1` | `C4 BE` | `04` | `04:BEC4` | `04:BEC0` | Enter the status-preserving near writer. |
| `04:BECD` | `2F BF` | `04` | `04:BF2F` | `04:BECC` | Resolve the layout index and the two-byte cell displacement. |
| `00:BB6D` | `70 BB` | `00` | `00:BB70` | `00:BB6C` | Enter the near queue routine with M=16 and X=8. |
| `00:BB7A` | `9E BC` | `00` | `00:BC9E` | `00:BB79` | Select the foreground camera sample and table addresses. |
| `00:BBAB` | `60 BC` | `00` | `00:BC60` | `00:BBAA` | Compute the visible tilemap destination and the WRAM scene directory address. |
| `00:BB89` | `5C BC` | `00` | `00:BC5C` | `00:BB88` | The left-edge rejection shares the status restore used after successful submission. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 01:E08B

Establish the fixed panel X in the item initialization path.

```asm
; Source    M   X   Instruction       Interpretation
01:E08B   8   8   REP #$20          ; The prior door dispatch supplies 8-bit A and indexes. Widen A for integer coordinates.
01:E08D  16   8   LDA $05
01:E08F  16   8   STA $1A           ; Cache the integer X from +$05 in +$1A.
```

### 01:E139

Select the early reveal on entry to opening mode.

```asm
; Source    M   X   Instruction       Interpretation
01:E139   8   8   LDA $0B
01:E13B   8   8   BIT #$40          ; Test bit 6 of the original parameter.
01:E13D   8   8   BNE $01:E14E      ; A set bit skips this first reveal.
01:E13F   8   8   JSR $E317         ; The near call enters the six-cell writer with both widths at eight bits.
```

### 01:E18A

Reach the same reveal at the opening-to-crossing handoff.

```asm
; Source    M   X   Instruction       Interpretation
01:E18A   8   8   JSR $E317         ; The completed wait and its bit-6 bypass both reach this call after the player requests.
```

### 01:E217

Check the low five bits before restoring the closed pattern.

```asm
; Source    M   X   Instruction       Interpretation
01:E217   8   8   LDA $0B
01:E219   8   8   AND #$1F          ; The close bypass uses five bits. The open table uses six.
01:E21B   8   8   CMP #$11
01:E21D   8   8   BEQ $01:E22E      ; Skip restoration when the masked value equals $11.
01:E21F   8   8   JSR $E269         ; Otherwise restore three stage-selected rows.
```

### 01:E317

Select the opening record. All indirect loads through +$27 assume the normal data bank $06.

```asm
; Source    M   X   Instruction       Interpretation
01:E317   8   8   REP #$20          ; Widen A only. X still reads a single ID byte.
01:E319  16   8   LDA #$D653        ; Begin with the $07 opening table.
01:E31C  16   8   LDX $0A
01:E31E  16   8   CPX #$07
01:E320  16   8   BEQ $01:E325      ; ID $07 retains $D653.
01:E322  16   8   LDA #$D737        ; The other path, including ID $11, selects $D737.
01:E325  16   8   STA $0002         ; Temporarily save the 16-bit table base in low RAM.
01:E328  16   8   LDA $0B
01:E32A  16   8   AND #$003F        ; Keep six bits from the parameter and discard the adjacent byte.
01:E32D  16   8   ASL A
01:E32E  16   8   ASL A
01:E32F  16   8   STA $0000         ; Temporarily save four times the selector.
01:E332  16   8   ASL A             ; The third shift produces eight times the selector and a clear carry.
01:E333  16   8   ADC $0000         ; Add the saved product to get a 12-byte stride.
01:E336  16   8   CLC
01:E337  16   8   ADC $0002         ; Add the table base to the byte displacement.
01:E33A  16   8   STA $27           ; Point to the first of six little-endian foreground map IDs.
```

### 01:E33C

Reveal the left column from top to bottom. Both long-call wrappers restore status and D.

```asm
; Source    M   X   Instruction       Interpretation
01:E33C  16   8   LDA ($27)         ; Read the top-left map ID through the door cursor.
01:E33E  16   8   STA $0008         ; Pass its word through global scratch.
01:E341  16   8   LDA $1A
01:E343  16   8   STA $0000         ; Use the saved door X for the whole left column.
01:E346  16   8   LDA $08
01:E348  16   8   SEC
01:E349  16   8   SBC #$0010
01:E34C  16   8   STA $0002         ; Top row uses the current door Y minus 16 pixels.
01:E34F  16   8   JSL $04BEC0       ; Change the world map unconditionally.
01:E353  16   8   JSL $00BB6C       ; Submit the top-left cell for camera clipping and possible queuing.
01:E357  16   8   INC $27           ; Increment the 16-bit cursor twice to reach word 1.
01:E359  16   8   INC $27
01:E35B  16   8   LDA ($27)
01:E35D  16   8   STA $0008         ; Pass the middle-left map ID.
01:E360  16   8   LDA $08
01:E362  16   8   STA $0002         ; Use unmodified Y.
01:E365  16   8   JSL $04BEC0       ; Write the middle-left map.
01:E369  16   8   JSL $00BB6C       ; Queue it only when in range.
01:E36D  16   8   INC $27           ; Advance two bytes to word 2.
01:E36F  16   8   INC $27
01:E371  16   8   LDA ($27)
01:E373  16   8   STA $0008         ; Pass the bottom-left map ID.
01:E376  16   8   LDA $08
01:E378  16   8   CLC
01:E379  16   8   ADC #$0010
01:E37C  16   8   STA $0002         ; Bottom row uses Y plus 16 pixels.
01:E37F  16   8   JSL $04BEC0       ; Write the bottom-left map.
01:E383  16   8   JSL $00BB6C       ; Submit it to the graphics queue helper.
```

### 01:E387

Continue with the right column using three more words.

```asm
; Source    M   X   Instruction       Interpretation
01:E387  16   8   INC $27           ; Advance two bytes to word 3, with no reset to word 0.
01:E389  16   8   INC $27
01:E38B  16   8   LDA ($27)
01:E38D  16   8   STA $0008         ; Pass the top-right map ID.
01:E390  16   8   LDA $1A
01:E392  16   8   CLC
01:E393  16   8   ADC #$0010
01:E396  16   8   STA $0000         ; Set X to the original anchor plus 16 pixels.
01:E399  16   8   LDA $08
01:E39B  16   8   SEC
01:E39C  16   8   SBC #$0010
01:E39F  16   8   STA $0002         ; Return to Y minus 16.
01:E3A2  16   8   JSL $04BEC0       ; Write the top-right map.
01:E3A6  16   8   JSL $00BB6C       ; Submit the top-right cell.
01:E3AA  16   8   INC $27           ; Advance two bytes to word 4.
01:E3AC  16   8   INC $27
01:E3AE  16   8   LDA ($27)
01:E3B0  16   8   STA $0008         ; Pass the middle-right map ID.
01:E3B3  16   8   LDA $08
01:E3B5  16   8   STA $0002         ; Use original Y.
01:E3B8  16   8   JSL $04BEC0       ; Write the middle-right map.
01:E3BC  16   8   JSL $00BB6C       ; Submit the middle-right cell.
01:E3C0  16   8   INC $27           ; Advance two bytes to the final word, offset +$0A.
01:E3C2  16   8   INC $27
01:E3C4  16   8   LDA ($27)
01:E3C6  16   8   STA $0008         ; Pass the bottom-right map ID.
01:E3C9  16   8   LDA $08
01:E3CB  16   8   CLC
01:E3CC  16   8   ADC #$0010
01:E3CF  16   8   STA $0002         ; Set Y to the bottom row.
01:E3D2  16   8   JSL $04BEC0       ; Write the bottom-right map.
01:E3D6  16   8   JSL $00BB6C       ; Submit the bottom-right cell.
01:E3DA  16   8   SEP #$20          ; Restore 8-bit A. Index width was preserved.
01:E3DC   8   8   RTS
```

### 01:E269

Select the closed pattern by stage. The result is one word for each row.

```asm
; Source    M   X   Instruction       Interpretation
01:E269   8   8   REP #$20          ; Widen A while retaining an eight-bit ID read in X.
01:E26B  16   8   LDA #$D59F        ; The $07 closed table starts at $D59F.
01:E26E  16   8   LDX $0A
01:E270  16   8   CPX #$07
01:E272  16   8   BEQ $01:E277      ; Retain that base for ID $07.
01:E274  16   8   LDA #$D5F9        ; The alternate family uses $D5F9.
01:E277  16   8   STA $0000         ; Save the base temporarily in low RAM.
01:E27A  16   8   LDA $1FAE
01:E27D  16   8   AND #$00FF        ; Use the low byte of the stage value.
01:E280  16   8   ASL A
01:E281  16   8   STA $27           ; Save twice the stage.
01:E283  16   8   ASL A
01:E284  16   8   ADC $27           ; The previous shift cannot overflow from an eight-bit stage. Add twice the stage to four times the stage.
01:E286  16   8   CLC
01:E287  16   8   ADC $0000         ; Add the resulting six-byte displacement to the table address.
01:E28A  16   8   STA $27           ; Store the cursor at row zero.
```

### 01:E28C

Restore the same top word on the left and right.

```asm
; Source    M   X   Instruction       Interpretation
01:E28C  16   8   LDA ($27)
01:E28E  16   8   STA $0008         ; Stage record word 0 stays in $0008 for both calls.
01:E291  16   8   LDA $1A
01:E293  16   8   STA $0000         ; Use the anchor for the left cell.
01:E296  16   8   LDA $08
01:E298  16   8   SEC
01:E299  16   8   SBC #$0010
01:E29C  16   8   STA $0002         ; Set the top row at Y minus 16.
01:E29F  16   8   JSL $04BEC0       ; Write the left cell.
01:E2A3  16   8   JSL $00BB6C       ; Attempt to queue it.
01:E2A7  16   8   LDA $1A
01:E2A9  16   8   CLC
01:E2AA  16   8   ADC #$0010
01:E2AD  16   8   STA $0000         ; Move 16 pixels right, preserving Y and the map ID.
01:E2B0  16   8   JSL $04BEC0       ; Write the right cell.
01:E2B4  16   8   JSL $00BB6C       ; Attempt to queue it.
```

### 01:E2B8

Move down one row after both columns have been visited.

```asm
; Source    M   X   Instruction       Interpretation
01:E2B8  16   8   INC $27           ; Advance the cursor by two with two word increments.
01:E2BA  16   8   INC $27
01:E2BC  16   8   LDA $1A
01:E2BE  16   8   STA $0000         ; Reset X to the left column.
01:E2C1  16   8   LDA $08
01:E2C3  16   8   STA $0002         ; Set the middle row at Y.
01:E2C6  16   8   LDA ($27)
01:E2C8  16   8   STA $0008         ; Read word 1 once for both columns.
01:E2CB  16   8   JSL $04BEC0       ; Write middle left.
01:E2CF  16   8   JSL $00BB6C       ; Submit middle left.
01:E2D3  16   8   LDA $1A
01:E2D5  16   8   CLC
01:E2D6  16   8   ADC #$0010
01:E2D9  16   8   STA $0000         ; Set the right column.
01:E2DC  16   8   JSL $04BEC0       ; Write middle right.
01:E2E0  16   8   JSL $00BB6C       ; Submit middle right.
```

### 01:E2E4

Finish the stage-selected triplet at Y plus 16.

```asm
; Source    M   X   Instruction       Interpretation
01:E2E4  16   8   INC $27           ; Advance two bytes to word 2.
01:E2E6  16   8   INC $27
01:E2E8  16   8   LDA $1A
01:E2EA  16   8   STA $0000         ; Return to left X.
01:E2ED  16   8   LDA $08
01:E2EF  16   8   CLC
01:E2F0  16   8   ADC #$0010
01:E2F3  16   8   STA $0002         ; Set the bottom row.
01:E2F6  16   8   LDA ($27)
01:E2F8  16   8   STA $0008         ; Save the bottom map ID.
01:E2FB  16   8   JSL $04BEC0       ; Write bottom left.
01:E2FF  16   8   JSL $00BB6C       ; Submit bottom left.
01:E303  16   8   LDA $1A
01:E305  16   8   CLC
01:E306  16   8   ADC #$0010
01:E309  16   8   STA $0000         ; Move to right X.
01:E30C  16   8   JSL $04BEC0       ; Write bottom right.
01:E310  16   8   JSL $00BB6C       ; Submit bottom right.
01:E314  16   8   SEP #$20          ; Narrow A before returning to door logic.
01:E316   8   8   RTS
```

### 04:BEC0

Enter the common foreground word writer from the door.

```asm
; Source    M   X   Instruction       Interpretation
04:BEC0  16   8   JSR $BEC4         ; The near helper preserves the door's incoming processor status and direct page.
04:BEC3  16   8   RTL               ; Return to the paired graphics call.
```

### 04:BEC4

Write the resolved cell independently of viewport position.

```asm
; Source    M   X   Instruction       Interpretation
04:BEC4  16   8   PHP               ; Save the caller's status.
04:BEC5  16   8   PHD
04:BEC6  16   8   REP #$30          ; Use word-sized A, X and Y for indexing.
04:BEC8  16  16   LDA #$0000
04:BECB  16  16   TCD               ; Use direct page zero while reading shared arguments.
04:BECC  16  16   JSR $BF2F         ; Return a scene index in Y and a byte offset in X.
04:BECF  16  16   LDA $08           ; Read the global map ID, independent of the door's +$08 Y coordinate.
04:BED1  16  16   STA $7E2800,X     ; Replace one 16-bit map ID at $7E:2800 plus the resolved offset.
04:BED5  16  16   PLD               ; Restore the door's direct page.
04:BED6  16  16   PLP               ; Restore M=16 and X=8 for this caller.
```

### 04:BED7

Return to the long-call wrapper.

```asm
; Source    M   X   Instruction       Interpretation
04:BED7  16   8   RTS               ; Return without a visibility test.
```

### 04:BF2F

Translate pixel coordinates into a scene and an even byte offset within that scene.

```asm
; Source    M   X   Instruction       Interpretation
04:BF2F  16  16   LDA #$E800
04:BF32  16  16   STA $10           ; Set the layout directory offset to $E800.
04:BF34  16  16   LDA #$007E
04:BF37  16  16   STA $12           ; Set the long pointer bank to $7E and clear the adjacent byte.
04:BF39  16  16   LDA $02
04:BF3B  16  16   AND #$00F0
04:BF3E  16  16   ASL A
04:BF3F  16  16   STA $04           ; Store 32 times the local row from Y bits 4 through 7.
04:BF41  16  16   LDA $00
04:BF43  16  16   AND #$00FF
04:BF46  16  16   LSR A
04:BF47  16  16   LSR A
04:BF48  16  16   LSR A
04:BF49  16  16   AND #$FFFE        ; Retain twice the local column from X bits 4 through 7.
04:BF4C  16  16   CLC
04:BF4D  16  16   ADC $04
04:BF4F  16  16   STA $06           ; The in-scene displacement is row times 32 plus column times 2, from $0000 to $01FE.
04:BF51  16  16   LDA $00
04:BF53  16  16   XBA
04:BF54  16  16   AND #$001F
04:BF57  16  16   STA $04           ; Keep the five-bit scene column from the high byte of X.
04:BF59  16  16   LDA $02
04:BF5B  16  16   AND #$1F00        ; Select five scene-row bits from Y.
04:BF5E  16  16   LSR A
04:BF5F  16  16   LSR A
04:BF60  16  16   LSR A
04:BF61  16  16   CLC
04:BF62  16  16   ADC $04           ; Add column to row times 32.
04:BF64  16  16   TAY
04:BF65  16  16   LDA [$10],Y       ; Read at $7E:E800 plus the scene-grid entry index.
04:BF67  16  16   AND #$00FF        ; Use only the low byte of this 16-bit fetch.
04:BF6A  16  16   TAY               ; Retain the scene ID in Y.
04:BF6B  16  16   XBA
04:BF6C  16  16   ASL A             ; After XBA, double the high-byte value for a $0200-byte scene stride in 16-bit arithmetic.
04:BF6D  16  16   CLC
04:BF6E  16  16   ADC $06           ; Add the within-scene word displacement.
04:BF70  16  16   TAX               ; Return the byte offset in X.
04:BF71  16  16   RTS
```

### 00:BB6C

Enter the graphics producer after the world write.

```asm
; Source    M   X   Instruction       Interpretation
00:BB6C  16   8   JSR $BB70         ; The near routine restores the incoming widths on all exits.
00:BB6F  16   8   RTL               ; Return to the door's next cell.
```

### 00:BB70

Set up foreground parameters and check the left margin.

```asm
; Source    M   X   Instruction       Interpretation
00:BB70  16   8   PHB               ; Save the caller's DB before switching to WRAM and definition data.
00:BB71  16   8   PHD
00:BB72  16   8   PHP               ; Save incoming widths and other flags.
00:BB73  16   8   REP #$30          ; Widen A and indexes for clipping and queue arithmetic.
00:BB75  16  16   LDA #$0000
00:BB78  16  16   TCD               ; Select global direct page zero.
00:BB79  16  16   JSR $BC9E         ; Set the foreground bases and camera sample.
00:BB7C  16  16   LDA $00
00:BB7E  16  16   SEC
00:BB7F  16  16   SBC $1FE4         ; Subtract horizontal scroll from the cell X.
00:BB82  16  16   CLC
00:BB83  16  16   ADC #$0010        ; Bias the relative coordinate by 16 pixels.
00:BB86  16  16   BPL $00:BB8B      ; A clear sign bit continues to the upper bound.
00:BB88  16  16   JMP $BC5C         ; Otherwise restore caller state without appending any bytes.
```

### 00:BB8B

Reject the right edge and beyond.

```asm
; Source    M   X   Instruction       Interpretation
00:BB8B  16  16   CMP #$0120        ; Compare biased X against 288 pixels.
00:BB8E  16  16   BMI $00:BB93      ; N set after the comparison accepts biased X below 288 following the nonnegative check.
00:BB90  16  16   JMP $BC5C         ; X at camera plus 272 is already excluded.
```

### 00:BB93

Check the top margin.

```asm
; Source    M   X   Instruction       Interpretation
00:BB93  16  16   LDA $02
00:BB95  16  16   SEC
00:BB96  16  16   SBC $1FE6         ; Subtract vertical scroll.
00:BB99  16  16   CLC
00:BB9A  16  16   ADC #$0010        ; Apply the same 16-pixel bias.
00:BB9D  16  16   BPL $00:BBA2      ; Continue for a nonnegative biased Y.
00:BB9F  16  16   JMP $BC5C         ; Skip queuing above the top margin.
```

### 00:BBA2

Reject the bottom edge and beyond.

```asm
; Source    M   X   Instruction       Interpretation
00:BBA2  16  16   CMP #$0100        ; The biased vertical limit is 256 pixels.
00:BBA5  16  16   BMI $00:BBAA      ; Accept Y below camera plus 240 after the lower bound check.
00:BBA7  16  16   JMP $BC5C         ; Otherwise leave the queue untouched.
```

### 00:BBAA

Prepare two eight-byte records, one per tile row.

```asm
; Source    M   X   Instruction       Interpretation
00:BBAA  16  16   JSR $BC60         ; Compute the destination word address and the WRAM layout byte address.
00:BBAD  16  16   SEP #$20
00:BBAF   8  16   REP #$10
00:BBB1   8  16   LDX $00A6         ; Load the 16-bit queue byte cursor.
00:BBB4   8  16   LDA #$80
00:BBB6   8  16   STA $7EF000,X     ; Store control byte $80 for the upper row.
00:BBBA   8  16   STA $7EF008,X     ; Set the same control eight bytes later for the lower row.
00:BBBE   8  16   INX               ; X now addresses the destination field.
00:BBBF   8  16   REP #$20
00:BBC1  16  16   LDA $10
00:BBC3  16  16   STA $7EF000,X     ; Store the first row's word address.
00:BBC7  16  16   CLC
00:BBC8  16  16   ADC #$0020        ; One tilemap row occupies 32 words.
00:BBCB  16  16   STA $7EF008,X     ; Store the lower row destination.
00:BBCF  16  16   INX
00:BBD0  16  16   INX
00:BBD1  16  16   SEP #$20
00:BBD3   8  16   LDA #$04
00:BBD5   8  16   STA $7EF000,X     ; Set the first payload length to four bytes.
00:BBD9   8  16   STA $7EF008,X     ; Set the second length to four bytes.
00:BBDD   8  16   INX               ; X now points at the first payload, cursor plus four.
```

### 00:BBDE

Look up the newly stored map ID in WRAM, then resolve its eight-byte tile definition.

```asm
; Source    M   X   Instruction       Interpretation
00:BBDE   8  16   SEP #$20
00:BBE0   8  16   LDA #$7E
00:BBE2   8  16   PHA
00:BBE3   8  16   PLB               ; Set DB=$7E for the layout directory.
00:BBE4   8  16   LDA ($14)         ; Load a scene byte through the pointer built in $14.
00:BBE6   8  16   REP #$20
00:BBE8  16  16   AND #$00FF
00:BBEB  16  16   XBA
00:BBEC  16  16   ASL A             ; Scale by 512 bytes after the byte exchange.
00:BBED  16  16   CLC
00:BBEE  16  16   ADC $001FEC       ; Add the foreground map base word from bank zero.
00:BBF2  16  16   STA $0E           ; Keep the scene address in scratch.
00:BBF4  16  16   LDA $00
00:BBF6  16  16   AND #$00F0
00:BBF9  16  16   LSR A
00:BBFA  16  16   LSR A
00:BBFB  16  16   LSR A
00:BBFC  16  16   CLC
00:BBFD  16  16   ADC $0E           ; Add twice the local map column.
00:BBFF  16  16   STA $0E           ; Keep the address for the selected column.
00:BC01  16  16   LDA $02
00:BC03  16  16   AND #$00F0
00:BC06  16  16   ASL A
00:BC07  16  16   CLC
00:BC08  16  16   ADC $0E           ; Add 32 bytes per local map row.
00:BC0A  16  16   STA $18           ; Save the 16-bit address within WRAM.
00:BC0C  16  16   SEP #$20
00:BC0E   8  16   LDA #$7E
00:BC10   8  16   PHA
00:BC11   8  16   PLB               ; Select WRAM for the map ID fetch.
00:BC12   8  16   REP #$20
00:BC14  16  16   LDA ($18)         ; Read the current foreground map ID from the resolved cell.
00:BC16  16  16   ASL A
00:BC17  16  16   ASL A
00:BC18  16  16   ASL A             ; Three shifts scale the ID by eight bytes, modulo $10000.
00:BC19  16  16   CLC
00:BC1A  16  16   ADC $001FEE       ; Add the low word of the definition pointer.
00:BC1E  16  16   STA $1C           ; Save the resulting definition offset.
```

### 00:BC20

Append four definition words and commit the new cursor.

```asm
; Source    M   X   Instruction       Interpretation
00:BC20  16  16   SEP #$20
00:BC22   8  16   LDA $001FF0       ; Read the definition bank independently from bank zero.
00:BC26   8  16   PHA
00:BC27   8  16   PLB               ; Switch DB to that bank.
00:BC28   8  16   REP #$20
00:BC2A  16  16   LDA ($1C)         ; Read the first little-endian tile word through $1C.
00:BC2C  16  16   INC $1C
00:BC2E  16  16   INC $1C
00:BC30  16  16   STA $7EF000,X     ; Write the upper-left word at original cursor plus 4.
00:BC34  16  16   LDA ($1C)         ; The prior two increments advance the source by one word.
00:BC36  16  16   INC $1C
00:BC38  16  16   INC $1C
00:BC3A  16  16   STA $7EF002,X     ; Write upper right at cursor plus 6.
00:BC3E  16  16   LDA ($1C)
00:BC40  16  16   INC $1C
00:BC42  16  16   INC $1C
00:BC44  16  16   STA $7EF008,X     ; Write lower left at cursor plus 12.
00:BC48  16  16   LDA ($1C)
00:BC4A  16  16   INC $1C
00:BC4C  16  16   INC $1C
00:BC4E  16  16   STA $7EF00A,X     ; Write lower right at cursor plus 14.
00:BC52  16  16   LDA $00A6         ; Read the queue byte cursor through the active DB's low memory mapping.
00:BC55  16  16   CLC
00:BC56  16  16   ADC #$0010
00:BC59  16  16   STA $00A6         ; Commit both records by adding $10 bytes.
00:BC5C  16  16   PLP               ; Both rejected and accepted cells restore the saved processor status here.
```

### 00:BC5D

Finish the common exit with the restored caller widths.

```asm
; Source    M   X   Instruction       Interpretation
00:BC5D  16   8   PLD               ; Return D to the item slot.
00:BC5E  16   8   PLB               ; Restore the caller's data bank before the next indirect map read.
00:BC5F  16   8   RTS
```

### 00:BC60

Resolve the two horizontal tilemap pages and the 32-column layout byte index.

```asm
; Source    M   X   Instruction       Interpretation
00:BC60  16  16   LDA $00
00:BC62  16  16   AND #$0100        ; X bit 8 selects the horizontal page.
00:BC65  16  16   ASL A
00:BC66  16  16   ASL A
00:BC67  16  16   CLC
00:BC68  16  16   ADC $1FE2         ; Add either zero or $0400 words to the foreground destination base.
00:BC6B  16  16   STA $10           ; Keep the page base.
00:BC6D  16  16   LDA $00
00:BC6F  16  16   AND #$00F0
00:BC72  16  16   LSR A
00:BC73  16  16   LSR A
00:BC74  16  16   LSR A
00:BC75  16  16   STA $0E           ; Store twice the local 16-pixel map column.
00:BC77  16  16   LDA $02
00:BC79  16  16   AND #$00F0
00:BC7C  16  16   ASL A
00:BC7D  16  16   ASL A
00:BC7E  16  16   CLC
00:BC7F  16  16   ADC $0E           ; Combine it with 64 words per local map row.
00:BC81  16  16   ADC $10           ; Add the page base. The within-page sum cannot set carry.
00:BC83  16  16   STA $10           ; Store the top-left word destination.
00:BC85  16  16   LDA $00
00:BC87  16  16   XBA
00:BC88  16  16   AND #$001F
00:BC8B  16  16   STA $0E           ; Capture the five-bit scene column.
00:BC8D  16  16   LDA $02
00:BC8F  16  16   AND #$1F00
00:BC92  16  16   LSR A
00:BC93  16  16   LSR A
00:BC94  16  16   LSR A
00:BC95  16  16   CLC
00:BC96  16  16   ADC $0E           ; Add the column to 32 times the scene row.
00:BC98  16  16   ADC $1FF1         ; Add the $E800 layout base. The preceding sum fits ten bits.
00:BC9B  16  16   STA $14           ; Store the layout byte address for DB=$7E.
00:BC9D  16  16   RTS
```

### 00:BC9E

Set foreground-specific bases and capture the camera words for each submission.

```asm
; Source    M   X   Instruction       Interpretation
00:BC9E  16  16   LDA #$5000
00:BCA1  16  16   STA $1FE2         ; Set the foreground destination base to $5000 words.
00:BCA4  16  16   LDA $1E5D
00:BCA7  16  16   STA $1FE4         ; Copy horizontal scroll for clipping.
00:BCAA  16  16   LDA $1E60
00:BCAD  16  16   STA $1FE6         ; Copy vertical scroll for clipping.
00:BCB0  16  16   LDA $1E7A
00:BCB3  16  16   STA $1FE8         ; Copy a second horizontal word not used by these four range tests.
00:BCB6  16  16   LDA $1E7C
00:BCB9  16  16   STA $1FEA         ; Copy its vertical counterpart.
00:BCBC  16  16   LDA #$E800
00:BCBF  16  16   STA $1FF1         ; Set the foreground layout base at offset $E800.
00:BCC2  16  16   LDA #$2800
00:BCC5  16  16   STA $1FEC         ; Set the foreground map base at offset $2800.
00:BCC8  16  16   LDA $09C5
00:BCCB  16  16   STA $1FEE         ; Copy the definition pointer low word from $09C5.
00:BCCE  16  16   LDA $09C6
00:BCD1  16  16   STA $1FEF         ; The overlapping word from $09C6 supplies the high offset byte again and the bank at $1FF0.
00:BCD4  16  16   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-boss-door.md`
- `docs/levels/native-boss-doors.md`
- `MegaEDXCore/MegaEDX/BossDoorMaps.cs`
- `XSharp/Engine/Entities/Objects/BossDoor.cs`

## Open questions

- This is a static trace of the CPU producer. Queue capacity, consumption, lag, final VRAM contents and visible frame timing were not established.
- The effective table bank assumes the usual DB=$06, mirrored by the exporter's $86 addresses. The extracted index masks describe arithmetic only. They do not establish that every numerical selector or stage is a valid record. The queue cursor access after DB changes assumes the configured definition bank exposes the low RAM mirror.
- ReadBossDoorMaps reproduces the pattern values and expands the closing triplet into two columns. BossDoor.Panel enumerates cells by column and PlacePanels overlays geometry. Native closing queues by row. RevealPanels can remove an overlay and SetPanels skips unchanged cells. This trace does not prove a visible discrepancy or equivalent transfer timing.
- The world index is masked to a 32 by 32 scene grid and resolves through a scene byte. The caller's valid scene range, repeated scene owners and potential map sharing in shipped rooms were not separately verified.
