# X1 — Text worker startup threshold, advance input and page marker

X1 USA v1.0, $80:E9D8 at headerless file offset $0069D8. The worker accepts a resource charge below 64, then yields once more unconditionally. An adjacent helper at $80:E9E5 (file $0069E5) samples the high nibble of each mapped player input byte. The same predicate shortens character waits, dismisses a blinking page marker and skips the timed portion of a delay. Only the high byte's Start bit changes the next character batch.

USA revision with SHA-1 `449a00631208fbcc8d58209e66d0d488674b7fb1`. [Review index](../README.md).

## Structures and working memory

| Base | Offset | Bytes | Interpretation | Instructions |
| --- | --- | ---: | --- | --- |
| Low WRAM | $1F25 | 1 | Unsigned resource charge. The producers at $80:B1D0 and $84:9018 add the record byte shifted right once. The interrupt clears it after draining a nonempty $A3 queue at $80:8375. | `80:E9D8` |
| Low WRAM | $0BDE | 2 | Mapped player input. The high nibble of either byte qualifies. | `80:E9E5`, `80:E9E8`, `80:E7B4` |
| Low WRAM | $00C0 | 1 | Worker startup mask. | `80:E6D1` |
| Low WRAM | $1F33 | 1 | Configured batch count. | `80:E7B1`, `80:E95B` |
| Low WRAM | $1F36 | 1 | Current batch count. | `80:E777`, `80:E77C`, `80:E7BD`, `80:E95E` |
| Low WRAM | $006F | 1 | Character delay. Zero bypasses the yield. | `80:E784`, `80:E7A4` |
| Low WRAM | $1F3D | 1 | Wait indicator incremented at entry and cleared on completion. | `80:E814`, `80:E833`, `80:E942`, `80:E958` |
| Low WRAM | $0B9C | 1 | Blink phase source. | `80:E81F` |
| Low WRAM | $006A | 2 | Cursor base, in words. | `80:E9B9` |
| Low WRAM | $006C | 2 | Column, in words. | `80:E9BB` |
| Low WRAM | $0000 | 2 | Temporary marker word. | `80:E99F`, `80:E9A5`, `80:E9A9`, `80:E9CA` |
| Low WRAM | $00A4 | 1 | Inline write cursor. | `80:E9AB`, `80:E9D5` |
| Low WRAM | $0600 | 6 | At offset X, mode, destination word, byte count and value word. | `80:E9AF`, `80:E9B4`, `80:E9C7`, `80:E9CC` |

## Pointers

| Storage | Little-endian bytes | Bank | Target | Used at | Interpretation |
| --- | --- | --- | --- | --- | --- |
| `80:E794` | `86 90 84` | encoded | `84:9086` | `80:E793` | Selector source. |
| `80:E7A1` | `8B 88` | `80` | `80:888B` | `80:E7A0` | CPU command queue. |
| `80:EA13` | `C7 E6` | `80` | `80:E6C7` | `80:EA12` | Task entry. |
| `80:EA16` | `3B 81` | `80` | `80:813B` | `80:EA15` | Task setup. |
| `80:E6CA` | `D8 E9` | `80` | `80:E9D8` | `80:E6C9` | Resource wait. |
| `80:E6CD` | `00 81` | `80` | `80:8100` | `80:E6CC` | Startup yield. |
| `80:E9E0` | `00 81` | `80` | `80:8100` | `80:E9DF` | Retry yield. |
| `80:E7A7` | `E5 E9` | `80` | `80:E9E5` | `80:E7A6` | Character input. |
| `80:E7AF` | `0C 81` | `80` | `80:810C` | `80:E7AE` | Timed wait. |
| `80:E81B` | `E5 E9` | `80` | `80:E9E5` | `80:E81A` | Page input. |
| `80:E827` | `A3 E9` | `80` | `80:E9A3` | `80:E826` | Visible marker. |
| `80:E82C` | `9D E9` | `80` | `80:E99D` | `80:E82B` | Blank marker. |
| `80:E837` | `9D E9` | `80` | `80:E99D` | `80:E836` | Erase marker. |
| `80:E949` | `E5 E9` | `80` | `80:E9E5` | `80:E948` | Delay input. |
| `80:E94E` | `94 E9` | `80` | `80:E994` | `80:E94D` | Consume without waiting. |
| `80:E953` | `94 E9` | `80` | `80:E994` | `80:E952` | Read delay. |
| `80:E956` | `0C 81` | `80` | `80:810C` | `80:E955` | Timed delay. |
| `80:E7D0` | `14 E8` | `80` | `80:E814` | `80:E7CB` | Slot one, wait for input. |
| `80:E7DC` | `42 E9` | `80` | `80:E942` | `80:E7CB` | Slot seven, conditional delay. |

## Annotated 65C816 instructions

M and X give the accumulator and index widths in bits before each instruction. Each block starts with the indicated widths.

### 80:EA07

Launcher in x1-pool-f3cf-3d, following the default count of one at $1F33.

```asm
; Source    M   X   Instruction       Interpretation
80:EA07   8   8   REP #$20
80:EA09  16   8   LDA #$0000
80:EA0C  16   8   TCD               ; Set D to zero.
80:EA0D  16   8   LDX #$30
80:EA0F  16   8   STX $0060         ; Select task offset $30.
80:EA12  16   8   LDA #$E6C7        ; Program-bank entry for the task.
80:EA15  16   8   JSR $813B
```

### 80:E6C7

Worker startup under D zero and DBR $86, binary mode.

```asm
; Source    M   X   Instruction       Interpretation
80:E6C7   8   8   SEP #$30          ; Force M8/X8 regardless of the incoming widths.
80:E6C9   8   8   JSR $E9D8         ; Admission can take several cooperative waits.
80:E6CC   8   8   JSR $8100         ; Always yield even after a successful first comparison.
80:E6CF   8   8   LDA #$04
80:E6D1   8   8   TSB $C0           ; Set bit two only after resumption. TSB reports the old bit through Z.
```

### 80:E9D8

The resource charge belongs to a different queue from the inline text packets.

```asm
; Source    M   X   Instruction       Interpretation
80:E9D8   8   8   LDA $1F25         ; Reload after each yield. No local timeout or decrement.
80:E9DB   8   8   CMP #$40          ; Unsigned byte compare. The $80:B1A1 and $80:B477 worker checks use $20.
80:E9DD   8   8   BCC $80:E9E4      ; Return for $00..3F. A has the last sample and C and Z are clear, N set.
80:E9DF   8   8   JSR $8100         ; One scheduler wait for $40..FF inclusive.
80:E9E2   8   8   BRA $80:E9D8
```

### 80:E9E4

Admission return.

```asm
; Source    M   X   Instruction       Interpretation
80:E9E4   8   8   RTS               ; No local stores or index changes. Suspended execution relies on the scheduler's restore path.
```

### 80:E9E5

Adjacent input predicate. M8/X8, mapped player bytes at D player +$36 and +$37 accessed absolutely.

```asm
; Source    M   X   Instruction       Interpretation
80:E9E5   8   8   LDA $0BDE         ; Low byte.
80:E9E8   8   8   ORA $0BDF         ; Merge both samples before masking.
80:E9EB   8   8   AND #$F0          ; A and N/Z describe the high nibble. No C/V, index, D or bank change.
80:E9ED   8   8   RTS
```

### 80:E777

Batch gate after writing a glyph.

```asm
; Source    M   X   Instruction       Interpretation
80:E777   8   8   LDA $1F36
80:E77A   8   8   BMI $80:E784      ; Negative batch byte reaches the delay decision directly.
80:E77C   8   8   DEC $1F36         ; Otherwise count down modulo 256.
80:E77F   8   8   BEQ $80:E784
80:E781   8   8   JMP $E6FF         ; Keep fetching without yielding if the decremented count is nonzero.
```

### 80:E784

Speed zero bypasses the wait. Suppression bypasses only command preparation here.

```asm
; Source    M   X   Instruction       Interpretation
80:E784   8   8   LDX $6F
80:E786   8   8   BEQ $80:E7B1      ; Go straight to the batch reload for zero speed.
80:E788   8   8   LDA $1F7F
80:E78B   8   8   BNE $80:E7A4      ; When suppressed, skip command preparation and go directly to the wait.
```

### 80:E78D

Optional command selection.

```asm
; Source    M   X   Instruction       Interpretation
80:E78D   8   8   PHY               ; Save the script offset.
80:E78E   8   8   LDA $1F35
80:E791   8   8   BEQ $80:E79E      ; Zero chooses the fixed command.
80:E793   8   8   JSL $849086
80:E797   8   8   AND #$03          ; Select one of four command numbers from the low two bits.
80:E799   8   8   CLC
80:E79A   8   8   ADC #$81
80:E79C   8   8   BRA $80:E7A0
```

### 80:E79E

Fixed command and common submission.

```asm
; Source    M   X   Instruction       Interpretation
80:E79E   8   8   LDA #$0B
80:E7A0   8   8   JSR $888B         ; The CPU-side ring accepts the command byte.
80:E7A3   8   8   PLY               ; Restore Y before the shared delay.
```

### 80:E7A4

Character wait and reload.

```asm
; Source    M   X   Instruction       Interpretation
80:E7A4   8   8   LDX $6F
80:E7A6   8   8   JSR $E9E5         ; Use the current mapped input.
80:E7A9   8   8   BEQ $80:E7AD
80:E7AB   8   8   LDX #$01          ; Any high-nibble bit reduces the wait to one.
80:E7AD   8   8   TXA
80:E7AE   8   8   JSR $810C         ; Submit A to the scheduler.
80:E7B1   8   8   LDX $1F33         ; After the wait, reload the configured batch.
80:E7B4   8   8   LDA $0BDF
80:E7B7   8   8   BIT #$10          ; Re-sample only the high-byte Start bit.
80:E7B9   8   8   BEQ $80:E7BD
80:E7BB   8   8   LDX #$08          ; Override the batch with eight only here.
80:E7BD   8   8   STX $1F36
80:E7C0   8   8   JMP $E6FF
```

### 80:E7C3

Existing text dispatch in x1-pool-f3cf-3d. Only command slots one and seven are expanded here.

```asm
; Source    M   X   Instruction       Interpretation
80:E7C3   8   8   BIT #$40
80:E7C5   8   8   BNE $80:E7E4      ; Bit six takes a separate attribute path.
80:E7C7   8   8   AND #$0F
80:E7C9   8   8   ASL A             ; Double the command nibble to index words in PBR $80.
80:E7CA   8   8   TAX
80:E7CB   8   8   JMP ($E7CE,X)
```

### 80:E814

Page wait, slot one.

```asm
; Source    M   X   Instruction       Interpretation
80:E814   8   8   INC $1F3D         ; Increment the shared indicator before a mandatory yield.
80:E817   8   8   JSR $8100
80:E81A   8   8   JSR $E9E5         ; A nonzero result dismisses the prompt.
80:E81D   8   8   BNE $80:E833
80:E81F   8   8   LDA $0B9C
80:E822   8   8   AND #$10          ; Bit four selects the visible marker for this pass.
80:E824   8   8   BEQ $80:E82B
80:E826   8   8   JSR $E9A3         ; Append the visible marker.
80:E829   8   8   BRA $80:E82E
```

### 80:E82B

Page loop.

```asm
; Source    M   X   Instruction       Interpretation
80:E82B   8   8   JSR $E99D         ; Append a blank instead.
80:E82E   8   8   JSR $8100         ; Yield once before polling again.
80:E831   8   8   BRA $80:E81A
```

### 80:E833

Dismissal on any qualifying bit.

```asm
; Source    M   X   Instruction       Interpretation
80:E833   8   8   STZ $1F3D         ; Clear the indicator.
80:E836   8   8   JSR $E99D         ; Append a blank even if the marker was already blank.
80:E839   8   8   JMP $E6FF
```

### 80:E942

Timed wait, slot seven.

```asm
; Source    M   X   Instruction       Interpretation
80:E942   8   8   INC $1F3D
80:E945   8   8   JSR $8100         ; The first yield cannot be skipped.
80:E948   8   8   JSR $E9E5         ; Test input after resumption.
80:E94B   8   8   BEQ $80:E952
80:E94D   8   8   JSR $E994         ; Fetch the argument even when skipping the additional delay.
80:E950   8   8   BRA $80:E958
```

### 80:E952

Delay consumption and shared completion.

```asm
; Source    M   X   Instruction       Interpretation
80:E952   8   8   JSR $E994         ; The byte reader uses DBR $84, increments Y8 and reinstates DBR $86.
80:E955   8   8   JSR $810C         ; Pass the byte unchanged to the timed scheduler.
80:E958   8   8   STZ $1F3D
80:E95B   8   8   LDA $1F33         ; Restore the configured batch without testing Start again.
80:E95E   8   8   STA $1F36
80:E961   8   8   JMP $E6FF
```

### 80:E99D

Blank marker.

```asm
; Source    M   X   Instruction       Interpretation
80:E99D   8   8   LDA #$00
80:E99F   8   8   STA $00           ; Low byte zero.
80:E9A1   8   8   BRA $80:E9A7
```

### 80:E9A3

Visible marker and common six-byte packet writer.

```asm
; Source    M   X   Instruction       Interpretation
80:E9A3   8   8   LDA #$25
80:E9A5   8   8   STA $00           ; Visible low byte $25.
80:E9A7   8   8   LDA #$20
80:E9A9   8   8   STA $01           ; High byte $20 in either case.
80:E9AB   8   8   LDX $A4
80:E9AD   8   8   LDA #$80
80:E9AF   8   8   STA $0600,X       ; Inline packet header with VMAIN $80 and byte count two.
80:E9B2   8   8   LDA #$02
80:E9B4   8   8   STA $0603,X
80:E9B7   8   8   REP #$21          ; Word accumulator with C clear.
80:E9B9  16   8   LDA $6A
80:E9BB  16   8   ADC $6C
80:E9BD  16   8   CLC
80:E9BE  16   8   ADC #$0020        ; Add 32 to base plus current column.
80:E9C1  16   8   AND #$07FF        ; Wrap within an $0800-word region.
80:E9C4  16   8   ORA #$0800
80:E9C7  16   8   STA $0601,X
80:E9CA  16   8   LDA $00
80:E9CC  16   8   STA $0604,X       ; Store one marker word without advancing the column.
80:E9CF  16   8   SEP #$20
80:E9D1   8   8   TXA
80:E9D2   8   8   CLC
80:E9D3   8   8   ADC #$06
80:E9D5   8   8   STA $A4           ; Advance the byte cursor by six without checking overflow.
80:E9D7   8   8   RTS
```

## Sources

- `docs/parity/native-code/x1/x1-pool-f3cf-3d.md`
- `docs/parity/native-code/x1/x1-shared-808147.md`
- `docs/parity/native-code/x1/x1-shared-80a520.md`
- `docs/parity/native-code/x1/x1-service-8082c8.md`
- `docs/parity/native-code/x1/x1-service-80b087.md`
- `docs/parity/native-code/x1/x1-service-80b42c.md`
- `docs/parity/native-code/x1/x1-service-848fca.md`
- `docs/parity/native-code/x1/x1-capsule.md`
- `docs/parity/native-code/x1/x1-service-80e596.md`
- `tools/parity/native_notes/x2-shared-00ea07.json`
- `tools/parity/native_notes/x3-shared-00e49e.json`
- `XSharp/Engine/Players/X1CapsuleDialogueTextControl.cs`
- `XSharp.Tests/X1CapsuleDialogueNativeTaskTests.cs`
- `XSharp.Tests/X3CapsuleDialogueNativeTaskTests.cs`
- `tools/parity/test_x1_control_transfers.py`

## Open questions

- Regression case. Start at charge $40 and resume at $3F. The worker must yield twice before setting $C0 bit two. An empty $A3 does not clear a stale charge. Compare high-nibble input at the wait with Start at the later batch reload, and exercise both blink values before dismissal.
- X1CapsuleDialogueTextControl.Advance separates ResourceQueueBlocked from StartupWait and re-samples StartHeld in CharacterWait. Its public input collapses the charge and mapped bits to booleans. X1CapsuleDialogueNativeTaskTests supplies charges zero or 64 and a default batch of one. Additional probes cover adjacent thresholds, changing inputs and batch counts other than one. Production charge derivation and frame alignment remain to be correlated.
- The corresponding probes in X2 at $00:E9F1 and X3 at $00:E965 test $1F38 with the same unsigned cutoff. The next helpers at $00:E9FE and $00:E972 use $0A0E and $0A0F. This comparison excludes rendering, scheduling latency and content.
