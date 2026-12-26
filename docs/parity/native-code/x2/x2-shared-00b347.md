# X2 — Foreground fill, shared row pairs and the first combined background batch

Entry `$00:B347` at file offset `$003347` in the unheadered image. This is the foreground counterpart to the previously reviewed $00:B350 background entry. Both supply D=0, a data bank with the low WRAM mirror and binary arithmetic. The camera initialization and the second $C487 caller are exercised with M8/X8. The service widens both registers and visits sixteen rows at offsets 240 down to zero in steps of sixteen. It calls the scheduler after each pair except the last. On the consecutive $9E85 and $9E88 path there is no suspension between layers. The last two foreground rows and the first two background rows can occupy the same queue before the next yield. The row builder is covered in x2-shared-00b441.

USA revision with SHA-1 `637079014421563283cded6aeaa0604597b2e33c`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1FE0 | 2 | Staged X repeated for all sixteen rows. | `00:B34B`, `00:B354`, `00:B375` |
| Low WRAM | $1FE2 | 2 | Staged Y to which each descending offset is added. | `00:B34B`, `00:B354`, `00:B370` |
| Direct page zero | $00 | 2 | Unadjusted X for the row builder. Reloaded because the builder advances it. | `00:B378`, `00:B37A` |
| Direct page zero | $02 | 2 | Current absolute row Y. | `00:B373`, `00:B37A` |
| Low WRAM | $00A6 | 2 | Exclusive byte offset of the inline queue. No reset between the two calls here. | `00:9E85`, `00:9E88`, `00:B37A` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `00:9E86` | `47 B3` | `00` | `00:B347` | `00:9E85` | Fill the foreground from the newly installed camera. |
| `00:9E89` | `50 B3` | `00` | `00:B350` | `00:9E88` | Begin the background without an intervening $815F. |
| `00:9E8C` | `5F 81` | `00` | `00:815F` | `00:9E8B` | An explicit outer wait follows the last background pair. |
| `00:C488` | `47 B3` | `00` | `00:B347` | `00:C487` | Begin the same foreground pass with the system direct page. |
| `00:B34C` | `CC B7` | `00` | `00:B7CC` | `00:B34B` | Stage foreground VRAM base $5000, camera coordinates, layout $E800, page cells $2800 and the pointer at $09C5. |
| `00:B355` | `03 B8` | `00` | `00:B803` | `00:B354` | Stage background VRAM base $5800, camera coordinates, layout $EC00, page cells $A600 and the pointer at $09C8. |
| `00:B35B` | `6E B3` | `00` | `00:B36E` | `00:B35A` | Append a row and subtract sixteen. |
| `00:B360` | `6E B3` | `00` | `00:B36E` | `00:B35F` | Append the second row of the pair. |
| `00:B366` | `5F 81` | `00` | `00:815F` | `00:B365` | Suspend once after a nonfinal pair. |
| `00:B37B` | `41 B4` | `00` | `00:B441` | `00:B37A` | Append the row, leaving DBR on the definition bank. The next absolute reads require a low WRAM mirror. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 00:9E85

Consecutive calls after checkpoint camera setup.

```asm
; Source    M   X   Instruction       Interpretation
00:9E85   8   8   JSR $B347         ; Fill the foreground from the newly installed camera.
00:9E88   8   8   JSR $B350         ; Begin the background without an intervening $815F.
00:9E8B   8   8   JSR $815F         ; An explicit outer wait follows the last background pair.
```

### 00:C487

Second caller after a display-off interval and a prior wait.

```asm
; Source    M   X   Instruction       Interpretation
00:C487   8   8   JSR $B347         ; Begin the same foreground pass with the system direct page.
```

### 00:B347

Foreground entry.

```asm
; Source    M   X   Instruction       Interpretation
00:B347   8   8   PHB               ; Preserve DBR and then P. The definition reader changes DBR.
00:B348   8   8   PHP
00:B349   8   8   REP #$30          ; Use word accumulator and indexes.
00:B34B  16  16   JSR $B7CC         ; Stage foreground VRAM base $5000, camera coordinates, layout $E800, page cells $2800 and the pointer at $09C5.
00:B34E  16  16   BRA $00:B357      ; Skip the second prologue and background setup.
```

### 00:B350

Existing $B350 counterpart for the shared loop.

```asm
; Source    M   X   Instruction       Interpretation
00:B350   8   8   PHB               ; Save the same two values as on the foreground path.
00:B351   8   8   PHP
00:B352   8   8   REP #$30
00:B354  16  16   JSR $B803         ; Stage background VRAM base $5800, camera coordinates, layout $EC00, page cells $A600 and the pointer at $09C8.
```

### 00:B357

Common descending offset.

```asm
; Source    M   X   Instruction       Interpretation
00:B357  16  16   LDA #$00F0        ; Begin at Y displacement 240, giving sixteen nonnegative positions.
00:B35A  16  16   JSR $B36E         ; Append a row and subtract sixteen.
00:B35D  16  16   BMI $00:B36B      ; A negative result could stop here. With the constant start only the second BMI exits.
00:B35F  16  16   JSR $B36E         ; Append the second row of the pair.
00:B362  16  16   BMI $00:B36B      ; Exit when zero minus sixteen yields $FFF0.
00:B364  16  16   PHA               ; Push the next row offset around the wait.
00:B365  16  16   JSR $815F         ; Suspend once after a nonfinal pair.
00:B368  16  16   PLA               ; Discard the returned B:A by reloading the saved offset.
00:B369  16  16   BRA $00:B35A      ; Repeat without recalculating the layer snapshot.
```

### 00:B36B

Restore entry widths and arithmetic flags.

```asm
; Source    M   X   Instruction       Interpretation
00:B36B  16  16   PLP               ; The row offset is still $FFF0 in B:A.
```

### 00:B36C

Byte caller return.

```asm
; Source    M   X   Instruction       Interpretation
00:B36C   8   8   PLB               ; PLB overwrites N and Z using the saved DBR. Bank $06 clears both.
00:B36D   8   8   RTS               ; The last two rows remain pending. C and V are restored, X and Y are working registers.
```

### 00:B36E

Single row under D=0.

```asm
; Source    M   X   Instruction       Interpretation
00:B36E  16  16   PHA               ; Retain the original displacement on the task stack.
00:B36F  16  16   CLC
00:B370  16  16   ADC $1FE2         ; Add the staged camera Y modulo 65536.
00:B373  16  16   STA $02           ; Pass the full Y word through $02.
00:B375  16  16   LDA $1FE0
00:B378  16  16   STA $00           ; Pass the staged X word through $00.
00:B37A  16  16   JSR $B441         ; Append the row, leaving DBR on the definition bank. The next absolute reads require a low WRAM mirror.
00:B37D  16  16   PLA               ; Recover the displacement independent of queue work.
00:B37E  16  16   SEC
00:B37F  16  16   SBC #$0010        ; Subtract sixteen and return its sign for the two BMI instructions.
00:B382  16  16   RTS
```

## Sources

- `docs/parity/native-code/x2/x2-additional-checkpoints-07.md`
- `docs/parity/native-code/x2/x2-additional-checkpoints-00.md`
- `docs/parity/native-code/x2/x2-service-01de92.md`
- `docs/parity/native-code/x2/x2-service-7e219d.md`
- `docs/parity/native-code/x2/x2-boot-scheduler.md`
- `XSharp.Gameplay.X2/X2NormalNmiWorkPlanner.cs`
- `XSharp.Tests/X2NormalNmiWorkPlannerTests.cs`
- `tools/parity/test_x2_bank00_services.py`

## Open questions

- X2NormalNmiWorkPlanner.Run accepts one byte count per inline transfer and adds four header bytes to each. At an aligned X the two 18-cell rows require eight transfers and 320 total bytes. The combined pair of pairs at the layer boundary requires sixteen transfers and 640 bytes. The planner needs the caller to supply these splits. A single generic byte count per row would change transfer overhead.
- The synthetic layout regression checks every row, a wrapped camera Y, both direct callers and the background counterpart. At X=$1FF4 each row splits three ways and a pair requires 336 bytes. A hook drains the queue only at $815F, preserving the distinction between the final pair and a completed NMI.
- The yield tests assume coherent camera and definition sources. Confirm whether the NMI consumes each pending pair in normal scheduling and whether another writer appends data. Seven calls to $815F describe synchronization points inside each layer. Actual frame timing is unmeasured.
