# X3 — Camera event directory, slot allocation and three retirement paths

X3 USA builds a 257-word column directory and compact five-byte WRAM rows from bank $3C. The moving camera selects one entering column or a strip across ten columns. The reader skips leading rows outside the band, processes a contiguous in-band run and stops at the first subsequent miss. A static parse of the 15 streams indexed $00 through $0E found 1,637 records, all with nondecreasing Y within each column, X >> 5 equal to the column and type nibbles in 0..3. Successful allocation links the slot to the exact WRAM row. Retirement can rearm it, leave it unchanged or mark it $87. Only $87 survives a directory rebuild at that same row address. An explicit buffer clear also removes $87. XSharp can use this distinction to separate camera admission, free slot availability and source eligibility across rebuilds.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FAE | 1 | Stage index doubled in eight-bit A to access the bank-$3C pointer table. | `00:DD84` |
| Low WRAM | $1FB6 | 1 | Nonzero skips the event-buffer clear at this particular call site. | `00:8C68` |
| Low WRAM | $1E5D | 2 | Current camera X in integer pixels. | `00:DE46`, `00:DE5A`, `00:DE70`, `00:DEB2` |
| Low WRAM | $1E60 | 2 | Current camera Y in integer pixels. | `00:DE79`, `00:DE8A`, `00:DE94`, `00:DEA4` |
| Low WRAM | $1E7A | 2 | Previous camera X for movement and aligned-column comparisons. | `00:DE43` |
| Low WRAM | $1E7C | 2 | Previous camera Y for detecting vertical movement. | `00:DE8D` |
| Event builder D = 0 | +$10 | 2 | Current bank-$3C stream offset. A column header consumes one byte and each event consumes seven. | `00:DD8E`, `00:DDA0`, `00:DDCD`, `00:DE10` |
| Event builder D = 0 | +$14 | 2 | Output directory cursor in bank $7E, initially $F800, incremented by two per entry. | `00:DD93`, `00:DDB7`, `00:DE27` |
| Event builder D = 0 | +$18 | 2 | Output row cursor in bank $7E, initially $FA02, incremented by five per record. | `00:DD98`, `00:DDB5`, `00:DDF6`, `00:DDFC`, `00:DE03` |
| WRAM bank $7E | $F800 | 514 | 257 little-endian row offsets, with start and exclusive end for column c at byte offsets 2c and 2c+2. | `00:DD90`, `00:DDB7`, `00:DE27`, `00:DEEE`, `00:DEF3`, `00:DEFB` |
| WRAM bank $7E | $FA02 | 1024 | Region covered by the separate clear, through $FE01 inclusive. Records use a five-byte stride. The builder has no explicit size check in the reviewed loop. | `00:DD66`, `00:DD69`, `00:DD95` |
| Five-byte WRAM row | +$00 | 1 | Zero is available, $01 is a live claim or unrearmed marker, $87 survives a rebuild at this address. All nonzero values block a scan. | `00:DDEE`, `00:DDF6`, `00:DF1E`, `00:DF4A`, `02:D911`, `02:D924` |
| Five-byte WRAM row | +$01 | 2 | Y in pixels, cached for the band test without switching to bank $3C. | `00:DDFC`, `00:DF0B`, `00:DF91` |
| Five-byte WRAM row | +$03 | 2 | Little-endian bank-$3C offset of the associated seven-byte record. | `00:DE03`, `00:DF27` |
| Seven-byte bank-$3C record | +$00 | 1 | Low nibble selects an allocation pool. The scanner ignores the upper four bits here. | `00:DDCF`, `00:DF34`, `00:DF36` |
| Seven-byte bank-$3C record | +$01 | 2 | Integer Y, copied both to the compact row and to a successfully allocated slot. | `00:DDD8`, `00:DF50`, `00:DF56` |
| Seven-byte bank-$3C record | +$03 | 1 | Event ID within the selected type. | `00:DF5C` |
| Seven-byte bank-$3C record | +$04 | 1 | Subtype copied unchanged. Its meaning depends on the handler. | `00:DF62` |
| Seven-byte bank-$3C record | +$05 | 2 | Bits 0..12 are integer X. Bit 15 ends the column. Bits 13 and 14 are excluded from the slot coordinate. | `00:DE10`, `00:DE14`, `00:DF68`, `00:DF6E`, `00:DF70` |
| Camera scan D = 0 | +$00 | 2 | Unsigned pixel X for the directory lookup. Valid range 0..8191. | `00:DE5D`, `00:DE77`, `00:DEB9`, `00:DEDC` |
| Camera scan D = 0 | +$02 | 2 | Band top in integer pixels with sixteen-bit wraparound. | `00:DE80`, `00:DE9B`, `00:DEAB`, `00:DF0E`, `00:DF94` |
| Camera scan D = 0 | +$04 | 2 | Height in pixels. Admission requires unsigned Y minus top strictly below this word. | `00:DE85`, `00:DEA0`, `00:DEB0`, `00:DF10`, `00:DF96` |
| Camera scan D = 0 | +$06 | 2 | Remaining column count for vertical movement only. | `00:DEBE`, `00:DECB` |
| Camera scan D = 0 | +$10 | 2 | Directory address during lookup and exclusive end offset afterward. | `00:DEF1`, `00:DEFD`, `00:DF04`, `00:DF8A` |
| Camera scan D = 0 | +$14 | 2 | Current row pointer in bank $7E. It advances by five and is stored in the allocated slot. | `00:DEF5`, `00:DF1A`, `00:DF4A`, `00:DF7A`, `00:DF88` |
| Camera scan D = 0 | +$18 | 2 | Source record offset read from the compact row. The scanner changes DBR to $3C before dereferencing it. | `00:DF29`, `00:DF34`, `00:DF50` |
| Allocated slot | +$00 | 2 | A zero word means free. Claim increments only the low byte. Retirement clears both bytes. | `02:D844`, `02:D85E`, `02:D892`, `02:D8AC`, `00:DF75`, `02:D92A` |
| Allocated slot | +$02 | 2 | Word cleared on the shared retirement path. | `02:D92C` |
| Allocated slot | +$05 | 2 | Integer X assembled from 13 source bits. | `00:DF6B`, `00:DF72` |
| Allocated slot | +$08 | 2 | Integer Y copied from the event source. | `00:DF53`, `00:DF59` |
| Allocated slot | +$0A | 1 | Event ID copied on claim. | `00:DF5F` |
| Allocated slot | +$0B | 1 | Subtype copied on claim. | `00:DF65` |
| Allocated slot | +$0C | 2 | WRAM row offset. Zero suppresses marker writes. This is distinct from the source ROM offset held in the row. | `00:DF7C`, `02:D906`, `02:D91B` |
| Allocated slot | +$0E | 2 | Word cleared on the shared retirement path, independent of marker policy. | `02:D92E` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `02:D837` | `3F D8` | `02` | `02:D83F` | `02:D834` | Type 0, entry at byte offset 0. First of 16 slots at $1518, stride $30. |
| `02:D839` | `59 D8` | `02` | `02:D859` | `02:D834` | Type 1, entry at byte offset 2. First of 40 slots at $1818, stride $20. |
| `02:D83B` | `8D D8` | `02` | `02:D88D` | `02:D834` | Type 2, entry at byte offset 4. First of 16 slots at $1D18, stride $10. |
| `02:D83D` | `A7 D8` | `02` | `02:D8A7` | `02:D834` | Type 3, entry at byte offset 6. First of 15 slots at $0D18, stride $40. |
| `00:8C6E` | `5E DD` | `00` | `00:DD5E` | `00:8C6D` | On this path, the separate clear is conditional on $1FB6. |
| `3C:CE4B` | `6B CE` | `3C` | `3C:CE6B` | `00:DD8B` | Stage $00, first little-endian word of the event stream directory. DBR is set to $3C before the read. |
| `3C:CE4F` | `10 D5` | `3C` | `3C:D510` | `00:DD8B` | Stage $02, byte index four in the same directory. |
| `3C:CE67` | `D2 FB` | `3C` | `3C:FBD2` | `00:DD8B` | Stage $0E, byte index $1C. This stream contains 91 source records. |
| `00:DE88` | `D3 DE` | `00` | `00:DED3` | `00:DE87` | Read one entering column after a horizontal boundary crossing. |
| `00:DEC1` | `D3 DE` | `00` | `00:DED3` | `00:DEC0` | Use the same column reader for each column of a vertical strip. |
| `00:DF3C` | `32 D8 02` | encoded | `02:D832` | `00:DF3B` | Long call into the four-pool dispatch routine. Success returns Z set. |
| `03:C1FE` | `17 D9 02` | encoded | `02:D917` | `03:C1FD` | Scenery branch that releases the linked source row. |
| `03:C202` | `28 D9 02` | encoded | `02:D928` | `03:C201` | Alternate branch that leaves the existing marker unchanged. |
| `04:FF30` | `36 FF` | `04` | `04:FF36` | `04:FF2D` | The first state selects the low-nibble gate. |
| `04:FF40` | `02 D9 02` | encoded | `02:D902` | `04:FF3F` | Write $87 if linked and then clear the slot. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:8C68

One caller conditionally clears the event buffer.

```asm
; Source    M   X   Instruction       Interpretation
00:8C68   8   8   LDA $1FB6         ; Read the one-byte gate at $1FB6. The callee consumes an eight-bit accumulator before changing width.
00:8C6B   8   8   BNE $00:8C70      ; Nonzero skips only the clear and rejoins at $8C70.
00:8C6D   8   8   JSR $DD5E         ; Call the separate event-buffer clear when the gate is zero.
```

### 00:DD5E

Clear 1,024 bytes starting at $7E:FA02.

```asm
; Source    M   X   Instruction       Interpretation
00:DD5E   8   8   PHB
00:DD5F   8   8   PHD
00:DD60   8   8   LDA #$7E          ; Load DBR with $7E using an eight-bit accumulator.
00:DD62   8   8   PHA
00:DD63   8   8   PLB
00:DD64   8   8   REP #$30          ; Use sixteen-bit stores and indices for the word loop.
00:DD66  16  16   LDX #$03FE        ; Start at offset $03FE, the final word of the cleared range.
00:DD69  16  16   STZ $FA02,X       ; Clear two bytes, including any previously retained $87 markers.
00:DD6C  16  16   DEX
00:DD6D  16  16   DEX
00:DD6E  16  16   BPL $00:DD69      ; Continue through offset zero in steps of two.
00:DD70  16  16   SEP #$30          ; Leave A and indices eight-bit. Restore D and DBR.
00:DD72   8   8   PLD
00:DD73   8   8   PLB
00:DD74   8   8   RTS
```

### 00:DD75

Build the directory and unpack each column in source order.

```asm
; Source    M   X   Instruction       Interpretation
00:DD75   8   8   PHB
00:DD76   8   8   PHD
00:DD77   8   8   PHP               ; Save entry flags. REP then SEP establish all widths used below regardless of the caller.
00:DD78   8   8   REP #$20
00:DD7A  16   8   LDA #$0000
00:DD7D  16   8   TCD               ; D = 0 for the builder scratch words.
00:DD7E  16   8   SEP #$30
00:DD80   8   8   LDA #$3C          ; Select data bank $3C for the stage pointer table and event streams.
00:DD82   8   8   PHA
00:DD83   8   8   PLB
00:DD84   8   8   LDA $1FAE         ; Read the stage selector as one byte. Double it before loading X.
00:DD87   8   8   ASL A
00:DD88   8   8   TAX
00:DD89   8   8   REP #$20
00:DD8B  16   8   LDA $CE4B,X       ; Read a bank-relative word from $3C:CE4B + 2 * stage. X is eight-bit, A is sixteen-bit.
00:DD8E  16   8   STA $10           ; Set the source cursor to this stream.
00:DD90  16   8   LDA #$F800        ; Directory output begins at $7E:F800.
00:DD93  16   8   STA $14
00:DD95  16   8   LDA #$FA02        ; First five-byte row goes at $7E:FA02, after 257 words.
00:DD98  16   8   STA $18
00:DD9A  16   8   STZ $00
00:DD9C  16   8   DEC $00           ; Initialize the prior column counter to $FFFF so the first increment reaches zero.
00:DD9E  16   8   REP #$30
00:DDA0  16  16   LDA ($10)         ; Read the next unsigned column byte from bank $3C.
00:DDA2  16  16   AND #$00FF
00:DDA5  16  16   STA $02
00:DDA7  16  16   INC $10
00:DDA9  16  16   CMP $00
00:DDAB  16  16   BEQ $00:DE1B      ; Repeating the preceding column number ends the stream and selects the tail fill.
00:DDAD  16  16   SEP #$20
00:DDAF   8  16   LDA #$7E
00:DDB1   8  16   PHA
00:DDB2   8  16   PLB               ; Switch to bank $7E to write the directory.
00:DDB3   8  16   REP #$20
00:DDB5  16  16   LDA $18
00:DDB7  16  16   STA ($14)         ; Write the current row cursor for every skipped column and the occupied column itself. Equal adjacent pointers encode an empty column.
00:DDB9  16  16   INC $14
00:DDBB  16  16   INC $14
00:DDBD  16  16   INC $00
00:DDBF  16  16   LDA $00
00:DDC1  16  16   CMP $02
00:DDC3  16  16   BNE $00:DDB5      ; Stop filling when the counter reaches the encoded column.
00:DDC5  16  16   SEP #$20
00:DDC7   8  16   LDA #$3C
00:DDC9   8  16   PHA
00:DDCA   8  16   PLB               ; Restore bank $3C before reading event records.
00:DDCB   8  16   REP #$20
00:DDCD  16  16   LDX $10           ; Save the offset of the first byte of the seven-byte record in X.
00:DDCF  16  16   LDA ($10)
00:DDD1  16  16   AND #$00FF
00:DDD4  16  16   STA $04           ; Cache the first byte as a zero-extended word. It is not copied into the compact row.
00:DDD6  16  16   INC $10
00:DDD8  16  16   LDA ($10)
00:DDDA  16  16   STA $06           ; Save the original Y word from record +1.
00:DDDC  16  16   INC $10
00:DDDE  16  16   INC $10
00:DDE0  16  16   PHB
00:DDE1  16  16   SEP #$20
00:DDE3   8  16   LDA #$7E
00:DDE5   8  16   PHA
00:DDE6   8  16   PLB               ; Use bank $7E to inspect the destination before rebuilding it.
00:DDE7   8  16   REP #$20
00:DDE9  16  16   LDA ($18)
00:DDEB  16  16   AND #$00FF
00:DDEE  16  16   CMP #$0087        ; Compare only the existing low byte of the target row to $87.
00:DDF1  16  16   BEQ $00:DDF8      ; Preserve $87 by skipping the zero store. This test does not compare old and new record pointers.
00:DDF3  16  16   LDA #$0000
00:DDF6  16  16   STA ($18)         ; For every other value clear a word. Its high byte is immediately overwritten by the Y store.
00:DDF8  16  16   INC $18
00:DDFA  16  16   LDA $06
00:DDFC  16  16   STA ($18)         ; Write Y at row +1, leaving the marker at +0.
00:DDFE  16  16   INC $18
00:DE00  16  16   INC $18
00:DE02  16  16   TXA
00:DE03  16  16   STA ($18)         ; Write the saved bank-$3C record offset at row +3. The next row starts five bytes after this one.
00:DE05  16  16   INC $18
00:DE07  16  16   INC $18
00:DE09  16  16   PLB               ; Restore the source data bank.
00:DE0A  16  16   INC $10
00:DE0C  16  16   INC $10
00:DE0E  16  16   INC $10
00:DE10  16  16   LDA ($10)         ; At source +6, inspect the first byte of a word read. The cursor advances just one byte here.
00:DE12  16  16   INC $10
00:DE14  16  16   AND #$0080        ; Bit 7 of the high X byte terminates this column.
00:DE17  16  16   BEQ $00:DDCD      ; If clear, process the next seven-byte record in the same column.
00:DE19  16  16   BRA $00:DDA0      ; If set, return to the column header test.
```

### 00:DE1B

Fill the remaining directory words through the exclusive end sentinel.

```asm
; Source    M   X   Instruction       Interpretation
00:DE1B  16  16   SEP #$20
00:DE1D   8  16   LDA #$7E
00:DE1F   8  16   PHA
00:DE20   8  16   PLB               ; Set data bank $7E.
00:DE21   8  16   REP #$20
00:DE23  16  16   LDA $00
00:DE25  16  16   LDA $18           ; Use the first free row address for every remaining pointer.
00:DE27  16  16   STA ($14)         ; Store one word before incrementing the column counter.
00:DE29  16  16   INC $14
00:DE2B  16  16   INC $14
00:DE2D  16  16   INC $00
00:DE2F  16  16   LDA $00
00:DE31  16  16   CMP #$0100        ; The counter trails the written directory index by one on entry to the loop. The final write is entry 256 at $FA00.
00:DE34  16  16   BNE $00:DE25      ; Repeat until the counter has reached $0100.
00:DE36  16  16   PLP               ; Restore caller flags.
```

### 00:DE37

Restore the builder context.

```asm
; Source    M   X   Instruction       Interpretation
00:DE37   8   8   PLD               ; PLD, PLB and RTS have no M/X-dependent operands. Widths shown after PLP follow the eight-bit caller convention.
00:DE38   8   8   PLB
00:DE39   8   8   RTS
```

### 00:DE3A

Set the scan context and test for a new left column.

```asm
; Source    M   X   Instruction       Interpretation
00:DE3A   8   8   PHB
00:DE3B   8   8   PHD
00:DE3C   8   8   PHP
00:DE3D   8   8   REP #$30          ; Force A and indices to sixteen bits before any width-sensitive instruction.
00:DE3F  16  16   LDA #$0000
00:DE42  16  16   TCD               ; Use D = 0 throughout the column helper.
00:DE43  16  16   LDA $1E7A         ; Compare previous camera X with current camera X.
00:DE46  16  16   CMP $1E5D
00:DE49  16  16   BMI $00:DE61      ; If bit 15 of the difference is set, use the rightward case.
00:DE4B  16  16   AND #$FFE0        ; Align the previous coordinate down to a multiple of 32.
00:DE4E  16  16   STA $00
00:DE50  16  16   LDA $1E5D
00:DE53  16  16   AND #$FFE0
00:DE56  16  16   CMP $00
00:DE58  16  16   BEQ $00:DE8A      ; Matching aligned positions skip the horizontal scan. Vertical motion is still tested.
00:DE5A  16  16   LDA $1E5D
00:DE5D  16  16   STA $00           ; Use current X as the left edge for this column.
00:DE5F  16  16   BRA $00:DE79      ; Join the common horizontal Y-band setup.
```

### 00:DE61

Select the right column and prepare horizontal or upward bands.

```asm
; Source    M   X   Instruction       Interpretation
00:DE61  16  16   AND #$FFE0
00:DE64  16  16   STA $00
00:DE66  16  16   LDA $1E5D
00:DE69  16  16   AND #$FFE0
00:DE6C  16  16   CMP $00
00:DE6E  16  16   BEQ $00:DE8A      ; No crossing of a 32-pixel boundary skips the horizontal call.
00:DE70  16  16   LDA $1E5D
00:DE73  16  16   CLC
00:DE74  16  16   ADC #$0100        ; Add 256 pixels to current X for the incoming right column.
00:DE77  16  16   STA $00           ; Save the pixel coordinate before the reader aligns it.
00:DE79  16  16   LDA $1E60
00:DE7C  16  16   SEC
00:DE7D  16  16   SBC #$0020
00:DE80  16  16   STA $02           ; Top of the horizontal admission band is camera Y minus 32.
00:DE82  16  16   LDA #$0120
00:DE85  16  16   STA $04           ; Its height is 288 pixels.
00:DE87  16  16   JSR $DED3         ; Read just the entering column. D remains zero and X/Y stay sixteen-bit.
00:DE8A  16  16   LDA $1E60
00:DE8D  16  16   CMP $1E7C
00:DE90  16  16   BEQ $00:DECF      ; Equal current and previous Y ends the scan.
00:DE92  16  16   BPL $00:DEA4      ; A nonnegative nonzero Y difference selects the downward strip.
00:DE94  16  16   LDA $1E60
00:DE97  16  16   SEC
00:DE98  16  16   SBC #$0020
00:DE9B  16  16   STA $02           ; For upward movement start 32 pixels above current camera Y.
00:DE9D  16  16   LDA #$0020
00:DEA0  16  16   STA $04           ; Use height 32.
00:DEA2  16  16   BRA $00:DEB2      ; Join the ten-column loop.
```

### 00:DEA4

Scan a vertical strip across ten consecutive columns.

```asm
; Source    M   X   Instruction       Interpretation
00:DEA4  16  16   LDA $1E60
00:DEA7  16  16   CLC
00:DEA8  16  16   ADC #$00F0        ; For downward movement add 240 pixels to current camera Y.
00:DEAB  16  16   STA $02
00:DEAD  16  16   LDA #$0020        ; Use the same 32-pixel height.
00:DEB0  16  16   STA $04
00:DEB2  16  16   LDA $1E5D
00:DEB5  16  16   SEC
00:DEB6  16  16   SBC #$0020
00:DEB9  16  16   STA $00           ; Start at current camera X minus 32.
00:DEBB  16  16   LDA #$000A
00:DEBE  16  16   STA $06           ; Set the remaining column count to ten.
00:DEC0  16  16   JSR $DED3         ; Call the same reader for each column.
00:DEC3  16  16   LDA $00
00:DEC5  16  16   CLC
00:DEC6  16  16   ADC #$0020
00:DEC9  16  16   STA $00           ; Advance X by 32 pixels using sixteen-bit wraparound.
00:DECB  16  16   DEC $06
00:DECD  16  16   BNE $00:DEC0      ; Continue until the count reaches zero.
00:DECF  16  16   PLP               ; Restore the entry status flags.
```

### 00:DED0

Return to the camera update caller.

```asm
; Source    M   X   Instruction       Interpretation
00:DED0   8   8   PLD               ; Restore D and DBR. These instructions and RTS are independent of the restored M/X widths.
00:DED1   8   8   PLB
00:DED2   8   8   RTS
```

### 00:DED3

Guard the column index before reading the directory.

```asm
; Source    M   X   Instruction       Interpretation
00:DED3  16  16   PHB               ; Both callers have D = 0 and sixteen-bit indices. Save the incoming DBR.
00:DED4  16  16   SEP #$20
00:DED6   8  16   LDA #$7E
00:DED8   8  16   PHA
00:DED9   8  16   PLB               ; Set the data bank to WRAM $7E.
00:DEDA   8  16   REP #$20
00:DEDC  16  16   LDA $00
00:DEDE  16  16   AND #$FFE0        ; Keep only the 32-pixel boundary of the input X coordinate.
00:DEE1  16  16   BIT #$E000        ; Test the upper three bits. X must be in the unsigned range 0..8191.
00:DEE4  16  16   BEQ $00:DEE9      ; Only in-range X values reach the directory calculation.
00:DEE6  16  16   JMP $DF9D         ; A wrapped negative or too-large coordinate returns without visiting any records.
```

### 00:DEE9

Look up the adjacent start and end offsets.

```asm
; Source    M   X   Instruction       Interpretation
00:DEE9  16  16   LSR A             ; Four right shifts on aligned X give twice the column number.
00:DEEA  16  16   LSR A
00:DEEB  16  16   LSR A
00:DEEC  16  16   LSR A
00:DEED  16  16   CLC
00:DEEE  16  16   ADC #$F800        ; Add the base $F800 for a word address in WRAM.
00:DEF1  16  16   STA $10
00:DEF3  16  16   LDA ($10)         ; Read the column start offset from bank $7E.
00:DEF5  16  16   STA $14           ; Save this as the current row cursor.
00:DEF7  16  16   INC $10
00:DEF9  16  16   INC $10
00:DEFB  16  16   LDA ($10)         ; Read the next directory word, including the sentinel for column 255.
00:DEFD  16  16   STA $10           ; Replace the temporary directory pointer with the exclusive row end.
00:DEFF  16  16   LDY #$0001        ; Y = 1 selects the unaligned Y word in each row.
00:DF02  16  16   LDA $14
00:DF04  16  16   CMP $10           ; Compare the current row address to the end. The leading skip loop branches here with the new cursor already in A.
00:DF06  16  16   BNE $00:DF0B      ; A nonempty remainder enters the first Y test.
00:DF08  16  16   JMP $DF9D         ; Empty column or exhausted prefix returns.
```

### 00:DF0B

Skip out-of-band rows until the first admitted Y.

```asm
; Source    M   X   Instruction       Interpretation
00:DF0B  16  16   LDA ($14),Y       ; Read the cached row Y from WRAM +1.
00:DF0D  16  16   SEC
00:DF0E  16  16   SBC $02           ; Compute (event Y - band top) modulo 65536.
00:DF10  16  16   CMP $04
00:DF12  16  16   BCC $00:DF1E      ; Unsigned result below height admits the row, including the lower edge and excluding the upper edge.
00:DF14  16  16   LDA $14
00:DF16  16  16   CLC
00:DF17  16  16   ADC #$0005        ; Every miss in this first phase advances by five bytes.
00:DF1A  16  16   STA $14
00:DF1C  16  16   BRA $00:DF04      ; Retry the end check without disturbing Y = 1.
```

### 00:DF1E

Test row ownership and select an allocation pool from the source record.

```asm
; Source    M   X   Instruction       Interpretation
00:DF1E  16  16   LDA ($14)         ; Read a word from the WRAM row and retain only the marker byte.
00:DF20  16  16   AND #$00FF
00:DF23  16  16   BNE $00:DF82      ; Every nonzero marker skips allocation, including $01 and $87.
00:DF25  16  16   INY
00:DF26  16  16   INY
00:DF27  16  16   LDA ($14),Y       ; Y has advanced from 1 to 3. Read the word pointing into bank $3C.
00:DF29  16  16   STA $18           ; Retain the source pointer across allocation.
00:DF2B  16  16   PHB
00:DF2C  16  16   SEP #$20
00:DF2E   8  16   LDA #$3C
00:DF30   8  16   PHA
00:DF31   8  16   PLB               ; Use DBR = $3C for the record and the low WRAM slot mirrors.
00:DF32   8  16   REP #$20
00:DF34  16  16   LDA ($18)         ; Read the record header word.
00:DF36  16  16   AND #$000F        ; Use only the low nibble. There is no explicit range check here.
00:DF39  16  16   ASL A             ; Multiply the type by two for a word dispatch table.
00:DF3A  16  16   TAX
00:DF3B  16  16   JSL $02D832       ; Call the allocator with X = doubled type. The four reviewed exits return A8, X16 and Z set for success.
```

### 00:DF3F

Claim the row on success and continue only while Y remains in range.

```asm
; Source    M   X   Instruction       Interpretation
00:DF3F   8  16   BNE $00:DF7F      ; Z clear means pool full. Restore the WRAM data bank without touching the marker or slot.
00:DF41   8  16   SEP #$20
00:DF43   8  16   PHB
00:DF44   8  16   LDA #$7E
00:DF46   8  16   PHA
00:DF47   8  16   PLB               ; Temporarily select bank $7E to mark the row.
00:DF48   8  16   LDA #$01
00:DF4A   8  16   STA ($14)         ; Claim the row with byte $01.
00:DF4C   8  16   PLB               ; Back to DBR $3C. Absolute slot accesses below $2000 refer to the low WRAM mirror.
00:DF4D   8  16   LDY #$0001        ; Set Y = 1, skipping the type header.
00:DF50   8  16   LDA ($18),Y
00:DF52   8  16   INY
00:DF53   8  16   STA $0008,X       ; Source +1 to slot +8, low Y.
00:DF56   8  16   LDA ($18),Y
00:DF58   8  16   INY
00:DF59   8  16   STA $0009,X       ; Source +2 to slot +9, high Y.
00:DF5C   8  16   LDA ($18),Y
00:DF5E   8  16   INY
00:DF5F   8  16   STA $000A,X       ; Source +3 to slot +$0A, record ID.
00:DF62   8  16   LDA ($18),Y
00:DF64   8  16   INY
00:DF65   8  16   STA $000B,X       ; Source +4 to slot +$0B, subtype.
00:DF68   8  16   LDA ($18),Y
00:DF6A   8  16   INY
00:DF6B   8  16   STA $0005,X       ; Source +5 to slot +5, low X.
00:DF6E   8  16   LDA ($18),Y
00:DF70   8  16   AND #$1F          ; Only bits 0..4 of source +6 enter the high X byte.
00:DF72   8  16   STA $0006,X       ; Store high X, giving the slot a 13-bit integer X.
00:DF75   8  16   INC $0000,X       ; Increment the low byte of the zero word found by the allocator.
00:DF78   8  16   REP #$20
00:DF7A  16  16   LDA $14
00:DF7C  16  16   STA $000C,X       ; Write the 16-bit WRAM row address to slot +$0C for retirement.
00:DF7F  16  16   REP #$20          ; Unify the success and full-pool paths at sixteen-bit A.
00:DF81  16  16   PLB               ; Restore DBR = $7E. The busy-marker branch skips this PLB because it never pushed the source bank.
00:DF82  16  16   LDA $14
00:DF84  16  16   CLC
00:DF85  16  16   ADC #$0005
00:DF88  16  16   STA $14           ; Advance five bytes after a claim, busy marker or failed allocation.
00:DF8A  16  16   CMP $10
00:DF8C  16  16   BEQ $00:DF9D      ; The exclusive end terminates the scan.
00:DF8E  16  16   LDY #$0001        ; Reset Y to 1 even if the previous record copied all its bytes.
00:DF91  16  16   LDA ($14),Y
00:DF93  16  16   SEC
00:DF94  16  16   SBC $02           ; Compute the same wrapped Y delta as the leading test.
00:DF96  16  16   CMP $04
00:DF98  16  16   BCS $00:DF9D      ; After the first in-band hit any subsequent miss ends this column immediately.
00:DF9A  16  16   JMP $DF1E         ; Process the next contiguous in-band row.
```

### 00:DF9D

Return from the column reader.

```asm
; Source    M   X   Instruction       Interpretation
00:DF9D  16  16   PLB               ; Restore the caller DBR. A and indices are sixteen-bit on the reviewed return paths.
00:DF9E  16  16   RTS
```

### 02:D832

Dispatch by two times the event type.

```asm
; Source    M   X   Instruction       Interpretation
02:D832  16  16   REP #$30          ; Make the allocator word-sized for both registers and slot occupancy tests.
02:D834  16  16   JMP ($D837,X)     ; Indirect jump uses the program bank $02 and the byte offset supplied in X. The four known targets occupy eight bytes.
```

### 02:D83F

Search type 0 from $1518 through the last slot below $1818.

```asm
; Source    M   X   Instruction       Interpretation
02:D83F  16  16   REP #$30
02:D841  16  16   LDX #$1518        ; Begin at $1518. This pool contains 16 slots.
02:D844  16  16   LDA $0000,X       ; Test the entire first word for zero.
02:D847  16  16   BEQ $02:D8C1      ; A zero word branches to the shared success return with X unchanged.
02:D849  16  16   TXA
02:D84A  16  16   CLC
02:D84B  16  16   ADC #$0030        ; Advance by $30 bytes.
02:D84E  16  16   TAX
02:D84F  16  16   CPX #$1818        ; Compare against the exclusive limit $1818.
02:D852  16  16   BCC $02:D844      ; Search in ascending address order while X is below the limit.
02:D854  16  16   SEP #$20
02:D856   8  16   LDA #$01          ; A = 1 clears Z on exhaustion. Indices stay sixteen-bit.
02:D858   8  16   RTL
```

### 02:D859

Search type 1 from $1818 through the last slot below $1D18.

```asm
; Source    M   X   Instruction       Interpretation
02:D859  16  16   REP #$30
02:D85B  16  16   LDX #$1818        ; Begin at $1818. This pool contains 40 slots.
02:D85E  16  16   LDA $0000,X       ; Test the entire first word for zero.
02:D861  16  16   BEQ $02:D8C1      ; A zero word branches to the shared success return with X unchanged.
02:D863  16  16   TXA
02:D864  16  16   CLC
02:D865  16  16   ADC #$0020        ; Advance by $20 bytes.
02:D868  16  16   TAX
02:D869  16  16   CPX #$1D18        ; Compare against the exclusive limit $1D18.
02:D86C  16  16   BCC $02:D85E      ; Search in ascending address order while X is below the limit.
02:D86E  16  16   SEP #$20
02:D870   8  16   LDA #$01          ; A = 1 clears Z on exhaustion. Indices stay sixteen-bit.
02:D872   8  16   RTL
```

### 02:D88D

Search type 2 from $1D18 through the last slot below $1E18.

```asm
; Source    M   X   Instruction       Interpretation
02:D88D  16  16   REP #$30
02:D88F  16  16   LDX #$1D18        ; Begin at $1D18. This pool contains 16 slots.
02:D892  16  16   LDA $0000,X       ; Test the entire first word for zero.
02:D895  16  16   BEQ $02:D8C1      ; A zero word branches to the shared success return with X unchanged.
02:D897  16  16   TXA
02:D898  16  16   CLC
02:D899  16  16   ADC #$0010        ; Advance by $10 bytes.
02:D89C  16  16   TAX
02:D89D  16  16   CPX #$1E18        ; Compare against the exclusive limit $1E18.
02:D8A0  16  16   BCC $02:D892      ; Search in ascending address order while X is below the limit.
02:D8A2  16  16   SEP #$20
02:D8A4   8  16   LDA #$01          ; A = 1 clears Z on exhaustion. Indices stay sixteen-bit.
02:D8A6   8  16   RTL
```

### 02:D8A7

Search type 3 from $0D18 through the last slot below $10D8.

```asm
; Source    M   X   Instruction       Interpretation
02:D8A7  16  16   REP #$30
02:D8A9  16  16   LDX #$0D18        ; Begin at $0D18. This pool contains 15 slots.
02:D8AC  16  16   LDA $0000,X       ; Test the entire first word for zero.
02:D8AF  16  16   BEQ $02:D8C1      ; A zero word branches to the shared success return with X unchanged.
02:D8B1  16  16   TXA
02:D8B2  16  16   CLC
02:D8B3  16  16   ADC #$0040        ; Advance by $40 bytes.
02:D8B6  16  16   TAX
02:D8B7  16  16   CPX #$10D8        ; Compare against the exclusive limit $10D8.
02:D8BA  16  16   BCC $02:D8AC      ; Search in ascending address order while X is below the limit.
02:D8BC  16  16   SEP #$20
02:D8BE   8  16   LDA #$01          ; A = 1 clears Z on exhaustion. Indices stay sixteen-bit.
02:D8C0   8  16   RTL
```

### 02:D8C1

Report a free slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D8C1  16  16   SEP #$22          ; SEP sets M and Z together. The caller tests Z, not the numeric value of A. X still holds a sixteen-bit slot address.
02:D8C3   8  16   RTL
```

### 02:D902

Retire a slot while retaining a blocked marker across a directory rebuild.

```asm
; Source    M   X   Instruction       Interpretation
02:D902   8   8   SEP #$20          ; Force eight-bit A and sixteen-bit indices before reading the row offset.
02:D904   8   8   REP #$10
02:D906   8  16   LDX $0C           ; Load the source row address from the slot direct page.
02:D908   8  16   BEQ $02:D928      ; A null source skips the WRAM write but still retires the slot.
02:D90A   8  16   PHB
02:D90B   8  16   LDA #$7E
02:D90D   8  16   PHA
02:D90E   8  16   PLB               ; Select the WRAM bank for the row.
02:D90F   8  16   LDA #$87
02:D911   8  16   STA $0000,X       ; Write $87 at row +0. The builder specifically preserves this byte.
02:D914   8  16   PLB
02:D915   8  16   BRA $02:D928      ; After restoring DBR, join the common retirement tail.
```

### 02:D917

Rearm the event before retiring the slot.

```asm
; Source    M   X   Instruction       Interpretation
02:D917   8   8   SEP #$20          ; Force A8 and X16 before accessing the link.
02:D919   8   8   REP #$10
02:D91B   8  16   LDX $0C           ; Load the WRAM offset at slot +$0C.
02:D91D   8  16   BEQ $02:D928      ; If the link is null skip the store.
02:D91F   8  16   PHB
02:D920   8  16   LDA #$7E
02:D922   8  16   PHA
02:D923   8  16   PLB               ; Use DBR = $7E for the source marker.
02:D924   8  16   STZ $0000,X       ; Clear just the marker byte, making a later in-band scan eligible again.
02:D927   8  16   PLB               ; Restore the data bank and fall through.
```

### 02:D928

Retire without changing the source marker on direct entry.

```asm
; Source    M   X   Instruction       Interpretation
02:D928   8   8   REP #$20          ; Set A to sixteen bits. Index width depends on entry and is unused here.
02:D92A  16   8   STZ $00           ; Clear the occupancy word including the state byte.
02:D92C  16   8   STZ $02           ; Clear slot +2 and +3.
02:D92E  16   8   STZ $0E           ; Clear slot +$0E and +$0F. No store here clears the source link at +$0C.
02:D930  16   8   SEP #$20          ; Return with an eight-bit accumulator.
02:D932   8   8   RTL
```

### 03:C1F6

A type 2 scenery handler selects whether to rearm.

```asm
; Source    M   X   Instruction       Interpretation
03:C1F6   8   8   LDA $1F53         ; Read the one-byte condition in $1F53. The immediate mask and branch layout are consistent with A8.
03:C1F9   8   8   BIT #$01
03:C1FB   8   8   BNE $03:C201      ; Bit 0 set branches to direct slot retirement.
03:C1FD   8   8   JML $02D917       ; Bit 0 clear selects the rearming service.
```

### 03:C201

Preserve the existing marker in the other branch.

```asm
; Source    M   X   Instruction       Interpretation
03:C201   8   8   JML $02D928       ; Jump directly to slot cleanup. A previously claimed row remains nonzero.
```

### 04:FF29

Another handler supplies a concrete caller for the $87 service.

```asm
; Source    M   X   Instruction       Interpretation
04:FF29   8   8   SEP #$30          ; Set A and indices to eight bits.
04:FF2B   8   8   LDX $01           ; Read the handler state byte.
04:FF2D   8   8   JMP ($FF30,X)     ; Use the state as a byte offset into the bank-$04 word table.
```

### 04:FF36

State zero can choose the persistent marker service.

```asm
; Source    M   X   Instruction       Interpretation
04:FF36   8   8   LDA $1FD8         ; Read $1FD8 and keep its low nibble.
04:FF39   8   8   AND #$0F
04:FF3B   8   8   EOR #$0F          ; XOR with $0F yields zero only if all four bits were set.
04:FF3D   8   8   BEQ $04:FF43      ; All four set bypasses the $87 retirement jump.
04:FF3F   8   8   JML $02D902       ; Any missing bit sends the slot to the $87 path.
```

## Sources

- `docs/levels/entity-proximity-activation.md`
- `docs/parity/event-activation-source.json`
- `docs/levels/x3-event-review.md`

## Open questions

- Static analysis only. No emulator timing, live slot pressure, reload sequence or frame-by-frame parity was tested. The scan is not a complete initial viewport population policy.
- The reset and rebuild paths are separate. A surviving $87 is address-based, with no identity check in this builder. Its visibility across a specific checkpoint, level switch or save requires tracing those callers.
- The stage inventory covers indices $00..$0E. Table word $3C:CE69 points to $3C:FE7E, where the leading bytes are $FF. No playable stream or valid actor dispatch is inferred for index $0F.
- The retirement examples show local tests only. The larger semantics of $1F53 and $1FD8, actor-specific distances, separate slot families and other deletion services remain outside this review.
