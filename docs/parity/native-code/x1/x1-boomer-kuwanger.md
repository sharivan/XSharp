# X1 — Boomer Kuwanger warp destinations, arrival and next action

X1 USA v1.0. On a warp, a single two-bit draw selects one of three offsets from the player's current integer X or a camera-relative endpoint. The choice is latched before disappearance. Carry decides both sign and equality. Travel checks contact before comparing the moved position to the latched word. Recovery may consume a queued repeat without another action draw or a grab check. For XSharp, preserve 16-bit arithmetic, draw order, and the distinction between picking a target and actually arriving there. Static ROM review only.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Kuwanger actor direct page | +$01 | 1 | Primary phase offset. Combat is $04. | `87:8A7E` |
| Kuwanger actor direct page | +$02 | 1 | Combat table byte offset. Dash $00, throw $02, warp $04, grab $06, recoil $08. | `87:8C1E`, `87:8F3E`, `87:9122`, `87:903C`, `87:9072` |
| Kuwanger actor direct page | +$03 | 1 | Warp phase offset. Setup $00, departure $02, movement $04, arrival $06, recovery $08. Recoil can inspect the interrupted phase. | `87:8E5A`, `87:8E6B`, `87:8E99`, `87:8EDD`, `87:8EFC`, `87:8F17`, `87:906A` |
| Kuwanger actor direct page | +$05 | 2 | Integer world X in pixels. The snap writes these two bytes, leaving the fractional byte at +$04 untouched. | `87:90FE`, `87:8E75`, `87:8EC5`, `87:8ED7`, `87:8F27` |
| Kuwanger actor direct page | +$0A | 1 | Regular event ID $05 indexes the two-byte dispatch vector after doubling. | `80:D556` |
| Kuwanger actor direct page | +$0F | 1 | Script marker. Bit 7 switches departure from advancing the script to waiting for flicker. | `87:8E8F`, `87:8EA4` |
| Kuwanger actor direct page | +$11 | 1 | Facing in bit 6. Set for right, clear for left in the grab test. | `87:9152`, `87:9161` |
| Kuwanger actor direct page | +$1A | 2 | Signed horizontal velocity in units of 1/256 pixel per movement update. | `87:8E7F`, `87:8EB5` |
| Kuwanger actor direct page | +$27 | 1 | HP in bits 0..6. The recoil chain gate accepts values below 17. | `87:901D`, `87:901F` |
| Kuwanger actor direct page | +$2B | 1 | Either horizontal contact bit in mask $03 terminates travel without snapping. | `87:8EBD`, `87:8EBF` |
| Kuwanger actor direct page | +$32 | 1 | Additional warp count. Positive values win over the ordinary action draw on the last recovery tick. | `87:9038`, `87:9019`, `87:8F11`, `87:8F15` |
| Kuwanger actor direct page | +$34 | 1 | Recovery timer initialized to eight and predecremented at recovery dispatch. | `87:8F00`, `87:8F0D` |
| Kuwanger actor direct page | +$35 | 1 | Nonzero while the horn is away. This blocks the recoil chain gate and close-range override. | `87:9015`, `87:9131` |
| Kuwanger actor direct page | +$38 | 1 | Hidden latch, set on departure marker and cleared after arrival flicker. | `87:8EAE`, `87:8F02`, `87:8CC9` |
| Kuwanger actor direct page | +$39 | 1 | Flicker countdown. Counts of 20 bracket movement, which refreshes it to two. Contact reads it before decrement. | `87:8EAA`, `87:8EB3`, `87:8EE7`, `87:8EF0`, `87:8CCD`, `87:8CE8` |
| Kuwanger actor direct page | +$3A | 2 | Temporary positive offset for draws 0..2, then the latched integer world X destination for all four draws. | `87:90E3`, `87:90F5`, `87:90F9`, `87:90FB`, `87:9110`, `87:8E72`, `87:8EC8` |
| Kuwanger actor direct page | +$3E | 1 | Saved action offset used when recoil does not directly force another warp. | `87:9041` |
| Low WRAM mirror | $0BA6 | 2 | Shared generator state. The returned byte is the updated low byte. | `84:9089`, `84:9094`, `84:909B` |
| Low WRAM mirror | $0BAD | 2 | Player integer world X. Sampled at setup and again after travel for the next action. | `87:90E5`, `87:90F0`, `87:9101`, `87:8F23` |
| Low WRAM mirror | $1E4D | 2 | Camera left in world pixels. Supplies the comparison origin and the endpoint base. | `87:90ED`, `87:910D` |
| Low WRAM mirror | $0000 | 2 | Temporary exclusive grab distance in pixels, initialized to 32 for the recovery check. | `87:9115`, `87:9118`, `87:914B`, `87:915A` |
| ROM bank $86 | $C5C3 | 16 | Sixteen one-byte combat offsets for distance at least 128. Index is the low nibble of the draw. | `87:8F36` |
| ROM bank $86 | $C5D3 | 16 | Sixteen one-byte combat offsets for distance below 128. Index is the low nibble of the draw. | `87:8F3B` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Regular active-slot call. |
| `80:F8FD` | `E0 F9` | `80` | `80:F9E0` | `80:D55A` | Event $05 word at $F8F3 + 2*5 in bank $80. |
| `80:F9E1` | `7E 8A 87` | encoded | `87:8A7E` | `80:F9E0` | Long entry into the event $05 controller. |
| `87:8A87` | `1A 8C` | `87` | `87:8C1A` | `87:8A80` | Third primary phase, at byte offset four. |
| `87:8CF2` | `FC 8C` | `87` | `87:8CFC` | `87:8C20` | Dash. Bank $87 word at table offset $00. |
| `87:8CF4` | `E6 8D` | `87` | `87:8DE6` | `87:8C20` | Throw. Bank $87 word at table offset $02. |
| `87:8CF6` | `5A 8E` | `87` | `87:8E5A` | `87:8C20` | Warp. Bank $87 word at table offset $04. |
| `87:8CF8` | `46 8F` | `87` | `87:8F46` | `87:8C20` | Grab. Bank $87 word at table offset $06. |
| `87:8CFA` | `F4 8F` | `87` | `87:8FF4` | `87:8C20` | Recoil. Bank $87 word at table offset $08. |
| `87:8E5F` | `69 8E` | `87` | `87:8E69` | `87:8E5C` | Target setup. Bank $87 word at table offset $00. |
| `87:8E61` | `8F 8E` | `87` | `87:8E8F` | `87:8E5C` | Departure. Bank $87 word at table offset $02. |
| `87:8E63` | `B1 8E` | `87` | `87:8EB1` | `87:8E5C` | Horizontal travel. Bank $87 word at table offset $04. |
| `87:8E65` | `EC 8E` | `87` | `87:8EEC` | `87:8E5C` | Arrival. Bank $87 word at table offset $06. |
| `87:8E67` | `05 8F` | `87` | `87:8F05` | `87:8E5C` | Recovery. Bank $87 word at table offset $08. |
| `87:90CE` | `D6 90` | `87` | `87:90D6` | `87:90CB` | 28-pixel offset. Bank $87 word at table offset $00. |
| `87:90D0` | `DB 90` | `87` | `87:90DB` | `87:90CB` | 48-pixel offset. Bank $87 word at table offset $02. |
| `87:90D2` | `E0 90` | `87` | `87:90E0` | `87:90CB` | 80-pixel offset. Bank $87 word at table offset $04. |
| `87:90D4` | `FE 90` | `87` | `87:90FE` | `87:90CB` | Camera-relative endpoint. Bank $87 word at table offset $06. |
| `87:8E6E` | `C1 90` | `87` | `87:90C1` | `87:8E6D` | Choose and latch the destination. |
| `87:904A` | `6A 90` | `87` | `87:906A` | `87:9043` | Saved action $04 selects the interrupted-warp check. |
| `87:8F43` | `13 91` | `87` | `87:9113` | `87:8F42` | Check for grab after the ordinary selection or during recovery. |
| `87:911C` | `31 91` | `87` | `87:9131` | `87:911B` | Shared reach and facing test. |
| `87:90C2` | `86 90 84` | encoded | `84:9086` | `87:90C1` | Destination choice uses the shared draw. |
| `87:8F1B` | `86 90 84` | encoded | `84:9086` | `87:8F1A` | Post-warp action uses the shared draw. |
| `87:9026` | `86 90 84` | encoded | `84:9086` | `87:9025` | Chain eligibility uses the shared draw. |
| `87:9030` | `86 90 84` | encoded | `84:9086` | `87:902F` | Repeat count uses the shared draw. |
| `87:8EB6` | `3E 82 82` | encoded | `82:823E` | `87:8EB5` | Horizontal integration precedes collision. |
| `87:8EBA` | `BE 91 84` | encoded | `84:91BE` | `87:8EB9` | Horizontal terrain resolution precedes the contact-bit test. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D500

Establish the regular actor direct page and eight-bit call widths.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20          ; Select a word accumulator before loading the first slot.
80:D502  16   8   LDA #$0E68
80:D505  16   8   TCD               ; Set D to this actor. The loop advances D in $40-byte steps.
80:D506  16   8   SEP #$30          ; SEP #$30 selects byte accumulator and byte indexes on each pass.
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip an inactive slot.
80:D50C   8   8   JSR $D546         ; Run the regular actor switch.
80:D50F   8   8   REP #$21          ; Widen A and clear carry for the next slot calculation.
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Continue below the exclusive end $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Reach the event handler through a word table in bank $80.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Save the old integer X before combat movement.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Save the old integer Y.
80:D550  16   8   SEP #$20          ; Return to byte A. Indexes have remained eight-bit since $80:D506.
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E
80:D556   8   8   LDA $0A           ; Event $05 becomes byte index $0A after the shift.
80:D558   8   8   ASL A
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; Read the little-endian handler at $80:F8FD for this event.
```

### 80:F9E0

Enter the bank $87 body controller.

```asm
; Source    M   X   Instruction       Interpretation
80:F9E0   8   8   JSL $878A7E       ; The long call preserves the slot direct page and starts with M8/X8.
80:F9E4   8   8   RTS
```

### 87:8A7E

Select the primary phase.

```asm
; Source    M   X   Instruction       Interpretation
87:8A7E   8   8   LDX $01           ; Use the phase byte directly as an even byte offset.
87:8A80   8   8   JMP ($8A83,X)     ; Combat uses offset $04.
```

### 87:8C1A

Select one of five combat actions.

```asm
; Source    M   X   Instruction       Interpretation
87:8C1A   8   8   LDA $33
87:8C1C   8   8   TSB $11           ; Restore the masked status bits before acting.
87:8C1E   8   8   LDX $02           ; Load action as a byte offset, without doubling.
87:8C20   8   8   JSR ($8CF2,X)     ; Action $04 selects warp. Return to $87:8C23 after the substate finishes.
```

### 87:8E5A

Dispatch five warp substates.

```asm
; Source    M   X   Instruction       Interpretation
87:8E5A   8   8   LDX $03           ; Offsets $00,$02,$04,$06,$08 address consecutive two-byte entries.
87:8E5C   8   8   JMP ($8E5F,X)     ; Tail dispatch leaves the combat JSR return address on the stack.
```

### 87:8E69

Latch the destination before starting the departure animation.

```asm
; Source    M   X   Instruction       Interpretation
87:8E69   8   8   LDA #$02
87:8E6B   8   8   STA $03           ; Switch to departure wait.
87:8E6D   8   8   JSR $90C1         ; The chooser returns with a word accumulator on every path.
```

### 87:90C1

Select a target with one random draw.

```asm
; Source    M   X   Instruction       Interpretation
87:90C1   8   8   JSL $849086       ; Shared generator restores flags and hence M8/X8 before returning.
87:90C5   8   8   AND #$03          ; Keep bits 0 and 1 only.
87:90C7   8   8   ASL A             ; Convert the value to an even offset from zero to six.
87:90C8   8   8   TAX
87:90C9   8   8   REP #$20          ; Widen A for coordinates. X remains a byte.
87:90CB  16   8   JMP ($90CE,X)     ; Dispatch within bank $87. Each destination path returns directly to $87:8E70.
```

### 87:90D6

Choice zero.

```asm
; Source    M   X   Instruction       Interpretation
87:90D6  16   8   LDA #$001C        ; Use a distance of 28 pixels.
87:90D9  16   8   BRA $87:90E3      ; Share target sign selection.
```

### 87:90DB

Choice one.

```asm
; Source    M   X   Instruction       Interpretation
87:90DB  16   8   LDA #$0030        ; Use a distance of 48 pixels.
87:90DE  16   8   BRA $87:90E3      ; Share target sign selection.
```

### 87:90E0

Choice two.

```asm
; Source    M   X   Instruction       Interpretation
87:90E0  16   8   LDA #$0050        ; Use a distance of 80 pixels and fall through.
```

### 87:90E3

Compare the wrapped player coordinate minus 128 against camera left.

```asm
; Source    M   X   Instruction       Interpretation
87:90E3  16   8   STA $3A           ; Temporarily store the positive offset in the destination word.
87:90E5  16   8   LDA $0BAD
87:90E8  16   8   SEC
87:90E9  16   8   SBC #$0080        ; Subtract $80 from player X in 16 bits.
87:90EC  16   8   SEC               ; Reset carry. The first subtraction's borrow cannot affect the second.
87:90ED  16   8   SBC $1E4D         ; Carry now means unsigned ((playerX - 128) & $FFFF) >= cameraLeft.
87:90F0  16   8   LDA $0BAD         ; Reload player X without disturbing carry.
87:90F3  16   8   BCS $87:90F9      ; Equality chooses subtraction. In particular, an exact midpoint chooses left.
87:90F5  16   8   ADC $3A           ; On fall-through carry is already clear, so add the exact offset.
87:90F7  16   8   BRA $87:90FB      ; Skip the subtract path.
```

### 87:90F9

Finish the player-relative target.

```asm
; Source    M   X   Instruction       Interpretation
87:90F9  16   8   SBC $3A           ; Carry is set on entry, so subtract the exact offset.
87:90FB  16   8   STA $3A           ; Replace the temporary distance with the final integer X on both paths.
87:90FD  16   8   RTS
```

### 87:90FE

Choice three uses camera-relative endpoints.

```asm
; Source    M   X   Instruction       Interpretation
87:90FE  16   8   LDA $05
87:9100  16   8   SEC
87:9101  16   8   SBC $0BAD         ; Compare body X against player X as unsigned words.
87:9104  16   8   LDA #$0020
87:9107  16   8   BCS $87:910C      ; A body at or right of the player keeps offset 32, including a tie.
87:9109  16   8   LDA #$00E0        ; A body left of the player selects 224.
87:910C  16   8   CLC               ; Discard the comparison carry before adding the camera origin.
87:910D  16   8   ADC $1E4D
87:9110  16   8   STA $3A           ; Commit the absolute endpoint, with no player-relative offset.
87:9112  16   8   RTS
```

### 87:8E70

Fix the horizontal velocity from the latched destination.

```asm
; Source    M   X   Instruction       Interpretation
87:8E70  16   8   REP #$20          ; The chooser leaves M16. REP keeps that width.
87:8E72  16   8   LDA $3A
87:8E74  16   8   SEC
87:8E75  16   8   SBC $05           ; Subtract current integer X from the target to set carry.
87:8E77  16   8   LDA #$0800
87:8E7A  16   8   BCS $87:8E7F      ; A target at or right of the body keeps +$0800, including equality.
87:8E7C  16   8   LDA #$F800        ; A smaller target selects -$0800.
87:8E7F  16   8   STA $1A           ; Store signed 8.8 velocity, eight pixels per movement update.
87:8E81  16   8   SEP #$20          ; Restore M8 for the selector and sound request.
87:8E83   8   8   LDA #$02
87:8E85   8   8   JSR $90B1         ; Request selector index two through the horn-dependent helper.
87:8E88   8   8   LDA #$50
87:8E8A   8   8   JSL $8088A2       ; Issue departure command $50.
87:8E8E   8   8   RTS
```

### 87:8E8F

Wait for the departure marker and then for flicker expiry.

```asm
; Source    M   X   Instruction       Interpretation
87:8E8F   8   8   LDA $0F
87:8E91   8   8   BPL $87:8EA0      ; If marker bit 7 is clear, advance the script instead.
87:8E93   8   8   LDA $39
87:8E95   8   8   BNE $87:8E9F      ; With the marker set, return while the countdown is nonzero.
87:8E97   8   8   LDA #$04
87:8E99   8   8   STA $03           ; Arm travel for the next dispatch, without moving now.
87:8E9B   8   8   LDA #$02
87:8E9D   8   8   STA $39           ; Refresh flicker to two.
87:8E9F   8   8   RTS
```

### 87:8EA0

Detect the first update that sets the marker.

```asm
; Source    M   X   Instruction       Interpretation
87:8EA0   8   8   JSL $848EEA       ; Advance the animation script.
87:8EA4   8   8   LDA $0F
87:8EA6   8   8   BPL $87:8EB0      ; Skip hiding while the new marker is clear.
87:8EA8   8   8   LDA #$14
87:8EAA   8   8   STA $39           ; Start a 20-count flicker.
87:8EAC   8   8   LDA #$01
87:8EAE   8   8   STA $38           ; Set the hidden latch.
87:8EB0   8   8   RTS
```

### 87:8EB1

Apply travel before the arrival tests.

```asm
; Source    M   X   Instruction       Interpretation
87:8EB1   8   8   LDA #$02
87:8EB3   8   8   STA $39           ; Keep refreshing the short flicker while moving.
87:8EB5   8   8   JSL $82823E       ; Apply the horizontal velocity before testing distance.
87:8EB9   8   8   JSL $8491BE       ; Resolve horizontal terrain at the moved position.
87:8EBD   8   8   LDA $2B
87:8EBF   8   8   AND #$03          ; Inspect only the two side-contact bits.
87:8EC1   8   8   BNE $87:8ED9      ; Either bit skips the coordinate snap, preserving the terrain result.
87:8EC3   8   8   REP #$20
87:8EC5  16   8   LDA $05
87:8EC7  16   8   SEC
87:8EC8  16   8   SBC $3A           ; Compute moved integer X minus latched target.
87:8ECA  16   8   BCS $87:8ED0      ; If there is no borrow, the difference is already the magnitude.
87:8ECC  16   8   EOR #$FFFF        ; Otherwise complement and increment for the word magnitude.
87:8ECF  16   8   INC A
87:8ED0  16   8   CMP #$0005        ; Test against five pixels.
87:8ED3  16   8   BCS $87:8EE9      ; Distances of five or more continue travel via the common return.
87:8ED5  16   8   LDA $3A
87:8ED7  16   8   STA $05           ; Snap the integer coordinate only at distances zero through four.
```

### 87:8ED9

Start arrival after a wall stop or a successful snap.

```asm
; Source    M   X   Instruction       Interpretation
87:8ED9  16   8   SEP #$20          ; The wall path arrives with M8 and the snap path with M16. SEP makes both byte-wide.
87:8EDB   8   8   LDA #$06
87:8EDD   8   8   STA $03           ; Select reappearance.
87:8EDF   8   8   LDA #$50
87:8EE1   8   8   JSL $8088A2       ; Issue command $50 again.
87:8EE5   8   8   LDA #$14
87:8EE7   8   8   STA $39           ; Set the second 20-count flicker.
```

### 87:8EE9

Normalize accumulator width on all travel exits.

```asm
; Source    M   X   Instruction       Interpretation
87:8EE9  16   8   SEP #$20          ; M16 on the distance branch or M8 after arrival. Return with M8 in both cases.
87:8EEB   8   8   RTS
```

### 87:8EEC

Reveal after the second flicker.

```asm
; Source    M   X   Instruction       Interpretation
87:8EEC   8   8   JSL $84AC9B       ; Update facing toward the player.
87:8EF0   8   8   LDA $39
87:8EF2   8   8   BNE $87:8F04      ; Keep waiting while the counter remains nonzero.
87:8EF4   8   8   LDA #$00
87:8EF6   8   8   JSL $848F07       ; Install idle selector zero.
87:8EFA   8   8   LDA #$08
87:8EFC   8   8   STA $03           ; Select recovery substate $08.
87:8EFE   8   8   LDA #$08
87:8F00   8   8   STA $34           ; Load eight recovery updates.
87:8F02   8   8   STZ $38           ; Clear the hidden latch.
87:8F04   8   8   RTS
```

### 87:8F05

Resolve recovery expiry and the queued repeat fast path.

```asm
; Source    M   X   Instruction       Interpretation
87:8F05   8   8   JSL $84AC9B       ; Refresh facing.
87:8F09   8   8   JSL $848EEA       ; Advance the idle script.
87:8F0D   8   8   DEC $34           ; Count down one recovery update.
87:8F0F   8   8   BNE $87:8F42      ; Before expiry skip the random action and still check for a grab.
87:8F11   8   8   LDA $32
87:8F13   8   8   BEQ $87:8F1A      ; Only an empty queue permits an action draw.
87:8F15   8   8   DEC $32           ; Consume one additional warp.
87:8F17   8   8   STZ $03           ; Clear the substate while retaining action $04.
87:8F19   8   8   RTS               ; Return before both the action roll and the close-range override.
```

### 87:8F1A

Draw first, then select the far or near row by unsigned separation.

```asm
; Source    M   X   Instruction       Interpretation
87:8F1A   8   8   JSL $849086       ; Consume one shared draw on expiry without a repeat.
87:8F1E   8   8   AND #$0F          ; The low nibble supplies a byte index 0 through 15 for either row.
87:8F20   8   8   TAX
87:8F21   8   8   REP #$20
87:8F23  16   8   LDA $0BAD
87:8F26  16   8   SEC
87:8F27  16   8   SBC $05           ; Compute player X minus body X now, independent of the old target.
87:8F29  16   8   BCS $87:8F2F      ; Skip negation for a nonnegative separation.
87:8F2B  16   8   EOR #$FFFF
87:8F2E  16   8   INC A
87:8F2F  16   8   CMP #$0080        ; Use the magnitude in whole pixels.
87:8F32  16   8   SEP #$20          ; Return to M8 without changing comparison carry.
87:8F34   8   8   BCC $87:8F3B      ; Distances 0 through 127 use the near row.
87:8F36   8   8   LDA $C5C3,X       ; With DBR $86, distance >=128 uses $C5C3. Rolls 0..4 throw, 5..11 warp, 12..15 dash.
87:8F39   8   8   BRA $87:8F3E      ; Skip the near-row load.
```

### 87:8F3B

Commit the ordinary selection, subject to a grab override.

```asm
; Source    M   X   Instruction       Interpretation
87:8F3B   8   8   LDA $C5D3,X       ; With DBR $86, $C5D3 entries 0..9 warp and 10..15 dash.
87:8F3E   8   8   STA $02           ; Store an even byte offset for the combat dispatcher.
87:8F40   8   8   STZ $03           ; Start the new action at substate zero.
87:8F42   8   8   JSR $9113         ; Try a grab even after consuming an action roll. Earlier recovery ticks also enter here.
87:8F45   8   8   RTS
```

### 87:9113

Check the close-range override.

```asm
; Source    M   X   Instruction       Interpretation
87:9113   8   8   LDA #$20
87:9115   8   8   STA $0000         ; Set the low byte of the reach limit to 32.
87:9118   8   8   STZ $0001         ; Clear the high byte for a word comparison.
87:911B   8   8   JSR $9131         ; Evaluate horn, latches, distance, facing and ground.
87:911E   8   8   BEQ $87:9128      ; A failed check preserves the current action.
87:9120   8   8   LDA #$06
87:9122   8   8   STA $02           ; A successful check replaces the selection with action $06.
87:9124   8   8   STZ $03           ; Restart the grab at substate zero.
87:9126   8   8   STZ $36           ; Clear the trail link.
87:9128   8   8   RTS
```

### 87:9131

Reject blocked grabs and test a player to the left.

```asm
; Source    M   X   Instruction       Interpretation
87:9131   8   8   LDA $35
87:9133   8   8   ORA $3C
87:9135   8   8   ORA $0C32
87:9138   8   8   ORA $1F0C
87:913B   8   8   BNE $87:916D      ; Any bit in the combined horn-away, grab, $0C32 or $1F0C bytes blocks this attempt.
87:913D   8   8   REP #$20
87:913F  16   8   LDA $0BAD
87:9142  16   8   SEC
87:9143  16   8   SBC $05           ; Subtract the body coordinate from player X.
87:9145  16   8   BCS $87:915A      ; Take the right-side test for equality too.
87:9147  16   8   EOR #$FFFF
87:914A  16   8   INC A
87:914B  16   8   CMP $0000         ; Compare the positive magnitude against the scratch word.
87:914E  16   8   SEP #$20
87:9150   8   8   BCS $87:916D      ; Reject distance >=32 for the warp caller.
87:9152   8   8   LDA $11
87:9154   8   8   ASL A
87:9155   8   8   ASL A
87:9156   8   8   BCS $87:916D      ; After two shifts carry holds facing bit 6. A right-facing body cannot grab left.
87:9158   8   8   BRA $87:9167      ; Both facing paths require the ground flag.
```

### 87:915A

Test a player on the right or at exactly the same X.

```asm
; Source    M   X   Instruction       Interpretation
87:915A  16   8   CMP $0000         ; Use the nonnegative difference directly.
87:915D  16   8   SEP #$20
87:915F   8   8   BCS $87:916D      ; Reject the reach limit itself and all greater separations.
87:9161   8   8   LDA $11
87:9163   8   8   ASL A
87:9164   8   8   ASL A
87:9165   8   8   BCC $87:916D      ; Require the right-facing bit.
87:9167   8   8   LDA $0BD3
87:916A   8   8   AND #$04          ; Return the player's ground bit as the success result.
87:916C   8   8   RTS
```

### 87:916D

Report an ineligible grab.

```asm
; Source    M   X   Instruction       Interpretation
87:916D   8   8   LDA #$00          ; Return zero to keep the previous selection.
87:916F   8   8   RTS
```

### 87:9015

At recoil expiry, check whether to start or resume a warp chain.

```asm
; Source    M   X   Instruction       Interpretation
87:9015   8   8   LDA $35
87:9017   8   8   BNE $87:9041      ; Horn away diverts to the interrupted-action dispatcher.
87:9019   8   8   LDA $32
87:901B   8   8   BNE $87:903A      ; A pending queue bypasses the HP gate and both draws.
87:901D   8   8   LDA $27
87:901F   8   8   AND #$7F          ; Use the low seven HP bits.
87:9021   8   8   CMP #$11
87:9023   8   8   BCS $87:9041      ; HP >=17 cannot start a fresh chain here.
87:9025   8   8   JSL $849086       ; Draw the chain decision.
87:9029   8   8   AND #$0F
87:902B   8   8   CMP #$06
87:902D   8   8   BCS $87:9041      ; Only a low nibble below six permits a second draw.
87:902F   8   8   JSL $849086       ; Draw the repeat count independently of the decision index.
87:9033   8   8   AND #$07
87:9035   8   8   CLC
87:9036   8   8   ADC #$06          ; Add six to the low three bits with carry clear.
87:9038   8   8   STA $32           ; Store 6..13 additional warps. Starting the first warp does not debit this queue.
87:903A   8   8   LDA #$04
87:903C   8   8   STA $02           ; Commit the warp action directly.
87:903E   8   8   STZ $03           ; Start a new destination choice on the next dispatch.
87:9040   8   8   RTS
```

### 87:9041

Dispatch a non-chain recoil exit.

```asm
; Source    M   X   Instruction       Interpretation
87:9041   8   8   LDX $3E           ; Use the saved action as an even offset.
87:9043   8   8   JMP ($9046,X)     ; For a previously interrupted warp, use the word at $87:904A.
```

### 87:906A

Decide whether to restart the interrupted warp.

```asm
; Source    M   X   Instruction       Interpretation
87:906A   8   8   LDA $03
87:906C   8   8   CMP #$04
87:906E   8   8   BCS $87:9050      ; Substate $04 or later falls back to the dash path.
87:9070   8   8   LDA #$04
87:9072   8   8   STA $02           ; Only setup or departure can restart warp via this branch.
87:9074   8   8   STZ $03           ; Force a fresh choice, even when a previous target was already stored.
87:9076   8   8   RTS
```

### 87:8CC9

On the surviving combat path, gate contact and decrement flicker after the action.

```asm
; Source    M   X   Instruction       Interpretation
87:8CC9   8   8   LDA $38
87:8CCB   8   8   BNE $87:8CE0      ; Hidden suppresses the physical contact call.
87:8CCD   8   8   LDA $39
87:8CCF   8   8   BNE $87:8CE0      ; Flicker alone also suppresses that call.
87:8CD1   8   8   JSL $849B03       ; Evaluate physical contact only when both bytes are zero.
87:8CD5   8   8   LDA $0BCF
87:8CD8   8   8   AND #$7F
87:8CDA   8   8   BNE $87:8CE0      ; Skip the actor latch write if any low player status bit is set.
87:8CDC   8   8   LDA #$01
87:8CDE   8   8   STA $30           ; Set the contact latch.
87:8CE0   8   8   JSR $9170         ; Run the existing grab follow-up before the display decision.
87:8CE3   8   8   LDA $39
87:8CE5   8   8   BEQ $87:8CEE      ; Zero proceeds directly to the display path.
87:8CE7   8   8   DEC A
87:8CE8   8   8   STA $39           ; Store the decremented count on the same update that set it. Twenty becomes nineteen.
87:8CEA   8   8   LSR A
87:8CEB   8   8   BCC $87:8CEE      ; An even remaining count takes the display path. Odd returns early.
87:8CED   8   8   RTL
```

### 87:8CEE

Forward to the display service.

```asm
; Source    M   X   Instruction       Interpretation
87:8CEE   8   8   JML $8280B4       ; Long tail transfer on visible updates.
```

### 84:9086

Shared draw used for destination, recovery and recoil decisions.

```asm
; Source    M   X   Instruction       Interpretation
84:9086   8   8   PHP               ; Preserve caller status including both width flags.
84:9087   8   8   REP #$20
84:9089  16   8   LDA $0BA6
84:908C  16   8   ASL A
84:908D  16   8   CLC
84:908E  16   8   ADC $0BA6         ; Compute three times the old word modulo 65536 with the shift carry cleared.
84:9091  16   8   XBA               ; Move the high product byte into the low accumulator byte.
84:9092  16   8   SEP #$20
84:9094   8   8   STA $0BA7         ; Store this byte as the new seed high byte.
84:9097   8   8   CLC
84:9098   8   8   ADC $0BA6         ; Add the old low seed byte with carry clear, keeping eight bits.
84:909B   8   8   STA $0BA6         ; The new low seed byte is also the result in A.
84:909E   8   8   PLP               ; Restore the incoming status, including byte A for the callers here.
```

### 84:909F

Return to the requesting action.

```asm
; Source    M   X   Instruction       Interpretation
84:909F   8   8   RTL               ; The three reviewed decision sites and the count draw all enter with M8/X8.
```

## Sources

- `docs/bosses/review/X1-BoomerKuwanger.md`
- `docs/bosses/review/boomer-kuwanger/Contact.md`
- `docs/bosses/review/boomer-kuwanger/Timing.md`
- `MegaEDXCore/Research/mmx1-boomer-kuwanger.json`
- `XSharp.Bosses.X1/Controllers/BoomerKuwangerControl.cs`
- `XSharp.Tests/X1BoomerKuwangerControlTests.cs`

## Open questions

- The absolute indexed choice loads assume DBR $86 as in the X1 research record. The table contents were checked against this ROM. The outer data-bank setup and concurrent consumers of the shared random state are outside these blocks.
- A target zero through three pixels away can be passed by the first eight-pixel step without satisfying the under-five test. For an exact tie the step goes right. This is a static no-obstruction consequence, with no claim that a specific fight reached it. A four-pixel difference instead lands within snap range.
- Six through thirteen repeats plus the initial warp mean seven through fourteen warps only if uninterrupted. A grab on an earlier recovery tick or a hit can alter the sequence. No distribution, live encounter parity or original frame timing was measured.
- The combat tail shown applies after the surviving actor branch. Weapon handling, death, animation scripts and detailed terrain response are outside the reviewed paths.
