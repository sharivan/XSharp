# X3 — Tunnel Rhino recovery gate and drill reservation checks

On the supplied X3 revision B226F7EC59283B05C1E276E2F433893F45027CAC, $3F:EB94 starts recovery by selecting action $0C, clearing its substate and selecting animation zero. It does not release a drill. This path waits for two player conditions to clear, arms 30 updates and only then enters the decision at $3F:EBA1. The decision reads +$3D only on the volley path. A nonzero count redirects to a fresh charge without clearing reservations. The body uses byte A and byte indices here. Immediate masks, adjacent action and substate bytes, and program-bank word dispatch using raw even offsets constrain those widths. The bank $3F routines are ROM entries, with no relocated work RAM call required on these paths. The check in XSharp.Tests named WallImpactWaitsForRecoveryAndUsesTwoIndependentDecisionRolls describes the wait and two-call branch. The native high-health branch takes one call for a volley candidate and two for a direct charge. A blocked volley never consumes the second call.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Tunnel Rhino direct page | +$01 | 1 | Lifecycle code. Retirement writes four before publishing the byte to $1F54. | `3F:E7CA`, `3F:E7D8`, `3F:E7DA` |
| Tunnel Rhino direct page | +$02 | 1 | Even byte displacement into the seven-word action table. Zero is charge, two rush, four staggered fire, six spread fire, eight timed reaction, ten rush reaction and twelve recovery. | `3F:E79B`, `3F:EB96`, `3F:EBBD`, `3F:EBC4`, `3F:EBD3`, `3F:EBDC`, `3F:E80E`, `3F:E814`, `3F:E7DF` |
| Tunnel Rhino direct page | +$03 | 1 | Action-specific substate. Rush indexes five words by even byte offsets. Recovery uses zero for the unarmed wait and one for the armed countdown. | `3F:E926`, `3F:E953`, `3F:E9D0`, `3F:EB98`, `3F:EABE`, `3F:EACE`, `3F:E7E4` |
| Tunnel Rhino direct page | +$0F | 1 | Animation marker. Rush completion requires bit 7 and carry clear from the palette helper. | `3F:E9E2`, `3F:E9E4` |
| Tunnel Rhino direct page | +$26 | 1 | Contact damage. Rush setup writes five. Rush completion, reaction recovery and the ordinary recovery countdown restore three. | `3F:E959`, `3F:E9E8`, `3F:EAB2`, `3F:EADF` |
| Tunnel Rhino direct page | +$27 | 1 | Health byte. The decision tests only bits 0 through 6 while the post-action zero test uses the whole byte. | `3F:E7B2`, `3F:EBA1`, `3F:EBA3` |
| Tunnel Rhino direct page | +$28 | 1 | Receiver code. Rush sets $0D, normal restoration sets $18, and the common reaction writes one. Rush transitions also update $1F57. | `3F:E95D`, `3F:E9EC`, `3F:EAB6`, `3F:E830` |
| Tunnel Rhino direct page | +$36 | 1 | Local wall restraint request. Admission sets this byte before the player service runs. Clearing the flag allows the post-action player-state check on the same update. | `3F:E7A0`, `3F:E9C6`, `3F:E9CC`, `3F:EADB`, `3F:EB66`, `3F:EB71`, `3F:EB81` |
| Tunnel Rhino direct page | +$37 | 1 | Reaction counter written with 60 on the ordinary flash path and 90 when the timed reaction ends. | `3F:E82C`, `3F:EAA4` |
| Tunnel Rhino direct page | +$39 | 1 | Shared byte timer. The player gate writes 30 on arming and decrements starting on the next update. Hit recovery uses the same byte independently. | `3F:E804`, `3F:EA9A`, `3F:EAA0`, `3F:EAD2`, `3F:EAD5`, `3F:E9BE` |
| Tunnel Rhino direct page | +$3B | 1 | Latch consulted at low health. Rush setup stores two. An odd second roll stores one. Either nonzero value takes the reservation path if health is below twelve. | `3F:E955`, `3F:EBBB`, `3F:EBC2`, `3F:EBCD`, `3F:EBD6` |
| Tunnel Rhino direct page | +$3D | 1 | Outstanding drill reservations. A single read in the decision can suppress a new staggered volley. None of these recovery or decision handlers decrement it. | `3F:EBC9`, `3F:EBCB` |
| Player record at $09D8 | +$02 | 1 | Action byte at $09DA. State $74 delays recovery arming, $12 permits the restraint request, and $1E enables the fallback release. | `3F:EAC2`, `3F:EB78`, `3F:EB88`, `3F:E7B6` |
| Player record at $09D8 | +$2B | 1 | Byte at $0A03. Bit 2 permits an early release request while the boss owns the restraint. | `3F:EB6A`, `3F:EB6D` |
| Player record at $09D8 | +$6B | 1 | Byte at $0A43. A nonzero value delays arming and also suppresses the later contact call. It is not retested in the countdown itself. | `3F:EAC9`, `3F:E7BD` |
| Low WRAM | +$1F54 | 3 | Three adjacent single-byte mirrors for body phase, action and substate. They are written after reaction handling. | `3F:E7DA`, `3F:E7DF`, `3F:E7E4` |
| Low WRAM | +$1F57 | 1 | Receiver mirror written by rush setup and by the two receiver restoration paths. | `3F:E95F`, `3F:E9EE`, `3F:EAB8` |
| Low WRAM | +$1F2F | 1 | Current weapon identifier. Four exact byte values select the special hit reaction. | `3F:E838`, `3F:E83B`, `3F:E83F`, `3F:E843`, `3F:E847` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `3F:E7A5` | `88 EB` | `3F` | `3F:EB88` | `3F:E7A4` | Only a clear local restraint flag reaches this player-state fallback. |
| `3F:E7B0` | `EF E7` | `3F` | `3F:E7EF` | `3F:E7AF` | After action dispatch, the reaction helper can change the pending action without undoing an earlier decision draw. |
| `3F:E84F` | `5D E8` | `3F` | `3F:E85D` | `3F:E79D` | Offset $00 in the program-bank word table selects charge. |
| `3F:E851` | `26 E9` | `3F` | `3F:E926` | `3F:E79D` | Offset $02 in the program-bank word table selects rush. |
| `3F:E853` | `F4 E9` | `3F` | `3F:E9F4` | `3F:E79D` | Offset $04 in the program-bank word table selects staggered fire. |
| `3F:E855` | `62 EA` | `3F` | `3F:EA62` | `3F:E79D` | Offset $06 in the program-bank word table selects spread fire. |
| `3F:E857` | `9A EA` | `3F` | `3F:EA9A` | `3F:E79D` | Offset $08 in the program-bank word table selects a timed hit reaction. |
| `3F:E859` | `AA EA` | `3F` | `3F:EAAA` | `3F:E79D` | Offset $0A in the program-bank word table selects the rush hit reaction. |
| `3F:E85B` | `BE EA` | `3F` | `3F:EABE` | `3F:E79D` | Offset $0C in the program-bank word table selects the two-stage recovery gate. |
| `3F:E905` | `94 EB` | `3F` | `3F:EB94` | `3F:E904` | Braking with outstanding reservations jumps directly to recovery. |
| `3F:E921` | `94 EB` | `3F` | `3F:EB94` | `3F:E920` | The wall timer expiry path shares the same recovery entry. |
| `3F:E92B` | `35 E9` | `3F` | `3F:E935` | `3F:E928` | Offset $00 in the program-bank word table selects rush setup. |
| `3F:E92D` | `69 E9` | `3F` | `3F:E969` | `3F:E928` | Offset $02 in the program-bank word table selects the windup. |
| `3F:E92F` | `7C E9` | `3F` | `3F:E97C` | `3F:E928` | Offset $04 in the program-bank word table selects rush travel. |
| `3F:E931` | `BA E9` | `3F` | `3F:E9BA` | `3F:E928` | Offset $06 in the program-bank word table selects the rush wall hold. |
| `3F:E933` | `DC E9` | `3F` | `3F:E9DC` | `3F:E928` | Offset $08 in the program-bank word table selects the palette and marker wait. |
| `3F:E9DA` | `66 EB` | `3F` | `3F:EB66` | `3F:E9D9` | Tail-jump into the shared wall restraint routine. |
| `3F:E9DD` | `FC F7 13` | encoded | `13:F7FC` | `3F:E9DC` | Rush recovery inspects carry from the palette restoration helper. |
| `3F:E9F2` | `94 EB` | `3F` | `3F:EB94` | `3F:E9F1` | The fourth recovery caller is the completed rush. |
| `3F:EA97` | `94 EB` | `3F` | `3F:EB94` | `3F:EA96` | The spread action branches here on its final animation marker. |
| `3F:EAA7` | `A1 EB` | `3F` | `3F:EBA1` | `3F:EAA6` | The timer reaction bypasses the player recovery gate. |
| `3F:EAAB` | `FC F7 13` | encoded | `13:F7FC` | `3F:EAAA` | The interrupted rush tests the same carry result without waiting for the end marker. |
| `3F:EABC` | `A1 EB` | `3F` | `3F:EBA1` | `3F:EABB` | The palette reaction bypasses the player recovery gate. |
| `3F:EAE2` | `A1 EB` | `3F` | `3F:EBA1` | `3F:EAE1` | The armed recovery path enters the decision on the thirtieth decrement. |
| `3F:EB74` | `EF D1 04` | encoded | `04:D1EF` | `3F:EB73` | Call the shared player release service when the player bit permits it. |
| `3F:EB84` | `CA D1 04` | encoded | `04:D1CA` | `3F:EB83` | Call the shared player restraint service after setting the boss request flag. |
| `3F:EB90` | `EF D1 04` | encoded | `04:D1EF` | `3F:EB8F` | The fallback caller checks player action $1E before invoking the release service. |
| `3F:EB9D` | `67 B9 04` | encoded | `04:B967` | `3F:EB9C` | Recovery selects an animation through the bank-$04 helper. |
| `3F:EBAA` | `35 BE 04` | encoded | `04:BE35` | `3F:EBA9` | First random byte. The decision tests only its two low bits. |
| `3F:EBB2` | `35 BE 04` | encoded | `04:BE35` | `3F:EBB1` | Second generator call. Only bit zero controls the written charge latch. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 3F:E793

Dispatch the active action before checking reactions and player contact.

```asm
; Source    M   X   Instruction       Interpretation
3F:E793   8   8   JSL $04D8D5       ; Run the shared setup call.
3F:E797   8   8   JSL $02DF64       ; Process the shared receiver and flash helper.
3F:E79B   8   8   LDX $02           ; Load the body action byte, not the nested state.
3F:E79D   8   8   JSR ($E84F,X)     ; Each even index selects a program-bank word. The handler returns here after all local tail jumps.
3F:E7A0   8   8   LDA $36
3F:E7A2   8   8   BNE $3F:E7A7      ; Skip the fallback release only while the local restraint flag is set.
3F:E7A4   8   8   JSR $EB88         ; Check player state independently when the body has no local restraint.
3F:E7A7   8   8   JSL $04CB74       ; Test the post-action result before the health and player gates.
3F:E7AB   8   8   BMI $3F:E7C8      ; Negative goes to the retirement transition.
3F:E7AD   8   8   BEQ $3F:E7B2      ; Zero skips reaction selection.
3F:E7AF   8   8   JSR $E7EF         ; A reaction here may replace the action selected earlier in this same update.
3F:E7B2   8   8   LDA $27
3F:E7B4   8   8   BEQ $3F:E7C8      ; Raw zero health enters retirement.
3F:E7B6   8   8   LDA $09DA
3F:E7B9   8   8   CMP #$74
3F:E7BB   8   8   BEQ $3F:E7D8      ; Player state $74 suppresses the following contact call.
3F:E7BD   8   8   LDA $0A43
3F:E7C0   8   8   BNE $3F:E7D8      ; The second player flag suppresses that call as well.
3F:E7C2   8   8   JSL $04CB31       ; Run the contact helper only when both player gates pass.
3F:E7C6   8   8   BRA $3F:E7D8      ; Join the final state publication.
```

### 3F:E7C8

Publish lifecycle, action and substate after all transitions.

```asm
; Source    M   X   Instruction       Interpretation
3F:E7C8   8   8   LDA #$04
3F:E7CA   8   8   STA $01           ; Retirement uses lifecycle phase four.
3F:E7CC   8   8   STZ $02           ; Reset the action.
3F:E7CE   8   8   STZ $03           ; Reset the substate.
3F:E7D0   8   8   STZ $3A           ; Clear the ordinal, a separate byte from the reservation count.
3F:E7D2   8   8   LDA #$0A
3F:E7D4   8   8   JSL $04B967       ; Select animation ten.
3F:E7D8   8   8   LDA $01           ; Normal updates join retirement here for state publication.
3F:E7DA   8   8   STA $1F54         ; Mirror the lifecycle at $1F54.
3F:E7DD   8   8   LDA $02
3F:E7DF   8   8   STA $1F55         ; Publish the resulting action at $1F55.
3F:E7E2   8   8   LDA $03
3F:E7E4   8   8   STA $1F56         ; Publish its substate at $1F56.
3F:E7E7   8   8   JSL $02D636       ; Run the common object update.
3F:E7EB   8   8   JML $04B94A       ; Tail-call the animation update.
```

### 3F:E7EF

Use the returned flags to distinguish reaction paths.

```asm
; Source    M   X   Instruction       Interpretation
3F:E7EF   8   8   ORA #$00          ; OR with zero recomputes N and Z from A without changing V.
3F:E7F1   8   8   BVS $3F:E7F5      ; Overflow selects the restricted reaction check.
3F:E7F3   8   8   BNE $3F:E7FB      ; With overflow clear, nonzero A also permits the ordinary response.
3F:E7F5   8   8   JSR $E838         ; Check the reported weapon ID.
3F:E7F8   8   8   BCS $3F:E802      ; Only a carry-set match selects the special reaction here.
3F:E7FA   8   8   RTS
```

### 3F:E7FB

Check the weapon on the ordinary response path.

```asm
; Source    M   X   Instruction       Interpretation
3F:E7FB   8   8   JSR $E838         ; Use the same weapon classifier.
3F:E7FE   8   8   BCS $3F:E802      ; A match selects the action-specific reaction.
3F:E800   8   8   BRA $3F:E824      ; Otherwise use the standard flash and receiver update.
```

### 3F:E802

Choose timed or palette recovery from the current action.

```asm
; Source    M   X   Instruction       Interpretation
3F:E802   8   8   LDA #$1E
3F:E804   8   8   STA $39           ; Prime the shared timer to 30 before either branch.
3F:E806   8   8   LDA $02
3F:E808   8   8   CMP #$02
3F:E80A   8   8   BEQ $3F:E812      ; Action two is the rush. Its interruption uses a separate handler.
3F:E80C   8   8   LDA #$08
3F:E80E   8   8   STA $02           ; Other actions switch to timed reaction offset eight.
3F:E810   8   8   BRA $3F:E81E      ; Skip the rush-specific return.
```

### 3F:E812

Mark the interrupted rush.

```asm
; Source    M   X   Instruction       Interpretation
3F:E812   8   8   LDA #$0A
3F:E814   8   8   STA $02           ; Action $0A selects palette restoration, without the normal player recovery gate.
3F:E816   8   8   LDA #$0A
3F:E818   8   8   JSL $04B967       ; Request animation ten.
3F:E81C   8   8   SEC               ; Return carry set, skipping the common flash path.
3F:E81D   8   8   RTS
```

### 3F:E81E

Install the ordinary reaction parameters.

```asm
; Source    M   X   Instruction       Interpretation
3F:E81E   8   8   LDA #$0A
3F:E820   8   8   JSL $04B967       ; Timed reactions select animation ten before joining the common response.
3F:E824   8   8   LDA #$21
3F:E826   8   8   JSL $018000       ; Issue the shared CPU request before writing the reaction bytes.
3F:E82A   8   8   LDA #$3C
3F:E82C   8   8   STA $37           ; Install the 60-count reaction byte.
3F:E82E   8   8   LDA #$01
3F:E830   8   8   STA $28           ; Select receiver one temporarily.
3F:E832   8   8   LDA #$0E
3F:E834   8   8   TRB $11           ; Clear bits 1 through 3 of the body flags.
3F:E836   8   8   SEC               ; Report carry set.
3F:E837   8   8   RTS
```

### 3F:E838

Classify weapon IDs by equality.

```asm
; Source    M   X   Instruction       Interpretation
3F:E838   8   8   LDA $1F2F         ; Read the weapon byte from $1F2F.
3F:E83B   8   8   CMP #$07
3F:E83D   8   8   BEQ $3F:E84D      ; ID $07 reports a match.
3F:E83F   8   8   CMP #$10
3F:E841   8   8   BEQ $3F:E84D      ; ID $10 reports a match.
3F:E843   8   8   CMP #$18
3F:E845   8   8   BEQ $3F:E84D      ; ID $18 reports a match.
3F:E847   8   8   CMP #$21
3F:E849   8   8   BEQ $3F:E84D      ; ID $21 reports a match.
3F:E84B   8   8   CLC               ; All other IDs clear carry.
3F:E84C   8   8   RTS
```

### 3F:E84D

Return a weapon match.

```asm
; Source    M   X   Instruction       Interpretation
3F:E84D   8   8   SEC               ; Set carry without modifying the action.
3F:E84E   8   8   RTS
```

### 3F:E904

Enter recovery after braking with drills outstanding.

```asm
; Source    M   X   Instruction       Interpretation
3F:E904   8   8   JMP $EB94         ; The preceding nonzero +$3D path has cleared the timer. Tail-jump to the recovery initializer.
```

### 3F:E920

Enter recovery after the ordinary wall hold.

```asm
; Source    M   X   Instruction       Interpretation
3F:E920   8   8   JMP $EB94         ; The expired wall hold reaches the same initializer regardless of the drill count.
```

### 3F:E926

Select one of the five rush substates.

```asm
; Source    M   X   Instruction       Interpretation
3F:E926   8   8   LDX $03           ; Load the raw even substate offset.
3F:E928   8   8   JMP ($E92B,X)     ; Indirect jump via a program-bank word table. No index scaling occurs here.
```

### 3F:E935

Initialize the low-health rush.

```asm
; Source    M   X   Instruction       Interpretation
3F:E935   8   8   JSL $13F7D6       ; Request a palette step.
3F:E939   8   8   JSL $02E13F       ; Resolve facing.
3F:E93D   8   8   LDA $11
3F:E93F   8   8   BIT #$40
3F:E941   8   8   BEQ $3F:E947      ; Facing clear uses the negative speed.
3F:E943   8   8   LDA #$05
3F:E945   8   8   BRA $3F:E949      ; Carry +5 to the shared speed store.
```

### 3F:E947

Set the rush flags that affect the next decision.

```asm
; Source    M   X   Instruction       Interpretation
3F:E947   8   8   LDA #$FB          ; Use $FB for the signed integer component -5.
3F:E949   8   8   STA $1B           ; Install the chosen whole-pixel X speed.
3F:E94B   8   8   STZ $1A           ; Clear the fractional speed.
3F:E94D   8   8   LDA #$1E
3F:E94F   8   8   STA $39           ; Write 30 to the shared action timer.
3F:E951   8   8   LDA #$02
3F:E953   8   8   STA $03           ; Select the windup substate.
3F:E955   8   8   STA $3B           ; The same value two persists as a nonzero decision latch.
3F:E957   8   8   LDA #$05
3F:E959   8   8   STA $26           ; Raise body contact damage to five.
3F:E95B   8   8   LDA #$0D
3F:E95D   8   8   STA $28           ; Use receiver $0D.
3F:E95F   8   8   STA $1F57         ; Mirror the receiver in the global byte.
3F:E962   8   8   LDA #$01
3F:E964   8   8   JSL $04B967       ; Select animation one.
3F:E968   8   8   RTS
```

### 3F:E9BA

Run the timed rush wall hold.

```asm
; Source    M   X   Instruction       Interpretation
3F:E9BA   8   8   JSL $13F7D6       ; Continue palette processing.
3F:E9BE   8   8   DEC $39           ; Decrement before testing expiry.
3F:E9C0   8   8   BNE $3F:E9D9      ; The nonzero path services the wall interaction.
3F:E9C2   8   8   LDA $36
3F:E9C4   8   8   BEQ $3F:E9CC      ; With no pending player restraint skip the release call.
3F:E9C6   8   8   STZ $36           ; Clear the ownership flag before the conditional release.
3F:E9C8   8   8   JSL $04D1EF       ; The release helper has its own player-state test.
3F:E9CC   8   8   STZ $36           ; Both expiry paths leave the restraint flag zero.
3F:E9CE   8   8   LDA #$08
3F:E9D0   8   8   STA $03           ; Select rush substate eight.
3F:E9D2   8   8   LDA #$04
3F:E9D4   8   8   JSL $04B967       ; Start animation four.
3F:E9D8   8   8   RTS
```

### 3F:E9D9

Service a pending wall interaction.

```asm
; Source    M   X   Instruction       Interpretation
3F:E9D9   8   8   JMP $EB66         ; This path is shared by the wall delay and both final rush waits.
```

### 3F:E9DC

Require palette completion and the animation end marker.

```asm
; Source    M   X   Instruction       Interpretation
3F:E9DC   8   8   JSL $13F7FC       ; Test the palette recovery status in carry.
3F:E9E0   8   8   BCS $3F:E9D9      ; Carry set keeps the wall interaction active.
3F:E9E2   8   8   LDA $0F
3F:E9E4   8   8   BPL $3F:E9D9      ; Even with carry clear, wait for bit 7 of the marker.
3F:E9E6   8   8   LDA #$03
3F:E9E8   8   8   STA $26           ; Restore ordinary contact damage three.
3F:E9EA   8   8   LDA #$18
3F:E9EC   8   8   STA $28           ; Restore receiver $18.
3F:E9EE   8   8   STA $1F57         ; Update the mirrored receiver too.
3F:E9F1   8   8   JMP $EB94         ; Start the recovery gate without clearing the rush latch.
```

### 3F:EA96

Enter recovery after the spread end marker.

```asm
; Source    M   X   Instruction       Interpretation
3F:EA96   8   8   JMP $EB94         ; Leave reservations intact when the animation ends.
```

### 3F:EA9A

Finish the timed reaction without entering the player recovery gate.

```asm
; Source    M   X   Instruction       Interpretation
3F:EA9A   8   8   DEC $39           ; Decrement the current timer.
3F:EA9C   8   8   BNE $3F:EAA9      ; A nonzero remainder returns immediately.
3F:EA9E   8   8   LDA #$1E
3F:EAA0   8   8   STA $39           ; Write 30 on expiry.
3F:EAA2   8   8   LDA #$5A
3F:EAA4   8   8   STA $37           ; Write 90 into the separate reaction byte.
3F:EAA6   8   8   JMP $EBA1         ; Select the next action immediately.
```

### 3F:EAA9

Return while a reaction is pending.

```asm
; Source    M   X   Instruction       Interpretation
3F:EAA9   8   8   RTS               ; Shared by an unfinished delay and the palette wait.
```

### 3F:EAAA

Finish the palette reaction.

```asm
; Source    M   X   Instruction       Interpretation
3F:EAAA   8   8   JSL $13F7FC       ; Poll the same palette routine as rush completion.
3F:EAAE   8   8   BCS $3F:EAA9      ; Wait while carry is set.
3F:EAB0   8   8   LDA #$03
3F:EAB2   8   8   STA $26           ; Restore ordinary damage.
3F:EAB4   8   8   LDA #$18
3F:EAB6   8   8   STA $28           ; Restore the receiver.
3F:EAB8   8   8   STA $1F57         ; Restore its global mirror.
3F:EABB   8   8   JMP $EBA1         ; Go straight to the decision without an animation marker or player wait.
```

### 3F:EABE

Check the player only while recovery is unarmed.

```asm
; Source    M   X   Instruction       Interpretation
3F:EABE   8   8   LDA $03
3F:EAC0   8   8   BNE $3F:EAD5      ; Any nonzero substate uses the countdown and skips both player checks.
3F:EAC2   8   8   LDA $09DA
3F:EAC5   8   8   CMP #$74          ; Compare the player action with $74.
3F:EAC7   8   8   BEQ $3F:EAD4      ; Equality postpones arming the timer.
3F:EAC9   8   8   LDA $0A43
3F:EACC   8   8   BNE $3F:EAD4      ; A nonzero second condition also keeps the substate at zero.
3F:EACE   8   8   INC $03           ; Increment to one. This local phase is a boolean, not a word-table displacement.
3F:EAD0   8   8   LDA #$1E
3F:EAD2   8   8   STA $39           ; Arm 30 ticks. No decrement occurs on this update.
3F:EAD4   8   8   RTS
```

### 3F:EAD5

Count down regardless of later changes to the player conditions.

```asm
; Source    M   X   Instruction       Interpretation
3F:EAD5   8   8   DEC $39           ; The first decrement is one update after arming.
3F:EAD7   8   8   BNE $3F:EAD4      ; Return unless the count has just reached zero.
3F:EAD9   8   8   LDA #$00
3F:EADB   8   8   STA $36           ; Drop the local restraint flag.
3F:EADD   8   8   LDA #$03
3F:EADF   8   8   STA $26           ; Set ordinary contact damage.
3F:EAE1   8   8   JMP $EBA1         ; Select the next action on the final decrement.
```

### 3F:EB66

Check the player while the body owns a wall restraint.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB66   8   8   LDA $36
3F:EB68   8   8   BEQ $3F:EB78      ; A clear flag uses the admission test.
3F:EB6A   8   8   LDA $0A03
3F:EB6D   8   8   BIT #$04
3F:EB6F   8   8   BEQ $3F:EB87      ; Without bit 2 of the player flag, retain the restraint.
3F:EB71   8   8   STZ $36           ; Clear local ownership before the shared release call.
3F:EB73   8   8   JSL $04D1EF       ; The helper may still reject release based on player state.
3F:EB77   8   8   RTS
```

### 3F:EB78

Try to start a wall restraint.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB78   8   8   LDA $09DA
3F:EB7B   8   8   CMP #$12
3F:EB7D   8   8   BNE $3F:EB87      ; Only player action $12 can acquire this flag.
3F:EB7F   8   8   LDA #$01
3F:EB81   8   8   STA $36           ; Mark local ownership before the player helper has tested its own conditions.
3F:EB83   8   8   JSL $04D1CA       ; Request the wall transition.
3F:EB87   8   8   RTS
```

### 3F:EB88

Attempt release after the local ownership flag has cleared.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB88   8   8   LDA $09DA
3F:EB8B   8   8   CMP #$1E
3F:EB8D   8   8   BNE $3F:EB93      ; Only player state $1E can reach this call.
3F:EB8F   8   8   JSL $04D1EF       ; Invoke the same release service as the wall and rush timers.
3F:EB93   8   8   RTS
```

### 3F:EB94

Initialize action $0C without changing the drill count.

```asm
; Source    M   X   Instruction       Interpretation
3F:EB94   8   8   LDA #$0C
3F:EB96   8   8   STA $02           ; Store the raw action displacement for $3F:EABE.
3F:EB98   8   8   STZ $03           ; Reset the boolean recovery substate.
3F:EB9A   8   8   LDA #$00
3F:EB9C   8   8   JSL $04B967       ; Select animation zero, then return. No random draw or decrement occurs here.
3F:EBA0   8   8   RTS
```

### 3F:EBA1

Decide by masked health and up to two separate draws.

```asm
; Source    M   X   Instruction       Interpretation
3F:EBA1   8   8   LDA $27
3F:EBA3   8   8   AND #$7F          ; Ignore the high health bit.
3F:EBA5   8   8   CMP #$0C
3F:EBA7   8   8   BMI $3F:EBD6      ; BMI is equivalent to health below 12 for the masked range 0..127. Skip both draws in this case.
3F:EBA9   8   8   JSL $04BE35       ; Fetch the first byte at health 12 or higher.
3F:EBAD   8   8   AND #$03
3F:EBAF   8   8   BEQ $3F:EBC9      ; Low two bits zero take the reservation test without a second draw.
3F:EBB1   8   8   JSL $04BE35       ; Otherwise advance the generator again. Do not reuse the first result.
3F:EBB5   8   8   AND #$01
3F:EBB7   8   8   BEQ $3F:EBC2      ; A clear low bit selects the zero-latch charge.
3F:EBB9   8   8   LDA #$01
3F:EBBB   8   8   STA $3B           ; An odd second result writes latch one.
3F:EBBD   8   8   STZ $02           ; Select action zero, the charge.
3F:EBBF   8   8   STZ $03           ; Reset its substate.
3F:EBC1   8   8   RTS
```

### 3F:EBC2

Select the zero-latch charge.

```asm
; Source    M   X   Instruction       Interpretation
3F:EBC2   8   8   STZ $3B           ; Clear the latch on either an even second draw or a blocked volley.
3F:EBC4   8   8   STZ $02           ; Select the charge action.
3F:EBC6   8   8   STZ $03           ; Reset the charge substate.
3F:EBC8   8   8   RTS
```

### 3F:EBC9

Read the reservation count only for a candidate volley.

```asm
; Source    M   X   Instruction       Interpretation
3F:EBC9   8   8   LDA $3D           ; Read the outstanding count without decrementing it.
3F:EBCB   8   8   BNE $3F:EBC2      ; Any nonzero count redirects to the zero-latch charge.
3F:EBCD   8   8   STZ $3B           ; Clear the latch on successful volley selection.
3F:EBCF   8   8   STZ $03           ; Reset the substate.
3F:EBD1   8   8   LDA #$04
3F:EBD3   8   8   STA $02           ; Action offset four selects staggered drills, not spread.
3F:EBD5   8   8   RTS
```

### 3F:EBD6

At low health use the existing latch instead of drawing.

```asm
; Source    M   X   Instruction       Interpretation
3F:EBD6   8   8   LDA $3B
3F:EBD8   8   8   BNE $3F:EBC9      ; A nonzero latch shares the same reservation test as the ordinary volley path.
3F:EBDA   8   8   LDA #$02
3F:EBDC   8   8   STA $02           ; A zero latch selects the rush action even with drills outstanding.
3F:EBDE   8   8   STZ $03           ; Reset the rush substate.
3F:EBE0   8   8   RTS
```

## Sources

- `docs/bosses/review/X3-TunnelRhino.md`
- `docs/bosses/review/tunnel-rhino/Drills.md`
- `XSharp.Bosses.X3/Controllers/TunnelRhinoControl.cs`
- `XSharp.Tests/X3TunnelRhinoControlTests.cs`
- `docs/parity/native-code/x3/x3-tunnel-rhino.md`
- `docs/parity/native-code/x3/x3-boss-door.md`
- `docs/parity/native-code/x3/x3-blast-hornet.md`
- `XSharp.Bosses.X3/TunnelRhino.cs`

## Open questions

- The original rush end branches to $3F:EB66 on palette carry set or on a clear marker bit 7. TunnelRhinoControl.Fight breaks in the waiting Phase.RushEnd case. The subsequent fallback can request release for player state $1E but does not acquire a new hold for state $12. The adapter in TunnelRhino.cs supplies $12 for eligible wall slides. Compare a newly initiated wall slide during a prolonged rush end, then grounding before both completion tests pass. Live reachability remains unverified.
- TunnelRhino.cs builds PlayerState from encounter hold ($1E), eligible wall sliding ($12), or zero. This adapter does not produce $74 even though TunnelRhinoControl accepts it and the focused test supplies it explicitly. PlayerBusy is populated from IsCaptured. The relationship between native $74, $0A43 and host capture states needs independent verification.
- The controller uses a boolean brake for the native +$3B values one and two. The decisions reviewed here branch on zero versus nonzero. This establishes no requirement that the stored raw bytes be identical.
- The post-action result and shared palette, player and random services are interpreted at their call boundaries. Prior reviews cover the player and random helpers. Static review only. No test cases were run or emulator timing measured.
