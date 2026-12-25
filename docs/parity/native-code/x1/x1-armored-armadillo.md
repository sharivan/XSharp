# X1 — Armored Armadillo dispatch, guard and reflected-hit routing

In the SHA-1 checked X1 USA image, enemy $14 runs its selected combat action before choosing the current weapon response row. Waiting and volley guards share a threat scan across eight player weapon slots. It claims the first eligible slot even on a failed guard draw. The later physical overlap pass restarts at $1228 and ignores the claim byte, so the slot that triggers guard need not be the slot that makes contact. Row $00 enables reflection, but only bit 0 of +$37 and a reflected weapon column $01, $02 or $03 queue a counter. On the next action update, counter setup replaces guard with bit 7, suppressing another guarded counter. These are static state and collision contracts for XSharp.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Boss direct page | +$01 | 1 | Even phase offset into the four-word table. Combat is $04. | `83:B144`, `83:B2CC` |
| Boss direct page | +$02 | 1 | Combat action byte offset. Movement $00, volley $02, wait $04, counter $06, reaction $08. | `83:B2E8`, `83:B354`, `83:B73D`, `83:B748`, `83:B771` |
| Boss direct page | +$03 | 1 | Byte offset into the current action's substate table. Guard is $04 in the wait and volley tables. | `83:B356`, `83:B5F5`, `83:B619`, `83:B69D`, `83:B74C`, `83:B784` |
| Boss direct page | +$05 | 2 | Integer X in pixels. Push changes this word before collision correction. | `83:BA64`, `83:BABF`, `83:BAC1` |
| Boss direct page | +$08 | 2 | Integer Y in pixels. The threat gate uses the projectile origin on this axis. | `83:BA71` |
| Boss direct page | +$11 | 1 | Bit 6 selects the facing-dependent push sign and mirrored terrain sample. | `83:BAB0`, `84:92BE` |
| Boss direct page | +$20 | 2 | Bounds pointer. The curl transition sets $C945 and the terrain pass handles a null pointer. | `83:B43C`, `84:91C2`, `84:92B9` |
| Boss direct page | +$22 | 2 | Previous integer X from the slot wrapper, used to detect net motion in the terrain pass. | `80:D54A`, `84:92B1` |
| Boss direct page | +$27 | 1 | Low seven bits hold HP. Saved before weapon contact and restored on an immune ordinary hit. | `83:B2ED`, `83:B362`, `84:9B45` |
| Boss direct page | +$28 | 1 | Response row byte. $00 selects $86:EFB9, $0B selects $86:F0A9 via displacements relative to $86:EF37. Row $00 holds $80 except for columns $1B and $1C, which hold $7F and $10 across the 30-byte row. | `83:B30B`, `84:9E1E`, `84:9E25`, `84:9E40` |
| Boss direct page | +$33 | 1 | Nonzero disables the threat scan and cancels bit 7 protection. | `83:B301`, `83:BA20` |
| Boss direct page | +$34 | 1 | Wait countdown still decreases in wait guard if nonzero. Counter recovery reuses it. | `83:B685`, `83:B689`, `83:B80B` |
| Boss direct page | +$36 | 1 | Remaining volley requests. Guard exit checks this before resuming, counter setup clears it. | `83:B737`, `83:B76B`, `83:B798` |
| Boss direct page | +$37 | 1 | Bit 0 is active guard. Bit 7 is armor-dependent protection for ball or counter. Counter setup replaces the byte with $80. | `83:B2F5`, `83:B33B`, `83:B435`, `83:B61D`, `83:B695`, `83:B750`, `83:B769`, `83:B79C`, `83:B80D` |
| Boss direct page | +$38 | 1 | Immunity ticks. A previous value of one expires before the ordinary-hit restoration check. | `83:B311`, `83:B35C` |
| Boss direct page | +$39 | 1 | Saved HP byte from before collision. | `83:B2EF`, `83:B360` |
| Boss direct page | +$3B | 1 | Guard countdown, initialized to 30. Any reflected contact stores one. | `83:B339`, `83:B621`, `83:B68B`, `83:B759`, `83:B763` |
| Boss direct page | +$3C | 1 | Push ticks. Reflections add two modulo 256, successful guard acquisition clears the budget, and the push helper spends one per invocation when positive. | `83:B330`, `83:B335`, `83:BAA5`, `83:BAAE` |
| Player weapon slot | +$00 | 1 | Nonzero means the slot is eligible for the next filter. | `83:BA2E`, `84:9B5A` |
| Player weapon slot | +$11 | 1 | Bit 6 negates the sign-extended X center offset before the horizontal range test. | `83:BA52`, `83:BA57` |
| Player weapon slot | +$20 | 2 | Near pointer to the hitbox descriptor. The scan reads signed byte zero through Y and assumes the pointer is valid. | `83:BA3F`, `83:BA43` |
| Player weapon slot | +$2C | 1 | Guard claim byte. Zero is required. The 16-bit increment preserves the adjacent byte because no carry can arise. | `83:BA38`, `83:BA82` |
| Player weapon slot | +$30 | 1 | Nonzero excludes the slot in both passes. The reflection handler increments it except for weapon $1D. | `83:BA33`, `84:9B5F`, `84:9EFB` |
| Shared WRAM | $1F1D | 1 | Weapon column from the actual overlap, used for counter eligibility. | `84:9E35`, `83:B343` |
| Shared WRAM | $1F1E | 2 | Address of the overlapping weapon slot, distinct from the earlier claim. | `84:9E12` |
| Absolute scratch | $0005 | 1 | Reflection indicator saved on the stack before contact calculation reuses scratch memory. | `84:9E2F`, `84:9F01`, `84:9EC4`, `84:9EE1` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:D50D` | `46 D5` | `80` | `80:D546` | `80:D50C` | Near call to update an occupied slot. |
| `80:F91B` | `2B FA` | `80` | `80:FA2B` | `80:D55A` | Enemy $14 indexes word $14 at $F8F3 + 2*$14 in bank $80. |
| `80:FA2C` | `44 B1 83` | encoded | `83:B144` | `80:FA2B` | Long call from the enemy wrapper into the phase dispatcher. |
| `83:B149` | `51 B1` | `83` | `83:B151` | `83:B146` | Offset $00 selects admission. Adjacent entries are two-byte words in program bank $83. |
| `83:B14B` | `FC B1` | `83` | `83:B1FC` | `83:B146` | Offset $02 selects entrance. Adjacent entries are two-byte words in program bank $83. |
| `83:B14D` | `E8 B2` | `83` | `83:B2E8` | `83:B146` | Offset $04 selects combat. Adjacent entries are two-byte words in program bank $83. |
| `83:B14F` | `08 B9` | `83` | `83:B908` | `83:B146` | Offset $06 selects defeat. Adjacent entries are two-byte words in program bank $83. |
| `83:B3DA` | `E4 B3` | `83` | `83:B3E4` | `83:B2EA` | Offset $00 selects movement. Adjacent entries are two-byte words in program bank $83. |
| `83:B3DC` | `9D B6` | `83` | `83:B69D` | `83:B2EA` | Offset $02 selects volley. Adjacent entries are two-byte words in program bank $83. |
| `83:B3DE` | `F5 B5` | `83` | `83:B5F5` | `83:B2EA` | Offset $04 selects waiting. Adjacent entries are two-byte words in program bank $83. |
| `83:B3E0` | `84 B7` | `83` | `83:B784` | `83:B2EA` | Offset $06 selects counter. Adjacent entries are two-byte words in program bank $83. |
| `83:B3E2` | `26 B8` | `83` | `83:B826` | `83:B2EA` | Offset $08 selects damage reaction. Adjacent entries are two-byte words in program bank $83. |
| `83:B3EB` | `16 B4` | `83` | `83:B416` | `83:B3E6` | Movement offset $02 selects curl and its protection marker. |
| `83:B5FA` | `00 B6` | `83` | `83:B600` | `83:B5F7` | Offset $00 selects wait setup. Adjacent entries are two-byte words in program bank $83. |
| `83:B5FC` | `0E B6` | `83` | `83:B60E` | `83:B5F7` | Offset $02 selects normal waiting. Adjacent entries are two-byte words in program bank $83. |
| `83:B5FE` | `82 B6` | `83` | `83:B682` | `83:B5F7` | Offset $04 selects guarded waiting. Adjacent entries are two-byte words in program bank $83. |
| `83:B6A2` | `A8 B6` | `83` | `83:B6A8` | `83:B69F` | Offset $00 selects volley setup. Adjacent entries are two-byte words in program bank $83. |
| `83:B6A4` | `BE B6` | `83` | `83:B6BE` | `83:B69F` | Offset $02 selects active volley. Adjacent entries are two-byte words in program bank $83. |
| `83:B6A6` | `5C B7` | `83` | `83:B75C` | `83:B69F` | Offset $04 selects guarded volley. Adjacent entries are two-byte words in program bank $83. |
| `83:B789` | `8F B7` | `83` | `83:B78F` | `83:B786` | Offset $00 selects counter setup. Adjacent entries are two-byte words in program bank $83. |
| `83:B78B` | `A5 B7` | `83` | `83:B7A5` | `83:B786` | Offset $02 selects active counter. Adjacent entries are two-byte words in program bank $83. |
| `83:B78D` | `16 B8` | `83` | `83:B816` | `83:B786` | Offset $04 selects counter recovery. Adjacent entries are two-byte words in program bank $83. |
| `83:B32B` | `43 9B 84` | encoded | `84:9B43` | `83:B32A` | Long call into the ordinary collision scan after the current action. |
| `83:B613` | `20 BA` | `83` | `83:BA20` | `83:B612` | Wait threat scan. |
| `83:B742` | `20 BA` | `83` | `83:BA20` | `83:B741` | Volley threat scan. |
| `83:BAC6` | `BE 91 84` | encoded | `84:91BE` | `83:BAC5` | Recheck terrain immediately after each nonzero push. |
| `84:91D6` | `AC 92` | `84` | `84:92AC` | `84:91D5` | Horizontal terrain check with X pointing to the preserved actor. |
| `84:9B6B` | `10 9E` | `84` | `84:9E10` | `84:9B6A` | First overlap tail-jumps to weapon response selection. |
| `84:9EE5` | `E9 9E` | `84` | `84:9EE9` | `84:9E4B` | Special response $80 uses byte offset zero into the two-byte program-bank pointer table. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:D500

Visit the fifteen regular slots. SEP fixes both register widths before calling each actor.

```asm
; Source    M   X   Instruction       Interpretation
80:D500   8   8   REP #$20
80:D502  16   8   LDA #$0E68        ; Start with direct page $0E68.
80:D505  16   8   TCD
80:D506  16   8   SEP #$30
80:D508   8   8   LDA $00
80:D50A   8   8   BEQ $80:D50F      ; Skip slots with a zero active byte.
80:D50C   8   8   JSR $D546         ; Snapshot and dispatch the current actor.
80:D50F   8   8   REP #$21          ; Clear carry and widen A for the stride.
80:D511  16   8   TDC
80:D512  16   8   ADC #$0040        ; Advance the slot base by $40 bytes.
80:D515  16   8   CMP #$1228
80:D518  16   8   BCC $80:D505      ; Loop up to, excluding, $1228.
80:D51A  16   8   SEP #$30
80:D51C   8   8   RTS
```

### 80:D546

Resolve the event ID via the enemy directory.

```asm
; Source    M   X   Instruction       Interpretation
80:D546   8   8   REP #$20
80:D548  16   8   LDA $05
80:D54A  16   8   STA $22           ; Record the previous integer X coordinate.
80:D54C  16   8   LDA $08
80:D54E  16   8   STA $24           ; Record the previous integer Y coordinate.
80:D550  16   8   SEP #$20
80:D552   8   8   LDA #$80
80:D554   8   8   TRB $0E           ; Clear flag $80 before calling the controller.
80:D556   8   8   LDA $0A
80:D558   8   8   ASL A             ; Double the byte ID to obtain a word offset.
80:D559   8   8   TAX
80:D55A   8   8   JMP ($F8F3,X)     ; ID $14 selects $80:F91B in the directory at $80:F8F3.
```

### 80:FA2B

Bridge the bank-local directory to the long boss call.

```asm
; Source    M   X   Instruction       Interpretation
80:FA2B   8   8   JSL $83B144       ; The long call preserves the slot direct page as the actor context.
80:FA2F   8   8   RTS               ; Return to the slot loop.
```

### 83:B144

Dispatch the even phase byte. The slot wrapper has established M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
83:B144   8   8   LDX $01           ; Read +$01 without scaling it.
83:B146   8   8   JMP ($B149,X)     ; Use byte offsets $00, $02, $04 and $06 in the phase table.
```

### 83:B2C6

Leave the last entrance substate with the first roll already counted.

```asm
; Source    M   X   Instruction       Interpretation
83:B2C6   8   8   DEC $34
83:B2C8   8   8   BNE $83:B2E7      ; Stay in the entrance until the delay expires.
83:B2CA   8   8   LDA #$04
83:B2CC   8   8   STA $01           ; Set phase $04 for combat.
83:B2CE   8   8   STZ $02           ; Select the first movement action.
83:B2D0   8   8   STZ $03           ; Reset the substate.
83:B2D2   8   8   STZ $31           ; Remember action $00.
83:B2D4   8   8   LDA #$01
83:B2D6   8   8   STA $32           ; Count that action as the first choice.
83:B2D8   8   8   JSL $849FFE       ; Call the shared entrance release helper.
83:B2DC   8   8   LDA $1F26
83:B2DF   8   8   BEQ $83:B2E7      ; Skip the extra request when the room flag is clear.
83:B2E1   8   8   LDA #$1E
83:B2E3   8   8   JSL $8087A2       ; Submit request $1E.
83:B2E7   8   8   RTS
```

### 83:B2E8

Run one action, then compute the protection row from the resulting flags.

```asm
; Source    M   X   Instruction       Interpretation
83:B2E8   8   8   LDX $02
83:B2EA   8   8   JSR ($B3DA,X)     ; Call through a five-word table. The action returns here before weapon contact.
83:B2ED   8   8   LDA $27
83:B2EF   8   8   STA $39           ; Save HP before the shared damage pass.
83:B2F1   8   8   LDA $35
83:B2F3   8   8   TSB $11           ; Reapply the saved attribute mask.
83:B2F5   8   8   LDA $37
83:B2F7   8   8   BMI $83:B301      ; Bit 7 selects the armor-dependent check before bit 0 is considered.
83:B2F9   8   8   AND #$01
83:B2FB   8   8   BEQ $83:B309      ; With both flags clear, choose row $0B.
83:B2FD   8   8   LDA #$00
83:B2FF   8   8   BRA $83:B30B      ; Guard alone selects row $00.
```

### 83:B301

Resolve bit 7 protection against armor loss.

```asm
; Source    M   X   Instruction       Interpretation
83:B301   8   8   LDA $33
83:B303   8   8   BNE $83:B309      ; Nonzero armor loss forces the exposed row.
83:B305   8   8   LDA #$00
83:B307   8   8   BRA $83:B30B      ; Intact armor selects row $00.
```

### 83:B309

Apply the chosen row and run the weapon check after the immunity tick.

```asm
; Source    M   X   Instruction       Interpretation
83:B309   8   8   LDA #$0B          ; Exposed response index.
83:B30B   8   8   STA $28           ; Set the row before entering the common collision code.
83:B30D   8   8   LDA $38
83:B30F   8   8   BEQ $83:B32A      ; Bypass the timer path when already at zero.
83:B311   8   8   DEC $38           ; Decrement before resolving the hit.
83:B313   8   8   LDA $02
83:B315   8   8   CMP #$08
83:B317   8   8   BNE $83:B31F
83:B319   8   8   LDA $03
83:B31B   8   8   CMP #$08
83:B31D   8   8   BCS $83:B32A      ; Skip attribute flashing during the later reaction substates.
83:B31F   8   8   LDA $38
83:B321   8   8   LSR A
83:B322   8   8   LSR A
83:B323   8   8   LSR A
83:B324   8   8   BCC $83:B32A      ; Test bit 2 of the decremented timer via carry.
83:B326   8   8   LDA #$0E
83:B328   8   8   TRB $11           ; Remove attribute bits $0E on this flash phase.
83:B32A   8   8   JSL $849B43       ; The shared pass scans weapons in ascending slot order.
83:B32E   8   8   BVC $83:B35A      ; V clear goes to the ordinary hit or no-hit path.
83:B330   8   8   LDA $3C
83:B332   8   8   CLC
83:B333   8   8   ADC #$02
83:B335   8   8   STA $3C           ; Reflection adds two to the byte-sized push budget.
83:B337   8   8   LDA #$01
83:B339   8   8   STA $3B           ; Shorten the guard timer to one update.
83:B33B   8   8   LDA $37
83:B33D   8   8   LSR A
83:B33E   8   8   BCS $83:B343      ; Only bit 0 qualifies for the counter test.
83:B340   8   8   JMP $B3C7         ; A protected roll or active counter skips that test.
```

### 83:B343

Filter reflected hits by the contacting weapon column.

```asm
; Source    M   X   Instruction       Interpretation
83:B343   8   8   LDA $1F1D         ; Read the column captured by the collision pass.
83:B346   8   8   CMP #$02
83:B348   8   8   BEQ $83:B352      ; Accept $02.
83:B34A   8   8   CMP #$03
83:B34C   8   8   BEQ $83:B352      ; Accept $03.
83:B34E   8   8   CMP #$01
83:B350   8   8   BNE $83:B3C7      ; Reject anything other than the remaining allowed column $01.
83:B352   8   8   LDA #$06
83:B354   8   8   STA $02           ; Queue action $06 for the next dispatch.
83:B356   8   8   STZ $03           ; Start with counter substate zero.
83:B358   8   8   BRA $83:B3C7      ; Continue to the body contact path.
```

### 83:B35A

Preserve the pre-contact HP byte while immunity remains.

```asm
; Source    M   X   Instruction       Interpretation
83:B35A   8   8   BEQ $83:B3C7      ; Skip the damage path on a zero result.
83:B35C   8   8   LDA $38
83:B35E   8   8   BEQ $83:B366      ; A timer that has just reached zero permits the new hit.
83:B360   8   8   LDA $39
83:B362   8   8   STA $27           ; Restore the saved HP byte.
83:B364   8   8   BRA $83:B3C7      ; Continue into body contact.
```

### 83:B3E4

Dispatch the eight movement substates.

```asm
; Source    M   X   Instruction       Interpretation
83:B3E4   8   8   LDX $03
83:B3E6   8   8   JMP ($B3E9,X)     ; Substate $02 enters the curl path that raises protection.
```

### 83:B416

Set rolling protection on the transition marker.

```asm
; Source    M   X   Instruction       Interpretation
83:B416   8   8   JSL $84AC9B       ; Refresh facing.
83:B41A   8   8   JSL $8281E8       ; Advance the movement helper.
83:B41E   8   8   JSL $848EEA       ; Advance animation before checking the marker.
83:B422   8   8   JSL $8491BE       ; Run the terrain pass.
83:B426   8   8   LDA $0F
83:B428   8   8   BPL $83:B440      ; Remain here until the marker sign bit is set.
83:B42A   8   8   LDA #$04
83:B42C   8   8   STA $03           ; Select substate $04.
83:B42E   8   8   LDA #$0B
83:B430   8   8   JSR $B9C8         ; Request the ball selector.
83:B433   8   8   LDA #$80
83:B435   8   8   TSB $37           ; Set bit 7 while preserving the other bits.
83:B437   8   8   REP #$20
83:B439  16   8   LDA #$C945
83:B43C  16   8   STA $20           ; Install the round bounds pointer $C945.
83:B43E  16   8   SEP #$20
83:B440   8   8   RTS
```

### 83:B5F5

Dispatch the waiting action.

```asm
; Source    M   X   Instruction       Interpretation
83:B5F5   8   8   LDX $03
83:B5F7   8   8   JMP ($B5FA,X)     ; Select initialization, waiting or guarded waiting by +$03.
```

### 83:B60E

Enter guard from waiting before spending any remaining wait ticks.

```asm
; Source    M   X   Instruction       Interpretation
83:B60E   8   8   JSL $84AC9B       ; Face X before the scan.
83:B612   8   8   JSR $BA20         ; Check the first eligible threat and draw if found.
83:B615   8   8   BEQ $83:B628      ; Failure resumes the normal countdown.
83:B617   8   8   LDA #$04
83:B619   8   8   STA $03           ; Enter substate $04 of the waiting action.
83:B61B   8   8   LDA #$01
83:B61D   8   8   TSB $37           ; Set guard bit 0.
83:B61F   8   8   LDA #$1E
83:B621   8   8   STA $3B           ; Set the hold to 30 ticks.
83:B623   8   8   LDA #$09
83:B625   8   8   JMP $B9C8         ; Tail-call animation selection with request $09.
```

### 83:B682

Guarded waiting preserves facing and spends the wait timer in parallel.

```asm
; Source    M   X   Instruction       Interpretation
83:B682   8   8   JSR $BAAA         ; Apply any pending push before timer updates.
83:B685   8   8   LDA $34
83:B687   8   8   BEQ $83:B68B      ; Avoid wrapping a wait timer already at zero.
83:B689   8   8   DEC $34           ; Spend a remaining wait tick.
83:B68B   8   8   DEC $3B
83:B68D   8   8   BNE $83:B69C      ; Remain guarded while +$3B is nonzero.
83:B68F   8   8   LDA #$02
83:B691   8   8   STA $03           ; Return to waiting substate $02.
83:B693   8   8   LDA #$01
83:B695   8   8   TRB $37           ; Clear bit 0 before this update's collision test.
83:B697   8   8   LDA #$00
83:B699   8   8   JMP $B9C8         ; Tail-call the idle animation request.
```

### 83:B69D

Dispatch the volley action.

```asm
; Source    M   X   Instruction       Interpretation
83:B69D   8   8   LDX $03
83:B69F   8   8   JMP ($B6A2,X)     ; The third word is the guarded volley handler.
```

### 83:B733

The turn marker can choose waiting, then the threat scan can override it.

```asm
; Source    M   X   Instruction       Interpretation
83:B733   8   8   JSL $84AC9B       ; Refresh facing at the turn marker.
83:B737   8   8   LDA $36
83:B739   8   8   BNE $83:B741      ; Retain the volley while shots remain.
83:B73B   8   8   LDA #$04
83:B73D   8   8   STA $02           ; With no shots left, provisionally choose waiting.
83:B73F   8   8   STZ $03           ; Reset the pending wait substate.
83:B741   8   8   JSR $BA20         ; Shared scan point after volley processing.
83:B744   8   8   BEQ $83:B75B      ; On failure preserve the state already selected.
83:B746   8   8   LDA #$02
83:B748   8   8   STA $02           ; Force action $02 even after the provisional switch to waiting.
83:B74A   8   8   LDA #$04
83:B74C   8   8   STA $03           ; Select the guarded volley handler.
83:B74E   8   8   LDA #$01
83:B750   8   8   TSB $37           ; Set guard bit 0.
83:B752   8   8   LDA #$09
83:B754   8   8   JSR $B9C8         ; Request animation $09.
83:B757   8   8   LDA #$1E
83:B759   8   8   STA $3B           ; Give the guard 30 ticks.
83:B75B   8   8   RTS
```

### 83:B75C

End a guarded volley or resume it when requests remain.

```asm
; Source    M   X   Instruction       Interpretation
83:B75C   8   8   JSL $84AC9B       ; Refresh facing on every guarded volley update.
83:B760   8   8   JSR $BAAA         ; Apply push using the new facing.
83:B763   8   8   DEC $3B
83:B765   8   8   BNE $83:B783      ; Keep guarding until the timer reaches zero.
83:B767   8   8   LDA #$01
83:B769   8   8   TRB $37           ; Drop guard bit 0.
83:B76B   8   8   LDA $36
83:B76D   8   8   BNE $83:B77A      ; Resume firing if the shot count is nonzero.
83:B76F   8   8   LDA #$04
83:B771   8   8   STA $02           ; Otherwise select waiting.
83:B773   8   8   STZ $03           ; Restart at waiting initialization.
83:B775   8   8   LDA #$00
83:B777   8   8   JMP $B9C8         ; Request idle animation.
```

### 83:B77A

Resume an interrupted volley.

```asm
; Source    M   X   Instruction       Interpretation
83:B77A   8   8   LDA #$02
83:B77C   8   8   STA $03           ; Select active volley substate $02.
83:B77E   8   8   LDA #$06
83:B780   8   8   JSR $B9C8         ; Request volley animation again without rerolling the count.
83:B783   8   8   RTS
```

### 83:B784

Dispatch the counter action.

```asm
; Source    M   X   Instruction       Interpretation
83:B784   8   8   LDX $03
83:B786   8   8   JMP ($B789,X)     ; The three words cover setup, active response and recovery.
```

### 83:B78F

Initialize the counter without retaining the guard bit.

```asm
; Source    M   X   Instruction       Interpretation
83:B78F   8   8   LDA #$02
83:B791   8   8   STA $03           ; Advance to substate $02.
83:B793   8   8   LDA #$0A
83:B795   8   8   JSR $B9C8         ; Request counter animation $0A.
83:B798   8   8   STZ $36           ; Cancel the previous volley.
83:B79A   8   8   LDA #$80
83:B79C   8   8   STA $37           ; Replace the flag byte with $80. Further reflections cannot requeue a counter through bit 0.
83:B79E   8   8   LDA #$4E
83:B7A0   8   8   JSL $8088A2       ; Submit request $4E.
83:B7A4   8   8   RTS
```

### 83:B7A5

Push begins after counter setup.

```asm
; Source    M   X   Instruction       Interpretation
83:B7A5   8   8   JSR $BAAA         ; Spend a pending push tick here, one action update after setup.
83:B7A8   8   8   JSL $848EEA       ; Advance the counter animation.
83:B7AC   8   8   LDA $17
83:B7AE   8   8   BPL $83:B815      ; A missing marker skips the release path.
```

### 83:B803

Clear protection at burst completion or allocation failure.

```asm
; Source    M   X   Instruction       Interpretation
83:B803   8  16   SEP #$10          ; Restore eight-bit index registers after projectile allocation.
83:B805   8   8   LDA #$04
83:B807   8   8   STA $03           ; Select counter recovery.
83:B809   8   8   LDA #$1E
83:B80B   8   8   STA $34           ; Set a 30-tick recovery.
83:B80D   8   8   STZ $37           ; Clear protection before the subsequent contact pass.
83:B80F   8   8   LDA #$02
83:B811   8   8   JSL $8088A2       ; Submit request $02.
83:B815   8   8   RTS
```

### 83:BA20

Disable threat acquisition after armor loss.

```asm
; Source    M   X   Instruction       Interpretation
83:BA20   8   8   LDA $33
83:BA22   8   8   BEQ $83:BA27      ; Only zero allows scanning.
83:BA24   8   8   LDA #$00          ; Return zero to either caller without consuming a sample.
83:BA26   8   8   RTS
```

### 83:BA27

Search slot bases $1228 to $13E8 in steps of $40. Candidate X uses the hit center and Y uses the origin.

```asm
; Source    M   X   Instruction       Interpretation
83:BA27   8   8   REP #$10
83:BA29   8  16   LDX #$1228        ; Start at the first player weapon with X16.
83:BA2C   8  16   SEP #$20          ; Restore byte field reads for each iteration.
83:BA2E   8  16   LDA $0000,X
83:BA31   8  16   BEQ $83:BA87      ; Skip inactive slots.
83:BA33   8  16   LDA $0030,X
83:BA36   8  16   BNE $83:BA87      ; Skip slots with a nonzero +$30.
83:BA38   8  16   LDA $002C,X
83:BA3B   8  16   BNE $83:BA87      ; Skip already claimed slots.
83:BA3D   8  16   REP #$20
83:BA3F  16  16   LDA $0020,X       ; Load the slot's 16-bit hitbox address.
83:BA42  16  16   TAY
83:BA43  16  16   LDA $0000,Y       ; Read the first descriptor word through Y.
83:BA46  16  16   AND #$00FF        ; Keep only the signed X offset.
83:BA49  16  16   BIT #$0080
83:BA4C  16  16   BEQ $83:BA51
83:BA4E  16  16   ORA #$FF00        ; Sign extend a negative center byte.
83:BA51  16  16   PHA
83:BA52  16  16   LDA $0011,X
83:BA55  16  16   XBA               ; Move the low flag byte into the high half of A.
83:BA56  16  16   ASL A
83:BA57  16  16   ASL A             ; The second shift exports bit 6 of +$11 to carry.
83:BA58  16  16   PLA
83:BA59  16  16   BCC $83:BA5F      ; Use the original signed center if carry is clear.
83:BA5B  16  16   EOR #$FFFF
83:BA5E  16  16   INC A             ; Complete the negation for a mirrored center.
83:BA5F  16  16   CLC
83:BA60  16  16   ADC $0005,X       ; Add the slot origin X.
83:BA63  16  16   SEC
83:BA64  16  16   SBC $05           ; Subtract the boss origin X.
83:BA66  16  16   BCS $83:BA6C      ; Use the positive difference or negate on borrow.
83:BA68  16  16   EOR #$FFFF
83:BA6B  16  16   INC A
83:BA6C  16  16   CMP #$0050
83:BA6F  16  16   BCS $83:BA87      ; Reject horizontal distance of 80 pixels or more.
83:BA71  16  16   LDA $08
83:BA73  16  16   SEC
83:BA74  16  16   SBC $0008,X       ; Subtract weapon origin Y directly from boss Y.
83:BA77  16  16   BCS $83:BA7D
83:BA79  16  16   EOR #$FFFF
83:BA7C  16  16   INC A
83:BA7D  16  16   CMP #$0024
83:BA80  16  16   BCS $83:BA87      ; Reject vertical distance of 36 pixels or more.
83:BA82  16  16   INC $002C,X       ; Increment the word at +$2C before the draw. The tested low byte was zero, so it becomes one without changing +$2D.
83:BA85  16  16   BRA $83:BA99      ; Stop after the first geometrically eligible candidate.
```

### 83:BA87

Continue after either a byte flag rejection or a word distance rejection. REP normalizes both incoming M widths.

```asm
; Source    M   X   Instruction       Interpretation
83:BA87   8  16   REP #$20          ; A rejected distance may enter with M16. This instruction is width independent.
83:BA89  16  16   TXA
83:BA8A  16  16   CLC
83:BA8B  16  16   ADC #$0040        ; Advance by one 64-byte slot.
83:BA8E  16  16   TAX
83:BA8F  16  16   CMP #$1428
83:BA92  16  16   BCC $83:BA2C      ; Retry only while X is below $1428.
```

### 83:BA94

Return failure after exhaustion or a rejected draw.

```asm
; Source    M   X   Instruction       Interpretation
83:BA94  16  16   SEP #$30          ; Normalize both widths on either path.
83:BA96   8   8   LDA #$00          ; The caller tests this zero result.
83:BA98   8   8   RTS
```

### 83:BA99

Roll only once for the claimed slot.

```asm
; Source    M   X   Instruction       Interpretation
83:BA99  16  16   SEP #$30          ; Leave the wide distance calculation.
83:BA9B   8   8   JSL $849086       ; Advance the shared RNG.
83:BA9F   8   8   AND #$0F          ; Use its low four bits.
83:BAA1   8   8   CMP #$04
83:BAA3   8   8   BCC $83:BA94      ; Draws 0 through 3 fail without undoing the claim or resuming the loop.
83:BAA5   8   8   STZ $3C           ; Clear old push only on success.
83:BAA7   8   8   LDA #$01          ; Return nonzero for draws 4 through 15.
83:BAA9   8   8   RTS
```

### 83:BAAA

Apply one push tick in integer pixels, then invoke terrain correction.

```asm
; Source    M   X   Instruction       Interpretation
83:BAAA   8   8   LDA $3C
83:BAAC   8   8   BEQ $83:BAC9      ; A zero budget returns without probing terrain.
83:BAAE   8   8   DEC $3C           ; Consume one tick.
83:BAB0   8   8   LDA $11
83:BAB2   8   8   ASL A
83:BAB3   8   8   ASL A             ; Carry receives the current facing bit.
83:BAB4   8   8   REP #$20
83:BAB6  16   8   LDA #$0002
83:BAB9  16   8   BCC $83:BABE      ; Facing bit clear keeps +2.
83:BABB  16   8   LDA #$FFFE        ; Facing bit set uses -2.
83:BABE  16   8   CLC
83:BABF  16   8   ADC $05
83:BAC1  16   8   STA $05           ; Write integer X only.
83:BAC3  16   8   SEP #$20
83:BAC5   8   8   JSL $8491BE       ; Probe the shifted position.
83:BAC9   8   8   RTS
```

### 84:91BE

The push target saves the actor direct page and coordinates terrain probes.

```asm
; Source    M   X   Instruction       Interpretation
84:91BE   8   8   PHP
84:91BF   8   8   PHD
84:91C0   8   8   REP #$30
84:91C2  16  16   LDA $20           ; Read the current bounds pointer as a word.
84:91C4  16  16   BEQ $84:91DB      ; Skip both probes when the actor has no bounds.
84:91C6  16  16   TDC
84:91C7  16  16   TAX               ; Keep the original direct page in X.
84:91C8  16  16   LDA #$0000
84:91CB  16  16   TCD               ; Use direct page zero for the scratch area.
84:91CC  16  16   STZ $14           ; Clear the scratch word.
84:91CE  16  16   LDA $2B,X
84:91D0  16  16   AND #$FF00
84:91D3  16  16   STA $2B,X         ; Clear only actor +$2B, retaining adjacent +$2C.
84:91D5  16  16   JSR $92AC         ; Begin with horizontal displacement relative to saved X.
84:91D8  16  16   JSR $91ED         ; Then evaluate the vertical displacement path.
84:91DB  16  16   PLD               ; Restore the actor direct page.
84:91DC  16  16   PLP               ; Restore the caller's widths.
```

### 84:91DD

Return to the push helper after status restoration.

```asm
; Source    M   X   Instruction       Interpretation
84:91DD   8   8   RTL               ; This caller entered with M8/X8.
```

### 84:92AC

Derive the first horizontal terrain sample for recoil.

```asm
; Source    M   X   Instruction       Interpretation
84:92AC  16  16   REP #$30
84:92AE  16  16   LDA $05,X
84:92B0  16  16   SEC
84:92B1  16  16   SBC $22,X         ; Subtract the integer X saved by the slot wrapper.
84:92B3  16  16   STA $00
84:92B5  16  16   SEP #$20
84:92B7   8  16   BEQ $84:9305      ; No net horizontal movement skips this probe.
84:92B9   8  16   LDY $20,X         ; Fetch the actor bounds pointer.
84:92BB   8  16   LDA $0005,Y       ; Read the horizontal center for terrain samples.
84:92BE   8  16   BIT $11,X
84:92C0   8  16   BVC $84:92C5      ; Bit 6 of the body flags controls mirroring.
84:92C2   8  16   EOR #$FF
84:92C4   8  16   INC A
84:92C5   8  16   BIT $00
84:92C7   8  16   BPL $84:92CF      ; Positive displacement uses the other edge.
84:92C9   8  16   SEC
84:92CA   8  16   SBC $0007,Y       ; Subtract the horizontal extent for leftward movement.
84:92CD   8  16   BRA $84:92D3      ; Join common sample setup.
```

### 84:92CF

Probe the edge in the direction of travel.

```asm
; Source    M   X   Instruction       Interpretation
84:92CF   8  16   CLC
84:92D0   8  16   ADC $0007,Y       ; Add the horizontal extent for rightward movement.
84:92D3   8  16   STA $29,X         ; Store the selected horizontal offset.
84:92D5   8  16   LDA $0006,Y
84:92D8   8  16   STA $2A,X         ; Use the terrain center Y for the first probe.
84:92DA   8  16   JSR $9315         ; Run the shared sample routine.
84:92DD   8  16   BNE $84:9305      ; A nonzero result ends this probe sequence.
```

### 84:9B43

Restart physical collision independently of the earlier guard claim.

```asm
; Source    M   X   Instruction       Interpretation
84:9B43   8   8   REP #$10
84:9B45   8  16   LDA $27
84:9B47   8  16   AND #$7F
84:9B49   8  16   STA $27           ; Clear the previous HP marker.
84:9B4B   8  16   BEQ $84:9B79      ; Skip a receiver with no remaining HP.
84:9B4D   8  16   LDA $30
84:9B4F   8  16   BNE $84:9B79      ; Reject disabled receivers.
84:9B51   8  16   LDA $0E
84:9B53   8  16   BEQ $84:9B79      ; Require a nonzero receiver +$0E.
84:9B55   8  16   LDX #$1228        ; Restart at $1228 even if guard already scanned a later slot.
84:9B58   8  16   SEP #$20
84:9B5A   8  16   LDA $0000,X
84:9B5D   8  16   BEQ $84:9B6D      ; Reject an inactive weapon.
84:9B5F   8  16   LDA $0030,X
84:9B62   8  16   BNE $84:9B6D      ; Check +$30, with no +$2C claim filter here.
84:9B64   8  16   JSL $849C0E       ; Test actual overlap.
84:9B68   8  16   BCC $84:9B6D      ; Advance when carry is clear.
84:9B6A   8  16   JMP $9E10         ; The first overlap transfers to the response lookup.
```

### 84:9B6D

Iterate the same eight slots and return zero on exhaustion.

```asm
; Source    M   X   Instruction       Interpretation
84:9B6D   8  16   REP #$21          ; Clear carry and widen A for the advance.
84:9B6F  16  16   TXA
84:9B70  16  16   ADC #$0040        ; Use a $40-byte stride.
84:9B73  16  16   TAX
84:9B74  16  16   CMP #$1428
84:9B77  16  16   BCC $84:9B58      ; Stop at exclusive end $1428.
84:9B79  16  16   SEP #$30          ; Restore byte registers on exhausted and early exits.
84:9B7B   8   8   LDA #$00          ; Return zero.
84:9B7D   8   8   RTL
```

### 84:9E10

Resolve response data through the row directory and invoke a special handler on a negative byte.

```asm
; Source    M   X   Instruction       Interpretation
84:9E10   8  16   REP #$20
84:9E12  16  16   STX $1F1E         ; Record the actual overlapping weapon address.
84:9E15  16  16   LDA $000A,X       ; Use its ID byte as the column.
84:9E18  16  16   AND #$00FF
84:9E1B  16  16   STA $0000         ; Save the zero-extended column.
84:9E1E  16  16   LDA $28           ; Fetch the receiver's row byte.
84:9E20  16  16   AND #$00FF
84:9E23  16  16   ASL A             ; Multiply by two to index relative words.
84:9E24  16  16   TAY
84:9E25  16  16   LDA $EF37,Y       ; With DB $86, rows $00 and $0B supply $0082 and $0172 respectively.
84:9E28  16  16   CLC
84:9E29  16  16   ADC $0000         ; Add the column to the row displacement.
84:9E2C  16  16   TAY
84:9E2D  16  16   SEP #$20
84:9E2F   8  16   STZ $0005         ; Clear the reflection indicator.
84:9E32   8  16   LDA $0000
84:9E35   8  16   STA $1F1D         ; Publish the weapon column for the boss's later test.
84:9E38   8  16   LDA #$01
84:9E3A   8  16   STA $0004         ; Default the ordinary result to one.
84:9E3D   8  16   LDA #$00
84:9E3F   8  16   XBA               ; Zero the high half before forming a 16-bit special-handler index.
84:9E40   8  16   LDA $EF37,Y       ; Read the response at $86:EF37 + row displacement + column.
84:9E43   8  16   BPL $84:9E53      ; Nonnegative values follow ordinary damage processing.
84:9E45   8  16   STX $0000         ; Save the weapon pointer while X becomes the dispatch index.
84:9E48   8  16   AND #$7F          ; Strip the special bit. Response $80 yields byte offset zero.
84:9E4A   8  16   TAX
84:9E4B   8  16   JSR ($9EE5,X)     ; Dispatch a program-bank-relative handler.
84:9E4E   8  16   LDX $0000         ; Restore the overlapping slot pointer.
84:9E51   8  16   BRA $84:9EA4      ; Join the common contact return path.
```

### 84:9EE9

Implement response $80 in the common weapon code.

```asm
; Source    M   X   Instruction       Interpretation
84:9EE9   8  16   LDX $0000         ; Reload the saved weapon slot.
84:9EEC   8  16   LDA #$04
84:9EEE   8  16   STA $0001,X       ; Set weapon phase $04.
84:9EF1   8  16   STZ $0002,X       ; Reset its action byte.
84:9EF4   8  16   LDA $000A,X
84:9EF7   8  16   CMP #$1D
84:9EF9   8  16   BEQ $84:9EFE      ; Weapon $1D bypasses the +$30 increment.
84:9EFB   8  16   INC $0030,X       ; Exclude other reflected weapons from the next eligible scan while set.
84:9EFE   8  16   STZ $0004         ; Clear the ordinary result.
84:9F01   8  16   INC $0005         ; Raise the reflection indicator.
84:9F04   8  16   LDA #$10
84:9F06   8  16   JSL $8088A2       ; Submit request $10.
84:9F0A   8  16   RTS
```

### 84:9EA4

Record the contact side before restoring the response flags.

```asm
; Source    M   X   Instruction       Interpretation
84:9EA4   8  16   LDA #$00
84:9EA6   8  16   STA $1F1B         ; Start with a clear side bit.
84:9EA9   8  16   LDY $001A,X
84:9EAC   8  16   BEQ $84:9EB7      ; For zero horizontal velocity compare positions instead.
84:9EAE   8  16   BPL $84:9EC0      ; A positive velocity keeps the clear side bit.
84:9EB0   8  16   LDA #$40
84:9EB2   8  16   STA $1F1B         ; Negative velocity selects bit $40.
84:9EB5   8  16   BRA $84:9EC0      ; Join response preservation.
```

### 84:9EB7

Break the zero-velocity tie by integer X.

```asm
; Source    M   X   Instruction       Interpretation
84:9EB7   8  16   LDY $0005,X
84:9EBA   8  16   CPY $05           ; Compare weapon X with boss X.
84:9EBC   8  16   BCC $84:9EC0      ; Keep zero for a weapon to the left.
84:9EBE   8  16   BRA $84:9EB0      ; Equality also selects bit $40.
```

### 84:9EC0

Preserve both return bytes across contact-coordinate calculation.

```asm
; Source    M   X   Instruction       Interpretation
84:9EC0   8  16   LDA $0004
84:9EC3   8  16   PHA               ; Save the ordinary result.
84:9EC4   8  16   LDA $0005
84:9EC7   8  16   PHA               ; Push the reflection indicator above it.
84:9EC8   8  16   PHX
84:9EC9   8  16   JSL $84A544       ; Compute the contact point using the shared scratch area.
84:9ECD   8  16   PLX
84:9ECE   8  16   REP #$20
84:9ED0  16  16   LDA $0000
84:9ED3  16  16   STA $0033,X       ; Publish the first contact coordinate in the weapon slot.
84:9ED6  16  16   LDA $0002
84:9ED9  16  16   STA $0035,X       ; Publish the second contact coordinate.
84:9EDC  16  16   SEP #$30          ; Restore eight-bit registers before pulling the two result bytes.
84:9EDE   8   8   PLA
84:9EDF   8   8   BEQ $84:9EE3      ; Skip explicit V setting if the reflection indicator was zero.
84:9EE1   8   8   SEP #$40          ; Set V for reflected contact.
84:9EE3   8   8   PLA               ; Restore the ordinary result and its Z flag without disturbing V.
84:9EE4   8   8   RTL
```

## Sources

- `docs/bosses/review/X1-ArmoredArmadillo.md`
- `docs/bosses/encounters/X1-ArmoredArmadillo.md`
- `MegaEDXCore/Research/mmx1-armored-armadillo.json`
- `XSharp.Bosses.X1/Controllers/ArmoredArmadilloControl.cs`
- `XSharp.Tests/X1ArmoredArmadilloControlTests.cs`

## Open questions

- No emulator trace was collected. Test two active weapons with the first inside the guard window and only the second overlapping. Repeat with draws $03 and $04, then verify +$2C, $1F1D, +$3B and the next action.
- The table walks document valid state offsets only. They do not show every action body, ordinary damage path, animation duration, projectile spawn or terrain correction.
- The shared response lookup assumes the standard X1 data bank $86. The protection and exposed row offsets were checked in this revision. Indexed indirect jumps use the program bank independently of the data bank.
