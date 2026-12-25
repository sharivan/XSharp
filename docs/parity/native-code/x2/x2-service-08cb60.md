# X2 — Terrain material probes and the two-pass scene loader

In X2 USA, the local probe at $08:CB60 converts an actor direct page to an index and enters the same sampler as $08:CB6F at $08:CB76. The result is the whole material byte. The caller decides whether to preserve its upper bits. The stage loader at $00:B83A supplies both the live scene map and the long pointer at $09C2. With D=$0000 and DBR=$06 it uses three-byte table entries selected by 3 times the stage, as in MMXCore's $86 LoROM mirrors. It expands foreground and background in sequence. A static read of both layers for stages $00 through $0C found 715 runs, 2,887 foreground directory entries and 1,308 background entries. Every stream expanded to its width times height, with scene IDs below its scene count. One reproducible foreground sample is stage $06 at pixel (640,640). The directory byte at $7E:E842 selects scene 4, block word $14:8248 selects $004F and its first map word at $17:AF40 is $00AA. The loader places that word at $7E:3110. With no intervening map edit the probe reads $84 at $16:F32B, while the dash test keeps $04.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor direct page | +$05 | 2 | Integer X, little-endian in pixels. The horizontal displacement is added with an explicit sign byte and carry. | `08:CB7F`, `08:CB83`, `08:CB85` |
| Actor direct page | +$08 | 2 | Integer Y, little-endian in pixels. | `08:CB92`, `08:CB9A`, `08:CB9C` |
| Actor direct page | +$29 | 2 | Two signed byte displacements, X followed by Y in pixels. The actor-origin example clears both before testing. | `02:B793`, `02:B795`, `08:CB78`, `08:CB8B` |
| Probe scratch with D=0 | $00 | 4 | Sampled integer X and Y words after signed displacement, reduced modulo 65536. | `08:CB81`, `08:CB87`, `08:CB94`, `08:CB9E` |
| Probe scratch with D=0 | $0A | 2 | Integer tile top, equal to sampled Y with the low four bits cleared. | `08:CB98`, `08:CBA0` |
| Probe scratch with D=0 | $0C | 1 | One-based column within the 16-pixel tile. The byte at $0D is not written here. | `08:CBA7` |
| Probe scratch with D=0 | $0E | 1 | One-based row within the 16-pixel tile. | `08:CBAE` |
| Probe scratch with D=0 | $10 | 3 | Material-table pointer from $09C2. A word store at $12 also clobbers $13. The map word is used unscaled as the byte displacement in Y. | `08:CBBD`, `08:CBC2`, `08:CBC4` |
| WRAM | $1FAD | 1 | Stage number. Both loader passes multiply this byte by three for their respective long-pointer tables. | `00:B840`, `00:B845`, `00:B88D`, `00:B892` |
| WRAM | $09C2 | 3 | Foreground material-table pointer, set only during the first pass. The low word comes from $06:8A44 + 3 times stage and the bank follows at entry byte 2. | `00:B871`, `00:B874`, `00:B87F`, `00:B882`, `08:CBBA`, `08:CBBF` |
| WRAM | $09C5 | 3 | Persistent foreground map-definition pointer, distinct from the word grid in WRAM and the material table. | `00:B86B`, `00:B86E`, `00:B87C` |
| WRAM | $09C8 | 3 | Persistent background map-definition pointer. | `00:B8BA`, `00:B8BD`, `00:B8C5` |
| Level setup direct page | $D6 | 2 | Layer table displacement in bytes. Zero selects the first word and two selects the second. | `00:B84B`, `00:B898`, `00:B89A`, `00:B8E3`, `00:B91F` |
| Level setup direct page | $10 | 3 | Selected layout pointer, replaced with $7E:F000 after expansion. The initial pointer setup also writes $13 as a side effect of the word store at $12. | `00:B850`, `00:B855`, `00:B89F`, `00:B8A4`, `00:B9B3`, `00:B9B7`, `00:B9BB` |
| Level setup direct page | $18 | 3 | Pointer to a packed scene array. Each scene occupies 128 bytes, eight rows of eight block-number words. The setup writes one extra byte at $1B. | `00:B85A`, `00:B85F`, `00:B8A9`, `00:B8AE`, `00:B935`, `00:B96F` |
| Level setup direct page | $20 | 3 | Pointer to eight-byte blocks, each four map words in upper-left, upper-right, lower-left and lower-right order. Setup also writes $23. | `00:B864`, `00:B869`, `00:B8B3`, `00:B8B8`, `00:B93B`, `00:B943`, `00:B94B`, `00:B953` |
| Layout stream | +$00 | 3 | Width and height in 256-pixel scenes followed by the number of stored scenes. All three are unsigned bytes. | `00:B97C`, `00:B983`, `00:B98A`, `00:B918` |
| Layout stream | +$03 | 2 | First run pair. Control low seven bits give count and bit 7 selects repeat instead of increment. Each seed follows its control. A lone $FF at a control position terminates the stream. | `00:B991`, `00:B995`, `00:B99E`, `00:B9A7`, `00:B9A9` |
| Loader staging in WRAM | $7E:F000 | 3 | The three-byte header is copied before the scene IDs. Both passes reuse this buffer. | `00:B97E`, `00:B985`, `00:B98C`, `00:B9A1` |
| Scene directories in WRAM | $7E:E800 | 1024 | Foreground scene IDs with a 32-byte row stride. The initial clear leaves zero outside the copied rectangle. | `00:B9C6`, `00:B8F8`, `00:B905`, `08:CBB2` |
| Scene directories in WRAM | $7E:EC00 | 1024 | Background scene IDs at offset $0400 from the foreground directory. | `00:B9CA`, `00:B8E6`, `00:B8EB`, `00:B8F8` |
| Layer output displacements in ROM | $06:8880 | 4 | Two little-endian directory byte displacements, $0000 and $0400, relative to $7E:E800. | `00:B8E6`, `00:B8EB` |
| Layer output displacements in ROM | $06:8884 | 4 | Two little-endian scene-grid displacements, $0000 and $7E00, relative to $7E:2800. The background begins at $7E:A600. | `00:B922`, `00:B925` |
| Expanded scene grid at $7E:2800 plus layer displacement | +$00 | 512 | One 16 by 16 scene of little-endian map words. Every two adjacent block rows advance by 128 bytes. The static loader produces 163,328 foreground and 49,664 background words in total when the 13 stage table pairs are expanded individually. | `00:B93D`, `00:B945`, `00:B94D`, `00:B955`, `00:B966`, `08:CBB5` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `08:D62E` | `60 CB` | `08` | `08:CB60` | `08:D62D` | Near call to the actor-based sample with X16. |
| `02:B798` | `5C CB 08` | encoded | `08:CB5C` | `02:B797` | Long call to the shared query wrapper. |
| `02:B7A0` | `19 D9 00` | encoded | `00:D919` | `02:B79F` | Zero-material continuation from the actor-origin example. |
| `08:CB5D` | `60 CB` | `08` | `08:CB60` | `08:CB5C` | Transfer to the local probe with the caller's direct page. |
| `08:CBB3` | `3C CC` | `08` | `08:CC3C` | `08:CBB2` | Translate scratch X and Y to the live foreground map-word offset. |
| `00:9E78` | `3A B8` | `00` | `00:B83A` | `00:9E77` | Build both layer grids during stage setup. |
| `00:B83E` | `BE B9` | `00` | `00:B9BE` | `00:B83D` | Clear both directory pages before loading. |
| `00:B886` | `CD B8` | `00` | `00:B8CD` | `00:B885` | Expand the foreground directory and map words. |
| `00:B889` | `D5 B9` | `00` | `00:B9D5` | `00:B888` | Intervening RTS stub. |
| `00:B8C9` | `CD B8` | `00` | `00:B8CD` | `00:B8C8` | Expand the background using the second pair of output offsets. |
| `00:B8D0` | `78 B9` | `00` | `00:B978` | `00:B8CF` | Decode the layout into WRAM before copying the rows. |
| `06:889A` | `EE 82 12` | encoded | `12:82EE` | `00:B84D` | Stage $06 foreground layout. Table at $06:8888, three bytes per stage. The word access at $00:B852 supplies the bank. |
| `06:8909` | `00 80 14` | encoded | `14:8000` | `00:B857` | Stage $06 foreground scenes from the table at $06:88F7. Bank supplied at $00:B85C. |
| `06:8978` | `C8 AC 17` | encoded | `17:ACC8` | `00:B861` | Stage $06 foreground blocks from $06:8966. Bank supplied at $00:B866. |
| `06:89E7` | `60 94 19` | encoded | `19:9460` | `00:B86B` | Stage $06 foreground map definitions from $06:89D5. Bank supplied at $00:B879. |
| `06:8A56` | `81 F2 16` | encoded | `16:F281` | `00:B871` | Stage $06 material table from $06:8A44. Bank supplied at $00:B87F. The raw byte at map index $00AA is $84. |
| `06:8A5F` | `0F FB 16` | encoded | `16:FB0F` | `00:B871` | Stage $09 material table, using the same three-byte stride. |
| `06:8AC5` | `18 83 12` | encoded | `12:8318` | `00:B89C` | Stage $06 background layout from $06:8AB3. Bank supplied at $00:B8A1. |
| `06:8B34` | `00 9B 14` | encoded | `14:9B00` | `00:B8A6` | Stage $06 background scenes from $06:8B22. Bank supplied at $00:B8AB. |
| `06:8BA3` | `D8 C2 17` | encoded | `17:C2D8` | `00:B8B0` | Stage $06 background blocks from $06:8B91. Bank supplied at $00:B8B5. |
| `06:8C12` | `60 94 19` | encoded | `19:9460` | `00:B8BA` | Stage $06 background map definitions from $06:8C00. Bank supplied at $00:B8C2. This stage shares the same address with its foreground. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 08:D62B

Air-dash side probe with a word-sized descriptor index.

```asm
; Source    M   X   Instruction       Interpretation
08:D62B   8  16   STA $2A           ; Save the computed Y offset. The surrounding $08:D60C routine widened X via REP #$11.
08:D62D   8  16   JSR $CB60         ; Call the local entry with D at the player and 16-bit X holding the shape offset.
08:D630   8  16   AND #$3F          ; The caller discards material bits 7 and 6.
08:D632   8  16   CMP #$33          ; Compare the remaining class with $33.
08:D634   8  16   BCS $08:D64E      ; Skip the second probe when the first class is at least $33.
```

### 02:B793

Contrast an actor testing the complete returned byte.

```asm
; Source    M   X   Instruction       Interpretation
02:B793   8   8   STZ $29           ; Reset the horizontal offset.
02:B795   8   8   STZ $2A           ; Reset the vertical offset, placing the sample at the actor origin.
02:B797   8   8   JSL $08CB5C       ; Use the bank-crossing wrapper.
02:B79B   8   8   CMP #$00          ; Test the full byte against zero. No $3F mask is applied.
02:B79D   8   8   BNE $02:B7A4      ; Nonzero skips this auxiliary call.
02:B79F   8   8   JSL $00D919       ; Run the additional helper only for zero material.
02:B7A3   8   8   RTS               ; Return to this actor's caller.
```

### 08:CB5C

Bridge a long call to the local actor probe.

```asm
; Source    M   X   Instruction       Interpretation
08:CB5C   8   8   JSR $CB60         ; Preserve the caller's widths on entry to the common service. This example uses a byte index.
08:CB5F   8   8   RTL               ; Return across banks, with the material in A.
```

### 08:CB60

Bind the actor as a word index and move scratch work to page zero.

```asm
; Source    M   X   Instruction       Interpretation
08:CB60   8  16   PHD               ; Save the caller's actor direct page. Widths shown here follow the dash call.
08:CB61   8  16   PHX               ; Save X at its incoming width. The long wrapper also admits X8.
08:CB62   8  16   PHP               ; Save P above the original X so PLP restores the correct pop width.
08:CB63   8  16   REP #$30          ; Widen both A and the index registers.
08:CB65  16  16   TDC               ; Read the full actor base from D.
08:CB66  16  16   TAX               ; Use that base as the actor index.
08:CB67  16  16   LDA #$0000
08:CB6A  16  16   TCD               ; Install D=$0000 after loading zero.
08:CB6B  16  16   SEP #$20          ; Use byte arithmetic with 16-bit indices.
08:CB6D   8  16   BRA $08:CB76      ; Join the alternate entry after its prologue. Both paths now have D=0 and X=actor.
```

### 08:CB76

Build signed probes and one-based local coordinates.

```asm
; Source    M   X   Instruction       Interpretation
08:CB76   8  16   STZ $01           ; Begin the high byte of the signed horizontal displacement at zero.
08:CB78   8  16   LDA $29,X         ; Read actor +$29 using the newly bound X index.
08:CB7A   8  16   BPL $08:CB7E      ; A nonnegative offset needs no sign fill.
08:CB7C   8  16   DEC $01           ; Use $FF for negative offsets.
08:CB7E   8  16   CLC
08:CB7F   8  16   ADC $05,X         ; Add integer X low, preserving carry for the high byte.
08:CB81   8  16   STA $00           ; Cache sampled X low.
08:CB83   8  16   LDA $06,X
08:CB85   8  16   ADC $01           ; Combine the actor's high byte, sign extension and low-byte carry.
08:CB87   8  16   STA $01           ; Complete sampled X modulo 65536.
08:CB89   8  16   STZ $03           ; Begin the Y sign byte at zero.
08:CB8B   8  16   LDA $2A,X         ; Read actor +$2A.
08:CB8D   8  16   BPL $08:CB91      ; Skip sign fill for a nonnegative offset.
08:CB8F   8  16   DEC $03           ; Sign-extend negative Y.
08:CB91   8  16   CLC
08:CB92   8  16   ADC $08,X         ; Add integer Y low.
08:CB94   8  16   STA $02           ; Save sampled Y low.
08:CB96   8  16   AND #$F0
08:CB98   8  16   STA $0A           ; Align the low Y byte to the top of a 16-pixel tile. AND preserves the carry.
08:CB9A   8  16   LDA $09,X
08:CB9C   8  16   ADC $03           ; Add high Y and the sign byte with carry.
08:CB9E   8  16   STA $03           ; Complete sampled Y.
08:CBA0   8  16   STA $0B           ; Copy high Y into the tile origin.
08:CBA2   8  16   LDA $00
08:CBA4   8  16   AND #$0F
08:CBA6   8  16   INC A
08:CBA7   8  16   STA $0C           ; Save one plus the low four X bits, in the range 1 through 16.
08:CBA9   8  16   LDA $02
08:CBAB   8  16   AND #$0F
08:CBAD   8  16   INC A
08:CBAE   8  16   STA $0E           ; Save the corresponding Y value.
```

### 08:CBB0

Resolve the mutable map word and read one material byte.

```asm
; Source    M   X   Instruction       Interpretation
08:CBB0   8  16   REP #$20          ; Widen A for the scene and map arithmetic.
08:CBB2  16  16   JSR $CC3C         ; Get the foreground offset in X. The directory index is 32 times scene Y plus scene X, each masked to five bits. The result is 512 times the scene ID plus 32 times the tile row plus twice the tile column.
08:CBB5  16  16   LDA $7E2800,X     ; Read the live map word from the scene buffer.
08:CBB9  16  16   TAY               ; Use the full 16-bit word as a byte index without multiplying or masking it.
08:CBBA  16  16   LDA $09C2         ; Fetch the material address word set by the foreground pass.
08:CBBD  16  16   STA $10           ; Write its low two pointer bytes.
08:CBBF  16  16   LDA $09C4         ; Read the bank byte together with the neighboring byte at $09C5.
08:CBC2  16  16   STA $12           ; Only $12 completes the long pointer. $13 is overwritten as well.
08:CBC4  16  16   LDA [$10],Y       ; Read a word at the 24-bit material base plus Y.
08:CBC6  16  16   AND #$00FF        ; Keep the low byte. Classification belongs to each caller.
08:CBC9  16  16   PLP               ; Restore the incoming widths before pulling X.
```

### 08:CBCA

Unwind the stack on the illustrated dash path.

```asm
; Source    M   X   Instruction       Interpretation
08:CBCA   8  16   PLX               ; Restore the original X with the width saved on entry. A narrow caller pulls one byte instead.
08:CBCB   8  16   PLD               ; Restore D. PLX and PLD can change N and Z, so flags need not classify A.
08:CBCC   8  16   RTS               ; Return to the caller or the long-call wrapper. Y was used as scratch.
```

### 00:9E72

Enter the shared two-layer loader.

```asm
; Source    M   X   Instruction       Interpretation
00:9E72   8   8   LDA $1FB5         ; Read the stage setup flag.
00:9E75   8   8   BEQ $00:9E77      ; The relative displacement is zero. Both outcomes reach the same JSR.
00:9E77   8   8   JSR $B83A         ; Call the map loader before the checkpoint camera routine at $00:9E82.
```

### 00:B83A

Prepare foreground pointers and pin the collision table for subsequent probes.

```asm
; Source    M   X   Instruction       Interpretation
00:B83A   8   8   PHP               ; Preserve the incoming status across both layers.
00:B83B   8   8   SEP #$30          ; Select byte arithmetic and byte indices.
00:B83D   8   8   JSR $B9BE         ; Clear both scene directories.
00:B840   8   8   LDA $1FAD         ; Load the stage byte.
00:B843   8   8   ASL A
00:B844   8   8   CLC
00:B845   8   8   ADC $1FAD         ; Add the stage to twice itself, selecting a three-byte entry.
00:B848   8   8   TAX               ; Keep that byte offset in X.
00:B849   8   8   REP #$20          ; Use word loads with an eight-bit index.
00:B84B  16   8   STZ $D6           ; Select offset zero in both output-base tables.
00:B84D  16   8   LDA $8888,X       ; Fetch the foreground layout address.
00:B850  16   8   STA $10           ; Set the first two bytes of the input pointer.
00:B852  16   8   LDA $888A,X
00:B855  16   8   STA $12           ; The low byte becomes its bank. The extra high byte is outside the long pointer.
00:B857  16   8   LDA $88F7,X       ; Fetch the foreground scene-table address.
00:B85A  16   8   STA $18           ; Store the scene address word.
00:B85C  16   8   LDA $88F9,X
00:B85F  16   8   STA $1A           ; Complete the scene pointer in $18-$1A.
00:B861  16   8   LDA $8966,X       ; Fetch the foreground block-table address.
00:B864  16   8   STA $20           ; Store the block address word.
00:B866  16   8   LDA $8968,X
00:B869  16   8   STA $22           ; Complete the block pointer in $20-$22.
00:B86B  16   8   LDA $89D5,X       ; Fetch the separate map-definition address.
00:B86E  16   8   STA $09C5         ; Keep its word at $09C5.
00:B871  16   8   LDA $8A44,X       ; Fetch the foreground collision-table address from $06:8A44 plus 3 times stage.
00:B874  16   8   STA $09C2         ; Install the material-table word read later at $08:CBBA.
00:B877  16   8   SEP #$20          ; Narrow A for the two persistent bank bytes.
00:B879   8   8   LDA $89D7,X
00:B87C   8   8   STA $09C7         ; Complete the map-definition pointer.
00:B87F   8   8   LDA $8A46,X       ; Read the corresponding collision-table bank.
00:B882   8   8   STA $09C4         ; Complete the material pointer at $09C2-$09C4.
00:B885   8   8   JSR $B8CD         ; Expand the foreground. This call returns with both widths set to 16 bits.
```

### 00:B888

Select the background tables without replacing the collision pointer.

```asm
; Source    M   X   Instruction       Interpretation
00:B888  16  16   JSR $B9D5         ; Call the one-instruction return stub.
00:B88B  16  16   SEP #$30          ; Restore byte widths explicitly after foreground expansion.
00:B88D   8   8   LDA $1FAD         ; Reload the stage.
00:B890   8   8   ASL A
00:B891   8   8   CLC
00:B892   8   8   ADC $1FAD         ; Form the three-byte directory offset again.
00:B895   8   8   TAX
00:B896   8   8   REP #$20          ; Widen the accumulator for pointer setup.
00:B898  16   8   INC $D6           ; Advance the output selector by one.
00:B89A  16   8   INC $D6           ; Advance again, selecting the second word of each output table.
00:B89C  16   8   LDA $8AB3,X       ; Read the background layout address.
00:B89F  16   8   STA $10           ; Replace the first two bytes of the scratch layout pointer.
00:B8A1  16   8   LDA $8AB5,X
00:B8A4  16   8   STA $12           ; Supply the layout bank byte.
00:B8A6  16   8   LDA $8B22,X       ; Read the background scene address.
00:B8A9  16   8   STA $18           ; Store it in the shared scene pointer.
00:B8AB  16   8   LDA $8B24,X
00:B8AE  16   8   STA $1A           ; Complete its bank byte.
00:B8B0  16   8   LDA $8B91,X       ; Read the background block address.
00:B8B3  16   8   STA $20           ; Store its address word.
00:B8B5  16   8   LDA $8B93,X
00:B8B8  16   8   STA $22           ; Complete its bank byte.
00:B8BA  16   8   LDA $8C00,X       ; Read the background map-definition word.
00:B8BD  16   8   STA $09C8         ; Keep it separately from the foreground map and collision pointers.
00:B8C0  16   8   SEP #$20          ; Narrow A for a single bank byte.
00:B8C2   8   8   LDA $8C02,X
00:B8C5   8   8   STA $09CA         ; Complete the pointer at $09C8-$09CA.
00:B8C8   8   8   JSR $B8CD         ; Run the same expansion with output selector 2.
```

### 00:B8CB

Restore the outer status after the background expansion.

```asm
; Source    M   X   Instruction       Interpretation
00:B8CB  16  16   PLP               ; The second expansion also returns with both widths at 16 bits.
```

### 00:B8CC

Return to the stage setup call.

```asm
; Source    M   X   Instruction       Interpretation
00:B8CC   8   8   RTS               ; Return with the status originally saved at $00:B83A.
```

### 00:B9BE

Clear two 32 by 32 scene directories.

```asm
; Source    M   X   Instruction       Interpretation
00:B9BE   8   8   REP #$30          ; Work with two-byte stores and 16-bit indices.
00:B9C0  16  16   LDX #$03FE        ; Start at the final even offset of a 1024-byte directory.
00:B9C3  16  16   LDA #$0000
00:B9C6  16  16   STA $7EE800,X     ; Clear one foreground word.
00:B9CA  16  16   STA $7EEC00,X     ; Clear the matching background word.
00:B9CE  16  16   DEX
00:B9CF  16  16   DEX
00:B9D0  16  16   BPL $00:B9C6      ; Repeat after stepping down by two until X wraps below zero.
00:B9D2  16  16   SEP #$30          ; Return to byte widths.
00:B9D4   8   8   RTS               ; Both directories now contain scene ID zero throughout.
```

### 00:B9D5

Observe the intermediate return stub.

```asm
; Source    M   X   Instruction       Interpretation
00:B9D5  16  16   RTS               ; Return without touching registers, data or flags between the two passes.
```

### 00:B8CD

Expand the selected compressed layout to staging RAM.

```asm
; Source    M   X   Instruction       Interpretation
00:B8CD   8   8   REP #$10          ; Keep byte data and widen both index registers.
00:B8CF   8  16   JSR $B978         ; Read the layout through $10, then redirect that pointer to the expanded header.
```

### 00:B978

Decode repeated and ascending runs from the selected layout.

```asm
; Source    M   X   Instruction       Interpretation
00:B978   8  16   LDY #$0000        ; Y indexes input from zero.
00:B97B   8  16   TYX               ; X indexes the decompressed scene bytes from zero.
00:B97C   8  16   LDA [$10],Y
00:B97E   8  16   STA $7EF000       ; Copy the directory width.
00:B982   8  16   INY
00:B983   8  16   LDA [$10],Y
00:B985   8  16   STA $7EF001       ; Copy its height.
00:B989   8  16   INY
00:B98A   8  16   LDA [$10],Y
00:B98C   8  16   STA $7EF002       ; Copy the number of stored scenes.
00:B990   8  16   INY
00:B991   8  16   LDA [$10],Y       ; Read a run control byte.
00:B993   8  16   CMP #$FF
00:B995   8  16   BEQ $00:B9B1      ; Stop on $FF before fetching a seed.
00:B997   8  16   STA $01           ; Preserve the original control byte for testing bit 7.
00:B999   8  16   AND #$7F          ; Keep the low seven bits as the output count.
00:B99B   8  16   STA $00           ; The decrement below is an eight-bit countdown.
00:B99D   8  16   INY
00:B99E   8  16   LDA [$10],Y       ; Read the starting scene ID for this run.
00:B9A0   8  16   INY
00:B9A1   8  16   STA $7EF003,X     ; Emit the current ID after the three-byte header.
00:B9A5   8  16   BIT $01           ; BIT uses the control byte's sign independently of the output value.
00:B9A7   8  16   BMI $00:B9AA      ; A set high bit repeats the same scene.
00:B9A9   8  16   INC A             ; Otherwise increment the scene ID modulo 256.
00:B9AA   8  16   INX               ; Advance to the next output byte.
00:B9AB   8  16   DEC $00           ; Count the byte just written.
00:B9AD   8  16   BNE $00:B9A1      ; Continue until the byte counter reaches zero.
00:B9AF   8  16   BRA $00:B991      ; Fetch the next control byte.
```

### 00:B9B1

Replace the input pointer with the expanded layout.

```asm
; Source    M   X   Instruction       Interpretation
00:B9B1   8  16   LDA #$00
00:B9B3   8  16   STA $10           ; Write low address byte $00.
00:B9B5   8  16   LDA #$F0
00:B9B7   8  16   STA $11           ; Write high address byte $F0.
00:B9B9   8  16   LDA #$7E
00:B9BB   8  16   STA $12           ; Use bank $7E, yielding $7E:F000.
00:B9BD   8  16   RTS               ; Return with A8 and X16 unchanged as widths.
```

### 00:B8D2

Copy compact rows into a directory with a 32-byte stride.

```asm
; Source    M   X   Instruction       Interpretation
00:B8D2   8  16   LDY #$0000        ; Restart the source index on the expanded header.
00:B8D5   8  16   LDA [$10],Y
00:B8D7   8  16   STA $00           ; Save width in scenes.
00:B8D9   8  16   INY
00:B8DA   8  16   LDA [$10],Y
00:B8DC   8  16   STA $01           ; Save height in scenes.
00:B8DE   8  16   INY
00:B8DF   8  16   INY               ; Skip the scene count for this copy. The next byte is the first scene ID.
00:B8E0   8  16   LDA #$00
00:B8E2   8  16   XBA               ; Zero the hidden high byte of A before transferring the layer selector to X16.
00:B8E3   8  16   LDA $D6           ; Load 0 for foreground or 2 for background.
00:B8E5   8  16   TAX
00:B8E6   8  16   LDA $8880,X       ; Read the directory displacement from bank $06.
00:B8E9   8  16   STA $04           ; Save its low byte.
00:B8EB   8  16   LDA $8881,X
00:B8EE   8  16   STA $05           ; Complete the row displacement. The two values are $0000 and $0400.
00:B8F0   8  16   LDX $04           ; Start this row at the selected directory base plus row times 32.
00:B8F2   8  16   LDA $00
00:B8F4   8  16   STA $02           ; Reset the remaining columns to the original width.
00:B8F6   8  16   LDA [$10],Y       ; Read the next expanded scene ID.
00:B8F8   8  16   STA $7EE800,X     ; Write one directory byte at $7E:E800 plus X.
00:B8FC   8  16   INY
00:B8FD   8  16   INX
00:B8FE   8  16   DEC $02           ; Count one column.
00:B900   8  16   BNE $00:B8F6      ; Repeat until the entire source row has been copied.
00:B902   8  16   LDA $04
00:B904   8  16   CLC
00:B905   8  16   ADC #$20          ; Advance the row base by 32 bytes regardless of layout width.
00:B907   8  16   STA $04           ; Store its low byte.
00:B909   8  16   LDA $05
00:B90B   8  16   ADC #$00          ; Propagate the carry into the high byte.
00:B90D   8  16   STA $05           ; Store the next row's high byte.
00:B90F   8  16   DEC $01           ; Count one row.
00:B911   8  16   BNE $00:B8F0      ; Restart the column loop for any remaining row.
```

### 00:B913

Select the base for expanded 16 by 16 map-word grids.

```asm
; Source    M   X   Instruction       Interpretation
00:B913   8  16   REP #$30          ; Use word operations for indices, counters and map entries.
00:B915  16  16   LDY #$0002        ; Revisit header byte 2.
00:B918  16  16   LDA [$10],Y
00:B91A  16  16   AND #$00FF        ; Discard the overlapping first scene ID.
00:B91D  16  16   STA $00           ; Count every stored scene, independent of the number of directory cells.
00:B91F  16  16   LDA $D6           ; Use the same layer selector as for the directory.
00:B921  16  16   TAX
00:B922  16  16   LDA $8884,X       ; Read the word displacement $0000 or $7E00 from $06:8884 plus X.
00:B925  16  16   TAX               ; Set the first output offset relative to $7E:2800.
00:B926  16  16   LDY #$0000        ; Start at the first 128-byte scene definition.
```

### 00:B929

Set an eight-by-eight block loop for each scene.

```asm
; Source    M   X   Instruction       Interpretation
00:B929  16  16   PHY               ; Save the source offset of this scene on the stack.
00:B92A  16  16   LDA #$0008
00:B92D  16  16   STA $02           ; Initialize eight block rows.
00:B92F  16  16   LDA #$0008
00:B932  16  16   STA $04           ; Initialize eight block columns for this row.
```

### 00:B934

Expand one block to four map words in row order.

```asm
; Source    M   X   Instruction       Interpretation
00:B934  16  16   PHY               ; Preserve the scene-table cursor while Y indexes a block.
00:B935  16  16   LDA [$18],Y       ; Read a 16-bit block number.
00:B937  16  16   ASL A
00:B938  16  16   ASL A
00:B939  16  16   ASL A             ; Three shifts scale the block number by eight bytes.
00:B93A  16  16   TAY
00:B93B  16  16   LDA [$20],Y       ; Read the upper-left map word through the block pointer.
00:B93D  16  16   STA $7E2800,X     ; Write the first map word.
00:B941  16  16   INY
00:B942  16  16   INY
00:B943  16  16   LDA [$20],Y
00:B945  16  16   STA $7E2802,X     ; Place the upper-right word two bytes to the right.
00:B949  16  16   INY
00:B94A  16  16   INY
00:B94B  16  16   LDA [$20],Y
00:B94D  16  16   STA $7E2820,X     ; Place the lower-left word one 32-byte map row below.
00:B951  16  16   INY
00:B952  16  16   INY
00:B953  16  16   LDA [$20],Y
00:B955  16  16   STA $7E2822,X     ; Place the lower-right word at offset $22.
```

### 00:B959

Advance source and output cursors, then repeat by column, row and scene.

```asm
; Source    M   X   Instruction       Interpretation
00:B959  16  16   PLY               ; Recover the scene cursor, then advance by one two-byte block number.
00:B95A  16  16   INY
00:B95B  16  16   INY
00:B95C  16  16   INX               ; Four increments move X beyond this pair of map columns.
00:B95D  16  16   INX
00:B95E  16  16   INX
00:B95F  16  16   INX
00:B960  16  16   DEC $04           ; Count one completed block.
00:B962  16  16   BNE $00:B934      ; Read the next block in this row.
00:B964  16  16   TXA
00:B965  16  16   CLC               ; Clear carry for the additional row stride.
00:B966  16  16   ADC #$0020        ; Skip the second map row, already populated through the +$20 and +$22 writes.
00:B969  16  16   TAX               ; The next block row begins 64 bytes after the previous one.
00:B96A  16  16   DEC $02           ; Count one block row.
00:B96C  16  16   BNE $00:B92F      ; Start another row if fewer than eight rows are complete.
00:B96E  16  16   PLA               ; Recover the previous scene's input start in A.
00:B96F  16  16   ADC #$0080        ; Advance by 128 bytes. Carry comes from the preceding row-base addition, which does not overflow on the checked tables.
00:B972  16  16   TAY               ; Install the next scene source offset.
00:B973  16  16   DEC $00           ; Count a full 512-byte output scene.
00:B975  16  16   BNE $00:B929      ; Continue for the remaining stored scenes.
00:B977  16  16   RTS               ; Return with word-sized accumulator and indices.
```

## Sources

- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `docs/parity/native-code/x2/x2-terrain-slopes.md`
- `docs/parity/native-code/x2/x2-air-dash.md`
- `docs/parity/native-code/x2/x2-speed-burner.md`

## Open questions

- The sample uses the initial stage tables. Later map writes and frame-specific probe positions require runtime evidence. D=$0000 for loading and DBR=$06 are caller assumptions consistent with the scratch use, table addresses and $00:8038-$803B startup bank selection.
- Two initial stage $09 map words deserve special care. The lower-left word of the final block in scenes 26 and 49 is $04FE at $15:C6C4 and $0BFE at $15:C88C respectively. These slots cover tiles beginning at (1760,2032) and (1760,3824). Adding the unmasked words to $16:FB0F yields $17:000D and $17:070D, outside the ROM window. No static material value, runtime access or persistence of those cells is established.
- MMXCore.LoadLayout iterates zero times for a run with low seven bits clear. The CPU writes first and decrements a byte, which would give 256 writes. No such command occurred in the 26 streams checked. This distinction does not establish a defect on those stages.
