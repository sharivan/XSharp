# X1 — Foreground and background preload build sixteen rows of paired transfer records

In local X1 SHA-1 449a00631208fbcc8d58209e66d0d488674b7fb1, $80:9E0E and $80:9E11 call $B584 and $B58D for foreground and background. Both use the same descending offsets from 240 to 0 in steps of 16 pixels. Each row resolves 18 map cells, split at 256-pixel boundaries into two segments or three when the first cell is column 15. Each segment produces two variable-length records in bank $7E, totaling 160 or 168 bytes per row. $8100 hands off after each pair except the final pair of each pass. For stage $05 with a nonzero live selector at $1F08, $9E2B increases background X by $0100 and $9E30 repeats only the background pass. This flips the initial destination page and advances the source layout column by one while keeping the same 16-pixel column within the page.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Direct page scratch | +$00 | 2 | World X in pixels. Reset from the layer origin on each row and advanced to a scene boundary between segments. | `80:B5B5`, `80:B7A0`, `80:B813`, `80:B8BC` |
| Direct page scratch | +$02 | 2 | World Y in pixels, selected layer origin plus one of sixteen row offsets. | `80:B5B0`, `80:B820` |
| Direct page scratch | +$04 | 2 | Current segment cell count. Starts at 16 minus the within-scene X column. A later segment has at most sixteen cells. | `80:B7B1`, `80:B7F4`, `80:B875`, `80:B893`, `80:B897` |
| Direct page scratch | +$06 | 2 | Number of cells not yet assigned to a segment. A row contains eighteen cells total. | `80:B7B9`, `80:B879`, `80:B88E`, `80:B899` |
| Direct page scratch | +$0E | 2 | Scratch word for scene base and column offset. Reused for the five-bit layout column on page changes. | `80:B811`, `80:B81E`, `80:B8AB` |
| Direct page scratch | +$10 | 2 | Destination VRAM word address from $B9CB. Bit 10 alternates pages and bits 0 through 4 locate a column. | `80:B79D`, `80:B7E6`, `80:B8C0`, `80:B8C6` |
| Direct page scratch | +$14 | 2 | Bank $7E layout address from $B9CB. The low five bits wrap independently of the row. | `80:B79D`, `80:B803`, `80:B8A5`, `80:B8B4` |
| Direct page scratch | +$18 | 2 | Bank $7E address of a map ID, calculated from layer scene base + 512 times scene selector + 32 times cell row + 2 times cell column, modulo 65536. | `80:B829`, `80:B833`, `80:B871` |
| Direct page scratch | +$1C | 2 | Within-bank address of a map entry. Eight-byte stride from the selected base, read as four words in DBR selected from $1FAF. | `80:B83D`, `80:B846`, `80:B849`, `80:B853`, `80:B85D`, `80:B867` |
| Direct page scratch | +$20 | 3 | Little-endian indirect long destination for the first record. The setup stores a word at +$22 with $7E in its low byte. | `80:B7C5`, `80:B7D5`, `80:B7DF`, `80:B84F`, `80:B881` |
| Direct page scratch | +$24 | 3 | Second indirect long destination, 4 + 4n bytes beyond the first. The bank remains $7E across segment changes. | `80:B7D0`, `80:B7D7`, `80:B7E1`, `80:B863`, `80:B8A3` |
| Low WRAM | $00A5 | 2 | Queue end in bytes relative to $7E:F000. Only the input offset is masked to eleven bits in this producer. The consumer at $80:BA09 checks offsets against $0800. | `80:B7BB`, `80:B7BE`, `80:B8D3` |
| Low WRAM | $1FA1 | 2 | Destination base in VRAM words, foreground $5000 or background $5800. Used by the address helper at $B9CB. | `80:BA6C`, `80:BAA3`, `80:B79D` |
| Low WRAM | $1FA3 | 2 | Selected layer X origin in whole pixels. | `80:BA72`, `80:BAA9`, `80:B5B2` |
| Low WRAM | $1FA5 | 2 | Selected layer Y origin in whole pixels. | `80:BA78`, `80:BAAF`, `80:B5AD` |
| Low WRAM | $1FA7 | 4 | Two previous scroll words, X then Y. Copied during setup even though this full preload uses the current origin. | `80:BA7E`, `80:BA84`, `80:BAB5`, `80:BABB` |
| Low WRAM | $1FAB | 2 | Base of expanded map-ID grids within bank $7E. Foreground $2000, background $A600. | `80:BA90`, `80:BAC7`, `80:B80D` |
| Low WRAM | $1FAD | 3 | Map table pointer written by overlapping 16-bit stores. The producer uses the low word for offsets and independently loads byte $1FAF as DBR. | `80:BA96`, `80:BA9C`, `80:BACD`, `80:BAD3`, `80:B839`, `80:B841` |
| Low WRAM | $1FB0 | 2 | Layer layout base in bank $7E, foreground $E800 or background $EC00. The address helper adds the selected scene row and column. | `80:BA8A`, `80:BAC1`, `80:B79D` |
| Transfer record in $7E:F000 queue | +$00 | 1 | Transfer mode byte $80 in each row record. The consumer at $80:BA26 forwards the byte to $2115. | `80:B7DF`, `80:B7E1` |
| Transfer record in $7E:F000 queue | +$01 | 2 | Destination address in VRAM words. The second header adds 32 words to the first destination. | `80:B7E8`, `80:B7EE` |
| Transfer record in $7E:F000 queue | +$03 | 1 | Payload size in bytes, four per cell. Range 4 through 64 in multiples of four. Data starts at offset 4. | `80:B7F8`, `80:B7FA`, `80:B7FC` |
| Transfer record in $7E:F000 queue | +$04 | 4 | First cell payload in a variable-length record. Consecutive cells have four-byte stride. For each cell the first record receives map words 0 and 1, the second receives words 2 and 3. | `80:B84F`, `80:B859`, `80:B863`, `80:B86D` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:B589` | `69 BA` | `80` | `80:BA69` | `80:B588` | Select foreground data before joining the common full preload. |
| `80:B592` | `A0 BA` | `80` | `80:BAA0` | `80:B591` | Select background data on both initial and repeated passes. |
| `80:B598` | `AB B5` | `80` | `80:B5AB` | `80:B597` | First row of the current pair. |
| `80:B59D` | `AB B5` | `80` | `80:B5AB` | `80:B59C` | Second row of the current pair. |
| `80:B5A3` | `00 81` | `80` | `80:8100` | `80:B5A2` | Suspend this task between nonfinal pairs. The routine saves status before changing widths. |
| `80:B5B8` | `7E B6` | `80` | `80:B67E` | `80:B5B7` | Pass row world coordinates to the status-preserving wrapper. |
| `80:B682` | `9D B7` | `80` | `80:B79D` | `80:B681` | Produce the horizontal transfer records in word mode. |
| `80:B79E` | `CB B9` | `80` | `80:B9CB` | `80:B79D` | Compute the first VRAM and layout addresses from the selected layer and world coordinates. |
| `80:B8C9` | `D9 B7` | `80` | `80:B7D9` | `80:B8C8` | Loop back to the record header builder after a horizontal scene boundary. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:B584

Foreground pass from $80:9E0E, called in byte mode.

```asm
; Source    M   X   Instruction       Interpretation
80:B584   8   8   PHB               ; Save the incoming data bank because row assembly switches banks.
80:B585   8   8   PHP
80:B586   8   8   REP #$30          ; Use 16-bit accumulator and index registers before selecting work data.
80:B588  16  16   JSR $BA69         ; Load foreground scroll, addressing bases and map pointer.
80:B58B  16  16   BRA $80:B594      ; Join the common descending-row loop.
```

### 80:B58D

Background pass from $80:9E11 and the optional repeat at $80:9E30.

```asm
; Source    M   X   Instruction       Interpretation
80:B58D   8   8   PHB               ; Save the incoming data bank.
80:B58E   8   8   PHP
80:B58F   8   8   REP #$30          ; Widen both register groups just as for the foreground entry.
80:B591  16  16   JSR $BAA0         ; Reload background coordinates on every pass, including the extra stage $05 pass.
```

### 80:B594

Two row calls per iteration, starting at offset 240. Each call returns the next offset and its sign.

```asm
; Source    M   X   Instruction       Interpretation
80:B594  16  16   LDA #$00F0        ; Start at 15 times the 16-pixel row stride.
80:B597  16  16   JSR $B5AB         ; Build the first row of a pair.
80:B59A  16  16   BMI $80:B5A8      ; Exit on a negative result. With the seeded even row count this test never takes the exit.
80:B59C  16  16   JSR $B5AB         ; Build the second row.
80:B59F  16  16   BMI $80:B5A8      ; Exit after processing offset zero. The next value is $FFF0.
80:B5A1  16  16   PHA               ; Preserve the next offset as a word.
80:B5A2  16  16   JSR $8100         ; Hand off to the task scheduler. The saved status restores word mode when execution resumes.
80:B5A5  16  16   PLA               ; Recover the next offset.
80:B5A6  16  16   BRA $80:B597      ; Repeat without reseeding the offset.
```

### 80:B5A8

Restore caller status.

```asm
; Source    M   X   Instruction       Interpretation
80:B5A8  16  16   PLP               ; At the reviewed loader call sites P restores byte widths.
```

### 80:B5A9

Restore caller data bank and return.

```asm
; Source    M   X   Instruction       Interpretation
80:B5A9   8   8   PLB               ; Undo the map-bank selection left by the final row.
80:B5AA   8   8   RTS
```

### 80:B5AB

Prepare one 18-cell row and step the offset down.

```asm
; Source    M   X   Instruction       Interpretation
80:B5AB  16  16   PHA               ; Save the 16-bit offset independently of scratch coordinates.
80:B5AC  16  16   CLC
80:B5AD  16  16   ADC $1FA5         ; Add the offset to the selected layer Y with carry cleared.
80:B5B0  16  16   STA $02           ; Write world Y for this row.
80:B5B2  16  16   LDA $1FA3
80:B5B5  16  16   STA $00           ; Restart X at the same layer origin for every row.
80:B5B7  16  16   JSR $B67E         ; Append paired row records via the status-preserving wrapper.
80:B5BA  16  16   PLA               ; Retrieve the original offset.
80:B5BB  16  16   SEC
80:B5BC  16  16   SBC #$0010        ; Subtract 16, leaving the sign flag for the caller.
80:B5BF  16  16   RTS
```

### 80:B67E

Shared entry normalizes register widths around the row builder.

```asm
; Source    M   X   Instruction       Interpretation
80:B67E  16  16   PHP
80:B67F  16  16   REP #$30          ; The builder starts with both M and index widths set to 16 bits.
80:B681  16  16   JSR $B79D         ; Call the full horizontal row producer.
80:B684  16  16   PLP               ; Restore the status saved at wrapper entry.
```

### 80:B685

Wrapper return on the preload path.

```asm
; Source    M   X   Instruction       Interpretation
80:B685  16  16   RTS               ; The preload caller continues with a word accumulator and word indexes.
```

### 80:B79D

Start with 18 map cells. Split the first segment at the next 256-pixel boundary.

```asm
; Source    M   X   Instruction       Interpretation
80:B79D  16  16   JSR $B9CB         ; $B9CB computes the destination word address in +$10 and the 32-column layout byte address in +$14.
80:B7A0  16  16   LDA $00
80:B7A2  16  16   AND #$00F0
80:B7A5  16  16   LSR A
80:B7A6  16  16   LSR A
80:B7A7  16  16   LSR A
80:B7A8  16  16   LSR A
80:B7A9  16  16   STA $04           ; Save c = (X >> 4) & 15, the initial cell column within the scene.
80:B7AB  16  16   LDA #$0010
80:B7AE  16  16   SEC
80:B7AF  16  16   SBC $04
80:B7B1  16  16   STA $04           ; First segment length n = 16 - c, in the range 1 through 16.
80:B7B3  16  16   LDA #$0012
80:B7B6  16  16   SEC
80:B7B7  16  16   SBC $04
80:B7B9  16  16   STA $06           ; Unprocessed cells = 18 - n, in the range 2 through 17.
80:B7BB  16  16   LDA $00A5
80:B7BE  16  16   AND #$07FF        ; Mask the initial queue offset to eleven bits. No capacity reservation occurs here.
80:B7C1  16  16   CLC
80:B7C2  16  16   ADC #$F000
80:B7C5  16  16   STA $20           ; First record starts at $F000 plus the masked offset.
80:B7C7  16  16   LDA $04
80:B7C9  16  16   ASL A
80:B7CA  16  16   ASL A
80:B7CB  16  16   ADC #$0004        ; The two shifts cannot set carry for n at most 16. Add four bytes for a record header.
80:B7CE  16  16   ADC $20
80:B7D0  16  16   STA $24           ; Second record starts exactly 4 + 4n bytes after the first.
80:B7D2  16  16   LDA #$007E
80:B7D5  16  16   STA $22           ; Set the bank of the first indirect long destination to $7E.
80:B7D7  16  16   STA $26           ; Set the same bank on the second long pointer.
```

### 80:B7D9

Write two four-byte transfer headers with identical mode and byte count. Re-entry uses byte indexes already, and SEP sets both widths explicitly.

```asm
; Source    M   X   Instruction       Interpretation
80:B7D9  16  16   SEP #$30          ; Use byte indexes and accumulator to initialize both records.
80:B7DB   8   8   LDY #$00
80:B7DD   8   8   LDA #$80
80:B7DF   8   8   STA [$20],Y       ; Write $80 to the first transfer mode byte.
80:B7E1   8   8   STA [$24],Y       ; Write $80 to the second transfer mode byte.
80:B7E3   8   8   INY
80:B7E4   8   8   REP #$20
80:B7E6  16   8   LDA $10
80:B7E8  16   8   STA [$20],Y       ; Write the little-endian VRAM destination at offset 1.
80:B7EA  16   8   CLC
80:B7EB  16   8   ADC #$0020
80:B7EE  16   8   STA [$24],Y       ; The second record starts 32 destination words later.
80:B7F0  16   8   INY
80:B7F1  16   8   INY
80:B7F2  16   8   SEP #$20
80:B7F4   8   8   LDA $04
80:B7F6   8   8   ASL A
80:B7F7   8   8   ASL A
80:B7F8   8   8   STA [$20],Y       ; Header offset 3 gives the payload length in bytes, four per cell.
80:B7FA   8   8   STA [$24],Y       ; The two records have equal length.
80:B7FC   8   8   INY               ; Y now points to the first payload byte at offset 4.
```

### 80:B7FD

Resolve the first 16-bit cell ID in a scene segment.

```asm
; Source    M   X   Instruction       Interpretation
80:B7FD   8   8   SEP #$20
80:B7FF   8   8   LDA #$7E
80:B801   8   8   PHA
80:B802   8   8   PLB               ; Use DBR $7E to dereference the selected layer layout.
80:B803   8   8   LDA ($14)         ; Read one scene selector byte through the address at +$14.
80:B805   8   8   REP #$20
80:B807  16   8   AND #$00FF
80:B80A  16   8   XBA
80:B80B  16   8   ASL A             ; After zero extension and byte swap, shift once more for a 512-byte scene stride in 16-bit address arithmetic.
80:B80C  16   8   CLC
80:B80D  16   8   ADC $001FAB       ; Read the scene-array base from fixed bank zero, independent of DBR.
80:B811  16   8   STA $0E           ; Store the scene start.
80:B813  16   8   LDA $00
80:B815  16   8   AND #$00F0
80:B818  16   8   LSR A
80:B819  16   8   LSR A
80:B81A  16   8   LSR A
80:B81B  16   8   CLC
80:B81C  16   8   ADC $0E
80:B81E  16   8   STA $0E           ; Add two bytes per column within the scene.
80:B820  16   8   LDA $02
80:B822  16   8   AND #$00F0
80:B825  16   8   ASL A
80:B826  16   8   CLC
80:B827  16   8   ADC $0E
80:B829  16   8   STA $18           ; Add 32 bytes per row. The resulting pointer addresses one word in a 16 by 16 grid.
```

### 80:B82B

Expand each cell into four consecutive map words. The first two words enter the first record and the other two enter the second.

```asm
; Source    M   X   Instruction       Interpretation
80:B82B  16   8   SEP #$20
80:B82D   8   8   LDA #$7E
80:B82F   8   8   PHA
80:B830   8   8   PLB               ; Restore bank $7E before each scene-grid read.
80:B831   8   8   REP #$20
80:B833  16   8   LDA ($18)         ; Read the map ID as an unsigned word.
80:B835  16   8   ASL A
80:B836  16   8   ASL A
80:B837  16   8   ASL A
80:B838  16   8   CLC
80:B839  16   8   ADC $001FAD       ; Add the map pointer low word to eight times the ID. No bank carry is propagated.
80:B83D  16   8   STA $1C           ; Store the within-bank map address.
80:B83F  16   8   SEP #$20
80:B841   8   8   LDA $001FAF       ; Fetch the map bank independently from fixed bank zero.
80:B845   8   8   PHA
80:B846   8   8   PLB               ; Use the selected bank for all four indirect map reads.
80:B847   8   8   REP #$20
80:B849  16   8   LDA ($1C)         ; Read map word 0. Each pair of INC instructions advances the source pointer by two bytes.
80:B84B  16   8   INC $1C
80:B84D  16   8   INC $1C
80:B84F  16   8   STA [$20],Y       ; Write word 0 at the current first-record payload offset.
80:B851  16   8   INY
80:B852  16   8   INY
80:B853  16   8   LDA ($1C)
80:B855  16   8   INC $1C
80:B857  16   8   INC $1C
80:B859  16   8   STA [$20],Y       ; Write word 1 two bytes later in the first record.
80:B85B  16   8   DEY
80:B85C  16   8   DEY
80:B85D  16   8   LDA ($1C)         ; Y was rewound by two bytes to align the second record.
80:B85F  16   8   INC $1C
80:B861  16   8   INC $1C
80:B863  16   8   STA [$24],Y       ; Write word 2 at the matching offset in the second record.
80:B865  16   8   INY
80:B866  16   8   INY
80:B867  16   8   LDA ($1C)
80:B869  16   8   INC $1C
80:B86B  16   8   INC $1C
80:B86D  16   8   STA [$24],Y       ; Write word 3 two bytes later in the second record.
80:B86F  16   8   INY
80:B870  16   8   INY
80:B871  16   8   INC $18           ; Advance the grid word pointer by two bytes across this and the next increment.
80:B873  16   8   INC $18
80:B875  16   8   DEC $04           ; Count down the segment length.
80:B877  16   8   BNE $80:B82B      ; Another cell re-enters with M16 and 8-bit indexes.
```

### 80:B879

Finish the row or start another segment of up to sixteen cells.

```asm
; Source    M   X   Instruction       Interpretation
80:B879  16   8   LDA $06
80:B87B  16   8   BEQ $80:B8CB      ; A zero remainder finishes the row and publishes the queue end.
80:B87D  16   8   TYA
80:B87E  16   8   CLC
80:B87F  16   8   ADC $24
80:B881  16   8   STA $20           ; Append immediately after the second record. Y equals 4 + 4n.
80:B883  16   8   LDA $06
80:B885  16   8   CMP #$0010
80:B888  16   8   BCC $80:B897      ; A remainder below 16 fits in a final partial scene.
80:B88A  16   8   SEC
80:B88B  16   8   SBC #$0010
80:B88E  16   8   STA $06           ; Subtract a full scene. Only an initial column of 15 leaves one more cell after that scene.
80:B890  16   8   LDA #$0010
80:B893  16   8   STA $04           ; Process 16 cells next.
80:B895  16   8   BRA $80:B89B      ; Join the pointer and destination update.
```

### 80:B897

Tail segment shorter than a complete scene.

```asm
; Source    M   X   Instruction       Interpretation
80:B897  16   8   STA $04           ; The accumulator still holds the remainder.
80:B899  16   8   STZ $06           ; All remaining cells now belong to this segment.
```

### 80:B89B

Advance the layout column, reset horizontal cell position and alternate destination pages.

```asm
; Source    M   X   Instruction       Interpretation
80:B89B  16   8   ASL A
80:B89C  16   8   ASL A
80:B89D  16   8   CLC
80:B89E  16   8   ADC #$0004
80:B8A1  16   8   ADC $20
80:B8A3  16   8   STA $24           ; Second pointer again follows 4 + 4n bytes after the first.
80:B8A5  16   8   LDA $14
80:B8A7  16   8   INC A
80:B8A8  16   8   AND #$001F
80:B8AB  16   8   STA $0E           ; Keep the low five bits of the incremented layout address.
80:B8AD  16   8   LDA $14
80:B8AF  16   8   AND #$FFE0
80:B8B2  16   8   ORA $0E
80:B8B4  16   8   STA $14           ; Preserve the original row and replace only the column. Column 31 therefore wraps to zero in the same row.
80:B8B6  16   8   LDA $00
80:B8B8  16   8   ORA #$00FF
80:B8BB  16   8   INC A
80:B8BC  16   8   STA $00           ; OR with $00FF and increment to reach the next 256-pixel X boundary.
80:B8BE  16   8   LDA $10
80:B8C0  16   8   EOR #$0400        ; Toggle the destination page bit worth $0400 VRAM words.
80:B8C3  16   8   AND #$FFE0
80:B8C6  16   8   STA $10           ; Clear the five low address bits to start the new destination row at column zero.
80:B8C8  16   8   JMP $B7D9         ; Write headers and expand cells again without repeating the initial split.
```

### 80:B8CB

Publish the new end offset after all segments.

```asm
; Source    M   X   Instruction       Interpretation
80:B8CB  16   8   TYA
80:B8CC  16   8   CLC
80:B8CD  16   8   ADC $24           ; Y plus the second pointer low word is the exclusive end.
80:B8CF  16   8   SEC
80:B8D0  16   8   SBC #$F000
80:B8D3  16   8   STA $00A5         ; Store end minus $F000 at $00A5 without another mask. Each row consumes 144 payload bytes plus 8 per segment.
80:B8D6  16   8   RTS               ; Return with 16-bit accumulator and 8-bit indexes. The wrapper restores the saved flags.
```

### 80:BA69

Populate layer work words from foreground state.

```asm
; Source    M   X   Instruction       Interpretation
80:BA69  16  16   LDA #$5000
80:BA6C  16  16   STA $1FA1         ; Foreground destination base is $5000 VRAM words.
80:BA6F  16  16   LDA $1E4D
80:BA72  16  16   STA $1FA3         ; Copy the current foreground X from $1E4D.
80:BA75  16  16   LDA $1E50
80:BA78  16  16   STA $1FA5         ; Copy foreground Y from $1E50.
80:BA7B  16  16   LDA $1E6A
80:BA7E  16  16   STA $1FA7         ; Save the earlier X sample from $1E6A for shared work state.
80:BA81  16  16   LDA $1E6C
80:BA84  16  16   STA $1FA9         ; Save the earlier Y sample from $1E6C.
80:BA87  16  16   LDA #$E800
80:BA8A  16  16   STA $1FB0         ; Select foreground layout at $7E:E800.
80:BA8D  16  16   LDA #$2000
80:BA90  16  16   STA $1FAB         ; Select expanded scene words starting at $7E:2000.
80:BA93  16  16   LDA $0B95
80:BA96  16  16   STA $1FAD         ; Copy bytes $0B95 and $0B96 to the map pointer low word.
80:BA99  16  16   LDA $0B96
80:BA9C  16  16   STA $1FAE         ; Overwrite its high address byte with the same $0B96 and append the bank from $0B97.
80:BA9F  16  16   RTS
```

### 80:BAA0

Populate the same work words from background state.

```asm
; Source    M   X   Instruction       Interpretation
80:BAA0  16  16   LDA #$5800
80:BAA3  16  16   STA $1FA1         ; Background destination base is $5800 VRAM words.
80:BAA6  16  16   LDA $1E8D
80:BAA9  16  16   STA $1FA3         ; Copy background X, including any stage-specific change to $1E8D.
80:BAAC  16  16   LDA $1E90
80:BAAF  16  16   STA $1FA5         ; Copy background Y from $1E90.
80:BAB2  16  16   LDA $1EAA
80:BAB5  16  16   STA $1FA7         ; Copy the earlier background X from $1EAA.
80:BAB8  16  16   LDA $1EAC
80:BABB  16  16   STA $1FA9         ; Copy the earlier background Y from $1EAC.
80:BABE  16  16   LDA #$EC00
80:BAC1  16  16   STA $1FB0         ; Select background layout at $7E:EC00.
80:BAC4  16  16   LDA #$A600
80:BAC7  16  16   STA $1FAB         ; Select expanded scene words starting at $7E:A600.
80:BACA  16  16   LDA $0B98
80:BACD  16  16   STA $1FAD         ; Copy bytes $0B98 and $0B99 into the map pointer.
80:BAD0  16  16   LDA $0B99
80:BAD3  16  16   STA $1FAE         ; Overlap the address high byte and append the map bank from $0B9A.
80:BAD6  16  16   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-checkpoint-loader.md`
- `docs/parity/native-code/x1/x1-camera-scroll.md`
- `docs/parity/native-code/x1/x1-interrupts.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `docs/levels/native-stage-variants.md`
- `docs/parity/native-code/x1/x1-shared-80bad7.md`
- `docs/parity/native-code/x1/x1-service-80b5e6.md`
- `docs/parity/native-code/x1/x1-service-8082c8.md`
- `tools/parity/test_x1_pool_transfers.py`
- `XSharp/Engine/SnesColorComposition.cs`

## Open questions

- The fixture in test_x1_pool_transfers.py runs checkpoint dispatch at $80:9976 with D=0, DBR=$86 and M8/X8. It executes $80:BAD7 and both preloads. $80:8A45 transition reset and $80:B301 resource staging are omitted. The consumer runs separately at each scheduler wait and on return, with D=0, DBR=$80 and M8/X8. All fourteen internal waits at $80:B5A2 execute. In these cases seven 320-byte batches precede one 640-byte batch containing the final foreground and first background pairs. Seven more 320-byte batches follow. The fifteen batches contain 64 row requests per plane. A separate background preload one column left of CP3 at (1520,512) tests the $80:B88A edge case. Each row splits 1+16+1 cells across three scenes, giving eight 336-byte batches and 96 requests. All 1152 descriptor words match. A wait is not a display frame.
- The preload entry preserves DBR but inherits direct page and does not initialize it. The low-WRAM scratch interpretation assumes D = 0 and a data bank mapping low WRAM. Absolute accesses after the map read also depend on that mapping. This path does not prove every stage supplies a valid map bank or scene index.
- The checked writes are the four row stores at $80:B84F/B859/B863/B86D and their column counterparts at $80:B731/B73B/B747/B751. $80:BA09 sets DMA0 mode 1 with B-bus address $18. Each $420B request is checked against its $7E:F000 header, including $2115=$80 for rows and $81 for columns, VRAM word address at $2116 and payload byte count. The last request covering a word wins in this comparison. The test collects CPU requests in memory without modeling DMA latency or rendering.
- For stage $0B both layers use $95:A350. Start CP3 at (1536,512) or CP4 at (2704,512) after admission. Advance the foreground at $80:DE15 before background phase 4 at $80:DEF1. For CP3 use 51 deltas (0,4) then (0,3). For CP4 use 35 deltas (-4,4) then (-4,3). These are controlled coordinates, independent of the player follow clamp. Event 42 at (1664,656) compared with (1664,655), and event 59 moving left from (2832,624) to (2815,624) compared with (2816,624), change $212C/$212D/$2130/$2131 from $17/$00/$00/$00 to $17/$15/$02/$7F with all map requests and payloads unchanged. The event selects composition. The background map supplies the upper-priority area.
- At CP3 camera (1536,719), 328 row requests carry 11808 payload bytes including preload. World (1568,768) reads BG1 $1491 from $95:B120 and BG2 $34A7 from $95:AE38. Their last requests use row payload words $7E:F00C and $7E:F0AC for VRAM words $5004 and $5804. At CP4 (2560,655), 264 row and 72 column requests carry 14112 bytes. World (2656,768) reads the same pair through column payloads $7E:F004 and $7E:F08C for $500C and $580C. All 896 visible descriptors on each plane match the source layout at each camera, using camera Y plus one through Y plus 224 inclusive.
- Stage $02 CP0 changes the payload itself. Compare $1F88=$00 against $5C at (0,512), then 48 controlled steps (4,0). At foreground (192,512) and background (96,256), each run has 200 requests totaling 9216 bytes. Only BG1 payloads differ. Screen (96,192) samples foreground (288,705). The column word $7E:F034 for VRAM $5704 changes from $0000 at $98:8178 to $27A1 at $98:9560. Background (192,449) stays $180B at $98:9310 via $7E:F0D4 for $5B18. Both runs retain $17/$00/$00/$00. All 928 source descriptors per layer match, counting both partially visible rows.
- MMXCore.cs supplies the editor-side layout and map format. In XSharp SnesColorComposition.DrawBlendedLayers samples lower foreground and actors separately from upper background before ForegroundBlend.Composite. The CP3 and CP4 pair is consistent with this separation. Neither these port checks nor the editor reader establish object occlusion, palette timing, a complete movement path or rendered parity.
