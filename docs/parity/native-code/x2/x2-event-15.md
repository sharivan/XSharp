# X2 — Crossing direction and resource selection

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Eight type 2 selectors share $01:FD1F. The ordinary $00:D05E scan dispatches a nonzero active byte through the word table at $00:F838, mirrored at $80:F838. The restricted $00:D07F scan requires bit 7 of that byte. The camera reader normally claims a free 16-byte slot with active byte 1, so this alone does not qualify it for the restricted scan. A fresh zeroed side latch establishes the initial side without firing. Subsequent changes use the high parameter nibble when moving into the negative side and the low nibble when moving out. Equality belongs to the nonnegative side. The handler tests the camera only after processing the crossing, so the last active update can apply a change and rearm the event in the same call. The 13 stage streams in bank $29, the source inventory and the package files agree on all 168 placements, including 162 resource changes and six debris crossings. Stage 12 has none. The slots run from $1D18 to $1E08 in $10-byte steps. The allocator scans for the first zero leading word and skips admission when all 16 are occupied. On success $00:DD60 marks the row, $00:DD69..DD88 copies coordinates, ID and parameter, $00:DD8B increments the active byte and $00:DD92 stores the WRAM link. The camera band must expose the marker and its five-byte indexed row must have zero status before allocation. There is no perpendicular proximity condition in the subsequent player side test. The source and package comparison found 13, 17, 14, 25, 11, 14, 8, 21, 13, 11, 6, 15 and 0 such lines respectively in decimal stages 0 through 12.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Type 2 slot at D | +$00 | 1 | Normally 1 after camera admission. The normal scan accepts any nonzero value. The restricted scan tests bit 7. Retirement clears this with the adjacent phase as a word. | `00:DB5E` |
| Type 2 slot at D | +$01 | 1 | Phase byte offset into the two pointers at $01:FD35. Zero initiates a side sample, 2 continues observation. No local bounds test. | `01:FD24`, `01:FD26`, `01:FD3B`, `00:DB5E` |
| Type 2 slot at D | +$02 | 1 | Side state. Zero is nonnegative and 2 is negative. The negative transition writes only this byte, while the forward transition clears a word. | `01:FD44`, `01:FD46`, `01:FD48`, `01:FD56`, `01:FD69`, `00:DB60` |
| Type 2 slot at D | +$03 | 1 | Adjacent scratch byte cleared by the forward transition and by retirement. No independent use is established here. | `01:FD69`, `00:DB60` |
| Type 2 slot at D | +$05 | 2 | Integer X in pixels, initially the low 13 bits of the packed placement coordinate. Used for X-side tests and camera retention. | `01:FD85`, `00:D816` |
| Type 2 slot at D | +$08 | 2 | Integer Y in pixels, also used by the camera test regardless of the selected crossing axis. | `01:FD85`, `00:D825` |
| Type 2 slot at D | +$0A | 1 | ID copied from source record +3. $15..$1A and $1C..$1D map to eight veneers. The independent $1B entry is excluded despite the shared table span. | `01:FD58`, `01:FD6B`, `01:FD77`, `01:FD7D` |
| Type 2 slot at D | +$0B | 1 | Source record +4. Bits 0..3 select the forward value. Bits 4..7 select the backward value. The parameter can be zero in either direction. | `01:FD88`, `01:FDBE`, `01:FDD3`, `01:FDE8`, `01:FDFD` |
| Type 2 slot at D | +$0C | 2 | Little-endian offset in bank $7E to a five-byte activation row. Zero skips rearming that row, but the slot is still released. | `00:DB4F`, `00:DB51`, `00:DB58` |
| Type 2 slot at D | +$0E | 2 | Final word cleared at retirement along with +$00..+$03. | `00:DB62` |
| Data bank $06 | $F1B8 | 9 | One axis-offset byte per ID from $15 through $1D. Offsets 5,5,5,8,8,8,0,5,8 select coordinate fields. The zero at index 6 corresponds to the separate $1B handler. The word read overfetches one neighboring byte, discarded by TAX. | `01:FD7E`, `01:FD81` |
| Player $09D8 | +$05 | 2 | Integer X at $09DD, used for IDs $15, $16, $17 and $1C. The negative test uses the sign bit of a 16-bit subtraction. | `01:FD82`, `01:FD85` |
| Player $09D8 | +$08 | 2 | Integer Y at $09E0, used for IDs $18, $19, $1A and $1D. A zero difference is on the forward side. | `01:FD82`, `01:FD85` |
| Program bank $01 | $FD91 | 18 | Backward action table. Nine little-endian words addressed by 2*(ID-$15), with $0000 at offset $0C. The eight callers use offsets 0,2,4,6,8,10,14,16 in decimal. | `01:FD5E`, `01:FD5F`, `01:FD60` |
| Program bank $01 | $FDA3 | 18 | Forward action table. Same indexing and unused $1B offset as the backward table. No action table entry is read until the observed side changes. | `01:FD71`, `01:FD72`, `01:FD73` |
| Low WRAM | $1F18 | 1 | Current object tile selector, written as a nibble value and read later by the installed task. | `01:FDC2`, `00:AD48`, `00:AD4B` |
| Low WRAM | $1F19 | 1 | Current background tile selector, sampled by the separate task after registration. | `01:FDD7`, `00:B107`, `00:B10A` |
| Low WRAM | $1F1A | 1 | Current palette selector. The crossing pathway reads this immediately using a zero adjustment. | `01:FDEC`, `00:B1DF`, `00:B1E2` |
| Low WRAM | $1F1B | 1 | Debris material selector. The common writer only changes the byte. For the stage 6 source at $29:EC24, Y=944 and parameter $64 select 4 downward to equality and 6 on the reverse crossing. | `01:FDF6`, `01:FDFF`, `01:FE01` |
| Low WRAM | $1E5D | 2 | Camera left in integer pixels. Normal retained horizontal deltas are -64 through 319 inclusive. | `00:D818`, `00:D81F`, `00:D822` |
| Low WRAM | $1E60 | 2 | Camera top in integer pixels. Normal retained vertical deltas are -64 through 287 inclusive. | `00:D827`, `00:D82E` |
| Direct page zero | +$40 | 4 | Object task control word $0101 followed by the word address $AD38 installed by the common helper with X=$10. | `00:AD28`, `00:AD2B`, `00:AD2D`, `00:81A3`, `00:81A8` |
| Direct page zero | +$50 | 4 | Background task control word $0101 followed by $B101 installed with X=$20. | `00:B0F1`, `00:B0F4`, `00:B0F6`, `00:81A3`, `00:81A8` |
| Direct page zero | +$00 | 2 | Palette table displacement equal to twice the selected nibble for this path. | `00:B1E9`, `00:B1F7` |
| Direct page zero | +$02 | 2 | Initially zero adjustment for the crossing. Reused as the remaining word count of the current palette descriptor. | `00:B1B5`, `00:B1E7`, `00:B21D`, `00:B22B` |
| Direct page zero | +$10 | 2 | Source offset within data bank $05 during a palette block copy. The addressing mode is short indirect indexed by Y. | `00:B206`, `00:B222` |
| Low WRAM | $1FAD | 1 | Stage index. After masking, twice this byte gives the first word offset into the palette directory. | `00:B1EB`, `00:B1EE`, `00:B1F3` |
| Low WRAM | $0300 | 512 | Palette shadow base. A descriptor's destination byte is doubled, then 16 words are written starting there. The loop itself has no check that the final word is inside this region. | `00:B20D`, `00:B214`, `00:B224`, `00:B22D` |
| Low WRAM | $00A1 | 2 | Word incremented once after encountering the terminator of a palette list. | `00:B204`, `00:B236` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F8E0` | `1F FD 01` | encoded | `01:FD1F` | `80:F8DF` | Long operand for selector $15. Its low slot ID survives until the common routine reads it. |
| `80:F8E5` | `1F FD 01` | encoded | `01:FD1F` | `80:F8E4` | Long operand for selector $16. Its low slot ID survives until the common routine reads it. |
| `80:F8EA` | `1F FD 01` | encoded | `01:FD1F` | `80:F8E9` | Long operand for selector $17. Its low slot ID survives until the common routine reads it. |
| `80:F8EF` | `1F FD 01` | encoded | `01:FD1F` | `80:F8EE` | Long operand for selector $18. Its low slot ID survives until the common routine reads it. |
| `80:F8F4` | `1F FD 01` | encoded | `01:FD1F` | `80:F8F3` | Long operand for selector $19. Its low slot ID survives until the common routine reads it. |
| `80:F8F9` | `1F FD 01` | encoded | `01:FD1F` | `80:F8F8` | Long operand for selector $1A. Its low slot ID survives until the common routine reads it. |
| `80:F903` | `1F FD 01` | encoded | `01:FD1F` | `80:F902` | Long operand for selector $1C. Its low slot ID survives until the common routine reads it. |
| `80:F908` | `1F FD 01` | encoded | `01:FD1F` | `80:F907` | Long operand for selector $1D. Its low slot ID survives until the common routine reads it. |
| `01:FD35` | `39 FD` | `01` | `01:FD39` | `01:FD26` | Offset zero initializes the side and enters observation on this same call. |
| `01:FD37` | `46 FD` | `01` | `01:FD46` | `01:FD26` | Offset two observes the saved side on subsequent calls. |
| `01:FD2A` | `13 D8 00` | encoded | `00:D813` | `01:FD29` | Distance predicate returns byte A and reports outside by setting carry. |
| `01:FD30` | `4B DB 00` | encoded | `00:DB4B` | `01:FD2F` | Release the row and clear local state after leaving the camera margins. |
| `01:FD3E` | `77 FD` | `01` | `01:FD77` | `01:FD3D` | Initial side observation. |
| `01:FD4B` | `4F FD` | `01` | `01:FD4F` | `01:FD48` | Side zero waits for the result to become negative. |
| `01:FD4D` | `64 FD` | `01` | `01:FD64` | `01:FD48` | Side two waits for the result to become nonnegative. |
| `01:FD50` | `77 FD` | `01` | `01:FD77` | `01:FD4F` | Resample the axis while the saved side is nonnegative. |
| `01:FD65` | `77 FD` | `01` | `01:FD77` | `01:FD64` | Resample the axis while the saved side is negative. |
| `01:FD91` | `B5 FD` | `01` | `01:FDB5` | `01:FD60` | Selector $15 writes the upper nibble to $1F18 for object tiles when X moves to the negative side. |
| `01:FDA3` | `BC FD` | `01` | `01:FDBC` | `01:FD73` | Selector $15 writes the lower nibble to $1F18 for object tiles when X reaches or passes the line. |
| `01:FD93` | `CA FD` | `01` | `01:FDCA` | `01:FD60` | Selector $16 writes the upper nibble to $1F19 for background tiles when X moves to the negative side. |
| `01:FDA5` | `D1 FD` | `01` | `01:FDD1` | `01:FD73` | Selector $16 writes the lower nibble to $1F19 for background tiles when X reaches or passes the line. |
| `01:FD95` | `DF FD` | `01` | `01:FDDF` | `01:FD60` | Selector $17 writes the upper nibble to $1F1A for palette when X moves to the negative side. |
| `01:FDA7` | `E6 FD` | `01` | `01:FDE6` | `01:FD73` | Selector $17 writes the lower nibble to $1F1A for palette when X reaches or passes the line. |
| `01:FD97` | `B5 FD` | `01` | `01:FDB5` | `01:FD60` | Selector $18 writes the upper nibble to $1F18 for object tiles when Y moves to the negative side. |
| `01:FDA9` | `BC FD` | `01` | `01:FDBC` | `01:FD73` | Selector $18 writes the lower nibble to $1F18 for object tiles when Y reaches or passes the line. |
| `01:FD99` | `CA FD` | `01` | `01:FDCA` | `01:FD60` | Selector $19 writes the upper nibble to $1F19 for background tiles when Y moves to the negative side. |
| `01:FDAB` | `D1 FD` | `01` | `01:FDD1` | `01:FD73` | Selector $19 writes the lower nibble to $1F19 for background tiles when Y reaches or passes the line. |
| `01:FD9B` | `DF FD` | `01` | `01:FDDF` | `01:FD60` | Selector $1A writes the upper nibble to $1F1A for palette when Y moves to the negative side. |
| `01:FDAD` | `E6 FD` | `01` | `01:FDE6` | `01:FD73` | Selector $1A writes the lower nibble to $1F1A for palette when Y reaches or passes the line. |
| `01:FD9F` | `F4 FD` | `01` | `01:FDF4` | `01:FD60` | Selector $1C writes the upper nibble to $1F1B for debris material when X moves to the negative side. |
| `01:FDB1` | `FB FD` | `01` | `01:FDFB` | `01:FD73` | Selector $1C writes the lower nibble to $1F1B for debris material when X reaches or passes the line. |
| `01:FDA1` | `F4 FD` | `01` | `01:FDF4` | `01:FD60` | Selector $1D writes the upper nibble to $1F1B for debris material when Y moves to the negative side. |
| `01:FDB3` | `FB FD` | `01` | `01:FDFB` | `01:FD73` | Selector $1D writes the lower nibble to $1F1B for debris material when Y reaches or passes the line. |
| `01:FD7F` | `B8 F1` | `06` | `06:F1B8` | `01:FD7E` | Absolute indexed operand uses the gameplay data bank $06. The table has one significant byte per selector. Index 6 is the unused $1B entry. |
| `01:FDB8` | `88 FD` | `01` | `01:FD88` | `01:FDB7` | Upper-nibble extraction for the object tile selector. |
| `01:FDC6` | `18 AD 00` | encoded | `00:AD18` | `01:FDC5` | Shared object tile action after the directional store. |
| `01:FDCD` | `88 FD` | `01` | `01:FD88` | `01:FDCC` | Upper-nibble extraction for the background tile selector. |
| `01:FDDB` | `E1 B0 00` | encoded | `00:B0E1` | `01:FDDA` | Shared background tile action after the directional store. |
| `01:FDE2` | `88 FD` | `01` | `01:FD88` | `01:FDE1` | Upper-nibble extraction for the palette selector. |
| `01:FDF0` | `A8 B1 00` | encoded | `00:B1A8` | `01:FDEF` | Shared palette action after the directional store. |
| `01:FDF7` | `88 FD` | `01` | `01:FD88` | `01:FDF6` | Upper-nibble extraction for the debris material selector. |
| `00:AD19` | `1C AD` | `00` | `00:AD1C` | `00:AD18` | Bank-local object tile wrapper. |
| `00:AD31` | `A0 81` | `00` | `00:81A0` | `00:AD30` | Shared task activation for object tile changes. |
| `00:AD29` | `38 AD` | `00` | `00:AD38` | `00:AD28` | Immediate word passed in A as the task address for object tile work. The task later reads its global selector. |
| `00:B0E2` | `E5 B0` | `00` | `00:B0E5` | `00:B0E1` | Bank-local background tile wrapper. |
| `00:B0FA` | `A0 81` | `00` | `00:81A0` | `00:B0F9` | Shared task activation for background tile changes. |
| `00:B0F2` | `01 B1` | `00` | `00:B101` | `00:B0F1` | Immediate word passed in A as the task address for background tile work. The task later reads its global selector. |
| `00:B1AE` | `B2 B1` | `00` | `00:B1B2` | `00:B1AD` | Ordinary palette entry used by the field crossing. |
| `00:B1F4` | `D1 9D` | `06` | `06:9DD1` | `00:B1F3` | Absolute indexed stage-directory base in data bank $06. Y is an even byte offset. |
| `00:B1FB` | `D1 9D` | `06` | `06:9DD1` | `00:B1FA` | Same indexed base, now using the stage offset plus twice the selected nibble. |
| `00:B1FF` | `D1 9D` | `06` | `06:9DD1` | `00:B1FE` | Indexed list base with successive descriptor offsets separated by three bytes. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:F8DF

Selector $15 compares X at a vertical line and changes object tiles.

```asm
; Source    M   X   Instruction       Interpretation
80:F8DF   8   8   JSL $01FD1F       ; Directory word $80:F862 leads here. 64 placements in decimal stages 0 through 11. Both dispatch passes set byte widths before calling.
80:F8E3   8   8   RTS               ; The long handler restores status and returns here. RTS completes the original indexed JSR.
```

### 80:F8E4

Selector $16 compares X at a vertical line and changes background tiles.

```asm
; Source    M   X   Instruction       Interpretation
80:F8E4   8   8   JSL $01FD1F       ; Directory word $80:F864 leads here. 1 placement in decimal stage 0 only. Both dispatch passes set byte widths before calling. The $29:D49A source at (4672,640) uses $01, selecting 1 forward and 0 backward.
80:F8E8   8   8   RTS               ; The long handler restores status and returns here. RTS completes the original indexed JSR.
```

### 80:F8E9

Selector $17 compares X at a vertical line and changes palette.

```asm
; Source    M   X   Instruction       Interpretation
80:F8E9   8   8   JSL $01FD1F       ; Directory word $80:F866 leads here. 26 placements in decimal stages 0 through 5, 7, 10 and 11. Both dispatch passes set byte widths before calling.
80:F8ED   8   8   RTS               ; The long handler restores status and returns here. RTS completes the original indexed JSR.
```

### 80:F8EE

Selector $18 compares Y at a horizontal line and changes object tiles.

```asm
; Source    M   X   Instruction       Interpretation
80:F8EE   8   8   JSL $01FD1F       ; Directory word $80:F868 leads here. 38 placements in decimal stages 0 through 11. Both dispatch passes set byte widths before calling.
80:F8F2   8   8   RTS               ; The long handler restores status and returns here. RTS completes the original indexed JSR.
```

### 80:F8F3

Selector $19 compares Y at a horizontal line and changes background tiles.

```asm
; Source    M   X   Instruction       Interpretation
80:F8F3   8   8   JSL $01FD1F       ; Directory word $80:F86A leads here. 1 placement in decimal stage 0 only. Both dispatch passes set byte widths before calling. The $29:D591 source at (6528,384) uses $21, selecting 1 forward and 2 backward.
80:F8F7   8   8   RTS               ; The long handler restores status and returns here. RTS completes the original indexed JSR.
```

### 80:F8F8

Selector $1A compares Y at a horizontal line and changes palette.

```asm
; Source    M   X   Instruction       Interpretation
80:F8F8   8   8   JSL $01FD1F       ; Directory word $80:F86C leads here. 32 placements in decimal stages 0, 2 through 5, 7 through 9 and 11. Both dispatch passes set byte widths before calling.
80:F8FC   8   8   RTS               ; The long handler restores status and returns here. RTS completes the original indexed JSR.
```

### 80:F902

Selector $1C compares X at a vertical line and changes debris material.

```asm
; Source    M   X   Instruction       Interpretation
80:F902   8   8   JSL $01FD1F       ; Directory word $80:F870 leads here. 5 placements in decimal stages 0, 3 and 7. Both dispatch passes set byte widths before calling.
80:F906   8   8   RTS               ; The long handler restores status and returns here. RTS completes the original indexed JSR.
```

### 80:F907

Selector $1D compares Y at a horizontal line and changes debris material.

```asm
; Source    M   X   Instruction       Interpretation
80:F907   8   8   JSL $01FD1F       ; Directory word $80:F872 leads here. 1 placement in decimal stage 6 only. Both dispatch passes set byte widths before calling. The $29:EC24 source at (4230,944) uses $64, selecting 4 forward and 6 backward.
80:F90B   8   8   RTS               ; The long handler restores status and returns here. RTS completes the original indexed JSR.
```

### 01:FD1F

Save the dispatcher flags and select a local phase from the event slot.

```asm
; Source    M   X   Instruction       Interpretation
01:FD1F   8   8   PHP               ; The type 2 dispatcher has D at the slot base and byte registers.
01:FD20   8   8   REP #$20          ; Use word A for the coordinate comparison and indexed action selection.
01:FD22  16   8   SEP #$10          ; Keep X and Y at eight bits so TAX discards the packed high byte.
01:FD24  16   8   LDX $01           ; Read phase byte +$01 as a byte offset, with known values 0 and 2.
01:FD26  16   8   JSR ($FD35,X)     ; Index the two words at $01:FD35. The called phase returns with byte A on a change or word A without a change.
```

### 01:FD29

Test distance after the selected phase returns.

```asm
; Source    M   X   Instruction       Interpretation
01:FD29  16   8   JSL $00D813       ; Shown on the no-change path with word A. The changed path arrives with byte A. JSL has the same length and the helper immediately normalizes A to a word.
```

### 01:FD2D

Retain or rearm the controller.

```asm
; Source    M   X   Instruction       Interpretation
01:FD2D   8   8   BCC $01:FD33      ; Carry clear skips retirement but still restores the saved flags.
01:FD2F   8   8   JSL $00DB4B       ; Carry set runs the common linked-row release and slot clearing helper. It returns with word indexes.
```

### 01:FD33

Restore the flags saved at entry.

```asm
; Source    M   X   Instruction       Interpretation
01:FD33   8  16   PLP               ; On retirement X is 16-bit. On a retained call it remains 8-bit. This PLP restores both widths for either path.
```

### 01:FD34

Return to the local veneer.

```asm
; Source    M   X   Instruction       Interpretation
01:FD34   8   8   RTL               ; RTL returns to the final RTS of the selected veneer with byte registers.
```

### 01:FD39

Establish a baseline and immediately run the saved-side handler.

```asm
; Source    M   X   Instruction       Interpretation
01:FD39  16   8   LDX #$02
01:FD3B  16   8   STX $01           ; Store phase 2 as one byte, leaving the side latch intact.
01:FD3D  16   8   JSR $FD77         ; Set N from the player coordinate minus the event coordinate.
01:FD40  16   8   BPL $01:FD46      ; A nonnegative difference leaves +$02 untouched, relying on zero for a fresh slot.
01:FD42  16   8   LDX #$02
01:FD44  16   8   STX $02           ; A negative difference seeds +$02 with 2. STX is a byte store here.
01:FD46  16   8   LDX $02           ; Reload the side on initialization or on every phase-2 update.
01:FD48  16   8   JMP ($FD4B,X)     ; Dispatch by byte offset 0 or 2. The extra comparison on entry sees the same coordinates and normally produces no change.
```

### 01:FD4F

Detect a backward crossing from nonnegative to negative.

```asm
; Source    M   X   Instruction       Interpretation
01:FD4F  16   8   JSR $FD77         ; Sample the same player and event axis again.
01:FD52  16   8   BPL $01:FD63      ; Remain on side zero when N is clear. Equality here does not fire.
01:FD54  16   8   LDX #$02
01:FD56  16   8   STX $02           ; Store side two before applying any change.
01:FD58  16   8   LDA $0A           ; The word contains the ID in the low byte and its parameter in the high byte.
01:FD5A  16   8   SEC
01:FD5B  16   8   SBC #$0015        ; Subtract the first shared selector $15.
01:FD5E  16   8   ASL A
01:FD5F  16   8   TAX               ; After doubling, X retains only the byte offset 2*(ID-$15).
01:FD60  16   8   JSR ($FD91,X)     ; Select the high-nibble action. The $1B hole at offset $0C is zero. Its own veneer uses another handler.
```

### 01:FD63

Return from side zero.

```asm
; Source    M   X   Instruction       Interpretation
01:FD63   8   8   RTS               ; Shown after a change with byte A. The unchanged branch keeps word A, which also works for RTS.
```

### 01:FD64

Detect a forward crossing from negative to nonnegative.

```asm
; Source    M   X   Instruction       Interpretation
01:FD64  16   8   JSR $FD77         ; Sample the selected axis while the saved side is two.
01:FD67  16   8   BMI $01:FD76      ; A negative result stays on this side. Zero proceeds to the forward action.
01:FD69  16   8   STZ $02           ; Word STZ clears both the side at +$02 and the adjacent byte +$03.
01:FD6B  16   8   LDA $0A           ; Load the ID and parameter together.
01:FD6D  16   8   SEC
01:FD6E  16   8   SBC #$0015        ; Subtract $15 to obtain the group-relative index.
01:FD71  16   8   ASL A
01:FD72  16   8   TAX               ; Only the low byte of twice the index reaches X.
01:FD73  16   8   JSR ($FDA3,X)     ; Read the low-nibble action pointer. Offset $0C for ID $1B is not a valid target here.
```

### 01:FD76

Return from side two.

```asm
; Source    M   X   Instruction       Interpretation
01:FD76   8   8   RTS               ; When unchanged A is still a word. The changed path shown here has byte A.
```

### 01:FD77

Select a byte offset and compare one pair of integer coordinate words.

```asm
; Source    M   X   Instruction       Interpretation
01:FD77  16   8   LDA $0A           ; Load slot +$0A and its adjacent parameter under M16.
01:FD79  16   8   SEC
01:FD7A  16   8   SBC #$0015        ; Subtract $0015 after SEC.
01:FD7D  16   8   TAX               ; Truncate to byte X. The parameter cannot alter the axis.
01:FD7E  16   8   LDA $F1B8,X       ; Read a word starting at DB:$F1B8+index. With DB=$06, offsets are 5 for X and 8 for Y on the eight mapped selectors.
01:FD81  16   8   TAX               ; Truncate again to X8. Adjacent bytes read by LDA do not contribute to the offset.
01:FD82  16   8   LDA $09D8,X       ; Read player X at $09DD or Y at $09E0, both word values.
01:FD85  16   8   CMP $00,X         ; Compare against D+5 or D+8. Callers use bit 15 of the wrapped difference, not unsigned carry. No perpendicular coordinate is tested.
01:FD87  16   8   RTS               ; RTS preserves the comparison flags.
```

### 01:FD88

Extract the backward value.

```asm
; Source    M   X   Instruction       Interpretation
01:FD88   8   8   LDA $0B           ; The action entries narrow A before this byte read.
01:FD8A   8   8   AND #$F0          ; Retain bits 7 through 4 of the parameter.
01:FD8C   8   8   LSR A
01:FD8D   8   8   LSR A
01:FD8E   8   8   LSR A
01:FD8F   8   8   LSR A             ; The fourth shift leaves an unsigned selector from 0 to 15.
01:FD90   8   8   RTS
```

### 01:FDB5

Backward object tile selection.

```asm
; Source    M   X   Instruction       Interpretation
01:FDB5  16   8   SEP #$30          ; Narrow A before extracting the upper nibble.
01:FDB7   8   8   JSR $FD88         ; Select bits 7 through 4 of slot +$0B.
01:FDBA   8   8   BRA $01:FDC2      ; Join the common object tile store at $01:FDC2.
```

### 01:FDBC

Forward object tile selection and common store.

```asm
; Source    M   X   Instruction       Interpretation
01:FDBC  16   8   SEP #$30          ; Narrow A before the parameter read.
01:FDBE   8   8   LDA $0B           ; Read the event parameter byte.
01:FDC0   8   8   AND #$0F          ; Retain bits 3 through 0.
01:FDC2   8   8   STA $1F18         ; Replace $1F18 with the selected nibble for either direction. The wrapper installs a task at direct-page offset $40.
01:FDC5   8   8   JSL $00AD18       ; Call the object tile wrapper on every crossing, even if the selected nibble equals the previous global value.
01:FDC9   8   8   RTS
```

### 01:FDCA

Backward background tile selection.

```asm
; Source    M   X   Instruction       Interpretation
01:FDCA  16   8   SEP #$30          ; Narrow A before extracting the upper nibble.
01:FDCC   8   8   JSR $FD88         ; Select bits 7 through 4 of slot +$0B.
01:FDCF   8   8   BRA $01:FDD7      ; Join the common background tile store at $01:FDD7.
```

### 01:FDD1

Forward background tile selection and common store.

```asm
; Source    M   X   Instruction       Interpretation
01:FDD1  16   8   SEP #$30          ; Narrow A before the parameter read.
01:FDD3   8   8   LDA $0B           ; Read the event parameter byte.
01:FDD5   8   8   AND #$0F          ; Retain bits 3 through 0.
01:FDD7   8   8   STA $1F19         ; Replace $1F19 with the selected nibble for either direction. The wrapper installs a task at direct-page offset $50.
01:FDDA   8   8   JSL $00B0E1       ; Call the background tile wrapper on every crossing, even if the selected nibble equals the previous global value.
01:FDDE   8   8   RTS
```

### 01:FDDF

Backward palette selection.

```asm
; Source    M   X   Instruction       Interpretation
01:FDDF  16   8   SEP #$30          ; Narrow A before extracting the upper nibble.
01:FDE1   8   8   JSR $FD88         ; Select bits 7 through 4 of slot +$0B.
01:FDE4   8   8   BRA $01:FDEC      ; Join the common palette store at $01:FDEC.
```

### 01:FDE6

Forward palette selection and common store.

```asm
; Source    M   X   Instruction       Interpretation
01:FDE6  16   8   SEP #$30          ; Narrow A before the parameter read.
01:FDE8   8   8   LDA $0B           ; Read the event parameter byte.
01:FDEA   8   8   AND #$0F          ; Retain bits 3 through 0.
01:FDEC   8   8   STA $1F1A         ; Replace $1F1A with the selected nibble for either direction. The wrapper processes palette records before returning.
01:FDEF   8   8   JSL $00B1A8       ; Call the palette wrapper on every crossing, even if the selected nibble equals the previous global value.
01:FDF3   8   8   RTS
```

### 01:FDF4

Backward debris material selection.

```asm
; Source    M   X   Instruction       Interpretation
01:FDF4  16   8   SEP #$30          ; Narrow A before extracting the upper nibble.
01:FDF6   8   8   JSR $FD88         ; Select bits 7 through 4 of slot +$0B.
01:FDF9   8   8   BRA $01:FE01      ; Join the common debris material store at $01:FE01.
```

### 01:FDFB

Forward debris material selection and common store.

```asm
; Source    M   X   Instruction       Interpretation
01:FDFB  16   8   SEP #$30          ; Narrow A before the parameter read.
01:FDFD   8   8   LDA $0B           ; Read the event parameter byte.
01:FDFF   8   8   AND #$0F          ; Retain bits 3 through 0.
01:FE01   8   8   STA $1F1B         ; Replace $1F1B with the selected nibble for either direction. There is no loader call on this branch.
01:FE04   8   8   RTS
```

### 00:AD18

Long entry for the object tile request.

```asm
; Source    M   X   Instruction       Interpretation
00:AD18   8   8   JSR $AD1C         ; Call the bank-local wrapper at $00:AD1C and return long.
00:AD1B   8   8   RTL
```

### 00:AD1C

Install the object tile task with D zero, preserving the source slot and register widths.

```asm
; Source    M   X   Instruction       Interpretation
00:AD1C   8   8   PHX               ; Save both byte indexes before changing registers.
00:AD1D   8   8   PHY
00:AD1E   8   8   PHP               ; Preserve the action's byte register widths.
00:AD1F   8   8   PHD               ; Save the direct page that refers to the event.
00:AD20   8   8   REP #$20          ; Use a word for the task address.
00:AD22  16   8   SEP #$10          ; Keep the task offset byte-sized.
00:AD24  16   8   LDA #$0000
00:AD27  16   8   TCD               ; Use zero-based task storage instead of the event slot.
00:AD28  16   8   LDA #$AD38        ; Load the task's bank-local entry word $AD38.
00:AD2B  16   8   LDX #$10          ; X=$10 selects the task area starting at $0040.
00:AD2D  16   8   STX $0040         ; Write the byte index to $0040 before the helper replaces the control word.
00:AD30  16   8   JSR $81A0         ; Store the target and activate its task slot.
00:AD33  16   8   PLD               ; Restore the source event's direct page.
00:AD34  16   8   PLP               ; Restore caller register widths for the saved byte indexes.
```

### 00:AD35

Return from the object tile wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:AD35   8   8   PLY               ; Restore Y and then X after PLP has reinstated byte indexes.
00:AD36   8   8   PLX
00:AD37   8   8   RTS
```

### 00:B0E1

Long entry for the background tile request.

```asm
; Source    M   X   Instruction       Interpretation
00:B0E1   8   8   JSR $B0E5         ; Call the bank-local wrapper at $00:B0E5 and return long.
00:B0E4   8   8   RTL
```

### 00:B0E5

Install the background tile task with D zero, preserving the source slot and register widths.

```asm
; Source    M   X   Instruction       Interpretation
00:B0E5   8   8   PHX               ; Save both byte indexes before changing registers.
00:B0E6   8   8   PHY
00:B0E7   8   8   PHP               ; Preserve the action's byte register widths.
00:B0E8   8   8   PHD               ; Save the direct page that refers to the event.
00:B0E9   8   8   REP #$20          ; Use a word for the task address.
00:B0EB  16   8   SEP #$10          ; Keep the task offset byte-sized.
00:B0ED  16   8   LDA #$0000
00:B0F0  16   8   TCD               ; Use zero-based task storage instead of the event slot.
00:B0F1  16   8   LDA #$B101        ; Load the task's bank-local entry word $B101.
00:B0F4  16   8   LDX #$20          ; X=$20 selects the task area starting at $0050.
00:B0F6  16   8   STX $0050         ; Write the byte index to $0050 before the helper replaces the control word.
00:B0F9  16   8   JSR $81A0         ; Store the target and activate its task slot.
00:B0FC  16   8   PLD               ; Restore the source event's direct page.
00:B0FD  16   8   PLP               ; Restore caller register widths for the saved byte indexes.
```

### 00:B0FE

Return from the background tile wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:B0FE   8   8   PLY               ; Restore Y and then X after PLP has reinstated byte indexes.
00:B0FF   8   8   PLX
00:B100   8   8   RTS
```

### 00:81A0

Shared task registration. X selects a fixed control area.

```asm
; Source    M   X   Instruction       Interpretation
00:81A0  16   8   PHP               ; Save register widths and flags.
00:81A1  16   8   REP #$20
00:81A3  16   8   STA $32,X         ; Store the incoming code word at $32+X, here $42 or $52.
00:81A5  16   8   LDA #$0101
00:81A8  16   8   STA $30,X         ; Write $0101 at $30+X, here $40 or $50. Two same-kind calls address the same pair of words.
00:81AA  16   8   PLP               ; Restore entry status, leaving the task registration in low memory.
```

### 00:81AB

Return after restoring the wrapper's flags.

```asm
; Source    M   X   Instruction       Interpretation
00:81AB  16   8   RTS               ; Both wrappers enter this helper with word A and byte indexes.
```

### 00:AD38

Installed object task reads the current object selector when run.

```asm
; Source    M   X   Instruction       Interpretation
00:AD38   8   8   REP #$30          ; The scheduler at $00:8145 starts this task with byte registers by jumping through the word at $0042. Set both widths to 16.
00:AD3A  16  16   LDA #$0000
00:AD3D  16  16   TCD               ; Set D to zero.
00:AD3E  16  16   PEA $062A
00:AD41  16  16   PLB               ; Select data bank $2A using the low byte pushed by PEA. The high byte $06 remains on the stack.
00:AD42  16  16   STZ $F9           ; Clear temporary word $F9.
00:AD44  16  16   STZ $48           ; Clear temporary word $48.
00:AD46  16  16   STZ $49           ; Clear the overlapping word at $49.
00:AD48  16  16   LDA $1F18         ; Read the global selector as a word.
00:AD4B  16  16   AND #$00FF        ; Keep its low byte before multiplying by two.
00:AD4E  16  16   ASL A
00:AD4F  16  16   STA $00           ; Store the table displacement. The task does not read the originating slot parameter here.
```

### 00:B101

Installed background task reads the global selector when run.

```asm
; Source    M   X   Instruction       Interpretation
00:B101   8   8   REP #$30          ; The scheduler at $00:8145 starts this task with byte registers by jumping through the word at $0052. Set both widths to 16.
00:B103  16  16   LDA #$0000
00:B106  16  16   TCD               ; Set D to zero.
00:B107  16  16   LDA $1F19         ; Read the selector from the global word at $1F19.
00:B10A  16  16   AND #$00FF        ; Keep only its low byte.
00:B10D  16  16   ASL A
00:B10E  16  16   STA $00           ; Store twice the selector as the byte displacement for a word lookup.
```

### 00:B1A8

Run the palette action with a temporary zero direct page.

```asm
; Source    M   X   Instruction       Interpretation
00:B1A8   8   8   PHD               ; Save the slot base.
00:B1A9   8   8   PEA $0000
00:B1AC   8   8   PLD               ; Switch to D zero for the synchronous worker.
00:B1AD   8   8   JSR $B1B2         ; Call the entry which skips the alternate stage-dependent adjustment.
00:B1B0   8   8   PLD               ; Recover the event direct page before returning.
00:B1B1   8   8   RTL
```

### 00:B1B2

Select the unadjusted palette lookup for this crossing.

```asm
; Source    M   X   Instruction       Interpretation
00:B1B2   8   8   PHP               ; Preserve the byte-mode action flags.
00:B1B3   8   8   REP #$30          ; Use word registers for offsets and copy length.
00:B1B5  16  16   STZ $02           ; Initialize the optional table displacement to zero.
00:B1B7  16  16   BRA $00:B1DF      ; Branch directly to selector lookup at $B1DF, bypassing the intervening conditional path.
```

### 00:B1DF

Resolve the stage selector and copy each listed block into the palette shadow.

```asm
; Source    M   X   Instruction       Interpretation
00:B1DF  16  16   LDA $1F1A         ; Read the current palette selector.
00:B1E2  16  16   AND #$00FF        ; Retain only the selector's low byte.
00:B1E5  16  16   ASL A
00:B1E6  16  16   CLC
00:B1E7  16  16   ADC $02           ; Add the zero adjustment to twice the selector.
00:B1E9  16  16   STA $00           ; Save the selector byte displacement.
00:B1EB  16  16   LDA $1FAD         ; Read the stage index and keep its low byte.
00:B1EE  16  16   AND #$00FF
00:B1F1  16  16   ASL A
00:B1F2  16  16   TAY
00:B1F3  16  16   LDA $9DD1,Y       ; Load a word offset at DB:$9DD1+2*stage, assuming gameplay DB=$06.
00:B1F6  16  16   CLC
00:B1F7  16  16   ADC $00           ; Add the selector displacement.
00:B1F9  16  16   TAY
00:B1FA  16  16   LDA $9DD1,Y       ; Read the selected list's byte offset relative to the same base.
00:B1FD  16  16   TAY
00:B1FE  16  16   LDA $9DD1,Y       ; Fetch the source word of the current three-byte descriptor.
00:B201  16  16   CMP #$FFFF
00:B204  16  16   BEQ $00:B236      ; The $FFFF terminator skips the copy and signals a palette update.
00:B206  16  16   STA $10           ; Save the 16-bit source offset at D+$10.
00:B208  16  16   LDA #$0005
00:B20B  16  16   STA $12           ; Set scratch word $12 to 5. The ensuing indirect read itself uses DB, not a long indirect operand.
00:B20D  16  16   LDA $9DD3,Y       ; Fetch the destination byte with a word read, then discard its neighboring high byte.
00:B210  16  16   AND #$00FF
00:B213  16  16   ASL A
00:B214  16  16   TAX               ; X is twice the destination index, a byte offset into the WRAM palette shadow.
00:B215  16  16   PEA $0605
00:B218  16  16   PLB               ; Load DB=$05 from the low byte of the pushed word. Its high byte $06 will restore the list bank.
00:B219  16  16   PHY               ; Save the current descriptor offset.
00:B21A  16  16   LDA #$0010
00:B21D  16  16   STA $02           ; Set a 16-word loop count.
00:B21F  16  16   LDY #$0000
00:B222  16  16   LDA ($10),Y       ; Read one word from the indirect source at DB=$05.
00:B224  16  16   STA $0300,X       ; Copy it to the low-memory mirror at $0300+X.
00:B227  16  16   INX
00:B228  16  16   INX
00:B229  16  16   INY
00:B22A  16  16   INY
00:B22B  16  16   DEC $02           ; Decrement the remaining word count after advancing both indexes by two bytes.
00:B22D  16  16   BNE $00:B222      ; Repeat until all 32 bytes have been copied.
00:B22F  16  16   PLY               ; Recover the descriptor offset, then add three.
00:B230  16  16   INY
00:B231  16  16   INY
00:B232  16  16   INY
00:B233  16  16   PLB               ; Restore DB=$06 using the high byte previously pushed.
00:B234  16  16   BRA $00:B1FE      ; Continue with the next descriptor.
```

### 00:B236

Publish the palette update.

```asm
; Source    M   X   Instruction       Interpretation
00:B236  16  16   INC $00A1         ; Increment the word at $00A1 once at list end, including for an empty list.
00:B239  16  16   PLP               ; Restore the caller's flags, including byte registers.
```

### 00:B23A

Return to the palette wrapper.

```asm
; Source    M   X   Instruction       Interpretation
00:B23A   8   8   RTS               ; The caller will restore the event's direct page.
```

### 00:D813

Derive the carry flag from the event's camera-relative integer coordinates.

```asm
; Source    M   X   Instruction       Interpretation
00:D813  16   8   REP #$20          ; Accept either incoming A width. Normalize to a word for both unsigned comparisons.
00:D815  16   8   SEC
00:D816  16   8   LDA $05           ; Load the slot X coordinate.
00:D818  16   8   SBC $1E5D         ; Subtract camera left with SEC.
00:D81B  16   8   CLC
00:D81C  16   8   ADC #$0040        ; Add 64 after clearing carry, retaining the low 16 bits.
00:D81F  16   8   CMP #$0180
00:D822  16   8   BCS $00:D831      ; Carry set if the biased X is at least 384. Skip Y and preserve the outside result.
00:D824  16   8   SEC
00:D825  16   8   LDA $08           ; Read slot Y only after the X test passes.
00:D827  16   8   SBC $1E60         ; Subtract camera top.
00:D82A  16   8   CLC
00:D82B  16   8   ADC #$0040        ; Bias by 64 in word arithmetic.
00:D82E  16   8   CMP #$0160        ; Carry set if biased Y is at least 352. Normal deltas from -64 through 287 pass.
00:D831  16   8   SEP #$20          ; Narrow A without changing carry. The caller retires the slot when carry is set.
00:D833   8   8   RTL
```

### 00:DB4B

Rearm the linked event if present and free its 16-byte slot.

```asm
; Source    M   X   Instruction       Interpretation
00:DB4B   8   8   SEP #$20          ; Use byte A before clearing the placement status.
00:DB4D   8   8   REP #$10          ; Widen X to fetch the full row offset.
00:DB4F   8  16   LDX $0C           ; Load the optional link at slot +$0C.
00:DB51   8  16   BEQ $00:DB5C      ; A null link bypasses only the WRAM placement write.
00:DB53   8  16   PHB               ; Save the data bank before addressing the linked row.
00:DB54   8  16   LDA #$7E
00:DB56   8  16   PHA
00:DB57   8  16   PLB               ; Select WRAM bank $7E.
00:DB58   8  16   STZ $0000,X       ; Zero only the first byte of the five-byte row, preserving Y and the source link.
00:DB5B   8  16   PLB               ; Restore the previous bank.
00:DB5C   8  16   REP #$20          ; Switch to word writes against the current direct page.
00:DB5E  16  16   STZ $00           ; Clear active byte and phase together. The slot allocator tests this word.
00:DB60  16  16   STZ $02           ; Clear the side latch and adjacent byte for the next use.
00:DB62  16  16   STZ $0E           ; Clear the trailing word. The coordinates, ID, parameter and link are not erased here.
00:DB64  16  16   SEP #$20          ; Return byte A with word indexes. $01:FD33 restores the dispatcher's original status.
00:DB66   8  16   RTL
```

## Sources

- `docs/levels/native-event-handlers-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `docs/levels/native-spatial-triggers.md`
- `docs/parity/native-code/x2/x2-proximity.md`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/Entities/Triggers/ChangeDynamicPropertyTrigger.cs`
- `XSharp/Engine/Entities/Triggers/SplitterTrigger.cs`
- `XSharp/Engine/Entities/Triggers/PlayerCrossingTrigger.cs`
- `tools/levels/hooks/x2_debris.py`
- `XSharp/Engine/Entities/Logical/DebrisMaterial.cs`
- `XSharp/Engine/Entities/Entity.cs`
- `XSharp/Engine/Levels/CameraEventScanner.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/00.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/01.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/02.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/03.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/04.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/05.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/06.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/07.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/08.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/09.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/10.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/11.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X2/12.xlevel`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`

## Open questions

- All 13 packaged native streams matched their recorded digests and the parsed ROM placements. All 168 corresponding entity rows matched in order, position, direction and nibble values. This check does not establish actual admission, execution or rendering in a running stage.
- XSharp SplitterTrigger.SideOf uses ordered pixel comparison. The native branch reads the sign of a wrapped 16-bit difference. These agree near the line. Extremely separated coordinates could differ, but such an active placement was not demonstrated.
- XSharp ChangeDynamicPropertyTrigger and PlayerCrossingTrigger observe a side before retiring against the engine live area. Entity.IsInLiveArea uses Camera.LiveBoundingBox. Custom view sizes can therefore differ from the ROM's fixed bounds. The optional slot limit described in native-spatial-triggers.md affects whether a full pool can prevent activation.
- The object and background changes use fixed task records in the ROM. The host assigns properties and the debris hook sends SetMaterial through an output. The host's material receiver also checks Enabled. Registration timing, successive same-kind crossings before a task runs and frame-visible effects were not verified.
- Normal camera admission and the two dispatch predicates are distinct from this handler. The initial nonnegative branch relies on a cleared side byte, which this retirement helper supplies. No claim is made about a manually populated slot containing a stale side or about the restricted scan reaching one of these rows.
- The axis and palette lookups assume normal DB=$06, set at $00:8038. No asset data was extracted. The palette path is limited to CPU-side control flow. Deferred object and background task internals beyond their selector reads are outside this review.
