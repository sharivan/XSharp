# X3 — Two-pass layout selection and scene expansion

The X3 USA stage loader computes a three-byte directory offset separately for both layers. Stage 2 with Volt Catfish acquired uses row 14, stage 3 with Blast Hornet acquired uses row 15, and stage 14 always uses row 16. Stage 11 keeps row 11. These indices are decimal. A direct static expansion of all six rows found byte-identical compressed foreground grids within each pair despite distinct pointers. The pairs 2/14, 3/15 and 11/16 differ in 5, 10 and 47 raw scene records respectively. Resolving the block indices reduces these to 4, 5 and 44 distinct changed scene definitions and 154, 117 and 3,846 changed map cells in the placed foreground. Each pair shares both foreground map and collision tables and all four background pointers. XSharp must select the scene and block tables together even when the grid bytes match.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FAE | 1 | Original event-stage ID. The selector reads it twice during the load and never writes its replacement back. | `00:BE98`, `00:BEC1` |
| Low WRAM | $1FC0 | 1 | Bit 6 of Volt Catfish weapon status chooses the alternate Buffalo row. The other bits cannot affect BVC. | `00:BEA7`, `00:BEAA` |
| Low WRAM | $1FBE | 1 | Bit 6 of Blast Hornet weapon status chooses the alternate Beetle row. | `00:BEB2`, `00:BEB5` |
| Low WRAM | $0000 | 1 | Temporary row before multiplication by three. This absolute address is reused by the run counter when the direct page is zero. | `00:BEC4`, `00:BEC9` |
| Direct page | +$D6 | 2 | Layer offset in bytes. Zero selects foreground and two selects background in each pair of destination words. | `00:BD17`, `00:BD5B`, `00:BD5D`, `00:BDA6`, `00:BDE2` |
| Direct page | +$10 | 3 | Compressed layout pointer. A fourth byte is written by the second word store but ignored by long indirect reads. The run decoder replaces this pointer with $7E:F000. | `00:BD1C`, `00:BD21`, `00:BD62`, `00:BD67`, `00:BE3F`, `00:BE76`, `00:BE7A`, `00:BE7E`, `00:BD98` |
| Direct page | +$18 | 3 | Pointer to 128-byte scene records. Each contains 64 little-endian block indices in row-major order. | `00:BD26`, `00:BD2B`, `00:BD6C`, `00:BD71`, `00:BDF8` |
| Direct page | +$20 | 3 | Pointer to eight-byte block records. Four consecutive map words are placed as a two-by-two square. | `00:BD30`, `00:BD35`, `00:BD76`, `00:BD7B`, `00:BDFE`, `00:BE06`, `00:BE0E`, `00:BE16` |
| Low WRAM | $09C2 | 3 | Persistent foreground collision table pointer, stored as a low word followed by a bank byte. | `00:BD40`, `00:BD4E` |
| Low WRAM | $09C5 | 3 | Persistent foreground map table pointer. Each reviewed pair shares this pointer even though the chosen scene and block addresses differ. | `00:BD3A`, `00:BD48` |
| Low WRAM | $09C8 | 3 | Persistent background map table pointer. This pass leaves the foreground collision pointer intact. | `00:BD80`, `00:BD88` |
| Bank $06 | $89AB | 4 | Two little-endian destination offsets $0000 and $0400, relative to $7E:E800. Indexed by the layer offset in bytes. | `00:BDA9`, `00:BDAE` |
| Bank $06 | $89AF | 4 | Two little-endian destination offsets $0000 and $7E00, relative to $7E:2800. The second layer therefore starts at $7E:A600. | `00:BDE5`, `00:BE00` |
| Layout header in ROM and WRAM | +$00 | 3 | Width and height in scenes, then the number of scene definitions, each one byte. Packed scene IDs start at offset three in the decompressed buffer. | `00:BE41`, `00:BE48`, `00:BE4F`, `00:BD98`, `00:BD9D`, `00:BDDB` |
| Layout run after the header | +$00 | 1 | Control byte. $FF terminates immediately. Otherwise bit 7 chooses repetition over incrementing and bits 0 through 6 provide a decrement-after-write counter. | `00:BE54`, `00:BE58`, `00:BE5C`, `00:BE68`, `00:BE6A`, `00:BE6E` |
| Layout run after the header | +$01 | 1 | First scene ID of this run. The unpacked output is consecutive even across row boundaries. | `00:BE61`, `00:BE64` |
| Direct page | +$00 | 2 | During unpacking the low byte is the remaining run length and the high byte is the control. Grid installation replaces them with width and remaining rows. The scene loop reuses the word as its remaining record count. | `00:BE5E`, `00:BE5A`, `00:BD9A`, `00:BD9F`, `00:BDE0`, `00:BE36` |
| Direct page | +$02 | 2 | The low byte counts grid columns. The word later counts block rows in one scene. | `00:BDB7`, `00:BDC1`, `00:BDF0`, `00:BE2D` |
| Direct page | +$04 | 2 | Grid row destination offset, later reused to count blocks in one row of a scene. | `00:BDAC`, `00:BDB1`, `00:BDCA`, `00:BDD0`, `00:BDF5`, `00:BE23` |
| WRAM bank $7E | $E800 | 1024 | Foreground scene grid in bytes, padded to a 32-byte row pitch. | `00:BE89`, `00:BDBB`, `00:BDCA` |
| WRAM bank $7E | $EC00 | 1024 | Background scene grid at foreground base plus $0400. Short rows retain zero padding. | `00:BE8D`, `00:BDAE`, `00:BDBB` |
| WRAM scene definition | +$00 | 512 | One expanded scene at $7E:2800 or $7E:A600 plus scene ID times $0200. Each row has sixteen map words. | `00:BDE5`, `00:BE00`, `00:BE08`, `00:BE10`, `00:BE18`, `00:BE29` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:BD10` | `81 BE` | `00` | `00:BE81` | `00:BD0F` | Initialize both scene planes before selection. |
| `00:BD13` | `98 BE` | `00` | `00:BE98` | `00:BD12` | Compute the foreground row offset. |
| `00:BD52` | `90 BD` | `00` | `00:BD90` | `00:BD51` | Decode the foreground using layer selector zero. |
| `00:BD57` | `98 BE` | `00` | `00:BE98` | `00:BD56` | Recompute the background row offset. |
| `00:BD8C` | `90 BD` | `00` | `00:BD90` | `00:BD8B` | Decode the background using layer selector two. |
| `00:BD93` | `3B BE` | `00` | `00:BE3B` | `00:BD92` | Use the same run decoder for foreground and background scene IDs. |
| `06:89B9` | `F8 F8 35` | encoded | `35:F8F8` | `00:BD19` | Blizzard Buffalo ordinary foreground compressed layout, row 2 at byte offset $06. |
| `06:89DD` | `66 F9 35` | encoded | `35:F966` | `00:BD19` | Blizzard Buffalo alternate foreground compressed layout, row 14 at byte offset $2A. |
| `06:89BC` | `9E F9 35` | encoded | `35:F99E` | `00:BD19` | Gravity Beetle ordinary foreground compressed layout, row 3 at byte offset $09. |
| `06:89E0` | `EE F9 35` | encoded | `35:F9EE` | `00:BD19` | Gravity Beetle alternate foreground compressed layout, row 15 at byte offset $2D. |
| `06:89D4` | `98 FD 35` | encoded | `35:FD98` | `00:BD19` | Doppler II ordinary foreground compressed layout, row 11 at byte offset $21. |
| `06:89E3` | `FE FD 35` | encoded | `35:FDFE` | `00:BD19` | Doppler II alternate foreground compressed layout, row 16 at byte offset $30. |
| `06:8A28` | `80 C4 38` | encoded | `38:C480` | `00:BD23` | Blizzard Buffalo ordinary foreground scene index records, row 2 at byte offset $06. |
| `06:8A4C` | `00 80 15` | encoded | `15:8000` | `00:BD23` | Blizzard Buffalo alternate foreground scene index records, row 14 at byte offset $2A. |
| `06:8A2B` | `00 80 3D` | encoded | `3D:8000` | `00:BD23` | Gravity Beetle ordinary foreground scene index records, row 3 at byte offset $09. |
| `06:8A4F` | `00 99 15` | encoded | `15:9900` | `00:BD23` | Gravity Beetle alternate foreground scene index records, row 15 at byte offset $2D. |
| `06:8A43` | `80 DA 34` | encoded | `34:DA80` | `00:BD23` | Doppler II ordinary foreground scene index records, row 11 at byte offset $21. |
| `06:8A52` | `80 83 33` | encoded | `33:8380` | `00:BD23` | Doppler II alternate foreground scene index records, row 16 at byte offset $30. |
| `06:8A97` | `00 CF 16` | encoded | `16:CF00` | `00:BD2D` | Blizzard Buffalo ordinary foreground block definitions, row 2 at byte offset $06. |
| `06:8ABB` | `00 80 37` | encoded | `37:8000` | `00:BD2D` | Blizzard Buffalo alternate foreground block definitions, row 14 at byte offset $2A. |
| `06:8A9A` | `20 8C 17` | encoded | `17:8C20` | `00:BD2D` | Gravity Beetle ordinary foreground block definitions, row 3 at byte offset $09. |
| `06:8ABE` | `40 A7 37` | encoded | `37:A740` | `00:BD2D` | Gravity Beetle alternate foreground block definitions, row 15 at byte offset $2D. |
| `06:8AB2` | `B8 AE 35` | encoded | `35:AEB8` | `00:BD2D` | Doppler II ordinary foreground block definitions, row 11 at byte offset $21. |
| `06:8AC1` | `60 C8 35` | encoded | `35:C860` | `00:BD2D` | Doppler II alternate foreground block definitions, row 16 at byte offset $30. |
| `06:8B06` | `00 C0 18` | encoded | `18:C000` | `00:BD37` | Blizzard Buffalo ordinary foreground map definitions, row 2 at byte offset $06. |
| `06:8B2A` | `00 C0 18` | encoded | `18:C000` | `00:BD37` | Blizzard Buffalo alternate foreground map definitions, row 14 at byte offset $2A. |
| `06:8B09` | `C8 D7 18` | encoded | `18:D7C8` | `00:BD37` | Gravity Beetle ordinary foreground map definitions, row 3 at byte offset $09. |
| `06:8B2D` | `C8 D7 18` | encoded | `18:D7C8` | `00:BD37` | Gravity Beetle alternate foreground map definitions, row 15 at byte offset $2D. |
| `06:8B21` | `A0 E9 33` | encoded | `33:E9A0` | `00:BD37` | Doppler II ordinary foreground map definitions, row 11 at byte offset $21. |
| `06:8B30` | `A0 E9 33` | encoded | `33:E9A0` | `00:BD37` | Doppler II alternate foreground map definitions, row 16 at byte offset $30. |
| `06:8B75` | `00 D8 14` | encoded | `14:D800` | `00:BD3D` | Blizzard Buffalo ordinary foreground collision data, row 2 at byte offset $06. |
| `06:8B99` | `00 D8 14` | encoded | `14:D800` | `00:BD3D` | Blizzard Buffalo alternate foreground collision data, row 14 at byte offset $2A. |
| `06:8B78` | `F9 DA 14` | encoded | `14:DAF9` | `00:BD3D` | Gravity Beetle ordinary foreground collision data, row 3 at byte offset $09. |
| `06:8B9C` | `F9 DA 14` | encoded | `14:DAF9` | `00:BD3D` | Gravity Beetle alternate foreground collision data, row 15 at byte offset $2D. |
| `06:8B90` | `0F F4 14` | encoded | `14:F40F` | `00:BD3D` | Doppler II ordinary foreground collision data, row 11 at byte offset $21. |
| `06:8B9F` | `0F F4 14` | encoded | `14:F40F` | `00:BD3D` | Doppler II alternate foreground collision data, row 16 at byte offset $30. |
| `06:8BE4` | `30 F9 35` | encoded | `35:F930` | `00:BD5F` | Blizzard Buffalo ordinary background compressed layout, row 2 at byte offset $06. |
| `06:8C08` | `30 F9 35` | encoded | `35:F930` | `00:BD5F` | Blizzard Buffalo alternate background compressed layout, row 14 at byte offset $2A. |
| `06:8BE7` | `E0 F9 35` | encoded | `35:F9E0` | `00:BD5F` | Gravity Beetle ordinary background compressed layout, row 3 at byte offset $09. |
| `06:8C0B` | `E0 F9 35` | encoded | `35:F9E0` | `00:BD5F` | Gravity Beetle alternate background compressed layout, row 15 at byte offset $2D. |
| `06:8BFF` | `DE FD 35` | encoded | `35:FDDE` | `00:BD5F` | Doppler II ordinary background compressed layout, row 11 at byte offset $21. |
| `06:8C0E` | `DE FD 35` | encoded | `35:FDDE` | `00:BD5F` | Doppler II alternate background compressed layout, row 16 at byte offset $30. |
| `06:8C53` | `80 DD 38` | encoded | `38:DD80` | `00:BD69` | Blizzard Buffalo ordinary background scene index records, row 2 at byte offset $06. |
| `06:8C77` | `80 DD 38` | encoded | `38:DD80` | `00:BD69` | Blizzard Buffalo alternate background scene index records, row 14 at byte offset $2A. |
| `06:8C56` | `80 9D 3D` | encoded | `3D:9D80` | `00:BD69` | Gravity Beetle ordinary background scene index records, row 3 at byte offset $09. |
| `06:8C7A` | `80 9D 3D` | encoded | `3D:9D80` | `00:BD69` | Gravity Beetle alternate background scene index records, row 15 at byte offset $2D. |
| `06:8C6E` | `00 80 33` | encoded | `33:8000` | `00:BD69` | Doppler II ordinary background scene index records, row 11 at byte offset $21. |
| `06:8C7D` | `00 80 33` | encoded | `33:8000` | `00:BD69` | Doppler II alternate background scene index records, row 16 at byte offset $30. |
| `06:8CC2` | `00 80 17` | encoded | `17:8000` | `00:BD73` | Blizzard Buffalo ordinary background block definitions, row 2 at byte offset $06. |
| `06:8CE6` | `00 80 17` | encoded | `17:8000` | `00:BD73` | Blizzard Buffalo alternate background block definitions, row 14 at byte offset $2A. |
| `06:8CC5` | `58 AC 17` | encoded | `17:AC58` | `00:BD73` | Gravity Beetle ordinary background block definitions, row 3 at byte offset $09. |
| `06:8CE9` | `58 AC 17` | encoded | `17:AC58` | `00:BD73` | Gravity Beetle alternate background block definitions, row 15 at byte offset $2D. |
| `06:8CDD` | `E0 E4 15` | encoded | `15:E4E0` | `00:BD73` | Doppler II ordinary background block definitions, row 11 at byte offset $21. |
| `06:8CEC` | `E0 E4 15` | encoded | `15:E4E0` | `00:BD73` | Doppler II alternate background block definitions, row 16 at byte offset $30. |
| `06:8D31` | `00 C0 18` | encoded | `18:C000` | `00:BD7D` | Blizzard Buffalo ordinary background map definitions, row 2 at byte offset $06. |
| `06:8D55` | `00 C0 18` | encoded | `18:C000` | `00:BD7D` | Blizzard Buffalo alternate background map definitions, row 14 at byte offset $2A. |
| `06:8D34` | `C8 D7 18` | encoded | `18:D7C8` | `00:BD7D` | Gravity Beetle ordinary background map definitions, row 3 at byte offset $09. |
| `06:8D58` | `C8 D7 18` | encoded | `18:D7C8` | `00:BD7D` | Gravity Beetle alternate background map definitions, row 15 at byte offset $2D. |
| `06:8D4C` | `A0 E9 33` | encoded | `33:E9A0` | `00:BD7D` | Doppler II ordinary background map definitions, row 11 at byte offset $21. |
| `06:8D5B` | `A0 E9 33` | encoded | `33:E9A0` | `00:BD7D` | Doppler II alternate background map definitions, row 16 at byte offset $30. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:BE98

Choose the active directory in A. Both callers establish byte registers.

```asm
; Source    M   X   Instruction       Interpretation
00:BE98   8   8   LDA $1FAE         ; Use the stage ID on each pass, independent of the previously computed table offset.
00:BE9B   8   8   CMP #$03
00:BE9D   8   8   BEQ $00:BEB2      ; Stage 3 has its own acquisition check.
00:BE9F   8   8   CMP #$0E
00:BEA1   8   8   BEQ $00:BEBD      ; Stage 14 ($0E) denotes the alternate Doppler II event stream. Its layout is in row 16.
00:BEA3   8   8   CMP #$02
00:BEA5   8   8   BNE $00:BEC4      ; Use the stage ID directly except for stages 2, 3 and 14.
00:BEA7   8   8   BIT $1FC0         ; BIT copies the Volt Catfish acquisition flag (bit 6) into V. The amount of ammunition does not enter the branch.
00:BEAA   8   8   BVC $00:BEC1      ; V clear reloads the ordinary Blizzard Buffalo index.
00:BEAC   8   8   LDA #$0E          ; V set selects row 14 for Buffalo. This number is already a directory index.
00:BEAE   8   8   BRA $00:BEC4      ; Jump straight to multiplication, bypassing the stage-14 remap.
```

### 00:BEB2

Test the prerequisite for Gravity Beetle.

```asm
; Source    M   X   Instruction       Interpretation
00:BEB2   8   8   BIT $1FBE         ; Read bit 6 of the Blast Hornet weapon status into V.
00:BEB5   8   8   BVC $00:BEC1      ; V clear restores row 3.
00:BEB7   8   8   LDA #$0F          ; V set substitutes row 15.
00:BEB9   8   8   BRA $00:BEC4      ; Join the common index calculation.
```

### 00:BEBD

Remap the stage-14 event stream to row 16.

```asm
; Source    M   X   Instruction       Interpretation
00:BEBD   8   8   LDA #$10          ; Load row $10 without another progression test.
00:BEBF   8   8   BRA $00:BEC4      ; Skip the ordinary stage reload.
```

### 00:BEC1

Return three times the selected row in X.

```asm
; Source    M   X   Instruction       Interpretation
00:BEC1   8   8   LDA $1FAE         ; Restore the original stage on an unsuccessful weapon test.
00:BEC4   8   8   STA $0000         ; Save one copy of the selected row in absolute scratch RAM.
00:BEC7   8   8   ASL A             ; Double the row in the byte accumulator.
00:BEC8   8   8   CLC               ; Discard the shift carry before adding back one copy.
00:BEC9   8   8   ADC $0000         ; Three bytes per pointer. The sum is a byte offset, with no local bounds check.
00:BECC   8   8   TAX               ; Return this offset in 8-bit X for all directories in the current pass.
00:BECD   8   8   RTS
```

### 00:BD0C

Save status, clear both grids and set up the foreground directories. SEP forces byte registers before the calls.

```asm
; Source    M   X   Instruction       Interpretation
00:BD0C   8   8   PHP               ; PHP saves the entry widths. The caller near $00:A277 uses byte registers.
00:BD0D   8   8   SEP #$30          ; Start with 8-bit A and index registers.
00:BD0F   8   8   JSR $BE81         ; Clear two 32 by 32 scene grids. The helper explicitly restores byte widths.
00:BD12   8   8   JSR $BE98         ; Get the foreground directory offset in X without overwriting the stage.
00:BD15   8   8   REP #$20          ; Use word loads with byte indexing.
00:BD17  16   8   STZ $D6           ; Select offset zero into both destination tables.
00:BD19  16   8   LDA $89B3,X       ; Fetch the foreground layout address word from the bank-$06 directory.
00:BD1C  16   8   STA $10           ; Store the low word of the compressed layout pointer.
00:BD1E  16   8   LDA $89B5,X       ; The low byte holds the bank. The additional byte read belongs to the following entry.
00:BD21  16   8   STA $12           ; Only $12 belongs to the long pointer at $10.
00:BD23  16   8   LDA $8A22,X       ; Get the address of the scene block-index stream at this same row.
00:BD26  16   8   STA $18           ; Save the low word of the scene pointer.
00:BD28  16   8   LDA $8A24,X       ; Read the bank and the byte that follows it.
00:BD2B  16   8   STA $1A           ; Save the bank in $1A. Long indirect addressing ignores $1B.
00:BD2D  16   8   LDA $8A91,X       ; Read the block definition address.
00:BD30  16   8   STA $20           ; Set the low word of the block table pointer.
00:BD32  16   8   LDA $8A93,X       ; Fetch its bank with one extra byte.
00:BD35  16   8   STA $22           ; The block pointer ends at $22.
00:BD37  16   8   LDA $8B00,X       ; Read the foreground map definition address at this offset.
00:BD3A  16   8   STA $09C5         ; Save the map address for later use.
00:BD3D  16   8   LDA $8B6F,X       ; Read the foreground collision address at this offset.
00:BD40  16   8   STA $09C2         ; Save the collision address.
00:BD43  16   8   SEP #$20          ; Switch to single-byte bank writes for the persistent pointers.
00:BD45   8   8   LDA $8B02,X       ; Read the map bank.
00:BD48   8   8   STA $09C7         ; Complete the pointer at $09C5.
00:BD4B   8   8   LDA $8B71,X       ; Read the collision bank.
00:BD4E   8   8   STA $09C4         ; Complete the pointer at $09C2.
00:BD51   8   8   JSR $BD90         ; Expand the selected foreground. The routine returns with both widths set to 16.
```

### 00:BD54

Compute the selector again and load the background using parallel directories.

```asm
; Source    M   X   Instruction       Interpretation
00:BD54  16  16   SEP #$30          ; Discard the previous 16-bit index before reselection.
00:BD56   8   8   JSR $BE98         ; Repeat the same stage and weapon tests for the background.
00:BD59   8   8   REP #$20          ; Use 16-bit A again for address words.
00:BD5B  16   8   INC $D6           ; The foreground left $D6 at zero.
00:BD5D  16   8   INC $D6           ; A second increment selects the second word in each destination table.
00:BD5F  16   8   LDA $8BDE,X       ; Read the background grid address.
00:BD62  16   8   STA $10           ; Reuse the foreground layout scratch pointer.
00:BD64  16   8   LDA $8BE0,X       ; Fetch the background grid bank plus the next entry's first byte.
00:BD67  16   8   STA $12           ; Store the bank at $12.
00:BD69  16   8   LDA $8C4D,X       ; Read the background scene address.
00:BD6C  16   8   STA $18           ; Reuse the scene scratch pointer.
00:BD6E  16   8   LDA $8C4F,X       ; Fetch the scene bank and adjacent byte.
00:BD71  16   8   STA $1A           ; Only $1A is used as the bank.
00:BD73  16   8   LDA $8CBC,X       ; Read the background block address.
00:BD76  16   8   STA $20           ; Reuse the block scratch pointer.
00:BD78  16   8   LDA $8CBE,X       ; Fetch the block bank and adjacent byte.
00:BD7B  16   8   STA $22           ; Only $22 is used as the bank.
00:BD7D  16   8   LDA $8D2B,X       ; Read the background map definition address.
00:BD80  16   8   STA $09C8         ; Keep a distinct background map pointer.
00:BD83  16   8   SEP #$20          ; Select byte A to write its bank.
00:BD85   8   8   LDA $8D2D,X       ; Load the bank at the third byte of this row.
00:BD88   8   8   STA $09CA         ; Complete the pointer at $09C8.
00:BD8B   8   8   JSR $BD90         ; Expand the background with $D6 equal to two.
```

### 00:BD8E

Restore caller status after the second expansion.

```asm
; Source    M   X   Instruction       Interpretation
00:BD8E  16  16   PLP               ; Restore the saved widths and flags from the entry PHP.
```

### 00:BD8F

Return to the stage loader.

```asm
; Source    M   X   Instruction       Interpretation
00:BD8F   8   8   RTS               ; RTS follows PLP. Its length is independent of the restored widths.
```

### 00:BE81

Clear both scene grids before the first layer.

```asm
; Source    M   X   Instruction       Interpretation
00:BE81   8   8   REP #$30          ; Use a 16-bit index and zero word.
00:BE83  16  16   LDX #$03FE        ; Begin at the final aligned word in a $0400-byte plane.
00:BE86  16  16   LDA #$0000
00:BE89  16  16   STA $7EE800,X     ; Zero the foreground word.
00:BE8D  16  16   STA $7EEC00,X     ; Zero the corresponding background word.
00:BE91  16  16   DEX
00:BE92  16  16   DEX
00:BE93  16  16   BPL $00:BE89      ; Repeat in steps of two through offset zero, preserving cleared padding on short rows.
00:BE95  16  16   SEP #$30          ; Return to 8-bit A, X and Y.
00:BE97   8   8   RTS
```

### 00:BD90

Build a padded scene grid from a packed layout.

```asm
; Source    M   X   Instruction       Interpretation
00:BD90   8   8   REP #$10          ; Keep A byte-sized and enable word indexing.
00:BD92   8  16   JSR $BE3B         ; Unpack to WRAM. The helper rewrites $10 to address that buffer.
00:BD95   8  16   LDY #$0000
00:BD98   8  16   LDA [$10],Y       ; Read the width from the unpacked header.
00:BD9A   8  16   STA $00           ; Store the per-row scene count.
00:BD9C   8  16   INY
00:BD9D   8  16   LDA [$10],Y       ; Read the height.
00:BD9F   8  16   STA $01           ; Initialize the remaining rows.
00:BDA1   8  16   INY               ; Advance past the height.
00:BDA2   8  16   INY               ; Skip the scene definition count and point Y at the first scene ID.
00:BDA3   8  16   LDA #$00
00:BDA5   8  16   XBA               ; Put zero into the high accumulator before transferring the layer offset to 16-bit X.
00:BDA6   8  16   LDA $D6           ; Select byte offset zero or two.
00:BDA8   8  16   TAX
00:BDA9   8  16   LDA $89AB,X       ; Read the grid offset low byte from the word table at $06:89AB.
00:BDAC   8  16   STA $04           ; Save the low byte for this row.
00:BDAE   8  16   LDA $89AC,X       ; Read its high byte. Initial offsets are $0000 and $0400.
00:BDB1   8  16   STA $05           ; Complete the row offset.
00:BDB3   8  16   LDX $04           ; Start each row at the saved destination offset.
00:BDB5   8  16   LDA $00
00:BDB7   8  16   STA $02           ; Reload the column counter from the width.
00:BDB9   8  16   LDA [$10],Y       ; Read one unpacked scene ID.
00:BDBB   8  16   STA $7EE800,X     ; Store it in the current grid.
00:BDBF   8  16   INY
00:BDC0   8  16   INX
00:BDC1   8  16   DEC $02           ; Consume one column.
00:BDC3   8  16   BNE $00:BDB9      ; Continue the packed source until the width is exhausted.
00:BDC5   8  16   LDA $04
00:BDC7   8  16   CLC
00:BDC8   8  16   ADC #$20
00:BDCA   8  16   STA $04           ; Advance the saved destination by 32 bytes, independent of the packed width.
00:BDCC   8  16   LDA $05
00:BDCE   8  16   ADC #$00
00:BDD0   8  16   STA $05           ; Propagate the low-byte carry into the high byte.
00:BDD2   8  16   DEC $01           ; Consume one row.
00:BDD4   8  16   BNE $00:BDB3      ; Continue until all rows have been installed.
```

### 00:BDD6

Expand each 8 by 8 block grid into 16 by 16 map words.

```asm
; Source    M   X   Instruction       Interpretation
00:BDD6   8  16   REP #$30          ; Switch both A and the indexes to word operations.
00:BDD8  16  16   LDY #$0002
00:BDDB  16  16   LDA [$10],Y       ; The low byte at header offset two counts distinct scene records to decode.
00:BDDD  16  16   AND #$00FF        ; Discard the overlapping first scene ID.
00:BDE0  16  16   STA $00           ; Initialize the word-sized scene counter.
00:BDE2  16  16   LDA $D6           ; Select the same layer as the scene grid.
00:BDE4  16  16   TAX
00:BDE5  16  16   LDA $89AF,X       ; The second offset table holds $0000 or $7E00, relative to $7E:2800.
00:BDE8  16  16   TAX
00:BDE9  16  16   LDY #$0000
00:BDEC  16  16   PHY               ; Preserve the starting offset of the 128-byte scene record.
00:BDED  16  16   LDA #$0008
00:BDF0  16  16   STA $02           ; Each scene has eight block rows.
00:BDF2  16  16   LDA #$0008
00:BDF5  16  16   STA $04           ; Each row has eight blocks.
00:BDF7  16  16   PHY               ; Save the block-index cursor before using Y for the definition.
00:BDF8  16  16   LDA [$18],Y       ; Read a little-endian block index from the selected scene stream.
00:BDFA  16  16   ASL A             ; Three shifts turn the index into an eight-byte record offset.
00:BDFB  16  16   ASL A
00:BDFC  16  16   ASL A
00:BDFD  16  16   TAY
00:BDFE  16  16   LDA [$20],Y       ; Read the first map word from the selected block definitions.
00:BE00  16  16   STA $7E2800,X     ; Top left map word.
00:BE04  16  16   INY
00:BE05  16  16   INY
00:BE06  16  16   LDA [$20],Y       ; Read the second map word.
00:BE08  16  16   STA $7E2802,X     ; Top right, two bytes after the first map.
00:BE0C  16  16   INY
00:BE0D  16  16   INY
00:BE0E  16  16   LDA [$20],Y       ; Read the third map word.
00:BE10  16  16   STA $7E2820,X     ; Bottom left, one $20-byte row below the top left.
00:BE14  16  16   INY
00:BE15  16  16   INY
00:BE16  16  16   LDA [$20],Y       ; Read the fourth map word.
00:BE18  16  16   STA $7E2822,X     ; Bottom right.
00:BE1C  16  16   PLY               ; Recover the scene cursor, then advance it by a word and X by four bytes.
00:BE1D  16  16   INY
00:BE1E  16  16   INY
00:BE1F  16  16   INX
00:BE20  16  16   INX
00:BE21  16  16   INX
00:BE22  16  16   INX
00:BE23  16  16   DEC $04           ; Consume one block.
00:BE25  16  16   BNE $00:BDF7      ; Decode the next block in this row.
00:BE27  16  16   TXA
00:BE28  16  16   CLC
00:BE29  16  16   ADC #$0020        ; Eight blocks advance X by $20. Add another $20 to step over the lower map row.
00:BE2C  16  16   TAX
00:BE2D  16  16   DEC $02           ; Consume one block row.
00:BE2F  16  16   BNE $00:BDF2      ; Set up another eight blocks if needed.
00:BE31  16  16   PLA               ; Recover the scene start saved on entry to the outer loop.
00:BE32  16  16   ADC #$0080        ; Advance by $80 bytes. The preceding row advance leaves carry clear for all six reviewed rows.
00:BE35  16  16   TAY
00:BE36  16  16   DEC $00           ; Consume one complete scene.
00:BE38  16  16   BNE $00:BDEC      ; The next scene writes immediately after the current $0200-byte result.
00:BE3A  16  16   RTS               ; Return with 16-bit A, X and Y.
```

### 00:BE3B

Expand scene-ID runs. The caller explicitly widened the indexes.

```asm
; Source    M   X   Instruction       Interpretation
00:BE3B   8  16   LDY #$0000
00:BE3E   8  16   TYX               ; Start both source index Y and output index X at zero.
00:BE3F   8  16   LDA [$10],Y       ; Read the compressed layout width through a 24-bit pointer.
00:BE41   8  16   STA $7EF000       ; Preserve the width at the start of the WRAM buffer.
00:BE45   8  16   INY
00:BE46   8  16   LDA [$10],Y       ; Read height.
00:BE48   8  16   STA $7EF001       ; Preserve height.
00:BE4C   8  16   INY
00:BE4D   8  16   LDA [$10],Y       ; Read scene record count.
00:BE4F   8  16   STA $7EF002       ; Preserve the count.
00:BE53   8  16   INY
00:BE54   8  16   LDA [$10],Y       ; Read a control byte.
00:BE56   8  16   CMP #$FF
00:BE58   8  16   BEQ $00:BE74      ; Control $FF ends the stream before a value is read.
00:BE5A   8  16   STA $01           ; Retain bit 7 of the original control.
00:BE5C   8  16   AND #$7F          ; The low seven bits give the run count.
00:BE5E   8  16   STA $00           ; Set the byte counter. All reviewed nonterminal runs have positive lengths.
00:BE60   8  16   INY
00:BE61   8  16   LDA [$10],Y       ; Fetch the initial scene ID, then point Y at the next control.
00:BE63   8  16   INY
00:BE64   8  16   STA $7EF003,X     ; Emit the current ID consecutively after the header.
00:BE68   8  16   BIT $01           ; BIT sets N from bit 7 of the saved control, independent of the current ID.
00:BE6A   8  16   BMI $00:BE6D      ; Set bit repeats this ID. A clear bit increments A between outputs.
00:BE6C   8  16   INC A
00:BE6D   8  16   INX
00:BE6E   8  16   DEC $00           ; Decrement the run count after writing.
00:BE70   8  16   BNE $00:BE64      ; Continue until the counter reaches zero.
00:BE72   8  16   BRA $00:BE54      ; Fetch the next run.
```

### 00:BE74

Retarget the layout cursor to its unpacked WRAM header.

```asm
; Source    M   X   Instruction       Interpretation
00:BE74   8  16   LDA #$00
00:BE76   8  16   STA $10           ; Replace the low byte of the source pointer with zero.
00:BE78   8  16   LDA #$F0
00:BE7A   8  16   STA $11           ; Select offset $F000.
00:BE7C   8  16   LDA #$7E
00:BE7E   8  16   STA $12           ; Set bank $7E.
00:BE80   8  16   RTS               ; Return with byte A and 16-bit X and Y.
```

## Sources

- `docs/levels/native-stage-variants.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `EnemyExtractor/Cpu65816.cs`

## Open questions

- Static analysis of the local X3 USA revision. The stored map-word comparison covers neither rendering nor runtime edits, palette changes or stage events.
- The directory reads assume the normal data bank $06, consistent with initialization at $00:8036 through $00:803B and the known tables. The full caller chain and direct-page register were not traced at runtime.
- The earlier progression decision that chooses event stage 11 or 14 is outside this selector. No route outcome is inferred from the directory alone.
- The expansion check covered the six listed directory rows only. The decoder assumes valid nonzero dimensions, run lengths and scene counts and includes no explicit input or destination bounds checks here.
