# X1 — Stage command lookup, map writes and paired transfer records

X1 USA v1.0. Flame Mammoth and Rangda use the same bank $84 interpreter. Entry $8000 clears two coordinate offsets, while $8011 keeps them. A stage byte chooses a directory row and the command selects a little-endian script pointer. Each seven-byte strip record drives unconditional WRAM map writes. A separate camera test selects the subset sent to a paired transfer queue. The code can split that subset at a tilemap boundary. The checked Rangda restoration commands each update both columns per call, even though the corresponding XSharp wall method writes only its own side.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM mirror | $1F7A | 1 | Stage ID directly indexes the byte row directory. | `87:932E`, `84:8025` |
| Low WRAM mirror | $002C | 2 | X translation in pixels. Entry $8000 clears it, $8011 retains the caller's word. | `88:B5F4`, `84:8003`, `84:8006`, `84:8096` |
| Low WRAM mirror | $002E | 2 | Y translation in pixels. The moving wall writes integer Y minus 80. | `88:B5FD`, `84:8009`, `84:800C`, `84:809F` |
| Bank $84 stage directory | $B8A2 | 1 | Per-stage byte displacement relative to the directory base. Verified row offsets for stages 4, 10 and 11 are $73, $B1 and $C1. The indexed result is an eight-bit pointer-table offset. | `84:8025`, `84:8028`, `84:802C`, `84:8031` |
| Low WRAM mirror | $0020 | 2 | Script address within DBR $84. The script header and all relative map-source offsets share this base. | `84:802F`, `84:8034`, `84:8047`, `84:8073`, `84:80A8` |
| Script at DBR $84 and word $20 | +$00 | 1 | Zero returns. A nonzero header selects the first layer if odd and the second if even. | `84:8047`, `84:8049`, `84:804F` |
| Strip at script base + 1 + 7*i | +$00 | 1 | Bits 1..6 give cell count, bit zero selects vertical, and bit seven is forwarded. A zero low seven bits terminates the script. | `84:8073`, `84:8075`, `84:8078`, `84:807A`, `84:808C` |
| Strip at script base + 1 + 7*i | +$01 | 2 | Little-endian starting X before translation, in pixels. | `84:8093`, `84:8096` |
| Strip at script base + 1 + 7*i | +$03 | 2 | Little-endian starting Y before translation, in pixels. | `84:809C`, `84:809F` |
| Strip at script base + 1 + 7*i | +$05 | 2 | Little-endian byte displacement from script start to consecutive 16-bit map IDs. At $84:C0D6 the offset $001B gives $84:C0EB relative to $84:C0D0. | `84:80A5`, `84:80A8`, `84:80AA`, `84:80C0` |
| Low WRAM mirror | $0000 | 4 | Two coordinate words in X,Y order. The selected word advances by 16 pixels after each cell. | `84:8098`, `84:80A1`, `84:80D1`, `84:80D7` |
| Low WRAM mirror | $0008 | 2 | Second transfer destination stride in words. Horizontal uses 32, vertical uses one. | `84:8086`, `84:8159`, `84:8274` |
| Low WRAM mirror | $000A | 2 | Remaining strip cells. Each iteration decrements this word after the map write. | `84:8088`, `84:80DA` |
| Low WRAM mirror | $000C | 2 | Tilemap destination in words, optionally replaced with a wrapped tail and restored for the head. | `84:833A`, `84:81E3`, `84:823D`, `84:8170`, `84:8271` |
| Low WRAM mirror | $0010 | 3 | Long WRAM scene-grid pointer at $7E:E800 or $7E:EC00. The index is a 32 by 32 grid byte offset. | `84:9161`, `84:9166`, `84:916D`, `84:9172`, `84:91A0` |
| Low WRAM mirror | $0014 | 3 | Horizontal camera pointer during filtering. Reused for the first long queue pointer in bank $7E. | `84:810A`, `84:8118`, `84:811F`, `84:824B`, `84:825C`, `84:8268` |
| Low WRAM mirror | $0018 | 3 | Vertical camera pointer during filtering. Reused for the second long queue pointer in bank $7E. | `84:810F`, `84:811D`, `84:813C`, `84:8257`, `84:825E`, `84:826A` |
| Low WRAM mirror | $001C | 2 | First accepted map source in bank $84, advanced by two per definition. | `84:8101`, `84:81C4`, `84:8236`, `84:8288`, `84:82B6` |
| Low WRAM mirror | $0024 | 2 | Active map ID cursor in bank $84 during layout writes. Reused as a definition address in the selected layer's bank during emission. | `84:80AA`, `84:80C0`, `84:80CB`, `84:8291`, `84:82C9`, `84:82F2` |
| Low WRAM mirror | $0028 | 2 | Layer displacement added to the scene byte offset before indexing $7E:2000. Zero and $8600 select distinct grids and camera pairs. | `84:8060`, `84:80AF`, `84:80BD`, `84:80C2`, `84:8111` |
| Low WRAM mirror | $1FA1 | 2 | Layer tilemap base word, $5000 or $5800. | `84:803B`, `84:8054`, `84:831F` |
| Low WRAM mirror | $1FA3 | 2 | Count of cells accepted by the camera test. Reused as the active chunk length during page splitting and emission. | `84:806A`, `84:80F4`, `84:81BA`, `84:822C`, `84:82B8` |
| Low WRAM mirror | $1FA5 | 2 | Per-strip latch for the first accepted source and destination. | `84:8067`, `84:80F7`, `84:80FC` |
| Low WRAM mirror | $1FA7 | 2 | Control mask $0081. Its low byte is copied to both queue records. | `84:808F`, `84:8265`, `84:8268`, `84:826A` |
| Low WRAM mirror | $1FA9 | 2 | Coordinate byte index zero for a row or two for a column. Also selects payload ordering. | `84:8070`, `84:8080`, `84:8083`, `84:80CE`, `84:82A6` |
| Low WRAM mirror | $1FAD | 2 | Definition base low word loaded from $0B95 or $0B98. Bank comes from $0B97 or $0B9A when each definition is read. | `84:803E`, `84:8041`, `84:8057`, `84:805A`, `84:828E`, `84:8296`, `84:829E`, `84:82A3` |
| Low WRAM mirror | $00A5 | 2 | Transfer queue byte cursor. Allocation uses only bits 0..10, while the final write records the end relative to $F000. | `84:8241`, `84:8244`, `84:82C5` |
| Queue record in bank $7E | +$00 | 4 | One control byte, a little-endian destination word and a byte length. Each record then holds four payload bytes per cell. Two records are allocated per chunk. | `84:824B`, `84:8257`, `84:8268`, `84:8271`, `84:8276`, `84:8281`, `84:8283` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `84:B919` | `D0 C0` | `84` | `84:C0D0` | `84:802C` | Stage 4, command 2. First-layer script. 21 cells across from (7696, 704), source $84C0EB. |
| `84:B91B` | `D9 C0` | `84` | `84:C0D9` | `84:802C` | Stage 4, command 3. First-layer script. 21 cells across from (7696, 704), source $84C115. |
| `84:B91D` | `E2 C0` | `84` | `84:C0E2` | `84:802C` | Stage 4, command 4. First-layer script. 21 cells across from (7696, 704), source $84C13F. |
| `84:B953` | `50 BA` | `84` | `84:BA50` | `84:802C` | Stage 10, command 0. First-layer script. 11 cells down from (0, 0), source $84BA59. |
| `84:B959` | `A3 BA` | `84` | `84:BAA3` | `84:802C` | Stage 10, command 3. First-layer script. 11 cells down from (5184, 16), source $84BAB3. 11 cells down from (5296, 16), source $84BAC9. |
| `84:B95B` | `93 BB` | `84` | `84:BB93` | `84:802C` | Stage 10, command 4. First-layer script. 11 cells down from (5184, 16), source $84BBA3. 11 cells down from (5296, 16), source $84BBB9. |
| `84:B95D` | `57 BB` | `84` | `84:BB57` | `84:802C` | Stage 10, command 5. First-layer script. 11 cells down from (5168, 16), source $84BB67. 11 cells down from (5312, 16), source $84BB7D. |
| `84:B95F` | `1B BB` | `84` | `84:BB1B` | `84:802C` | Stage 10, command 6. First-layer script. 11 cells down from (5152, 16), source $84BB2B. 11 cells down from (5328, 16), source $84BB41. |
| `84:B961` | `DF BA` | `84` | `84:BADF` | `84:802C` | Stage 10, command 7. First-layer script. 11 cells down from (5136, 16), source $84BAEF. 11 cells down from (5344, 16), source $84BB05. |
| `84:B967` | `9A B9` | `84` | `84:B99A` | `84:802C` | Stage 11, command 2. First-layer script. 21 cells across from (3600, 704), source $84B9AC. |
| `84:B969` | `A3 B9` | `84` | `84:B9A3` | `84:802C` | Stage 11, command 3. First-layer script. 21 cells across from (3600, 704), source $84B9D6. |
| `87:9338` | `00 80 84` | encoded | `84:8000` | `87:9337` | Request ordinary-stage command four through the zero-offset entry. |
| `87:9602` | `00 80 84` | encoded | `84:8000` | `87:9601` | Pass the new command directly in byte A. |
| `88:B559` | `00 80 84` | encoded | `84:8000` | `88:B558` | Run command three for the pair of inner columns. |
| `88:B560` | `D6 B5` | `88` | `88:B5D6` | `88:B55F` | Use the translated column test. |
| `88:B60A` | `11 80 84` | encoded | `84:8011` | `88:B609` | The alternate entry skips all four offset clears. |
| `88:B679` | `00 80 84` | encoded | `84:8000` | `88:B678` | Run the current command, starting at four on either wall. |
| `84:804C` | `E9 80` | `84` | `84:80E9` | `84:804B` | A zero header exits without parsing a strip. |
| `84:80B4` | `6A 91` | `84` | `84:916A` | `84:80B3` | Compute the first layer's scene-local map offset. |
| `84:80B9` | `5E 91` | `84` | `84:915E` | `84:80B8` | Compute the second layer's scene-local map offset. |
| `84:80C7` | `ED 80` | `84` | `84:80ED` | `84:80C6` | Accumulate the portion selected by the camera test. |
| `84:80E4` | `58 81` | `84` | `84:8158` | `84:80E3` | Split if needed and append paired transfer records. |
| `84:80E7` | `67 80` | `84` | `84:8067` | `84:80E6` | Y still addresses the next control byte. |
| `84:80EE` | `07 81` | `84` | `84:8107` | `84:80ED` | The coordinate helper returns its last comparison flags. |
| `84:8104` | `17 83` | `84` | `84:8317` | `84:8103` | Build the first tilemap destination. |
| `84:815F` | `82 81` | `84` | `84:8182` | `84:815E` | Test horizontal page crossing. |
| `84:8166` | `E7 81` | `84` | `84:81E7` | `84:8165` | Test vertical row wrapping. |
| `84:816B` | `41 82` | `84` | `84:8241` | `84:816A` | A split leaves the wrapped tail active. Append that pair first. |
| `84:817E` | `41 82` | `84` | `84:8241` | `84:817D` | Emit the head, or the sole portion when there was no split. |
| `84:82AC` | `F2 82` | `84` | `84:82F2` | `84:82AB` | Separate each map's words by column. |
| `84:82B1` | `C9 82` | `84` | `84:82C9` | `84:82B0` | Separate each map's words by row. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 87:932E

Flame Mammoth defeat, byte-wide actor context.

```asm
; Source    M   X   Instruction       Interpretation
87:932E   8   8   LDA $1F7A
87:9331   8   8   CMP #$09
87:9333   8   8   BCS $87:933B      ; Stage IDs nine and above bypass this command.
87:9335   8   8   LDA #$04
87:9337   8   8   JSL $848000       ; Request ordinary-stage command four through the zero-offset entry.
```

### 87:95F7

Flame Mammoth conveyor change.

```asm
; Source    M   X   Instruction       Interpretation
87:95F7   8   8   DEC $34
87:95F9   8   8   BNE $87:9617      ; A nonzero timer skips the switch.
87:95FB   8   8   LDA $38
87:95FD   8   8   EOR #$01          ; Toggle bit zero of command two or three.
87:95FF   8   8   STA $38           ; Retain the command for the next reversal.
87:9601   8   8   JSL $848000       ; Pass the new command directly in byte A.
```

### 88:B552

Rangda closing endpoint.

```asm
; Source    M   X   Instruction       Interpretation
88:B552   8   8   LDA #$04
88:B554   8   8   STA $01           ; Set lifecycle four.
88:B556   8   8   LDA #$03
88:B558   8   8   JSL $848000       ; Run command three for the pair of inner columns.
88:B55C   8   8   RTS
```

### 88:B55D

Rangda intermediate closing step.

```asm
; Source    M   X   Instruction       Interpretation
88:B55D   8   8   LDA #$00          ; Pass command zero.
88:B55F   8   8   JMP $B5D6         ; Use the translated column test.
```

### 88:B5D6

Rangda translates a zero-origin script to the moving wall.

```asm
; Source    M   X   Instruction       Interpretation
88:B5D6   8   8   STA $0000         ; Save the byte command away from the actor direct page.
88:B5D9   8   8   REP #$20          ; Widen only A, leaving the side index eight-bit.
88:B5DB  16   8   LDA #$0008
88:B5DE  16   8   LDX $0B
88:B5E0  16   8   BEQ $88:B5E5      ; West tests low nibble eight, east seven.
88:B5E2  16   8   LDA #$0007
88:B5E5  16   8   STA $0001         ; Store the required alignment as a word.
88:B5E8  16   8   LDA $05
88:B5EA  16   8   AND #$000F
88:B5ED  16   8   CMP $0001
88:B5F0  16   8   BNE $88:B60D      ; Unaligned positions skip the script.
88:B5F2  16   8   LDA $05
88:B5F4  16   8   STA $002C         ; Supply wall X as the horizontal pixel offset.
88:B5F7  16   8   LDA $08
88:B5F9  16   8   CLC
88:B5FA  16   8   ADC #$FFB0
88:B5FD  16   8   STA $002E         ; Supply wall Y minus 80 as the vertical offset.
88:B600  16   8   SEP #$20          ; Restore M8 before loading the saved command.
88:B602   8   8   LDA #$10
88:B604   8   8   TSB $11           ; Set actor flag bit four.
88:B606   8   8   LDA $0000
88:B609   8   8   JSL $848011       ; The alternate entry skips all four offset clears.
88:B60D   8   8   SEP #$20          ; Normalize M after the word alignment path or the byte call.
88:B60F   8   8   RTS
```

### 88:B668

Rangda outward restoration.

```asm
; Source    M   X   Instruction       Interpretation
88:B668   8   8   REP #$20          ; Widen A only to test pre-move integer X.
88:B66A  16   8   LDA $05
88:B66C  16   8   AND #$000F
88:B66F  16   8   CMP #$0007
88:B672  16   8   SEP #$20          ; Return to M8 without disturbing the equality flag.
88:B674   8   8   BNE $88:B688      ; Require a low nibble of seven.
88:B676   8   8   LDA $35
88:B678   8   8   JSL $848000       ; Run the current command, starting at four on either wall.
88:B67C   8   8   LDA $35
88:B67E   8   8   CMP #$07
88:B680   8   8   BNE $88:B686      ; Only the last command clears the flag.
88:B682   8   8   LDA #$10
88:B684   8   8   TRB $11           ; Clear actor bit four.
88:B686   8   8   INC $35           ; Advance the command after executing it.
88:B688   8   8   RTS
```

### 84:8000

Run a script at its encoded origin.

```asm
; Source    M   X   Instruction       Interpretation
84:8000   8   8   PHP               ; Preserve caller status. The illustrated boss calls all use M8/X8.
84:8001   8   8   SEP #$30          ; Force byte A and indexes before scratch initialization.
84:8003   8   8   STZ $002C         ; Clear X displacement low byte.
84:8006   8   8   STZ $002D         ; Clear X displacement high byte.
84:8009   8   8   STZ $002E         ; Clear Y displacement low byte.
84:800C   8   8   STZ $002F         ; Clear Y displacement high byte.
84:800F   8   8   BRA $84:8014      ; Skip the second status save.
```

### 84:8011

Alternate entry with caller-supplied displacements.

```asm
; Source    M   X   Instruction       Interpretation
84:8011   8   8   PHP               ; Preserve status while retaining $002C and $002E.
84:8012   8   8   SEP #$30          ; Both entry paths converge in byte mode.
```

### 84:8014

Resolve a bank-relative stage command and initialize the first layer.

```asm
; Source    M   X   Instruction       Interpretation
84:8014   8   8   XBA               ; Exchange bytes twice around a zero load to clear the hidden high byte.
84:8015   8   8   LDA #$00
84:8017   8   8   XBA
84:8018   8   8   ASL A             ; Double the command byte. Bit seven goes into carry.
84:8019   8   8   TAY               ; Hold the doubled index in Y while changing banks.
84:801A   8   8   PHD               ; Save the actor direct page.
84:801B   8   8   PHB               ; Save the incoming data bank.
84:801C   8   8   LDA #$84
84:801E   8   8   PHA
84:801F   8   8   PLB               ; Set DBR to $84 for script reads.
84:8020   8   8   PEA $0000
84:8023   8   8   PLD               ; Set D to zero for the shared scratch area.
84:8024   8   8   TYA
84:8025   8   8   LDX $1F7A         ; Index the directory by the current stage byte.
84:8028   8   8   ADC $B8A2,X       ; ADC inherits the shift carry. For commands below 128 this adds the row offset to twice the command. The result wraps in eight bits.
84:802B   8   8   TAX
84:802C   8   8   LDA $B8A2,X       ; Load the script pointer low byte at directory base plus the combined index.
84:802F   8   8   STA $20           ; Save pointer low byte.
84:8031   8   8   LDA $B8A3,X       ; Read the next byte from the same bank.
84:8034   8   8   STA $21           ; Complete the little-endian pointer.
84:8036   8   8   REP #$10          ; Widen X and Y, keeping A byte-wide for the header.
84:8038   8  16   LDX #$5000
84:803B   8  16   STX $1FA1         ; Default transfer address base is $5000.
84:803E   8  16   LDX $0B95
84:8041   8  16   STX $1FAD         ; Cache the first layer's map-definition base word.
84:8044   8  16   LDX #$0000
84:8047   8  16   LDA ($20)         ; Read byte zero through DBR $84.
84:8049   8  16   BNE $84:804E      ; Any nonzero header goes to the layer selector.
84:804B   8  16   JMP $80E9         ; A zero header exits without parsing a strip.
```

### 84:804E

Select the layer from the header low bit.

```asm
; Source    M   X   Instruction       Interpretation
84:804E   8  16   LSR A
84:804F   8  16   BCS $84:8060      ; Odd headers retain first-layer defaults and X zero.
84:8051   8  16   LDX #$5800
84:8054   8  16   STX $1FA1         ; Nonzero even headers select base $5800.
84:8057   8  16   LDX $0B98
84:805A   8  16   STX $1FAD         ; Use the second layer's map-definition base word.
84:805D   8  16   LDX #$8600
84:8060   8  16   STX $28           ; Cache zero or $8600 as both layer selector and WRAM byte displacement.
84:8062   8  16   LDY #$0001        ; The first strip starts immediately after the header.
84:8065   8  16   REP #$20          ; Subsequent fields and coordinates use M16/X16.
```

### 84:8067

Decode one seven-byte strip record and advance to the next.

```asm
; Source    M   X   Instruction       Interpretation
84:8067  16  16   STZ $1FA5         ; Clear the first-accepted-cell latch.
84:806A  16  16   STZ $1FA3         ; Reset accepted cell count for this strip.
84:806D  16  16   LDX #$0020        ; Horizontal strips separate their queued destinations by 32 words.
84:8070  16  16   STZ $1FA9         ; Coordinate index zero selects X.
84:8073  16  16   LDA ($20),Y       ; Read the control byte with an overlapping word load.
84:8075  16  16   AND #$007F
84:8078  16  16   BEQ $84:80E9      ; Stop when bits 0..6 are all zero, regardless of bit seven.
84:807A  16  16   LSR A             ; Extract count from bits 1..6, leaving orientation in carry.
84:807B  16  16   BCC $84:8086      ; Clear bit zero retains horizontal defaults.
84:807D  16  16   LDX #$0001        ; Vertical strips use adjacent destination words.
84:8080  16  16   INC $1FA9
84:8083  16  16   INC $1FA9         ; Two increments make coordinate index two, selecting Y.
84:8086  16  16   STX $08           ; Store the second destination displacement.
84:8088  16  16   STA $0A           ; Store remaining 16-pixel cells.
84:808A  16  16   LDA ($20),Y
84:808C  16  16   AND #$0081
84:808F  16  16   STA $1FA7         ; Forward only control bits seven and zero to both queue records.
84:8092  16  16   INY
84:8093  16  16   LDA ($20),Y
84:8095  16  16   CLC
84:8096  16  16   ADC $2C           ; Add the caller's X translation modulo 65536.
84:8098  16  16   STA $00           ; Start X in whole pixels.
84:809A  16  16   INY
84:809B  16  16   INY
84:809C  16  16   LDA ($20),Y
84:809E  16  16   CLC
84:809F  16  16   ADC $2E           ; Add the caller's Y translation.
84:80A1  16  16   STA $02           ; Start Y in whole pixels.
84:80A3  16  16   INY
84:80A4  16  16   INY
84:80A5  16  16   LDA ($20),Y       ; Read the final word of this record at offset five.
84:80A7  16  16   CLC
84:80A8  16  16   ADC $20           ; Add the script base, not the address of this record.
84:80AA  16  16   STA $24           ; Save the resulting bank $84 source for map words.
84:80AC  16  16   INY
84:80AD  16  16   INY               ; Y now points to the following strip or terminator.
```

### 84:80AE

Choose the scene-index grid per cell.

```asm
; Source    M   X   Instruction       Interpretation
84:80AE  16  16   PHY               ; Protect the record cursor from the address helper.
84:80AF  16  16   LDA $28
84:80B1  16  16   BNE $84:80B8      ; A nonzero layer displacement selects the second grid.
84:80B3  16  16   JSR $916A         ; Compute the first layer's scene-local map offset.
84:80B6  16  16   BRA $84:80BB      ; Join the common WRAM write.
```

### 84:80B8

Second-layer address call.

```asm
; Source    M   X   Instruction       Interpretation
84:80B8  16  16   JSR $915E         ; Compute the second layer's scene-local map offset.
```

### 84:915E

Select the second scene-index grid.

```asm
; Source    M   X   Instruction       Interpretation
84:915E  16  16   LDA #$EC00
84:9161  16  16   STA $10           ; Set pointer low word to $EC00.
84:9163  16  16   LDA #$007E
84:9166  16  16   STA $12           ; Set pointer bank to $7E.
84:9168  16  16   BRA $84:9174      ; Use the common coordinate calculation.
```

### 84:916A

Select the first scene-index grid.

```asm
; Source    M   X   Instruction       Interpretation
84:916A  16  16   LDA #$E800
84:916D  16  16   STA $10           ; Set pointer low word to $E800.
84:916F  16  16   LDA #$007E
84:9172  16  16   STA $12           ; Store bank $7E and zero the padding byte.
```

### 84:9174

Convert pixel coordinates to a scene map byte offset.

```asm
; Source    M   X   Instruction       Interpretation
84:9174  16  16   LDA $02
84:9176  16  16   AND #$00F0
84:9179  16  16   ASL A
84:917A  16  16   STA $04           ; Y bits 4..7 times 32 bytes per row.
84:917C  16  16   LDA $00
84:917E  16  16   AND #$00FF
84:9181  16  16   LSR A
84:9182  16  16   LSR A
84:9183  16  16   LSR A
84:9184  16  16   AND #$FFFE        ; Reduce the X low byte to an even cell offset from zero through 30.
84:9187  16  16   CLC
84:9188  16  16   ADC $04
84:918A  16  16   STA $06           ; Save the byte offset within a 16 by 16 scene.
84:918C  16  16   LDA $00
84:918E  16  16   XBA
84:918F  16  16   AND #$001F        ; Use the low five bits of the X high byte as the scene column.
84:9192  16  16   STA $04           ; Reuse scratch for the scene column.
84:9194  16  16   LDA $02
84:9196  16  16   AND #$1F00        ; Select five scene row bits from Y.
84:9199  16  16   LSR A
84:919A  16  16   LSR A
84:919B  16  16   LSR A
84:919C  16  16   CLC
84:919D  16  16   ADC $04           ; Form row times 32 plus column, an index from zero through 1023.
84:919F  16  16   TAY
84:91A0  16  16   LDA [$10],Y       ; Read the selected WRAM grid through a long pointer.
84:91A2  16  16   AND #$00FF        ; Keep the low scene ID byte only.
84:91A5  16  16   TAY
84:91A6  16  16   XBA
84:91A7  16  16   ASL A             ; XBA and ASL scale the ID by $0200 using 16-bit arithmetic.
84:91A8  16  16   CLC
84:91A9  16  16   ADC $06           ; Add the in-scene cell offset, wrapping to a word.
84:91AB  16  16   TAX               ; Return the byte displacement in both A and X.
84:91AC  16  16   RTS
```

### 84:80BB

Write every cell, then decide whether to queue a visible subset.

```asm
; Source    M   X   Instruction       Interpretation
84:80BB  16  16   PLY               ; Recover the next strip cursor.
84:80BC  16  16   CLC
84:80BD  16  16   ADC $28           ; Add zero or $8600 to the scene map byte displacement.
84:80BF  16  16   TAX
84:80C0  16  16   LDA ($24)         ; Read a 16-bit map ID through the bank $84 source cursor.
84:80C2  16  16   STA $7E2000,X     ; Write the map ID to WRAM even outside the transfer window.
84:80C6  16  16   JSR $80ED         ; Accumulate the portion selected by the camera test.
84:80C9  16  16   INC $24
84:80CB  16  16   INC $24           ; Advance the source by one word.
84:80CD  16  16   PHX
84:80CE  16  16   LDX $1FA9         ; Choose X at offset zero or Y at offset two.
84:80D1  16  16   LDA $00,X
84:80D3  16  16   CLC
84:80D4  16  16   ADC #$0010
84:80D7  16  16   STA $00,X         ; Write the chosen coordinate plus 16 pixels.
84:80D9  16  16   PLX
84:80DA  16  16   DEC $0A           ; Decrement only after the write.
84:80DC  16  16   BNE $84:80AE      ; Continue the strip until its count reaches zero.
84:80DE  16  16   LDA $1FA3
84:80E1  16  16   BEQ $84:80E6      ; No accepted cells means no queue record.
84:80E3  16  16   JSR $8158         ; Split if needed and append paired transfer records.
84:80E6  16  16   JMP $8067         ; Y still addresses the next control byte.
```

### 84:80E9

Restore caller state on both exits.

```asm
; Source    M   X   Instruction       Interpretation
84:80E9  16  16   PLB               ; Restore DBR. The zero-header path arrives in M8/X16, the terminator in M16/X16. Neither affects these pulls.
84:80EA  16  16   PLD               ; Restore the actor direct page.
84:80EB  16  16   PLP               ; Restore the caller's processor flags and widths.
```

### 84:80EC

Return to the illustrated byte-mode callers.

```asm
; Source    M   X   Instruction       Interpretation
84:80EC   8   8   RTL               ; Long return following PLP.
```

### 84:80ED

Count accepted cells and retain the first source address.

```asm
; Source    M   X   Instruction       Interpretation
84:80ED  16  16   JSR $8107         ; The coordinate helper returns its last comparison flags.
84:80F0  16  16   BEQ $84:80F4      ; Equality is accepted, including equality from the early horizontal return.
84:80F2  16  16   BCS $84:8106      ; Reject only when carry is set and zero clear.
84:80F4  16  16   INC $1FA3         ; Count a cell for output after its WRAM update.
84:80F7  16  16   LDA $1FA5
84:80FA  16  16   BNE $84:8106      ; Later accepted cells only increment the count.
84:80FC  16  16   INC $1FA5         ; Latch the first accepted cell.
84:80FF  16  16   LDA $24
84:8101  16  16   STA $1C           ; Remember its bank $84 map source.
84:8103  16  16   JSR $8317         ; Build the first tilemap destination.
84:8106  16  16   RTS
```

### 84:8107

Test aligned cell centers against the selected layer's camera.

```asm
; Source    M   X   Instruction       Interpretation
84:8107  16  16   LDA #$1E4D
84:810A  16  16   STA $14           ; First horizontal camera word is at $1E4D.
84:810C  16  16   LDA #$1E50
84:810F  16  16   STA $18           ; First vertical camera word is at $1E50.
84:8111  16  16   LDA $28
84:8113  16  16   BEQ $84:811F      ; The zero layer retains those addresses.
84:8115  16  16   LDA #$1E8D
84:8118  16  16   STA $14           ; Second horizontal camera word is at $1E8D.
84:811A  16  16   LDA #$1E90
84:811D  16  16   STA $18           ; Second vertical camera word is at $1E90.
84:811F  16  16   LDA ($14)
84:8121  16  16   CLC
84:8122  16  16   ADC #$0080
84:8125  16  16   STA $22           ; Cache camera X plus 128.
84:8127  16  16   LDA $00
84:8129  16  16   AND #$FFF0        ; Round X down to a 16-pixel boundary.
84:812C  16  16   CLC
84:812D  16  16   ADC #$0008        ; Use the cell center.
84:8130  16  16   SEC
84:8131  16  16   SBC $22
84:8133  16  16   CLC
84:8134  16  16   ADC #$0098
84:8137  16  16   CMP #$0130        ; Compare the unsigned word (centerX - cameraX + 24) modulo 65536 with 304.
84:813A  16  16   BCS $84:8157      ; At or above 304 return immediately. Exactly 304 reaches the caller with Z set, bypassing vertical rejection.
84:813C  16  16   LDA ($18)
84:813E  16  16   CLC
84:813F  16  16   ADC #$0070
84:8142  16  16   STA $22           ; Cache camera Y plus 112.
84:8144  16  16   LDA $02
84:8146  16  16   AND #$FFF0
84:8149  16  16   CLC
84:814A  16  16   ADC #$0008
84:814D  16  16   SEC
84:814E  16  16   SBC $22           ; Subtract that reference from the aligned cell center.
84:8150  16  16   CLC
84:8151  16  16   ADC #$0078
84:8154  16  16   CMP #$00F0        ; Compare (centerY - cameraY + 8) modulo 65536 with 240. The caller accepts equality.
84:8157  16  16   RTS
```

### 84:8317

Compute a tilemap destination in word units.

```asm
; Source    M   X   Instruction       Interpretation
84:8317  16  16   LDA $00
84:8319  16  16   AND #$0100        ; X bit eight selects one of two adjacent pages.
84:831C  16  16   ASL A
84:831D  16  16   ASL A
84:831E  16  16   CLC
84:831F  16  16   ADC $1FA1
84:8322  16  16   STA $0C           ; Save layer base plus zero or $0400.
84:8324  16  16   LDA $00
84:8326  16  16   AND #$00F0
84:8329  16  16   LSR A
84:832A  16  16   LSR A
84:832B  16  16   LSR A
84:832C  16  16   STA $0E           ; Store twice the cell column within the page.
84:832E  16  16   LDA $02
84:8330  16  16   AND #$00F0        ; Use Y bits 4..7 for the cell row.
84:8333  16  16   ASL A
84:8334  16  16   ASL A
84:8335  16  16   CLC
84:8336  16  16   ADC $0E           ; Combine the row times 64 with the column times two.
84:8338  16  16   ADC $0C
84:833A  16  16   STA $0C           ; Save the resulting tilemap address.
84:833C  16  16   RTS
```

### 84:8158

Dispatch strip boundary handling.

```asm
; Source    M   X   Instruction       Interpretation
84:8158  16  16   PHY               ; Preserve the main record cursor across queue generation.
84:8159  16  16   LDA $08
84:815B  16  16   LSR A
84:815C  16  16   BCS $84:8165      ; Stride one selects a column, stride 32 a row.
84:815E  16  16   JSR $8182         ; Test horizontal page crossing.
84:8161  16  16   BCS $84:817D      ; Carry set means one chunk suffices.
84:8163  16  16   BRA $84:816A      ; Queue the wrapped portion first.
```

### 84:8165

Check the vertical case.

```asm
; Source    M   X   Instruction       Interpretation
84:8165  16  16   JSR $81E7         ; Test vertical row wrapping.
84:8168  16  16   BCS $84:817D      ; Carry set skips the split path.
```

### 84:816A

Emit one or two pairs and recover the script cursor.

```asm
; Source    M   X   Instruction       Interpretation
84:816A  16  16   JSR $8241         ; A split leaves the wrapped tail active. Append that pair first.
84:816D  16  16   LDA $0012
84:8170  16  16   STA $0C           ; Restore the saved head destination.
84:8172  16  16   LDA $001E
84:8175  16  16   STA $1C           ; Restore the original head source.
84:8177  16  16   LDA $0026
84:817A  16  16   STA $1FA3         ; Restore the head count.
84:817D  16  16   JSR $8241         ; Emit the head, or the sole portion when there was no split.
84:8180  16  16   PLY               ; Restore Y to the next script record.
84:8181  16  16   RTS
```

### 84:8182

Split a horizontal run across a 32-word row boundary.

```asm
; Source    M   X   Instruction       Interpretation
84:8182  16  16   LDA $1FA3
84:8185  16  16   ASL A
84:8186  16  16   DEC A
84:8187  16  16   CLC
84:8188  16  16   ADC $0C
84:818A  16  16   STA $22           ; Save inclusive last word as start + 2 * count - 1.
84:818C  16  16   LDA $0C
84:818E  16  16   ORA #$001F        ; Set the five column bits to find the last address in this row.
84:8191  16  16   CMP $22
84:8193  16  16   BCS $84:81E6      ; If it fits, return with carry set.
84:8195  16  16   LDA $0C
84:8197  16  16   STA $0012         ; Save the original destination.
84:819A  16  16   LDA $1C
84:819C  16  16   STA $001E         ; Save the original source.
84:819F  16  16   LDA $1FA3
84:81A2  16  16   STA $0026         ; Temporarily copy the full count.
84:81A5  16  16   LDA $0C
84:81A7  16  16   ORA #$001F
84:81AA  16  16   INC A
84:81AB  16  16   SEC
84:81AC  16  16   SBC $0C
84:81AE  16  16   LSR A
84:81AF  16  16   STA $0026         ; Replace the copy with cells fitting before the boundary.
84:81B2  16  16   EOR #$FFFF
84:81B5  16  16   INC A
84:81B6  16  16   CLC
84:81B7  16  16   ADC $1FA3
84:81BA  16  16   STA $1FA3         ; Keep the remainder as the active tail count.
84:81BD  16  16   LDA $0026
84:81C0  16  16   ASL A
84:81C1  16  16   CLC
84:81C2  16  16   ADC $1C
84:81C4  16  16   STA $1C           ; Advance the map source past the head, two bytes per cell.
84:81C6  16  16   LDX #$5800
84:81C9  16  16   LDA $28
84:81CB  16  16   BEQ $84:81D0      ; Use wrap limit $5800 or $6000 according to the layer.
84:81CD  16  16   LDX #$6000
84:81D0  16  16   STX $22           ; Hold the exclusive wrap limit.
84:81D2  16  16   LDA $0C
84:81D4  16  16   AND #$FFE0
84:81D7  16  16   CLC
84:81D8  16  16   ADC #$0400        ; Advance the row-aligned destination by one page.
84:81DB  16  16   CMP $22
84:81DD  16  16   BCC $84:81E3      ; Only wrap when reaching the layer limit.
84:81DF  16  16   SEC
84:81E0  16  16   SBC #$0800        ; Subtract two pages.
84:81E3  16  16   STA $0C           ; Set the wrapped destination.
84:81E5  16  16   CLC               ; Clear carry to request two chunks.
84:81E6  16  16   RTS
```

### 84:81E7

Split a vertical run at the last page row.

```asm
; Source    M   X   Instruction       Interpretation
84:81E7  16  16   LDA $1FA3
84:81EA  16  16   DEC A
84:81EB  16  16   ASL A
84:81EC  16  16   ASL A
84:81ED  16  16   ASL A
84:81EE  16  16   ASL A
84:81EF  16  16   ASL A
84:81F0  16  16   ASL A
84:81F1  16  16   CLC
84:81F2  16  16   ADC $0C
84:81F4  16  16   STA $22           ; Save the start address of the final cell as start + 64 * (count - 1).
84:81F6  16  16   LDA $0C
84:81F8  16  16   ORA #$03E0        ; Set row bits 5..9 to locate the page bottom in this column.
84:81FB  16  16   CMP $22
84:81FD  16  16   BCS $84:8240      ; Return with carry set when the last cell fits.
84:81FF  16  16   LDA $0C
84:8201  16  16   STA $0012         ; Save the original destination.
84:8204  16  16   LDA $1C
84:8206  16  16   STA $001E         ; Save the original source.
84:8209  16  16   LDA $1FA3
84:820C  16  16   STA $0026         ; Temporarily copy the count.
84:820F  16  16   LDA $0C
84:8211  16  16   ORA #$03E0
84:8214  16  16   CLC
84:8215  16  16   ADC #$0020
84:8218  16  16   SEC
84:8219  16  16   SBC $0C
84:821B  16  16   LSR A
84:821C  16  16   LSR A
84:821D  16  16   LSR A
84:821E  16  16   LSR A
84:821F  16  16   LSR A
84:8220  16  16   LSR A
84:8221  16  16   STA $0026         ; Store head cells as distance to next page row divided by 64.
84:8224  16  16   EOR #$FFFF
84:8227  16  16   INC A
84:8228  16  16   CLC
84:8229  16  16   ADC $1FA3
84:822C  16  16   STA $1FA3         ; Store tail cells as count minus head.
84:822F  16  16   LDA $0026
84:8232  16  16   ASL A
84:8233  16  16   CLC
84:8234  16  16   ADC $1C
84:8236  16  16   STA $1C           ; Skip the head source words.
84:8238  16  16   LDA $0C
84:823A  16  16   AND #$FC1F        ; Clear row bits, keeping page and column.
84:823D  16  16   STA $0C           ; Start the tail at the top of the same page.
84:823F  16  16   CLC               ; Clear carry to request two chunks.
84:8240  16  16   RTS
```

### 84:8241

Allocate paired WRAM records and resolve each map definition.

```asm
; Source    M   X   Instruction       Interpretation
84:8241  16  16   LDA $00A5
84:8244  16  16   AND #$07FF        ; Mask the queue cursor to eleven bits at pair allocation.
84:8247  16  16   CLC
84:8248  16  16   ADC #$F000
84:824B  16  16   STA $14           ; Store the first start word, $F000 plus that offset.
84:824D  16  16   LDA $1FA3
84:8250  16  16   ASL A
84:8251  16  16   ASL A
84:8252  16  16   ADC #$0004        ; Four payload bytes per cell plus a four-byte header.
84:8255  16  16   ADC $14
84:8257  16  16   STA $18           ; Second start immediately follows the first record.
84:8259  16  16   LDA #$007E
84:825C  16  16   STA $16           ; First destination pointer uses bank $7E.
84:825E  16  16   STA $1A           ; Second destination pointer also uses bank $7E.
84:8260  16  16   SEP #$20          ; Byte accumulator, with indexes still 16-bit.
84:8262   8  16   LDY #$0000
84:8265   8  16   LDA $1FA7
84:8268   8  16   STA [$14],Y       ; Write strip control bits 7 and 0 to the first header.
84:826A   8  16   STA [$18],Y       ; Copy the same control byte to the second header.
84:826C   8  16   INY
84:826D   8  16   REP #$20
84:826F  16  16   LDA $0C
84:8271  16  16   STA [$14],Y       ; Write first tilemap word address at header offset one.
84:8273  16  16   CLC
84:8274  16  16   ADC $08
84:8276  16  16   STA [$18],Y       ; Write the second address after adding the orientation stride.
84:8278  16  16   INY
84:8279  16  16   INY
84:827A  16  16   SEP #$20
84:827C   8  16   LDA $1FA3
84:827F   8  16   ASL A
84:8280   8  16   ASL A
84:8281   8  16   STA [$14],Y       ; Store four times the cell count as a byte length.
84:8283   8  16   STA [$18],Y       ; Use the same length in the second record.
84:8285   8  16   INY
84:8286   8  16   REP #$20
84:8288  16  16   LDA ($1C)         ; Read the next map ID from the original bank $84 source.
84:828A  16  16   ASL A
84:828B  16  16   ASL A
84:828C  16  16   ASL A
84:828D  16  16   CLC
84:828E  16  16   ADC $1FAD         ; Add eight times the map ID to the layer definition base in 16 bits.
84:8291  16  16   STA $24           ; Reuse the old map cursor as the definition pointer.
84:8293  16  16   PHB               ; Save DBR before changing the source bank.
84:8294  16  16   SEP #$20
84:8296   8  16   LDA $0B97
84:8299   8  16   PHX
84:829A   8  16   LDX $28
84:829C   8  16   BEQ $84:82A1      ; Zero selects the first bank byte at $0B97.
84:829E   8  16   LDA $0B9A         ; Otherwise load the second bank byte at $0B9A.
84:82A1   8  16   PLX
84:82A2   8  16   PHA
84:82A3   8  16   PLB               ; Install the definition bank for indirect source reads.
84:82A4   8  16   REP #$20
84:82A6  16  16   LDA $1FA9
84:82A9  16  16   BEQ $84:82B0      ; Coordinate index zero selects horizontal word ordering.
84:82AB  16  16   JSR $82F2         ; Separate each map's words by column.
84:82AE  16  16   BRA $84:82B3      ; Skip the row formatter.
```

### 84:82B0

Format a horizontal run.

```asm
; Source    M   X   Instruction       Interpretation
84:82B0  16  16   JSR $82C9         ; Separate each map's words by row.
```

### 84:82B3

Close one definition and advance the paired queue.

```asm
; Source    M   X   Instruction       Interpretation
84:82B3  16  16   PLB               ; Restore DBR $84 before fetching another map ID.
84:82B4  16  16   INC $1C
84:82B6  16  16   INC $1C           ; Advance the accepted source cursor by one word.
84:82B8  16  16   DEC $1FA3         ; Consume one queued cell.
84:82BB  16  16   BNE $84:8288      ; Repeat from map lookup until the chunk ends.
84:82BD  16  16   TYA
84:82BE  16  16   CLC
84:82BF  16  16   ADC $18           ; Add the byte count in Y to the second record start.
84:82C1  16  16   SEC
84:82C2  16  16   SBC #$F000
84:82C5  16  16   STA $00A5         ; Store the next unmasked queue offset relative to $F000.
84:82C8  16  16   RTS
```

### 84:82C9

Horizontal record payload order.

```asm
; Source    M   X   Instruction       Interpretation
84:82C9  16  16   LDA ($24)
84:82CB  16  16   INC $24
84:82CD  16  16   INC $24
84:82CF  16  16   STA [$14],Y       ; Write definition word zero to record one.
84:82D1  16  16   INY
84:82D2  16  16   INY
84:82D3  16  16   LDA ($24)
84:82D5  16  16   INC $24
84:82D7  16  16   INC $24
84:82D9  16  16   STA [$14],Y       ; Write word one to record one at the next word position.
84:82DB  16  16   DEY
84:82DC  16  16   DEY               ; Rewind Y by two for the other record.
84:82DD  16  16   LDA ($24)
84:82DF  16  16   INC $24
84:82E1  16  16   INC $24
84:82E3  16  16   STA [$18],Y       ; Write word two to record two.
84:82E5  16  16   INY
84:82E6  16  16   INY
84:82E7  16  16   LDA ($24)
84:82E9  16  16   INC $24
84:82EB  16  16   INC $24
84:82ED  16  16   STA [$18],Y       ; Write word three to record two.
84:82EF  16  16   INY
84:82F0  16  16   INY               ; Y has advanced four bytes overall.
84:82F1  16  16   RTS
```

### 84:82F2

Vertical record payload order.

```asm
; Source    M   X   Instruction       Interpretation
84:82F2  16  16   LDA ($24)
84:82F4  16  16   INC $24
84:82F6  16  16   INC $24
84:82F8  16  16   STA [$14],Y       ; Write definition word zero to record one.
84:82FA  16  16   LDA ($24)
84:82FC  16  16   INC $24
84:82FE  16  16   INC $24
84:8300  16  16   STA [$18],Y       ; Write word one to record two at the same offset.
84:8302  16  16   INY
84:8303  16  16   INY
84:8304  16  16   LDA ($24)
84:8306  16  16   INC $24
84:8308  16  16   INC $24
84:830A  16  16   STA [$14],Y       ; Write word two to record one at the next word position.
84:830C  16  16   LDA ($24)
84:830E  16  16   INC $24
84:8310  16  16   INC $24
84:8312  16  16   STA [$18],Y       ; Write word three to record two.
84:8314  16  16   INY
84:8315  16  16   INY               ; Y has advanced four bytes overall.
84:8316  16  16   RTS
```

## Sources

- `MegaEDXCore/Research/mmx1-flame-mammoth.json`
- `MegaEDXCore/Research/mmx1-rangda-bangda.json`
- `docs/bosses/review/X1-FlameMammoth.md`
- `docs/bosses/encounters/X1-Rangda.md`
- `XSharp.Bosses.X1/Controllers/FlameMammothControl.cs`
- `XSharp.Bosses.X1/Mammoth.cs`
- `XSharp.Bosses.X1/RangdaWall.cs`
- `XSharp.Bosses.X1/RangdaRoom.cs`

## Open questions

- RangdaWall.OnThink and WriteColumn restore only the issuing side. The two-strip scripts for commands 4..7 instead write both sides per invocation. All 88 map IDs matched RestoredMap after reversing command order into column order. Matching the final words does not establish the intermediate update sequence or live parity.
- Mammoth.cs writes the selected belt at room-relative coordinates. The ROM directories select different absolute X origins for stages 4 and 11. This review checks the source ranges and 21-cell counts, without evaluating custom rooms.
- The sampled scripts do not establish all valid stage and command bounds. The interpreter performs no explicit directory bounds test. Sampled counts are positive. Bit zero alone with count zero would bypass the low-seven-bit terminator and enter a post-decrement loop.
- The camera test filters transfer requests only. The queue consumer, meaning of forwarded bit seven, capacity management and display timing are outside this review. The definition-bank path assumes a low-WRAM mirror for its absolute $1FA9 read.
- The arithmetic assumes normal binary mode. Entry PHP and exit PLP preserve widths, but the forced eight-bit index mode does not preserve arbitrary original X and Y contents. No emulation or runtime comparison was performed.
