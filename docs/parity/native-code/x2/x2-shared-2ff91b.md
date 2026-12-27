# X2 — Stage 05/7 role zero, three flashes per exit poll

Entry `$2F:F91B` at file offset `$17F91B` in the unheadered image. Type $6B role zero reaches this tail after the $2F:F917 decrement expires. Actor D is $0D18 in the fixture, DBR=$06, accumulator and indices byte-wide. The caller at $F8C3 uses the even action byte as an offset into $F8C7. After switching to action eight the next invocation reaches $F926. Its four steps repeat a pair of color-math settings three times, then keep the restored base for 90 visits. Only the expiry of that final hold samples the sign of $1F54. The handlers return short to $F8C6, which restores the outer long call.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Actor at D | +$01 | 1 | Outer cleanup selector. | `2F:F986` |
| Actor at D | +$02 | 1 | Main action byte used by $F8C3. | `2F:F921`, `2F:F988` |
| Actor at D | +$03 | 1 | Repeated pulse substep. | `2F:F923`, `2F:F926`, `2F:F949`, `2F:F95B`, `2F:F975`, `2F:F978`, `2F:F98A` |
| Actor at D | +$33 | 1 | Duration in admitted visits. | `2F:F935`, `2F:F94C`, `2F:F957`, `2F:F95E`, `2F:F971`, `2F:F97B` |
| Actor at D | +$35 | 1 | Remaining pulses in the group. | `2F:F91D`, `2F:F962`, `2F:F96D` |
| Low WRAM | $00CA | 1 | CGADSUB shadow. | `2F:F939`, `2F:F952`, `2F:F968` |
| Low WRAM | $00CB | 3 | Fixed-color components for the base interval. | `2F:F93E`, `2F:F941`, `2F:F944` |
| Low WRAM | $1F54 | 1 | Negative exit signal, sampled at long-hold expiry only. | `2F:F97F` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `2F:F92B` | `33 F9` | `2F` | `2F:F933` | `2F:F928` | Start one pulse |
| `2F:F92D` | `4C F9` | `2F` | `2F:F94C` | `2F:F928` | Select the short setting |
| `2F:F92F` | `5E F9` | `2F` | `2F:F95E` | `2F:F928` | Retest the pulse count |
| `2F:F931` | `7B F9` | `2F` | `2F:F97B` | `2F:F928` | Wait before the exit poll |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 2F:F91B

Finish the 120-count delay from $F917

```asm
; Source    M   X   Instruction       Interpretation
2F:F91B   8   8   LDA #$03          ; Prepare three pulses.
2F:F91D   8   8   STA $35           ; Set the repeat counter.
2F:F91F   8   8   LDA #$08          ; Select action offset eight.
2F:F921   8   8   STA $02           ; Install it.
2F:F923   8   8   STZ $03           ; Reset the secondary offset.
2F:F925   8   8   RTS               ; Also return here while the earlier delay is nonzero.
```

### 2F:F926

Use the current even offset as a table index

```asm
; Source    M   X   Instruction       Interpretation
2F:F926   8   8   LDX $03           ; Read the current substep.
2F:F928   8   8   JMP ($F92B,X)     ; Jump through the four-word table without adding another return address.
```

### 2F:F933

Begin the first interval

```asm
; Source    M   X   Instruction       Interpretation
2F:F933   8   8   LDA #$08          ; Prepare eight counts.
2F:F935   8   8   STA $33           ; Set the interval timer.
2F:F937   8   8   LDA #$A0          ; Select the base color-math value.
2F:F939   8   8   STA $00CA         ; Store the $2131 shadow.
2F:F93C   8   8   LDA #$1F          ; Use full five-bit component values.
2F:F93E   8   8   STA $00CB         ; Set red.
2F:F941   8   8   STA $00CC         ; Set green.
2F:F944   8   8   STA $00CD         ; Set blue.
2F:F947   8   8   LDA #$02          ; Select the next substep.
2F:F949   8   8   STA $03           ; Store offset two.
2F:F94B   8   8   RTS               ; Return before decrementing.
```

### 2F:F94C

Enter the three-count interval

```asm
; Source    M   X   Instruction       Interpretation
2F:F94C   8   8   DEC $33           ; Consume one count.
2F:F94E   8   8   BNE $2F:F95D      ; Skip the transition while nonzero.
2F:F950   8   8   LDA #$23          ; Choose the alternate mask.
2F:F952   8   8   STA $00CA         ; Store $23 in the math shadow.
2F:F955   8   8   LDA #$03          ; Prepare three.
2F:F957   8   8   STA $33           ; Reload the timer.
2F:F959   8   8   LDA #$04          ; Select the repeat test.
2F:F95B   8   8   STA $03           ; Store offset four.
2F:F95D   8   8   RTS               ; Return to the outer handler.
```

### 2F:F95E

Check the repeat counter and start the long hold

```asm
; Source    M   X   Instruction       Interpretation
2F:F95E   8   8   DEC $33           ; Decrement the interval.
2F:F960   8   8   BNE $2F:F97A      ; Nonzero skips to the return at $F97A.
2F:F962   8   8   DEC $35           ; Consume one of the three pulses.
2F:F964   8   8   BNE $2F:F978      ; A remaining pulse requests a fresh setup on the next visit.
2F:F966   8   8   LDA #$A0          ; Choose the original mask.
2F:F968   8   8   STA $00CA         ; Restore $A0 immediately.
2F:F96B   8   8   LDA #$03          ; Reset the group size to three.
2F:F96D   8   8   STA $35           ; Store the repeat count.
2F:F96F   8   8   LDA #$5A          ; Prepare 90.
2F:F971   8   8   STA $33           ; Arm the long hold.
2F:F973   8   8   LDA #$06          ; Select the exit-polling substep.
2F:F975   8   8   STA $03           ; Write offset six.
2F:F977   8   8   RTS               ; Return.
```

### 2F:F978

Prepare another pulse

```asm
; Source    M   X   Instruction       Interpretation
2F:F978   8   8   STZ $03           ; Reset to offset zero.
2F:F97A   8   8   RTS               ; Return without installing a timer yet.
```

### 2F:F97B

Test the shared sign only at hold expiry

```asm
; Source    M   X   Instruction       Interpretation
2F:F97B   8   8   DEC $33           ; Consume one long-hold count.
2F:F97D   8   8   BNE $2F:F98C      ; Nonzero bypasses the shared byte entirely.
2F:F97F   8   8   LDA $1F54         ; Load the shared signal.
2F:F982   8   8   BPL $2F:F98A      ; Nonnegative restarts another group.
2F:F984   8   8   LDA #$04          ; Select mode four on negative.
2F:F986   8   8   STA $01           ; Request cleanup through $F98D on a following dispatch.
2F:F988   8   8   STZ $02           ; Reset the main action on retirement.
2F:F98A   8   8   STZ $03           ; Reset the substep on either completed hold.
2F:F98C   8   8   RTS               ; Return short.
```

## Sources

- `docs/parity/native-code/x2/x2-additional-checkpoints-05.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-03.md`
- `docs/parity/native-code/x2/x2-shared-00a6ed.md`
- `docs/parity/native-code/x2/x2-shared-00a702.md`
- `docs/parity/native-code/x2/x2-shared-2ff991.md`
- `docs/parity/native-code/x2/x2-shared-2ffb34.md`
- `XSharp.Enemies.X2/Module.cs`
- `XSharp/Engine/BaseEngine.cs`
- `tools/parity/test_x2_bank00_services.py`
- `docs/parity/native-code/x2/x2-service-7e2043.md`
- `tools/parity/test_x2_late_successors.py`

## Open questions

- Count one actor visit after the $00:A28F setup. The regression runs the real stage-five checkpoint-seven phase handler before each isolated role-zero and role-six dispatch. Publication occurs on 38 and the next 120 decrements complete on 158. The $CA shadow becomes $A0 on 159 with three fixed-color components 31. After eight decrements it changes to $23, followed by three more counts. First pulses begin on 159,171,183. The final zero restores $A0 and starts the long hold. Exit polls occur on 284 and 410 while $1F54 is positive.
- The scene writes $FF to $1F54 before the actor on 517, when 19 counts still remain after the update. Its earlier role-six companion already selects release on that visit. Supplying additional role-zero visits after the scene change gives the next negative poll on 536 and the release call on 537. This final extension isolates the actor and does not establish those visits occur during the next scene load.
- The engine's X2 enemy registry does not supply this camera-scene role. Preserve the difference between selecting release and actually clearing the header. The tests check CPU shadows. PPU color output, interrupt timing, simultaneous role-two effects and the next scene's slot reset remain unmeasured.
