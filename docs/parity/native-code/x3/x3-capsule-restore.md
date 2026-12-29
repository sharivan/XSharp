# X3 — Actor $5C waits for dialogue, restores four camera requests and retires on the next visit

$05:C896 (headerless file offset $02C896). The long actor entry has D equal to the enemy slot, DBR=$06, byte A and indexes and binary arithmetic. Phase two uses a near subroutine for each activity before testing visibility. The sign bit of the last animation entry requests player release and restores four independent words from high WRAM. The phase-four entry owns the scene counter decrement and tail release. B72 and P04 use $0D98 in Catfish Climb.

USA revision with SHA-1 `b226f7ec59283b05c1e276e2f433893f45027cac`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor D | +$01 | 1 | Main phase, two active or four retiring. | `05:C837`, `05:C9D5` |
| Actor D | +$02 | 1 | Activity offsets zero, two and four. | `05:C896`, `05:C8D5`, `05:C9A7` |
| Actor D | +$03 | 1 | Start flag outside speech and even offsets zero through twelve within it. | `05:C8BE`, `05:C8D7`, `05:C8F8`, `05:C91D`, `05:C932`, `05:C969`, `05:C98F`, `05:C9A9`, `05:C9AC` |
| Actor D | +$0B | 1 | Zero on acceptance, otherwise a one-based reason. | `05:C978`, `05:C998` |
| Actor D | +$0F | 1 | Current script marker bits 7 and 6. | `05:C8CF`, `05:C9C5`, `05:C9CF` |
| Actor D | +$35 | 1 | Visibility countdown. Byte zero wraps to 255 on decrement. | `05:C8A3`, `05:C8B1` |
| Actor D | +$36 | 1 | Old flag controls this submission. The new flag indexes the next duration. | `05:C89B`, `05:C8A7`, `05:C8AB` |
| Actor D | +$37 | 1 | Last mouth sample. | `05:C92A`, `05:C93F`, `05:C943`, `05:C95C` |
| Low WRAM | $0008 | 1 | Selector input to the message wrapper. | `05:C8E7`, `05:C975`, `05:C99F` |
| Low WRAM | $0060 | 1 | Gate on speech animation stepping. | `05:C937` |
| Low WRAM | $0A54 | 1 | Player hold counter. | `05:C9DD` |
| Low WRAM | $1E6E | 4 | Minimum and maximum X requests. | `05:C9EA`, `05:C9F1` |
| Low WRAM | $1E78 | 2 | Minimum Y request. | `05:C9F8` |
| Low WRAM | $1E7E | 2 | Maximum Y request. | `05:C9FF` |
| Low WRAM | $1F3F | 1 | Busy sign bit. | `05:C92D` |
| Low WRAM | $1F4F | 1 | Scene counter. | `05:CA07` |
| Low WRAM | $1F50 | 1 | Visibility gate. | `05:C90B` |
| Low WRAM | $1F51 | 1 | Current mouth. | `05:C927`, `05:C93C`, `05:C959` |
| Low WRAM | $1F5F | 1 | Continuation bit 2. | `05:C8F1`, `05:C95F`, `05:C97E`, `05:C985`, `05:C995` |
| Low WRAM | $1FAE | 1 | Stage selector. | `05:C8DF`, `05:C96D` |
| Low WRAM | $1FB2 | 1 | Two low option bits. | `05:C910` |
| WRAM bank $7F | $F000 | 8 | Four camera words saved at $13:C177 in order minimum X, maximum X, minimum Y, maximum Y. | `05:C9E6`, `05:C9ED`, `05:C9F4`, `05:C9FB` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `05:C83E` | `96 C8` | `05` | `05:C896` | `05:C839` | Active. |
| `05:C840` | `07 CA` | `05` | `05:CA07` | `05:C839` | Retire. |
| `05:C8B8` | `BE C8` | `05` | `05:C8BE` | `05:C898` | Materialize. |
| `05:C8BA` | `F8 C8` | `05` | `05:C8F8` | `05:C898` | Window control. |
| `05:C8BC` | `AC C9` | `05` | `05:C9AC` | `05:C898` | Dematerialize. |
| `05:C8FD` | `0B C9` | `05` | `05:C90B` | `05:C8FA` | Wait for visibility. |
| `05:C8FF` | `2D C9` | `05` | `05:C92D` | `05:C8FA` | First speech. |
| `05:C901` | `5F C9` | `05` | `05:C95F` | `05:C8FA` | Follow-up decision. |
| `05:C903` | `2D C9` | `05` | `05:C92D` | `05:C8FA` | Follow-up speech. |
| `05:C905` | `85 C9` | `05` | `05:C985` | `05:C8FA` | Final decision. |
| `05:C907` | `2D C9` | `05` | `05:C92D` | `05:C8FA` | Final speech. |
| `05:C909` | `A5 C9` | `05` | `05:C9A5` | `05:C8FA` | Exit speech. |
| `05:C8CC` | `4A B9 04` | encoded | `04:B94A` | `05:C8CB` | Advance the script. |
| `05:C8DC` | `67 B9 04` | encoded | `04:B967` | `05:C8DB` | Choose the waiting script. |
| `05:C8F5` | `0E CA` | `05` | `05:CA0E` | `05:C8F4` | Open the first window. |
| `05:C9A3` | `0E CA` | `05` | `05:CA0E` | `05:C9A2` | Tail request. |
| `05:C9E1` | `EF D1 04` | encoded | `04:D1EF` | `05:C9E0` | Player release policy. |
| `05:CA0B` | `28 D9 02` | encoded | `02:D928` | `05:CA0A` | Release the slot. |

## Verified table reads

The source is a SNES address. The file offset is hexadecimal in the headerless image. The count and stride describe the reviewed source indices. A word load can read past the last selected byte. Short operands assume the data bank established in the review.

| Source | File | Used at | Count | Stride | Load width | Bytes read | Interpretation |
| --- | --- | --- | ---: | ---: | ---: | ---: | --- |
| `06:CEE9` | `034EE9` | `05:C8AE` | 2 | 1 | 1 | 2 | Visibility durations. |
| `06:CEEB` | `034EEB` | `05:C99C` | 2 | 1 | 1 | 2 | Two valid reason selectors. |
| `06:CEF7` | `034EF7` | `05:C8E4` | 1 | 1 | 1 | 1 | Operand `06:CEED`, first byte index 10. Stage 05 first selector. |
| `06:CEF8` | `034EF8` | `05:C8EA` | 1 | 1 | 1 | 1 | Operand `06:CEEE`, first byte index 10. Stage 05 continuation test. |
| `06:CEF9` | `034EF9` | `05:C8E4` | 1 | 1 | 1 | 1 | Operand `06:CEED`, first byte index 12. Stage 06 first selector. |
| `06:CEFA` | `034EFA` | `05:C8EA` | 1 | 1 | 1 | 1 | Operand `06:CEEE`, first byte index 12. Stage 06 continuation test. |
| `06:CEFA` | `034EFA` | `05:C972` | 1 | 1 | 1 | 1 | Operand `06:CEEE`, first byte index 12. Stage 06 continuation selector. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 05:C837

Actor entry.

```asm
; Source    M   X   Instruction       Interpretation
05:C837   8   8   LDX $01           ; Read +$01 as an unscaled byte offset.
05:C839   8   8   JMP ($C83C,X)     ; The initializer at $C842 returns with phase two. The next enemy sweep enters $C896.
```

### 05:C896

One activity per actor visit.

```asm
; Source    M   X   Instruction       Interpretation
05:C896   8   8   LDX $02           ; Use the even byte at +$02.
05:C898   8   8   JSR ($C8B8,X)     ; The activity returns to $C89B even when it has just advanced phase.
```

### 05:C89B

The old visibility flag decides submission.

```asm
; Source    M   X   Instruction       Interpretation
05:C89B   8   8   LDA $36
05:C89D   8   8   BNE $05:C8A3      ; Suppress the request while +$36 is nonzero.
05:C89F   8   8   JSL $02D636       ; Count one submission. Its service is external to this check.
05:C8A3   8   8   DEC $35           ; Every active visit consumes one byte tick, including hidden visits.
05:C8A5   8   8   BNE $05:C8B3
05:C8A7   8   8   LDA $36
05:C8A9   8   8   EOR #$01          ; Toggle only the low bit. Initialization sets the flag to zero.
05:C8AB   8   8   STA $36
05:C8AD   8   8   TAX
05:C8AE   8   8   LDA $CEE9,X       ; The new flag selects three visits visible or one hidden.
05:C8B1   8   8   STA $35
05:C8B3   8   8   RTL               ; Return to the enemy veneer.
```

### 05:C8BE

First materialization visit.

```asm
; Source    M   X   Instruction       Interpretation
05:C8BE   8   8   LDX $03           ; Substate zero selects animation zero once.
05:C8C0   8   8   BNE $05:C8CB
05:C8C2   8   8   INC $03
05:C8C4   8   8   LDA #$00
05:C8C6   8   8   JSL $04B967       ; Selection loads the timer immediately. Its first decrement occurs on a later visit.
05:C8CA   8   8   RTS
```

### 05:C8CB

Wait for the terminal marker before asking the message service to start.

```asm
; Source    M   X   Instruction       Interpretation
05:C8CB   8   8   JSL $04B94A       ; The advance service updates the slot timer and marker byte.
05:C8CF   8   8   LDA $0F
05:C8D1   8   8   BPL $05:C8F7      ; Hold while +$0F bit 7 is clear.
05:C8D3   8   8   LDA #$02
05:C8D5   8   8   STA $02           ; Set activity two and clear the speech substate.
05:C8D7   8   8   STZ $03
05:C8D9   8   8   LDA #$01
05:C8DB   8   8   JSL $04B967       ; Choose animation one before indexing the stage directory.
05:C8DF   8   8   LDA $1FAE
05:C8E2   8   8   ASL A             ; The stage indexes pairs. X and A are still bytes.
05:C8E3   8   8   TAX
05:C8E4   8   8   LDA $CEED,X
05:C8E7   8   8   STA $0008         ; Supply the first selector through absolute scratch.
05:C8EA   8   8   LDA $CEEE,X
05:C8ED   8   8   BEQ $05:C8F4      ; Skip the latch write for a zero follow-up selector.
05:C8EF   8   8   LDA #$04
05:C8F1   8   8   TSB $1F5F         ; Set only bit 2. A pre-existing latch survives a zero follow-up.
05:C8F4   8   8   JSR $CA0E         ; The near wrapper supplies message geometry.
05:C8F7   8   8   RTS
```

### 05:C8F8

Seven speech substates reuse one caller return.

```asm
; Source    M   X   Instruction       Interpretation
05:C8F8   8   8   LDX $03           ; Read the even substate at +$03.
05:C8FA   8   8   JMP ($C8FD,X)     ; Tail dispatch. Each RTS returns directly to $C89B.
```

### 05:C90B

Wait for window visibility independently of the printing bit.

```asm
; Source    M   X   Instruction       Interpretation
05:C90B   8   8   LDA $1F50         ; A zero window state holds speech substate zero.
05:C90E   8   8   BEQ $05:C92C
05:C910   8   8   LDA $1FB2
05:C913   8   8   BIT #$03
05:C915   8   8   BNE $05:C91D      ; Either low option bit suppresses the external cue call.
05:C917   8   8   LDA #$5B
05:C919   8   8   JSL $01802B
05:C91D   8   8   INC $03           ; Advance the byte offset by two regardless of that option.
05:C91F   8   8   INC $03
05:C921   8   8   LDA #$02
05:C923   8   8   JSL $04B967       ; Choose animation two.
05:C927   8   8   LDA $1F51
05:C92A   8   8   STA $37           ; Remember the current mouth byte without decrementing the animation.
05:C92C   8   8   RTS
```

### 05:C92D

Shared printing check.

```asm
; Source    M   X   Instruction       Interpretation
05:C92D   8   8   LDA $1F3F
05:C930   8   8   BMI $05:C937      ; A set sign bit means the current window is busy.
05:C932   8   8   INC $03           ; Move to the corresponding decision with two byte increments. Do not step the animation here.
05:C934   8   8   INC $03
05:C936   8   8   RTS
```

### 05:C937

Sample the old mouth before a controlled step.

```asm
; Source    M   X   Instruction       Interpretation
05:C937   8   8   LDA $0060
05:C93A   8   8   BEQ $05:C959      ; An animation hold still updates the remembered mouth at $C959.
05:C93C   8   8   LDA $1F51
05:C93F   8   8   CMP $37
05:C941   8   8   BEQ $05:C955      ; An unchanged mouth needs only the advance.
05:C943   8   8   LDA $37           ; Read the previous value again. Zero selects one, nonzero selects two.
05:C945   8   8   BNE $05:C94F
05:C947   8   8   LDA #$01
05:C949   8   8   JSL $04B967
05:C94D   8   8   BRA $05:C955
```

### 05:C94F

Choose speech on a nonzero previous mouth and join the step.

```asm
; Source    M   X   Instruction       Interpretation
05:C94F   8   8   LDA #$02          ; Load selector two.
05:C951   8   8   JSL $04B967
05:C955   8   8   JSL $04B94A       ; Advance even when a fresh selection was made on this visit.
05:C959   8   8   LDA $1F51
05:C95C   8   8   STA $37           ; Publish the sampled byte last.
05:C95E   8   8   RTS
```

### 05:C95F

Select the optional follow-up.

```asm
; Source    M   X   Instruction       Interpretation
05:C95F   8   8   LDA $1F5F
05:C962   8   8   BIT #$04          ; The host can retain or clear the continuation while the first window runs.
05:C964   8   8   BNE $05:C969
05:C966   8   8   JMP $C9A5         ; No pending continuation. Enter the common exit.
```

### 05:C969

Issue the second request.

```asm
; Source    M   X   Instruction       Interpretation
05:C969   8   8   INC $03           ; Set the shared speech substate to six.
05:C96B   8   8   INC $03
05:C96D   8   8   LDA $1FAE
05:C970   8   8   ASL A
05:C971   8   8   TAX
05:C972   8   8   LDA $CEEE,X       ; Read the second selector using the current stage again.
05:C975   8   8   STA $0008
05:C978   8   8   LDA $0B
05:C97A   8   8   BNE $05:C981      ; A nonzero reason retains bit 2 for another decision.
05:C97C   8   8   LDA #$04
05:C97E   8   8   TRB $1F5F         ; On acceptance, clear bit 2 without touching the other bits.
05:C981   8   8   JSR $CA0E         ; Request the next window.
05:C984   8   8   RTS
```

### 05:C985

Conditional final response.

```asm
; Source    M   X   Instruction       Interpretation
05:C985   8   8   LDA $1F5F
05:C988   8   8   BIT #$04
05:C98A   8   8   BNE $05:C98F      ; A cleared latch exits instead of reading the reason table.
05:C98C   8   8   JMP $C9A5
```

### 05:C98F

Issue the reason-specific request.

```asm
; Source    M   X   Instruction       Interpretation
05:C98F   8   8   INC $03           ; Substate ten reuses the busy check.
05:C991   8   8   INC $03
05:C993   8   8   LDA #$04
05:C995   8   8   TRB $1F5F         ; Consume the continuation before requesting the final window.
05:C998   8   8   LDA $0B
05:C99A   8   8   DEC A             ; Convert a one-based reason to a byte index. There is no range check here.
05:C99B   8   8   TAX
05:C99C   8   8   LDA $CEEB,X       ; Only reasons one and two are included in the control.
05:C99F   8   8   STA $0008
05:C9A2   8   8   JMP $CA0E         ; Tail call. The wrapper returns to the activity caller.
```

### 05:C9A5

Schedule dematerialization.

```asm
; Source    M   X   Instruction       Interpretation
05:C9A5   8   8   LDA #$04
05:C9A7   8   8   STA $02           ; Enter activity four on the next actor call.
05:C9A9   8   8   STZ $03           ; Clear the substate so the next call selects its initial script.
05:C9AB   8   8   RTS
```

### 05:C9AC

Start the last script.

```asm
; Source    M   X   Instruction       Interpretation
05:C9AC   8   8   LDX $03
05:C9AE   8   8   BNE $05:C9C1      ; Select animation five only on the first visit.
05:C9B0   8   8   INC $03
05:C9B2   8   8   LDY #$10
05:C9B4   8   8   LDA #$F5
05:C9B6   8   8   JSL $00856D       ; External service boundary.
05:C9BA   8   8   LDA #$05
05:C9BC   8   8   JSL $04B967       ; Selection precedes the first countdown by one actor visit.
05:C9C0   8   8   RTS
```

### 05:C9C1

Test two independent marker bits after the advance.

```asm
; Source    M   X   Instruction       Interpretation
05:C9C1   8   8   JSL $04B94A
05:C9C5   8   8   BIT $0F           ; Memory BIT puts bit 6 in V.
05:C9C7   8   8   BVC $05:C9CF      ; Skip the external request unless V is set.
05:C9C9   8   8   LDA #$F1
05:C9CB   8   8   JSL $00856D
05:C9CF   8   8   LDA $0F           ; Reload bit 7 even if the intervening service changed flags.
05:C9D1   8   8   BPL $05:CA04      ; A nonterminal visit still reaches the blink step through RTS.
```

### 05:C9D3

Queue player release and restore the saved requests before primary follow.

```asm
; Source    M   X   Instruction       Interpretation
05:C9D3   8   8   LDA #$04
05:C9D5   8   8   STA $01           ; The next outer dispatch will retire this slot.
05:C9D7   8   8   LDY #$A0
05:C9D9   8   8   JSL $01805B
05:C9DD   8   8   DEC $0A54         ; Release one player hold now. The scene hold remains.
05:C9E0   8   8   JSL $04D1EF       ; The player helper tests action $1E and $0A7D bit 4. Its return cannot skip the camera restore.
05:C9E4   8   8   REP #$20          ; Widen A only. The four reads are long, the stores use the WRAM mirror.
05:C9E6  16   8   LDA $7FF000
05:C9EA  16   8   STA $1E6E         ; Restore minimum X.
05:C9ED  16   8   LDA $7FF002
05:C9F1  16   8   STA $1E70         ; Restore maximum X.
05:C9F4  16   8   LDA $7FF004
05:C9F8  16   8   STA $1E78         ; Restore minimum Y.
05:C9FB  16   8   LDA $7FF006
05:C9FF  16   8   STA $1E7E         ; Restore maximum Y.
05:CA02  16   8   SEP #$20          ; Reestablish byte A for visibility and return.
05:CA04   8   8   RTS               ; Return to $C89B. The terminal visit can still submit.
```

### 05:CA07

Retire separately on phase four.

```asm
; Source    M   X   Instruction       Interpretation
05:CA07   8   8   DEC $1F4F         ; One scene hold is consumed on this call.
05:CA0A   8   8   JML $02D928       ; The tail release clears leading state words. No further blink step runs.
```

## Sources

- `docs/parity/native-code/x3/x3-shared-13c591.md`
- `docs/parity/native-code/x3/x3-capsule.md`
- `docs/parity/native-code/x3/x3-actor-hotareeca.md`
- `docs/parity/native-code/x3/x3-pool-f527-2a.md`
- `tools/parity/test_x3_capsule_restore.py`
- `XSharp/Engine/Players/X3ArmorCapsuleHologramControl.cs`

## Open questions

- B72 and P04. test_x3_capsule_restore.py exercises the old visibility gate, both continuation decisions, the marker and three player release outcomes. Message contents, presentation and external service behavior remain outside this slice.
- Catfish Climb places the accepted actor at $0D98. The controller reads the pre-update window state. Window allocation, body ownership and player movement require separate checks.
- The measured paths do not establish callers for $05:C8B4 or $05:CA05–CA06. Keep these positions separate. No index range beyond the reached states is inferred.
