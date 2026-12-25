# X1 — Ground Sine Faller pursuit, contact priority and settling

X1 USA 1.0, SHA-1 449A00631208FBCC8D58209E66D0D488674B7FB1. Enemy $10 uses the same six primary states for zero and nonzero subtypes. A nonzero subtype replaces the default assembly and enables terrain checks after pursuit and escape. The placement-distance test can request escape inside a pursuit substate, but terrain then wins on that same update. The earlier player-contact branch exits before both checks. A direct floor collision enters landing phase zero and a side collision starts a fall that reaches landing phase two with its script already set. Both settle for 48 vertical-only updates, descending 12 pixels in total. The actor code and its three word tables cover the 626-byte span ending at $81:D540. The placement inventory does not establish a ground-variant appearance.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Enemy direct page | +$01 | 1 | Even primary byte offset, $00 through $0A. Only the nonzero subtype can reach the two terrain modes through the reviewed transitions. | `81:D2D3`, `82:827F`, `81:D399`, `81:D3A6`, `81:D49E`, `81:D527`, `81:D53E` |
| Enemy direct page | +$02 | 1 | Pursuit uses $00, $02 and $04. Escape and gravity use a one-time setup latch. Landing uses $00, $02, $04 and $06. | `81:D3AF`, `81:D3DD`, `81:D405`, `81:D44B`, `81:D47A`, `81:D4A2`, `81:D4A5`, `81:D534` |
| Enemy direct page | +$04 | 3 | X as a fraction byte followed by a 16-bit integer. The pursuit comparison uses integer X after motion. | `82:820D`, `82:821E`, `81:D3CB`, `81:D3F4` |
| Enemy direct page | +$07 | 3 | Y as a fraction byte then a 16-bit integer, increasing down the screen. | `82:8223`, `82:823A`, `81:D38C`, `82:8260` |
| Enemy direct page | +$0B | 1 | Zero retains airborne behavior. Any nonzero byte takes the alternate initialization and terrain branches. | `81:FC97`, `81:D356`, `81:D3B4`, `81:D45C`, `81:D46E` |
| Enemy direct page | +$0C | 2 | The type 2 emitter saves its direct-page address in the child. No dereference is visible in this actor body. | `81:FC6E` |
| Enemy direct page | +$0E | 1 | Visibility result. A full queue can leave this nonzero. It is distinct from contact and HP. | `81:D30A`, `82:80D6`, `82:80DD`, `82:813A` |
| Enemy direct page | +$16 | 1 | Assembly number. Common setup chooses $04 before the ground path switches to $13. | `82:828D`, `81:D36C` |
| Enemy direct page | +$1A | 2 | Signed 8.8 horizontal velocity. Motion precedes the pursuit clamp to plus or minus $0400. | `81:D2EA`, `81:D2EC`, `81:D342`, `81:D415`, `81:D421`, `82:820F` |
| Enemy direct page | +$1C | 2 | Signed 8.8 upward speed. Values -$0200, -$0040 and +$0400 correspond to descent, drift and escape. | `81:D347`, `81:D3C9`, `81:D452`, `81:D4D7` |
| Enemy direct page | +$1E | 1 | Unsigned vertical acceleration. Cleared on initialization, set to $40 during gravity fall. | `82:82A7`, `81:D486`, `82:81EC` |
| Enemy direct page | +$1F | 1 | Unsigned horizontal acceleration magnitude. Set to $40, reduced to $20 after a crossing. | `81:D3D9`, `81:D401`, `82:81C0`, `82:81DD` |
| Enemy direct page | +$20 | 2 | Pointer $C8D5 in DB $86. The shared ten-byte descriptor contains combat and terrain portions. The latter starts at $C8DA with center (0, 3) and half-extents (11, 7). | `81:D34C`, `81:D52C` |
| Enemy direct page | +$2B | 1 | Resolved contact. Nonzero selects a terrain response, with bit 2 taking precedence over other bits. | `81:D496`, `81:D530`, `81:D538` |
| Enemy direct page | +$34 | 1 | Direction bit 7. Set for leftward pursuit when initial actor X is at least player X. Compared with the sign of player X minus moved actor X. | `81:D3D5`, `81:D3E0`, `81:D3FB`, `81:D435` |
| Enemy direct page | +$35 | 1 | Settling countdown, initialized to 48 and decremented after each vertical displacement. | `81:D4D0`, `81:D4E4` |
| Enemy direct page | +$36 | 1 | Saved attribute bits $0E, refreshed when the subtype override replaces the attributes. | `81:D2CF`, `81:D330`, `81:D368`, `81:D458` |
| Enemy direct page | +$37 | 2 | Emitter integer X used as the escape anchor, independent of camera-relative spawn X. | `81:FC83`, `81:D4FE`, `81:D50A` |
| Enemy direct page | +$39 | 2 | Emitter integer Y for the 192-pixel vertical escape threshold. | `81:FC88`, `81:D50F`, `81:D51B` |
| Enemy direct page | +$3B | 1 | Counter cleared at initialization and incremented for nonzero shared contact results. Pursuit tests it before motion. | `81:D332`, `81:D2DE`, `81:D3A0` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:F913` | `17 FA` | `80` | `80:FA17` | `80:D55A` | ID $10 at offset $20 in the two-byte enemy directory in program bank $80. |
| `80:FA18` | `CF D2 81` | encoded | `81:D2CF` | `80:FA17` | Long wrapper operand shared by both subtypes. |
| `81:D30F` | `1B D3` | `81` | `81:D31B` | `81:D2D5` | Byte offset $00 selects initialization in a 6-word program-bank table. |
| `81:D311` | `7A D3` | `81` | `81:D37A` | `81:D2D5` | Byte offset $02 selects descent in a 6-word program-bank table. |
| `81:D313` | `A0 D3` | `81` | `81:D3A0` | `81:D2D5` | Byte offset $04 selects pursuit in a 6-word program-bank table. |
| `81:D315` | `47 D4` | `81` | `81:D447` | `81:D2D5` | Byte offset $06 selects escape in a 6-word program-bank table. |
| `81:D317` | `76 D4` | `81` | `81:D476` | `81:D2D5` | Byte offset $08 selects gravity fall in a 6-word program-bank table. |
| `81:D319` | `A5 D4` | `81` | `81:D4A5` | `81:D2D5` | Byte offset $0A selects landing in a 6-word program-bank table. |
| `81:D3BC` | `C2 D3` | `81` | `81:D3C2` | `81:D3B1` | Byte offset $00 selects direction acquisition in a 3-word program-bank table. |
| `81:D3BE` | `E0 D3` | `81` | `81:D3E0` | `81:D3B1` | Byte offset $02 selects acceleration in a 3-word program-bank table. |
| `81:D3C0` | `28 D4` | `81` | `81:D428` | `81:D3B1` | Byte offset $04 selects braking in a 3-word program-bank table. |
| `81:D4AA` | `B2 D4` | `81` | `81:D4B2` | `81:D4A7` | Byte offset $00 selects direct landing entry in a 4-word program-bank table. |
| `81:D4AC` | `BC D4` | `81` | `81:D4BC` | `81:D4A7` | Byte offset $02 selects landing marker in a 4-word program-bank table. |
| `81:D4AE` | `DC D4` | `81` | `81:D4DC` | `81:D4A7` | Byte offset $04 selects settling drift in a 4-word program-bank table. |
| `81:D4B0` | `F3 D4` | `81` | `81:D4F3` | `81:D4A7` | Byte offset $06 selects settled animation in a 4-word program-bank table. |
| `81:D31C` | `D0 A1 84` | encoded | `84:A1D0` | `81:D31B` | Count other actors by ID. |
| `81:D329` | `7D 82 82` | encoded | `82:827D` | `81:D328` | Default enemy setup. |
| `81:D3E5` | `CF 81 82` | encoded | `82:81CF` | `81:D3E4` | Accelerate to the right. |
| `81:D3EB` | `B2 81 82` | encoded | `82:81B2` | `81:D3EA` | Accelerate to the left. |
| `81:D48F` | `E8 81 82` | encoded | `82:81E8` | `81:D48E` | Apply gravity before motion. |
| `81:D4E1` | `5D 82 82` | encoded | `82:825D` | `81:D4E0` | Vertical-only settling update. |
| `81:D52D` | `BE 91 84` | encoded | `84:91BE` | `81:D52C` | Terrain query following pursuit or escape. |
| `81:D307` | `B4 80 82` | encoded | `82:80B4` | `81:D306` | Camera check after contact. |
| `81:D2FF` | `98 83 82` | encoded | `82:8398` | `81:D2FE` | Release the actor slot. |
| `81:D3B9` | `2C D5` | `81` | `81:D52C` | `81:D3B8` | Post-pursuit terrain check. |
| `81:D473` | `2C D5` | `81` | `81:D52C` | `81:D472` | Post-escape terrain check. |
| `81:D426` | `F8 D4` | `81` | `81:D4F8` | `81:D425` | Check the anchor after the speed clamp. |
| `82:80EE` | `35 81` | `82` | `82:8135` | `82:80E7` | Queue offset $04 reads the third two-byte entry from $82:80EA. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D556

Read the regular actor ID after the byte-width slot setup.

```asm
; Source    M   X   Instruction       Interpretation
80:D556   8   8   LDA $0A           ; Load +$0A, independent of subtype.
80:D558   8   8   ASL A             ; Double the ID to address two-byte words.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; ID $10 selects offset $20 in the program-bank directory at $80:F8F3.
```

### 80:FA17

Bridge the enemy directory to the actor bank.

```asm
; Source    M   X   Instruction       Interpretation
80:FA17   8   8   JSL $81D2CF       ; Pass the current enemy direct page to bank $81.
80:FA1B   8   8   RTS               ; Return to the slot loop after the long call.
```

### 81:D2CF

Run a state first, then check body contact before weapon damage.

```asm
; Source    M   X   Instruction       Interpretation
81:D2CF   8   8   LDA $36           ; Recover the saved attribute mask.
81:D2D1   8   8   TSB $11           ; Reapply only the saved bits.
81:D2D3   8   8   LDX $01           ; Read the primary state as a byte offset.
81:D2D5   8   8   JSR ($D30F,X)     ; Call one of six program-bank words without scaling the index again.
81:D2D8   8   8   JSL $849B03       ; Check contact after the current state has completed.
81:D2DC   8   8   BEQ $81:D2E0      ; A zero result bypasses the contact counter.
81:D2DE   8   8   INC $3B           ; Increment the byte latch. Any pursuit response occurs on a later dispatch.
81:D2E0   8   8   JSL $849B43       ; Run the shared player-weapon pass.
81:D2E4   8   8   BEQ $81:D302      ; A zero ordinary result skips the horizontal stop and death test.
81:D2E6   8   8   LDA #$0E
81:D2E8   8   8   TRB $11           ; Clear bits $0E until the next update restores the saved mask.
81:D2EA   8   8   STZ $1A           ; Clear horizontal velocity low byte.
81:D2EC   8   8   STZ $1B           ; Clear its high byte without changing vertical velocity.
81:D2EE   8   8   LDA $27
81:D2F0   8   8   AND #$7F          ; Discard the HP marker bit.
81:D2F2   8   8   BNE $81:D302      ; Continue if any health remains.
81:D2F4   8   8   LDA #$00
81:D2F6   8   8   JSL $84A37F       ; Submit drop selector zero.
81:D2FA   8   8   JSL $84A4AB       ; Call the centered defeat effect.
81:D2FE   8   8   JML $828398       ; Tail-transfer to local slot clearing, also used after the camera test fails.
```

### 81:D302

Skip inactive slots and retire an actor beyond the visibility bounds.

```asm
; Source    M   X   Instruction       Interpretation
81:D302   8   8   LDA $00
81:D304   8   8   BEQ $81:D30E      ; An actor rejected during initialization can already be inactive.
81:D306   8   8   JSL $8280B4       ; Evaluate the moved position and publish +$0E.
81:D30A   8   8   LDA $0E
81:D30C   8   8   BEQ $81:D2FE      ; Zero selects retirement. A nonzero marker reaches the long return.
81:D30E   8   8   RTL
```

### 81:D31B

Limit both forms together using other occupied slots with ID $10.

```asm
; Source    M   X   Instruction       Interpretation
81:D31B   8   8   JSL $84A1D0       ; Count matching IDs independently of subtype. The helper increments Y twice per other match.
81:D31F   8   8   CPY #$03          ; Compare the byte count with three, so zero or one other match is permitted.
81:D321   8   8   BCC $81:D328      ; Continue initialization for Y equal to zero or two.
81:D323   8   8   JSL $828398       ; Reject this slot when two or more other matching actors exist.
81:D327   8   8   RTS               ; The outer controller still runs its common tail.
```

### 81:D328

Initialize shared movement before the subtype override.

```asm
; Source    M   X   Instruction       Interpretation
81:D328   8   8   JSL $82827D       ; Common setup selects mode $02, response row 3, and the default assembly from the ID directory.
81:D32C   8   8   LDA $11
81:D32E   8   8   AND #$0E
81:D330   8   8   STA $36           ; Save attribute bits $0E.
81:D332   8   8   STZ $3B           ; Reset the body-contact latch.
81:D334   8   8   LDA #$01
81:D336   8   8   STA $27           ; Start with one HP.
81:D338   8   8   LDA #$02
81:D33A   8   8   STA $26           ; Set contact damage to two.
81:D33C   8   8   LDA #$04
81:D33E   8   8   STA $12           ; Select display queue offset $04.
81:D340   8   8   REP #$20
81:D342  16   8   STZ $1A           ; Clear horizontal speed as a word.
81:D344  16   8   LDA #$FE00
81:D347  16   8   STA $1C           ; Store -$0200 upward velocity, giving two pixels down per move.
81:D349  16   8   LDA #$C8D5
81:D34C  16   8   STA $20           ; Use the descriptor at $86:C8D5. The terrain portion starts five bytes later.
81:D34E  16   8   SEP #$20
81:D350   8   8   LDA #$00
81:D352   8   8   JSL $848F07       ; Initialize selector zero on the default assembly first.
81:D356   8   8   LDA $0B
81:D358   8   8   BEQ $81:D375      ; Zero subtype keeps the shared airborne form. Every nonzero byte takes the override.
81:D35A   8   8   LDA $7F8211       ; Read the resident field for resource slot $11.
81:D35E   8   8   STA $18           ; Install the override byte.
81:D360   8   8   LDA $7F8311       ; Read the corresponding attribute byte.
81:D364   8   8   STA $11           ; Replace the current attributes.
81:D366   8   8   AND #$0E
81:D368   8   8   STA $36           ; Refresh the mask with the new low attribute bits.
81:D36A   8   8   LDA #$13
81:D36C   8   8   STA $16           ; Select assembly $13.
81:D36E   8   8   LDA #$00
81:D370   8   8   JSL $848F07       ; Restart selector zero on the replacement assembly.
81:D374   8   8   RTS
```

### 81:D375

Subtype zero bypasses the ground override.

```asm
; Source    M   X   Instruction       Interpretation
81:D375   8   8   LDA #$30
81:D377   8   8   TSB $11           ; Set attribute bits $30 for the airborne path only.
81:D379   8   8   RTS
```

### 81:D37A

Mode $02 descends before testing the camera threshold.

```asm
; Source    M   X   Instruction       Interpretation
81:D37A   8   8   JSL $848EEA       ; Advance animation.
81:D37E   8   8   JSL $82820A       ; Move using the stored velocities without a terrain probe.
81:D382   8   8   REP #$20
81:D384  16   8   LDA $1E50
81:D387  16   8   CLC
81:D388  16   8   ADC #$0020        ; Form the 16-bit camera top plus 32.
81:D38B  16   8   SEC
81:D38C  16   8   SBC $08           ; Subtract the post-move integer Y.
81:D38E  16   8   BCS $81:D39B      ; No borrow keeps descent, including equality.
81:D390  16   8   CMP #$0040
81:D393  16   8   BCC $81:D39B      ; Even with a borrow, a wrapped difference below $0040 keeps descent.
81:D395  16   8   SEP #$20
81:D397   8   8   LDA #$04
81:D399   8   8   STA $01           ; Select pursuit for the next update.
81:D39B   8   8   SEP #$20
81:D39D   8   8   JMP $D4F8         ; Always test the anchor next. It may replace pursuit with escape immediately.
```

### 81:D3A0

Mode $04 gives the earlier body-contact result first priority.

```asm
; Source    M   X   Instruction       Interpretation
81:D3A0   8   8   LDA $3B
81:D3A2   8   8   BEQ $81:D3AB      ; Zero permits normal pursuit processing.
81:D3A4   8   8   LDA #$06
81:D3A6   8   8   STA $01           ; A nonzero latch requests escape.
81:D3A8   8   8   STZ $02           ; Reset the phase so escape will initialize on the next update.
81:D3AA   8   8   RTS               ; Return without motion, animation advancement or terrain here.
```

### 81:D3AB

Normal pursuit resolves terrain only after the selected phase.

```asm
; Source    M   X   Instruction       Interpretation
81:D3AB   8   8   JSL $848EEA       ; Advance the script before phase work.
81:D3AF   8   8   LDX $02
81:D3B1   8   8   JSR ($D3BC,X)     ; Use the raw phase offset to call acquisition, acceleration or braking.
81:D3B4   8   8   LDA $0B
81:D3B6   8   8   BEQ $81:D3BB      ; Zero subtype skips the terrain helper.
81:D3B8   8   8   JMP $D52C         ; The nonzero path can replace an escape already selected by the anchor test.
```

### 81:D3BB

End airborne pursuit.

```asm
; Source    M   X   Instruction       Interpretation
81:D3BB   8   8   RTS               ; Return without querying terrain.
```

### 81:D3C2

Pursuit phase zero chooses a direction but does not move.

```asm
; Source    M   X   Instruction       Interpretation
81:D3C2   8   8   REP #$20
81:D3C4  16   8   STZ $1A           ; Reset horizontal velocity.
81:D3C6  16   8   LDA #$FFC0
81:D3C9  16   8   STA $1C           ; Set vertical drift to -$0040, one quarter pixel downward per subsequent move.
81:D3CB  16   8   LDA $05
81:D3CD  16   8   SEC
81:D3CE  16   8   SBC $0BAD         ; Compute actor X minus player X using unsigned coordinate words.
81:D3D1  16   8   SEP #$20
81:D3D3   8   8   STZ $34           ; Clear the direction byte while retaining carry.
81:D3D5   8   8   ROR $34           ; Rotate carry into bit 7. Equal X selects the leftward path.
81:D3D7   8   8   LDA #$40
81:D3D9   8   8   STA $1F           ; Store acceleration magnitude $40 in 8.8 units.
81:D3DB   8   8   LDA #$02
81:D3DD   8   8   STA $02           ; Select phase $02. The caller can still test terrain this update.
81:D3DF   8   8   RTS
```

### 81:D3E0

Pursuit phase $02, positive horizontal acceleration.

```asm
; Source    M   X   Instruction       Interpretation
81:D3E0   8   8   LDA $34
81:D3E2   8   8   BMI $81:D3EA      ; A set direction bit takes the negative path.
81:D3E4   8   8   JSL $8281CF       ; Add +$1F to velocity and integrate both axes before limiting the speed.
81:D3E8   8   8   BRA $81:D3EE      ; Join the crossing comparison.
```

### 81:D3EA

Pursuit phase $02, negative horizontal acceleration.

```asm
; Source    M   X   Instruction       Interpretation
81:D3EA   8   8   JSL $8281B2       ; Subtract +$1F from velocity and integrate both axes.
```

### 81:D3EE

Detect a crossing from the moved integer X, then cap positive velocity for the next update.

```asm
; Source    M   X   Instruction       Interpretation
81:D3EE   8   8   REP #$20
81:D3F0  16   8   LDA $0BAD
81:D3F3  16   8   SEC
81:D3F4  16   8   SBC $05           ; Compute player X minus moved actor X as a 16-bit difference.
81:D3F6  16   8   SEP #$20
81:D3F8   8   8   XBA               ; Bring the high byte of the difference into the low accumulator.
81:D3F9   8   8   AND #$80
81:D3FB   8   8   EOR $34           ; Compare the sign with the stored direction bit.
81:D3FD   8   8   BEQ $81:D407      ; Equal signs preserve acceleration. A zero difference has a clear sign.
81:D3FF   8   8   LDA #$20
81:D401   8   8   STA $1F           ; On a side change halve the magnitude to $20 for braking.
81:D403   8   8   LDA #$04
81:D405   8   8   STA $02           ; Set phase $04 for the next update.
81:D407   8   8   REP #$20
81:D409  16   8   LDA $1A
81:D40B  16   8   BMI $81:D419      ; Use the negative clamp for a signed-negative velocity.
81:D40D  16   8   CMP #$0400
81:D410  16   8   BMI $81:D423      ; A value below $0400 needs no positive clamp.
81:D412  16   8   LDA #$0400
81:D415  16   8   STA $1A           ; Store the four-pixel limit only after motion. A previous $0400 can already have moved $0440 subpixels.
81:D417  16   8   BRA $81:D423      ; Join the common anchor test.
```

### 81:D419

Apply the negative limit and test the anchor after either sign path.

```asm
; Source    M   X   Instruction       Interpretation
81:D419  16   8   CMP #$FC00        ; Compare negative horizontal velocity with -$0400.
81:D41C  16   8   BPL $81:D423      ; Keep values at or above the lower bound.
81:D41E  16   8   LDA #$FC00
81:D421  16   8   STA $1A           ; Clamp an overshoot to -$0400.
81:D423  16   8   SEP #$20          ; Return to byte-width A on both branches.
81:D425   8   8   JMP $D4F8         ; Tail-call the anchor check.
```

### 81:D428

Pursuit phase $04 checks for rest before braking.

```asm
; Source    M   X   Instruction       Interpretation
81:D428   8   8   REP #$20
81:D42A  16   8   LDA $1A           ; Test both velocity bytes. SEP leaves the zero flag intact.
81:D42C  16   8   SEP #$20
81:D42E   8   8   BNE $81:D435      ; A nonzero speed still needs a braking move.
81:D430   8   8   STZ $02           ; At rest queue acquisition for the next update without moving.
81:D432   8   8   JMP $D4F8         ; Even the stationary update checks the anchor.
```

### 81:D435

Brake an initially rightward pursuit.

```asm
; Source    M   X   Instruction       Interpretation
81:D435   8   8   LDA $34
81:D437   8   8   BMI $81:D440      ; A set direction bit requires the opposite correction.
81:D439   8   8   JSL $8281B2       ; Subtract $20 and integrate. A move reaching zero horizontal velocity still applies vertical drift.
81:D43D   8   8   JMP $D4F8         ; Then test the anchor.
```

### 81:D440

Brake an initially leftward pursuit.

```asm
; Source    M   X   Instruction       Interpretation
81:D440   8   8   JSL $8281CF       ; Add $20 and integrate.
81:D444   8   8   JMP $D4F8         ; Then test the anchor.
```

### 81:D447

Mode $06 sets upward escape velocity once and moves immediately.

```asm
; Source    M   X   Instruction       Interpretation
81:D447   8   8   LDA $02
81:D449   8   8   BNE $81:D466      ; Reuse existing velocity after setup.
81:D44B   8   8   INC $02           ; Phase one marks escape as initialized.
81:D44D   8   8   REP #$20
81:D44F  16   8   LDA #$0400
81:D452  16   8   STA $1C           ; Set +$0400, four pixels upward.
81:D454  16   8   STZ $1A           ; Cancel horizontal velocity.
81:D456  16   8   SEP #$20
81:D458   8   8   LDA $36
81:D45A   8   8   TSB $11           ; Restore the saved attribute mask.
81:D45C   8   8   LDA $0B
81:D45E   8   8   BNE $81:D466      ; The ground form retains its current script on escape.
81:D460   8   8   LDA #$01
81:D462   8   8   JSL $848F07       ; Only the zero-subtype form requests selector one here.
81:D466   8   8   JSL $82820A       ; Move on the setup update as well.
81:D46A   8   8   JSL $848EEA       ; Advance animation after movement.
81:D46E   8   8   LDA $0B
81:D470   8   8   BEQ $81:D475      ; Zero subtype finishes without terrain.
81:D472   8   8   JMP $D52C         ; The ground variant checks terrain even while escaping.
```

### 81:D475

End airborne escape.

```asm
; Source    M   X   Instruction       Interpretation
81:D475   8   8   RTS               ; Return to the post-state checks.
```

### 81:D476

Mode $08 falls after non-floor contact and retains the first landing script.

```asm
; Source    M   X   Instruction       Interpretation
81:D476   8   8   LDA $02
81:D478   8   8   BNE $81:D48E      ; After setup go straight to gravity.
81:D47A   8   8   INC $02           ; Mark fall setup complete.
81:D47C   8   8   REP #$20
81:D47E  16   8   STZ $1A           ; Reset horizontal velocity.
81:D480  16   8   STZ $1C           ; Reset vertical velocity.
81:D482  16   8   SEP #$20
81:D484   8   8   LDA #$40
81:D486   8   8   STA $1E           ; Set gravity to $40 per update.
81:D488   8   8   LDA #$01
81:D48A   8   8   JSL $848F07       ; Load selector one without advancing it during the fall.
81:D48E   8   8   JSL $8281E8       ; Subtract gravity before displacement. The first move is one quarter pixel down.
81:D492   8   8   JSL $8491BE       ; Resolve terrain at the moved position.
81:D496   8   8   LDA $2B
81:D498   8   8   AND #$04
81:D49A   8   8   BEQ $81:D4A4      ; Only bit $04 ends this fall.
81:D49C   8   8   LDA #$0A
81:D49E   8   8   STA $01           ; Set landing mode $0A.
81:D4A0   8   8   LDA #$02
81:D4A2   8   8   STA $02           ; Enter phase $02 directly because selector one was already installed.
81:D4A4   8   8   RTS
```

### 81:D4A5

Mode $0A dispatches four landing phases.

```asm
; Source    M   X   Instruction       Interpretation
81:D4A5   8   8   LDX $02
81:D4A7   8   8   JMP ($D4AA,X)     ; Use the raw phase byte to tail-jump through four program-bank words.
```

### 81:D4B2

Direct floor entry installs selector one and falls through to the same marker wait as the gravity path.

```asm
; Source    M   X   Instruction       Interpretation
81:D4B2   8   8   LDA #$02
81:D4B4   8   8   STA $02           ; Queue phase $02 before initializing the script.
81:D4B6   8   8   LDA #$01
81:D4B8   8   8   JSL $848F07       ; Select landing script one.
81:D4BC   8   8   JSL $848EEA       ; Both paths advance selector one here. Direct entry also reaches this on the setup update.
81:D4C0   8   8   LDA $0F
81:D4C2   8   8   BPL $81:D4DB      ; Hold until the current script control byte has bit 7 set.
81:D4C4   8   8   LDA #$04
81:D4C6   8   8   STA $02           ; Select phase $04.
81:D4C8   8   8   LDA #$02
81:D4CA   8   8   JSL $848F07       ; Install settling script two.
81:D4CE   8   8   LDA #$30
81:D4D0   8   8   STA $35           ; Load 48 updates.
81:D4D2   8   8   REP #$20
81:D4D4  16   8   LDA #$FFC0
81:D4D7  16   8   STA $1C           ; Set downward drift to one quarter pixel. No displacement is made until the following phase call.
81:D4D9  16   8   SEP #$20
81:D4DB   8   8   RTS
```

### 81:D4DC

Phase $04 moves only the vertical axis for exactly 48 calls.

```asm
; Source    M   X   Instruction       Interpretation
81:D4DC   8   8   JSL $848EEA       ; Advance the settling animation.
81:D4E0   8   8   JSL $82825D       ; Subtract signed +$1C from Y only. Neither gravity nor terrain is queried.
81:D4E4   8   8   DEC $35           ; Count down after movement.
81:D4E6   8   8   BNE $81:D4F2      ; Keep drifting while positive.
81:D4E8   8   8   LDA #$06
81:D4EA   8   8   STA $02           ; Select phase $06 after a total of twelve downward pixels.
81:D4EC   8   8   LDA #$03
81:D4EE   8   8   JSL $848F07       ; Install selector three on the final movement update.
81:D4F2   8   8   RTS
```

### 81:D4F3

Phase $06 stays in place.

```asm
; Source    M   X   Instruction       Interpretation
81:D4F3   8   8   JSL $848EEA       ; Advance the script only. The outer controller still checks body contact, weapons and visibility.
81:D4F7   8   8   RTS
```

### 81:D4F8

Measure unsigned coordinate distances to the saved anchor, independent of the actor's current position.

```asm
; Source    M   X   Instruction       Interpretation
81:D4F8   8   8   LDA $00
81:D4FA   8   8   BEQ $81:D522      ; Skip inactive slots.
81:D4FC   8   8   REP #$20
81:D4FE  16   8   LDA $37
81:D500  16   8   SEC
81:D501  16   8   SBC $0BAD         ; Subtract player X from the stored anchor X.
81:D504  16   8   BCS $81:D50A      ; Keep the unsigned magnitude on no borrow.
81:D506  16   8   EOR #$FFFF
81:D509  16   8   INC A             ; Otherwise complete two's-complement negation.
81:D50A  16   8   CMP #$0100
81:D50D  16   8   BCS $81:D523      ; Escape at horizontal distance 256 pixels or more.
81:D50F  16   8   LDA $39
81:D511  16   8   SEC
81:D512  16   8   SBC $0BB0         ; Subtract player Y from anchor Y.
81:D515  16   8   BCS $81:D51B      ; Use the same borrow-based magnitude rule.
81:D517  16   8   EOR #$FFFF
81:D51A  16   8   INC A
81:D51B  16   8   CMP #$00C0
81:D51E  16   8   BCS $81:D523      ; Escape at vertical distance 192 pixels or more.
81:D520  16   8   SEP #$20
81:D522   8   8   RTS               ; Inside both limits, preserve the state chosen by the caller.
```

### 81:D523

Select escape on an anchor violation.

```asm
; Source    M   X   Instruction       Interpretation
81:D523  16   8   SEP #$20
81:D525   8   8   LDA #$06
81:D527   8   8   STA $01           ; Write mode $06.
81:D529   8   8   STZ $02           ; Reset the phase. The caller's terrain decision can still override this.
81:D52B   8   8   RTS
```

### 81:D52C

Shared ground-only contact result after pursuit or escape.

```asm
; Source    M   X   Instruction       Interpretation
81:D52C   8   8   JSL $8491BE       ; Run the terrain resolver using the actor's current bounds.
81:D530   8   8   LDA $2B
81:D532   8   8   BEQ $81:D540      ; Zero contact preserves the selected mode and phase.
81:D534   8   8   STZ $02           ; Any contact resets phase to zero.
81:D536   8   8   LDX #$08          ; Default to mode $08 for non-floor contact.
81:D538   8   8   AND #$04
81:D53A   8   8   BEQ $81:D53E      ; Without bit $04 keep that default.
81:D53C   8   8   LDX #$0A          ; The floor bit takes priority even if another contact bit is also set.
81:D53E   8   8   STX $01           ; Publish the winning mode after the anchor decision.
81:D540   8   8   RTS
```

### 81:FC6B

Emitter success path. An allocated actor address is already in X16.

```asm
; Source    M   X   Instruction       Interpretation
81:FC6B   8  16   REP #$20
81:FC6D  16  16   TDC               ; Transfer the emitter's direct-page address.
81:FC6E  16  16   STA $000C,X       ; Keep the parent address at child +$0C.
81:FC71  16  16   LDA $1E4D
81:FC74  16  16   CLC
81:FC75  16  16   ADC #$0090        ; Add 144 pixels to the camera left.
81:FC78  16  16   STA $0005,X       ; Store the child's integer X.
81:FC7B  16  16   LDA $1E50
81:FC7E  16  16   STA $0008,X       ; Start Y at the camera top.
81:FC81  16  16   LDA $05
81:FC83  16  16   STA $0037,X       ; Store the emitter X as a separate anchor.
81:FC86  16  16   LDA $08
81:FC88  16  16   STA $0039,X       ; Likewise preserve the emitter Y.
81:FC8B  16  16   SEP #$20
81:FC8D   8  16   LDA #$10
81:FC8F   8  16   STA $000A,X       ; Assign enemy ID $10.
81:FC92   8  16   INC $0000,X       ; Activate the child slot.
81:FC95   8  16   LDA $0B
81:FC97   8  16   STA $000B,X       ; Copy the marker's subtype verbatim. The twelve packaged markers all supply zero.
```

### 84:A1D0

Count occupied same-ID slots before common initialization.

```asm
; Source    M   X   Instruction       Interpretation
84:A1D0   8   8   REP #$30
84:A1D2  16  16   LDY #$0000        ; Y holds a byte offset into a temporary array of slot words.
84:A1D5  16  16   LDX #$0E68        ; Start at the first of fifteen regular slots.
84:A1D8  16  16   LDA $0000,X
84:A1DB  16  16   BEQ $84:A1F7      ; Skip a zero initial word.
84:A1DD  16  16   SEP #$20
84:A1DF   8  16   LDA $000A,X
84:A1E2   8  16   CMP $0A           ; Match the ID byte without checking subtype.
84:A1E4   8  16   REP #$20
84:A1E6  16  16   BNE $84:A1F7      ; Skip other IDs.
84:A1E8  16  16   TXA
84:A1E9  16  16   STA $0000,Y       ; Publish a candidate slot address at the current byte offset.
84:A1EC  16  16   TDC
84:A1ED  16  16   STA $002C
84:A1F0  16  16   CPX $002C         ; Compare the candidate against this actor's direct page.
84:A1F3  16  16   BEQ $84:A1F7      ; The current slot does not advance the count.
84:A1F5  16  16   INY
84:A1F6  16  16   INY               ; Two increments represent one other actor.
84:A1F7  16  16   TXA
84:A1F8  16  16   CLC
84:A1F9  16  16   ADC #$0040        ; Advance by $40 bytes per slot.
84:A1FC  16  16   TAX
84:A1FD  16  16   CMP #$1228
84:A200  16  16   BCC $84:A1D8      ; Stop before $1228.
84:A202  16  16   SEP #$30          ; Return the small byte count in Y8.
84:A204   8   8   RTL
```

### 82:827D

Initialize the ordinary enemy defaults before the nonzero subtype replaces them.

```asm
; Source    M   X   Instruction       Interpretation
82:827D   8   8   LDA #$02
82:827F   8   8   STA $01           ; Set first movement mode $02.
82:8281   8   8   LDA #$03
82:8283   8   8   STA $28           ; Use damage response row three.
82:8285   8   8   LDA $0A
82:8287   8   8   DEC A             ; Convert the ID to a zero-based index.
82:8288   8   8   ASL A             ; Two bytes per object resource entry.
82:8289   8   8   TAX
82:828A   8   8   LDA $A5E4,X       ; ID $10 selects $86:A602, giving assembly $04.
82:828D   8   8   STA $16
82:828F   8   8   LDA $A5E5,X       ; The second byte at $86:A603 selects resource slot $08.
82:8292   8   8   TAX
82:8293   8   8   LDA $7F8200,X
82:8297   8   8   STA $18           ; Store the default resource field.
82:8299   8   8   LDA $7F8300,X
82:829D   8   8   STA $11           ; Store its corresponding attributes.
82:829F   8   8   STZ $30           ; Clear the contact-disable field.
82:82A1   8   8   REP #$20
82:82A3  16   8   STZ $1A           ; Reset the horizontal velocity word.
82:82A5  16   8   STZ $1C           ; Reset vertical velocity.
82:82A7  16   8   STZ $1E           ; Clear vertical and horizontal acceleration as a single word.
82:82A9  16   8   SEP #$20
82:82AB   8   8   RTL
```

### 82:81B2

Leftward acceleration entry, also used to brake a rightward pursuit.

```asm
; Source    M   X   Instruction       Interpretation
82:81B2   8   8   PHP               ; Save the caller's register widths.
82:81B3   8   8   REP #$20
82:81B5  16   8   CLC
82:81B6  16   8   LDA $1E
82:81B8  16   8   AND #$00FF
82:81BB  16   8   ADC $1C           ; Add the zero-extended vertical acceleration to upward velocity. Normal pursuit starts with that byte cleared.
82:81BD  16   8   STA $1C
82:81BF  16   8   SEC
82:81C0  16   8   LDA $1F
82:81C2  16   8   AND #$00FF
82:81C5  16   8   SBC $1A           ; Subtract horizontal velocity from the unsigned acceleration magnitude.
82:81C7  16   8   EOR #$FFFF
82:81CA  16   8   INC A             ; Negation yields velocity minus acceleration.
82:81CB  16   8   STA $1A           ; Store before displacement.
82:81CD  16   8   BRA $82:820B      ; Enter the shared integrator with status already saved.
```

### 82:81CF

Rightward acceleration entry, also used for leftward braking.

```asm
; Source    M   X   Instruction       Interpretation
82:81CF   8   8   PHP
82:81D0   8   8   REP #$20
82:81D2  16   8   CLC
82:81D3  16   8   LDA $1E
82:81D5  16   8   AND #$00FF
82:81D8  16   8   ADC $1C           ; Apply the vertical acceleration byte to the upward velocity.
82:81DA  16   8   STA $1C
82:81DC  16   8   CLC
82:81DD  16   8   LDA $1F
82:81DF  16   8   AND #$00FF
82:81E2  16   8   ADC $1A           ; Add the horizontal acceleration magnitude.
82:81E4  16   8   STA $1A           ; Store the new velocity.
82:81E6  16   8   BRA $82:820B      ; Enter shared movement without taking a second status snapshot.
```

### 82:81E8

Falling acceleration entry.

```asm
; Source    M   X   Instruction       Interpretation
82:81E8   8   8   PHP
82:81E9   8   8   REP #$20
82:81EB  16   8   SEC
82:81EC  16   8   LDA $1E           ; Read gravity from the low byte at +$1E.
82:81EE  16   8   AND #$00FF
82:81F1  16   8   SBC $1C           ; Subtract the old upward velocity.
82:81F3  16   8   EOR #$FFFF
82:81F6  16   8   INC A             ; Negate the result to implement upward velocity minus gravity.
82:81F7  16   8   STA $1C           ; Store the new velocity before movement.
82:81F9  16   8   BRA $82:820B      ; Jump directly to the shared displacement body.
```

### 82:820A

Plain movement entry for descent and escape.

```asm
; Source    M   X   Instruction       Interpretation
82:820A   8   8   PHP               ; Save status before the shared displacement body. Accelerated entries bypass this instruction.
```

### 82:820B

Apply signed 8.8 velocities to three-byte 16.8 coordinates.

```asm
; Source    M   X   Instruction       Interpretation
82:820B   8   8   REP #$21          ; Clear carry and widen A. Accelerated entries arrive with M16 and plain movement calls with M8.
82:820D  16   8   LDA $04
82:820F  16   8   ADC $1A           ; Add velocity to the fraction and low integer byte of X.
82:8211  16   8   STA $04
82:8213  16   8   SEP #$20
82:8215   8   8   LDA #$00
82:8217   8   8   BIT $1B
82:8219   8   8   BPL $82:821C      ; Use a zero extension for nonnegative velocity, $FF for negative.
82:821B   8   8   DEC A
82:821C   8   8   ADC $06           ; Propagate carry into the high X byte.
82:821E   8   8   STA $06
82:8220   8   8   REP #$20
82:8222  16   8   SEC
82:8223  16   8   LDA $07
82:8225  16   8   SBC $1C           ; Subtract upward velocity from the corresponding Y pair.
82:8227  16   8   STA $07
82:8229  16   8   SEP #$20
82:822B   8   8   STZ $0000         ; Start the high-byte extension at zero.
82:822E   8   8   BIT $1D
82:8230   8   8   BPL $82:8235      ; Use $FF as the extension for negative upward velocity.
82:8232   8   8   DEC $0000
82:8235   8   8   LDA $09
82:8237   8   8   SBC $0000         ; Propagate the borrow into high Y.
82:823A   8   8   STA $09
82:823C   8   8   PLP               ; Restore the caller's status.
```

### 82:823D

Return to the actor with both widths restored.

```asm
; Source    M   X   Instruction       Interpretation
82:823D   8   8   RTL               ; The actor calls these movement helpers with M8/X8.
```

### 82:825D

Vertical-only displacement for settling.

```asm
; Source    M   X   Instruction       Interpretation
82:825D   8   8   PHP
82:825E   8   8   REP #$20
82:8260  16   8   LDA $07
82:8262  16   8   SEC
82:8263  16   8   SBC $1C           ; Subtract the signed upward word without changing either velocity.
82:8265  16   8   STA $07
82:8267  16   8   SEP #$20
82:8269   8   8   BIT $1D
82:826B   8   8   BMI $82:8275      ; Negative velocity uses the sign-extended subtraction path.
82:826D   8   8   LDA $09
82:826F   8   8   SBC #$00          ; Positive velocity passes the borrow to the high Y byte.
82:8271   8   8   STA $09
82:8273   8   8   PLP               ; Restore the caller's status.
```

### 82:8274

Return on the nonnegative vertical path.

```asm
; Source    M   X   Instruction       Interpretation
82:8274   8   8   RTL               ; Return with the original widths.
```

### 82:8275

Settling follows the negative velocity path.

```asm
; Source    M   X   Instruction       Interpretation
82:8275   8   8   LDA $09
82:8277   8   8   SBC #$FF          ; Use $FF as the sign extension and propagate the borrow.
82:8279   8   8   STA $09           ; Update only the high Y byte.
82:827B   8   8   PLP               ; Restore byte widths.
```

### 82:827C

Finish settling movement.

```asm
; Source    M   X   Instruction       Interpretation
82:827C   8   8   RTL               ; Return to the timer decrement.
```

### 82:80B4

Check the integer actor center against the camera after combat.

```asm
; Source    M   X   Instruction       Interpretation
82:80B4   8   8   REP #$20
82:80B6  16   8   SEC
82:80B7  16   8   LDA $05
82:80B9  16   8   SBC $1E4D         ; Subtract camera left from X.
82:80BC  16   8   CLC
82:80BD  16   8   ADC #$0020
82:80C0  16   8   CMP #$0140
82:80C3  16   8   BCS $82:80D4      ; Reject an unsigned X plus 32 outside [0, 320). The retained X interval relative to camera left is [-32, 288).
82:80C5  16   8   SEC
82:80C6  16   8   LDA $08
82:80C8  16   8   SBC $1E50
82:80CB  16   8   CLC               ; Bias camera-relative Y by 16.
82:80CC  16   8   ADC #$0010
82:80CF  16   8   CMP #$0100
82:80D2  16   8   BCC $82:80D9      ; Retain Y in [-16, 240) relative to camera top.
82:80D4  16   8   SEP #$20
82:80D6   8   8   STZ $0E           ; Clear +$0E outside the accepted rectangle.
82:80D8   8   8   RTL
```

### 82:80D9

Mark the slot visible before selecting the queue.

```asm
; Source    M   X   Instruction       Interpretation
82:80D9  16   8   SEP #$20
82:80DB   8   8   LDA #$81
82:80DD   8   8   STA $0E           ; Set +$0E to $81 before the capacity check.
82:80DF   8   8   SEP #$30
82:80E1   8   8   LDX $12           ; Read the byte queue offset.
82:80E3   8   8   BPL $82:80E7      ; The actor initialized this field to positive $04.
82:80E5   8   8   LDX #$0A
82:80E7   8   8   JMP ($80EA,X)     ; Use the third queue-handler word at $82:80EE.
```

### 82:8135

Queue capacity does not decide actor survival.

```asm
; Source    M   X   Instruction       Interpretation
82:8135   8   8   LDA $00EA
82:8138   8   8   CMP #$20          ; Check the count against 32.
82:813A   8   8   BCS $82:8149      ; When full, return without clearing +$0E. The actor need not retire merely because it was not enqueued.
82:813C   8   8   ASL A             ; Scale the index for word entries.
82:813D   8   8   TAX
82:813E   8   8   REP #$20
82:8140  16   8   TDC
82:8141  16   8   STA $09E0,X       ; Store the actor's direct-page address.
82:8144  16   8   SEP #$20
82:8146   8   8   INC $00EA         ; Increment the queue count.
82:8149   8   8   RTL
```

### 82:8398

Release a local actor slot without dereferencing a placement pointer.

```asm
; Source    M   X   Instruction       Interpretation
82:8398   8   8   REP #$20
82:839A  16   8   STZ $00           ; Clear active and primary state bytes.
82:839C  16   8   STZ $02           ; Reset phase and adjacent byte.
82:839E  16   8   STZ $0E           ; Clear visibility and the current control byte.
82:83A0  16   8   SEP #$20          ; Return to byte mode.
82:83A2   8   8   RTL
```

## Sources

- `docs/enemies/native/review/X1-GroundSineFaller.md`
- `docs/enemies/native/ground-sine-faller-source.json`
- `docs/levels/type2-runtime-coverage.md`
- `XSharp.Enemies.X1/Module.cs`
- `XSharp.Enemies.X1/Enemies/Functional/GroundSineFaller.cs`
- `XSharp.Enemies.X1/Enemies/Functional/GroundSineFallerMotion.cs`
- `XSharp.Enemies.X1/Enemies/SineFallerSpawner.cs`
- `XSharpShared/Engine/Enemies/X1/X1EnemyTerrain.cs`
- `ROMExporter/MegaEDX/MMXCoreLoader.cs`
- `XSharp.Tests/GroundSineFallerTests.cs`
- `XSharp.Tests/X1GroundSineFallerReviewTests.cs`
- `XSharp.Tests/SineFallerIntegrationTests.cs`
- `tests/XSharp.LevelSmoke/GroundSineFallerSmoke.cs`

## Open questions

- All 13 X1 packaged event streams have zero direct type 3 ID $10 rows. All twelve type 2 ID $05 markers in decimal stages 07, 09, 10 and 11 have subtype zero. Their child path therefore selects the airborne variant. No separate native route creating a nonzero subtype was verified. The direct registry tests and explicit smoke-test spawn do not prove a placed encounter.
- The original emitter passes the marker coordinates in +$37 and +$39 independently of the camera-relative spawn point. GroundSineFallerMotion sets anchor equal to its constructor origin. XSharp's exporter only maps the zero-subtype marker to SineFallerSpawner, which creates the airborne class. A hypothetical nonzero emitter needs separate anchor handling. No mismatch for a placed marker follows from this distinction.
- The ROM increments +$3B for a nonzero body-contact result, including the alternate $0E18 receiver path. GroundSineFaller.OnHurt sets its motion latch only for a Player victim. Confirm the host receiver mapping and whether this alternate path can occur for the ground variant before drawing a gameplay conclusion.
- No emulator or managed tests ran. Native collision corrections, placement visibility and the relative scheduling of host callbacks remain unmeasured. The motion tests cover individual cutoffs and movement. A useful additional case combines an out-of-range anchor and floor plus side contact on the same pursuit update to check which state survives.
