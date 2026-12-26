# X3 — Contact-triggered ascent, shake and return

X3 USA SHA-1 b226f7ec59283b05c1e276e2f433893f45027cac. The 15 native streams at $3C:CE4B have two type 3 placements for these IDs. Stage 01 row 8 at $3C:D199 is $05/$00 at (1104,1198). Stage 03 row 70 at $3C:DACC is $19/$11 at (4432,2464). Both rows match the packaged events and original_object entities. The slots share a controller and identical five-byte descriptors. With DBR $06 from $00:8038 their subtypes select integer heights 688 and 1472. Top contact starts half-pixel ascent. A camera test can instead hide the actor for 96 ticks before moving it below the view. The 40-count shake performs 39 byte-only adjustments, twenty upward and nineteen downward, for a net minus two modulo 256. Only shake explicitly transfers the actor displacement to the player. At state eight the indexed read uses $09E8 and the object selector $02 requests deferred removal. The custom X test starts with carry clear and accepts -55 through 312 relative to the camera. Y accepts -32 through 255.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor D in the $40-byte type 3 pool | +$01 | 1 | Primary byte offset. Four values share the active path. | `07:97CC`, `07:980A`, `07:990B` |
| Actor D in the $40-byte type 3 pool | +$02 | 1 | Unscaled even substate offset. $04 alone suppresses submission after the call. | `07:980C`, `07:982C`, `07:9831`, `07:9887` |
| Actor D in the $40-byte type 3 pool | +$03 | 1 | Shake destination marker. Zero leads to state eight. Six leads back to idle. | `07:980E`, `07:986F`, `07:98D1`, `07:9926` |
| Actor D in the $40-byte type 3 pool | +$05 | 2 | Integer X in pixels. The native origin is shifted 48 pixels from the placed X. | `07:97E3`, `07:97E9`, `07:9933` |
| Actor D in the $40-byte type 3 pool | +$07 | 3 | Y as a fractional byte and a 16-bit integer. Movement consumes all three bytes. Relocation overwrites the integer only. Shake touches only the low integer byte. | `07:9869`, `07:989B`, `07:98BC`, `07:98C2` |
| Actor D in the $40-byte type 3 pool | +$0A | 1 | Selector $05 or $19 from the event stream. | `80:DD20` |
| Actor D in the $40-byte type 3 pool | +$0B | 1 | Subtype. Bits 4 through 6 index height words. Bits 0 through 3 index a resource byte. The full byte is also compared against $11. | `07:97FF`, `07:98DD`, `07:98F5` |
| Actor D in the $40-byte type 3 pool | +$0E | 1 | Submission status. Previously set bit 7 is cleared by the normal dispatcher. State eight tests the residue before the custom view test. | `80:DD1E`, `07:9902`, `07:9959` |
| Actor D in the $40-byte type 3 pool | +$12 | 1 | Submission selector $0A. | `07:97FD` |
| Actor D in the $40-byte type 3 pool | +$1C | 2 | Upward-positive 8.8 velocity $0080. | `07:97F7`, `07:9869`, `07:9918` |
| Actor D in the $40-byte type 3 pool | +$20 | 2 | Collision descriptor word in data bank $06. The contact helper consumes its first four bytes as offsets and extents. | `07:97EE`, `07:9824` |
| Actor D in the $40-byte type 3 pool | +$22 | 4 | Previous integer X and Y saved by the dispatch path. Used for rider displacement. | `80:DD14`, `80:DD18`, `04:C085`, `04:C091` |
| Actor D in the $40-byte type 3 pool | +$2C | 1 | Contact flags. Start each allowed prepass at $80 and set bit zero on support. | `07:9822`, `04:C021`, `07:9847`, `07:98C6` |
| Actor D in the $40-byte type 3 pool | +$34 | 1 | Countdown. $60 for hidden delay or $28 for shake, decremented before testing. | `07:9877`, `07:9883`, `07:988E`, `07:98B2`, `07:9920` |
| Actor D in the $40-byte type 3 pool | +$35 | 1 | Even byte offset into the height table. | `07:9806`, `07:9851`, `07:9879` |
| Actor D in the $40-byte type 3 pool | +$36 | 2 | Original integer Y, preserved across relocation. | `07:97F2`, `07:989D`, `07:9912` |
| Actor D in the $40-byte type 3 pool | +$38 | 1 | Zero allows fresh contacts. A nonzero writer was not established. | `07:9810`, `07:981C`, `07:98FB` |
| Data bank $06 | $BCC3 | 4 | Contact offsets (0,14) and half-extents (48,16) for the first rectangle read by $04:CC5C. | `07:97EE`, `04:BFC7` |
| Data bank $06 | $BCCD | 2 | Verified entries for low nibbles zero and one. Each equals $02. Higher nibbles would read beyond these two observed bytes. | `07:98E2` |
| Data bank $06 | $BCCF | 4 | Two verified little-endian heights $02B0 and $05C0. Only offsets zero and two occur in the placed rows. | `07:9862` |
| Low WRAM | $1F18 | 1 | Live object resource selector, initially copied from the first checkpoint byte at $00:A1EA. | `07:98E5` |
| Low WRAM | $09E8 | 2 | Word at $09E0 plus the still-live substate offset eight. The sign of its difference from actor Y controls a view-status test. | `07:982C`, `07:982E`, `07:98EC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:FA39` | `20 FB` | `80` | `80:FB20` | `80:DD24` | Program-bank bridge for type 3 ID $05, indexed by twice the ID. |
| `80:FB21` | `CA 97 07` | encoded | `07:97CA` | `80:FB20` | Three-byte operand of the JSL for ID $05. Both bridges have the same destination. |
| `80:FA61` | `84 FB` | `80` | `80:FB84` | `80:DD24` | Program-bank bridge for type 3 ID $19, indexed by twice the ID. |
| `80:FB85` | `CA 97 07` | encoded | `07:97CA` | `80:FB84` | Three-byte operand of the JSL for ID $19. Both bridges have the same destination. |
| `07:97D1` | `DD 97` | `07` | `07:97DD` | `07:97CE` | Primary state offset $00. Two-byte pointer in bank $07. |
| `07:97D3` | `1C 98` | `07` | `07:981C` | `07:97CE` | Primary state offset $02. Two-byte pointer in bank $07. |
| `07:97D5` | `2D 99` | `07` | `07:992D` | `07:97CE` | Primary state offset $04. Two-byte pointer in bank $07. |
| `07:97D7` | `1C 98` | `07` | `07:981C` | `07:97CE` | Primary state offset $06. Two-byte pointer in bank $07. |
| `07:97D9` | `1C 98` | `07` | `07:981C` | `07:97CE` | Primary state offset $08. Two-byte pointer in bank $07. |
| `07:97DB` | `1C 98` | `07` | `07:981C` | `07:97CE` | Primary state offset $0A. Two-byte pointer in bank $07. |
| `07:983B` | `47 98` | `07` | `07:9847` | `07:982E` | Active byte offset $00 selects wait for support. |
| `07:983D` | `51 98` | `07` | `07:9851` | `07:982E` | Active byte offset $02 selects ascend. |
| `07:983F` | `8E 98` | `07` | `07:988E` | `07:982E` | Active byte offset $04 selects hidden delay. |
| `07:9841` | `B2 98` | `07` | `07:98B2` | `07:982E` | Active byte offset $06 selects shake. |
| `07:9843` | `DD 98` | `07` | `07:98DD` | `07:982E` | Active byte offset $08 selects resource and view check. |
| `07:9845` | `0E 99` | `07` | `07:990E` | `07:982E` | Active byte offset $0A selects return to starting Y. |
| `07:9838` | `31 99` | `07` | `07:9931` | `07:9837` | Custom camera test. |
| `07:9900` | `5C 99` | `07` | `07:995C` | `07:98FF` | No-op subtype $11 exit. |
| `07:9907` | `7F 98` | `07` | `07:987F` | `07:9906` | Re-enter the hidden path. |
| `07:97DE` | `5C E1 02` | encoded | `02:E15C` | `07:97DD` | Shared five-byte descriptor initializer. |
| `07:9819` | `67 B9 04` | encoded | `04:B967` | `07:9818` | Tail-call script selection. |
| `07:9825` | `AE BF 04` | encoded | `04:BFAE` | `07:9824` | Resolve player contact. |
| `07:9829` | `30 CA 04` | encoded | `04:CA30` | `07:9828` | Update player collision flags. |
| `07:986A` | `12 D8 02` | encoded | `02:D812` | `07:9869` | Move up by the stored velocity. |
| `07:98CC` | `7F C0 04` | encoded | `04:C07F` | `07:98CB` | Transfer displacement during shake. |
| `07:9919` | `12 D8 02` | encoded | `02:D812` | `07:9918` | Move in the return phase. |
| `07:992E` | `17 D9 02` | encoded | `02:D917` | `07:992D` | Release and clear the placement marker. |
| `07:9953` | `5B D6 02` | encoded | `02:D65B` | `07:9952` | Bypass the normal rectangle test after custom acceptance. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:DD10

Type 3 entry through the regular slot pass.

```asm
; Source    M   X   Instruction       Interpretation
80:DD10   8   8   REP #$20          ; Use the bank $80 LoROM mirror to match the dispatch directory. The regular pass at $00:DCC0 uses $40-byte slots and byte indices.
80:DD12  16   8   LDA $05
80:DD14  16   8   STA $22           ; Save the previous integer X of this actor.
80:DD16  16   8   LDA $08
80:DD18  16   8   STA $24           ; Save the previous integer Y for rider displacement.
80:DD1A  16   8   SEP #$20
80:DD1C   8   8   LDA #$80
80:DD1E   8   8   TRB $0E           ; Clear bit 7 of the prior submission byte, preserving the lower bits.
80:DD20   8   8   LDA $0A           ; Read the type 3 event ID.
80:DD22   8   8   ASL A
80:DD23   8   8   TAX               ; Double it in byte A and transfer the resulting byte offset.
80:DD24   8   8   JMP ($FA2F,X)     ; Program-bank word table. ID $05 indexes $FA39 and ID $19 indexes $FA61.
```

### 80:FB20

Stage 01 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FB20   8   8   JSL $0797CA       ; Type 3 ID $05 enters the shared controller.
80:FB24   8   8   RTS               ; Return locally to the slot loop.
```

### 80:FB84

Stage 03 bridge.

```asm
; Source    M   X   Instruction       Interpretation
80:FB84   8   8   JSL $0797CA       ; ID $19 enters exactly the same controller with its own descriptor and subtype.
80:FB88   8   8   RTS               ; Return locally to the slot loop.
```

### 07:97CA

Six primary phase vectors.

```asm
; Source    M   X   Instruction       Interpretation
07:97CA   8   8   SEP #$30          ; Force both widths to eight bits for each dispatch.
07:97CC   8   8   LDX $01           ; Use the unscaled phase byte.
07:97CE   8   8   JMP ($97D1,X)     ; Offsets $00 and $04 initialize or release the slot. Offsets $02, $06, $08 and $0A share the active routine. No local index check.
```

### 07:97DD

Position the actor and retain its starting height.

```asm
; Source    M   X   Instruction       Interpretation
07:97DD   8   8   JSL $02E15C       ; The shared descriptor loader uses five times ID minus five from $06:E28E. Rows $06:E2A2 and $06:E306 are identical on this revision. It returns M8/X8.
07:97E1   8   8   REP #$20
07:97E3  16   8   LDA $05
07:97E5  16   8   CLC
07:97E6  16   8   ADC #$0030
07:97E9  16   8   STA $05           ; Add 48 pixels to integer X once. The placed coordinates 1104 and 4432 become 1152 and 4480.
07:97EB  16   8   LDA #$BCC3
07:97EE  16   8   STA $20           ; Set the bank-$06 collision record pointer to $BCC3.
07:97F0  16   8   LDA $08
07:97F2  16   8   STA $36           ; Save integer Y only. The subpixel byte remains separate.
07:97F4  16   8   LDA #$0080
07:97F7  16   8   STA $1C           ; Vertical velocity $0080 is upward by half a pixel per call to $02:D812.
07:97F9  16   8   SEP #$20
07:97FB   8   8   LDA #$0A
07:97FD   8   8   STA $12           ; Use submission selector $0A.
07:97FF   8   8   LDA $0B
07:9801   8   8   LSR A
07:9802   8   8   LSR A
07:9803   8   8   LSR A
07:9804   8   8   AND #$0E          ; After three shifts and mask $0E, subtype bits 4 through 6 form an even byte offset.
07:9806   8   8   STA $35           ; Subtype $00 selects offset zero, subtype $11 selects offset two.
07:9808   8   8   LDA #$02
07:980A   8   8   STA $01           ; Choose active phase two.
07:980C   8   8   STZ $02           ; Begin in wait state.
07:980E   8   8   STZ $03           ; Clear the shake destination marker.
07:9810   8   8   STZ $38           ; Allow the contact prepass.
07:9812   8   8   LDA #$80
07:9814   8   8   STA $2C           ; Seed the platform flags with bit 7 set.
07:9816   8   8   LDA #$00
07:9818   8   8   JML $04B967       ; Tail-call the common script initializer with selector zero.
```

### 07:981C

Contact checks precede the substate, submission follows it.

```asm
; Source    M   X   Instruction       Interpretation
07:981C   8   8   LDA $38
07:981E   8   8   BNE $07:982C      ; A nonzero +$38 skips the flag reset and both contact calls. Only the zero initializer writes this byte locally.
07:9820   8   8   LDA #$80
07:9822   8   8   STA $2C           ; Reset +$2C to $80, clearing the previous top-contact bit.
07:9824   8   8   JSL $04BFAE       ; Resolve player overlap and potentially set this actor's bit 0.
07:9828   8   8   JSL $04CA30       ; Perform a second overlap check and update player flags at $0A04.
07:982C   8   8   LDX $02           ; Reload X from +$02 after the helpers have restored byte indices.
07:982E   8   8   JSR ($983B,X)     ; Index six local words by raw byte offset. The state $08 handler enters with X=$08.
07:9831   8   8   LDA $02           ; Test the resulting substate, so entering or leaving $04 changes submission immediately.
07:9833   8   8   CMP #$04
07:9835   8   8   BEQ $07:983A      ; Skip submission only for substate $04. This test does not inspect primary phase +$01.
07:9837   8   8   JSR $9931         ; Apply the controller's own camera bounds.
07:983A   8   8   RTL
```

### 07:9847

Wait for supported contact.

```asm
; Source    M   X   Instruction       Interpretation
07:9847   8   8   LDA $2C
07:9849   8   8   LSR A             ; Shift bit 0 into carry.
07:984A   8   8   BCC $07:9850      ; Return without movement or a script tick when carry is clear.
07:984C   8   8   LDA #$02
07:984E   8   8   STA $02           ; Choose ascent for the next pass. No repeated contact requirement is present in ascent.
07:9850   8   8   RTS
```

### 07:9851

Ascend until either the camera or height condition wins.

```asm
; Source    M   X   Instruction       Interpretation
07:9851   8   8   LDX $35           ; Load the precomputed even subtype offset.
07:9853   8   8   REP #$20
07:9855  16   8   LDA $08
07:9857  16   8   CLC
07:9858  16   8   ADC #$0030        ; Add 48 to current integer Y.
07:985B  16   8   CMP $1E60
07:985E  16   8   BMI $07:987F      ; A negative 16-bit result of Y + 48 minus camera top enters the hidden delay before the height test.
07:9860  16   8   LDA $08
07:9862  16   8   CMP $BCCF,X       ; Compare Y against $06:BCCF or $06:BCD1 for the two placed variants.
07:9865  16   8   SEP #$20
07:9867   8   8   BMI $07:986F      ; The sign flag survives SEP. At equality movement still occurs.
07:9869   8   8   JSL $02D812       ; Subtract the positive 8.8 velocity from the 24-bit Y coordinate.
07:986D   8   8   BRA $07:9889      ; Advance the script after moving.
```

### 07:986F

Queue the upper shake.

```asm
; Source    M   X   Instruction       Interpretation
07:986F   8   8   STZ $03           ; Zero selects state $08 when shaking ends.
07:9871   8   8   LDA #$06
07:9873   8   8   STA $02           ; Select the shared shake state.
07:9875   8   8   LDA #$28
07:9877   8   8   STA $34           ; Set its countdown to 40.
07:9879   8   8   LDA $35
07:987B   8   8   BNE $07:9889      ; Nonzero variant proceeds directly to the same script call.
07:987D   8   8   BRA $07:9889      ; Variant zero reaches the identical destination.
```

### 07:987F

Hide and delay for 96 updates.

```asm
; Source    M   X   Instruction       Interpretation
07:987F  16   8   SEP #$20          ; Restore byte A. A jump from $9906 may already have byte A.
07:9881   8   8   LDA #$60
07:9883   8   8   STA $34           ; Start a 96-count delay.
07:9885   8   8   LDA #$04
07:9887   8   8   STA $02           ; The post-dispatch check skips submission this same pass.
```

### 07:9889

Common ascent script step.

```asm
; Source    M   X   Instruction       Interpretation
07:9889   8   8   JSL $04B94A       ; Advance the script on the movement, upper shake and hidden-delay entry paths.
07:988D   8   8   RTS
```

### 07:988E

Wait, then relocate below the current view.

```asm
; Source    M   X   Instruction       Interpretation
07:988E   8   8   DEC $34
07:9890   8   8   BNE $07:98AD      ; Advance the script on every nonterminal delay tick.
07:9892   8   8   REP #$20
07:9894  16   8   LDA $1E60
07:9897  16   8   CLC
07:9898  16   8   ADC #$0100        ; Use the current camera Y plus 256, independent of the entry position.
07:989B  16   8   STA $08           ; Overwrite only integer Y. The fractional byte at +$07 survives.
07:989D  16   8   CMP $36           ; Compare the relocated integer coordinate against the saved height.
07:989F  16   8   SEP #$20
07:98A1   8   8   BPL $07:98A9      ; A clear sign bit, including equality, selects the return state.
07:98A3   8   8   LDA #$02
07:98A5   8   8   STA $02           ; A negative result resumes ordinary ascent instead.
07:98A7   8   8   BRA $07:98AD      ; Finish the delay update without moving.
```

### 07:98A9

Return selection and common delay tick.

```asm
; Source    M   X   Instruction       Interpretation
07:98A9   8   8   LDA #$0A
07:98AB   8   8   STA $02           ; Choose state $0A.
07:98AD   8   8   JSL $04B94A       ; Advance the script even when the delay has ended.
07:98B1   8   8   RTS
```

### 07:98B2

Count down and move on odd ticks.

```asm
; Source    M   X   Instruction       Interpretation
07:98B2   8   8   DEC $34           ; Decrement before testing. Starting at 40 leaves 39 nonzero results.
07:98B4   8   8   LDA $34
07:98B6   8   8   BEQ $07:98D1      ; On zero select the next state without movement.
07:98B8   8   8   BIT #$01
07:98BA   8   8   BEQ $07:98C2      ; Even remaining counts take the downward branch.
07:98BC   8   8   DEC $08           ; Only the low integer Y byte changes. No borrow reaches +$09.
07:98BE   8   8   DEC $08           ; The second decrement completes a two-unit step modulo 256.
07:98C0   8   8   BRA $07:98C6      ; Check rider contact.
```

### 07:98C2

Even ticks and conditional rider transfer.

```asm
; Source    M   X   Instruction       Interpretation
07:98C2   8   8   INC $08           ; Increment the low integer byte twice without carrying into +$09.
07:98C4   8   8   INC $08
07:98C6   8   8   LDA $2C           ; Recheck the contact bit recorded before movement.
07:98C8   8   8   LSR A
07:98C9   8   8   BCC $07:98DC      ; Skip player displacement if bit 0 was clear.
07:98CB   8   8   JSL $04C07F       ; Apply the full integer difference since the saved position to the player. This call occurs only in shake.
07:98CF   8   8   BRA $07:98DC      ; No script tick during shake.
```

### 07:98D1

Finish a return shake.

```asm
; Source    M   X   Instruction       Interpretation
07:98D1   8   8   LDA $03
07:98D3   8   8   BEQ $07:98D8      ; Zero means the upper shake.
07:98D5   8   8   STZ $02           ; Nonzero resets the substate to wait. No final correction of the two-unit net displacement.
07:98D7   8   8   RTS
```

### 07:98D8

Finish the upper shake.

```asm
; Source    M   X   Instruction       Interpretation
07:98D8   8   8   LDA #$08
07:98DA   8   8   STA $02           ; Select substate $08.
07:98DC   8   8   RTS               ; Several other paths return at this same instruction.
```

### 07:98DD

Gate retirement and test an indexed player word.

```asm
; Source    M   X   Instruction       Interpretation
07:98DD   8   8   LDA $0B
07:98DF   8   8   AND #$0F          ; The low nibble indexes a byte table independently of the high-nibble height offset.
07:98E1   8   8   TAY
07:98E2   8   8   LDA $BCCD,Y       ; Both placed low nibbles, zero and one, read $02 from bank $06.
07:98E5   8   8   CMP $1F18         ; Compare the selected byte with the object resource selector.
07:98E8   8   8   BEQ $07:9909      ; Equality schedules primary phase four.
07:98EA   8   8   REP #$20
07:98EC  16   8   LDA $09E0,X       ; X is still $08 from the substate dispatch. The word read is $09E8, spanning player +$10 and +$11. The unindexed coordinate at $09E0 is a different field.
07:98EF  16   8   CMP $08           ; Compare that word to the actor integer Y.
07:98F1  16   8   SEP #$20
07:98F3   8   8   BPL $07:9902      ; A nonnegative 16-bit subtraction reaches the prior submission test.
07:98F5   8   8   LDA $0B
07:98F7   8   8   CMP #$11
07:98F9   8   8   BNE $07:98DC      ; When the sign is set, subtypes other than $11 return immediately.
07:98FB   8   8   LDA $38
07:98FD   8   8   BNE $07:98DC      ; A nonzero prepass gate also returns immediately.
07:98FF   8   8   JMP $995C         ; The exact $11 case with zero gate jumps to a bare RTS. This branch does not create another actor.
```

### 07:9902

Conditional re-entry into the hidden delay.

```asm
; Source    M   X   Instruction       Interpretation
07:9902   8   8   LDA $0E           ; Read +$0E before this pass submits the actor.
07:9904   8   8   BNE $07:990D      ; A nonzero value preserves state eight.
07:9906   8   8   JMP $987F         ; A zero value restarts the 96-count sequence and advances the script.
```

### 07:9909

Defer removal by one dispatch.

```asm
; Source    M   X   Instruction       Interpretation
07:9909   8   8   LDA #$04
07:990B   8   8   STA $01           ; Change only the primary phase. The common tail still sees substate eight and can submit once more.
07:990D   8   8   RTS
```

### 07:990E

Ascend toward the saved integer Y.

```asm
; Source    M   X   Instruction       Interpretation
07:990E   8   8   REP #$20
07:9910  16   8   LDA $08
07:9912  16   8   CMP $36           ; Compare the integer coordinate only.
07:9914  16   8   SEP #$20
07:9916   8   8   BEQ $07:991E      ; An exact integer match starts the lower shake, regardless of the fractional byte.
07:9918   8   8   JSL $02D812       ; Otherwise take the same half-pixel upward step. This state has no camera threshold test.
07:991C   8   8   BRA $07:9928      ; Advance the current script.
```

### 07:991E

Start the return shake.

```asm
; Source    M   X   Instruction       Interpretation
07:991E   8   8   LDA #$28
07:9920   8   8   STA $34           ; Set 40 ticks.
07:9922   8   8   LDA #$06
07:9924   8   8   STA $02           ; Choose shake substate six.
07:9926   8   8   STA $03           ; Store the same nonzero value as the destination marker.
07:9928   8   8   JSL $04B94A       ; Tick the script on this transition.
07:992C   8   8   RTS
```

### 07:992D

Release and rearm.

```asm
; Source    M   X   Instruction       Interpretation
07:992D   8   8   JML $02D917       ; Tail-call $02:D917, which clears a nonzero marker via +$0C before clearing the live slot state.
```

### 07:9931

Controller-specific draw test.

```asm
; Source    M   X   Instruction       Interpretation
07:9931   8   8   REP #$21          ; REP #$21 clears both M and carry.
07:9933  16   8   LDA $05
07:9935  16   8   SBC $1E5D         ; No intervening SEC. This computes X minus scroll X minus one.
07:9938  16   8   CLC
07:9939  16   8   ADC #$0038
07:993C  16   8   CMP #$0170        ; After adding 56, require an unsigned word below 368.
07:993F  16   8   BCS $07:9957      ; In normal coordinates the inclusive X interval relative to the camera is -55 through 312.
07:9941  16   8   SEC               ; The vertical subtraction starts with carry set.
07:9942  16   8   LDA $08
07:9944  16   8   SBC $1E60
07:9947  16   8   CLC
07:9948  16   8   ADC #$0020
07:994B  16   8   CMP #$0120        ; Y minus scroll Y plus 32 must be below 288.
07:994E  16   8   BCS $07:9957      ; Inclusive Y interval is -32 through 255.
07:9950  16   8   SEP #$20
07:9952   8   8   JSL $02D65B       ; Enter $02:D65B after its generic rectangle test, setting +$0E to $81 before submission.
07:9956   8   8   RTS
```

### 07:9957

Outside the custom rectangle.

```asm
; Source    M   X   Instruction       Interpretation
07:9957  16   8   SEP #$20
07:9959   8   8   STZ $0E           ; Clear the submission byte without directly removing this actor.
07:995B   8   8   RTS
```

### 07:995C

Subtype $11 return.

```asm
; Source    M   X   Instruction       Interpretation
07:995C   8   8   RTS               ; The branch from $98FF ends here without another action.
```

### 04:BFAE

Player contact admission for the platform.

```asm
; Source    M   X   Instruction       Interpretation
04:BFAE   8   8   PHP
04:BFAF   8   8   SEP #$20
04:BFB1   8   8   REP #$10          ; Word indices allow a full player address.
04:BFB3   8  16   BIT $0CD3
04:BFB6   8  16   BVS $04:BFCD      ; Skip resolution on $0CD3 bit 6.
04:BFB8   8  16   LDA $0A3C
04:BFBB   8  16   BNE $04:BFCD      ; A nonzero $0A3C also prevents resolution.
04:BFBD   8  16   LDA $09FF
04:BFC0   8  16   AND #$7F
04:BFC2   8  16   BEQ $04:BFCD      ; Require a nonzero low seven bits at $09FF.
04:BFC4   8  16   LDX #$09D8        ; Select the player slot.
04:BFC7   8  16   JSL $04CC5C       ; The common rectangle tester returns carry on overlap and restores X. Signed displacements use $0000 and $0002, magnitudes use $0004 and $0006.
04:BFCB   8  16   BCS $04:BFD0      ; Enter the correction path on overlap.
04:BFCD   8  16   PLP               ; Restore the outer status on a skipped test.
```

### 04:BFCE

Return without a correction.

```asm
; Source    M   X   Instruction       Interpretation
04:BFCE   8   8   RTL               ; Byte caller widths have been restored.
```

### 04:BFD0

Choose the correction axis.

```asm
; Source    M   X   Instruction       Interpretation
04:BFD0   8  16   REP #$20
04:BFD2  16  16   STX $0010         ; Preserve the contacted slot address.
04:BFD5  16  16   TXY
04:BFD6  16  16   LDA $0005,Y
04:BFD9  16  16   SEC
04:BFDA  16  16   SBC $0022,Y
04:BFDD  16  16   STA $0008         ; Record its integer X change.
04:BFE0  16  16   LDA $0006
04:BFE3  16  16   CMP #$0008        ; Use the positive vertical overlap magnitude.
04:BFE6  16  16   BCC $04:C016      ; Values below eight qualify for the vertical branch. The side branch above this threshold does not set the support bit.
```

### 04:C016

Establish support on the upper side.

```asm
; Source    M   X   Instruction       Interpretation
04:C016  16  16   LDX #$0008
04:C019  16  16   LDY $0002         ; Signed vertical overlap from the rectangle test.
04:C01C  16  16   BPL $04:C046      ; A clear sign selects the other side without setting support.
04:C01E  16  16   LDA #$0001
04:C021  16  16   TSB $2C           ; Set bit zero in the platform contact word. This is the bit used at $07:9849 and $07:98C8.
04:C023  16  16   LDA $0010
04:C026  16  16   CMP #$09D8
04:C029  16  16   BNE $04:C031      ; Apply the two following word clears only for the player target.
04:C02B  16  16   STZ $0A7F         ; Reset the player word at $0A7F.
04:C02E  16  16   STZ $0A8C         ; Reset the player word at $0A8C.
04:C031  16  16   LDX #$0004        ; Contact mask four will be applied to the player.
04:C034  16  16   LDA $0006
04:C037  16  16   CMP #$0004
04:C03A  16  16   BCC $04:C03F      ; Use overlap directly below four.
04:C03C  16  16   LDA #$0003        ; Otherwise use three.
04:C03F  16  16   DEC A
04:C040  16  16   EOR #$FFFF
04:C043  16  16   INC A             ; Negate the decremented magnitude to form the correction.
04:C044  16  16   BRA $04:C06C      ; Apply the displacement to the player.
```

### 04:C06C

Commit vertical correction and contact flags.

```asm
; Source    M   X   Instruction       Interpretation
04:C06C  16  16   LDY $0010         ; Recover the target slot.
04:C06F  16  16   CLC
04:C070  16  16   ADC $0008,Y
04:C073  16  16   STA $0008,Y       ; Write the adjusted integer Y.
04:C076  16  16   TXA
04:C077  16  16   ORA $002C,Y
04:C07A  16  16   STA $002C,Y       ; OR the selected mask into the target contact word.
04:C07D  16  16   PLP               ; Restore the original caller widths.
```

### 04:C07E

Return after correction.

```asm
; Source    M   X   Instruction       Interpretation
04:C07E   8   8   RTL               ; Resume the platform prepass.
```

### 04:CA30

Second player overlap test.

```asm
; Source    M   X   Instruction       Interpretation
04:CA30   8   8   PHP
04:CA31   8   8   REP #$10
04:CA33   8  16   LDX #$09D8        ; Select the same player slot again.
04:CA36   8  16   JSL $04CC5C       ; Repeat the rectangle test after any position correction.
04:CA3A   8  16   BCC $04:CA50      ; No overlap leaves the player flags unchanged.
04:CA3C   8  16   LDA #$80
04:CA3E   8  16   TSB $0A04         ; Set player contact bit 7.
04:CA41   8  16   LDA #$40
04:CA43   8  16   TSB $0A04         ; Initially set bit 6 as well.
04:CA46   8  16   LDY $0000
04:CA49   8  16   BPL $04:CA50      ; Keep bit 6 on nonnegative horizontal displacement.
04:CA4B   8  16   LDA #$40
04:CA4D   8  16   TRB $0A04         ; Otherwise clear bit 6.
04:CA50   8  16   PLP               ; Restore byte indices before the platform loads its substate.
```

### 04:CA51

Return to the substate dispatch.

```asm
; Source    M   X   Instruction       Interpretation
04:CA51   8   8   RTL               ; The caller next loads X from +$02.
```

### 04:C07F

Transfer the integer shake displacement to the player.

```asm
; Source    M   X   Instruction       Interpretation
04:C07F   8   8   PHP
04:C080   8   8   REP #$20
04:C082  16   8   LDA $05
04:C084  16   8   SEC
04:C085  16   8   SBC $22           ; Subtract the actor X sampled by the regular slot pass.
04:C087  16   8   CLC
04:C088  16   8   ADC $09DD
04:C08B  16   8   STA $09DD         ; Apply that difference to integer player X.
04:C08E  16   8   LDA $08
04:C090  16   8   SEC
04:C091  16   8   SBC $24           ; Subtract the saved integer Y. A low-byte wrap in the shake is visible in the full word difference.
04:C093  16   8   CLC
04:C094  16   8   ADC $09E0
04:C097  16   8   STA $09E0         ; Apply the entire difference to integer player Y.
04:C09A  16   8   SEP #$20
04:C09C   8   8   PLP               ; Restore the incoming mode.
```

### 04:C09D

Return after carrying the player.

```asm
; Source    M   X   Instruction       Interpretation
04:C09D   8   8   RTL               ; Return to $07:98CF.
```

## Sources

- `EnemyExtractor/RomImage.cs`
- `MegaEDXCore/MegaEDX/MMXCore.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp.LevelSandbox/Assets/Levels/X3/01.xlevel`
- `XSharp.LevelSandbox/Assets/Levels/X3/03.xlevel`
- `XSharp/Engine/IO/LevelEntityLoader.cs`
- `XSharp/Engine/StageProgress.cs`
- `XSharp/Engine/BaseEngine.cs`
- `XSharp.Enemies.X3/Roster.cs`

## Open questions

- The package loader delegates these original objects to AddObjectEvent. Its X3 fallback has no $05 or $19 route and the checked X3 enemy roster supplied neither ID. Optional modules could provide their own binding. The X3 vertical lift fallback uses ID $26 with a different native target, $07:E3DE. No proper name is assigned here.
- Both placed subtype rows were verified, with no local bounds check for other nibble combinations. A writer setting +$38, the intended interpretation of the indexed player word and any external rider adjustments remain unconfirmed. The $11 jump to $995C ends at RTS. No local child allocation was found.
- The camera and shake bounds were checked arithmetically. No runtime capture establishes player ride duration, resource changes, visibility, or equivalence with an active host controller.
