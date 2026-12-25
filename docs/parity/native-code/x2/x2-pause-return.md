# X2 — Pause close dispatch and the two mapped input samples

On the X2 USA revision the ordinary pause close passes through two different state variables. The Start edge selects pause phase $04. Its handler publishes bit 7 of $1F37 and clears the menu substate bytes. On a later eligible stage update $00:98F3 remaps the pad BEFORE testing $1F37, so a button held by that sample can already be previous input by the next playable update. The resumed brightness loop yields via the scheduler without calling the mapper. A button pressed during that interval and still held at the next sample can thus produce a new edge. The stage-$02 loop restores the saved low nibble, while the other loop targets $0F. This explains the adjacent B-held-42 and B-held-43 capture outcomes without requiring a universal button queue or fixed delay. XSharp should keep raw pad updates distinct from advancing mapped input history.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Stage direct page $0000 | +$D2 | 1 | Even byte offset into the stage handler table. The captured state uses $04, while valid Exit selects $0A. | `00:9785`, `00:994F` |
| Low WRAM | $1F24 | 1 | A nonzero value skips the input remap before pause routing. Opening the menu clears this gate. | `00:98EE`, `00:9F6F` |
| Low WRAM | $1F37 | 1 | Zero means ordinary play, positive values route to the menu. Bit 7 selects a pending transition, then bit 0 distinguishes Exit. On the ordinary restore branch bit 6 requests an extra call. | `00:98F6`, `00:9F6C`, `00:C396`, `00:995F`, `00:996A` |
| Pause direct page $1ED8 | +$01 | 1 | Menu phase byte offset. $02 handles active input and $04 selects closing. The close handler resets this byte to zero. | `00:C0B8`, `00:C1B1`, `00:C399` |
| Pause direct page $1ED8 | +$02 | 1 | Section selector. Value $04 requires an Exit eligibility check before closing. | `00:C191`, `00:C39B` |
| Pause direct page $1ED8 | +$03 | 1 | Nested phase byte cleared along with the outer menu fields. | `00:C39D` |
| Pause direct page $1ED8 | +$27 | 1 | A successful Exit request increments the marker. Zero selects ordinary close, and the marker is later combined with $80. | `00:C19C`, `00:C339`, `00:C392` |
| Pause direct page $1ED8 | +$34 | 1 | A nonzero value bypasses the Start test and routes to the local section handler. | `00:C186` |
| Low WRAM | $1FAD | 1 | Stage selector. Value $02 uses a saved target brightness at menu entry and on resume. | `00:9F57`, `00:9972` |
| Low WRAM | $1F5B | 1 | Target brightness captured as $B4 AND $0F. Used by the stage-$02 resume loop. | `00:9F62`, `00:A235`, `00:A240`, `00:A245` |
| System direct page $0000 | +$B4 | 1 | Brightness shadow. The rise loops clear bit 7 from the candidate, clamp the step and yield after every store. | `00:9F5E`, `00:A233`, `00:A248`, `00:85FF`, `00:8610` |
| System direct page $0000 | +$A8 | 2 | Current raw pad sample read as two bytes by the mapper. Directions come from the low nibble of $A9. | `00:E538`, `00:E540`, `00:E546`, `00:E550` |
| Player direct page $09D8 | +$36 | 2 | Mapped current word $0A0E. Its high byte starts with the direction nibble before button mapping. | `00:E530`, `00:E554`, `00:E562` |
| Player direct page $09D8 | +$38 | 2 | Mapped previous word $0A10. This records a mapper invocation boundary, which can span multiple video frames. | `00:E533`, `00:E55C` |
| Player direct page $09D8 | +$3A | 2 | Rising edges $0A12 = current AND NOT previous. Start is bit $1000, tested as $10 in $0A13. | `00:E565`, `00:9F50`, `00:C18A` |
| System direct page $0000 | +$A0 | 1 | Current task slot offset. Slots advance in $10-byte steps. | `00:8175`, `00:8148` |
| System direct page $0000 | +$30,X | 2 | For status $02 the low byte is a suspended task and the high byte counts scheduler visits before resuming. | `00:8177`, `00:810A`, `00:8114`, `00:814C` |
| System direct page $0000 | +$34,X | 2 | Suspended stack pointer in the same task slot. TSC precedes the save and TCS restores the stack. | `00:817A`, `00:8150` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:978E` | `D6 98` | `00` | `00:98D6` | `00:9787` | Stage dispatcher table $978A + $04. The eight local words before $979A are indexed by even byte offsets, with no bounds check here. |
| `00:98F4` | `2E E5` | `00` | `00:E52E` | `00:98F3` | Direct call that refreshes mapped history before testing the pause marker. |
| `00:9906` | `3E 9F` | `00` | `00:9F3E` | `00:9905` | Normal update call to the eligibility and menu-entry routine. |
| `00:9984` | `B0 C0` | `00` | `00:C0B0` | `00:9983` | Tail jump to menu processing for nonzero positive status. |
| `00:C0C4` | `83 C1` | `00` | `00:C183` | `00:C0BA` | Phase table $C0C2 + $02. Second of three program-bank words before $C0C8, indexed by byte offset without a local guard. |
| `00:C0C6` | `31 C3` | `00` | `00:C331` | `00:C0BA` | Phase table $C0C2 + $04. The final word points to the close handler. |
| `00:C198` | `22 C6` | `00` | `00:C622` | `00:C197` | Direct call for the extra eligibility test in the Exit section. |
| `00:C352` | `1F 86` | `00` | `00:861F` | `00:C351` | Direct call used by the zero-marker fade-down route. |
| `00:995D` | `BC 9F` | `00` | `00:9FBC` | `00:995C` | Direct call to reload the backed-up ranges before resuming. |
| `00:997E` | `FD 85` | `00` | `00:85FD` | `00:997D` | Fixed brightness tail jump when the stage selector differs from $02. |
| `00:9981` | `31 A2` | `00` | `00:A231` | `00:9980` | Stage $02 tail jump to the saved-target loop. |
| `00:A24B` | `5F 81` | `00` | `00:815F` | `00:A24A` | Direct call to the fixed one-count suspension entry after the brightness write. |
| `00:8614` | `6B 81` | `00` | `00:816B` | `00:8613` | Direct call to the variable-count suspension entry with A supplied by TXA. |
| `00:E558` | `6B E5` | `00` | `00:E56B` | `00:E557` | Direct call that fills in the configured button bits before computing rising edges. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:9785

Select the stage update by byte offset. The captured $D2=$04 route uses byte-sized indices and DP zero.

```asm
; Source    M   X   Instruction       Interpretation
00:9785   8   8   LDX $D2           ; The sampled stage state is an even offset, not a word index.
00:9787   8   8   JMP ($978A,X)     ; Jump through the program-bank table. Offset $04 reaches $98D6.
```

### 00:98D6

Apply the optional stage update mask before sampling mapped input.

```asm
; Source    M   X   Instruction       Interpretation
00:98D6   8   8   LDA $1F32
00:98D9   8   8   BPL $00:98EE      ; When bit 7 is clear, go directly to the pad refresh gate.
00:98DB   8   8   INC $1F32         ; Increment the counter then set its high bit again.
00:98DE   8   8   LDA #$80
00:98E0   8   8   TSB $1F32
00:98E3   8   8   LDA $1F32
00:98E6   8   8   AND $1F33         ; A nonzero intersection with this mask ends this iteration before remapping.
00:98E9   8   8   BEQ $00:98EE
00:98EB   8   8   JMP $9947         ; The target at $9947 is an RTS.
```

### 00:98EE

Order the mapped pad update before pause routing. M8/X8 on the traced gameplay path.

```asm
; Source    M   X   Instruction       Interpretation
00:98EE   8   8   LDA $1F24
00:98F1   8   8   BNE $00:98F6      ; A nonzero $1F24 bypasses remapping but still tests pause status.
00:98F3   8   8   JSR $E52E         ; Advance current, previous and rising-edge words even when the next test routes to the menu or to restore.
00:98F6   8   8   LDA $1F37         ; Load pause status after sampling. Its sign reaches BPL at $9948 unchanged.
00:98F9   8   8   BNE $00:9948      ; For any nonzero status skip the ordinary gameplay calls below.
00:98FB   8   8   JSL $08CB42       ; First normal update call, skipped by the restore path.
00:98FF   8   8   JSR $CE73         ; Normal stage processing includes the player update path.
00:9902   8   8   JSR $DC50         ; Additional stage processing before the pause-entry check.
00:9905   8   8   JSR $9F3E         ; Check whether Start should open the menu.
```

### 00:9F50

Pause entry after the initial eligibility checks. Save the brightness target for stage $02.

```asm
; Source    M   X   Instruction       Interpretation
00:9F50   8   8   LDA $0A13         ; High byte of mapped rising edges.
00:9F53   8   8   AND #$10
00:9F55   8   8   BEQ $00:9F9C      ; Without the $1000 edge, return at $9F9C.
00:9F57   8   8   LDA $1FAD
00:9F5A   8   8   CMP #$02
00:9F5C   8   8   BNE $00:9F65      ; Other stages bypass the brightness snapshot.
00:9F5E   8   8   LDA $B4
00:9F60   8   8   AND #$0F
00:9F62   8   8   STA $1F5B         ; Save only bits 0 through 3 of $B4.
00:9F65   8   8   LDA #$F1
00:9F67   8   8   JSR $8507         ; Issue the entry command.
00:9F6A   8   8   LDA #$01
00:9F6C   8   8   STA $1F37         ; Value $01 selects the positive menu route at $9948.
00:9F6F   8   8   STZ $1F24         ; Clear the gate used by the stage pad mapper.
00:9F72   8   8   JSR $9F9D         ; Back up stage ranges later restored at $9FBC.
```

### 00:C0B0

Execute a menu phase in a temporary direct page, saving the caller flags.

```asm
; Source    M   X   Instruction       Interpretation
00:C0B0   8   8   PHP
00:C0B1   8   8   PHD
00:C0B2   8   8   SEP #$30          ; Force both operands and indices to eight bits.
00:C0B4   8   8   PEA $1ED8         ; Install DP=$1ED8 for the phase and its local state.
00:C0B7   8   8   PLD
00:C0B8   8   8   LDX $01           ; Read an even phase offset, normally $00, $02 or $04.
00:C0BA   8   8   JSR ($C0C2,X)     ; JSR through the word table. The close phase is entry +4.
00:C0BD   8   8   PLD               ; Restore the caller direct page.
00:C0BE   8   8   PLP               ; Recover the original flag widths before the tail jump.
```

### 00:C0BF

Continue shared processing after the phase returns. The JMP encoding is width independent.

```asm
; Source    M   X   Instruction       Interpretation
00:C0BF   8   8   JMP $D25A         ; Tail call $D25A with the original direct page restored.
```

### 00:C183

Active menu phase. Only a mapped Start edge outside the busy state reaches the close decision.

```asm
; Source    M   X   Instruction       Interpretation
00:C183   8   8   JSR $C4EC         ; Run menu maintenance before testing input.
00:C186   8   8   LDA $34
00:C188   8   8   BNE $00:C1B4      ; A nonzero local byte bypasses Start handling for this call.
00:C18A   8   8   LDA $0A13         ; Read the high byte of the mapped pressed word.
00:C18D   8   8   BIT #$10
00:C18F   8   8   BEQ $00:C1B4      ; Without bit $10, fall back to the selected menu section.
00:C191   8   8   LDA $02
00:C193   8   8   CMP #$04
00:C195   8   8   BNE $00:C1AF      ; Weapon and tank sections go directly to the close phase write.
00:C197   8   8   JSR $C622         ; The Exit section has an extra eligibility test.
00:C19A   8   8   BEQ $00:C1B3      ; Zero returns without setting phase $04.
00:C19C   8   8   INC $27           ; Increment the Exit marker used by the closing phase.
00:C19E   8   8   LDA #$1D
00:C1A0   8   8   JSL $008549       ; Issue the accepted Exit command.
00:C1A4   8   8   PHD
00:C1A5   8   8   PEA $0000
00:C1A8   8   8   PLD               ; Temporarily use DP zero for the delayed return.
00:C1A9   8   8   LDA #$3C
00:C1AB   8   8   JSR $816B         ; Yield with the supplied count on this Exit-only path.
00:C1AE   8   8   PLD               ; Reinstall the menu direct page.
00:C1AF   8   8   LDA #$04
00:C1B1   8   8   STA $01           ; Schedule phase $04. A later dispatch runs $C331.
00:C1B3   8   8   RTS
```

### 00:C331

Close phase first tests the prior Exit marker. Calls use the menu dispatcher byte widths.

```asm
; Source    M   X   Instruction       Interpretation
00:C331   8   8   LDY #$FF
00:C333   8   8   LDA #$FE
00:C335   8   8   JSL $0084FB       ; Submit the close command before choosing a fade route.
00:C339   8   8   LDA $27
00:C33B   8   8   BEQ $00:C348      ; The zero-marker branch is the ordinary close.
00:C33D   8   8   PHD
00:C33E   8   8   PEA $0000
00:C341   8   8   PLD               ; Set DP zero around the distinct Exit fade.
00:C342   8   8   JSR $8619         ; Exit uses the parameters established by $8619.
00:C345   8   8   PLD               ; Restore the menu direct page.
00:C346   8   8   BRA $00:C355      ; Rejoin the shared close sequence at $C355.
```

### 00:C348

Normal close temporarily selects DP zero.

```asm
; Source    M   X   Instruction       Interpretation
00:C348   8   8   PHD
00:C349   8   8   PEA $0000
00:C34C   8   8   PLD               ; Switch from menu locals to the system direct page.
00:C34D   8   8   LDX #$01          ; X supplies delay 1 and Y supplies decrement 2.
00:C34F   8   8   LDY #$02
00:C351   8   8   JSR $861F         ; Call the fade-down loop.
00:C354   8   8   PLD               ; Restore DP=$1ED8 for saved state reads.
```

### 00:C355

Restore saved words, publish close status and clear three phase bytes. REP/SEP bracket the word copies.

```asm
; Source    M   X   Instruction       Interpretation
00:C355   8   8   REP #$20
00:C357  16   8   LDA $05           ; Load the first locally saved word.
00:C359  16   8   STA $1E5D         ; Restore $1E5D and its $00B5 copy.
00:C35C  16   8   STA $00B5
00:C35F  16   8   LDA $08           ; Load the second local word.
00:C361  16   8   STA $1E60         ; Restore $1E60 and its $00B7 copy.
00:C364  16   8   STA $00B7
00:C367  16   8   LDA $1E9D
00:C36A  16   8   STA $00B9         ; Refresh the pair of copies at $00B9 and $00BB.
00:C36D  16   8   LDA $1EA0
00:C370  16   8   STA $00BB
00:C373  16   8   SEP #$20          ; Switch back to byte operations.
00:C375   8   8   LDA #$04
00:C377   8   8   STA $1F22         ; Set both $1F22 and $1F23 to 4 for the shared call.
00:C37A   8   8   STA $1F23
00:C37D   8   8   PHD
00:C37E   8   8   PEA $0000
00:C381   8   8   PLD
00:C382   8   8   JSR $D25A         ; Execute $D25A with DP zero.
00:C385   8   8   PLD               ; Return to the menu direct page.
00:C386   8   8   STZ $1F22         ; Clear the temporary flags at $1F22, $1F23 and $1F21.
00:C389   8   8   STZ $1F23
00:C38C   8   8   STZ $1F21
00:C38F   8   8   JSR $C46E         ; Call the menu restore helper before publishing the marker.
00:C392   8   8   LDA $27           ; Read the per-menu Exit marker.
00:C394   8   8   ORA #$80
00:C396   8   8   STA $1F37         ; Write $80 OR marker. Plain close yields $80 and Exit with marker one yields $81.
00:C399   8   8   STZ $01           ; Clear phase at $1ED9. The trace records the following PC, $C39B.
00:C39B   8   8   STZ $02           ; Clear section at $1EDA.
00:C39D   8   8   STZ $03           ; Clear nested state at $1EDB. These are menu fields, not player input history.
```

### 00:C39F

Finish the close handler after publishing its status.

```asm
; Source    M   X   Instruction       Interpretation
00:C39F   8   8   JSR $C6F9         ; Run the three follow-up helpers at $C6F9, $C7CA and $CB7E.
00:C3A2   8   8   JSR $C7CA
00:C3A5   8   8   JSR $CB7E
00:C3A8   8   8   LDA #$01
00:C3AA   8   8   TSB $00A1         ; Set bit zero without clearing other bits.
00:C3AD   8   8   PHB
00:C3AE   8   8   REP #$30          ; Use word-sized indices and accumulator for the copy.
00:C3B0  16  16   LDX #$C840
00:C3B3  16  16   LDY #$1818
00:C3B6  16  16   LDA #$00DF
00:C3B9  16  16   MVN $7F,$00       ; MVN source bank $7F to destination $00 copies $E0 bytes from $C840 to $1818. The two raw operand bytes encode destination first.
00:C3BC  16  16   SEP #$30          ; Return to byte widths.
00:C3BE   8   8   PLB               ; Restore DBR after MVN.
00:C3BF   8   8   RTS
```

### 00:9948

Separate menu updates from normal resume and Exit, using the status loaded at $98F6.

```asm
; Source    M   X   Instruction       Interpretation
00:9948   8   8   BPL $00:9983      ; Positive nonzero status jumps to the menu trampoline.
00:994A   8   8   LSR A             ; Move bit 0 to carry for the negative-status branch.
00:994B   8   8   BCC $00:9957      ; Bit 0 clear selects ordinary stage resume.
00:994D   8   8   LDA #$0A
00:994F   8   8   STA $D2           ; Exit selects stage state $0A.
00:9951   8   8   STZ $D3           ; Clear the substate before returning.
00:9953   8   8   STA $1FD4         ; Also write $0A to $1FD4 on this path.
00:9956   8   8   RTS
```

### 00:9957

Ordinary resume. Restore stage data and select the brightness target by stage.

```asm
; Source    M   X   Instruction       Interpretation
00:9957   8   8   LDA #$01
00:9959   8   8   STA $1F71         ; Set $1F71 to one.
00:995C   8   8   JSR $9FBC         ; Copy saved stage ranges from bank $7F back to $00.
00:995F   8   8   BIT $1F37         ; BIT reads bit 6 into V without using the shifted status from $994A.
00:9962   8   8   BVC $00:9967      ; Skip $A195 when bit 6 is clear.
00:9964   8   8   JSR $A195         ; Conditional extra restore call.
00:9967   8   8   JSR $D25A         ; Call shared processing before releasing pause status.
00:996A   8   8   STZ $1F37         ; Clear $1F37 before the brightness loop. The current task has not returned to the input mapper yet.
00:996D   8   8   LDA $D6
00:996F   8   8   STA $09D1         ; Copy the saved byte back from DP+$D6.
00:9972   8   8   LDA $1FAD
00:9975   8   8   CMP #$02
00:9977   8   8   BEQ $00:9980      ; Stage $02 has its own target. All other stages take the fixed target route.
00:9979   8   8   LDX #$01          ; Select delay one and brightness step two.
00:997B   8   8   LDY #$02
00:997D   8   8   JMP $85FD         ; Tail call the fixed $0F loop.
```

### 00:9980

Select the saved brightness route.

```asm
; Source    M   X   Instruction       Interpretation
00:9980   8   8   JMP $A231         ; Stage $02 restores the saved target at $1F5B.
```

### 00:9983

Select the menu route.

```asm
; Source    M   X   Instruction       Interpretation
00:9983   8   8   JMP $C0B0         ; Positive pause status reaches the menu phase dispatcher.
```

### 00:A231

Stage $02 brightness loop. SEP selects M8/X8 at every iteration.

```asm
; Source    M   X   Instruction       Interpretation
00:A231   8   8   SEP #$30
00:A233   8   8   LDA $B4
00:A235   8   8   CMP $1F5B
00:A238   8   8   BEQ $00:A24F      ; Matching the saved brightness ends the loop without another wait.
00:A23A   8   8   LDA #$02
00:A23C   8   8   ADC $B4           ; When $B4 is below target, the prior CMP leaves carry clear, giving $B4 + 2.
00:A23E   8   8   AND #$7F          ; Discard force blank before clamping to the saved target.
00:A240   8   8   CMP $1F5B
00:A243   8   8   BCC $00:A248      ; Use the candidate only if below the saved target.
00:A245   8   8   LDA $1F5B         ; Clamp to $1F5B.
00:A248   8   8   STA $B4           ; Store the new brightness. The captured write log records PC $A24A.
00:A24A   8   8   JSR $815F         ; Suspend this task for one scheduler count. No pad remap in the loop body.
00:A24D   8   8   BRA $00:A231      ; Resume at the target comparison, even after the last write.
```

### 00:A24F

End the stage-specific loop.

```asm
; Source    M   X   Instruction       Interpretation
00:A24F   8   8   RTS               ; Return only when brightness equals the saved target.
```

### 00:85FD

Other stages use the constant $0F. The ordinary restore caller supplies X=1 and Y=2.

```asm
; Source    M   X   Instruction       Interpretation
00:85FD   8   8   SEP #$30
00:85FF   8   8   LDA $B4
00:8601   8   8   CMP #$0F
00:8603   8   8   BEQ $00:8618      ; When $B4 equals 15, return without a further yield.
00:8605   8   8   TYA
00:8606   8   8   ADC $B4           ; Add Y to $B4, with carry clear on the ordinary rising path.
00:8608   8   8   AND #$7F
00:860A   8   8   CMP #$0F
00:860C   8   8   BCC $00:8610      ; Keep candidates below 15.
00:860E   8   8   LDA #$0F          ; Otherwise clamp to 15.
00:8610   8   8   STA $B4           ; Commit the new brightness.
00:8612   8   8   TXA               ; Pass X in A as the delay count.
00:8613   8   8   JSR $816B         ; Yield, preserving the loop parameters.
00:8616   8   8   BRA $00:85FD      ; Test the brightness again after resumption.
```

### 00:8618

End the fixed-target loop.

```asm
; Source    M   X   Instruction       Interpretation
00:8618   8   8   RTS               ; Return to the caller once the target is reached.
```

### 00:815F

Fixed wait entry, with X and Y saved at their caller widths.

```asm
; Source    M   X   Instruction       Interpretation
00:815F   8   8   PHX
00:8160   8   8   PHY
00:8161   8   8   PHP
00:8162   8   8   REP #$20          ; Select a 16-bit accumulator for the packed scheduler value.
00:8164  16   8   SEP #$10
00:8166  16   8   LDA #$0102        ; Low byte $02 selects sleeping state. High byte $01 sets the count.
00:8169  16   8   BRA $00:8175      ; Branch into the common suspension sequence.
```

### 00:816B

Variable wait entry used by the fixed-target fade.

```asm
; Source    M   X   Instruction       Interpretation
00:816B   8   8   PHX
00:816C   8   8   PHY
00:816D   8   8   PHP               ; Save P for the continuation at $8153.
00:816E   8   8   SEP #$30
00:8170   8   8   XBA               ; Move the requested count from the low accumulator byte into the hidden high byte.
00:8171   8   8   LDA #$02          ; The low byte now contains state $02.
00:8173   8   8   REP #$20          ; Join the packed word write with M16 and X8.
```

### 00:8175

Both wait entries arrive here with M16/X8.

```asm
; Source    M   X   Instruction       Interpretation
00:8175  16   8   LDX $A0           ; Load the active scheduler slot byte offset.
00:8177  16   8   STA $30,X         ; Store state and remaining count as a single little-endian word.
00:8179  16   8   TSC
00:817A  16   8   STA $34,X         ; Save the current stack pointer so the scheduler can resume the suspended call.
00:817C  16   8   SEP #$30
00:817E   8   8   BRA $00:8118      ; Move to the next slot instead of starting a new stage update.
```

### 00:8108

Inspect the scheduled slots with byte operations. The preceding scheduler setup selects M8/X8.

```asm
; Source    M   X   Instruction       Interpretation
00:8108   8   8   LDX #$00
00:810A   8   8   LDA $30,X
00:810C   8   8   CMP #$01
00:810E   8   8   BEQ $00:8139      ; State one follows the separate fresh-task path.
00:8110   8   8   CMP #$02
00:8112   8   8   BNE $00:8118      ; Only state two has a countdown here.
00:8114   8   8   DEC $31,X         ; Decrement the high byte of the packed wait value.
00:8116   8   8   BEQ $00:8148      ; When it reaches zero, restore the suspended task.
00:8118   8   8   TXA
00:8119   8   8   CLC
00:811A   8   8   ADC #$10          ; Advance to the next slot in $10-byte increments.
00:811C   8   8   TAX
00:811D   8   8   CPX #$60
```

### 00:8148

Resume the saved task and recover its processor flags.

```asm
; Source    M   X   Instruction       Interpretation
00:8148   8   8   STX $A0           ; Mark this slot current.
00:814A   8   8   LDA #$03
00:814C   8   8   STA $30,X         ; Set scheduler state three.
00:814E   8   8   REP #$30
00:8150  16  16   LDA $34,X         ; Load the saved 16-bit stack pointer.
00:8152  16  16   TCS               ; Reinstall the suspended stack.
00:8153  16  16   PLP               ; Recover flags before restoring the registers.
```

### 00:8154

On both ordinary fade paths the saved index width is eight bits.

```asm
; Source    M   X   Instruction       Interpretation
00:8154   8   8   PLY               ; Restore Y and X in reverse push order.
00:8155   8   8   PLX
00:8156   8   8   RTS               ; Return into the fade loop using the original call frame.
```

### 00:E52E

Refresh mapped inputs, with the original word copied before the helper maps configurable buttons.

```asm
; Source    M   X   Instruction       Interpretation
00:E52E   8   8   REP #$20          ; Select M16 for the mapped history copy.
00:E530  16   8   LDA $0A0E
00:E533  16   8   STA $0A10         ; Previous gets the old mapped held word at the time of this call.
00:E536  16   8   SEP #$30          ; Build the packed mapping source byte using M8/X8.
00:E538   8   8   LDA $A8
00:E53A   8   8   LSR A
00:E53B   8   8   LSR A
00:E53C   8   8   AND #$3C
00:E53E   8   8   STA $02           ; Insert bits 4 through 7 from raw $A8 into positions 2 through 5.
00:E540   8   8   LDA $A9
00:E542   8   8   AND #$C0
00:E544   8   8   TSB $02           ; Insert bits 6 and 7 from $A9 unchanged.
00:E546   8   8   LDA $A9
00:E548   8   8   LSR A
00:E549   8   8   LSR A
00:E54A   8   8   LSR A
00:E54B   8   8   LSR A
00:E54C   8   8   AND #$03
00:E54E   8   8   TSB $02           ; Insert $A9 bits 4 and 5 in positions 0 and 1.
00:E550   8   8   LDA $A9
00:E552   8   8   AND #$0F
00:E554   8   8   STA $0A0F         ; Initialize the mapped high byte with the raw direction nibble.
00:E557   8   8   JSR $E56B         ; Build the remaining mapped bits using the configured masks.
00:E55A   8   8   REP #$20          ; Restore M16 to derive a full word of rising edges.
00:E55C  16   8   LDA $0A10
00:E55F  16   8   EOR #$FFFF        ; Complement the previous held word.
00:E562  16   8   AND $0A0E         ; Intersect with current held. Inputs already held at the prior mapped sample cannot create a new edge here.
00:E565  16   8   STA $0A12         ; Overwrite the pressed word. Nothing is ORed in from previous pressed words.
00:E568  16   8   SEP #$20          ; Return to byte accumulator mode.
00:E56A   8   8   RTS
```

## Sources

- `docs/parity/pause-menus/x2-buffering.json`
- `docs/parity/pause-menus/x2-unpause-held-jump-writes.csv`
- `docs/parity/pause-menus/x2-gator-held-input.csv`
- `XSharpShared/Engine/Menus/X2PauseMenuController.cs`
- `tools/parity/extract_pause_effect_input_source.py`

## Open questions

- Static review only. The existing X2 BSNESv115+ trace shows mapped held/previous/pressed words of $8000/$8000/$0000 versus $8000/$0000/$8000 at frame 448. In the latter case the first action and position change occur at relative frames 51 and 52 in that setup. Stage, lag, transfer load and starting state can change the offsets.
- The mapper at $00:E56B, concurrent tasks, other game modes, player action filters and weapon logic can affect final behavior. The observed gap in mapped sampling does not establish whether a specific projectile or other action fires. A pulse entirely between samples is not preserved by the edge formula alone.
- Bit 6 in $1F37 and unrelated branches of the restore helpers are not fully traced here. Exit has its own path. The normal timing does not apply to Exit.
