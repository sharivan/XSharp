# X2 — Bubble Crab attack selection and linked barrier

X2 USA. The body spends a low-nibble draw before testing shield status. An absent shield discards the selection and starts a raise. A bursting shield still admits a selection but rejects the ordinary body command helper. The child enters burst with a word store that also cancels the wave request. Formation and burst both step their counters on entry. The event dispatch uses byte selectors and 8-bit indexes, consistent with the immediate byte loads after the body call and the explicit SEP restores in the receiver. REP changes widths locally. The indexed attack data assumes DBR $06 as in the controller review. These are static code paths, not observations of the encounter.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Body direct page | +$0B | 1 | Event variant after masking bit 7. Even offsets 0 and 2 select body and receiver. | `07:C09D` |
| Body direct page | +$01 | 1 | Body lifetime phase, with $02 selecting the fight. | `07:C0A9` |
| Body direct page | +$02 | 1 | Even byte offset in the active action table, from $00 to $18. $10 is guard, $16 special, $18 raise. | `07:C2A3`, `07:C2CA`, `07:C2EB`, `07:C78F`, `07:CA2E` |
| Body direct page | +$03 | 1 | Offset within the selected action. In special, 0 draws and the next four words are the four choices. In raise the three offsets are 0, 2 and 4. | `07:C76A`, `07:C783`, `07:C791`, `07:C8BE`, `07:C9EA`, `07:C9F7`, `07:CA07`, `07:CA30` |
| Body direct page | +$3B | 1 | Nested phase shared by the special handlers. Starts at zero on a draw. Summon uses $02 for the ordinary branch and $0A for spread. | `07:C785`, `07:C794`, `07:C82A`, `07:C833`, `07:C8A1`, `07:C8CE`, `07:C972` |
| Body direct page | +$34 | 1 | Initial dash counter in updates, 32 or 21 before the common code runs. | `07:C83E`, `07:C844` |
| Body direct page | +$27 | 1 | Remaining body HP in bits 0 through 6. The split is at 8 after masking the high flag. | `07:C8C1` |
| Body direct page | +$0F | 1 | Pose flags. Bit 6 raises the shield and bit 7 ends the raise. | `07:C9FF`, `07:CA2A` |
| Body direct page | +$30 | 1 | Protection byte incremented at the raise marker, set to 1 through the owner link during formation and cleared when the burst ends. | `07:CA03`, `07:CD28`, `07:CCD0` |
| Body direct page | +$31 | 2 | Little-endian receiver slot offset loaded into X for absolute indexed child writes in the active data bank. | `07:CAD5`, `07:CAD7`, `07:CADA` |
| ROM bank $06 | +$C678 | 16 | One byte per low nibble. $0 to $2 select shot, $3 to $7 long dash, $8, $9, $C, $D short dash and $A, $B, $E, $F summon. Assumes DBR $06. | `07:C780` |
| WRAM bank $7F | +$CD90 | 1 | Active summon count. In the expected small range a count of at least three redirects to shot. | `07:C8B4` |
| WRAM bank $7F | +$CD91 | 1 | Existing-summon clear request written at spread preparation. | `07:C97C` |
| WRAM bank $7F | +$CD92 | 1 | Status 0 disables the receiver, 2 accepts mode commands, 1 denotes burst. Both 1 and 2 retain the attack draw. | `07:C787`, `07:CA0B`, `07:CACA`, `07:CB88`, `07:CCA8`, `07:CCC5` |
| WRAM bank $7F | +$CD93 | 1 | Wave request. Set during raise, cleared on its terminal marker and as the high byte of the burst initialization store. | `07:CA1B`, `07:CA34`, `07:CBA4`, `07:CCA8` |
| Barrier direct page | +$01 | 1 | Even receiver lifetime phase. Value 2 runs the owner-following dispatch. | `07:CAF8` |
| Barrier direct page | +$02 | 1 | Even shield mode from $00 to $0C. $0A forms, $0C bursts. Mode zero alone does not release protection. | `07:CAD7`, `07:CBA0`, `07:CBC4`, `07:CCBF`, `07:CD3A` |
| Barrier direct page | +$03 | 1 | Substate reset when a mode is commanded. In burst and form only offsets 0 and 2 are used. | `07:CADA`, `07:CBA2`, `07:CC91`, `07:CC9C`, `07:CCF1`, `07:CCFC` |
| Barrier direct page | +$27 | 1 | Receiver HP in bits 0 through 6, initialized to 35. Zero after an accepted hit orders burst. | `07:CB98`, `07:CD1C` |
| Barrier direct page | +$33 | 2 | Owner slot offset used with absolute indexed loads for integer position and stores for the protection byte. | `07:CB70`, `07:CCCE`, `07:CD24` |
| Barrier direct page | +$3B | 2 | Word counter shared by formation and burst. Formation decrements from 46, burst adds 4 from 2. | `07:CCA3`, `07:CCAE`, `07:CCB6`, `07:CD03`, `07:CD2F`, `07:CD31`, `07:CD38` |
| Barrier direct page | +$3D | 1 | Wave phase incremented modulo 16 when requested and reset otherwise. | `07:CBAF`, `07:CBB5`, `07:CBC2` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `07:C0A5` | `A9 C0` | `07` | `07:C0A9` | `07:C0A2` | Body variant. Program-bank word indexed by an even byte offset. |
| `07:C0A7` | `F8 CA` | `07` | `07:CAF8` | `07:C0A2` | Receiver variant. Program-bank word indexed by an even byte offset. |
| `07:C0B0` | `9F C2` | `07` | `07:C29F` | `07:C0AB` | Active body phase. Program-bank word indexed by an even byte offset. |
| `07:C389` | `6A C7` | `07` | `07:C76A` | `07:C2A5` | Special action. Program-bank word indexed by an even byte offset. |
| `07:C38B` | `EA C9` | `07` | `07:C9EA` | `07:C2A5` | Raise action. Program-bank word indexed by an even byte offset. |
| `07:C76F` | `79 C7` | `07` | `07:C779` | `07:C76C` | Draw. Program-bank word indexed by an even byte offset. |
| `07:C771` | `94 C7` | `07` | `07:C794` | `07:C76C` | Linked shot. Program-bank word indexed by an even byte offset. |
| `07:C773` | `2A C8` | `07` | `07:C82A` | `07:C76C` | Long dash. Program-bank word indexed by an even byte offset. |
| `07:C775` | `33 C8` | `07` | `07:C833` | `07:C76C` | Short dash. Program-bank word indexed by an even byte offset. |
| `07:C777` | `A1 C8` | `07` | `07:C8A1` | `07:C76C` | Summon or spread. Program-bank word indexed by an even byte offset. |
| `07:C82F` | `3C C8` | `07` | `07:C83C` | `07:C82C` | Long dash initialization. Program-bank word indexed by an even byte offset. |
| `07:C831` | `80 C8` | `07` | `07:C880` | `07:C82C` | Shared dash update. Program-bank word indexed by an even byte offset. |
| `07:C838` | `42 C8` | `07` | `07:C842` | `07:C835` | Short dash initialization. Program-bank word indexed by an even byte offset. |
| `07:C83A` | `80 C8` | `07` | `07:C880` | `07:C835` | Shared dash update. Program-bank word indexed by an even byte offset. |
| `07:C8A6` | `B4 C8` | `07` | `07:C8B4` | `07:C8A3` | Summon capacity test. Program-bank word indexed by an even byte offset. |
| `07:C8AE` | `70 C9` | `07` | `07:C970` | `07:C8A3` | Prepare spread. Program-bank word indexed by an even byte offset. |
| `07:C9EF` | `F5 C9` | `07` | `07:C9F5` | `07:C9EC` | Start raise. Program-bank word indexed by an even byte offset. |
| `07:C9F1` | `FF C9` | `07` | `07:C9FF` | `07:C9EC` | Raise marker test. Program-bank word indexed by an even byte offset. |
| `07:C9F3` | `2A CA` | `07` | `07:CA2A` | `07:C9EC` | Raise completion. Program-bank word indexed by an even byte offset. |
| `07:CB00` | `6E CB` | `07` | `07:CB6E` | `07:CAFA` | Active receiver phase. Program-bank word indexed by an even byte offset. |
| `07:CBD4` | `EC CC` | `07` | `07:CCEC` | `07:CBC6` | Form mode. Program-bank word indexed by an even byte offset. |
| `07:CBD6` | `8C CC` | `07` | `07:CC8C` | `07:CBC6` | Burst mode. Program-bank word indexed by an even byte offset. |
| `07:CC96` | `9A CC` | `07` | `07:CC9A` | `07:CC93` | Initialize burst. Program-bank word indexed by an even byte offset. |
| `07:CC98` | `AC CC` | `07` | `07:CCAC` | `07:CC93` | Step burst. Program-bank word indexed by an even byte offset. |
| `07:CCF6` | `FA CC` | `07` | `07:CCFA` | `07:CCF3` | Initialize formation. Program-bank word indexed by an even byte offset. |
| `07:CCF8` | `2D CD` | `07` | `07:CD2D` | `07:CCF3` | Step formation. Program-bank word indexed by an even byte offset. |
| `07:C77A` | `42 CB 08` | encoded | `08:CB42` | `07:C779` | Direct long call for the selection draw. |
| `07:CA12` | `C9 CA` | `07` | `07:CAC9` | `07:CA11` | Direct program-bank call to reset the child mode. |
| `07:CA17` | `C9 CA` | `07` | `07:CAC9` | `07:CA16` | Direct program-bank call to enter child formation. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 07:C09D

Route the event variant.

```asm
; Source    M   X   Instruction       Interpretation
07:C09D   8   8   LDA $0B
07:C09F   8   8   AND #$7F          ; Drop bit 7. The remaining value indexes words by byte offset.
07:C0A1   8   8   TAX
07:C0A2   8   8   JMP ($C0A5,X)     ; Offset zero selects the body. Offset two selects the linked receiver.
```

### 07:C0A9

Dispatch the body phase.

```asm
; Source    M   X   Instruction       Interpretation
07:C0A9   8   8   LDX $01
07:C0AB   8   8   JMP ($C0AE,X)     ; The active fight is phase $02 of the three-word table.
```

### 07:C29F

Call one action before the proximity check.

```asm
; Source    M   X   Instruction       Interpretation
07:C29F   8   8   JSL $08E2E5
07:C2A3   8   8   LDX $02           ; Read the even body action as an unscaled byte offset.
07:C2A5   8   8   JSR ($C373,X)     ; The last two slots in the 13-word table are special and raise.
```

### 07:C2A8

Check whether close range can replace the selected action.

```asm
; Source    M   X   Instruction       Interpretation
07:C2A8   8   8   REP #$20
07:C2AA  16   8   LDX #$60          ; Use $60 as the default gravity for the following integration.
07:C2AC  16   8   LDA $1F40
07:C2AF  16   8   CMP $08
07:C2B1  16   8   BPL $07:C2B5      ; If the waterline minus body Y has its sign bit set, substitute $30.
07:C2B3  16   8   LDX #$30
07:C2B5  16   8   STX $37           ; Store the byte from X while the accumulator is still wide.
07:C2B7  16   8   LDA $09DD
07:C2BA  16   8   SEC
07:C2BB  16   8   SBC $05           ; Subtract the integer body X from the integer player X.
07:C2BD  16   8   BPL $07:C2C3      ; Negate a negative difference before the 24-pixel comparison.
07:C2BF  16   8   EOR #$FFFF
07:C2C2  16   8   INC A
07:C2C3  16   8   CMP #$0018
07:C2C6  16   8   SEP #$20
07:C2C8   8   8   BPL $07:C2EF      ; SEP only restored the accumulator width. Skip the guard check when the compare result is nonnegative.
07:C2CA   8   8   LDA $02
07:C2CC   8   8   CMP #$08
07:C2CE   8   8   BMI $07:C2E2      ; Actions below $08 proceed to the player-health check.
07:C2D0   8   8   CMP #$16
07:C2D2   8   8   BEQ $07:C2E2      ; Special $16 also qualifies. A missing barrier has already changed it to $18.
07:C2D4   8   8   CMP #$10
07:C2D6   8   8   BPL $07:C2EF      ; Skip guard for the remaining actions at or above $10, including raise.
07:C2D8   8   8   LDA $03
07:C2DA   8   8   CMP #$02
07:C2DC   8   8   BEQ $07:C2E2
07:C2DE   8   8   CMP #$08
07:C2E0   8   8   BNE $07:C2EF      ; Only substates $02 and $08 qualify for the intervening actions.
07:C2E2   8   8   LDA $09FF         ; Read player HP only after confirming the action can be interrupted.
07:C2E5   8   8   AND #$7F
07:C2E7   8   8   BEQ $07:C2EF      ; If the low seven bits of player HP are zero, leave the action alone.
07:C2E9   8   8   LDA #$10
07:C2EB   8   8   STA $02           ; Set guard $10 and reset the substate on a qualifying close approach.
07:C2ED   8   8   STZ $03
```

### 07:C76A

Dispatch the attack selector.

```asm
; Source    M   X   Instruction       Interpretation
07:C76A   8   8   LDX $03
07:C76C   8   8   JMP ($C76F,X)     ; Five words indexed by $03. Zero draws, then $02 through $08 start the four choices.
```

### 07:C779

Consume one draw and check for a barrier.

```asm
; Source    M   X   Instruction       Interpretation
07:C779   8   8   JSL $08CB42       ; Advance the random stream even when the barrier is absent.
07:C77D   8   8   AND #$0F          ; Only the low nibble supplies the byte index, from 0 to 15.
07:C77F   8   8   TAX
07:C780   8   8   LDA $C678,X       ; Read the 16 choices at DBR:$C678. With bank $06 the weights are 3 shot, 5 long dash, 4 short dash and 4 summon.
07:C783   8   8   STA $03           ; Store the resulting even selector in the body.
07:C785   8   8   STZ $3B           ; Reset the nested attack phase.
07:C787   8   8   LDA $7FCD92
07:C78B   8   8   BNE $07:C793      ; Any nonzero status preserves the choice here, including burst value 1.
07:C78D   8   8   LDA #$18
07:C78F   8   8   STA $02           ; With status zero, enter action $18.
07:C791   8   8   STZ $03           ; Erase the draw result. Completing a raise returns to the general decision.
07:C793   8   8   RTS
```

### 07:C794

Enter the linked shot.

```asm
; Source    M   X   Instruction       Interpretation
07:C794   8   8   LDX $3B
07:C796   8   8   JMP ($C799,X)     ; Use the nested phase to select start, prepare, wait or finish.
```

### 07:C82A

Enter the long dash.

```asm
; Source    M   X   Instruction       Interpretation
07:C82A   8   8   LDX $3B
07:C82C   8   8   JMP ($C82F,X)     ; Dispatch to the longer initial timer or shared dash update.
```

### 07:C833

Enter the short dash.

```asm
; Source    M   X   Instruction       Interpretation
07:C833   8   8   LDX $3B
07:C835   8   8   JMP ($C838,X)     ; A different first word selects the shorter timer.
```

### 07:C83C

Seed the longer dash.

```asm
; Source    M   X   Instruction       Interpretation
07:C83C   8   8   LDA #$20
07:C83E   8   8   STA $34           ; Set 32 before entering common setup.
07:C840   8   8   BRA $07:C846      ; Skip the shorter initialization.
```

### 07:C842

Seed the shorter dash.

```asm
; Source    M   X   Instruction       Interpretation
07:C842   8   8   LDA #$15
07:C844   8   8   STA $34           ; Set 21 and fall through to the shared setup at $07:C846.
```

### 07:C8A1

Dispatch the summon sequence.

```asm
; Source    M   X   Instruction       Interpretation
07:C8A1   8   8   LDX $3B
07:C8A3   8   8   JMP ($C8A6,X)     ; Phase zero checks capacity before reading HP.
```

### 07:C8B4

Reject a summon at capacity.

```asm
; Source    M   X   Instruction       Interpretation
07:C8B4   8   8   LDA $7FCD90
07:C8B8   8   8   CMP #$03
07:C8BA   8   8   BMI $07:C8C1      ; For ordinary small counts, fewer than three children permits the HP test.
07:C8BC   8   8   LDA #$02
07:C8BE   8   8   STA $03           ; Otherwise force the linked shot for the next dispatch without drawing again.
07:C8C0   8   8   RTS
```

### 07:C8C1

Select the volley using seven-bit HP.

```asm
; Source    M   X   Instruction       Interpretation
07:C8C1   8   8   LDA $27
07:C8C3   8   8   AND #$7F          ; Ignore the high flag bit.
07:C8C5   8   8   CMP #$08
07:C8C7   8   8   BPL $07:C8CC      ; HP 8 through 127 takes the summon path.
07:C8C9   8   8   BRL $07:C970      ; Below 8 branch to the spread preparation.
```

### 07:C8CC

Arm the ordinary summon.

```asm
; Source    M   X   Instruction       Interpretation
07:C8CC   8   8   LDA #$02
07:C8CE   8   8   STA $3B           ; Set nested phase $02.
07:C8D0   8   8   LDA #$0F
07:C8D2   8   8   JSL $08C690       ; Start animation $0F.
```

### 07:C970

Arm the low-health spread.

```asm
; Source    M   X   Instruction       Interpretation
07:C970   8   8   LDA #$0A
07:C972   8   8   STA $3B           ; Set nested phase $0A instead of $02.
07:C974   8   8   LDA #$0F
07:C976   8   8   JSL $08C690       ; Both alternatives start animation $0F.
07:C97A   8   8   LDA #$01
07:C97C   8   8   STA $7FCD91       ; Request clearing existing summons on this path immediately.
```

### 07:C9EA

Dispatch the barrier raise.

```asm
; Source    M   X   Instruction       Interpretation
07:C9EA   8   8   LDX $03
07:C9EC   8   8   JMP ($C9EF,X)     ; Use $03 to choose entry, marker wait or finish.
```

### 07:C9F5

Start the barrier raise.

```asm
; Source    M   X   Instruction       Interpretation
07:C9F5   8   8   LDA #$02
07:C9F7   8   8   STA $03           ; Move to the marker wait before selecting the pose program.
07:C9F9   8   8   LDA #$0E
07:C9FB   8   8   JSL $08C690       ; Start selector $0E, decimal 14.
```

### 07:C9FF

Raise the barrier on animation bit 6.

```asm
; Source    M   X   Instruction       Interpretation
07:C9FF   8   8   BIT $0F           ; Memory BIT copies marker bit 6 into V.
07:CA01   8   8   BVC $07:CA25      ; If V is clear, only advance the animation.
07:CA03   8   8   INC $30           ; Increment the body protection byte before the receiver updates.
07:CA05   8   8   LDA #$04
07:CA07   8   8   STA $03           ; Switch to the terminal wait, preventing repeated commands on a sustained marker.
07:CA09   8   8   LDA #$02
07:CA0B   8   8   STA $7FCD92       ; Enable status 2 before calling the command helper.
07:CA0F   8   8   LDA #$00
07:CA11   8   8   JSR $CAC9         ; Set the child mode and substate to zero.
07:CA14   8   8   LDA #$0A
07:CA16   8   8   JSR $CAC9         ; Immediately replace mode with form $0A, again clearing its substate.
07:CA19   8   8   LDA #$01
07:CA1B   8   8   STA $7FCD93       ; Request the horizontal wave independently of child status.
07:CA1F   8   8   LDA #$71
07:CA21   8   8   JSL $00851E       ; Submit cue $71.
07:CA25   8   8   JSL $08C673       ; Advance after the marker check.
07:CA29   8   8   RTS
```

### 07:CA2A

Finish raising on marker bit 7.

```asm
; Source    M   X   Instruction       Interpretation
07:CA2A   8   8   LDA $0F
07:CA2C   8   8   BPL $07:CA38      ; Wait while the high bit remains clear.
07:CA2E   8   8   STZ $02           ; Return to the general action selector.
07:CA30   8   8   STZ $03           ; Clear the raise phase rather than resuming the discarded attack.
07:CA32   8   8   LDA #$00
07:CA34   8   8   STA $7FCD93       ; End the wave without clearing the barrier status.
07:CA38   8   8   JSL $08C673       ; Advance even on the terminal update.
07:CA3C   8   8   RTS
```

### 07:CAC9

Send a mode to the linked child only in status 2.

```asm
; Source    M   X   Instruction       Interpretation
07:CAC9   8   8   TAX               ; Save the requested mode in X during the status test.
07:CACA   8   8   LDA $7FCD92
07:CACE   8   8   CMP #$02
07:CAD0   8   8   BNE $07:CADF      ; Both zero and burst status 1 refuse the command.
07:CAD2   8   8   TXA
07:CAD3   8   8   REP #$10
07:CAD5   8  16   LDX $31           ; Read a 16-bit slot pointer while A remains a byte.
07:CAD7   8  16   STA $0002,X       ; Write the requested child mode.
07:CADA   8  16   STZ $0003,X       ; Restart the selected mode at child phase zero.
07:CADD   8  16   SEP #$10          ; Restore 8-bit indexes before return.
07:CADF   8   8   RTS
```

### 07:CAF8

Call the receiver phase.

```asm
; Source    M   X   Instruction       Interpretation
07:CAF8   8   8   LDX $01
07:CAFA   8   8   JSR ($CAFE,X)     ; Phase $02 follows the owner and controls the active shield.
07:CAFD   8   8   RTL
```

### 07:CB6E

Follow the body and handle hits before dispatching the shield.

```asm
; Source    M   X   Instruction       Interpretation
07:CB6E   8   8   REP #$30
07:CB70  16  16   LDX $33           ; Read the owner slot with both registers wide.
07:CB72  16  16   LDA $0005,X
07:CB75  16  16   STA $05           ; Copy integer X only.
07:CB77  16  16   LDA $0008,X
07:CB7A  16  16   STA $08           ; Copy integer Y only.
07:CB7C  16  16   SEP #$30          ; Return both registers to byte widths for collision and dispatch.
07:CB7E   8   8   JSL $00E26D
07:CB82   8   8   LDA $3A
07:CB84   8   8   EOR #$40
07:CB86   8   8   STA $3A
07:CB88   8   8   LDA $7FCD92
07:CB8C   8   8   BEQ $07:CBC9      ; Status zero skips contact, wave processing and child mode dispatch.
07:CB8E   8   8   JSL $08D752       ; Offer player contact before the weapon test.
07:CB92   8   8   JSL $08D79A
07:CB96   8   8   BEQ $07:CBA4      ; Skip HP handling if the weapon helper returned zero.
07:CB98   8   8   LDA $27
07:CB9A   8   8   AND #$7F
07:CB9C   8   8   BNE $07:CBA4      ; Keep the mode if the low seven HP bits are nonzero.
07:CB9E   8   8   LDA #$0C
07:CBA0   8   8   STA $02           ; Select burst $0C directly on depletion.
07:CBA2   8   8   STZ $03           ; Force burst entry on this same child turn.
07:CBA4   8   8   LDA $7FCD93
07:CBA8   8   8   BEQ $07:CBBF      ; A zero request takes the wave-reset path.
07:CBAA   8   8   LDA #$01
07:CBAC   8   8   STA $08E6         ; Enable the wave processing flag.
07:CBAF   8   8   INC $3D
07:CBB1   8   8   LDA $3D
07:CBB3   8   8   AND #$0F
07:CBB5   8   8   STA $3D           ; Wrap phase modulo 16 before sampling.
07:CBB7   8   8   JSR $CE77         ; Process the horizontal offsets for this phase.
07:CBBA   8   8   JSR $CF2C
07:CBBD   8   8   BRA $07:CBC4      ; Join mode dispatch after wave processing.
```

### 07:CBBF

Reset wave state and dispatch the current mode.

```asm
; Source    M   X   Instruction       Interpretation
07:CBBF   8   8   STZ $08E6         ; Disable horizontal processing when the request is clear.
07:CBC2   8   8   STZ $3D           ; Clear the phase so a later wave starts from the same origin.
07:CBC4   8   8   LDX $02
07:CBC6   8   8   JMP ($CBCA,X)     ; The seven child words end with form and burst.
```

### 07:CBC9

Return from inactive shield handling.

```asm
; Source    M   X   Instruction       Interpretation
07:CBC9   8   8   RTS               ; Return to the caller of the receiver phase.
```

### 07:CC8C

Select the burst step.

```asm
; Source    M   X   Instruction       Interpretation
07:CC8C   8   8   LDA #$01
07:CC8E   8   8   STA $08DF         ; Enable the vertical processing flag.
07:CC91   8   8   LDX $03
07:CC93   8   8   JMP ($CC96,X)     ; Phase zero initializes. Phase two steps directly.
```

### 07:CC9A

Initialize the burst with a paired status write.

```asm
; Source    M   X   Instruction       Interpretation
07:CC9A   8   8   LDA #$02
07:CC9C   8   8   STA $03           ; Use the step handler on later turns.
07:CC9E   8   8   REP #$20
07:CCA0  16   8   LDA #$0002
07:CCA3  16   8   STA $3B           ; Seed the word counter with 2.
07:CCA5  16   8   LDA #$0001
07:CCA8  16   8   STA $7FCD92       ; A is 16 bits. Store $0001 to set status 1 and clear adjacent $7F:CD93. Fall through with A wide.
```

### 07:CCAC

Add four on each burst turn and release the owner.

```asm
; Source    M   X   Instruction       Interpretation
07:CCAC   8   8   REP #$20          ; REP makes the accumulator wide on the phase-two entry. It is already wide on fallthrough from initialization.
07:CCAE  16   8   INC $3B           ; Four word increments advance 2 to 6 on entry.
07:CCB0  16   8   INC $3B
07:CCB2  16   8   INC $3B
07:CCB4  16   8   INC $3B
07:CCB6  16   8   LDA $3B
07:CCB8  16   8   CMP #$0030
07:CCBB  16   8   BMI $07:CCE6      ; Keep drawing while the counter minus 48 is negative. The twelfth step reaches 50.
07:CCBD  16   8   SEP #$20
07:CCBF   8   8   STZ $02           ; Reset the child mode and phase on completion.
07:CCC1   8   8   STZ $03
07:CCC3   8   8   LDA #$00
07:CCC5   8   8   STA $7FCD92       ; Clear status with a byte write. This store does not touch the wave request.
07:CCC9   8   8   JSR $D081
07:CCCC   8   8   REP #$10
07:CCCE   8  16   LDX $33           ; Use the 16-bit owner link.
07:CCD0   8  16   STZ $0030,X       ; Remove body protection on this same child turn.
07:CCD3   8  16   SEP #$10
07:CCD5   8   8   LDA $00C1
07:CCD8   8   8   AND #$FD
07:CCDA   8   8   STA $00C1         ; Clear bit 1 of the first display mirror.
07:CCDD   8   8   LDA $00C2
07:CCE0   8   8   AND #$FD
07:CCE2   8   8   STA $00C2         ; Clear bit 1 of the second display mirror.
07:CCE5   8   8   RTS
```

### 07:CCE6

Render an intermediate burst band.

```asm
; Source    M   X   Instruction       Interpretation
07:CCE6  16   8   SEP #$20
07:CCE8   8   8   JSR $CFF4         ; Apply the edge mask and leave owner protection intact.
07:CCEB   8   8   RTS
```

### 07:CCEC

Dispatch barrier formation.

```asm
; Source    M   X   Instruction       Interpretation
07:CCEC   8   8   LDA #$01
07:CCEE   8   8   STA $08DF         ; Enable vertical processing.
07:CCF1   8   8   LDX $03
07:CCF3   8   8   JMP ($CCF6,X)     ; Select initialization or the shared countdown step.
```

### 07:CCFA

Initialize HP and propagate protection to the owner.

```asm
; Source    M   X   Instruction       Interpretation
07:CCFA   8   8   LDA #$02
07:CCFC   8   8   STA $03           ; Select the countdown on subsequent receiver turns.
07:CCFE   8   8   REP #$20
07:CD00  16   8   LDA #$002E
07:CD03  16   8   STA $3B           ; Seed the 16-bit counter with 46.
07:CD05  16   8   SEP #$30
07:CD07   8   8   JSR $D081
07:CD0A   8   8   LDA $00C1
07:CD0D   8   8   ORA #$02
07:CD0F   8   8   STA $00C1         ; Set bit 1 of the first display mirror.
07:CD12   8   8   LDA $00C2
07:CD15   8   8   ORA #$02
07:CD17   8   8   STA $00C2         ; Set bit 1 of the second display mirror.
07:CD1A   8   8   LDA #$23
07:CD1C   8   8   STA $27           ; Assign 35 HP before the first countdown.
07:CD1E   8   8   LDA #$02
07:CD20   8   8   STA $26
07:CD22   8   8   REP #$10
07:CD24   8  16   LDX $33           ; Fetch the owner link with wide indexes.
07:CD26   8  16   LDA #$01
07:CD28   8  16   STA $0030,X       ; Normalize the body protection byte to 1.
07:CD2B   8  16   SEP #$10          ; Restore byte indexes and fall through to the first decrement.
```

### 07:CD2D

Step formation and exit at one.

```asm
; Source    M   X   Instruction       Interpretation
07:CD2D   8   8   REP #$20
07:CD2F  16   8   DEC $3B           ; Decrement memory once per turn, including entry.
07:CD31  16   8   LDA $3B
07:CD33  16   8   DEC A             ; Decrement a copy to test whether the stored value is 1.
07:CD34  16   8   BNE $07:CD3F      ; Continue the effect unless this was the 45th uninterrupted step.
07:CD36  16   8   SEP #$20
07:CD38   8   8   DEC $3B           ; Zero the remaining low byte.
07:CD3A   8   8   STZ $02           ; Reset mode and phase without releasing the barrier or owner protection.
07:CD3C   8   8   STZ $03
07:CD3E   8   8   RTS
```

### 07:CD3F

Apply the formation band.

```asm
; Source    M   X   Instruction       Interpretation
07:CD3F  16   8   SEP #$20
07:CD41   8   8   JSR $CFF4         ; Use the same mask helper as the burst path.
07:CD44   8   8   RTS
```

## Sources

- `docs/bosses/review/X2-BubbleCrab.md`
- `docs/bosses/review/bubble-crab/Timing.md`
- `XSharp.Bosses.X2/Controllers/BubbleCrabControl.cs`
- `XSharp.Tests/X2BubbleCrabControlTests.cs`

## Open questions

- The event dispatcher and the caller that supplies DBR $06 are outside these blocks. Table weights count nibble values and do not establish a uniform draw distribution. The subsequent dash, shot and summon implementations are only identified at their entries.
- The burst word store clears $7F:CD93 immediately. In BubbleCrabControl, Command(Burst) and the first AdvanceBarrier burst step do not explicitly reset BarrierEffect. Compare a break during an active wave on the first child turn, then check for later body writes before changing behavior.
- No live slot scheduling, contact results, absent-slot behavior, visual transfers or full-fight parity were measured. The countdown conclusions require consecutive dispatches without a superseding command.
