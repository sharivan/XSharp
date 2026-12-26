# X1 — Conveyor floor correction and horizontal collision recheck

X1 USA v1.0. The floor dispatcher at $84:9600 uses byte A and 16-bit indexes, as established by the $9242 probe setup, the byte mask at $95D7 and the word index at $95FE. Entries $37 and $38 snap integer Y, then subtract or add 128 subpixels to the 24-bit X coordinate. Base entries $39 and $3A can reach the same paths from an edge probe using bit 6 of the original material. The recheck compares updated integer X with the previous integer X. XSharpShared X1EnemyTerrain.Flow and Horizontal model this distinction. I checked all 24 retained flat-belt floor trials against the signed half-step, contact, airborne state and subsequent side sample count and X positions. Trial 57 moves from 408 to 408.5 without a side sample. Trial 1081 moves from 384.25 to 384.75 on a rightward belt yet samples the left side at X=366 because previous X was 385. The side samples use the signed center at +5 and +6, half extents at +7 and +8, and the inset at +9. For each observed profile, the first sample uses center Y. A miss permits center Y minus half height plus inset, then the symmetric point. Horizontal displacement zero skips the sequence. A displacement of +256 still checks the right side and +128 checks the left. The difference is tested as a word for zero and as a low byte for direction. Facing bit six independently reflects center X.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Terrain entity slot | +$04 | 3 | Little-endian X in units of 1/256 pixel. Byte +$04 is the fraction and +$05..06 the integer. Carry crosses the low word into +$06. Side correction writes only the integer. | `84:9918`, `84:991A`, `84:991E`, `84:9922`, `84:92AE`, `84:93F4`, `84:93FA` |
| Terrain entity slot | +$08 | 2 | Integer Y in pixels. Both the base lookup and flat correction preserve the separate fraction at +$07. | `84:9822`, `84:982A`, `84:9853`, `84:985B`, `84:96C5`, `84:96CA` |
| Terrain entity slot | +$11 | 1 | Bit 6 mirrors the collider horizontal center offset before adding the signed half-width. | `84:92BE` |
| Terrain entity slot | +$20 | 2 | Little-endian offset of the collider descriptor for absolute,Y reads. The caller supplies the data bank. | `84:92B9`, `84:92DF`, `84:92F3` |
| Terrain entity slot | +$22 | 2 | Previous integer X in pixels. The comparison includes any earlier movement in this update. | `84:92B1`, `84:9406` |
| Terrain entity slot | +$29 | 1 | Signed X sample offset in pixels. Its sign chooses the contact bit and the correction side. | `84:92D3`, `84:9334`, `84:93E6` |
| Terrain entity slot | +$2A | 1 | Signed Y sample offset in pixels, overwritten in probe order. | `84:92D8`, `84:92EC`, `84:9300` |
| Terrain entity slot | +$2B | 1 | Contact byte. The side mask is $01 for a nonnegative X probe and $02 for a negative one. Other bits survive these updates. | `84:933F`, `84:9341`, `84:934D`, `84:9359` |
| Terrain entity slot | +$2D | 1 | Raw material from the most recent side sample, including high flag bits. A zero displacement skips this write. | `84:9320` |
| Terrain entity slot | +$2E | 1 | Below material replaced by the second sample during base handling. This can differ from the byte that selected the belt. | `84:9835` |
| Terrain entity slot | +$2F | 1 | Airborne byte cleared by the common flat snap. | `84:96CE` |
| Collider in current data bank via slot +$20 | +$05 | 1 | Signed horizontal center in pixels, negated modulo 256 when mirrored. | `84:92BB` |
| Collider in current data bank via slot +$20 | +$06 | 1 | Vertical center in pixels, reused as the basis of both inset probes. | `84:92D5`, `84:92E1`, `84:92F5` |
| Collider in current data bank via slot +$20 | +$07 | 1 | Half-width in pixels, added or subtracted according to the low displacement byte. | `84:92CA`, `84:92D0` |
| Collider in current data bank via slot +$20 | +$08 | 1 | Half-height in pixels. | `84:92E5`, `84:92F9` |
| Collider in current data bank via slot +$20 | +$09 | 1 | Vertical inset in pixels. The retained Amenhopper descriptor uses 12 with half-height 10, placing the second probe two pixels below the center and the last two above it. | `84:92E9`, `84:92FD` |
| Terrain direct-page scratch | +$00 | 2 | Scratch word reused for reach, one-based local Y and the signed integer displacement. The side branch uses the whole subtraction for zero and its low byte for direction. | `84:981A`, `84:96B9`, `84:92B3`, `84:92C5` |
| Terrain direct-page scratch | +$08 | 1 | Floor probe reach in pixels in bits 0 through 6. Bit 7 identifies a center probe. | `84:9816`, `84:9843`, `84:96BF` |
| Terrain direct-page scratch | +$0C | 1 | One-based horizontal sample coordinate in the tile, from 1 through 16. | `84:93E4`, `84:93EC` |
| Terrain direct-page scratch | +$0E | 1 | One-based local Y for an ordinary sample. The nested center path can supply a sentinel instead. | `84:96B7` |
| Terrain direct-page scratch | +$10 | 4 | Two saved integer words, X then Y, available for conditional restoration after side material handling. | `84:931A`, `84:931E`, `84:930C`, `84:9310` |
| Terrain direct-page scratch | +$14 | 1 | Nonzero requests restoration of the saved integer words. Its producer is outside these blocks. | `84:9308` |
| Terrain direct-page scratch | +$18 | 2 | The low byte first holds the current raw floor material. The conveyor replaces this word with $0000 or $FFFF and uses its low byte for sign extension. | `84:982E`, `84:9837`, `84:9904`, `84:9912`, `84:9914`, `84:9920` |
| Terrain direct-page scratch | +$1A | 1 | Original raw slope-base material retained across resampling. Bit 6 enables edge carry and the low six bits pick its sign. | `84:9830`, `84:985F`, `84:9863` |
| Terrain direct-page scratch | +$28 | 2 | Even byte offset into the floor table, (resampled material & $3F) times two. | `84:9841` |
| Terrain direct-page scratch | +$2C | 2 | Saved entity index, allowing the handler table to use X as a byte offset. | `84:9820`, `84:96B5`, `84:9916`, `84:9322`, `84:9330`, `84:93DD` |
| Absolute data-bank addresses | $1F1C | 2 | Context word for the $11 side handler. A nonzero value enables the additional flag update. | `84:941E` |
| Absolute data-bank addresses | $0C26 | 1 | Bit 3 is set on the nonzero-context $11 side path. | `84:9425` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `84:9833` | `B3 90` | `84` | `84:90B3` | `84:9832` | Near call to the material sampler after moving up one tile. |
| `84:986C` | `FA 98` | `84` | `84:98FA` | `84:986B` | Program-bank jump from the flagged $3A edge to the positive conveyor. |
| `84:986F` | `08 99` | `84` | `84:9908` | `84:986E` | Program-bank jump from the flagged $39 edge to the negative conveyor. |
| `84:9872` | `B5 96` | `84` | `84:96B5` | `84:9871` | Unflagged edge jumps directly to the common floor snap. |
| `84:98FB` | `B5 96` | `84` | `84:96B5` | `84:98FA` | Rightward conveyor calls the shared snap. |
| `84:9909` | `B5 96` | `84` | `84:96B5` | `84:9908` | Leftward conveyor calls the same snap. |
| `84:9925` | `AC 92` | `84` | `84:92AC` | `84:9924` | Recheck the leading side after both directions of carry. |
| `84:92DB` | `15 93` | `84` | `84:9315` | `84:92DA` | Center-height side probe. |
| `84:92EF` | `15 93` | `84` | `84:9315` | `84:92EE` | Second probe after a zero result, at center Y minus half-height plus inset. |
| `84:9303` | `15 93` | `84` | `84:9315` | `84:9302` | Third probe after two zero results, at center Y plus half-height minus inset. |
| `84:9316` | `B3 90` | `84` | `84:90B3` | `84:9315` | Read raw material and one-based tile coordinates. |
| `84:9344` | `08 93` | `84` | `84:9308` | `84:9343` | Optional restoration on the nonzero paths. |
| `84:9350` | `08 93` | `84` | `84:9308` | `84:934F` | Optional restoration on the zero path. |
| `84:937F` | `FF 93` | `84` | `84:93FF` | `84:932C` | Side table entry $11 at $935D plus twice $11. This handler clears contact while stopping further probes. |
| `84:93CB` | `DD 93` | `84` | `84:93DD` | `84:932C` | Side table entry $37 at $935D plus twice $37. A leftward conveyor is solid from the side. |
| `84:93CD` | `DD 93` | `84` | `84:93DD` | `84:932C` | Side table entry $38 shares the solid handler. Its floor direction has no effect on this choice. |
| `84:93CF` | `DD 93` | `84` | `84:93DD` | `84:932C` | Side table entry $39 for one of the base materials. |
| `84:93D1` | `DD 93` | `84` | `84:93DD` | `84:932C` | Side table entry $3A for the other base material. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `86:C0C1` | `0340C1` | `84:92BB`, `84:92D5`, `84:92CA`, `84:92E5`, `84:92E9` | 1 | 5 | 1 + 1 + 1 + 1 + 1 | 5 | Operand `86:0005`, first byte index 49340. RT-55J claw. x1-pool-f3cf-0d loads $C0BC at $81:AECA and stores it at $81:AECD. Center (0, 0), half extents (8, 12), inset 5. |
| `86:C706` | `034706` | `84:92BB`, `84:92D5`, `84:92D0`, `84:92E5`, `84:92E9` | 1 | 5 | 1 + 1 + 1 + 1 + 1 | 5 | Operand `86:0005`, first byte index 50945. RT-55J body. x1-shared-81cc0c loads $C701 at $81:CC25 and stores it at $81:CC28. Center (0, 2), half extents (25, 30), inset 16. |
| `86:C94A` | `03494A` | `84:92BB`, `84:92D5`, `84:92CA`, `84:92E5`, `84:92E9` | 1 | 5 | 1 + 1 + 1 + 1 + 1 | 5 | Operand `86:0005`, first byte index 51525. Armadillo round. x1-armored-armadillo loads $C945 at $83:B439 and stores it at $83:B43C. Center (0, 0), half extents (15, 13), inset 5. |
| `86:C954` | `034954` | `84:92BB`, `84:92D5`, `84:92D0`, `84:92E5`, `84:92E9` | 1 | 5 | 1 + 1 + 1 + 1 + 1 | 5 | Operand `86:0005`, first byte index 51535. Armadillo upright. x1-service-83b9c8 loads $C94F at $83:B5AB and stores it at $83:B5AE. Center (0, -1), half extents (16, 19), inset 5. |
| `86:CC35` | `034C35` | `84:92BB`, `84:92D5`, `84:92D0`, `84:92E5`, `84:92E9` | 1 | 5 | 1 + 1 + 1 + 1 + 1 | 5 | Operand `86:0005`, first byte index 52272. Segmented enemy, stage one. x1-event-14 loads $CC30 at $82:BDEB and stores it at $82:BDEE. Center (-1, 5), half extents (17, 15), inset 6. |
| `86:CE7E` | `034E7E` | `84:92BB`, `84:92D5`, `84:92D0`, `84:92E5`, `84:92E9` | 1 | 5 | 1 + 1 + 1 + 1 + 1 | 5 | Operand `86:0005`, first byte index 52857. Mole Borer. x1-actor-mole-borer loads $CE79 at $83:BFC6 and stores it at $83:BFC9. Center (0, 5), half extents (27, 14), inset 3. |
| `86:CF40` | `034F40` | `84:92BB`, `84:92D5`, `84:92D0`, `84:92E5`, `84:92E9` | 1 | 5 | 1 + 1 + 1 + 1 + 1 | 5 | Operand `86:0005`, first byte index 53051. Intro armor. x1-actor-scrap-robo loads $CF3B at $83:CF9B and stores it at $83:CF9E. Center (0, 1), half extents (15, 32), inset 10. |
| `86:D01F` | `03501F` | `84:92BB`, `84:92D5`, `84:92D0`, `84:92E5`, `84:92E9` | 1 | 5 | 1 + 1 + 1 + 1 + 1 | 5 | Operand `86:0005`, first byte index 53274. Zero during the rescue. x1-actor-scrap-robo loads $D01A at $88:A3BA and stores it at $88:A3BD. Center (2, 4), half extents (6, 20), inset 8. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 84:9816

Resample the cell above a slope base for floor indices $39 and $3A.

```asm
; Source    M   X   Instruction       Interpretation
84:9816   8  16   LDA $08           ; Take the floor reach from the low seven bits of the probe descriptor.
84:9818   8  16   AND #$7F
84:981A   8  16   STA $00
84:981C   8  16   STZ $01           ; Zero-extend the reach in direct-page scratch $00..01.
84:981E   8  16   REP #$21          ; Select 16-bit A and clear carry before adding the reach.
84:9820  16  16   LDX $2C           ; Recover the entity index saved by the floor dispatcher.
84:9822  16  16   LDA $08,X
84:9824  16  16   ADC $00
84:9826  16  16   SEC
84:9827  16  16   SBC #$0010
84:982A  16  16   STA $08,X         ; Temporarily shift integer Y by reach minus 16. Leave fractional Y untouched.
84:982C  16  16   SEP #$20
84:982E   8  16   LDA $18
84:9830   8  16   STA $1A           ; Keep the original unmasked material in $1A before sampling again.
84:9832   8  16   JSR $90B3         ; Read the cell one tile above the initial sample with the restored entity probe offset.
84:9835   8  16   STA $2E,X         ; Store the new raw material in the entity below byte.
84:9837   8  16   STA $18           ; Replace the current material in direct-page scratch.
84:9839   8  16   AND #$3F          ; Convert the six-bit index of the new sample to an even byte offset.
84:983B   8  16   ASL A
84:983C   8  16   XBA
84:983D   8  16   LDA #$00
84:983F   8  16   XBA
84:9840   8  16   TAY
84:9841   8  16   STY $28           ; Save that zero-extended word for a possible nested floor dispatch.
84:9843   8  16   LDA $08
84:9845   8  16   BMI $84:9874      ; A center probe takes $9874 for nested floor handling. The edge path below tests the saved base material.
```

### 84:9847

Restore edge-probe Y and select rightward base carry.

```asm
; Source    M   X   Instruction       Interpretation
84:9847   8  16   LDA $08
84:9849   8  16   AND #$7F          ; Remove the probe tag before undoing the temporary displacement.
84:984B   8  16   STA $00
84:984D   8  16   STZ $01
84:984F   8  16   REP #$21          ; Clear carry and restore 16-bit A.
84:9851  16  16   LDX $2C
84:9853  16  16   LDA $08,X
84:9855  16  16   ADC #$0010
84:9858  16  16   SEC
84:9859  16  16   SBC $00
84:985B  16  16   STA $08,X         ; Undo the Y shift before handing off to the flat snap.
84:985D  16  16   SEP #$20
84:985F   8  16   BIT $1A           ; Use bit 6 of the original base byte, independent of the replacement in $18.
84:9861   8  16   BVC $84:9871      ; With bit 6 clear, use ordinary floor correction only.
84:9863   8  16   LDA $1A
84:9865   8  16   AND #$3F
84:9867   8  16   CMP #$3A          ; The original low six bits distinguish $3A from $39.
84:9869   8  16   BNE $84:986E      ; The other base index in this dispatch pair takes the negative half-step.
84:986B   8  16   JMP $98FA         ; Tail-call rightward carry for flagged base $3A.
```

### 84:986E

Flagged $39 edge.

```asm
; Source    M   X   Instruction       Interpretation
84:986E   8  16   JMP $9908         ; Tail-call leftward carry even if the second sample has a different index.
```

### 84:9871

Unflagged base edge.

```asm
; Source    M   X   Instruction       Interpretation
84:9871   8  16   JMP $96B5         ; Tail-call the ordinary integer floor snap with the resampled local Y.
```

### 84:96B5

Shared flat floor snap before the horizontal push.

```asm
; Source    M   X   Instruction       Interpretation
84:96B5   8  16   LDX $2C           ; Restore the entity index from direct-page scratch.
84:96B7   8  16   LDA $0E           ; Read one-based local sample Y from the terrain lookup.
84:96B9   8  16   STA $00
84:96BB   8  16   STZ $01           ; Zero-extend the local Y into $00..01.
84:96BD   8  16   REP #$20          ; Select 16-bit arithmetic to keep the high coordinate byte.
84:96BF  16  16   LDA $08           ; Only bits 0 through 6 contribute to the reach.
84:96C1  16  16   AND #$007F
84:96C4  16  16   CLC
84:96C5  16  16   ADC $08,X
84:96C7  16  16   SEC
84:96C8  16  16   SBC $00
84:96CA  16  16   STA $08,X         ; Write integer Y plus reach minus local Y. Fractional Y at +$07 survives.
84:96CC  16  16   SEP #$20
84:96CE   8  16   STZ $2F,X         ; Clear the entity airborne byte after the snap.
84:96D0   8  16   LDA #$01          ; Return one with Z clear for both direct conveyor callers.
84:96D2   8  16   RTS
```

### 84:98FA

Floor index $38 or flagged right base edge.

```asm
; Source    M   X   Instruction       Interpretation
84:98FA   8  16   JSR $96B5         ; Snap Y to the flat surface first.
84:98FD   8  16   BEQ $84:992B      ; Exit on zero. The inspected $96B5 path always returns one.
84:98FF   8  16   REP #$21          ; Widen A and clear carry for the shared X addition.
84:9901  16  16   LDA #$0080        ; Load +128 subpixels, or one half pixel.
84:9904  16  16   STZ $18           ; Zero the high extension and the next scratch byte as a word.
84:9906  16  16   BRA $84:9916      ; Share the 24-bit coordinate update with the negative path.
```

### 84:9908

Floor index $37 or flagged left base edge.

```asm
; Source    M   X   Instruction       Interpretation
84:9908   8  16   JSR $96B5         ; Run the same flat correction before any horizontal movement.
84:990B   8  16   BEQ $84:992B      ; Zero would bypass the addition. The inspected snap sets Z clear.
84:990D   8  16   REP #$21          ; Widen A and clear carry.
84:990F  16  16   LDA #$FF80        ; Load the low word of minus 128 subpixels.
84:9912  16  16   STZ $18           ; Initialize a 16-bit scratch word at $18.
84:9914  16  16   DEC $18           ; Decrement it to $FFFF, supplying $FF for the high byte. Carry remains clear.
```

### 84:9916

Apply the signed half-step to the coordinate and recheck the leading side.

```asm
; Source    M   X   Instruction       Interpretation
84:9916  16  16   LDX $2C           ; Recover the slot index. Both incoming paths leave carry clear.
84:9918  16  16   ADC $04,X         ; Add to fractional X and the low byte of integer X in one word.
84:991A  16  16   STA $04,X         ; Write the low 16 bits of X, preserving carry for the top byte.
84:991C  16  16   SEP #$20          ; Narrow A while retaining the carry and 16-bit indexes.
84:991E   8  16   LDA $06,X
84:9920   8  16   ADC $18           ; Include the sign extension and the carry out of the low word.
84:9922   8  16   STA $06,X         ; Commit the high byte of X without changing stored velocity.
84:9924   8  16   JSR $92AC         ; Run the side probes against previous integer X. The service returns with A and indexes wide.
84:9927   8  16   SEP #$20          ; Restore byte A for the floor dispatcher.
84:9929   8  16   LDA #$01          ; Report support independently of the side result.
84:992B   8  16   RTS               ; Return to the floor caller.
```

### 84:92AC

Decide whether a side recheck is needed and form the left offset.

```asm
; Source    M   X   Instruction       Interpretation
84:92AC   8  16   REP #$30          ; Called from $9924 with byte A. Widen A and both indexes.
84:92AE  16  16   LDA $05,X
84:92B0  16  16   SEC
84:92B1  16  16   SBC $22,X         ; Subtract the entity previous integer X from its updated integer X.
84:92B3  16  16   STA $00           ; Save the full displacement word in direct-page scratch.
84:92B5  16  16   SEP #$20          ; Narrow A. The zero flag still describes the word subtraction.
84:92B7   8  16   BEQ $84:9305      ; Skip every side sample when the total integer displacement is zero.
84:92B9   8  16   LDY $20,X         ; The collider pointer is a word. Its fields are read with absolute,Y in the active data bank.
84:92BB   8  16   LDA $0005,Y
84:92BE   8  16   BIT $11,X         ; Read entity bit 6 into V to decide whether to negate the horizontal center offset.
84:92C0   8  16   BVC $84:92C5      ; Skip negation of the byte when the mirror bit is clear.
84:92C2   8  16   EOR #$FF
84:92C4   8  16   INC A
84:92C5   8  16   BIT $00           ; N now reflects bit 7 of the low displacement byte, even for a nonzero multiple of 256.
84:92C7   8  16   BPL $84:92CF      ; Choose the positive half-width for a nonnegative low byte.
84:92C9   8  16   SEC
84:92CA   8  16   SBC $0007,Y       ; On the negative branch subtract the collider half-width.
84:92CD   8  16   BRA $84:92D3      ; Use the same vertical probes for either edge.
```

### 84:92CF

Check the middle, then each inset formula in order. An inset larger than the half-height reverses their spatial order.

```asm
; Source    M   X   Instruction       Interpretation
84:92CF   8  16   CLC
84:92D0   8  16   ADC $0007,Y       ; Add the collider half-width when moving toward the positive side.
84:92D3   8  16   STA $29,X         ; Save the resulting horizontal probe offset for all three heights.
84:92D5   8  16   LDA $0006,Y
84:92D8   8  16   STA $2A,X         ; Start with the vertical center offset.
84:92DA   8  16   JSR $9315         ; Dispatch the first side sample.
84:92DD   8  16   BNE $84:9305      ; A nonzero result stops testing even if its handler cleared the contact bit.
84:92DF   8  16   LDY $20,X         ; Reload the collider pointer after the dispatch.
84:92E1   8  16   LDA $0006,Y
84:92E4   8  16   SEC
84:92E5   8  16   SBC $0008,Y
84:92E8   8  16   CLC
84:92E9   8  16   ADC $0009,Y
84:92EC   8  16   STA $2A,X         ; Second offset equals center Y minus half-height plus inset.
84:92EE   8  16   JSR $9315         ; Dispatch the second sample using the subtraction formula.
84:92F1   8  16   BNE $84:9305      ; Stop if the second sample resolves the side.
84:92F3   8  16   LDY $20,X
84:92F5   8  16   LDA $0006,Y
84:92F8   8  16   CLC
84:92F9   8  16   ADC $0008,Y
84:92FC   8  16   SEC
84:92FD   8  16   SBC $0009,Y
84:9300   8  16   STA $2A,X         ; Last offset equals center Y plus half-height minus inset.
84:9302   8  16   JSR $9315         ; Dispatch the third sample using the addition formula.
84:9305   8  16   REP #$30          ; Return with wide accumulator and indexes, including the zero-displacement exit.
84:9307  16  16   RTS
```

### 84:9308

Conditionally restore the integer coordinates saved before material dispatch.

```asm
; Source    M   X   Instruction       Interpretation
84:9308   8  16   LDA $14           ; Read the restoration flag in direct-page scratch.
84:930A   8  16   BEQ $84:9314      ; A zero flag keeps the current correction.
84:930C   8  16   LDY $10
84:930E   8  16   STY $05,X         ; Restore just the integer X word saved for this sample.
84:9310   8  16   LDY $12
84:9312   8  16   STY $08,X         ; Restore integer Y. The coordinate fractions are outside both writes.
84:9314   8  16   RTS
```

### 84:9315

Dispatch a side sample by its low six material bits and choose a contact mask.

```asm
; Source    M   X   Instruction       Interpretation
84:9315   8  16   JSR $90B3         ; Get the raw map material for the current probe.
84:9318   8  16   LDY $05,X
84:931A   8  16   STY $10           ; Save the current integer X word for $9308.
84:931C   8  16   LDY $08,X
84:931E   8  16   STY $12           ; Save integer Y in the next word.
84:9320   8  16   STA $2D,X         ; Store the latest raw side sample in the entity.
84:9322   8  16   STX $2C           ; Retain the entity index while X selects the handler.
84:9324   8  16   AND #$3F          ; Mask flags off to select one of 64 side handlers.
84:9326   8  16   ASL A             ; Scale by the two-byte stride. The XBA pair clears the hidden accumulator high byte before TAX.
84:9327   8  16   XBA
84:9328   8  16   LDA #$00
84:932A   8  16   XBA
84:932B   8  16   TAX
84:932C   8  16   JSR ($935D,X)     ; Use a 16-bit little-endian target fetched from the program-bank table at $84:935D.
84:932F   8  16   PHP               ; Save the returned status, especially Z and N.
84:9330   8  16   LDX $2C           ; Restore the entity index.
84:9332   8  16   LDA #$01
84:9334   8  16   BIT $29,X         ; Derive the mask from the actual probe X offset sign.
84:9336   8  16   BPL $84:933A      ; Nonnegative uses bit 0. Negative uses bit 1.
84:9338   8  16   LDA #$02
84:933A   8  16   PLP               ; Restore handler flags and its M8/X16 widths before the result branches.
```

### 84:933B

Choose contact behavior from the restored handler flags.

```asm
; Source    M   X   Instruction       Interpretation
84:933B   8  16   BEQ $84:9349      ; A zero result clears this side bit and permits more samples.
84:933D   8  16   BMI $84:9355      ; A negative result clears the same bit but stops probing.
84:933F   8  16   ORA $2B,X
84:9341   8  16   STA $2B,X         ; Positive results set the selected side bit while retaining other contact flags.
84:9343   8  16   JSR $9308         ; Check the integer-position restore flag on both nonzero paths.
84:9346   8  16   LDA #$01          ; Signal that no additional side heights should be tried.
84:9348   8  16   RTS
```

### 84:9349

No side contact.

```asm
; Source    M   X   Instruction       Interpretation
84:9349   8  16   EOR #$FF
84:934B   8  16   AND $2B,X
84:934D   8  16   STA $2B,X         ; Clear only the selected side bit.
84:934F   8  16   JSR $9308         ; Apply the same optional integer restore as on a hit.
84:9352   8  16   LDA #$00          ; Return zero so the caller may try another height.
84:9354   8  16   RTS
```

### 84:9355

Negative handler result.

```asm
; Source    M   X   Instruction       Interpretation
84:9355   8  16   EOR #$FF
84:9357   8  16   AND $2B,X
84:9359   8  16   STA $2B,X         ; Clear the chosen bit even though the sample stops the search.
84:935B   8  16   BRA $84:9343      ; Join the nonzero exit at the optional restore.
```

### 84:93DD

Resolve ordinary solid sides including both conveyor materials.

```asm
; Source    M   X   Instruction       Interpretation
84:93DD   8  16   LDX $2C           ; Recover the entity index from direct-page scratch.
84:93DF   8  16   STZ $01           ; Prepare a zero sign extension for a positive correction.
84:93E1   8  16   LDA #$11
84:93E3   8  16   SEC
84:93E4   8  16   SBC $0C           ; Compute 17 minus the one-based local column for a negative probe offset.
84:93E6   8  16   BIT $29,X
84:93E8   8  16   BMI $84:93F1      ; The left side keeps this positive shift toward the next cell.
84:93EA   8  16   DEC $01           ; For a right-side probe set the high correction byte to $FF.
84:93EC   8  16   LDA $0C
84:93EE   8  16   EOR #$FF          ; Negate the one-based column so the probing point moves just outside the tile.
84:93F0   8  16   INC A
84:93F1   8  16   CLC
84:93F2   8  16   ADC $05,X
84:93F4   8  16   STA $05,X         ; Write the low byte of integer X.
84:93F6   8  16   LDA $06,X
84:93F8   8  16   ADC $01           ; Propagate carry with the signed high correction byte.
84:93FA   8  16   STA $06,X         ; Write the high byte of integer X. The half-pixel fraction remains unchanged.
84:93FC   8  16   LDA #$01          ; Return positive so the dispatcher sets the contact bit.
84:93FE   8  16   RTS
```

### 84:93FF

Side index $11 illustrates the negative return that stops the search without setting contact.

```asm
; Source    M   X   Instruction       Interpretation
84:93FF   8  16   REP #$20          ; Use 16-bit arithmetic for the integer midpoint.
84:9401  16  16   LDX $2C
84:9403  16  16   LDY #$0001
84:9406  16  16   LDA $22,X
84:9408  16  16   CMP $05,X         ; Compare previous and current integer X as unsigned words.
84:940A  16  16   BCS $84:940F      ; If previous X is greater or equal, retain the odd-sum increment of one.
84:940C  16  16   LDY #$0000
84:940F  16  16   STY $06           ; Save the conditional rounding increment as a word.
84:9411  16  16   CLC
84:9412  16  16   ADC $05,X         ; Form the low 16 bits of previous X plus current X.
84:9414  16  16   LSR A             ; Shift right once, moving the discarded low bit to carry.
84:9415  16  16   BCC $84:941A      ; Only an odd sum needs the conditional rounding step.
84:9417  16  16   CLC
84:9418  16  16   ADC $06
84:941A  16  16   STA $05,X         ; Write the midpoint to integer X, preserving the fraction.
84:941C  16  16   SEP #$20          ; Switch A back to byte mode. X remains wide.
84:941E   8  16   LDX $1F1C         ; Test the full context word at $1F1C via X.
84:9421   8  16   BEQ $84:9428      ; Skip the extra flag write when the context word is zero.
84:9423   8  16   LDA #$08
84:9425   8  16   TSB $0C26         ; Set bit 3 of $0C26 in the nonzero context.
84:9428   8  16   LDA #$FF          ; Return $FF, so $933D branches to the clear-and-stop exit.
84:942A   8  16   RTS
```

## Sources

- `MegaEDXCore/Research/mmx1-flame-mammoth.json`
- `MegaEDXCore/Research/mmx1-slope-contact.json`
- `docs/bosses/review/flame-mammoth/README.md`
- `XSharp/Engine/Entities/PlayerTerrainMotion.cs`
- `XSharpShared/Engine/Enemies/X1/X1EnemyTerrain.cs`
- `XSharp.Tests/X1EnemyTerrainTests.cs`
- `docs/enemies/native/captures/amenhopper-terrain-branches-inputs.csv`
- `docs/enemies/native/captures/amenhopper-terrain-branches-probes.csv`
- `docs/enemies/native/captures/amenhopper-terrain-branches-results.csv`
- `tools/parity/test_x1_actor_terrain.py`
- `XSharp.Bosses.X1/Armadillo.cs`

## Open questions

- Static review and checks of retained non-player capture rows only. No new emulator run or live player comparison was made.
- The retained center samples do not test the off-center flagged base transitions. The center branch at $84:9874 and the wider floor dispatcher are covered separately.
- The calling context selects the data bank and the position-restore flag. Other material-specific side effects, level ice and stage strip changes are outside this review.
- The command python -B tools/parity/test_x1_actor_terrain.py --replay runs ten controller cases. Each row requires a ROM-selected word store at +$20 and all listed byte reads through Y in one scenario and slot, possibly over multiple visits. Writes by test setup or a restored pointer invalidate the source. The fast empty-cell controls supply the pointer explicitly and add no bytes to the intervals. Reach in a controller test does not establish natural occurrence at a particular clock.
- X1EnemyTerrain.Horizontal uses the same signed displacement and inset formulas. Armadillo.cs selects (0, 0, 15, 13, 5) when round and (0, -1, 16, 19, 5) otherwise, matching the two observed shapes. Matching these constants does not establish transition or collision parity.
