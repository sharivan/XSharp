# X1 — Progression gates and foreground scene substitutions

The X1 USA loader expands one foreground directory, builds its scene definitions, then calls $80:BC72 before loading the other layer. The stage selects exactly one test of bit 14 in a weapon word. This is bit 6 of its high byte, independent of the low byte. Launch Octopus changes eight scene references in Sting Chameleon, Chill Penguin changes one in Flame Mammoth and Storm Eagle changes one in Spark Mandrill. Static expansion of the three original layouts and comparison of the 256 map words per affected scene gives 340, 16 and 32 changed map positions respectively. XSharp must interpret the copy offsets with a 32-byte row pitch even when the packed width is 31. The scene edits alone do not describe the independent effects on enemies, palettes or collision.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| WRAM | $1F7A | 1 | Current stage ID. The caller multiplies it by three for directory indexing. The variant routine masks off the adjacent byte after a word load. | `80:BADD`, `80:BAE2`, `80:BC72`, `80:BC75` |
| WRAM | $1F87 | 2 | Homing Torpedo word. On stage 02 only bit 14 selects the alternative foreground. The following BVC tests this via V. | `80:BCAB`, `80:BCAE` |
| WRAM | $1F95 | 2 | Shotgun Ice word. On stage 04 only bit 14 selects the alternative foreground. The following BVC tests this via V. | `80:BC87`, `80:BC8A` |
| WRAM | $1F8F | 2 | Storm Tornado word. On stage 06 only bit 14 selects the alternative foreground. The following BVC tests this via V. | `80:BC99`, `80:BC9C` |
| Loader direct page | +$D7 | 2 | Byte offset into two word tables. Zero selects the foreground, two selects the second layer. | `80:BAE8`, `80:BB35`, `80:BB37`, `80:BB80`, `80:BBBC` |
| Loader direct page | +$10 | 3 | Long pointer to compressed layout, overwritten with $7E:F000 after decoding. The initial bank write also touches the following scratch byte. | `80:BAED`, `80:BAF2`, `80:BC19`, `80:BC50`, `80:BC54`, `80:BC58`, `80:BB93` |
| Loader direct page | +$18 | 3 | Long pointer to scene records. A record holds 64 word block IDs in row order and occupies $80 bytes. | `80:BAF7`, `80:BAFC`, `80:BBD2`, `80:BC0C` |
| Loader direct page | +$20 | 3 | Long pointer to eight-byte block records. Four little-endian map words in upper left, upper right, lower left, lower right order. | `80:BB01`, `80:BB06`, `80:BBD8`, `80:BBE0`, `80:BBE8`, `80:BBF0` |
| Decoded layout at $7E:F000 | +$00 | 3 | Byte width, height and scene count. The packed scene grid starts at +$03. Stages 02, 04 and 06 have headers (32,6,61), (32,4,51) and (31,5,48) in decimal. | `80:BC1B`, `80:BC22`, `80:BC29`, `80:BC3E`, `80:BB72`, `80:BB77`, `80:BBB5` |
| WRAM | $7E:E800 | 1024 | Foreground grid. One scene ID per byte with a 32-byte row pitch. For a packed source of width w, native offset t uses packed index (t >> 5) * w + (t & 31) within the populated columns. | `80:BC63`, `80:BB95`, `80:BBA2`, `80:BC92`, `80:BCA4`, `80:BCB4`, `80:BCBC`, `80:BCC4`, `80:BCCC` |
| Foreground scene definitions at $7E:2000 | + scene ID * $0200 | 512 | One expanded scene contains 16 by 16 map words, row pitch $20 bytes. Compare corresponding map words in source and old destination definitions to count changed positions. | `80:BBDA`, `80:BBE2`, `80:BBEA`, `80:BBF2`, `80:BC03` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:BADB` | `5B BC` | `80` | `80:BC5B` | `80:BADA` | Clear the two scene grids. |
| `80:BB23` | `6A BB` | `80` | `80:BB6A` | `80:BB22` | Load the foreground before any substitution. |
| `80:BB26` | `72 BC` | `80` | `80:BC72` | `80:BB25` | Dispatch by stage and acquisition bit after expansion. |
| `80:BB6D` | `15 BC` | `80` | `80:BC15` | `80:BB6C` | Decode the selected layout stream. |
| `86:8D2A` | `00 80 92` | encoded | `92:8000` | `80:BAEA` | Foreground layout pointer for stage 02. The load at the recorded use reads the address word from a three-byte directory entry at $86:8D24 plus three times the stage. The following indexed load supplies its bank. |
| `86:8D30` | `0A 81 92` | encoded | `92:810A` | `80:BAEA` | Foreground layout pointer for stage 04. The load at the recorded use reads the address word from a three-byte directory entry at $86:8D24 plus three times the stage. The following indexed load supplies its bank. |
| `86:8D36` | `1A 82 92` | encoded | `92:821A` | `80:BAEA` | Foreground layout pointer for stage 06. The load at the recorded use reads the address word from a three-byte directory entry at $86:8D24 plus three times the stage. The following indexed load supplies its bank. |
| `86:8D99` | `00 90 92` | encoded | `92:9000` | `80:BAF4` | Foreground scene pointer for stage 02. The load at the recorded use reads the address word from a three-byte directory entry at $86:8D93 plus three times the stage. The following indexed load supplies its bank. |
| `86:8D9F` | `80 8A 93` | encoded | `93:8A80` | `80:BAF4` | Foreground scene pointer for stage 04. The load at the recorded use reads the address word from a three-byte directory entry at $86:8D93 plus three times the stage. The following indexed load supplies its bank. |
| `86:8DA5` | `80 E5 93` | encoded | `93:E580` | `80:BAF4` | Foreground scene pointer for stage 06. The load at the recorded use reads the address word from a three-byte directory entry at $86:8D93 plus three times the stage. The following indexed load supplies its bank. |
| `86:8E08` | `00 80 96` | encoded | `96:8000` | `80:BAFE` | Foreground block pointer for stage 02. The load at the recorded use reads the address word from a three-byte directory entry at $86:8E02 plus three times the stage. The following indexed load supplies its bank. |
| `86:8E0E` | `B0 AF 96` | encoded | `96:AFB0` | `80:BAFE` | Foreground block pointer for stage 04. The load at the recorded use reads the address word from a three-byte directory entry at $86:8E02 plus three times the stage. The following indexed load supplies its bank. |
| `86:8E14` | `30 95 97` | encoded | `97:9530` | `80:BAFE` | Foreground block pointer for stage 06. The load at the recorded use reads the address word from a three-byte directory entry at $86:8E02 plus three times the stage. The following indexed load supplies its bank. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:BAD8

Set byte widths for stage indexing, then assemble foreground pointers. The stage loading path at $80:9E00 calls $80:BAD7, which saves status immediately before this SEP.

```asm
; Source    M   X   Instruction       Interpretation
80:BAD8   8   8   SEP #$30          ; Set both widths to eight bits independently of the incoming status.
80:BADA   8   8   JSR $BC5B         ; Clear both scene grids. The helper returns with byte widths.
80:BADD   8   8   LDA $1F7A         ; Read the stage byte. The following shift and addition form three times its value.
80:BAE0   8   8   ASL A
80:BAE1   8   8   CLC
80:BAE2   8   8   ADC $1F7A
80:BAE5   8   8   TAX               ; All five directories use this same byte offset into three-byte entries.
80:BAE6   8   8   REP #$20          ; Use word loads and stores with an eight-bit index.
80:BAE8  16   8   STZ $D7           ; Start with layer offset zero for the foreground.
80:BAEA  16   8   LDA $8D24,X       ; Read the low word of the stage layout pointer from DBR $86.
80:BAED  16   8   STA $10           ; Install its low word in direct page.
80:BAEF  16   8   LDA $8D26,X       ; The low byte of this second word is the bank. The next byte is outside the logical pointer.
80:BAF2  16   8   STA $12           ; Only $12 participates in [$10],Y. This word store also writes $13.
80:BAF4  16   8   LDA $8D93,X       ; Select the foreground scene definitions by the same stage offset.
80:BAF7  16   8   STA $18           ; Write the low word of the pointer to the scene records.
80:BAF9  16   8   LDA $8D95,X       ; Fetch the bank and one following byte.
80:BAFC  16   8   STA $1A           ; Complete [$18],Y with the low byte of this store.
80:BAFE  16   8   LDA $8E02,X       ; Select the block definitions used by this stage.
80:BB01  16   8   STA $20           ; Store the low word of the block pointer.
80:BB03  16   8   LDA $8E04,X       ; Fetch the block bank and one following byte.
80:BB06  16   8   STA $22           ; Complete [$20],Y with the low byte of this store.
80:BB08  16   8   LDA $8E71,X       ; Read the low word of the map definition pointer.
80:BB0B  16   8   STA $0B95         ; Retain the map pointer outside the unpacking scratch space.
80:BB0E  16   8   LDA $8EE0,X       ; Read the low word of the collision pointer.
80:BB11  16   8   STA $0B92         ; Retain the collision pointer separately from scene references.
80:BB14  16   8   SEP #$20          ; Reduce A to one byte for the final two bank stores.
80:BB16   8   8   LDA $8E73,X       ; Read the map bank from the third entry byte.
80:BB19   8   8   STA $0B97         ; Complete the map pointer.
80:BB1C   8   8   LDA $8EE2,X       ; Read the collision bank.
80:BB1F   8   8   STA $0B94         ; Complete the collision pointer.
80:BB22   8   8   JSR $BB6A         ; Expand the layout and scene maps. REP at $80:BBB0 leaves both widths at sixteen bits through RTS at $80:BC14.
```

### 80:BB25

Alter the expanded foreground before switching directory sets.

```asm
; Source    M   X   Instruction       Interpretation
80:BB25  16  16   JSR $BC72         ; The foreground grid is ready. Run one stage-dependent substitution, returning with word widths.
80:BB28  16  16   SEP #$30          ; Re-establish byte widths for the next stage index.
80:BB2A   8   8   LDA $1F7A
80:BB2D   8   8   ASL A
80:BB2E   8   8   CLC
80:BB2F   8   8   ADC $1F7A
80:BB32   8   8   TAX
80:BB33   8   8   REP #$20          ; Use word operations again for the next directory.
80:BB35  16   8   INC $D7           ; The first of two increments moves the layer index from zero toward two.
80:BB37  16   8   INC $D7           ; Select the second word in each layer offset table.
80:BB39  16   8   LDA $8F4F,X       ; Begin reading a different layout directory. The foreground change was confined to the first grid.
```

### 80:BB6A

Unpack the directory into a fixed-pitch scene grid and expand each scene from 8 by 8 blocks to 16 by 16 map words.

```asm
; Source    M   X   Instruction       Interpretation
80:BB6A   8   8   REP #$10          ; The caller passes a byte accumulator. Widen X and Y for the compressed stream and WRAM offsets.
80:BB6C   8  16   JSR $BC15         ; Expand the stream and redirect [$10] to $7E:F000. A remains eight bits.
80:BB6F   8  16   LDY #$0000
80:BB72   8  16   LDA [$10],Y       ; Read the packed row width.
80:BB74   8  16   STA $00           ; Save the number of source bytes to consume per row.
80:BB76   8  16   INY
80:BB77   8  16   LDA [$10],Y       ; Read the row count.
80:BB79   8  16   STA $01           ; Use this count to terminate the outer loop.
80:BB7B   8  16   INY
80:BB7C   8  16   INY               ; Skip the scene count at header offset two. Y now indexes the first scene ID.
80:BB7D   8  16   LDA #$00
80:BB7F   8  16   XBA               ; Zero the hidden high accumulator byte before transferring the byte layer selector into X.
80:BB80   8  16   LDA $D7
80:BB82   8  16   TAX
80:BB83   8  16   LDA $8D1C,X       ; Read the low byte of the layer offset at $86:8D1C plus the selector.
80:BB86   8  16   STA $04           ; Store the low byte of the row base.
80:BB88   8  16   LDA $8D1D,X       ; Read the high byte. The two word offsets are $0000 and $0400.
80:BB8B   8  16   STA $05           ; Complete the row base in direct page.
80:BB8D   8  16   LDX $04           ; Reload the destination offset from the row base, independent of the preceding packed width.
80:BB8F   8  16   LDA $00
80:BB91   8  16   STA $02           ; Reset the remaining byte count to the packed width.
80:BB93   8  16   LDA [$10],Y       ; Read one scene ID from the contiguous decoded stream.
80:BB95   8  16   STA $7EE800,X     ; Write a byte into the expanded scene directory.
80:BB99   8  16   INY
80:BB9A   8  16   INX
80:BB9B   8  16   DEC $02           ; Consume one column.
80:BB9D   8  16   BNE $80:BB93      ; Continue through the packed width. Stage 06 consumes 31 bytes per row.
80:BB9F   8  16   LDA $04
80:BBA1   8  16   CLC
80:BBA2   8  16   ADC #$20          ; Advance the previous row base by 32, regardless of the number of bytes written.
80:BBA4   8  16   STA $04           ; Commit the new low byte.
80:BBA6   8  16   LDA $05
80:BBA8   8  16   ADC #$00          ; Propagate carry to the high byte of the row base.
80:BBAA   8  16   STA $05           ; Commit the high byte.
80:BBAC   8  16   DEC $01           ; Consume one row.
80:BBAE   8  16   BNE $80:BB8D      ; Reload X for the next row while retaining contiguous source index Y.
80:BBB0   8  16   REP #$30          ; Both A and the indexes stay sixteen bits for scene expansion and the return to the variant caller.
80:BBB2  16  16   LDY #$0002
80:BBB5  16  16   LDA [$10],Y       ; Load the header scene count and first scene ID together.
80:BBB7  16  16   AND #$00FF        ; Discard the adjacent ID.
80:BBBA  16  16   STA $00           ; Reuse the former width and height bytes as a word countdown.
80:BBBC  16  16   LDA $D7
80:BBBE  16  16   TAX
80:BBBF  16  16   LDA $8D20,X       ; The layer selector indexes $86:8D20. Foreground output starts at offset zero.
80:BBC2  16  16   TAX
80:BBC3  16  16   LDY #$0000
80:BBC6  16  16   PHY               ; Save the start of the current 128-byte scene record.
80:BBC7  16  16   LDA #$0008
80:BBCA  16  16   STA $02           ; Set the block row counter to eight.
80:BBCC  16  16   LDA #$0008
80:BBCF  16  16   STA $04           ; Reset the block column counter to eight.
80:BBD1  16  16   PHY               ; Preserve the scene cursor while Y is used for a block lookup.
80:BBD2  16  16   LDA [$18],Y       ; Read the block number from the scene. Three shifts convert it to an eight-byte offset.
80:BBD4  16  16   ASL A
80:BBD5  16  16   ASL A
80:BBD6  16  16   ASL A
80:BBD7  16  16   TAY
80:BBD8  16  16   LDA [$20],Y       ; Read the first of four map words in the block definition.
80:BBDA  16  16   STA $7E2000,X     ; Place the upper left map word.
80:BBDE  16  16   INY
80:BBDF  16  16   INY
80:BBE0  16  16   LDA [$20],Y       ; Read the second word.
80:BBE2  16  16   STA $7E2002,X     ; Place the upper right word, two bytes to the right.
80:BBE6  16  16   INY
80:BBE7  16  16   INY
80:BBE8  16  16   LDA [$20],Y       ; Read the third word.
80:BBEA  16  16   STA $7E2020,X     ; Place the lower left word one 16-word row down.
80:BBEE  16  16   INY
80:BBEF  16  16   INY
80:BBF0  16  16   LDA [$20],Y       ; Read the last word.
80:BBF2  16  16   STA $7E2022,X     ; Place the lower right word.
80:BBF6  16  16   PLY               ; Recover the scene cursor. Advance it by two bytes and X by four bytes.
80:BBF7  16  16   INY
80:BBF8  16  16   INY
80:BBF9  16  16   INX
80:BBFA  16  16   INX
80:BBFB  16  16   INX
80:BBFC  16  16   INX
80:BBFD  16  16   DEC $04           ; Consume one two-map-wide block.
80:BBFF  16  16   BNE $80:BBD1      ; Process the next block in this row if any remain.
80:BC01  16  16   TXA
80:BC02  16  16   CLC
80:BC03  16  16   ADC #$0020        ; Skip the second map row already written by the lower pair of stores.
80:BC06  16  16   TAX
80:BC07  16  16   DEC $02           ; Consume one block row.
80:BC09  16  16   BNE $80:BBCC      ; Loop until eight pairs of map rows have been written.
80:BC0B  16  16   PLA               ; Restore the saved scene base into A.
80:BC0C  16  16   ADC #$0080        ; Add 128 bytes for the next scene record. The previous X addition does not carry for the reviewed foreground sizes.
80:BC0F  16  16   TAY
80:BC10  16  16   DEC $00           ; Consume one scene definition.
80:BC12  16  16   BNE $80:BBC6      ; Expand all definitions, including the scenes used only for a route change.
80:BC14  16  16   RTS               ; Return to the caller with both widths still at sixteen bits.
```

### 80:BC15

Copy the three header bytes and expand pairs of run control and initial scene ID into consecutive bytes.

```asm
; Source    M   X   Instruction       Interpretation
80:BC15   8  16   LDY #$0000        ; Input Y and output X both start at zero.
80:BC18   8  16   TYX
80:BC19   8  16   LDA [$10],Y       ; Read the packed width from the long pointer.
80:BC1B   8  16   STA $7EF000       ; Copy the width.
80:BC1F   8  16   INY
80:BC20   8  16   LDA [$10],Y       ; Read the height.
80:BC22   8  16   STA $7EF001       ; Copy the height.
80:BC26   8  16   INY
80:BC27   8  16   LDA [$10],Y       ; Read the number of scene definitions.
80:BC29   8  16   STA $7EF002       ; Copy the count, completing the header.
80:BC2D   8  16   INY
80:BC2E   8  16   LDA [$10],Y       ; Fetch a run control byte.
80:BC30   8  16   CMP #$FF
80:BC32   8  16   BEQ $80:BC4E      ; A control of $FF ends the stream without consuming a value byte.
80:BC34   8  16   STA $01           ; Retain bit 7 to choose repeated or incrementing output.
80:BC36   8  16   AND #$7F
80:BC38   8  16   STA $00           ; Keep the low seven bits as the byte countdown.
80:BC3A   8  16   INY
80:BC3B   8  16   LDA [$10],Y       ; Load the initial scene ID of this run.
80:BC3D   8  16   INY
80:BC3E   8  16   STA $7EF003,X     ; Append one scene reference after the three-byte header.
80:BC42   8  16   BIT $01           ; BIT exposes bit 7 of the control in N without changing A.
80:BC44   8  16   BMI $80:BC47      ; Skip the increment for a repeated run.
80:BC46   8  16   INC A             ; With bit 7 clear the next output ID increases by one.
80:BC47   8  16   INX
80:BC48   8  16   DEC $00           ; Decrement after writing the byte.
80:BC4A   8  16   BNE $80:BC3E      ; Stay in this run until its count is exhausted.
80:BC4C   8  16   BRA $80:BC2E      ; Read another control.
```

### 80:BC4E

Retarget the layout cursor to the decoded header.

```asm
; Source    M   X   Instruction       Interpretation
80:BC4E   8  16   LDA #$00
80:BC50   8  16   STA $10           ; Replace the low address byte by zero.
80:BC52   8  16   LDA #$F0
80:BC54   8  16   STA $11           ; Set the high address byte to $F0.
80:BC56   8  16   LDA #$7E
80:BC58   8  16   STA $12           ; Set the bank to $7E, completing the pointer to decoded WRAM.
80:BC5A   8  16   RTS               ; Return with byte A and word indexes.
```

### 80:BC5B

Clear the two scene grids before loading either layer.

```asm
; Source    M   X   Instruction       Interpretation
80:BC5B   8   8   REP #$30          ; Widen both register groups for paired word writes.
80:BC5D  16  16   LDX #$03FE        ; Begin at the last even offset of a $400-byte grid.
80:BC60  16  16   LDA #$0000
80:BC63  16  16   STA $7EE800,X     ; Zero two foreground scene bytes, including unused padding.
80:BC67  16  16   STA $7EEC00,X     ; Clear the matching pair in the second grid.
80:BC6B  16  16   DEX
80:BC6C  16  16   DEX
80:BC6D  16  16   BPL $80:BC63      ; After subtracting two, continue down to offset zero inclusive.
80:BC6F  16  16   SEP #$30          ; Restore byte widths for the stage index.
80:BC71   8   8   RTS
```

### 80:BC72

Dispatch by the low stage byte. On stage 04 test the Chill Penguin weapon and replace a single scene.

```asm
; Source    M   X   Instruction       Interpretation
80:BC72  16  16   LDA $1F7A         ; The loader passes word widths. The word spans the stage and an adjacent byte.
80:BC75  16  16   AND #$00FF        ; Use only the stage ID.
80:BC78  16  16   CMP #$0002
80:BC7B  16  16   BEQ $80:BCAB      ; Stage 02 takes the Launch Octopus test for Sting Chameleon.
80:BC7D  16  16   CMP #$0006
80:BC80  16  16   BEQ $80:BC99      ; Stage 06 takes the Storm Eagle test for Spark Mandrill.
80:BC82  16  16   CMP #$0004
80:BC85  16  16   BNE $80:BCD0      ; Every remaining stage except 04 returns without writing.
80:BC87  16  16   BIT $1F95         ; BIT in word mode sets V from bit 6 of $1F96, the Shotgun Ice acquisition flag.
80:BC8A  16  16   BVC $80:BCD0      ; Clear V skips the Flame Mammoth substitution regardless of ammo.
80:BC8C  16  16   SEP #$20          ; Use byte A so the neighboring scene stays unchanged.
80:BC8E   8  16   LDA $7EE860       ; Read row 3, column 0 of the foreground, scene $28 for this stage.
80:BC92   8  16   STA $7EE840       ; Replace scene $0C at row 2, column 0. Its definition differs at 16 map positions.
80:BC96   8  16   REP #$20          ; Rejoin the caller in word mode.
80:BC98  16  16   RTS
```

### 80:BC99

On stage 06 test Storm Tornado and apply the Spark Mandrill scene replacement.

```asm
; Source    M   X   Instruction       Interpretation
80:BC99  16  16   BIT $1F8F         ; Test bit 14 of the word at $1F8F, high byte $1F90 bit 6.
80:BC9C  16  16   BVC $80:BCD0      ; Return without writing when the acquisition bit is clear.
80:BC9E  16  16   SEP #$20          ; Limit the copy to one scene byte.
80:BCA0   8  16   LDA $7EE880       ; Read scene $25 at row 4, column 0. This is packed index 124 before the pitch conversion.
80:BCA4   8  16   STA $7EE860       ; Replace $0D at row 3, column 0, packed index 93. The two definitions differ at 32 positions.
80:BCA8   8  16   REP #$20          ; Restore word A before returning.
80:BCAA  16  16   RTS
```

### 80:BCAB

On stage 02 test Homing Torpedo and apply four little-endian word copies for Sting Chameleon.

```asm
; Source    M   X   Instruction       Interpretation
80:BCAB  16  16   BIT $1F87         ; Test bit 14 of the word at $1F87, high byte $1F88 bit 6.
80:BCAE  16  16   BVC $80:BCD0      ; Skip all eight substitutions when the acquisition bit is clear.
80:BCB0  16  16   LDA $7EE8A0       ; Read IDs $34 and $35 from row 5, columns 0 and 1.
80:BCB4  16  16   STA $7EE864       ; Replace $2E and $2F at row 3, columns 4 and 5. Their changes total 16 and 128 map positions respectively.
80:BCB8  16  16   LDA $7EE8A2       ; Read $36 and $37 from row 5, columns 2 and 3.
80:BCBC  16  16   STA $7EE866       ; Replace $30 and $31 at row 3, columns 6 and 7, changing 120 and 16 map positions.
80:BCC0  16  16   LDA $7EE8A4       ; Read $38 and $39 from row 5, columns 4 and 5.
80:BCC4  16  16   STA $7EE841       ; The odd destination is intentional. Replace $1C and $1D at row 2, columns 1 and 2, changing 16 and 22 positions.
80:BCC8  16  16   LDA $7EE8A6       ; Read $3A and $3B from row 5, columns 6 and 7.
80:BCCC  16  16   STA $7EE843       ; Replace $1E and $1F at row 2, columns 3 and 4, changing 2 and 20 positions. All four pairs sum to 340.
80:BCD0  16  16   RTS               ; Shared no-change return and successful stage 02 return. Both widths remain sixteen bits.
```

## Sources

- `docs/levels/native-stage-variants.md`
- `docs/levels/x1-power-plant.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp/Engine/IO/ForegroundVariant.cs`

## Open questions

- Static inspection and direct data comparison on the local USA revision only. No emulator, frame comparison or managed test was run.
- Directory accesses assume DBR $86, consistent with the bank load at $80:801B and the three MMXCore directory bases. The full calling chain was not traced for every load path.
- Only the scene substitutions are counted. Water state, frozen lava collision, palette changes, actor suppression and the circumstances that set each weapon bit need separate checks.
