# X2 — Installer terrain patches, breakable receivers and destruction slots

X2 USA SHA-1 637079014421563283CDED6AEAA0604597B2E33C. Stage 05 event $39 has ten placed routes with 27 block starts and 42 movement records. The controller clears a 3 by 3 foreground footprint on pickup and writes a 3 by 3 patch on installation. It also requests a separate receiver for each breakable installation. Failure to obtain a receiver does not prevent the patch. Only a destroyed installed receiver calls the terrain clear on the hit path. The moving body and receiver share a bounded debris loop. Widths follow byte slot dispatch and local REP and SEP changes. Route tables use the ordinary DBR $06, while the terrain helper explicitly selects $04.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Installer slot direct page | +$0B | 1 | Bit 7 selects the installed receiver. The ten stage 05 placements use ordinary ordinal values 0 through 9, with no local bounds check. | `2A:C807`, `2A:C809`, `2A:C832`, `2A:C87D`, `2A:CB09` |
| Installer slot direct page | +$01 | 1 | Lifetime byte offset. Zero initializes, two updates and four retires. A final installer chooses retirement even if detached allocation fails. | `2A:C80E`, `2A:C9C3`, `2A:CABB`, `2A:CA03` |
| Installer slot direct page | +$02 | 1 | Action byte offset. The eight words begin at $2A:C8DC. The 42 authored movement commands use only $02, $04 and $08. Pause and locking use $0A and $0C. | `2A:C894`, `2A:C896`, `2A:CA35`, `2A:CA8B`, `2A:CAE3`, `2A:CAEA` |
| Installer slot direct page | +$03 | 1 | Action step. A new movement, pause or lock resets the byte to zero. | `2A:CA37`, `2A:CA8D`, `2A:CAE5`, `2A:CAEC`, `2A:C99D`, `2A:C99F` |
| Installer slot direct page | +$05 | 2 | Integer X from the stream. Handoff resets the previous X at +$22. The integer copy helper does not copy fractional position. | `2A:C83E`, `2A:CA6E`, `2A:CA70`, `08:E2D6` |
| Installer slot direct page | +$08 | 2 | Integer Y after removing bit 15. Handoff resets previous Y at +$24. | `2A:C84D`, `2A:CA7F`, `2A:CA81`, `08:E2DB` |
| Installer slot direct page | +$27 | 1 | Route health initialized once to 20 and copied to the receiver on successful allocation. A later block header does not refill the moving slot. | `2A:C825`, `2A:CB10`, `2A:CB12` |
| Installer slot direct page | +$33 | 2 | Current movement target word in integer pixels, loaded immediately after a movement byte. | `2A:CA3B`, `2A:CA3E`, `2A:CA9D`, `2A:CAA0` |
| Installer slot direct page | +$36 | 1 | Nonzero enables weapon processing and requests a receiver at installation. Bit 15 of the encoded Y drives the flag. | `2A:C821`, `2A:C848`, `2A:C899`, `2A:CA4B`, `2A:CA54`, `2A:CA7A`, `2A:CAB2` |
| Installer slot direct page | +$37 | 2 | Byte displacement from $06:D182. Initial header adds four, a movement adds three and replacement consumes one delimiter plus the next seven bytes. | `2A:C85C`, `2A:CA2C`, `2A:CA45`, `2A:CA4A`, `2A:CAA4`, `2A:CAA7`, `2A:CAD6` |
| LoROM DBR $06 | $D16E | 20 | Ten unsigned player X thresholds. Compare against integer X with equality still waiting. Ordinals four and five share threshold $0A88. | `2A:C8F3`, `2A:C8F5`, `2A:C8F8`, `2A:C8FD` |
| LoROM DBR $06 | $D182 | 20 | Ten little-endian offsets from this same base. The first is $0014 and the last is $010E. Streams occupy $D196 through $D29A inclusive. The actual block counts by ordinal are 5, 5, 2, 2, 1, 2, 7, 1, 1, 1. | `2A:C837`, `2A:C83B`, `2A:CA2C`, `2A:CA2E`, `2A:CA6B` |
| LoROM DBR $06 | $D196 | 261 | Variable streams. Each block has X and flagged Y words, one or more three-byte command and target pairs, then zero for another block or $80 to finish. Five of 27 blocks have the flag. Only route 3 also has a flagged nonfinal block. | `2A:C83B`, `2A:C843`, `2A:CA2E`, `2A:CA31`, `2A:CA33`, `2A:CA3B`, `2A:CA75`, `2A:CA88`, `2A:CA9D` |
| Low WRAM | $002C | 4 | Two little-endian world anchor words, X then Y. These absolute addresses survive the terrain helper's direct page change. The moving contact byte +$2C belongs to the slot instead. | `2A:C840`, `2A:C84F`, `2A:CA5A`, `2A:CA5F`, `2A:CA72`, `2A:CA83`, `2A:CA09`, `2A:CA0E`, `2A:A896`, `2A:A89F` |
| LoROM DBR $04 | $DE2E | 2 | Stage 05 directory displacement $008E relative to $04:DE24. The pointer subtable starts at $04:DEB2. Only the words at +2 and +4 are used here. | `2A:A82C`, `2A:A82F`, `2A:A833` |
| LoROM DBR $04 | $E367 | 29 | Clearing recipe. Header one, three seven-byte descriptors, zero terminator and one shared three-word payload at +$17. All nine writes are zero. A signed X offset of -16, 0 or +16 pairs with an initial Y offset of -16. | `2A:A833`, `2A:A84F`, `2A:A875`, `2A:A893`, `2A:A89C`, `2A:A8A5`, `2A:A8A8`, `2A:A8C2`, `2A:A8C4` |
| LoROM DBR $04 | $E384 | 41 | Installation recipe. Same three columns, but relative payload offsets $17, $1D and $23 select separate three-word sequences. All nine map words are distinct and nonzero. | `2A:A833`, `2A:A875`, `2A:A87A`, `2A:A8A5`, `2A:A8A8`, `2A:A8C2`, `2A:A8C4` |
| Low WRAM | $0D18 | 960 | 15 ordinary slots at stride $40, last base $1098. A zero initial word admits the separate $39/$80 receiver. No owner pointer is written by this constructor. | `00:DAE7`, `00:DAEA`, `00:DAF1`, `00:DAF5`, `2A:CAFF`, `2A:CB04`, `2A:CB09`, `2A:CB12` |
| Low WRAM | $1818 | 1280 | 40 effect slots at stride $20, last base $1CF8. ID $37 at +$0A uses a subtype at +$0B. With n successful allocations there are min(n,7) random draws. Subtype $95 needs all eight successes. | `00:DA99`, `00:DAA3`, `00:DAA7`, `2A:CB23`, `2A:CB27`, `2A:CB2E`, `2A:CB36`, `2A:CB3B`, `2A:CB46`, `2A:CB57` |
| Low WRAM | $0A03 | 2 | Two contact bytes combined by OR. If both low bits are present while the resulting action is nonzero, the moving body requests raw damage $7F at $09FE. | `2A:C8BF`, `2A:C8C3`, `2A:C8C6`, `2A:C8C9`, `2A:C8CB`, `2A:C8D1`, `2A:C8D4` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:FC00` | `77 FD` | `00` | `00:FD77` | `00:D225` | Event $39 indexes the word table at $00:FB8E in the scheduler program bank. |
| `00:FD78` | `07 C8 2A` | encoded | `2A:C807` | `00:FD77` | Shared event entry for the moving body and installed receiver. |
| `2A:C813` | `19 C8` | `2A` | `2A:C819` | `2A:C810` | Moving lifetime slot at byte offset $00. |
| `2A:C815` | `7B C8` | `2A` | `2A:C87B` | `2A:C810` | Moving lifetime slot at byte offset $02. |
| `2A:C817` | `BF C9` | `2A` | `2A:C9BF` | `2A:C810` | Moving lifetime slot at byte offset $04. |
| `2A:C8DC` | `EC C8` | `2A` | `2A:C8EC` | `2A:C896` | Action $00 tests the route threshold. |
| `2A:C8E8` | `9B C9` | `2A` | `2A:C99B` | `2A:C896` | Action $0C handles locking. |
| `2A:C86F` | `11 A8 2A` | encoded | `2A:A811` | `2A:C86E` | Dispatch patch 1 for the first block before the threshold check. |
| `2A:C8D5` | `E4 DB 08` | encoded | `08:DBE4` | `2A:C8D4` | Forward the raw damage byte after both contact bits have been established. |
| `2A:C8B0` | `1E CB` | `2A` | `2A:CB1E` | `2A:C8AF` | Moving-body destruction uses the shared fragment loop. |
| `2A:C9C8` | `CE C9` | `2A` | `2A:C9CE` | `2A:C9C5` | Installed lifetime slot at byte offset $00. |
| `2A:C9CA` | `F0 C9` | `2A` | `2A:C9F0` | `2A:C9C5` | Installed lifetime slot at byte offset $02. |
| `2A:C9CC` | `BF C9` | `2A` | `2A:C9BF` | `2A:C9C5` | Installed lifetime slot at byte offset $04. |
| `2A:CA16` | `11 A8 2A` | encoded | `2A:A811` | `2A:CA15` | Remove the installed terrain footprint on destruction. |
| `2A:CA20` | `1E CB` | `2A` | `2A:CB1E` | `2A:CA1F` | Use the same fragment loop as the moving body. |
| `2A:CA51` | `F9 CA` | `2A` | `2A:CAF9` | `2A:CA50` | Intermediate breakable installation. |
| `2A:CAB7` | `F9 CA` | `2A` | `2A:CAF9` | `2A:CAB6` | Final breakable installation uses the same allocator. |
| `2A:CA67` | `11 A8 2A` | encoded | `2A:A811` | `2A:CA66` | Install the old footprint before relocating the moving body. |
| `2A:CAAE` | `11 A8 2A` | encoded | `2A:A811` | `2A:CAAD` | Clear the next source after relocating the body. |
| `2A:CACE` | `11 A8 2A` | encoded | `2A:A811` | `2A:CACD` | Install the final footprint after selecting retirement. |
| `2A:CAFA` | `E5 DA 00` | encoded | `00:DAE5` | `2A:CAF9` | Ordinary event-pool allocation. |
| `2A:CB0D` | `C9 E2 08` | encoded | `08:E2C9` | `2A:CB0C` | Copy two display-related bytes. |
| `2A:CB18` | `D4 E2 08` | encoded | `08:E2D4` | `2A:CB17` | Copy integer position without subpixel bytes or a persistent owner link. |
| `2A:CB24` | `97 DA 00` | encoded | `00:DA97` | `2A:CB23` | Scan the effect pool separately from the event receiver pool. |
| `2A:CB3C` | `42 CB 08` | encoded | `08:CB42` | `2A:CB3B` | Random draw for a successful nonfinal allocation. |
| `2A:CB51` | `D4 E2 08` | encoded | `08:E2D4` | `2A:CB50` | Reuse word coordinate copying for fragments. |
| `04:DEB4` | `67 E3` | `04` | `04:E367` | `2A:A833` | Stage 05 patch 1. The stage offset plus two selects this absolute word pointer in DBR $04. |
| `04:DEB6` | `84 E3` | `04` | `04:E384` | `2A:A833` | Stage 05 patch 2. The stage offset plus four selects this absolute word pointer in DBR $04. |
| `2A:A8B4` | `28 CC 08` | encoded | `08:CC28` | `2A:A8B3` | Foreground coordinate conversion for both Installer recipes. |
| `2A:A8C9` | `EF A8` | `2A` | `2A:A8EF` | `2A:A8C8` | After-write helper cannot suppress the preceding map store. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:D21B

Dispatch the stage event.

```asm
; Source    M   X   Instruction       Interpretation
00:D21B  16   8   SEP #$20          ; Narrow A after position snapshots on the normal path.
00:D21D   8   8   LDA #$80
00:D21F   8   8   TRB $0E           ; Clear slot flag bit 7.
00:D221   8   8   LDA $0A           ; Read the event ID.
00:D223   8   8   ASL A             ; Double $39 for a byte offset of $72.
00:D224   8   8   TAX
00:D225   8   8   JMP ($FB8E,X)     ; Use the word at $00:FC00.
```

### 00:FD77

Enter bank $2A.

```asm
; Source    M   X   Instruction       Interpretation
00:FD77   8   8   JSL $2AC807       ; Long call to the shared Installer handler.
00:FD7B   8   8   RTS
```

### 2A:C807

Separate the placed body from generated receivers.

```asm
; Source    M   X   Instruction       Interpretation
2A:C807   8   8   LDA $0B           ; Read subtype.
2A:C809   8   8   BPL $2A:C80E      ; A clear sign bit selects ordinary placement.
2A:C80B   8   8   JMP $C9C3         ; Bit 7 set selects the installed path. The child constructor uses $80.
```

### 2A:C80E

Dispatch a moving body.

```asm
; Source    M   X   Instruction       Interpretation
2A:C80E   8   8   LDX $01           ; Load a lifetime byte that is already a table offset.
2A:C810   8   8   JMP ($C813,X)     ; Select initialization, update or retirement.
```

### 2A:C819

Load a route header and establish the first terrain anchor.

```asm
; Source    M   X   Instruction       Interpretation
2A:C819   8   8   JSL $00DA22       ; Initialize the event slot.
2A:C81D   8   8   LDA #$04
2A:C81F   8   8   STA $12           ; Set the status byte to four.
2A:C821   8   8   STZ $36           ; Clear the receiver flag.
2A:C823   8   8   LDA #$14
2A:C825   8   8   STA $27           ; Seed HP with 20 once for the route.
2A:C827   8   8   REP #$30          ; Widen A and both indices.
2A:C829  16  16   STZ $37           ; Clear the two-byte cursor.
2A:C82B  16  16   LDA #$0040
2A:C82E  16  16   STA $1E           ; Set gravity to $0040 in 8.8 units.
2A:C830  16  16   LDA $0B
2A:C832  16  16   AND #$007F        ; Keep only the route ordinal.
2A:C835  16  16   ASL A             ; Double to index a word table.
2A:C836  16  16   TAX
2A:C837  16  16   LDA $D182,X       ; Read a displacement from $06:D182.
2A:C83A  16  16   TAX
2A:C83B  16  16   LDA $D182,X       ; Reuse the same base with that displacement to obtain starting X.
2A:C83E  16  16   STA $05           ; Replace slot X.
2A:C840  16  16   STA $002C         ; Set the horizontal patch anchor.
2A:C843  16  16   LDA $D184,X
2A:C846  16  16   BPL $2A:C84A      ; Bit 15 of Y identifies a breakable block.
2A:C848  16  16   INC $36           ; Word INC overlaps the zeroed low cursor byte. The flag becomes one.
2A:C84A  16  16   AND #$7FFF        ; Remove the flag before storing Y.
2A:C84D  16  16   STA $08           ; Replace slot Y.
2A:C84F  16  16   STA $002E         ; Set the vertical patch anchor.
2A:C852  16  16   LDA #$D164
2A:C855  16  16   STA $20           ; Set descriptor address $D164.
2A:C857  16  16   TXA
2A:C858  16  16   CLC
2A:C859  16  16   ADC #$0004        ; Skip the two coordinate words.
2A:C85C  16  16   STA $37           ; Store the first movement cursor.
```

### 2A:C85E

Clear the source before waiting for the player.

```asm
; Source    M   X   Instruction       Interpretation
2A:C85E  16  16   SEP #$30          ; Return to byte registers.
2A:C860   8   8   LDA $36
2A:C862   8   8   BEQ $2A:C86C      ; A solid block keeps its attributes.
2A:C864   8   8   LDA $11
2A:C866   8   8   AND #$F1
2A:C868   8   8   ORA #$0A
2A:C86A   8   8   STA $11           ; Replace bits 1 through 3 with $0A for a breakable block.
2A:C86C   8   8   LDA #$01
2A:C86E   8   8   JSL $2AA811       ; Invoke stage 05 patch 1 at the start position.
2A:C872   8   8   LDA #$00
2A:C874   8   8   JSR $CAEF         ; Select the first animation.
2A:C877   8   8   JML $00D859       ; Transfer to presentation.
```

### 2A:C87B

Retire the first seven body patterns at the exit boundary.

```asm
; Source    M   X   Instruction       Interpretation
2A:C87B   8   8   LDA $0B
2A:C87D   8   8   CMP #$07
2A:C87F   8   8   BCS $2A:C88A      ; Subtypes 7 through 9 bypass this gate.
2A:C881   8   8   JSR $CB5C         ; Compare player X against $0E20.
2A:C884   8   8   BCC $2A:C88A      ; A smaller X permits this turn.
2A:C886   8   8   JML $00DB5C       ; Equality or greater retires immediately.
```

### 2A:CB5C

Compare the player coordinate as an unsigned word.

```asm
; Source    M   X   Instruction       Interpretation
2A:CB5C   8   8   REP #$20          ; Widen A.
2A:CB5E  16   8   LDA $09DD
2A:CB61  16   8   CMP #$0E20        ; Return carry set for X at least 3616.
2A:CB64  16   8   SEP #$20          ; Restore byte A without changing carry.
2A:CB66   8   8   RTS
```

### 2A:C88A

Contact precedes route processing. Damage is evaluated on the resulting block.

```asm
; Source    M   X   Instruction       Interpretation
2A:C88A   8   8   STZ $2C           ; Clear contact byte.
2A:C88C   8   8   JSL $08CC7F       ; Enter the common terrain helper.
2A:C890   8   8   JSL $08D651       ; Process player contact.
2A:C894   8   8   LDX $02
2A:C896   8   8   JSR ($C8DC,X)     ; Call the action selected by the current byte offset.
2A:C899   8   8   LDA $36           ; Read the breakable flag after the action returns.
2A:C89B   8   8   BEQ $2A:C8B6      ; Skip the weapon call for a solid block.
2A:C89D   8   8   JSL $08D79A       ; Evaluate weapon hits.
2A:C8A1   8   8   BEQ $2A:C8B6      ; Zero takes the ordinary continuation.
2A:C8A3   8   8   BPL $2A:C8B6      ; A positive result also avoids the destruction path.
2A:C8A5   8   8   LDA #$04
2A:C8A7   8   8   STA $01           ; A negative result selects retirement.
2A:C8A9   8   8   LDA #$01
2A:C8AB   8   8   JSL $08DFF5       ; Invoke the destruction helper.
2A:C8AF   8   8   JSR $CB1E         ; Allocate fragments without another terrain call here.
2A:C8B2   8   8   JML $08E0F0       ; Exit through the common effect path.
```

### 2A:C8B6

Gate the high-damage request on the merged contact flags.

```asm
; Source    M   X   Instruction       Interpretation
2A:C8B6   8   8   LDA $2C
2A:C8B8   8   8   LSR A
2A:C8B9   8   8   BCC $2A:C8BF      ; Skip the extra correction when local bit 0 is clear.
2A:C8BB   8   8   JSL $08CD2E       ; Run the extra contact correction.
2A:C8BF   8   8   LDA $02
2A:C8C1   8   8   BEQ $2A:C8D8      ; A zero action bypasses the check.
2A:C8C3   8   8   LDA $0A03
2A:C8C6   8   8   ORA $0A04         ; Combine the two player contact bytes before masking.
2A:C8C9   8   8   AND #$03
2A:C8CB   8   8   CMP #$03
2A:C8CD   8   8   BNE $2A:C8D8      ; Only a combined low mask of three passes. The two bits may come from different bytes.
2A:C8CF   8   8   LDA #$7F
2A:C8D1   8   8   STA $09FE         ; Write the raw damage request $7F.
2A:C8D4   8   8   JSL $08DBE4       ; Pass the request to the common player damage service.
2A:C8D8   8   8   JML $00D859       ; Continue to presentation.
```

### 2A:C8EC

Require strict player passage before consuming the first movement record.

```asm
; Source    M   X   Instruction       Interpretation
2A:C8EC   8   8   REP #$20          ; Use word A and byte X.
2A:C8EE  16   8   LDA $0B
2A:C8F0  16   8   AND #$007F        ; Mask the subtype to seven bits.
2A:C8F3  16   8   ASL A
2A:C8F4  16   8   TAX
2A:C8F5  16   8   LDA $D16E,X       ; Read the threshold at $06:D16E plus twice the route.
2A:C8F8  16   8   CMP $09DD
2A:C8FB  16   8   SEP #$20
2A:C8FD   8   8   BCS $2A:C902      ; Carry set includes equality and goes to the return.
2A:C8FF   8   8   JMP $CA2A         ; Consume a command when player X is larger.
```

### 2A:C902

Stay in the waiting state.

```asm
; Source    M   X   Instruction       Interpretation
2A:C902   8   8   RTS               ; Return to the active action caller without changing the cursor.
```

### 2A:C99B

Begin locking after the final movement of this block.

```asm
; Source    M   X   Instruction       Interpretation
2A:C99B   8   8   LDX $03
2A:C99D   8   8   BNE $2A:C9B0      ; Nonzero step tests the marker.
2A:C99F   8   8   INC $03           ; Advance the step.
2A:C9A1   8   8   LDA $0E
2A:C9A3   8   8   BEQ $2A:C9AB      ; Skip feedback if the visibility byte is zero.
2A:C9A5   8   8   LDA #$33
2A:C9A7   8   8   JSL $00851E       ; Invoke the feedback helper.
2A:C9AB   8   8   LDA #$01
2A:C9AD   8   8   JMP $CAEF         ; Select the locking animation.
```

### 2A:C9B0

A terminal marker consumes the installation delimiter.

```asm
; Source    M   X   Instruction       Interpretation
2A:C9B0   8   8   LDA $0F
2A:C9B2   8   8   BPL $2A:C9BC      ; With marker bit 7 clear, continue animation.
2A:C9B4   8   8   LDA #$00
2A:C9B6   8   8   JSR $CAEF         ; Reset the animation selector.
2A:C9B9   8   8   JMP $CA2A         ; Enter the stream reader at the byte after the last movement.
```

### 2A:C9BF

Retire the installed or moving slot.

```asm
; Source    M   X   Instruction       Interpretation
2A:C9BF   8   8   JML $00DB5C       ; Both lifetime tables end at the same long jump.
```

### 2A:C9C3

Dispatch a receiver by its own lifetime.

```asm
; Source    M   X   Instruction       Interpretation
2A:C9C3   8   8   LDX $01           ; Read the new slot's lifetime.
2A:C9C5   8   8   JMP ($C9C8,X)     ; The three-word table is independent of the moving body's table.
```

### 2A:C9CE

Initialize the installed receiver without another HP seed.

```asm
; Source    M   X   Instruction       Interpretation
2A:C9CE   8   8   JSL $00DA22       ; Common initialization does not overwrite +$27.
2A:C9D2   8   8   LDA $11
2A:C9D4   8   8   AND #$F1
2A:C9D6   8   8   ORA #$0A
2A:C9D8   8   8   STA $11           ; Apply the breakable attribute bits.
2A:C9DA   8   8   LDA #$04
2A:C9DC   8   8   STA $12           ; Set status four.
2A:C9DE   8   8   REP #$20
2A:C9E0  16   8   LDA #$D164
2A:C9E3  16   8   STA $20           ; Install descriptor $D164 using word A.
2A:C9E5  16   8   SEP #$20
2A:C9E7   8   8   LDA #$00
2A:C9E9   8   8   JSR $CAEF         ; Select animation zero.
2A:C9EC   8   8   JML $00D859       ; Continue to presentation.
```

### 2A:C9F0

Check the exit for every installed receiver.

```asm
; Source    M   X   Instruction       Interpretation
2A:C9F0   8   8   JSR $CB5C         ; Compare player X to $0E20 regardless of the original route number.
2A:C9F3   8   8   BCC $2A:C9F9      ; Below the boundary, test weapons.
2A:C9F5   8   8   JML $00DB5C       ; Otherwise retire without a terrain-clear request.
```

### 2A:C9F9

Only a lethal receiver result clears the installed footprint.

```asm
; Source    M   X   Instruction       Interpretation
2A:C9F9   8   8   JSL $08D79A       ; Request weapon contact.
2A:C9FD   8   8   BEQ $2A:CA26      ; Skip destructive work on zero.
2A:C9FF   8   8   BPL $2A:CA26      ; Positive results also retain the footprint.
2A:CA01   8   8   LDA #$04
2A:CA03   8   8   STA $01           ; Select retirement on a negative result.
2A:CA05   8   8   REP #$20
2A:CA07  16   8   LDA $05
2A:CA09  16   8   STA $002C         ; Anchor X at the installed receiver.
2A:CA0C  16   8   LDA $08
2A:CA0E  16   8   STA $002E         ; Anchor Y at the installed receiver.
2A:CA11  16   8   SEP #$20
2A:CA13   8   8   LDA #$01
2A:CA15   8   8   JSL $2AA811       ; Call patch 1 before generating effects.
2A:CA19   8   8   LDA #$01
2A:CA1B   8   8   JSL $08DFF5       ; Invoke the destruction helper.
2A:CA1F   8   8   JSR $CB1E         ; Request debris.
2A:CA22   8   8   JML $08E0F0       ; Tail-call the remaining effect handler.
```

### 2A:CA26

Keep an undestroyed receiver.

```asm
; Source    M   X   Instruction       Interpretation
2A:CA26   8   8   JML $00D859       ; Resume presentation.
```

### 2A:CA2A

Consume a movement record or a one-byte delimiter.

```asm
; Source    M   X   Instruction       Interpretation
2A:CA2A   8   8   REP #$10          ; Widen only X and Y for the stream index.
2A:CA2C   8  16   LDX $37           ; Load the two-byte displacement.
2A:CA2E   8  16   LDA $D182,X       ; Read the command byte in DBR $06.
2A:CA31   8  16   BMI $2A:CAB2      ; A negative command selects final installation. The observed terminator is $80.
2A:CA33   8  16   BEQ $2A:CA4A      ; A zero byte selects replacement.
2A:CA35   8  16   STA $02           ; Other commands are unscaled action offsets.
2A:CA37   8  16   STZ $03           ; Reset the action step.
2A:CA39   8  16   REP #$20
2A:CA3B  16  16   LDA $D183,X       ; Read the target word after the command.
2A:CA3E  16  16   STA $33           ; Store that target.
2A:CA40  16  16   TXA
2A:CA41  16  16   CLC
2A:CA42  16  16   ADC #$0003        ; Advance by one byte and one word.
2A:CA45  16  16   STA $37           ; Save the updated displacement.
2A:CA47  16  16   SEP #$30          ; Restore byte registers.
2A:CA49   8   8   RTS
```

### 2A:CA4A

Install the old block before resetting the source for its replacement.

```asm
; Source    M   X   Instruction       Interpretation
2A:CA4A   8  16   INX               ; Skip the zero delimiter.
2A:CA4B   8  16   LDA $36
2A:CA4D   8  16   BEQ $2A:CA54      ; A solid block needs no separate receiver.
2A:CA4F   8  16   PHX               ; Save the next header index.
2A:CA50   8  16   JSR $CAF9         ; Try to detach a breakable receiver.
2A:CA53   8  16   PLX               ; Recover the index even on allocation failure.
2A:CA54   8  16   STZ $36           ; Reset the low flag byte.
2A:CA56   8  16   REP #$20
2A:CA58  16  16   LDA $05
2A:CA5A  16  16   STA $002C         ; Set the old X anchor.
2A:CA5D  16  16   LDA $08
2A:CA5F  16  16   STA $002E         ; Set the old Y anchor.
2A:CA62  16  16   PHX               ; Save the new header index across terrain work.
2A:CA63  16  16   LDA #$0002
2A:CA66  16  16   JSL $2AA811       ; Invoke patch 2 with A and indices wide. Its status save restores this width before PLX.
2A:CA6A  16  16   PLX
2A:CA6B  16  16   LDA $D182,X       ; Read the next block's X.
2A:CA6E  16  16   STA $05           ; Set the new integer X.
2A:CA70  16  16   STA $22           ; Reset the previous X word too.
2A:CA72  16  16   STA $002C         ; Set the new X anchor.
2A:CA75  16  16   LDA $D184,X
2A:CA78  16  16   BPL $2A:CA7C      ; Check bit 15 of the new Y word.
2A:CA7A  16  16   INC $36           ; The low flag byte was cleared so this word increment cannot carry into +$37.
2A:CA7C  16  16   AND #$7FFF        ; Mask off the sign flag.
2A:CA7F  16  16   STA $08           ; Set the new integer Y.
2A:CA81  16  16   STA $24           ; Reset previous Y.
2A:CA83  16  16   STA $002E         ; Set the new Y anchor.
2A:CA86  16  16   SEP #$20
2A:CA88   8  16   LDA $D186,X       ; Read the first command of the next block.
2A:CA8B   8  16   STA $02           ; Replace the action directly, bypassing another threshold wait.
2A:CA8D   8  16   STZ $03           ; Clear its step.
2A:CA8F   8  16   LDA $36
2A:CA91   8  16   BEQ $2A:CA9B      ; Skip the attribute update for a solid block.
2A:CA93   8  16   LDA $11
2A:CA95   8  16   AND #$F1
2A:CA97   8  16   ORA #$0A
2A:CA99   8  16   STA $11           ; Apply the breakable bits.
2A:CA9B   8  16   REP #$20
2A:CA9D  16  16   LDA $D187,X       ; Read the target word immediately after that command.
2A:CAA0  16  16   STA $33           ; Set the new target.
2A:CAA2  16  16   TXA
2A:CAA3  16  16   CLC
2A:CAA4  16  16   ADC #$0007        ; Advance over the four-byte header and first three-byte movement.
2A:CAA7  16  16   STA $37           ; Save the next cursor.
2A:CAA9  16  16   SEP #$30          ; Restore byte registers.
2A:CAAB   8   8   LDA #$01
2A:CAAD   8   8   JSL $2AA811       ; Invoke patch 1 at the new source. A replacement does not reseed HP.
2A:CAB1   8   8   RTS
```

### 2A:CAB2

Complete the route, including the final receiver attempt.

```asm
; Source    M   X   Instruction       Interpretation
2A:CAB2   8  16   LDA $36
2A:CAB4   8  16   BEQ $2A:CAB9      ; Solid blocks skip allocation.
2A:CAB6   8  16   JSR $CAF9         ; Attempt a receiver for a final breakable block.
2A:CAB9   8  16   LDA #$04
2A:CABB   8  16   STA $01           ; Set the moving lifetime to retirement regardless of success.
2A:CABD   8  16   REP #$20
2A:CABF  16  16   LDA $05
2A:CAC1  16  16   STA $002C         ; Anchor final X.
2A:CAC4  16  16   LDA $08
2A:CAC6  16  16   STA $002E         ; Anchor final Y.
2A:CAC9  16  16   SEP #$30          ; Use byte registers for the final call.
2A:CACB   8   8   LDA #$02
2A:CACD   8   8   JSL $2AA811       ; Invoke patch 2 even when the slot allocator failed.
2A:CAD1   8   8   RTS
```

### 2A:CAD2

Peek at the next command after a movement reaches its target.

```asm
; Source    M   X   Instruction       Interpretation
2A:CAD2  16   8   SEP #$20          ; Narrow A and widen the index registers.
2A:CAD4   8   8   REP #$10
2A:CAD6   8  16   LDX $37           ; Load the cursor without advancing it.
2A:CAD8   8  16   LDA $D182,X       ; Read the next stream byte.
2A:CADB   8  16   SEP #$10
2A:CADD   8   8   BMI $2A:CAE8      ; A negative byte selects locking.
2A:CADF   8   8   BEQ $2A:CAE8      ; Zero also selects locking.
2A:CAE1   8   8   LDA #$0A
2A:CAE3   8   8   STA $02           ; A positive command instead selects action $0A for an intermediate pause.
2A:CAE5   8   8   STZ $03           ; Reset its step.
2A:CAE7   8   8   RTS
```

### 2A:CAE8

Prepare to lock.

```asm
; Source    M   X   Instruction       Interpretation
2A:CAE8   8   8   LDA #$0C
2A:CAEA   8   8   STA $02           ; Select action $0C without consuming the delimiter.
2A:CAEC   8   8   STZ $03           ; Clear the action step.
2A:CAEE   8   8   RTS
```

### 2A:CAF9

Try to allocate one installed breakable receiver.

```asm
; Source    M   X   Instruction       Interpretation
2A:CAF9   8  16   JSL $00DAE5       ; Request an event slot with X returned as a 16-bit base.
2A:CAFD   8  16   BNE $2A:CB1B      ; On failure skip all child writes. Both parent callers still install the patch.
2A:CAFF   8  16   INC $0000,X       ; Increment the free slot byte to claim it.
2A:CB02   8  16   LDA #$39
2A:CB04   8  16   STA $000A,X       ; Set event ID $39.
2A:CB07   8  16   LDA #$80
2A:CB09   8  16   STA $000B,X       ; Set subtype $80 rather than preserving the route ordinal.
2A:CB0C   8  16   JSL $08E2C9       ; Copy the current attributes.
2A:CB10   8  16   LDA $27
2A:CB12   8  16   STA $0027,X       ; Copy the remaining HP byte, including any prior damage.
2A:CB15   8  16   REP #$20
2A:CB17  16  16   JSL $08E2D4       ; Copy only the two integer position words.
2A:CB1B  16  16   SEP #$20          ; Return with byte A and wide X.
2A:CB1D   8  16   RTS
```

### 00:DAE5

Search the 15 ordinary event slots in ascending order.

```asm
; Source    M   X   Instruction       Interpretation
00:DAE5   8  16   REP #$30          ; Widen both register classes.
00:DAE7  16  16   LDX #$0D18        ; First base $0D18.
00:DAEA  16  16   LDA $0000,X       ; Test a word at the candidate base.
00:DAED  16  16   BEQ $00:DAFF      ; Zero selects the shared success exit.
00:DAEF  16  16   TXA
00:DAF0  16  16   CLC
00:DAF1  16  16   ADC #$0040        ; Advance $40 bytes.
00:DAF4  16  16   TAX
00:DAF5  16  16   CPX #$10D8        ; $10D8 is excluded.
00:DAF8  16  16   BCC $00:DAEA      ; Continue while below the limit.
00:DAFA  16  16   SEP #$20
00:DAFC   8  16   LDA #$01          ; Return one on exhaustion.
00:DAFE   8  16   RTL
```

### 00:DAFF

Shared success exit for both pools.

```asm
; Source    M   X   Instruction       Interpretation
00:DAFF  16  16   SEP #$22          ; Set M and Z. Return with a byte accumulator, word indices and a successful zero flag.
00:DB01   8  16   RTL
```

### 08:E2C9

Seed receiver display bytes.

```asm
; Source    M   X   Instruction       Interpretation
08:E2C9   8  16   LDA $11
08:E2CB   8  16   STA $0011,X       ; Copy +$11.
08:E2CE   8  16   LDA $18
08:E2D0   8  16   STA $0018,X       ; Copy +$18.
08:E2D3   8  16   RTL
```

### 08:E2D4

Copy integer coordinates only.

```asm
; Source    M   X   Instruction       Interpretation
08:E2D4  16  16   LDA $05
08:E2D6  16  16   STA $0005,X       ; Store the two-byte X coordinate at the new slot's +$05.
08:E2D9  16  16   LDA $08
08:E2DB  16  16   STA $0008,X       ; Store the two-byte Y coordinate at +$08.
08:E2DE  16  16   RTL
```

### 2A:CB1E

Generate at most eight fragments, stopping at the first unavailable slot.

```asm
; Source    M   X   Instruction       Interpretation
2A:CB1E   8   8   REP #$10          ; Select word indices.
2A:CB20   8  16   LDY #$0007        ; Start the descending counter at seven.
2A:CB23   8  16   JSL $00DA97       ; Try one effect slot per iteration.
2A:CB27   8  16   BNE $2A:CB59      ; Exit immediately on allocation failure, before any random call.
2A:CB29   8  16   INC $0000,X       ; Claim the slot.
2A:CB2C   8  16   LDA #$37
2A:CB2E   8  16   STA $000A,X       ; Set effect ID $37.
2A:CB31   8  16   TYA
2A:CB32   8  16   BNE $2A:CB3B      ; Positive counters take the randomized branch.
2A:CB34   8  16   LDA #$95
2A:CB36   8  16   STA $000B,X       ; The eighth success alone uses subtype $95.
2A:CB39   8  16   BRA $2A:CB49      ; Skip random selection for that final slot.
```

### 2A:CB3B

Choose subtype and copy attributes and origin.

```asm
; Source    M   X   Instruction       Interpretation
2A:CB3B   8  16   JSL $08CB42       ; Draw once on each successful iteration with Y nonzero.
2A:CB3F   8  16   AND #$03          ; Keep the low two bits.
2A:CB41   8  16   CLC
2A:CB42   8  16   ADC #$11
2A:CB44   8  16   ORA #$80          ; Form a subtype from $91 through $94.
2A:CB46   8  16   STA $000B,X       ; Write the randomized subtype.
2A:CB49   8  16   LDA $11
2A:CB4B   8  16   STA $0011,X       ; Copy the parent attribute byte.
2A:CB4E   8  16   REP #$20
2A:CB50  16  16   JSL $08E2D4       ; Copy integer X and Y with word A and X.
2A:CB54  16  16   SEP #$20
2A:CB56   8  16   DEY               ; Decrement the 16-bit count.
2A:CB57   8  16   BPL $2A:CB23      ; Loop through zero inclusive. The final decrement wraps to $FFFF.
2A:CB59   8  16   SEP #$10          ; Restore byte indices on failure or completion.
2A:CB5B   8   8   RTS
```

### 00:DA97

Search the separate 40-slot effect pool.

```asm
; Source    M   X   Instruction       Interpretation
00:DA97   8  16   REP #$30          ; Use word registers for the slot test.
00:DA99  16  16   LDX #$1818        ; Start at $1818.
00:DA9C  16  16   LDA $0000,X
00:DA9F  16  16   BEQ $00:DAFF      ; A zero word selects the shared success exit.
00:DAA1  16  16   TXA
00:DAA2  16  16   CLC
00:DAA3  16  16   ADC #$0020        ; Advance by $20 bytes.
00:DAA6  16  16   TAX
00:DAA7  16  16   CPX #$1D18        ; $1D18 is the exclusive upper bound.
00:DAAA  16  16   BCC $00:DA9C      ; Continue while below the limit.
00:DAAC  16  16   SEP #$20
00:DAAE   8  16   LDA #$01          ; Return one and leave Z clear on exhaustion.
00:DAB0   8  16   RTL
```

### 2A:A811

Resolve the Installer patch in the shared terrain decoder.

```asm
; Source    M   X   Instruction       Interpretation
2A:A811   8   8   PHP               ; Save caller status. This listing starts at the byte-width calls. The replacement call at $2A:CA66 enters with both widths 16.
2A:A812   8   8   SEP #$30          ; Narrow A and indices regardless of the caller.
2A:A814   8   8   XBA
2A:A815   8   8   LDA #$00
2A:A817   8   8   XBA
2A:A818   8   8   ASL A             ; Double the low selector byte for the pointer table.
2A:A819   8   8   TAY
2A:A81A   8   8   PHD               ; Preserve the active slot direct page.
2A:A81B   8   8   PHB               ; Preserve the caller data bank.
2A:A81C   8   8   LDA #$04
2A:A81E   8   8   PHA
2A:A81F   8   8   PLB               ; Set DBR to $04.
2A:A820   8   8   PEA $0000
2A:A823   8   8   PLD               ; Set direct page zero so $2C and $2E read the absolute anchor words.
2A:A824   8   8   REP #$31          ; Widen A and both indices and clear carry.
2A:A826  16  16   LDA $1FAD
2A:A829  16  16   AND #$00FF        ; Retain the stage ID.
2A:A82C  16  16   ASL A             ; Double the stage for a word displacement. For stage 05 this leaves carry clear.
2A:A82D  16  16   TAX
2A:A82E  16  16   TYA
2A:A82F  16  16   ADC $DE24,X       ; Add the stage offset $008E at $04:DE2E to twice the selector.
2A:A832  16  16   TAX
2A:A833  16  16   LDA $DE24,X       ; Read $E367 for selector 1 or $E384 for selector 2.
2A:A836  16  16   STA $20           ; Store the recipe address.
2A:A838  16  16   LDX #$5000
2A:A83B  16  16   STX $1FDE         ; Set the foreground base.
2A:A83E  16  16   LDX $09C5
2A:A841  16  16   STX $1FEA         ; Stage layer metadata.
2A:A844  16  16   LDX #$0000
2A:A847  16  16   LDA ($20)         ; Read the initial word.
2A:A849  16  16   BNE $2A:A84E      ; Both Installer recipes are nonempty.
2A:A84B  16  16   JMP $A8EB         ; Empty input exits.
```

### 2A:A84E

Interpret the three seven-byte vertical descriptors in either recipe.

```asm
; Source    M   X   Instruction       Interpretation
2A:A84E  16  16   LSR A
2A:A84F  16  16   BCS $2A:A860      ; Header bit 0 is one. Keep foreground bias zero.
2A:A851  16  16   LDX #$5800
2A:A854  16  16   STX $1FDE         ; Only the alternate path changes the base.
2A:A857  16  16   LDX $09C8
2A:A85A  16  16   STX $1FEA         ; Alternate metadata store.
2A:A85D  16  16   LDX #$7E00
2A:A860  16  16   STX $28           ; Set the layer bias.
2A:A862  16  16   LDY #$0001        ; Skip the one-byte header.
2A:A865  16  16   REP #$20
2A:A867  16  16   STZ $1FE2         ; Clear the strip state.
2A:A86A  16  16   STZ $1FE0         ; Reset the pending-cell count.
2A:A86D  16  16   LDX #$0020
2A:A870  16  16   STZ $1FE6         ; Start with the horizontal coordinate selected.
2A:A873  16  16   LDA ($20),Y
2A:A875  16  16   AND #$007F        ; Mask the descriptor to seven bits.
2A:A878  16  16   BEQ $2A:A8EB      ; Both recipes terminate at relative offset $16.
2A:A87A  16  16   LSR A             ; For descriptor $87 the remaining count is three and carry is set.
2A:A87B  16  16   BCC $2A:A886      ; A clear direction bit would skip vertical selection.
2A:A87D  16  16   LDX #$0001
2A:A880  16  16   INC $1FE6         ; Two increments set the coordinate displacement to two, choosing Y.
2A:A883  16  16   INC $1FE6
2A:A886  16  16   STX $08           ; Store stride one for the vertical mode.
2A:A888  16  16   STA $0A           ; Store the three-cell count.
2A:A88A  16  16   LDA ($20),Y
2A:A88C  16  16   AND #$0081
2A:A88F  16  16   STA $1FE4         ; Keep descriptor bits 7 and 0.
2A:A892  16  16   INY
2A:A893  16  16   LDA ($20),Y
2A:A895  16  16   CLC
2A:A896  16  16   ADC $2C           ; Add signed X displacement to the anchor modulo 65536.
2A:A898  16  16   STA $00           ; Save the column X coordinate.
2A:A89A  16  16   INY
2A:A89B  16  16   INY
2A:A89C  16  16   LDA ($20),Y
2A:A89E  16  16   CLC
2A:A89F  16  16   ADC $2E           ; Add signed Y displacement, here minus 16.
2A:A8A1  16  16   STA $02           ; Save the starting Y coordinate.
2A:A8A3  16  16   INY
2A:A8A4  16  16   INY
2A:A8A5  16  16   LDA ($20),Y
2A:A8A7  16  16   CLC
2A:A8A8  16  16   ADC $20           ; Add the relative payload displacement to the recipe base.
2A:A8AA  16  16   STA $24           ; Save the in-bank source pointer.
2A:A8AC  16  16   INY
2A:A8AD  16  16   INY
2A:A8AE  16  16   PHY               ; Preserve the next descriptor's byte index.
2A:A8AF  16  16   LDA $28
2A:A8B1  16  16   BNE $2A:A8B9      ; Nonzero bias would select the alternate coordinate helper.
2A:A8B3  16  16   JSL $08CC28       ; Convert this foreground pixel pair to a map offset.
2A:A8B7  16  16   BRA $2A:A8BD      ; Rejoin at the map write.
```

### 2A:A8BD

Store a map word before asking for a display update.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8BD  16  16   PLY               ; Restore the descriptor index.
2A:A8BE  16  16   CLC
2A:A8BF  16  16   ADC $28           ; Add the foreground bias of zero.
2A:A8C1  16  16   TAX
2A:A8C2  16  16   LDA ($24)         ; Read the current payload word using DBR $04.
2A:A8C4  16  16   STA $7E2800,X     ; Write the map word to WRAM before the display checks.
2A:A8C8  16  16   JSR $A8EF         ; Invoke the per-cell helper after the store.
2A:A8CB  16  16   INC $24           ; Advance the source pointer twice to the next word.
2A:A8CD  16  16   INC $24
2A:A8CF  16  16   PHX
2A:A8D0  16  16   LDX $1FE6         ; Load the coordinate byte displacement, two for these descriptors.
2A:A8D3  16  16   LDA $00,X
2A:A8D5  16  16   CLC
2A:A8D6  16  16   ADC #$0010        ; Add 16 pixels to Y.
2A:A8D9  16  16   STA $00,X         ; Store the next coordinate.
2A:A8DB  16  16   PLX
2A:A8DC  16  16   DEC $0A           ; Decrement the word count.
2A:A8DE  16  16   BNE $2A:A8AE      ; Repeat until the three cells in this strip have been written.
2A:A8E0  16  16   LDA $1FE0
2A:A8E3  16  16   BEQ $2A:A8E8      ; Skip strip submission if the count stayed zero.
2A:A8E5  16  16   JSR $A95A         ; Call the pending strip helper.
2A:A8E8  16  16   JMP $A867         ; Read the next descriptor.
```

### 2A:A8EB

Restore the caller after the descriptor terminator.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EB  16  16   PLB               ; Restore DBR.
2A:A8EC  16  16   PLD               ; Restore the slot direct page.
2A:A8ED  16  16   PLP               ; Restore saved widths and flags.
```

### 2A:A8EE

Return to the terrain caller.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EE   8   8   RTL               ; Return byte widths for $C86E, $CA15, $CAAD and $CACD. The call at $CA66 instead resumes with both widths 16.
```

### 2A:A8EF

Mark the first accepted cell of a strip.

```asm
; Source    M   X   Instruction       Interpretation
2A:A8EF  16  16   JSR $A909         ; Evaluate the per-cell condition.
2A:A8F2  16  16   BEQ $2A:A8F6      ; Zero goes to the accepting path.
2A:A8F4  16  16   BCS $2A:A908      ; Otherwise carry set skips the updates.
2A:A8F6  16  16   INC $1FE0         ; Count accepted cells.
2A:A8F9  16  16   LDA $1FE2
2A:A8FC  16  16   BNE $2A:A908      ; If already started, keep the saved first pointer.
2A:A8FE  16  16   INC $1FE2         ; Mark this strip started.
2A:A901  16  16   LDA $24
2A:A903  16  16   STA $1C           ; Remember the current source pointer.
2A:A905  16  16   JSR $AB19         ; Start the first accepted cell.
2A:A908  16  16   RTS
```

## Sources

- `docs/enemies/native/review/X2-Installer.md`
- `XSharp.Enemies.X2/Enemies/Functional/InstallerMotion.cs`
- `XSharp.Enemies.X2/Enemies/Functional/Installer.cs`
- `XSharp.Tests/X2InstallerReviewTests.cs`
- `XSharp.LevelSandbox/Assets/Levels/X2/05.xlevel`
- `docs/parity/native-code/x2/x2-sea-canthller.md`

## Open questions

- Installer.cs creates solid sprite replacements under an engine entity-count guard and InstallerMotion retains the final body. Native code installs terrain independently of event-slot availability and retires the final moving slot. This matters even for solid routes and when the receiver pool is exhausted.
- The two placements at (2648,296) use separate ordinal streams 5 and 4. The host supports translated placement anchors. The native lookup reads absolute coordinates from the stream. The map analysis establishes the CPU stores only. Display timing, collision consequences and a complete encounter remain unmeasured.
- The merged-contact condition and raw damage request are established. Actual trapping, final damage after other services and player survival were not tested. Effect slots are requests, without a visual or timing claim for fragments.
