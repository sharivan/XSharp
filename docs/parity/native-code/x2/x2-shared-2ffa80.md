# X2 — Stage 03/5 role eight, timer groups and a repeating palette sweep

Entry `$2F:FA80` at file offset `$17FA80` in the unheadered image. During the stage 03 checkpoint-five scene the odd-clock collapse at $00:A472 posts two $6B actors through $A6C6. The first uses parameter eight, reaching this table through $2F:F887. The second uses ten and shares only the initializer and the inner word copy with this sequence. D addresses the actor, DBR=$06, M8 and X8 at dispatch. The active role-eight handler tests the sign of $1F54 before any timer update. Each expiry calls $FD7A with an unchanged group and frame, then updates those coordinates for a later call. Three groups cover frames 0..7 each. Group three alternates ascending and descending substeps.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$01 | 1 | Mode selector. | `2F:FA80`, `2F:FA95`, `2F:FAA6` |
| Actor at D | +$02 | 1 | Initial sweep zero, short ascent two, descent four. | `2F:FA97`, `2F:FA9F`, `2F:FAC9`, `2F:FAE1`, `2F:FAF3` |
| Actor at D | +$33 | 1 | One on initialization, then the selected frame duration. | `2F:FA8D`, `2F:FAAF`, `2F:FACC`, `2F:FAE4` |
| Actor at D | +$35 | 1 | Group 0..3. | `2F:FA8F`, `2F:FABF`, `2F:FAC1` |
| Actor at D | +$36 | 1 | Frame, adjusted only after staging the visible choice. | `2F:FA91`, `2F:FAB6`, `2F:FABB`, `2F:FAD3`, `2F:FAD5`, `2F:FADD`, `2F:FAEB`, `2F:FAEF` |
| Low WRAM | $1F54 | 1 | Exit signal checked before the active timer. | `2F:FA9A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2F:FA85` | `8B FA` | `2F` | `2F:FA8B` | `2F:FA82` | Initialize either palette role |
| `2F:FA87` | `9A FA` | `2F` | `2F:FA9A` | `2F:FA82` | Group and frame updates |
| `2F:FA89` | `8D F9` | `2F` | `2F:F98D` | `2F:FA82` | Common cleanup |
| `2F:FAA9` | `AF FA` | `2F` | `2F:FAAF` | `2F:FAA1` | Three complete sweeps |
| `2F:FAAB` | `CC FA` | `2F` | `2F:FACC` | `2F:FAA1` | Ascending tail |
| `2F:FAAD` | `E4 FA` | `2F` | `2F:FAE4` | `2F:FAA1` | Descending tail |
| `2F:FAB4` | `7A FD` | `2F` | `2F:FD7A` | `2F:FAB3` | Transfer the current band and set its duration. |
| `2F:FAD1` | `7A FD` | `2F` | `2F:FD7A` | `2F:FAD0` | Transfer and reload. |
| `2F:FAE9` | `7A FD` | `2F` | `2F:FD7A` | `2F:FAE8` | Transfer and reload. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2F:FA80

Dispatch the three modes of role eight

```asm
; Source    M   X   Instruction       Interpretation
2F:FA80   8   8   LDX $01           ; Read the mode byte.
2F:FA82   8   8   JMP ($FA85,X)     ; Jump through the local three-word table.
```

### 2F:FA8B

Shared initializer for roles eight and ten

```asm
; Source    M   X   Instruction       Interpretation
2F:FA8B   8   8   LDA #$01          ; Load one.
2F:FA8D   8   8   STA $33           ; Make the first active visit expire immediately.
2F:FA8F   8   8   STZ $35           ; Reset group.
2F:FA91   8   8   STZ $36           ; Reset frame.
2F:FA93   8   8   LDA #$02          ; Choose active mode.
2F:FA95   8   8   STA $01           ; Store two.
2F:FA97   8   8   STZ $02           ; Select the initial sweep.
2F:FA99   8   8   RTL               ; Return without any copy yet.
```

### 2F:FA9A

Poll before selecting the current sweep

```asm
; Source    M   X   Instruction       Interpretation
2F:FA9A   8   8   LDA $1F54         ; Read the shared scene signal.
2F:FA9D   8   8   BMI $2F:FAA4      ; Negative selects cleanup before any decrement.
2F:FA9F   8   8   LDX $02           ; Select the active substate.
2F:FAA1   8   8   JMP ($FAA9,X)     ; Jump through three substep words.
```

### 2F:FAA4

Arm release

```asm
; Source    M   X   Instruction       Interpretation
2F:FAA4   8   8   LDA #$04          ; Choose mode four.
2F:FAA6   8   8   STA $01           ; Write the cleanup selector.
2F:FAA8   8   8   RTL               ; Leave clearing to a following update.
```

### 2F:FAAF

Advance through all eight frames of each initial group

```asm
; Source    M   X   Instruction       Interpretation
2F:FAAF   8   8   DEC $33           ; Count down before testing.
2F:FAB1   8   8   BNE $2F:FACB      ; Keep the current frame if nonzero.
2F:FAB3   8   8   JSR $FD7A         ; Transfer the current band and set its duration.
2F:FAB6   8   8   LDA $36           ; Read the current frame.
2F:FAB8   8   8   INC A             ; Add one.
2F:FAB9   8   8   AND #$07          ; Wrap modulo eight.
2F:FABB   8   8   STA $36           ; Commit the next frame.
2F:FABD   8   8   BNE $2F:FACB      ; Nonzero leaves the group unchanged.
2F:FABF   8   8   INC $35           ; Advance the group only on wrap.
2F:FAC1   8   8   LDA $35           ; Read the new group.
2F:FAC3   8   8   CMP #$03          ; Compare to three.
2F:FAC5   8   8   BNE $2F:FACB      ; Repeat another full sweep unless equal.
2F:FAC7   8   8   LDA #$02          ; Choose the ascending tail.
2F:FAC9   8   8   STA $02           ; Store offset two.
2F:FACB   8   8   RTL               ; Return long.
```

### 2F:FACC

Send group-three frames zero through three

```asm
; Source    M   X   Instruction       Interpretation
2F:FACC   8   8   DEC $33           ; Consume a count.
2F:FACE   8   8   BNE $2F:FAE3      ; Return while nonzero.
2F:FAD0   8   8   JSR $FD7A         ; Transfer and reload.
2F:FAD3   8   8   INC $36           ; Increment the frame.
2F:FAD5   8   8   LDA $36           ; Read it.
2F:FAD7   8   8   CMP #$04          ; Test for four.
2F:FAD9   8   8   BNE $2F:FAE3      ; Continue ascending until equality.
2F:FADB   8   8   LDA #$02          ; Start the descent at two.
2F:FADD   8   8   STA $36           ; Avoid a repeated three.
2F:FADF   8   8   LDA #$04          ; Choose the descending substep.
2F:FAE1   8   8   STA $02           ; Store offset four.
2F:FAE3   8   8   RTL               ; Return.
```

### 2F:FAE4

Send frames two through zero and repeat zero on the next pass

```asm
; Source    M   X   Instruction       Interpretation
2F:FAE4   8   8   DEC $33           ; Decrement the timer.
2F:FAE6   8   8   BNE $2F:FAF5      ; Continue the hold if needed.
2F:FAE8   8   8   JSR $FD7A         ; Transfer and reload.
2F:FAEB   8   8   DEC $36           ; Decrease the frame.
2F:FAED   8   8   BPL $2F:FAF5      ; Remain descending while nonnegative.
2F:FAEF   8   8   STZ $36           ; Replace the underflow value with zero.
2F:FAF1   8   8   LDA #$02          ; Choose the ascending substep.
2F:FAF3   8   8   STA $02           ; Store offset two.
2F:FAF5   8   8   RTL               ; Return long.
```

## Sources

- `docs/parity/native-code/x2/x2-additional-checkpoints-03.md`
- `docs/parity/native-code/x2/x2-shared-00a409.md`
- `docs/parity/native-code/x2/x2-shared-2ffb34.md`
- `docs/parity/native-code/x2/x2-service-7e2043.md`
- `XSharp.Enemies.X2/Module.cs`
- `XSharp/Engine/Entities/Logical/PaletteAnimation.cs`
- `tools/parity/test_x2_banks15_29.py`
- `tools/parity/test_x2_late_successors.py`

## Open questions

- The regression reserves $0D18 with an occupied header and runs $00:A250 with $D2/$D3/$D4/$D5 = 2/2/2/8, $09CC=1 and $7F:E20D=$E1. The two successful requests use $0D58 and $0D98. Count each actor dispatch from one. Role eight first copies on visit two. Groups zero and one hold each frame 79 visits. Group two uses 79 for frames zero through three and 15 for four through seven. In group three the observed frames are 0,1,2,3,2,1,0,0,1,2,3. Delays are 79 for zero and 15 otherwise. The negative frame after the decreasing zero is reset to zero, so the next ascending run copies that endpoint again.
- A negative shared signal at entry still allows initialization. The next active visit selects release before the first copy. Another dispatch clears the header. The companion role ten ignores the same negative signal. The probe admits these roles separately to test timing without interference from other scene actors. XSharp's generic palette animation does not establish this repeated endpoint or the early stop. Verify actual concurrent staging and the captured video result separately.
