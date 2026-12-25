# X3 — Signed material probes and mutable scene maps

US X3 converts actor +$29 and +$2A into signed pixel offsets, then reads a scene byte, a mutable map word and finally a material byte. The far Frost Shield call at $01:A72E enters with M8/X8. The player call at $04:CA04 uses M8/X16 after $04:C9E3. Both use D as the actor base. The contact call at $04:C24E uses X as the actor with D=0. The encoder indexes a 32-column grid of scene IDs and returns $200 times the scene ID plus 32 times the local map row plus twice the local map column. A patch updates this shared word before testing visibility. An offline expansion of the 17 foreground directory rows, including variants, checked the byte-offset formula against row-major scene indices at all 962560 map-cell placements. Only decimal rows 2 and 14 contained high-bit materials in this expansion. At pixel (832,672) in either row, scene 4 and offset $0948 select map $00B4. The collision table at $14:D800 yields $8C at $14:D8B4. The service returns $8C unchanged. Frost Shield compares it unsigned against $33, whereas the player walk caller masks to six bits.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor indexed from its WRAM base | +$05 | 2 | Integer X word in pixels. The fractional coordinate is not used. | `04:BE72`, `04:BE76` |
| Actor indexed from its WRAM base | +$08 | 2 | Integer Y word in pixels. | `04:BE85`, `04:BE8D` |
| Actor indexed from its WRAM base | +$29 | 1 | Signed X offset in pixels, sign-extended before adding it to the integer coordinate. | `04:BE6B`, `04:BE6F` |
| Actor indexed from its WRAM base | +$2A | 1 | Signed Y offset in pixels. | `04:BE7E`, `04:BE82` |
| WRAM direct page $0000 | +$00 | 2 | Probe X word, modulo 65536. The encoder uses only bits 4 through 12. | `04:BE74`, `04:BE7A`, `04:BF41`, `04:BF51`, `02:C498` |
| WRAM direct page $0000 | +$02 | 2 | Probe Y word, modulo 65536. The encoder uses only bits 4 through 12. | `04:BE87`, `04:BE91`, `04:BF39`, `04:BF59`, `02:C4A1` |
| WRAM direct page $0000 | +$04 | 2 | First the in-scene row offset, then the five-bit scene column. | `04:BF3F`, `04:BF57` |
| WRAM direct page $0000 | +$06 | 2 | Even byte offset within a $200-byte scene, range 0 to $1FE. | `04:BF4F`, `04:BF6E` |
| WRAM direct page $0000 | +$08 | 2 | Replacement map ID in the foreground write helper. The patch loop separately uses this word for its stride parameter. | `04:BECF`, `02:C486` |
| WRAM direct page $0000 | +$0A | 2 | Material-query scratch for probe Y with the low nibble cleared. The command writer uses it as a count instead. | `04:BE8B`, `04:BE93`, `02:C488`, `02:C4DC` |
| WRAM direct page $0000 | +$0C | 1 | One-based horizontal pixel within the map. Only a byte is written. | `04:BE9A` |
| WRAM direct page $0000 | +$0E | 1 | One-based vertical pixel within the map. Only a byte is written. | `04:BEA1` |
| WRAM direct page $0000 | +$10 | 3 | Long indirect address. First the scene grid, then the stage collision properties. A word store at +$12 also overwrites +$13. | `04:BF26`, `04:BF32`, `04:BF65`, `04:BEB0`, `04:BEB5`, `04:BEB7` |
| Low WRAM | $09C2 | 3 | Persistent material table pointer loaded from $06:8B6F plus three times the selected directory row. The fourth byte fetched at $BEAD through $BEB5 is adjacent storage. | `04:BEAD`, `04:BEB2` |
| WRAM bank $7E | $E800 | 1024 | Foreground scene IDs, 32 by 32 bytes. Each ID indexes a 256 by 256 pixel scene. Pixel coordinates alias every 8192 pixels on each axis. | `04:BF32`, `04:BF65` |
| WRAM bank $7E | $EC00 | 1024 | Secondary scene IDs with the same addressing as the foreground. | `04:BF26`, `04:BF65` |
| WRAM $7E:2800 | +$0200 * scene ID | 512 | Scene of sixteen rows of sixteen little-endian map words. Secondary writes add $7E00 to the relative byte offset. | `04:BEA8`, `04:BED1`, `04:BF02`, `02:C4BF`, `02:C4C4` |
| Stage collision table from $09C2 | +map ID | 1 | One byte per map. The word read includes the next property but only the low byte survives. | `04:BEAC`, `04:BEB7`, `04:BEB9` |
| WRAM direct page $0000 | +$20 | 2 | Patch stream base in DBR $05. Stage offsets are relative to $05:E739. The resulting list entries are absolute address words. | `02:C42F`, `02:C433`, `02:C436` |
| WRAM direct page $0000 | +$24 | 2 | Bank-$05 cursor to the next word to write. Advances by two per cell. | `02:C4AA`, `02:C4C2`, `02:C4CB` |
| WRAM direct page $0000 | +$28 | 2 | Layer offset of zero or $7E00. The latter selects the secondary scene grid and camera. | `02:C460`, `02:C4AF`, `02:C4BF`, `02:C513` |
| WRAM direct page $0000 | +$2C | 4 | Word X and Y origins. The absolute patch entry clears them and the relative entry keeps them. | `02:C403`, `02:C409`, `02:C496`, `02:C49F` |
| Patch command at stream + 1 + 7 * index | +$00 | 1 | Bit 0 selects vertical stepping, bits 1 through 6 give the cell count, bit 7 is retained separately. Zero in the low seven bits ends the stream. | `02:C475`, `02:C47A`, `02:C48F` |
| Patch command at stream + 1 + 7 * index | +$01 | 4 | X then Y, two little-endian words added to the origins in pixels. | `02:C493`, `02:C49C` |
| Patch command at stream + 1 + 7 * index | +$05 | 2 | Relative byte offset from the stream base to a list of 16-bit map IDs. | `02:C4A5`, `02:C4A8` |
| Low WRAM | $1FE4 | 2 | Accepted cell count for the current command. The map writes themselves occur regardless of visibility. | `02:C46A`, `02:C4F6`, `02:C4E0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `04:BE50` | `53 BE` | `04` | `04:BE53` | `04:BE4F` | Local call from the far material wrapper. |
| `04:BEA6` | `2F BF` | `04` | `04:BF2F` | `04:BEA5` | Foreground encoder shared by direct-page and indexed material queries. |
| `04:BEC1` | `C4 BE` | `04` | `04:BEC4` | `04:BEC0` | Word replacement wrapper. |
| `04:BECD` | `2F BF` | `04` | `04:BF2F` | `04:BECC` | Resolve a replacement using the material lookup coordinate convention. |
| `04:BEF4` | `F7 BE` | `04` | `04:BEF7` | `04:BEF3` | Raw map reader wrapper. |
| `04:BF00` | `2F BF` | `04` | `04:BF2F` | `04:BEFF` | Resolve a raw ID from the foreground grid. |
| `04:BF1C` | `2F BF` | `04` | `04:BF2F` | `04:BF1B` | Unwrapped word-width foreground encoder. |
| `04:BF20` | `23 BF` | `04` | `04:BF23` | `04:BF1F` | Unwrapped word-width secondary encoder. |
| `02:C4B4` | `1B BF 04` | encoded | `04:BF1B` | `02:C4B3` | Long foreground call with D=0 and both widths at 16. |
| `02:C4BA` | `1F BF 04` | encoded | `04:BF1F` | `02:C4B9` | Long secondary call with the same input convention. |
| `05:E755` | `EC E7` | `05` | `05:E7EC` | `02:C433` | Stage zero has first list offset $001C relative to $05:E739. Selector zero reads this bank-$05 pointer. Its stream begins with a foreground header, command $8C and data offset $0030. |
| `05:E757` | `F5 E7` | `05` | `05:E7F5` | `02:C433` | Next two-byte entry for stage zero, selector one. Its first command is $88. The next stage starts at offset $0022. |
| `02:C4C9` | `EF C4` | `02` | `02:C4EF` | `02:C4C8` | Count visible cells only after writing the map word. |
| `02:C4F0` | `09 C5` | `02` | `02:C509` | `02:C4EF` | Return comparison flags directly to the visibility counter. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 04:BE4F

Far material query from an actor.

```asm
; Source    M   X   Instruction       Interpretation
04:BE4F   8   8   JSR $BE53         ; Bridge the long call to the local direct-page actor entry. M8/X8 is the Frost Shield context.
04:BE52   8   8   RTL               ; Return with the material byte in A.
```

### 04:BE53

Actor in D, including local calls from the player controller.

```asm
; Source    M   X   Instruction       Interpretation
04:BE53   8  16   PHD               ; Save D and push X at its original width before saving the status.
04:BE54   8  16   PHX
04:BE55   8  16   PHP
04:BE56   8  16   REP #$30          ; Use word A and indices to transfer the complete actor base.
04:BE58  16  16   TDC               ; Copy the incoming direct page to A.
04:BE59  16  16   TAX               ; X now holds the actor base.
04:BE5A  16  16   LDA #$0000
04:BE5D  16  16   TCD               ; D=0 makes all unindexed direct operands scratch in low WRAM.
04:BE5E  16  16   SEP #$20          ; Switch to byte A with word indices.
04:BE60   8  16   BRA $04:BE69      ; Join the indexed entry. The local player caller has 16-bit X while the far projectile caller uses 8-bit X.
```

### 04:BE62

Indexed material query.

```asm
; Source    M   X   Instruction       Interpretation
04:BE62   8  16   PHD               ; The contact path has already put the actor in X and set D to zero. This entry neither copies nor clears D.
04:BE63   8  16   PHX               ; Save the caller index before changing the index width.
04:BE64   8  16   PHP
04:BE65   8  16   SEP #$20          ; Use byte arithmetic for the signed probe offsets.
04:BE67   8  16   REP #$10          ; Read the actor via word X.
```

### 04:BE69

Form a signed pixel probe and resolve its material.

```asm
; Source    M   X   Instruction       Interpretation
04:BE69   8  16   STZ $01           ; Initialize the high byte of the signed X offset.
04:BE6B   8  16   LDA $29,X         ; Read signed horizontal offset from actor +$29.
04:BE6D   8  16   BPL $04:BE71      ; Nonnegative offsets keep a zero high byte.
04:BE6F   8  16   DEC $01           ; A negative byte needs $FF as its high byte.
04:BE71   8  16   CLC
04:BE72   8  16   ADC $05,X         ; Add the low byte of the actor integer X.
04:BE74   8  16   STA $00           ; Save low probe X.
04:BE76   8  16   LDA $06,X
04:BE78   8  16   ADC $01           ; Propagate the low addition carry into actor X high plus the sign extension.
04:BE7A   8  16   STA $01           ; Save high probe X. The operation wraps at 16 bits.
04:BE7C   8  16   STZ $03           ; Clear the high part of the signed Y offset.
04:BE7E   8  16   LDA $2A,X         ; Read the signed vertical offset from +$2A.
04:BE80   8  16   BPL $04:BE84      ; Skip sign extension for nonnegative Y offsets.
04:BE82   8  16   DEC $03           ; Extend negative Y offsets with $FF.
04:BE84   8  16   CLC
04:BE85   8  16   ADC $08,X         ; Add actor Y low with carry initially clear.
04:BE87   8  16   STA $02           ; Save low probe Y.
04:BE89   8  16   AND #$F0
04:BE8B   8  16   STA $0A           ; Save Y aligned down to 16 pixels. AND and STA preserve the addition carry.
04:BE8D   8  16   LDA $09,X
04:BE8F   8  16   ADC $03           ; Add actor Y high and the sign extension with that carry.
04:BE91   8  16   STA $03           ; Save high probe Y.
04:BE93   8  16   STA $0B           ; Complete the aligned Y word.
04:BE95   8  16   LDA $00
04:BE97   8  16   AND #$0F
04:BE99   8  16   INC A
04:BE9A   8  16   STA $0C           ; Write the low X nibble plus one, range 1 through 16.
04:BE9C   8  16   LDA $02
04:BE9E   8  16   AND #$0F
04:BEA0   8  16   INC A
04:BEA1   8  16   STA $0E           ; Write the low Y nibble plus one.
04:BEA3   8  16   REP #$20          ; The coordinate encoder and all pointer reads require word A and indices.
04:BEA5  16  16   JSR $BF2F         ; Resolve the foreground scene and map word offset.
04:BEA8  16  16   LDA $7E2800,X     ; Read a mutable 16-bit map ID from WRAM.
04:BEAC  16  16   TAY               ; Use the entire map ID directly as a byte index. There is no multiplication by two.
04:BEAD  16  16   LDA $09C2         ; Read the stage collision pointer low word installed at $00:BD40.
04:BEB0  16  16   STA $10           ; Replace the layout pointer with the collision pointer.
04:BEB2  16  16   LDA $09C4         ; The low byte supplies the bank from $09C4. The overlapping byte at $09C5 does not belong to the pointer.
04:BEB5  16  16   STA $12           ; Store the bank and the extra byte.
04:BEB7  16  16   LDA [$10],Y       ; Load a word from the 24-bit collision base plus the map ID.
04:BEB9  16  16   AND #$00FF        ; Return the low eight bits, including bit 7. Consumers decide which flags to mask.
04:BEBC  16  16   PLP               ; Restore status before pulling X so the stack width matches the entry.
```

### 04:BEBD

Material query return.

```asm
; Source    M   X   Instruction       Interpretation
04:BEBD   8  16   PLX               ; Pull X at the saved width. Shown for the player call. The projectile path instead restores X8.
04:BEBE   8  16   PLD               ; Restore the actor page. PLD affects N and Z, so callers compare A explicitly.
04:BEBF   8  16   RTS               ; Return locally to the caller or the far wrapper.
```

### 04:BEC0

Far map replacement.

```asm
; Source    M   X   Instruction       Interpretation
04:BEC0  16   8   JSR $BEC4         ; Word source at $0008 and pixel coordinates at $0000/$0002, as supplied by the door code.
04:BEC3  16   8   RTL               ; Return to the far writer.
```

### 04:BEC4

Replace the foreground map ID at the same coordinate.

```asm
; Source    M   X   Instruction       Interpretation
04:BEC4  16   8   PHP               ; Save status and D. The door caller uses word A. The incoming index width is immaterial before REP.
04:BEC5  16   8   PHD
04:BEC6  16   8   REP #$30          ; Select word A and indices.
04:BEC8  16  16   LDA #$0000
04:BECB  16  16   TCD               ; Use D=0 to address absolute scratch.
04:BECC  16  16   JSR $BF2F         ; Resolve the same map offset as the material sampler.
04:BECF  16  16   LDA $08           ; Read the complete replacement map word.
04:BED1  16  16   STA $7E2800,X     ; Change the data later sampled at $BEA8. Repeated placements of the same scene share the same word.
04:BED5  16  16   PLD
04:BED6  16  16   PLP               ; Restore the caller status after restoring D.
```

### 04:BED7

Return after a replacement.

```asm
; Source    M   X   Instruction       Interpretation
04:BED7  16   8   RTS               ; No width-sensitive operand after PLP.
```

### 04:BEF3

Far raw map read.

```asm
; Source    M   X   Instruction       Interpretation
04:BEF3  16   8   JSR $BEF7         ; Word A is used for the map ID comparisons at $07:DD9E and following.
04:BEF6  16   8   RTL               ; Return to the far caller.
```

### 04:BEF7

Read a map ID without looking up the material.

```asm
; Source    M   X   Instruction       Interpretation
04:BEF7  16   8   PHP
04:BEF8  16   8   PHD
04:BEF9  16   8   REP #$30          ; Select word operations regardless of incoming width.
04:BEFB  16  16   LDA #$0000
04:BEFE  16  16   TCD               ; Use D=0 with preset coordinates.
04:BEFF  16  16   JSR $BF2F         ; Obtain the foreground index.
04:BF02  16  16   LDA $7E2800,X     ; Return the full map ID. This path does not dereference $09C2.
04:BF06  16  16   PLD
04:BF07  16  16   PLP               ; Restore caller widths.
```

### 04:BF08

Return after a raw read.

```asm
; Source    M   X   Instruction       Interpretation
04:BF08  16   8   RTS               ; Width-independent return.
```

### 04:BF1B

Direct foreground offset service.

```asm
; Source    M   X   Instruction       Interpretation
04:BF1B  16  16   JSR $BF2F         ; The map patch caller supplies D=0 with both widths already 16-bit.
04:BF1E  16  16   RTL               ; A and X hold the byte offset relative to this layer.
```

### 04:BF1F

Direct secondary offset service.

```asm
; Source    M   X   Instruction       Interpretation
04:BF1F  16  16   JSR $BF23         ; Select the other layout using the same input convention.
04:BF22  16  16   RTL               ; The caller must still add the secondary layer base offset.
```

### 04:BF23

Set the secondary scene grid.

```asm
; Source    M   X   Instruction       Interpretation
04:BF23  16  16   LDA #$EC00
04:BF26  16  16   STA $10           ; Use $EC00 as the low address.
04:BF28  16  16   LDA #$007E
04:BF2B  16  16   STA $12           ; Bank $7E selects the secondary WRAM grid.
04:BF2D  16  16   BRA $04:BF39      ; Share all subsequent coordinate arithmetic.
```

### 04:BF2F

Set the foreground scene grid.

```asm
; Source    M   X   Instruction       Interpretation
04:BF2F  16  16   LDA #$E800
04:BF32  16  16   STA $10           ; Use $E800 as the low address.
04:BF34  16  16   LDA #$007E
04:BF37  16  16   STA $12           ; Bank $7E selects the foreground WRAM grid.
```

### 04:BF39

Encode map cell and scene indices.

```asm
; Source    M   X   Instruction       Interpretation
04:BF39  16  16   LDA $02
04:BF3B  16  16   AND #$00F0        ; Y bits 4 through 7 select one of sixteen map rows in a scene.
04:BF3E  16  16   ASL A             ; Each row contains sixteen words, giving a 32-byte row stride.
04:BF3F  16  16   STA $04           ; Store the row offset.
04:BF41  16  16   LDA $00
04:BF43  16  16   AND #$00FF        ; Start with X modulo 256.
04:BF46  16  16   LSR A
04:BF47  16  16   LSR A
04:BF48  16  16   LSR A
04:BF49  16  16   AND #$FFFE        ; After three right shifts clear bit zero, leaving twice the column number.
04:BF4C  16  16   CLC
04:BF4D  16  16   ADC $04
04:BF4F  16  16   STA $06           ; Store the even byte offset in the scene, $0000 through $01FE.
04:BF51  16  16   LDA $00
04:BF53  16  16   XBA
04:BF54  16  16   AND #$001F        ; After the byte swap, original X bits 8 through 12 give the scene column.
04:BF57  16  16   STA $04           ; Reuse the row scratch for the scene column.
04:BF59  16  16   LDA $02
04:BF5B  16  16   AND #$1F00        ; Original Y bits 8 through 12 give the scene row.
04:BF5E  16  16   LSR A
04:BF5F  16  16   LSR A
04:BF60  16  16   LSR A             ; Three shifts produce row times 32.
04:BF61  16  16   CLC
04:BF62  16  16   ADC $04           ; Add the column for a byte index from zero through $03FF.
04:BF64  16  16   TAY
04:BF65  16  16   LDA [$10],Y       ; Read two bytes at the chosen grid location. The next byte is discarded even at the end of a grid.
04:BF67  16  16   AND #$00FF        ; Retain only the scene ID.
04:BF6A  16  16   TAY               ; Y holds that ID when the encoder returns.
04:BF6B  16  16   XBA
04:BF6C  16  16   ASL A             ; XBA and ASL multiply by $0200 in 16-bit A. A hypothetical scene bit 7 drops out.
04:BF6D  16  16   CLC
04:BF6E  16  16   ADC $06           ; Add the in-scene offset with carry cleared. There is no layout dimension check.
04:BF70  16  16   TAX               ; Return the resulting layer-relative byte offset in both X and A.
04:BF71  16  16   RTS
```

### 02:C400

Clear the origin for an absolute map patch.

```asm
; Source    M   X   Instruction       Interpretation
02:C400   8   8   PHP
02:C401   8   8   SEP #$30          ; Force both register widths to one byte.
02:C403   8   8   STZ $002C         ; Clear the two-byte X origin.
02:C406   8   8   STZ $002D         ; Clear its high byte.
02:C409   8   8   STZ $002E         ; Clear the two-byte Y origin.
02:C40C   8   8   STZ $002F         ; Clear its high byte.
02:C40F   8   8   BRA $02:C414      ; Keep the selector in A and enter the shared writer.
```

### 02:C411

Retain the supplied origin for a relative patch.

```asm
; Source    M   X   Instruction       Interpretation
02:C411   8   8   PHP
02:C412   8   8   SEP #$30          ; Use byte A and indices without clearing $002C through $002F.
```

### 02:C414

Select the stage map patch stream.

```asm
; Source    M   X   Instruction       Interpretation
02:C414   8   8   XBA
02:C415   8   8   LDA #$00          ; Clear the hidden high accumulator byte between swaps.
02:C417   8   8   XBA
02:C418   8   8   ASL A             ; Double the selector in byte A, wrapping at $100.
02:C419   8   8   TAY               ; Y holds the byte offset into the chosen stage list.
02:C41A   8   8   PHD
02:C41B   8   8   PHB
02:C41C   8   8   LDA #$05
02:C41E   8   8   PHA
02:C41F   8   8   PLB               ; Set DBR=$05 to read the patch directory and records.
02:C420   8   8   PEA $0000
02:C423   8   8   PLD               ; Use D=0 for the coordinate encoder.
02:C424   8   8   REP #$31          ; Set both widths to 16 bits and clear carry.
02:C426  16  16   LDA $1FAE
02:C429  16  16   AND #$00FF        ; Use only the stage byte.
02:C42C  16  16   ASL A             ; Double the stage for a word directory. Masking first guarantees carry clear here.
02:C42D  16  16   TAX
02:C42E  16  16   TYA
02:C42F  16  16   ADC $E739,X       ; Add the stage-relative list offset to twice the selector. No selector bounds check is visible.
02:C432  16  16   TAX
02:C433  16  16   LDA $E739,X       ; Read the absolute address word from the selected list in bank $05.
02:C436  16  16   STA $20           ; Set the stream base pointer.
02:C438  16  16   LDX #$5000
02:C43B  16  16   STX $1FE2         ; Stage the first layer parameter, $5000.
02:C43E  16  16   LDX $09C5
02:C441  16  16   STX $1FEE         ; Stage the low map-definition address from $09C5.
02:C444  16  16   LDX #$0000        ; Foreground layer offset defaults to zero.
02:C447  16  16   LDA ($20)         ; Test the first two bytes as a word.
02:C449  16  16   BNE $02:C44E      ; A nonzero header word continues to layer selection.
02:C44B  16  16   JMP $C4EB         ; An empty word skips the entire operation.
```

### 02:C44E

Decode a run of map replacements.

```asm
; Source    M   X   Instruction       Interpretation
02:C44E  16  16   LSR A
02:C44F  16  16   BCS $02:C460      ; Bit 0 of the header selects foreground when set.
02:C451  16  16   LDX #$5800
02:C454  16  16   STX $1FE2         ; The other layer uses $5800.
02:C457  16  16   LDX $09C8
02:C45A  16  16   STX $1FEE         ; Stage its map-definition address from $09C8.
02:C45D  16  16   LDX #$7E00        ; Secondary maps begin $7E00 bytes beyond $7E:2800.
02:C460  16  16   STX $28           ; Preserve the layer offset across the command loop.
02:C462  16  16   LDY #$0001        ; Start at the command byte after the layer header.
02:C465  16  16   REP #$20
02:C467  16  16   STZ $1FE6         ; Reset the per-command setup flag.
02:C46A  16  16   STZ $1FE4         ; Reset the visibility counter.
02:C46D  16  16   LDX #$0020        ; Default destination stride parameter is $20.
02:C470  16  16   STZ $1FEA         ; Default coordinate offset zero selects horizontal stepping.
02:C473  16  16   LDA ($20),Y
02:C475  16  16   AND #$007F        ; Discard bit 7 and the overlapping first X byte.
02:C478  16  16   BEQ $02:C4EB      ; A zero low-seven-bit value terminates the list.
02:C47A  16  16   LSR A             ; Bits 1 through 6 give the word count. Bit 0 determines the direction.
02:C47B  16  16   BCC $02:C486      ; Clear bit 0 preserves horizontal stepping.
02:C47D  16  16   LDX #$0001        ; Vertical command uses stride parameter 1.
02:C480  16  16   INC $1FEA
02:C483  16  16   INC $1FEA         ; After two increments, coordinate offset 2 selects Y.
02:C486  16  16   STX $08           ; Save the stride parameter for later processing.
02:C488  16  16   STA $0A           ; Save the count. There is no separate zero-count guard after the shift.
02:C48A  16  16   LDA ($20),Y
02:C48C  16  16   AND #$0081
02:C48F  16  16   STA $1FE8         ; Retain bits 7 and 0 from the command byte.
02:C492  16  16   INY
02:C493  16  16   LDA ($20),Y
02:C495  16  16   CLC
02:C496  16  16   ADC $2C
02:C498  16  16   STA $00           ; Store X word from command +1 plus origin X.
02:C49A  16  16   INY
02:C49B  16  16   INY
02:C49C  16  16   LDA ($20),Y
02:C49E  16  16   CLC
02:C49F  16  16   ADC $2E
02:C4A1  16  16   STA $02           ; Store Y word from command +3 plus origin Y.
02:C4A3  16  16   INY
02:C4A4  16  16   INY
02:C4A5  16  16   LDA ($20),Y
02:C4A7  16  16   CLC
02:C4A8  16  16   ADC $20           ; Add the relative data offset from command +5 to the stream base.
02:C4AA  16  16   STA $24           ; Store a bank-$05 word pointer to replacement map IDs.
02:C4AC  16  16   INY
02:C4AD  16  16   INY
02:C4AE  16  16   PHY               ; Save the next command position around the encoder, which overwrites Y.
02:C4AF  16  16   LDA $28
02:C4B1  16  16   BNE $02:C4B9      ; Use the secondary encoder when the layer offset is nonzero.
02:C4B3  16  16   JSL $04BF1B       ; Return the foreground offset in A.
02:C4B7  16  16   BRA $02:C4BD      ; Skip the secondary call.
```

### 02:C4B9

Commit map data before testing visibility.

```asm
; Source    M   X   Instruction       Interpretation
02:C4B9  16  16   JSL $04BF1F       ; Get the offset from the secondary grid.
02:C4BD  16  16   PLY               ; Restore the next command cursor.
02:C4BE  16  16   CLC
02:C4BF  16  16   ADC $28           ; Apply zero or $7E00 to the encoded offset.
02:C4C1  16  16   TAX
02:C4C2  16  16   LDA ($24)         ; Read one 16-bit map ID from the selected stream.
02:C4C4  16  16   STA $7E2800,X     ; Write WRAM even for a cell that will fail the following camera test.
02:C4C8  16  16   JSR $C4EF         ; Evaluate visibility and record visible cells.
02:C4CB  16  16   INC $24
02:C4CD  16  16   INC $24           ; Advance the map-data pointer by two bytes in total.
02:C4CF  16  16   PHX
02:C4D0  16  16   LDX $1FEA         ; Select either X or Y in the coordinate pair.
02:C4D3  16  16   LDA $00,X
02:C4D5  16  16   CLC
02:C4D6  16  16   ADC #$0010
02:C4D9  16  16   STA $00,X         ; Advance the selected coordinate by 16 pixels.
02:C4DB  16  16   PLX
02:C4DC  16  16   DEC $0A
02:C4DE  16  16   BNE $02:C4AE      ; Repeat until the word counter reaches zero.
02:C4E0  16  16   LDA $1FE4
02:C4E3  16  16   BEQ $02:C4E8      ; Skip the extra work for a run with no accepted cells.
02:C4E5  16  16   JSR $C55A         ; Process the accepted run. Downstream output is outside this review.
02:C4E8  16  16   JMP $C467         ; Decode the next seven-byte command.
```

### 02:C4EB

Restore patch caller context.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EB  16  16   PLB               ; Restore DBR, D and status in reverse order.
02:C4EC  16  16   PLD
02:C4ED  16  16   PLP
```

### 02:C4EE

Return from the patch service.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EE   8   8   RTL               ; RTL has no width-sensitive operand.
```

### 02:C4EF

Track qualifying cells for the run.

```asm
; Source    M   X   Instruction       Interpretation
02:C4EF  16  16   JSR $C509         ; Obtain the unsigned comparison result for the selected view.
02:C4F2  16  16   BEQ $02:C4F6      ; Equality on either tested threshold takes this path, including equality on an early X return.
02:C4F4  16  16   BCS $02:C508      ; Carry set with Z clear excludes the cell from the counter.
02:C4F6  16  16   INC $1FE4         ; Increment the accepted-cell count.
02:C4F9  16  16   LDA $1FE6
02:C4FC  16  16   BNE $02:C508      ; Only the first accepted cell runs setup.
02:C4FE  16  16   INC $1FE6         ; Mark the first accepted cell.
02:C501  16  16   LDA $24
02:C503  16  16   STA $1C           ; Remember its data pointer.
02:C505  16  16   JSR $C719         ; Pass control to the setup helper.
02:C508  16  16   RTS
```

### 02:C509

Test the map-cell center against the selected view.

```asm
; Source    M   X   Instruction       Interpretation
02:C509  16  16   LDA #$1E5D
02:C50C  16  16   STA $14           ; Use the primary X scroll address.
02:C50E  16  16   LDA #$1E60
02:C511  16  16   STA $18           ; Use the primary Y scroll address.
02:C513  16  16   LDA $28
02:C515  16  16   BEQ $02:C521      ; Keep these pointers for the foreground.
02:C517  16  16   LDA #$1E9D
02:C51A  16  16   STA $14           ; For the secondary layer switch X to $1E9D.
02:C51C  16  16   LDA #$1EA0
02:C51F  16  16   STA $18           ; Switch Y to $1EA0.
02:C521  16  16   LDA ($14)
02:C523  16  16   CLC
02:C524  16  16   ADC #$0080
02:C527  16  16   STA $22           ; Store scroll X plus 128.
02:C529  16  16   LDA $00
02:C52B  16  16   AND #$FFF0
02:C52E  16  16   CLC
02:C52F  16  16   ADC #$0008        ; Use the center of the 16-pixel cell, ignoring the original subcell X.
02:C532  16  16   SEC
02:C533  16  16   SBC $22
02:C535  16  16   CLC
02:C536  16  16   ADC #$0098
02:C539  16  16   CMP #$0130        ; Compare the centered difference plus 152 against 304 as a word.
02:C53C  16  16   BCS $02:C559      ; At or above 304 return immediately. Equality reaches the caller with Z set and skips Y.
02:C53E  16  16   LDA ($18)
02:C540  16  16   CLC
02:C541  16  16   ADC #$0070
02:C544  16  16   STA $22           ; Otherwise store scroll Y plus 112.
02:C546  16  16   LDA $02
02:C548  16  16   AND #$FFF0
02:C54B  16  16   CLC
02:C54C  16  16   ADC #$0008        ; Compute the cell center on Y.
02:C54F  16  16   SEC
02:C550  16  16   SBC $22
02:C552  16  16   CLC
02:C553  16  16   ADC #$0078
02:C556  16  16   CMP #$00F0        ; Compare the centered difference plus 120 against 240. Equality is accepted.
02:C559  16  16   RTS
```

## Sources

- `docs/parity/native-code/x3/x3-stage-variant.md`
- `docs/parity/native-code/x3/x3-frost-shield.md`
- `docs/parity/native-code/x3/x3-player-states.md`
- `docs/levels/native-boss-doors.md`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `XSharp/Engine/Entities/Weapons/X3FrostShieldWeapon.cs`
- `XSharp/Engine/Players/X3FrostShieldControl.cs`

## Open questions

- X3FrostShieldWeapon.Material() masks with 127 and returns zero outside its layout. The native sampler preserves bit 7 and masks scene coordinates to five bits. In each of the two affected layouts, 73 cell placements have a high bit and a low-seven-bit value below $33. At the example point, $8C would satisfy the native unsigned comparison while $0C would fail it. This is a static difference. Whether the projectile can reach these placements at startup and how the host imports each property remain unverified.
- No emulator or runtime trace. The expansion uses the original stage data before dynamic writes. It does not prove live actor contacts, script activation, the meaning of bit 7 or visible rendering.
- The map patch parser has no observed selector bound or count guard after the shift. Only representative pointers are described. Later setup and graphics submission routines have not been analyzed here.
