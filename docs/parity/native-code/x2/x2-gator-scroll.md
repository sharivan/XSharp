# X2 — Wheel Gator scenery object and horizontal camera shake

The X2 USA object dispatcher maps type $16 to $03:EA4B via the $00:F63A wrapper. Initialization rejects another matching occupied slot, takes over the background controller and seeds a +1 pixel step. Active updates preserve the old scroll, publish the low 13 bits of object X and halve the current camera Y. Below player X $0F00 a multiple of 64 on the logic counter requests 32 to 63 ticks of horizontal shake. The camera applies +2 on alternate surviving ticks, beginning with zero displacement. Replaying only the counter rules against the 1,058 retained Gator rows using the 16 recorded request durations reproduced remaining time, countdown and phase. That check used stored requests and did not measure displayed pixels or predict global RNG scheduling.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Scenery slot at D ($1518 + n * $30, n = 0..15) | +$00 | 1 | Active byte for the ordinary update pass. The duplicate search treats the combined active and state word as its occupancy check. | `00:CFA9`, `08:DE88`, `00:DB5E` |
| Scenery slot at D ($1518 + n * $30, n = 0..15) | +$01 | 1 | State as an even byte displacement. Zero initializes, two runs the controller and four clears the slot. | `03:EA4B`, `03:EA63`, `00:DB5E` |
| Scenery slot at D ($1518 + n * $30, n = 0..15) | +$04 | 3 | Fractional byte followed by a little-endian integer X. Only the published coordinate receives the 13-bit mask. | `03:EA71`, `00:D9E6`, `00:D9EA`, `00:D9F6`, `00:D9FE`, `03:EA8D` |
| Scenery slot at D ($1518 + n * $30, n = 0..15) | +$0A | 1 | Type index. $16 selects this scenery controller and is also the key for detecting duplicate occupied slots. | `00:D001`, `08:DE8F`, `08:DE92` |
| Scenery slot at D ($1518 + n * $30, n = 0..15) | +$0E | 1 | Status byte. The ordinary dispatch clears bit 7 before calling the selected actor. | `00:CFFF`, `00:DB62` |
| Scenery slot at D ($1518 + n * $30, n = 0..15) | +$1A | 2 | Signed 8.8 X step. The Gator initialization writes +$0100. | `03:EA76`, `00:D9E8`, `00:D9EE` |
| Scenery slot at D ($1518 + n * $30, n = 0..15) | +$22 | 4 | Prior integer X and Y words copied from slot +$05 and +$08 in the ordinary dispatcher. | `00:CFF5`, `00:CFF9` |
| WRAM | $0000 + Y | 2 | Transient array of matching slot addresses. The self candidate does not advance Y. The camera also uses absolute $0000 as a temporary amplitude word in a separate call. | `08:DE99`, `08:DEA3`, `08:DEA5`, `00:E11E`, `00:E121`, `00:E128` |
| WRAM | $002C | 2 | Temporary copy of the current D for the self comparison in the peer scan. | `08:DE9D`, `08:DEA0` |
| WRAM | $09CC | 1 | Logic counter. Eligible request opportunities require all six low bits clear. | `03:EAA6`, `03:EAA9` |
| WRAM | $09D6 | 2 | Shared random state. The new high byte is bits 8..15 of 3 times the original word. The new low byte is the old low byte plus that new high byte modulo 256. | `08:CB45`, `08:CB4A`, `08:CB50`, `08:CB54`, `08:CB57` |
| WRAM | $09DD | 2 | Unsigned player integer X. The request stops at $0F00 inclusive. Background motion continues beyond the gate. | `03:EA9C`, `03:EA9F`, `03:EAA4` |
| WRAM | $1E98 | 1 | Background control mode cleared by the common reset then incremented to one on scenery initialization. | `00:E014`, `03:EA69` |
| WRAM | $1E99 | 1 | Selector set to $0C by the common background initializer. | `00:E00E` |
| WRAM | $1EAA | 1 | Second selector set to $0C in the same reset. Its downstream meaning is outside this path. | `00:E011` |
| WRAM | $1E9D | 2 | Published background X word. The actor writes the low 13 bits of its own integer position. | `03:EA6E`, `03:EA7D`, `03:EA92` |
| WRAM | $1EA0 | 2 | Published background Y word computed by shifting the camera Y right by one. | `03:EA83`, `03:EA98`, `03:EA99` |
| WRAM | $1EBA | 4 | Previous horizontal and vertical background coordinates, two adjacent words saved before the update. | `03:EA80`, `03:EA86` |
| Camera direct page at $1E58 | +$05 ($1E5D) | 2 | Camera X word to which the active pulse adds the zero-extended magnitude. | `00:E126`, `00:E128`, `00:E12B` |
| Camera direct page at $1E58 | +$08 ($1E60) | 2 | Camera Y sampled for the background before the camera pass in the retained stage sequence. | `03:EA95`, `03:EA98` |
| Camera direct page at $1E58 | +$30 ($1E88) | 1 | Bit 0 enables the horizontal clock and bit 1 the vertical clock. The caller's 16-bit tests mask off the neighbouring duration byte. | `08:DFA4`, `00:DDE9`, `00:DDEB`, `00:DDF5`, `00:E130` |
| Camera direct page at $1E58 | +$31 ($1E89) | 1 | Remaining horizontal duration. Expiry occurs before the phase divider is updated. | `08:DF93`, `00:E106`, `00:E108` |
| Camera direct page at $1E58 | +$36 ($1E8E) | 1 | Horizontal period in active ticks, set to one for this actor. | `08:DF99`, `00:E114` |
| Camera direct page at $1E58 | +$38 ($1E90) | 1 | Running horizontal countdown, initialized from Y and reloaded after each phase flip. | `08:DF9C`, `00:E10A`, `00:E116` |
| Camera direct page at $1E58 | +$3A ($1E92) | 1 | Unsigned horizontal magnitude in pixels, two here. | `08:DF96`, `00:E11C` |
| Camera direct page at $1E58 | +$3C ($1E94) | 1 | Horizontal phase. A set bit 7 suppresses displacement. The divider flips it before the add test. | `08:DF9F`, `00:E110`, `00:E112`, `00:E11A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:CFAE` | `F1 CF` | `00` | `00:CFF1` | `00:CFAD` | Call the ordinary scenery snapshot and dispatch for a slot with nonzero first byte. |
| `00:F5C6` | `3A F6` | `00` | `00:F63A` | `00:D005` | Type $16 doubled yields $2C, indexing $00:F59A + $2C. The program bank supplies the high address byte. |
| `00:F63B` | `4B EA 03` | encoded | `03:EA4B` | `00:F63A` | The local wrapper calls the Gator dispatch across banks. |
| `03:EA50` | `56 EA` | `03` | `03:EA56` | `03:EA4D` | State $00 selects peer checking and initialization. |
| `03:EA52` | `7B EA` | `03` | `03:EA7B` | `03:EA4D` | State $02 selects the active update. |
| `03:EA54` | `BF EA` | `03` | `03:EABF` | `03:EA4D` | State $04 selects the cleanup jump. |
| `03:EA57` | `7F DE 08` | encoded | `08:DE7F` | `03:EA56` | Search the scenery pool for peers with the same type. |
| `03:EA5E` | `5C DB 00` | encoded | `00:DB5C` | `03:EA5D` | Tail-call cleanup when a peer is found. |
| `03:EA66` | `09 E0 00` | encoded | `00:E009` | `03:EA65` | Reset background controls before enabling custom motion. |
| `03:EA8A` | `E3 D9 00` | encoded | `00:D9E3` | `03:EA89` | Advance the fixed-point X position. |
| `03:EAAE` | `42 CB 08` | encoded | `08:CB42` | `03:EAAD` | Advance the shared random state after the eligibility tests. |
| `03:EABB` | `90 DF 08` | encoded | `08:DF90` | `03:EABA` | Initialize the horizontal camera clock. |
| `03:EAC0` | `5C DB 00` | encoded | `00:DB5C` | `03:EABF` | Explicit teardown shares the duplicate cleanup routine. |
| `00:DDF1` | `04 E1` | `00` | `00:E104` | `00:DDF0` | Bank $00 local horizontal worker call gated by bit 0. |
| `00:DDFB` | `35 E1` | `00` | `00:E135` | `00:DDFA` | Separate vertical worker selected by bit 1. The Gator request does not set this bit. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:CFA1

Normal pass through 16 scenery slots. The first REP establishes word arithmetic and SEP selects byte registers before checking each slot.

```asm
; Source    M   X   Instruction       Interpretation
00:CFA1   8   8   REP #$20
00:CFA3  16   8   LDA #$1518        ; Start the loop at the first slot, $1518.
00:CFA6  16   8   TCD               ; Use the slot address as D on each iteration.
00:CFA7  16   8   SEP #$30          ; Force M8/X8 before dispatch.
00:CFA9   8   8   LDA $00
00:CFAB   8   8   BEQ $00:CFB0      ; Skip a slot whose first byte is zero.
00:CFAD   8   8   JSR $CFF1         ; Pass the selected direct page into the common scenery dispatcher.
00:CFB0   8   8   LDA $1F28
00:CFB3   8   8   BNE $00:CFDE      ; A nonzero $1F28 diverts to the alternate loop test at $00:CFDE, outside this normal pass.
00:CFB5   8   8   REP #$21          ; Select a 16-bit accumulator and clear carry.
00:CFB7  16   8   TDC
00:CFB8  16   8   ADC #$0030        ; Advance to the next $30-byte slot.
00:CFBB  16   8   CMP #$1818        ; Compare with the exclusive end $1818.
00:CFBE  16   8   BCC $00:CFA6      ; Repeat while the slot address is below the end.
```

### 00:CFC0

Finish normal iteration in byte mode.

```asm
; Source    M   X   Instruction       Interpretation
00:CFC0  16   8   SEP #$30          ; Restore M8/X8 before returning.
00:CFC2   8   8   RTS
```

### 00:CFF1

Snapshot actor coordinates and index the type table in bank $00.

```asm
; Source    M   X   Instruction       Interpretation
00:CFF1   8   8   REP #$20
00:CFF3  16   8   LDA $05
00:CFF5  16   8   STA $22           ; Save integer X at +$22.
00:CFF7  16   8   LDA $08
00:CFF9  16   8   STA $24           ; Save integer Y at +$24.
00:CFFB  16   8   SEP #$20
00:CFFD   8   8   LDA #$80
00:CFFF   8   8   TRB $0E           ; Clear bit 7 of +$0E before the type handler runs.
00:D001   8   8   LDA $0A           ; Load type $16 for the Gator scroll actor.
00:D003   8   8   ASL A             ; Double the byte to select a two-byte entry. There is no range check here.
00:D004   8   8   TAX
00:D005   8   8   JMP ($F59A,X)     ; At X=$2C, read $00:F5C6 and jump to the local wrapper. The wrapper returns to the original JSR caller.
```

### 00:F63A

Call the bank $03 scenery actor.

```asm
; Source    M   X   Instruction       Interpretation
00:F63A   8   8   JSL $03EA4B       ; Enter the Gator state dispatcher with the current slot still in D.
00:F63E   8   8   RTS
```

### 03:EA4B

Dispatch by an even state offset, with no extra doubling.

```asm
; Source    M   X   Instruction       Interpretation
03:EA4B   8   8   LDX $01           ; Read slot +$01 as a byte offset.
03:EA4D   8   8   JMP ($EA50,X)     ; Select a local target through $03:EA50. The three table words cover offsets $00, $02 and $04.
```

### 03:EA56

Reject another occupied slot of the same type.

```asm
; Source    M   X   Instruction       Interpretation
03:EA56   8   8   JSL $08DE7F       ; Collect matching slot addresses and return their byte count in Y.
03:EA5A   8   8   TYA               ; Test the low byte of Y after the search restores X8.
03:EA5B   8   8   BEQ $03:EA61      ; Initialize when the returned count is zero.
03:EA5D   8   8   JML $00DB5C       ; An existing peer sends this slot directly to the clear routine.
```

### 03:EA61

Set the active state and initialize independent background motion.

```asm
; Source    M   X   Instruction       Interpretation
03:EA61   8   8   LDA #$02
03:EA63   8   8   STA $01           ; Next dispatch uses the $02 entry.
03:EA65   8   8   JSL $00E009       ; Reset shared background mode and the two selector bytes at $1E99 and $1EAA.
03:EA69   8   8   INC $1E98         ; Increment the just-cleared mode to one.
03:EA6C   8   8   REP #$20
03:EA6E  16   8   LDA $1E9D
03:EA71  16   8   STA $05           ; Seed the actor integer X from the current background word. The fractional byte is untouched here.
03:EA73  16   8   LDA #$0100
03:EA76  16   8   STA $1A           ; Set the signed 8.8 horizontal increment to $0100, one pixel per active update.
03:EA78  16   8   SEP #$20          ; Return to byte A for the caller.
03:EA7A   8   8   RTL
```

### 03:EA7B

Preserve previous scroll, integrate the object and check the player limit.

```asm
; Source    M   X   Instruction       Interpretation
03:EA7B   8   8   REP #$20
03:EA7D  16   8   LDA $1E9D
03:EA80  16   8   STA $1EBA         ; Save the old horizontal background coordinate before stepping.
03:EA83  16   8   LDA $1EA0
03:EA86  16   8   STA $1EBC         ; Preserve the old vertical background coordinate.
03:EA89  16   8   JSL $00D9E3       ; Add the signed velocity to the slot position. PHP and PLP preserve M16 here.
03:EA8D  16   8   LDA $05
03:EA8F  16   8   AND #$1FFF        ; Wrap the published X at $2000 without rewriting the actor integer.
03:EA92  16   8   STA $1E9D         ; Publish the masked background X.
03:EA95  16   8   LDA $1E60
03:EA98  16   8   LSR A             ; Unsigned integer division by two on the current camera Y.
03:EA99  16   8   STA $1EA0         ; Publish background Y before evaluating any shake request.
03:EA9C  16   8   LDA $09DD
03:EA9F  16   8   CMP #$0F00        ; Compare unsigned 16-bit player X to 3840.
03:EAA2  16   8   SEP #$20          ; Change only accumulator width, preserving the compare carry.
03:EAA4   8   8   BCS $03:EABE      ; Skip the request on equality or greater.
```

### 03:EAA6

Request one horizontal pulse train on eligible logic ticks.

```asm
; Source    M   X   Instruction       Interpretation
03:EAA6   8   8   LDA $09CC
03:EAA9   8   8   AND #$3F          ; Keep the low six bits of the logic counter.
03:EAAB   8   8   BNE $03:EABE      ; Nonzero remainder suppresses both the draw and the request.
03:EAAD   8   8   JSL $08CB42       ; Advance the shared random word only after both gates pass.
03:EAB1   8   8   AND #$1F          ; Use the low five result bits.
03:EAB3   8   8   CLC
03:EAB4   8   8   ADC #$20          ; Add 32 with carry cleared, producing 32 through 63 ticks.
03:EAB6   8   8   LDX #$02          ; Set the positive displacement to two pixels.
03:EAB8   8   8   LDY #$01          ; Reload the phase divider every tick.
03:EABA   8   8   JSL $08DF90       ; Replace the horizontal clock state with A duration, X magnitude and Y period.
03:EABE   8   8   RTL
```

### 03:EABF

Explicit state $04 shares the clear path.

```asm
; Source    M   X   Instruction       Interpretation
03:EABF   8   8   JML $00DB5C       ; Tail-call the same slot cleanup as the duplicate case.
```

### 00:DB5C

Deactivate the selected slot without clearing every byte.

```asm
; Source    M   X   Instruction       Interpretation
00:DB5C   8   8   REP #$20
00:DB5E  16   8   STZ $00           ; Clear the first word including the active byte and dispatch state.
00:DB60  16   8   STZ $02           ; Clear +$02 and +$03.
00:DB62  16   8   STZ $0E           ; Clear the status pair at +$0E.
00:DB64  16   8   SEP #$20          ; Return with an 8-bit accumulator.
00:DB66   8   8   RTL
```

### 08:DE7F

Enumerate occupied same-type scenery slots except the direct page itself.

```asm
; Source    M   X   Instruction       Interpretation
08:DE7F   8   8   PHP
08:DE80   8   8   REP #$30          ; Select 16-bit A, X and Y for pointer arithmetic.
08:DE82  16  16   LDY #$0000        ; Y starts at zero and counts bytes of retained matches.
08:DE85  16  16   LDX #$1518        ; X iterates over slot bases beginning at $1518.
08:DE88  16  16   LDA $0000,X
08:DE8B  16  16   BEQ $08:DEA7      ; Skip a candidate whose first word is zero. This is a word test, unlike the main loop byte test.
08:DE8D  16  16   SEP #$20
08:DE8F   8  16   LDA $000A,X       ; Load the candidate type with M8.
08:DE92   8  16   CMP $0A           ; Compare with the current slot type at D+$0A.
08:DE94   8  16   REP #$20
08:DE96  16  16   BNE $08:DEA7      ; A mismatched type advances without changing Y.
08:DE98  16  16   TXA
08:DE99  16  16   STA $0000,Y       ; Write a candidate address to the scratch word at $0000+Y before checking for self.
08:DE9C  16  16   TDC
08:DE9D  16  16   STA $002C         ; Temporarily store D for comparison.
08:DEA0  16  16   CPX $002C
08:DEA3  16  16   BEQ $08:DEA7      ; The current slot does not contribute to the returned byte count.
08:DEA5  16  16   INY               ; Advance Y by two for a retained pointer.
08:DEA6  16  16   INY
08:DEA7  16  16   TXA
08:DEA8  16  16   CLC
08:DEA9  16  16   ADC #$0030        ; Add the $30-byte record size.
08:DEAC  16  16   TAX
08:DEAD  16  16   CMP #$1818        ; The exclusive limit is $1818.
08:DEB0  16  16   BCC $08:DE88      ; Repeat for addresses below the limit.
08:DEB2  16  16   PLP               ; Restore the caller widths, retaining the low result byte in Y.
```

### 08:DEB3

Finish the search with actor widths restored.

```asm
; Source    M   X   Instruction       Interpretation
08:DEB3   8   8   RTL               ; Return to the initialization test.
```

### 00:E009

Initialize shared background mode and selectors.

```asm
; Source    M   X   Instruction       Interpretation
00:E009   8   8   PHP
00:E00A   8   8   SEP #$20
00:E00C   8   8   LDA #$0C
00:E00E   8   8   STA $1E99         ; Write $0C to $1E99.
00:E011   8   8   STA $1EAA         ; Write the same value to $1EAA.
00:E014   8   8   STZ $1E98         ; Clear the mode byte used immediately afterward by the actor.
00:E017   8   8   PLP               ; Restore caller flags.
```

### 00:E018

Return from the background reset.

```asm
; Source    M   X   Instruction       Interpretation
00:E018   8   8   RTL               ; The Gator caller increments the mode after this return.
```

### 00:D9E3

Step the slot X using the Gator caller's word accumulator.

```asm
; Source    M   X   Instruction       Interpretation
00:D9E3  16   8   PHP
00:D9E4  16   8   REP #$21          ; Set M16 and clear carry before adding the low word.
00:D9E6  16   8   LDA $04
00:D9E8  16   8   ADC $1A           ; Add the 8.8 increment to the fractional and low integer bytes.
00:D9EA  16   8   STA $04           ; Store the sum without disturbing carry.
00:D9EC  16   8   SEP #$20
00:D9EE   8   8   BIT $1B           ; Test the velocity sign with M8 while preserving the carry.
00:D9F0   8   8   BMI $00:D9FA      ; Use the negative extension path if +$1B has bit 7 set. Gator initializes +$1B to one.
```

### 00:D9F2

Propagate a positive step into the high integer byte.

```asm
; Source    M   X   Instruction       Interpretation
00:D9F2   8   8   LDA $06
00:D9F4   8   8   ADC #$00          ; Add only the carry from the preceding low-word sum.
00:D9F6   8   8   STA $06           ; Store the high X byte.
00:D9F8   8   8   PLP               ; Restore the caller flags including M16.
```

### 00:D9F9

Return after positive integration.

```asm
; Source    M   X   Instruction       Interpretation
00:D9F9  16   8   RTL               ; The caller can read the word at +$05 immediately.
```

### 00:D9FA

Sign extension for a negative step in the shared movement helper.

```asm
; Source    M   X   Instruction       Interpretation
00:D9FA   8   8   LDA $06
00:D9FC   8   8   ADC #$FF          ; Add $FF and low-word carry to account for a negative velocity.
00:D9FE   8   8   STA $06           ; Commit the updated high byte.
00:DA00   8   8   PLP               ; Restore the original processor flags.
```

### 00:DA01

Return from the negative branch in the same caller context.

```asm
; Source    M   X   Instruction       Interpretation
00:DA01  16   8   RTL               ; This branch is outside the actor's seeded positive step.
```

### 08:CB42

Derive the exact byte returned to the duration mask.

```asm
; Source    M   X   Instruction       Interpretation
08:CB42   8   8   PHP
08:CB43   8   8   REP #$20
08:CB45  16   8   LDA $09D6         ; Read the shared 16-bit state s.
08:CB48  16   8   ASL A             ; Double s modulo 65536.
08:CB49  16   8   CLC               ; Discard the overflow of the doubling.
08:CB4A  16   8   ADC $09D6         ; Add s to obtain the low 16 bits of 3*s.
08:CB4D  16   8   XBA               ; Bring the product's upper byte h into the low accumulator.
08:CB4E  16   8   SEP #$20
08:CB50   8   8   STA $09D7         ; Replace the state high byte with h.
08:CB53   8   8   CLC               ; Do not carry the product overflow into the byte sum.
08:CB54   8   8   ADC $09D6         ; Combine h with the previous low state byte modulo 256.
08:CB57   8   8   STA $09D6         ; Write the low byte and leave it in A as the return value.
08:CB5A   8   8   PLP               ; Restore the caller's byte mode.
```

### 08:CB5B

Return the new low random byte.

```asm
; Source    M   X   Instruction       Interpretation
08:CB5B   8   8   RTL               ; The Gator caller consumes only bits 0 through 4.
```

### 08:DF90

Arm the horizontal shake, replacing duration and divider state.

```asm
; Source    M   X   Instruction       Interpretation
08:DF90   8   8   PHP
08:DF91   8   8   SEP #$30          ; Select byte widths for A, X and Y.
08:DF93   8   8   STA $1E89         ; Set the duration from A.
08:DF96   8   8   STX $1E92         ; Store the horizontal displacement from X.
08:DF99   8   8   STY $1E8E         ; Set the phase reload from Y.
08:DF9C   8   8   STY $1E90         ; Seed the running countdown with the same Y.
08:DF9F   8   8   STZ $1E94         ; Start with phase zero.
08:DFA2   8   8   LDA #$01
08:DFA4   8   8   TSB $1E88         ; Set only bit 0 of $1E88. Other request bits are preserved.
08:DFA7   8   8   PLP               ; Restore the caller flags.
```

### 08:DFA8

Return from the request helper.

```asm
; Source    M   X   Instruction       Interpretation
08:DFA8   8   8   RTL               ; The camera worker consumes the request separately.
```

### 00:DDE9

After the camera mode call, D is $1E58 and A is a word. The two low bits request separate axes.

```asm
; Source    M   X   Instruction       Interpretation
00:DDE9  16   8   LDA $30           ; Read a word starting at D+$30. Only low bits participate in these tests.
00:DDEB  16   8   BIT #$0001        ; Check bit 0 of $1E88.
00:DDEE  16   8   BEQ $00:DDF3      ; Skip the horizontal worker if clear.
00:DDF0  16   8   JSR $E104         ; Call the horizontal worker before testing the other axis.
00:DDF3  16   8   LDA $30           ; Reload the control word in case horizontal expiry changed bit 0.
00:DDF5  16   8   BIT #$0002        ; Check bit 1 independently.
00:DDF8  16   8   BEQ $00:DDFD      ; If clear, continue to the later camera pass at $00:DDFD.
00:DDFA  16   8   JSR $E135         ; Run the separate vertical worker, which is not requested by the Gator helper here.
```

### 00:E104

Consume one horizontal tick and optionally add the unsigned amplitude to the camera X word.

```asm
; Source    M   X   Instruction       Interpretation
00:E104  16   8   SEP #$20          ; Select byte arithmetic for the timers.
00:E106   8   8   DEC $31           ; Decrement remaining duration before testing the phase.
00:E108   8   8   BEQ $00:E12E      ; An expired request skips both the divider and any displacement.
00:E10A   8   8   DEC $38           ; Decrement the phase countdown only while the request survives.
00:E10C   8   8   BNE $00:E118      ; Keep the previous phase if countdown remains nonzero.
00:E10E   8   8   LDA $3C
00:E110   8   8   EOR #$80          ; Flip the sign bit before the displacement test.
00:E112   8   8   STA $3C           ; Save the new phase. The first update with period one sets bit 7.
00:E114   8   8   LDA $36
00:E116   8   8   STA $38           ; Reload the countdown from the stored period.
00:E118   8   8   LDA $3C
00:E11A   8   8   BMI $00:E132      ; Bit 7 set selects the no-add path. It never subtracts the amplitude.
00:E11C   8   8   LDA $3A
00:E11E   8   8   STA $0000         ; Write the magnitude to absolute scratch $0000, not D+$00.
00:E121   8   8   STZ $0001         ; Zero-extend the amplitude to a word.
00:E124   8   8   REP #$21          ; Use 16-bit arithmetic with carry clear.
00:E126  16   8   LDA $05
00:E128  16   8   ADC $0000         ; Add the unsigned amplitude to the current camera X.
00:E12B  16   8   STA $05           ; Store the adjusted camera word at $1E5D. The separate background X is untouched.
00:E12D  16   8   RTS
```

### 00:E12E

Clear the horizontal enable bit at expiry.

```asm
; Source    M   X   Instruction       Interpretation
00:E12E   8   8   LDA #$01
00:E130   8   8   TRB $30           ; TRB removes only bit 0 and leaves the vertical enable and final phase intact.
```

### 00:E132

Return with the accumulator in word mode after expiry or a suppressed pulse.

```asm
; Source    M   X   Instruction       Interpretation
00:E132   8   8   REP #$20          ; Rejoin the camera dispatcher with M16.
00:E134  16   8   RTS
```

## Sources

- `docs/levels/native-level-animation.md`
- `docs/parity/native-level-animation/gator-source.json`
- `docs/parity/native-level-animation/gator-presentation.csv`
- `XSharp.Tests/NativeLevelAnimationTests.cs`
- `XSharp.Tests/StageEffectsTests.cs`

## Open questions

- The two object loops and the wider game schedule are not reconstructed here. The normal pass below supplies M8/X8 at the type dispatch. Other callers must establish compatible widths and a data bank mapping the low WRAM addresses.
- The camera dispatcher sets D to $1E58 at $00:DDE0..DDE3 and selects its normal mode before the shake tests. The later camera bounds pass, video publication and vertical shake internals are outside this note. Adding two to the camera word does not guarantee a two-pixel final image shift.
- The retained trace starts in progress. It contains no lagged rows and does not identify every writer to the shared random state. The local recurrence assumes binary arithmetic. No live run, visual match or full movie parity was tested.
