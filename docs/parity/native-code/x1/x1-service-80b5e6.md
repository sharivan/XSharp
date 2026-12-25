# X1 — Camera boundary checks and paired column transfers

X1 USA v1.0. When the camera gate at $80:DE15 is nonzero, $80:DE19 invokes $80:B5E6 before publishing the foreground scroll. The background path uses $80:B5F4. Each layer compares previous and current X, then Y, independently after discarding three low bits. A changed band requests one pair per changed axis, even across multiple bands. The sign of the masked subtraction selects current X or X + 256 and current Y or Y + 232 for ordinary deltas. Each column pair occupies $88 bytes. Sixteen four-word map definitions feed two 64-byte payloads. The destination starts at row zero while the writer rotates data by the local map row, wrapping into the next layout cell at most once. Arithmetic checks covered all 16 payload rotations and 4096 combinations of the two layer bases and eight-pixel offsets across a 512 by 256 area.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Active layer in low WRAM | $1FA1 | 2 | VRAM base in words. The foreground initializer selects $5000 and the background initializer $5800. | `80:B9D3` |
| Active layer in low WRAM | $1FA3 | 2 | Current X in pixels, loaded from $1E4D for foreground or $1E8D for background. | `80:B614`, `80:B638`, `80:B645`, `80:B65D`, `80:B66E` |
| Active layer in low WRAM | $1FA5 | 2 | Current Y in pixels, from $1E50 or $1E90. | `80:B625`, `80:B63D`, `80:B64E`, `80:B658`, `80:B665` |
| Active layer in low WRAM | $1FA7 | 2 | Previous X in pixels, from $1E6A or $1EAA. | `80:B61C` |
| Active layer in low WRAM | $1FA9 | 2 | Previous Y in pixels, from $1E6C or $1EAC. | `80:B62D` |
| Active layer in low WRAM | $1FAB | 2 | Map-grid offset within bank $7E. Foreground uses $2000 and background $A600. Each unsigned layout byte selects a $200-byte grid. | `80:B6EF` |
| Active layer in low WRAM | $1FAD | 3 | Little-endian definition base word followed by a bank byte. Setup copies overlapping words from $0B95..97 or $0B98..9A. The map ID contributes eight times its value modulo 65536 to the word only. | `80:B71B`, `80:B723`, `80:B728` |
| Active layer in low WRAM | $1FB0 | 2 | Layout byte-array offset in bank $7E. The foreground array starts at $E800 and the background array at $EC00. Each has 32 rows of 32 byte indices. | `80:BA03`, `80:B770`, `80:B77B` |
| Direct page with D = $0000 | +$00 | 2 | Temporarily holds an aligned coordinate for CMP. The builder receives the unaligned edge X in pixels here. | `80:B61A`, `80:B622`, `80:B62B`, `80:B633`, `80:B63B`, `80:B64C`, `80:B660`, `80:B671`, `80:B9CB` |
| Direct page with D = $0000 | +$02 | 2 | Edge Y in pixels. Aligned to the next 256-pixel cell if the map traversal wraps. | `80:B640`, `80:B651`, `80:B65B`, `80:B66C`, `80:B6C1`, `80:B789` |
| Direct page with D = $0000 | +$04 | 2 | First cell run length initialized to 16 minus the local map row. Zero causes one wrap. The post-wrap decrements can underflow without a second wrap before the total reaches zero. | `80:B6D3`, `80:B6DB`, `80:B6DD`, `80:B763` |
| Direct page with D = $0000 | +$06 | 2 | Total map entries remaining, initialized to 16 and decremented once for each four-word definition. | `80:B6D8`, `80:B75F` |
| Direct page with D = $0000 | +$0E | 2 | Temporary word for the local column, layout index component, initial payload displacement and grid address arithmetic. | `80:B9E0`, `80:B9F6`, `80:B6C9`, `80:B6F3`, `80:B700` |
| Direct page with D = $0000 | +$10 | 2 | VRAM word target before orientation masking. It contains a $400-word screen selector, two words per local map column and 64 words per local map row. | `80:B9D6`, `80:B9EE`, `80:B689`, `80:B68B` |
| Direct page with D = $0000 | +$14 | 2 | Indirect offset of the layout byte in bank $7E. The cell index is ((Y >> 8) & 31) * 32 + ((X >> 8) & 31). | `80:BA06`, `80:B6E5`, `80:B76D`, `80:B77E` |
| Direct page with D = $0000 | +$18 | 2 | Indirect map-word offset in bank $7E. Add $20 per map row until the layout cell boundary. | `80:B70B`, `80:B715`, `80:B757`, `80:B75D` |
| Direct page with D = $0000 | +$1C | 2 | Indirect four-word definition offset in the data bank from $1FAF. Each word advances the offset by two bytes. | `80:B71F`, `80:B72B`, `80:B735`, `80:B741`, `80:B74B` |
| Low WRAM | $00A5 | 2 | End offset in bytes relative to $7E:F000. Each completed column pair advances it by $88. The builder makes no local queue-capacity check. | `80:B692`, `80:B790`, `80:B797` |
| Queue at $7E:F000 plus the incoming word at $00A5 | +$00 and +$44 | 1 | Each record starts with VMAIN $81. The consumer transfers this byte to $2115. | `80:B6A9`, `80:B6AD` |
| Queue at $7E:F000 plus the incoming word at $00A5 | +$01 and +$45 | 2 | Little-endian VRAM word targets. The second column starts one word after the first. | `80:B695`, `80:B69A`, `80:B69F`, `80:B6A3` |
| Queue at $7E:F000 plus the incoming word at $00A5 | +$03 and +$47 | 1 | Payload byte count, fixed at $40 in each column record. | `80:B6B3`, `80:B6B7` |
| Queue at $7E:F000 plus the incoming word at $00A5 | +$04 | 64 | First column payload, 32 words. Each of 16 map definitions supplies words 0 and 2 at its circular row offset. | `80:B731`, `80:B747` |
| Queue at $7E:F000 plus the incoming word at $00A5 | +$48 | 64 | Second column payload, 32 words. Each map supplies words 1 and 3 in parallel with the first column. | `80:B73B`, `80:B751` |
| Background camera direct page at $1E88 | +$00 | 1 | Nonzero enables the incremental background update before publishing the current scroll. | `80:DF0A` |
| Background camera direct page at $1E88 | +$01 | 1 | Even byte offset in the phase table. The initialization path changes zero to two. | `80:DF05`, `80:DF34` |
| Background camera direct page at $1E88 | +$05 | 2 | Current background horizontal coordinate in pixels, copied to $00B8. | `80:DF11`, `80:DF13` |
| Background camera direct page at $1E88 | +$08 | 2 | Current background vertical coordinate in pixels, copied to $00BA. | `80:DF16`, `80:DF18` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:B5F0` | `69 BA` | `80` | `80:BA69` | `80:B5EF` | Foreground layer initialization by near call. |
| `80:B5FE` | `A0 BA` | `80` | `80:BAA0` | `80:B5FD` | Background layer initialization by near call. |
| `80:B601` | `14 B6` | `80` | `80:B614` | `80:B600` | Compare horizontal bands. |
| `80:B606` | `36 B6` | `80` | `80:B636` | `80:B605` | Choose the horizontal edge using the preceding CMP flags. |
| `80:B609` | `25 B6` | `80` | `80:B625` | `80:B608` | Compare vertical bands. |
| `80:B60E` | `56 B6` | `80` | `80:B656` | `80:B60D` | Choose the vertical edge. |
| `80:B643` | `76 B6` | `80` | `80:B676` | `80:B642` | Left-edge tail jump to the column wrapper. |
| `80:B654` | `76 B6` | `80` | `80:B676` | `80:B653` | Right-edge tail jump to the column wrapper. |
| `80:B663` | `7E B6` | `80` | `80:B67E` | `80:B662` | Top-edge tail jump to the row wrapper. |
| `80:B674` | `7E B6` | `80` | `80:B67E` | `80:B673` | Bottom-edge tail jump to the row wrapper. |
| `80:B67A` | `86 B6` | `80` | `80:B686` | `80:B679` | Append a pair of columns. |
| `80:B687` | `CB B9` | `80` | `80:B9CB` | `80:B686` | Resolve target and layout addresses for the requested coordinates. |
| `80:B78C` | `DF B6` | `80` | `80:B6DF` | `80:B78B` | Wrap to another cell within the column build. |
| `80:DF1E` | `30 DF` | `80` | `80:DF30` | `80:DF07` | First little-endian word at $80:DF1E. A byte index of zero dispatches to the background phase initializer. The table spans nine words before $DF30, with no bounds check here. |
| `80:DF0F` | `F4 B5` | `80` | `80:B5F4` | `80:DF0E` | Background camera hands off to the companion entry before publishing scroll words. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:B5E6

Foreground camera update from $80:DE19, before publishing the scroll.

```asm
; Source    M   X   Instruction       Interpretation
80:B5E6  16   8   PHP               ; Save the incoming status. The camera path has a word accumulator and byte indexes.
80:B5E7  16   8   PHD               ; Save the foreground camera direct page at $1E48.
80:B5E8  16   8   PHB               ; Preserve the caller data bank across the indirect map and definition reads.
80:B5E9  16   8   REP #$30          ; Force word accumulator and indexes for the comparisons and coordinate arithmetic.
80:B5EB  16  16   LDA #$0000
80:B5EE  16  16   TCD               ; Set direct page to zero so scratch offsets do not address the camera record.
80:B5EF  16  16   JSR $BA69         ; Seed foreground coordinates and history, $5000 target base, $E800 layout, $2000 map grid and the descriptor pointer from $0B95..97. The setup preserves word widths.
80:B5F2  16  16   BRA $80:B600      ; Skip the background initializer and enter the shared two-axis checks.
```

### 80:B5F4

Background camera entry with a separate source selection.

```asm
; Source    M   X   Instruction       Interpretation
80:B5F4  16   8   PHP               ; The background camera calls here from $80:DF0E with the same width convention.
80:B5F5  16   8   PHD               ; Save its camera direct page at $1E88.
80:B5F6  16   8   PHB               ; Keep the incoming data bank for the shared epilogue.
80:B5F7  16   8   REP #$30          ; Use 16-bit accumulator and indexes.
80:B5F9  16  16   LDA #$0000
80:B5FC  16  16   TCD               ; Switch scratch access to direct page zero.
80:B5FD  16  16   JSR $BAA0         ; Load background coordinates and history, $5800 target base, $EC00 layout, $A600 map grid and descriptor pointer from $0B98..9A. The setup retains both word widths.
```

### 80:B600

Test X before Y and append at most one pair for each changed axis.

```asm
; Source    M   X   Instruction       Interpretation
80:B600  16  16   JSR $B614         ; Compare previous and current X after aligning each to eight pixels.
80:B603  16  16   BEQ $80:B608      ; Equal bands skip the column pair. A taken or untaken branch preserves the comparison sign.
80:B605  16  16   JSR $B636         ; Pass the comparison flags to the horizontal edge selector. Its tail wrapper restores word widths.
80:B608  16  16   JSR $B625         ; Perform a separate test of the original Y values even after a column build.
80:B60B  16  16   BEQ $80:B610      ; Skip the row pair when the Y bands match.
80:B60D  16  16   JSR $B656         ; Use the Y comparison sign for the row edge. The row wrapper also preserves word widths.
80:B610  16  16   PLB               ; Restore the data bank saved at the selected entry.
80:B611  16  16   PLD               ; Restore the caller camera direct page.
80:B612  16  16   PLP               ; Restore status, including the camera path byte indexes.
```

### 80:B613

Return from the shared camera update.

```asm
; Source    M   X   Instruction       Interpretation
80:B613  16   8   RTS               ; The camera callers resume with their saved widths. The return itself is width independent.
```

### 80:B614

Compare the aligned X words.

```asm
; Source    M   X   Instruction       Interpretation
80:B614  16  16   LDA $1FA3         ; Read the current left edge in pixels.
80:B617  16  16   AND #$FFF8        ; Discard the low three bits to isolate its eight-pixel band.
80:B61A  16  16   STA $00           ; Keep the aligned current value as the right operand.
80:B61C  16  16   LDA $1FA7         ; Read the preceding left edge.
80:B61F  16  16   AND #$FFF8
80:B622  16  16   CMP $00           ; Return Z and N from previous aligned X minus current aligned X. RTS preserves the flags.
80:B624  16  16   RTS
```

### 80:B625

Compare the aligned Y words.

```asm
; Source    M   X   Instruction       Interpretation
80:B625  16  16   LDA $1FA5         ; Read the current top edge in pixels.
80:B628  16  16   AND #$FFF8        ; Clear the low three bits.
80:B62B  16  16   STA $00           ; Save the aligned current value.
80:B62D  16  16   LDA $1FA9         ; Read the previous top edge.
80:B630  16  16   AND #$FFF8
80:B633  16  16   CMP $00           ; Return Z and N from previous aligned Y minus current aligned Y.
80:B635  16  16   RTS
```

### 80:B636

Leftward edge selection for ordinary camera deltas.

```asm
; Source    M   X   Instruction       Interpretation
80:B636  16  16   BMI $80:B645      ; N set selects the far edge. Equality was already filtered at $B603.
80:B638  16  16   LDA $1FA3
80:B63B  16  16   STA $00           ; Use the current X without eight-pixel alignment.
80:B63D  16  16   LDA $1FA5
80:B640  16  16   STA $02           ; Pair it with the current Y.
80:B642  16  16   JMP $B676         ; Tail-call the column wrapper with scratch coordinates in pixels.
```

### 80:B645

Rightward edge selection.

```asm
; Source    M   X   Instruction       Interpretation
80:B645  16  16   LDA $1FA3
80:B648  16  16   CLC
80:B649  16  16   ADC #$0100        ; Advance one 256-pixel screen width from current X.
80:B64C  16  16   STA $00           ; Store the far X coordinate modulo 65536.
80:B64E  16  16   LDA $1FA5
80:B651  16  16   STA $02           ; Retain current Y.
80:B653  16  16   JMP $B676         ; Build the same pair of columns from the opposite edge.
```

### 80:B656

Upward edge selection for ordinary camera deltas.

```asm
; Source    M   X   Instruction       Interpretation
80:B656  16  16   BMI $80:B665      ; N set chooses the lower edge when the masked Y values differ.
80:B658  16  16   LDA $1FA5
80:B65B  16  16   STA $02           ; Use the current Y for the top edge.
80:B65D  16  16   LDA $1FA3
80:B660  16  16   STA $00           ; Use current X independently of any earlier column build.
80:B662  16  16   JMP $B67E         ; Tail-call the separate row wrapper.
```

### 80:B665

Downward edge selection.

```asm
; Source    M   X   Instruction       Interpretation
80:B665  16  16   LDA $1FA5
80:B668  16  16   CLC
80:B669  16  16   ADC #$00E8        ; Add 232 pixels to the unmasked current Y.
80:B66C  16  16   STA $02           ; Store the lower edge Y modulo 65536.
80:B66E  16  16   LDA $1FA3
80:B671  16  16   STA $00           ; Use current left X.
80:B673  16  16   JMP $B67E         ; Tail-call the row wrapper with the lower edge coordinates.
```

### 80:B676

Preserve caller flags around column construction.

```asm
; Source    M   X   Instruction       Interpretation
80:B676  16  16   PHP               ; Save the incoming processor flags, including both operand widths.
80:B677  16  16   REP #$30          ; Select word widths explicitly for the column builder.
80:B679  16  16   JSR $B686         ; Append two 68-byte records using the selected source coordinates.
80:B67C  16  16   PLP               ; Restore the saved status. The enclosing camera update restores the data bank later.
```

### 80:B67D

Finish the column tail call.

```asm
; Source    M   X   Instruction       Interpretation
80:B67D  16  16   RTS               ; On the incremental path this returns directly to the Y test at $B608.
```

### 80:B686

Set up two adjacent VRAM columns at the current queue offset.

```asm
; Source    M   X   Instruction       Interpretation
80:B686  16  16   JSR $B9CB         ; Compute the target word address in $10 and the layout byte address in $14. The helper leaves the accumulator and indexes wide.
80:B689  16  16   LDA $10
80:B68B  16  16   AND #$FC1F        ; Clear word-address bits 5 through 9 so the transfer starts at row zero in the selected screen.
80:B68E  16  16   SEP #$20          ; Use byte stores for the packet headers.
80:B690   8  16   REP #$10          ; Keep the queue cursor 16 bits wide.
80:B692   8  16   LDX $00A5         ; Read the byte offset of the next free record, relative to $7E:F000.
80:B695   8  16   STA $7EF001,X     ; Write the low byte of the first target at header offset 1.
80:B699   8  16   INC A             ; Increment the low byte only. For the two selected target bases this moves from an even column 0..30 to the adjacent odd column.
80:B69A   8  16   STA $7EF045,X     ; Write the second target low byte one record stride later.
80:B69E   8  16   XBA               ; Recover the masked target high byte from the hidden accumulator high byte.
80:B69F   8  16   STA $7EF002,X     ; Set the first target high byte.
80:B6A3   8  16   STA $7EF046,X     ; Set the same high byte in the second record.
80:B6A7   8  16   LDA #$81
80:B6A9   8  16   STA $7EF000,X     ; Store VMAIN $81, consumed at $80:BA26 for column-oriented transfers.
80:B6AD   8  16   STA $7EF044,X     ; Use the same control byte in the second record.
80:B6B1   8  16   LDA #$40
80:B6B3   8  16   STA $7EF003,X     ; Set a 64-byte payload length in the first header.
80:B6B7   8  16   STA $7EF047,X     ; Set the second payload length to 64 bytes.
80:B6BB   8  16   INX               ; Advance X by four over the first header.
80:B6BC   8  16   INX
80:B6BD   8  16   INX
80:B6BE   8  16   INX
```

### 80:B6BF

Start at the vertical position inside the circular 16-entry column.

```asm
; Source    M   X   Instruction       Interpretation
80:B6BF   8  16   REP #$30          ; Reestablish 16-bit arithmetic and cursor operations.
80:B6C1  16  16   LDA $02
80:B6C3  16  16   AND #$00F0        ; Keep Y bits 4 through 7, the map row inside a 256-pixel cell.
80:B6C6  16  16   LSR A
80:B6C7  16  16   LSR A
80:B6C8  16  16   PHA               ; Save four times the row number as a word.
80:B6C9  16  16   STA $0E           ; Keep the same value as a byte displacement into the payload.
80:B6CB  16  16   TXA
80:B6CC  16  16   CLC
80:B6CD  16  16   ADC $0E
80:B6CF  16  16   TAX               ; Position X at the first header plus four bytes and the row displacement.
80:B6D0  16  16   PLA               ; Recover the scaled row, then divide by four.
80:B6D1  16  16   LSR A
80:B6D2  16  16   LSR A
80:B6D3  16  16   STA $04           ; Temporarily hold the local row number 0..15.
80:B6D5  16  16   LDA #$0010
80:B6D8  16  16   STA $06           ; Initialize the total number of map entries to 16.
80:B6DA  16  16   SEC
80:B6DB  16  16   SBC $04
80:B6DD  16  16   STA $04           ; Set the first run length to 16 minus the starting row.
```

### 80:B6DF

Select the layout cell and locate the first map word in WRAM.

```asm
; Source    M   X   Instruction       Interpretation
80:B6DF  16  16   SEP #$20          ; Use a byte push for the data-bank register.
80:B6E1   8  16   LDA #$7E
80:B6E3   8  16   PHA
80:B6E4   8  16   PLB               ; Set DB to $7E before dereferencing the two-byte layout pointer.
80:B6E5   8  16   LDA ($14)         ; Read one unsigned layout cell ID at $7E:($14).
80:B6E7   8  16   REP #$20
80:B6E9  16  16   AND #$00FF        ; Zero-extend the cell ID before swapping and shifting left to multiply by $0200.
80:B6EC  16  16   XBA
80:B6ED  16  16   ASL A
80:B6EE  16  16   CLC
80:B6EF  16  16   ADC $001FAB       ; Add the selected map-grid base through a long read of the low WRAM mirror. Each cell covers 16 by 16 map words.
80:B6F3  16  16   STA $0E           ; Save the resulting 16-bit offset in bank $7E.
80:B6F5  16  16   LDA $00
80:B6F7  16  16   AND #$00F0        ; Isolate the 16-pixel column in this cell and scale it by two bytes per map word.
80:B6FA  16  16   LSR A
80:B6FB  16  16   LSR A
80:B6FC  16  16   LSR A
80:B6FD  16  16   CLC
80:B6FE  16  16   ADC $0E
80:B700  16  16   STA $0E           ; Hold the selected column in the first row.
80:B702  16  16   LDA $02
80:B704  16  16   AND #$00F0        ; Take the 16-pixel local row and scale by $20 bytes per map row.
80:B707  16  16   ASL A
80:B708  16  16   CLC
80:B709  16  16   ADC $0E
80:B70B  16  16   STA $18           ; Store the resulting map-word address relative to bank $7E.
```

### 80:B70D

Resolve each map ID to the four words in its definition.

```asm
; Source    M   X   Instruction       Interpretation
80:B70D  16  16   SEP #$20
80:B70F   8  16   LDA #$7E
80:B711   8  16   PHA
80:B712   8  16   PLB               ; Select $7E again because the previous entry switched to the definition bank.
80:B713   8  16   REP #$20          ; Read map IDs as words.
80:B715  16  16   LDA ($18)         ; Fetch the unmasked map ID using the grid address in $18.
80:B717  16  16   ASL A             ; Scale by eight bytes for a four-word definition. Only the low 16 bits survive.
80:B718  16  16   ASL A
80:B719  16  16   ASL A
80:B71A  16  16   CLC
80:B71B  16  16   ADC $001FAD       ; Add the low word of the selected definition base from the low WRAM mirror.
80:B71F  16  16   STA $1C           ; Save the definition offset without carrying into the bank.
80:B721  16  16   SEP #$20
80:B723   8  16   LDA $001FAF       ; Read its bank separately from $00:1FAF.
80:B727   8  16   PHA
80:B728   8  16   PLB               ; Use the selected bank for all four indirect word reads.
80:B729   8  16   REP #$20          ; Return to word A for reading and writing the payload.
```

### 80:B72B

Interleave each four-word map entry across two contiguous column records.

```asm
; Source    M   X   Instruction       Interpretation
80:B72B  16  16   LDA ($1C)         ; Fetch word 0 of the current map definition.
80:B72D  16  16   INC $1C           ; Advance the indirect pointer by two bytes with two word-sized increments.
80:B72F  16  16   INC $1C
80:B731  16  16   STA $7EF000,X     ; Store word 0 at the current position of the first payload.
80:B735  16  16   LDA ($1C)         ; Read word 1 using the same data bank.
80:B737  16  16   INC $1C
80:B739  16  16   INC $1C
80:B73B  16  16   STA $7EF044,X     ; Store word 1 at the same height in the second payload, $44 bytes later.
80:B73F  16  16   INX               ; Advance the payload cursor by two bytes for the next tile row.
80:B740  16  16   INX
80:B741  16  16   LDA ($1C)         ; Fetch word 2.
80:B743  16  16   INC $1C
80:B745  16  16   INC $1C
80:B747  16  16   STA $7EF000,X     ; Append word 2 below word 0 in the first column.
80:B74B  16  16   LDA ($1C)         ; Fetch word 3.
80:B74D  16  16   INC $1C
80:B74F  16  16   INC $1C
80:B751  16  16   STA $7EF044,X     ; Append word 3 below word 1 in the second column.
80:B755  16  16   INX               ; Advance to the next pair of tile rows.
80:B756  16  16   INX
80:B757  16  16   LDA $18
80:B759  16  16   CLC
80:B75A  16  16   ADC #$0020        ; Add $20 bytes to descend one row of the 16-column map grid.
80:B75D  16  16   STA $18           ; Save the next map address.
80:B75F  16  16   DEC $06           ; Consume one of the 16 map entries.
80:B761  16  16   BEQ $80:B78E      ; After the last entry, commit the queue end before testing for any further wrap.
80:B763  16  16   DEC $04           ; Count down the first cell run. After crossing, this word underflows on the next nonfinal entry.
80:B765  16  16   BNE $80:B70D      ; A nonzero value continues in the current cell. The total counter limits the traversal to one possible wrap.
```

### 80:B767

Wrap to the beginning of both payloads and descend one layout row.

```asm
; Source    M   X   Instruction       Interpretation
80:B767  16  16   TXA
80:B768  16  16   SEC
80:B769  16  16   SBC #$0040        ; Rewind the cursor by exactly 64 payload bytes, keeping it beyond the header.
80:B76C  16  16   TAX               ; Use the new cursor for the remaining map entries.
80:B76D  16  16   LDA $14
80:B76F  16  16   SEC
80:B770  16  16   SBC $1FB0         ; Subtract the active layer layout base to get the cell index.
80:B773  16  16   CLC
80:B774  16  16   ADC #$0020        ; Step 32 layout bytes to the cell below.
80:B777  16  16   AND #$03FF        ; Wrap the relative index modulo 1024, consistent with a 32 by 32 layout.
80:B77A  16  16   CLC
80:B77B  16  16   ADC $1FB0         ; Reapply the layer base through the current low-memory mirror.
80:B77E  16  16   STA $14           ; Store the next layout address for indirect use in bank $7E.
80:B780  16  16   LDA $02
80:B782  16  16   AND #$FF00        ; Discard the local pixel Y.
80:B785  16  16   CLC
80:B786  16  16   ADC #$0100        ; Move Y to the start of the next 256-pixel cell.
80:B789  16  16   STA $02           ; Save the aligned Y. The row selector later reloads current Y from layer state.
80:B78B  16  16   JMP $B6DF         ; Recompute the grid pointer without resetting the total counter or the two payload headers.
```

### 80:B78E

Commit exactly two column records.

```asm
; Source    M   X   Instruction       Interpretation
80:B78E  16  16   REP #$20          ; Keep word width for the queue cursor.
80:B790  16  16   LDA $00A5         ; Read the original end offset, independent of the payload cursor after wrapping.
80:B793  16  16   CLC
80:B794  16  16   ADC #$0088        ; Add two times (4 header bytes plus 64 payload bytes).
80:B797  16  16   STA $00A5         ; Publish the new end offset only after filling both records.
80:B79A  16  16   REP #$20          ; Return with a word accumulator before the outer status restore.
80:B79C  16  16   RTS
```

### 80:B9CB

Convert pixel coordinates to a target word address and a layout byte address.

```asm
; Source    M   X   Instruction       Interpretation
80:B9CB  16  16   LDA $00
80:B9CD  16  16   AND #$0100        ; X bit 8 chooses the horizontal screen. Shift it to word-address bit 10.
80:B9D0  16  16   ASL A
80:B9D1  16  16   ASL A
80:B9D2  16  16   CLC
80:B9D3  16  16   ADC $1FA1         ; Add the selected layer base in VRAM word units.
80:B9D6  16  16   STA $10           ; Keep the horizontal screen origin.
80:B9D8  16  16   LDA $00
80:B9DA  16  16   AND #$00F0        ; Select X bits 4..7 and scale the local map column by two tile words.
80:B9DD  16  16   LSR A
80:B9DE  16  16   LSR A
80:B9DF  16  16   LSR A
80:B9E0  16  16   STA $0E           ; Save twice the map column in scratch.
80:B9E2  16  16   LDA $02
80:B9E4  16  16   AND #$00F0        ; Take Y bits 4..7 and shift left twice for 64 words per 16-pixel map row.
80:B9E7  16  16   ASL A
80:B9E8  16  16   ASL A
80:B9E9  16  16   CLC
80:B9EA  16  16   ADC $0E           ; Add the horizontal word offset. The bounded local terms cannot carry out of a word.
80:B9EC  16  16   ADC $10           ; Add the selected screen origin.
80:B9EE  16  16   STA $10           ; Write the raw target for the consumer to mask by orientation.
80:B9F0  16  16   LDA $00
80:B9F2  16  16   XBA               ; Move the high byte of pixel X to the low byte.
80:B9F3  16  16   AND #$001F        ; Reduce the 256-pixel cell column modulo 32.
80:B9F6  16  16   STA $0E           ; Save the column index.
80:B9F8  16  16   LDA $02
80:B9FA  16  16   AND #$1F00        ; Select Y bits 8..12 and divide by eight to obtain a multiple of 32.
80:B9FD  16  16   LSR A
80:B9FE  16  16   LSR A
80:B9FF  16  16   LSR A
80:BA00  16  16   CLC
80:BA01  16  16   ADC $0E           ; Add the column to get an index 0..1023, so carry into the next addition is clear.
80:BA03  16  16   ADC $1FB0         ; Add the selected layer layout base.
80:BA06  16  16   STA $14           ; Save the layout byte offset for a bank $7E indirect read.
80:BA08  16  16   RTS
```

### 80:DF05

Background camera after setting D to $1E88. Follow phase zero to establish the second entry call convention.

```asm
; Source    M   X   Instruction       Interpretation
80:DF05  16   8   LDX $01           ; Read the even phase byte using the camera byte-index convention. The preceding $DEF3 widens A and $DEF8 installs the camera direct page.
80:DF07  16   8   JSR ($DF1E,X)     ; Index the program-bank word table by byte offset. The phase-zero handler below returns with word A and byte indexes.
80:DF0A  16   8   LDX $00           ; Check the camera enable byte after the handler.
80:DF0C  16   8   BEQ $80:DF11      ; A zero gate skips queuing and proceeds directly to scroll publication.
80:DF0E  16   8   JSR $B5F4         ; Use the background layer initializer and shared incremental path, which preserve the incoming status.
80:DF11  16   8   LDA $05
80:DF13  16   8   STA $00B8         ; Publish the background X word.
80:DF16  16   8   LDA $08
80:DF18  16   8   STA $00BA         ; Publish the background Y word.
80:DF1B  16   8   PLD               ; Restore the preceding direct page.
80:DF1C  16   8   PLP               ; Restore the saved caller flags before the width-independent return.
```

### 80:DF30

Phase zero of the background camera.

```asm
; Source    M   X   Instruction       Interpretation
80:DF30  16   8   SEP #$20          ; Use byte A for the phase field.
80:DF32   8   8   LDA #$02
80:DF34   8   8   STA $01           ; Select byte offset 2 for a later dispatch.
80:DF36   8   8   REP #$20          ; Widen A on return without changing the index width.
80:DF38  16   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-camera-scroll.md`
- `docs/parity/x1-intro/highway-graphics.md`
- `XSharpShared/Engine/Timing/X1HighwayGraphics.cs`
- `XSharp.Tests/X1HighwayGraphicsTests.cs`

## Open questions

- The highway timing note and X1HighwayWork.ChangedColumns use Rev 1 addresses and an area-specific half-speed background assumption. In this image the X comparison is at $80:B614. Each layer supplies its own previous and current coordinates. The managed helper counts horizontal work and does not model these separate Y tests or packet contents.
- The direction branch tests N from a 16-bit subtraction without signed overflow correction. The ordinary edge interpretation assumes small camera movement. Grid IDs, definition offsets and queue capacity have no local bounds check in the column builder. Absolute low-memory accesses after selecting the definition bank assume a bank exposing the low WRAM mirror.
- The phase-zero background path establishes one call convention. Other phase handlers, row construction, DMA scheduling, timing and live rendering are outside this static review. The arithmetic checks used address calculations only.
